using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace TTS
{
    internal sealed class SpeechChoice
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public override string ToString() { return Name; }
    }

    internal sealed class SpeechOptions
    {
        public string Provider { get; set; } = "Google Cloud";
        public string Language { get; set; } = "Portugues-BR";
        public string UiLanguage { get; set; } = "auto";
        public bool StartMinimized { get; set; }
        public string TwitchClientId { get; set; }
        public string TwitchRewardId { get; set; }
        public bool TwitchReadUsername { get; set; } = true;
        public int TwitchMaxLength { get; set; } = 300;
        public bool MinimizeToTray { get; set; }
        public bool CloseToTray { get; set; }
        public bool LightTheme { get; set; }
        public bool AlwaysOnTop { get; set; }
        public bool CheckUpdatesOnStartup { get; set; }
        public int VolumePercent { get; set; } = 85;
        public bool Muted { get; set; }
        public bool HistoryEnabled { get; set; } = true;
        public int HistoryDays { get; set; } = 7;
        public int HistoryMaxMb { get; set; } = 250;
        public string ElevenModel { get; set; }
        public Dictionary<string, string> Voices { get; set; } = new Dictionary<string, string>();
        private static readonly string PathName = Path.Combine(CredentialStore.DirectoryPath, "speech-options.json");
        internal static SpeechOptions Load()
        {
            try {
                var result = JsonConvert.DeserializeObject<SpeechOptions>(File.ReadAllText(PathName));
                if (result == null || result.Voices == null) return new SpeechOptions();
                if (result.Provider != "ElevenLabs") result.Provider = "Google Cloud";
                result.VolumePercent = Math.Max(0, Math.Min(100, result.VolumePercent));
                result.HistoryDays = Math.Max(1, Math.Min(365, result.HistoryDays));
                result.HistoryMaxMb = Math.Max(10, Math.Min(10240, result.HistoryMaxMb));
                return result;
            } catch (Exception) { return new SpeechOptions(); }
        }
        internal void Save()
        {
            Directory.CreateDirectory(CredentialStore.DirectoryPath);
            AtomicWrite(PathName, Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(this)));
        }
        internal static void AtomicWrite(string path, byte[] bytes)
        {
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try {
                File.WriteAllBytes(temp, bytes);
                if (File.Exists(path)) File.Replace(temp, path, null); else File.Move(temp, path);
            } finally { if (File.Exists(temp)) File.Delete(temp); }
        }
    }

    internal static class ElevenCredentialStore
    {
        internal static readonly string FilePath = Path.Combine(CredentialStore.DirectoryPath, "elevenlabs-credential.dat");
        internal static bool Exists { get { return File.Exists(FilePath); } }
        internal static void Save(string key)
        {
            key = key.Trim();
            if (key.Length < 8 || key.Length > 4096 || key.IndexOfAny(new[] {'\r', '\n', ' ', '\t'}) >= 0)
                throw new ArgumentException(L.T("Informe uma chave de API válida."));
            byte[] clear = Encoding.UTF8.GetBytes(key);
            try {
                byte[] encrypted = ProtectedData.Protect(clear, null, DataProtectionScope.CurrentUser);
                Directory.CreateDirectory(CredentialStore.DirectoryPath);
                SpeechOptions.AtomicWrite(FilePath, encrypted);
            } finally { Array.Clear(clear, 0, clear.Length); }
        }
        internal static string Load()
        {
            byte[] clear = ProtectedData.Unprotect(File.ReadAllBytes(FilePath), null, DataProtectionScope.CurrentUser);
            try { return Encoding.UTF8.GetString(clear); }
            finally { Array.Clear(clear, 0, clear.Length); }
        }
        internal static void Remove() { if (Exists) File.Delete(FilePath); }
    }
}
