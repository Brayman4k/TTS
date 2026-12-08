using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;

namespace TTS
{
    internal sealed class ReleaseInfo
    {
        internal Version Version;
        internal string DownloadUrl, Sha256;
        internal long Size;
        internal bool Portable;
    }
    internal static class WindowsStartup
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "TTS4K";
        private static string Command { get { return "\"" + Application.ExecutablePath + "\""; } }
        internal static bool Enabled()
        {
            using (var key = Registry.CurrentUser.OpenSubKey(RunKey))
                return string.Equals(key == null ? null : key.GetValue(ValueName) as string, Command, StringComparison.OrdinalIgnoreCase);
        }
        internal static void SetEnabled(bool enabled)
        {
            using (var key = Registry.CurrentUser.CreateSubKey(RunKey)) {
                if (enabled) key.SetValue(ValueName, Command, RegistryValueKind.String);
                else key.DeleteValue(ValueName, false);
            }
        }
    }

    internal static class ReleaseUpdates
    {
        internal const string ReleasesUrl = "https://github.com/Brayman4k/TTS/releases/latest";
        internal static Version Current { get { return Assembly.GetExecutingAssembly().GetName().Version; } }
        internal static bool IsPortable()
        {
            try {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\TTS4K")) {
                    string location = key == null ? null : key.GetValue("InstallLocation") as string;
                    return string.IsNullOrWhiteSpace(location) || !string.Equals(
                        Path.GetFullPath(Path.Combine(location, "TTS 4K.exe")),
                        Path.GetFullPath(Application.ExecutablePath), StringComparison.OrdinalIgnoreCase);
                }
            } catch { return true; }
        }
        internal static Version ParseVersion(string tag)
        {
            Version version;
            if (string.IsNullOrWhiteSpace(tag) || !Version.TryParse(tag.Trim().TrimStart('v', 'V'), out version)) return null;
            return new Version(version.Major, version.Minor, Math.Max(0, version.Build), Math.Max(0, version.Revision));
        }
        internal static async Task<ReleaseInfo> LatestAsync(bool portable, CancellationToken token)
        {
            using (var handler = new HttpClientHandler { AllowAutoRedirect = false })
            using (var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(12), MaxResponseContentBufferSize = 1048576 }) {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("TTS4K/" + Current);
                client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
                using (var response = await client.GetAsync("https://api.github.com/repos/Brayman4k/TTS/releases/latest", token)) {
                    if (response.StatusCode == HttpStatusCode.NotFound) return null;
                    if ((int)response.StatusCode == 403 || (int)response.StatusCode == 429)
                        throw new InvalidOperationException(L.T("O GitHub limitou as consultas. Tente novamente mais tarde."));
                    response.EnsureSuccessStatusCode();
                    var release = JObject.Parse(await response.Content.ReadAsStringAsync());
                    if ((bool?)release["draft"] != false || (bool?)release["prerelease"] != false) return null;
                    var version = ParseVersion((string)release["tag_name"]);
                    if (version == null) throw new InvalidOperationException(L.T("A versão publicada não pôde ser identificada."));
                    string tag = (string)release["tag_name"];
                    string suffix = portable ? "-Portable.zip" : "-Setup.exe";
                    var asset = (release["assets"] as JArray ?? new JArray()).OfType<JObject>().FirstOrDefault(a =>
                        (string)a["name"] == "TTS-4K-" + version.ToString(3) + suffix && (string)a["state"] == "uploaded");
                    string url = asset == null ? null : (string)asset["browser_download_url"];
                    string expected = "https://github.com/Brayman4k/TTS/releases/download/" + Uri.EscapeDataString(tag) + "/TTS-4K-" + version.ToString(3) + suffix;
                    string digest = asset == null ? null : (string)asset["digest"];
                    string hash = digest != null && digest.StartsWith("sha256:", StringComparison.Ordinal) ? digest.Substring(7) : null;
                    bool validHash = hash != null && hash.Length == 64 && hash.All(Uri.IsHexDigit);
                    return new ReleaseInfo { Portable = portable, Version = version, DownloadUrl = url == expected && validHash ? url : null, Sha256 = hash, Size = asset == null ? 0 : (long?)asset["size"] ?? 0 };
                }
            }
        }
        internal static async Task<string> DownloadAsync(ReleaseInfo release, CancellationToken token)
        {
            if (release.DownloadUrl == null || release.Size <= 0 || release.Size > 157286400)
                throw new InvalidOperationException(L.T("Esta release não tem o pacote correspondente ao seu modo de uso com tamanho e SHA-256 válidos. Consulte a página de versões."));
            string folder = Path.Combine(Path.GetTempPath(), "TTS4K-update-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, release.Portable ? "TTS4K-Portable.zip" : "TTS4K-Setup.exe");
            try {
                using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token)) {
                    timeout.CancelAfter(TimeSpan.FromMinutes(3));
                    using (var client = new HttpClient { Timeout = TimeSpan.FromMinutes(3) })
                    using (var response = await client.GetAsync(release.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, timeout.Token)) {
                        response.EnsureSuccessStatusCode();
                        var final = response.RequestMessage.RequestUri;
                        if (final.Scheme != "https" || !(final.Host == "github.com" || final.Host.EndsWith(".githubusercontent.com", StringComparison.OrdinalIgnoreCase)))
                            throw new InvalidOperationException(L.T("O endereço de download retornado não pertence ao GitHub."));
                        using (var source = await response.Content.ReadAsStreamAsync())
                        using (var output = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true)) {
                            byte[] buffer = new byte[81920]; long total = 0; int count;
                            while ((count = await source.ReadAsync(buffer, 0, buffer.Length, timeout.Token)) > 0) {
                                total += count;
                                if (total > release.Size) throw new InvalidOperationException(L.T("O tamanho do arquivo não corresponde à release."));
                                await output.WriteAsync(buffer, 0, count, timeout.Token);
                            }
                            if (total != release.Size) throw new InvalidOperationException(L.T("O download ficou incompleto."));
                        }
                    }
                }
                string actual;
                using (var sha = SHA256.Create()) using (var input = File.OpenRead(file))
                    actual = BitConverter.ToString(sha.ComputeHash(input)).Replace("-", "");
                if (!string.Equals(actual, release.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException(L.T("A verificação de integridade falhou. O arquivo não será utilizado."));
                token.ThrowIfCancellationRequested();
                return file;
            } catch { try { File.Delete(file); Directory.Delete(folder); } catch { } throw; }
        }
    }

    public partial class Form1
    {
        private readonly bool portableMode = ReleaseUpdates.IsPortable();
        private readonly CancellationTokenSource updateLifetime = new CancellationTokenSource();
        private bool checkingUpdates, refreshingStartup, downloadingUpdate, updatePromptOpen;
        private ReleaseInfo availableRelease;
        private CheckBox startupCheck, automaticUpdatesCheck;
        private Label updateStatus;
        private Button checkUpdatesButton, downloadUpdateButton;
        private LinkLabel updateNotice;

        private void BuildApplicationPreferences(FlowLayoutPanel flow)
        {
            startupCheck = new CheckBox { Text = L.T("Iniciar com o Windows"), ForeColor = StudioTheme.Text, Size = new Size(580, 40) };
            flow.Controls.Add(startupCheck);
            startupCheck.CheckedChanged += (s, e) => {
                if (refreshingStartup) return;
                try { WindowsStartup.SetEnabled(startupCheck.Checked); }
                catch (Exception) { RefreshStartupPreference(); updateStatus.Text = L.T("Não foi possível alterar a inicialização com o Windows."); }
            };
            automaticUpdatesCheck = new CheckBox { Text = L.T("Verificar atualizações automaticamente ao abrir"), Checked = options.CheckUpdatesOnStartup, ForeColor = StudioTheme.Text, Size = new Size(580, 40) };
            automaticUpdatesCheck.CheckedChanged += (s,e) => { options.CheckUpdatesOnStartup = automaticUpdatesCheck.Checked; SavePreferences(); };
            flow.Controls.Add(automaticUpdatesCheck);
            var actions = new FlowLayoutPanel { Size = new Size(580, 48), WrapContents = false };
            checkUpdatesButton = new StudioButton { Width = 240 };
            StudioTheme.Button(checkUpdatesButton, L.T("Verificar atualizações agora"));
            checkUpdatesButton.Click += async (s, e) => await CheckForUpdatesAsync(true);
            downloadUpdateButton = new StudioButton { Width = 200, Visible = false };
            StudioTheme.Button(downloadUpdateButton, L.T("Ver atualização"), true);
            downloadUpdateButton.Click += (s, e) => ShowUpdatePrompt();
            actions.Controls.AddRange(new Control[] { checkUpdatesButton, downloadUpdateButton }); flow.Controls.Add(actions);
            updateStatus = StudioTheme.Label(L.T("Versão ") + ReleaseUpdates.Current.ToString(3) + (portableMode ? L.T(" · Portátil. Atualizações em ZIP; mantenha a pasta no mesmo local para iniciar com o Windows.") : L.T(" · Instalada. Você escolhe quando baixar e instalar.")), 9);
            updateStatus.Dock = DockStyle.None; updateStatus.Size = new Size(580, 60); updateStatus.ForeColor = StudioTheme.Muted; flow.Controls.Add(updateStatus);
            RefreshStartupPreference();
        }
        private void RefreshStartupPreference()
        {
            refreshingStartup = true;
            try { startupCheck.Checked = WindowsStartup.Enabled(); startupCheck.Enabled = true; }
            catch (Exception) { startupCheck.Enabled = false; updateStatus.Text = L.T("Não foi possível consultar a inicialização com o Windows."); }
            finally { refreshingStartup = false; }
        }
        private async Task CheckForUpdatesAsync(bool manual)
        {
            if (checkingUpdates || downloadingUpdate || IsDisposed) return;
            checkingUpdates = true; checkUpdatesButton.Enabled = false;
            updateStatus.Text = L.T("Consultando atualizações no GitHub…");
            try {
                var latest = await ReleaseUpdates.LatestAsync(portableMode, updateLifetime.Token);
                if (IsDisposed || updateLifetime.IsCancellationRequested || (!manual && !options.CheckUpdatesOnStartup)) return;
                bool available = latest != null && latest.Version > ReleaseUpdates.Current;
                availableRelease = available ? latest : null;
                downloadUpdateButton.Visible = available;
                updateStatus.Text = available ? L.T("Nova versão disponível: ") + latest.Version.ToString(3) + L.T(". Clique em Ver atualização para baixar.")
                    : latest == null ? L.T("Nenhuma versão estável publicada foi encontrada.") : L.T("Você está usando a versão mais recente disponível para esta instalação (") + ReleaseUpdates.Current.ToString(3) + ").";
                updateNotice.Text = available ? L.T("Nova versão ") + latest.Version.ToString(3) + L.T(" disponível — clique para baixar") : L.T("Sua voz. Seu canal. Do seu jeito.");
                updateNotice.LinkArea = available ? new LinkArea(0, updateNotice.Text.Length) : new LinkArea(0, 0);
                if (available && (manual || (Visible && WindowState != FormWindowState.Minimized))) ShowUpdatePrompt();
            } catch (Exception ex) {
                if (!IsDisposed && !updateLifetime.IsCancellationRequested)
                    updateStatus.Text = ex is InvalidOperationException ? ex.Message : L.T("Não foi possível consultar o GitHub. Verifique a conexão e tente novamente.");
            } finally {
                checkingUpdates = false;
                if (!IsDisposed && !updateLifetime.IsCancellationRequested) checkUpdatesButton.Enabled = true;
            }
        }
        private void ShowUpdatePrompt()
        {
            if (availableRelease == null || downloadingUpdate || updatePromptOpen || IsDisposed) return;
            var release = availableRelease;
            updatePromptOpen = true;
            try {
                using (var dialog = new Form { Text = L.T("Atualização disponível · TTS 4K"), ClientSize = new Size(730, 210), BackColor = StudioTheme.Background, ForeColor = StudioTheme.Text, Font = new Font("Segoe UI", 10), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false }) {
                    var label = StudioTheme.Label(L.T("A versão ") + release.Version.ToString(3) + L.T(" está disponível.\n") + (release.Portable ? L.T("Baixe o ZIP e extraia em uma pasta nova. O TTS continuará aberto.") : L.T("Baixar e instalar encerra o TTS e interrompe o áudio e a fila de resgates.")) + L.T("\nNão me notificar novamente desativa a consulta automática ao abrir."));
                    label.Dock = DockStyle.None; label.SetBounds(20, 15, 690, 100); dialog.Controls.Add(label);
                    var download = new StudioButton(); StudioTheme.Button(download, release.Portable ? L.T("Baixar versão portátil") : L.T("Baixar e instalar"), true); download.SetBounds(20, 145, 230, 44); download.DialogResult = DialogResult.Yes;
                    var ignore = new StudioButton(); StudioTheme.Button(ignore, L.T("Ignorar")); ignore.SetBounds(260, 145, 120, 44); ignore.DialogResult = DialogResult.Cancel;
                    var never = new StudioButton(); StudioTheme.Button(never, L.T("Não me notificar novamente")); never.SetBounds(390, 145, 320, 44); never.DialogResult = DialogResult.No;
                    dialog.Controls.AddRange(new Control[] { download, ignore, never }); dialog.CancelButton = ignore;
                    var result = dialog.ShowDialog(settingsForm.Visible ? (IWin32Window)settingsForm : this);
                    if (result == DialogResult.No) automaticUpdatesCheck.Checked = false;
                    else if (result == DialogResult.Yes) BeginUpdateInstall(release);
                }
            } finally { updatePromptOpen = false; }
        }
        private async void BeginUpdateInstall(ReleaseInfo release)
        {
            if (downloadingUpdate) return;
            string portableDestination = null;
            if (release.Portable) {
                using (var save = new SaveFileDialog { Title = L.T("Salvar versão portátil"), Filter = L.T("Arquivo ZIP (*.zip)|*.zip"), FileName = "TTS-4K-" + release.Version.ToString(3) + "-Portable.zip", DefaultExt = "zip", AddExtension = true, OverwritePrompt = true }) {
                    if (save.ShowDialog(settingsForm.Visible ? (IWin32Window)settingsForm : this) != DialogResult.OK) return;
                    portableDestination = save.FileName;
                }
            }
            downloadingUpdate = true; checkUpdatesButton.Enabled = downloadUpdateButton.Enabled = false;
            updateStatus.Text = release.Portable ? L.T("Baixando ZIP portátil e conferindo SHA-256…") : L.T("Baixando instalador e conferindo SHA-256…");
            updateNotice.Text = L.T("Baixando atualização…"); updateNotice.LinkArea = new LinkArea(0, 0);
            string installer = null;
            try {
                installer = await ReleaseUpdates.DownloadAsync(release, updateLifetime.Token);
                if (IsDisposed || updateLifetime.IsCancellationRequested) return;
                if (release.Portable) {
                    string staging = portableDestination + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    try {
                        File.Copy(installer, staging, false);
                        if (File.Exists(portableDestination)) File.Replace(staging, portableDestination, null);
                        else File.Move(staging, portableDestination);
                    } finally { if (File.Exists(staging)) File.Delete(staging); }
                    try { File.Delete(installer); Directory.Delete(Path.GetDirectoryName(installer)); } catch { }
                    installer = null;
                    updateStatus.Text = L.T("ZIP portátil salvo. Extraia em uma pasta nova e feche esta versão antes de abrir a nova.");
                    updateNotice.Text = L.T("Versão portátil baixada — extraia o ZIP para atualizar");
                    MessageBox.Show(settingsForm.Visible ? (IWin32Window)settingsForm : this,
                        L.T("ZIP salvo em:\n") + portableDestination + L.T("\n\nExtraia em uma pasta nova. Feche o TTS atual antes de abrir o novo executável. As configurações e o histórico continuam no perfil deste usuário do Windows. Se usa Iniciar com o Windows, reative a opção na nova pasta."),
                        L.T("Versão portátil baixada · TTS 4K"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Wait for this process to exit before the installer checks for a running TTS.
                // Literal paths are quoted for PowerShell; no downloaded code enters the script.
                string quoted = "'" + installer.Replace("'", "''") + "'";
                string script = "$ErrorActionPreference='Stop'; $installerPath=" + quoted + "; " +
                    "$appProcess=Get-Process -Id " + Process.GetCurrentProcess().Id + " -ErrorAction SilentlyContinue; " +
                    "if ($appProcess -and !$appProcess.WaitForExit(60000)) { exit 1 }; " +
                    "try { Start-Process -FilePath $installerPath -Wait } finally { Remove-Item -LiteralPath $installerPath -Force -ErrorAction SilentlyContinue; " +
                    "Remove-Item -LiteralPath (Split-Path -Parent $installerPath) -ErrorAction SilentlyContinue }";
                string powershell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"WindowsPowerShell\v1.0\powershell.exe");
                Process.Start(new ProcessStartInfo(powershell, "-NoProfile -NonInteractive -EncodedCommand " + Convert.ToBase64String(Encoding.Unicode.GetBytes(script))) { UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden });
                exitRequested = true; Close();
            } catch (Exception ex) {
                if (installer != null) { try { File.Delete(installer); Directory.Delete(Path.GetDirectoryName(installer)); } catch { } }
                if (!IsDisposed && !updateLifetime.IsCancellationRequested) {
                    updateStatus.Text = ex is InvalidOperationException ? ex.Message : L.T("Não foi possível baixar ou iniciar a atualização. Tente novamente.");
                    updateNotice.Text = L.T("Atualização não instalada — clique para tentar novamente");
                    updateNotice.LinkArea = new LinkArea(0, updateNotice.Text.Length);
                    MessageBox.Show(settingsForm.Visible ? (IWin32Window)settingsForm : this, updateStatus.Text, L.T("Atualização · TTS 4K"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } finally {
                downloadingUpdate = false;
                if (!IsDisposed && !updateLifetime.IsCancellationRequested) checkUpdatesButton.Enabled = downloadUpdateButton.Enabled = true;
            }
        }
        private void OpenUpdatePage()
        {
            try { Process.Start(new ProcessStartInfo(ReleaseUpdates.ReleasesUrl) { UseShellExecute = true }); }
            catch (Exception) { updateStatus.Text = L.T("Não foi possível abrir o navegador. Acesse github.com/Brayman4k/TTS/releases/latest."); }
        }
    }
}
