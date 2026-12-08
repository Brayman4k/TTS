using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Cloud.TextToSpeech.V1;
using Grpc.Core;
using Grpc.Auth;
using Google.Api.Gax.Grpc;
using TTS.Properties;

namespace TTS
{
    public partial class Form1 : Form
    {
        private readonly WavePlayer falador = new WavePlayer();
        private byte[] lastAudio;
        private readonly Label credentialStatus = new Label();
        private readonly Button configureButton = new StudioButton();
        private readonly Button removeButton = new StudioButton();
        private readonly Button refreshButton = new StudioButton();
        private readonly ComboBox providerBox = new ComboBox();
        private readonly ComboBox voiceBox = new ComboBox();
        private readonly ComboBox modelBox = new ComboBox();
        private readonly Label modelLabel = new Label();
        private readonly SpeechOptions options = SpeechOptions.Load();
        private CancellationTokenSource operation;
        private bool busy;
        private bool binding;
        private int playbackGeneration;
        private string autoText, autoUser;
        private bool IsEleven { get { return (string)providerBox.SelectedItem == "ElevenLabs"; } }
        private bool HasCredential { get { return IsEleven ? ElevenCredentialStore.Exists : CredentialStore.Exists; } }
        private string Language { get { return (comboBox1.SelectedItem as SpeechChoice)?.Id ?? "pt-BR"; } }
        private string VoiceKey { get { return IsEleven ? "ElevenLabs" : "Google Cloud/" + Language; } }
        private static Google.Api.Gax.Grpc.CallSettings CallSettings(CancellationToken token)
        {
            return Google.Api.Gax.Grpc.CallSettings.FromCancellationToken(token).WithExpiration(
                Google.Api.Gax.Expiration.FromTimeout(TimeSpan.FromSeconds(45)));
        }
        public Form1()
        {
            L.Initialize(options.UiLanguage);
            StudioTheme.SetLight(options.LightTheme);
            InitializeComponent();
            BuildInterface();
            providerBox.SelectedIndexChanged += async (sender, e) => { SaveOptions(false); await LoadVoicesAsync(); };
            comboBox1.SelectedIndexChanged += async (sender, e) => { SaveOptions(false); if (!IsEleven) await LoadVoicesAsync(); };
            voiceBox.SelectedIndexChanged += (sender, e) => { SaveOptions(); RefreshSummary(); };
            modelBox.SelectedIndexChanged += (sender, e) => { if (!binding) SaveOptions(); };
            refreshButton.Click += async (sender, e) => await LoadVoicesAsync();
            configureButton.Click += ConfigureCredentials;
            removeButton.Click += RemoveCredentials;
            Shown += async (sender, e) => {
                if (autoText == null && options.StartMinimized && options.MinimizeToTray) HideToTray();
                Task updateCheck = autoText == null && options.CheckUpdatesOnStartup ? CheckForUpdatesAsync(false) : Task.CompletedTask;
                Task twitchRestore = autoText == null ? ConnectTwitch(false) : Task.CompletedTask;
                await LoadVoicesAsync();
                await twitchRestore;
                await updateCheck;
                if (autoText != null && !IsDisposed) await SpeakAsync(autoText, autoUser);
            };
            UpdateControls();
        }
        public Form1(string texto, string usuario, string lingua) : this()
        {
            richTextBox1.Text = autoText = texto;
            textBoxUsername.Text = autoUser = usuario;
            // Constructor runs before Shown; suppress selection events while applying CLI language.
            binding = true;
            SelectSpeechLanguage(lingua);
            binding = false;
        }
        private void AddLabel(string text, int x, int y)
        { var label = new Label { Text = text, ForeColor = StudioTheme.Text }; label.SetBounds(x, y, 180, 20); Controls.Add(label); }
        private void SaveOptions(bool selections = true)
        {
            if (binding || busy) return;
            options.Provider = providerBox.Text;
            options.Language = Language;
            var voice = voiceBox.SelectedItem as SpeechChoice;
            if (selections && voice != null) options.Voices[VoiceKey] = voice.Id;
            var model = modelBox.SelectedItem as SpeechChoice;
            if (selections && model != null) options.ElevenModel = model.Id;
            try { options.Save(); }
            catch (Exception) { credentialStatus.Text = L.T("Não foi possível salvar sua seleção. Confira as permissões do perfil."); }
        }
        private void UpdateControls()
        {
            bool eleven = IsEleven;
            providerBox.Enabled = configureButton.Enabled = !busy;
            comboBox1.Enabled = !busy && !eleven;
            comboBox1.Visible = !eleven;
            if(googleLanguageLabel!=null)googleLanguageLabel.Visible=!eleven;
            if(voiceSettingsGrid!=null){voiceSettingsGrid.RowStyles[2].Height=eleven?0:43;voiceSettingsGrid.RowStyles[4].Height=eleven?43:0;}
            voiceBox.Enabled = modelBox.Enabled = !busy;
            modelBox.Visible = modelLabel.Visible = eleven;
            refreshButton.Enabled = !busy && HasCredential;
            removeButton.Enabled = !busy && HasCredential;
            buttonFalar.Enabled = !busy;
            RefreshSummary();
            RefreshPlayback();
            configureButton.Text = eleven ? L.T("Configurar ElevenLabs...") : L.T("Configurar Google Cloud...");
        }
        private async Task LoadVoicesAsync()
        {
            if (busy || binding || IsDisposed) return;
            binding = true;
            voiceBox.Items.Clear(); modelBox.Items.Clear();
            binding = false;
            UpdateControls();
            if (!HasCredential) { credentialStatus.Text = L.T("Configure a chave do provedor selecionado para carregar as vozes."); return; }
            busy = true; UpdateControls();
            operation = new CancellationTokenSource();
            credentialStatus.Text = L.T("Carregando vozes da API...");
            try
            {
                System.Collections.Generic.List<SpeechChoice> voices;
                System.Collections.Generic.List<SpeechChoice> models = null;
                if (IsEleven)
                {
                    using (var client = new ElevenLabsClient())
                    {
                        string key = ElevenCredentialStore.Load();
                        voices = await client.VoicesAsync(key, operation.Token);
                        models = await client.ModelsAsync(key, operation.Token);
                    }
                }
                else
                {
                    string language = Language;
                    var credential = CredentialStore.Load();
                    var token = operation.Token;
                    voices = await Task.Run(() => {
                        var client = new TextToSpeechClientBuilder { ChannelCredentials = credential.ToChannelCredentials() }.Build();
                        return client.ListVoices(new ListVoicesRequest { LanguageCode = language }, CallSettings(token)).Voices
                            .Select(v => new SpeechChoice { Id = v.Name, Name = v.Name + " · " + v.SsmlGender }).ToList();
                    });
                }
                if (IsDisposed || Disposing || operation.IsCancellationRequested) return;
                binding = true;
                voiceBox.Items.AddRange(voices.OrderBy(v => v.Name).Cast<object>().ToArray());
                string saved; options.Voices.TryGetValue(VoiceKey, out saved);
                voiceBox.SelectedItem = voices.FirstOrDefault(v => v.Id == saved);
                if (models != null) {
                    modelBox.Items.AddRange(models.Cast<object>().ToArray());
                    modelBox.SelectedItem = models.FirstOrDefault(m => m.Id == options.ElevenModel);
                }
                credentialStatus.Text = voices.Count == 0 ? L.T("A API não retornou vozes para esta conta/idioma.")
                    : L.T("Vozes carregadas. Selecione a voz") + (IsEleven ? L.T(" e o modelo") : "") + L.T(" e clique em Falar. O uso pode consumir créditos.");
            }
            catch (Exception ex) { ShowError(ex); }
            finally {
                binding = false; busy = false;
                operation.Dispose(); operation = null;
                if (!IsDisposed && !Disposing) UpdateControls();
            }
        }
        private async void ConfigureCredentials(object sender, EventArgs e)
        {
            try {
                if (IsEleven)
                {
                    using (var dialog = new Form { Text = L.T("Chave ElevenLabs"), BackColor = StudioTheme.Background, ForeColor = StudioTheme.Text, Font = new Font("Segoe UI", 10), ClientSize = new Size(680, 200), FormBorderStyle = FormBorderStyle.FixedDialog, StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false })
                    using (var input = new TextBox { UseSystemPasswordChar = true, BackColor = StudioTheme.Surface, ForeColor = StudioTheme.Text, BorderStyle = BorderStyle.FixedSingle })
                    {
                        var label = new Label { Text = L.T("Cole sua API key. Ela será salva com proteção do Windows."), AutoSize = false, Size = new Size(650, 50), Location = new Point(12, 15) };
                        input.SetBounds(12, 75, 650, 25);
                        var save = new StudioButton { Text = L.T("Salvar"), SingleLineText = true, DialogResult = DialogResult.OK }; save.SetBounds(310, 140, 168, 42);
                        var cancel = new StudioButton { Text = L.T("Cancelar"), SingleLineText = true, DialogResult = DialogResult.Cancel }; cancel.SetBounds(490, 140, 172, 42);
                        StudioTheme.Button(save, L.T("Salvar"), true); StudioTheme.Button(cancel, L.T("Cancelar"));
                        dialog.Controls.AddRange(new Control[] { label, input, save, cancel });
                        dialog.AcceptButton = save; dialog.CancelButton = cancel;
                        if (dialog.ShowDialog(settingsForm.Visible ? settingsForm : this) != DialogResult.OK) return;
                        ElevenCredentialStore.Save(input.Text);
                        input.Clear();
                    }
                }
                else using (var dialog = new OpenFileDialog { Title = L.T("Chave JSON de conta de serviço Google Cloud"), Filter = L.T("Chave Google Cloud (*.json)|*.json") })
                {
                    if (dialog.ShowDialog(settingsForm.Visible ? settingsForm : this) != DialogResult.OK) return;
                    CredentialStore.Import(dialog.FileName);
                }
                await LoadVoicesAsync();
            } catch (Exception) { MessageBox.Show(this, L.T("Não foi possível salvar a chave. Confira o formato e as permissões do perfil. A configuração anterior foi preservada."), L.T("Configuração"), MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void RemoveCredentials(object sender, EventArgs e)
        {
            try {
                if (IsEleven) ElevenCredentialStore.Remove(); else CredentialStore.Remove();
                binding = true; voiceBox.Items.Clear(); modelBox.Items.Clear(); binding = false;
                UpdateControls(); credentialStatus.Text = L.T("Chave local removida. Para revogá-la, use o painel do provedor.");
            } catch (Exception) { MessageBox.Show(this, L.T("Não foi possível remover a chave local. Confira as permissões do perfil."), "TTS 4K"); }
        }
        private async Task SpeakAsync(string texto, string usuario)
        {
            if (busy || String.IsNullOrWhiteSpace(texto)) return;
            var voice = voiceBox.SelectedItem as SpeechChoice;
            var model = modelBox.SelectedItem as SpeechChoice;
            if (!HasCredential || voice == null || (IsEleven && model == null)) {
                MessageBox.Show(this, L.T("Configure o provedor, atualize as vozes e selecione uma voz") + (IsEleven ? L.T(" e um modelo.") : "."), L.T("Configuração necessária")); return;
            }
            falador.Stop();
            SaveOptions(); busy = true; UpdateControls();
            int generation = ++playbackGeneration;
            operation = new CancellationTokenSource();
            credentialStatus.Text = L.T("Gerando áudio...");
            try {
                string text = (String.IsNullOrEmpty(usuario) ? "" : usuario + SpeechNamePrefix()) + texto;
                byte[] wav;
                if (IsEleven) {
                    using (var client = new ElevenLabsClient())
                        wav = await client.SpeakAsync(ElevenCredentialStore.Load(), voice.Id, model.Id, text, 0, operation.Token);
                } else {
                    string language = Language; int volume = 0;
                    var credential = CredentialStore.Load(); var token = operation.Token;
                    wav = await Task.Run(() => {
                        var client = new TextToSpeechClientBuilder { ChannelCredentials = credential.ToChannelCredentials() }.Build();
                        return client.SynthesizeSpeech(new SynthesisInput { Text = text },
                            new VoiceSelectionParams { LanguageCode = language, Name = voice.Id },
                            new AudioConfig { AudioEncoding = AudioEncoding.Linear16, VolumeGainDb = volume }, CallSettings(token)).AudioContent.ToByteArray();
                    });
                }
                if (IsDisposed || Disposing || generation != playbackGeneration) return;
                lastAudio = wav;
                string historyNotice = RememberAudio(wav, text, providerBox.Text, voice.Name);
                falador.Play(wav, options.Muted ? 0 : options.VolumePercent);
                RefreshPlayback();
                credentialStatus.Text = L.T("Áudio gerado com ") + providerBox.Text + "." + historyNotice;
            } catch (Exception ex) { ShowError(ex); }
            finally {
                busy = false; operation.Dispose(); operation = null;
                if (!IsDisposed && !Disposing) UpdateControls();
            }
        }
        private void ShowError(Exception ex)
        {
            if (IsDisposed || Disposing) return;
            if(processingRedemption){queuePaused=true;RefreshQueue();}
            string message;
            var rpc = ex as RpcException;
            if (ex is OperationCanceledException || (rpc != null && rpc.StatusCode == StatusCode.Cancelled))
                message = L.T("Operação cancelada ou tempo limite atingido. Uma geração já aceita pode consumir créditos.");
            else if (ex is SpeechApiException) message = ex.Message;
            else if (rpc != null) {
                switch (rpc.StatusCode) {
                    case StatusCode.Unauthenticated: message = L.T("Google Cloud: chave recusada. Confira a chave e o relógio do Windows."); break;
                    case StatusCode.PermissionDenied: message = L.T("Google Cloud: confira a API, o faturamento e as permissões."); break;
                    case StatusCode.ResourceExhausted: message = L.T("Google Cloud: cota esgotada. Confira os limites da conta."); break;
                    case StatusCode.InvalidArgument: message = L.T("Google Cloud: voz, idioma ou texto não aceito. Atualize as vozes ou tente outra voz."); break;
                    default: message = L.T("Não foi possível acessar o Google Cloud. Confira a conexão e tente novamente."); break;
                }
            } else message = L.T("Não foi possível concluir a operação. Confira a chave, a conexão e o dispositivo de áudio.");
            credentialStatus.Text = message;
            if (ex is SpeechApiException && !processingRedemption && settingsForm != null && settingsForm.Visible)
                MessageBox.Show(settingsForm, message + L.T("\n\nUse Ctrl+C nesta janela para copiar o erro."), L.T("ElevenLabs · detalhes do erro"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private async void buttonFalar_Click(object sender, EventArgs e) { await SpeakAsync(richTextBox1.Text, textBoxUsername.Text); }
        private void buttonParar_Click(object sender, EventArgs e) {
            queuePaused=true;RefreshQueue();
            updateLifetime.Cancel();
            ++playbackGeneration; if (operation != null) operation.Cancel(); falador.Stop();
            RefreshPlayback();
            credentialStatus.Text = L.T("Reprodução interrompida. Uma geração já aceita pode consumir créditos.");
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            updateLifetime.Cancel();
            ++playbackGeneration; if (operation != null) operation.Cancel();
            if(twitchOperation!=null)twitchOperation.Cancel();
            if(twitch!=null)twitch.Dispose();
            falador.Dispose();
            playbackTimer.Stop(); playbackTimer.Dispose();
            trayIcon.Visible = false; trayIcon.Dispose();
            settingsForm.Dispose();
            if(historyForm!=null)historyForm.Dispose();
            SavePreferences();
        }
        private void slideVolume_ValueChanged(object sender, EventArgs e) { }
        // Moving the slider must never trigger a paid API request.
        private void slideVolume_MouseUp(object sender, MouseEventArgs e) { }
    }
}
