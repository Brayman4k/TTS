using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace TTS
{
    internal sealed class AudioHistoryEntry
    {
        public string Id { get; set; }
        public DateTime CreatedUtc { get; set; }
        public string Text { get; set; }
        public string Provider { get; set; }
        public string Voice { get; set; }
        public bool Saved { get; set; }
        public long Bytes { get; set; }
    }

    internal sealed class AudioHistory
    {
        internal string Root { get; private set; }
        internal string SavedRoot { get { return Path.Combine(Root, "Salvos"); } }
        private readonly string mutexName;
        internal AudioHistory(string root = null)
        {
            Root = Path.GetFullPath(root ?? Path.Combine(CredentialStore.DirectoryPath, "AudioHistory"));
            using (var hash = SHA256.Create()) mutexName = "Local\\TTS4kHistory_" + BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(Root.ToUpperInvariant()))).Replace("-", "");
        }
        private T Locked<T>(Func<T> action)
        {
            using (var mutex = new Mutex(false, mutexName))
            {
                bool owns = false;
                try {
                    try { owns = mutex.WaitOne(TimeSpan.FromSeconds(5)); } catch (AbandonedMutexException) { owns = true; }
                    if (!owns) throw new IOException(L.T("O histórico está ocupado em outra janela."));
                    Directory.CreateDirectory(Root); SafeDirectory(Root);
                    Directory.CreateDirectory(SavedRoot); SafeDirectory(SavedRoot);
                    return action();
                } finally { if (owns) mutex.ReleaseMutex(); }
            }
        }
        private static void SafeDirectory(string path)
        {
            // Never clean through a junction or symlink, including an ancestor.
            for (var dir = new DirectoryInfo(path); dir != null; dir = dir.Parent)
                if ((dir.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException(L.T("A pasta do histórico não pode ser um link."));
        }
        private string FilePath(string id, bool saved, string extension)
        {
            Guid parsed;
            if (!Guid.TryParseExact(id, "N", out parsed)) throw new InvalidDataException(L.T("Identificador inválido no histórico."));
            string directory = saved ? SavedRoot : Root;
            string path = Path.GetFullPath(Path.Combine(directory, parsed.ToString("N") + extension));
            if (!path.StartsWith(directory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException();
            if (File.Exists(path) && (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) throw new IOException(L.T("Arquivo do histórico inválido."));
            return path;
        }
        private List<AudioHistoryEntry> ReadEntries()
        {
            var entries = new List<AudioHistoryEntry>();
            foreach (bool saved in new[] { false, true })
            foreach (string file in Directory.GetFiles(saved ? SavedRoot : Root, "*.wav", SearchOption.TopDirectoryOnly))
            {
                string id = Path.GetFileNameWithoutExtension(file); Guid parsed;
                if (!Guid.TryParseExact(id, "N", out parsed)) continue;
                var info = new FileInfo(FilePath(id, saved, ".wav"));
                AudioHistoryEntry entry = null;
                try {
                    string metadata = FilePath(id, saved, ".json");
                    if (new FileInfo(metadata).Length <= 2 * 1024 * 1024) entry = JsonConvert.DeserializeObject<AudioHistoryEntry>(File.ReadAllText(metadata));
                } catch (JsonException) { } catch (IOException) { }
                if (entry == null) entry = new AudioHistoryEntry { Text = L.T("Áudio recuperado (sem descrição)"), CreatedUtc = info.LastWriteTimeUtc };
                entry.Id = id; entry.Saved = saved; entry.Bytes = info.Length;
                // Use the managed file timestamp for retention even if metadata is damaged.
                entry.CreatedUtc = info.LastWriteTimeUtc;
                entries.Add(entry);
            }
            return entries.OrderByDescending(e => e.CreatedUtc).ToList();
        }
        internal List<AudioHistoryEntry> List() { return Locked(ReadEntries); }
        internal string Add(byte[] wav, string text, string provider, string voice)
        {
            return Locked(() => {
                string id = Guid.NewGuid().ToString("N");
                var entry = new AudioHistoryEntry { Id = id, CreatedUtc = DateTime.UtcNow, Text = text, Provider = provider, Voice = voice, Bytes = wav.Length };
                string audio = FilePath(id, false, ".wav");
                SpeechOptions.AtomicWrite(audio, wav);
                try { SpeechOptions.AtomicWrite(FilePath(id, false, ".json"), Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(entry))); }
                catch { File.Delete(audio); throw; }
                return id;
            });
        }
        internal byte[] Read(AudioHistoryEntry entry)
        {
            return Locked(() => File.ReadAllBytes(FilePath(entry.Id, entry.Saved, ".wav")));
        }
        private void Remove(AudioHistoryEntry entry)
        {
            string audio = FilePath(entry.Id, entry.Saved, ".wav"), metadata = FilePath(entry.Id, entry.Saved, ".json");
            File.Delete(audio); File.Delete(metadata);
        }
        internal void Delete(IEnumerable<AudioHistoryEntry> entries)
        {
            Locked(() => { foreach (var e in entries) Remove(e); return true; });
        }
        internal void SaveSelected(IEnumerable<AudioHistoryEntry> entries)
        {
            Locked(() => {
                foreach (var e in entries.Where(e => !e.Saved)) {
                    string source = FilePath(e.Id, false, ".wav"), target = FilePath(e.Id, true, ".wav");
                    if (!File.Exists(source)) continue;
                    // Copy first; a failed save leaves the original recent audio intact.
                    SpeechOptions.AtomicWrite(target, File.ReadAllBytes(source));
                    File.SetLastWriteTimeUtc(target, File.GetLastWriteTimeUtc(source));
                    try { SpeechOptions.AtomicWrite(FilePath(e.Id, true, ".json"), Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(e))); }
                    catch { File.Delete(target); throw; }
                    Remove(e);
                }
                return true;
            });
        }
        internal int Cleanup(int days, int megabytes)
        {
            return Locked(() => {
                var recent = ReadEntries().Where(e => !e.Saved).OrderBy(e => e.CreatedUtc).ToList();
                long size = recent.Sum(e => e.Bytes + MetadataSize(e));
                long limit = Math.Max(10, Math.Min(10240, megabytes)) * 1024L * 1024;
                DateTime cutoff = DateTime.UtcNow.AddDays(-Math.Max(1, Math.Min(365, days)));
                int removed = 0;
                foreach (var e in recent) {
                    if (e.CreatedUtc >= cutoff && size <= limit) continue;
                    long bytes = e.Bytes + MetadataSize(e); Remove(e); size -= bytes; removed++;
                }
                // Only orphan metadata with our GUID naming scheme belongs to this cache.
                foreach (string path in Directory.GetFiles(Root, "*.json", SearchOption.TopDirectoryOnly)) {
                    string id = Path.GetFileNameWithoutExtension(path); Guid parsed;
                    if (Guid.TryParseExact(id, "N", out parsed) && !File.Exists(FilePath(id, false, ".wav"))) File.Delete(FilePath(id, false, ".json"));
                }
                CleanupInterruptedWrites();
                return removed;
            });
        }
        private long MetadataSize(AudioHistoryEntry e)
        {
            string path = FilePath(e.Id, e.Saved, ".json"); return File.Exists(path) ? new FileInfo(path).Length : 0;
        }
        private void CleanupInterruptedWrites()
        {
            foreach (bool saved in new[] { false, true })
            foreach (string path in Directory.GetFiles(saved ? SavedRoot : Root, "*.tmp", SearchOption.TopDirectoryOnly)) {
                string[] parts = Path.GetFileName(path).Split('.'); Guid id, write;
                if (parts.Length != 4 || !Guid.TryParseExact(parts[0], "N", out id) || !Guid.TryParseExact(parts[2], "N", out write) || (parts[1] != "wav" && parts[1] != "json")) continue;
                string owned = FilePath(parts[0], saved, "." + parts[1] + "." + parts[2] + ".tmp");
                if (File.GetLastWriteTimeUtc(owned) < DateTime.UtcNow.AddHours(-1)) File.Delete(owned);
            }
        }
    }
}
