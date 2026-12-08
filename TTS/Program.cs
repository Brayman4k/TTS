using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
namespace TTS
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            L.Initialize("auto");
            try { MigrateLegacyData(); }
            catch (Exception) {
                MessageBox.Show(L.T("Não foi possível migrar os dados da versão anterior para TTS4K. Feche as versões antigas e confira as permissões da pasta. Seus arquivos foram preservados."), "TTS 4K", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (args.Length == 0) Application.Run(new Form1());
            else Application.Run(new Form1(args[0], args.Length > 1 ? args[1] : "",
                args.Length > 2 ? args[2] : "Portugues-BR"));
        }
        private static void MigrateLegacyData()
        {
            string parent = Path.GetFullPath(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
            string legacy = Path.GetFullPath(Path.Combine(parent, "BrayaTTS"));
            string current = Path.GetFullPath(Path.Combine(parent, "TTS4K"));
            using (var mutex = new Mutex(false, "Local\\TTS4K_DataMigration")) {
                bool owns = false;
                try {
                    try { owns = mutex.WaitOne(TimeSpan.FromSeconds(10)); } catch (AbandonedMutexException) { owns = true; }
                    if (!owns) throw new IOException();
                    if (!Directory.Exists(legacy) || Directory.Exists(current)) return;
                    if (Path.GetDirectoryName(legacy) != parent || Path.GetDirectoryName(current) != parent) throw new IOException();
                    for (var dir = new DirectoryInfo(legacy); dir != null; dir = dir.Parent)
                        if ((dir.Attributes & FileAttributes.ReparsePoint) != 0) throw new IOException();
                    // Same-parent rename preserves encrypted credentials and the whole history.
                    // An existing new profile is never overwritten or merged silently.
                    Directory.Move(legacy, current);
                } finally { if (owns) mutex.ReleaseMutex(); }
            }
        }
    }
}
