using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Cloud.TextToSpeech.V1;
using Grpc.Core;
using Grpc.Auth;
using TTS.Properties;

namespace TTS
{
    public partial class Form1 : Form
    {
        private readonly System.Media.SoundPlayer falador = new System.Media.SoundPlayer();
        private MemoryStream audio;
        private readonly Label credentialStatus = new Label();
        private readonly Button configureButton = new Button();
        private readonly Button removeButton = new Button();
        private bool speaking;
        private int playbackGeneration;

        public Form1()
        {
            InitializeComponent();
            WindowState = FormWindowState.Normal;
            slideVolume.Value = Math.Max(-20, Math.Min(0, Settings.Default.VolumeTTS));
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedItem = "Portugues-BR";
            ClientSize = new Size(520, 380);
            MinimumSize = new Size(536, 419);
            configureButton.Text = "Configurar Google Cloud...";
            configureButton.SetBounds(12, 308, 230, 30);
            configureButton.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            configureButton.UseVisualStyleBackColor = true;
            configureButton.Click += ConfigureCredentials;
            removeButton.Text = "Remover chave";
            removeButton.SetBounds(252, 308, 150, 30);
            removeButton.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            removeButton.UseVisualStyleBackColor = true;
            removeButton.Click += RemoveCredentials;
            credentialStatus.SetBounds(12, 345, 495, 28);
            credentialStatus.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            credentialStatus.ForeColor = Color.White;
            Controls.Add(configureButton);
            Controls.Add(removeButton);
            Controls.Add(credentialStatus);
            richTextBox1.SetBounds(12, 12, 496, 180);
            slideVolume.SetBounds(355, 198, 151, 45);
            comboBox1.SetBounds(12, 252, 150, 24);
            comboBox1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            buttonFalar.SetBounds(352, 252, 75, 28);
            buttonParar.SetBounds(433, 252, 75, 28);
            RefreshCredentialStatus();
        }

        public Form1(string texto, string usuario, string lingua) : this()
        {
            richTextBox1.Text = texto;
            textBoxUsername.Text = usuario;
            if (comboBox1.Items.Contains(lingua)) comboBox1.SelectedItem = lingua;
            Shown += async (sender, e) => await SpeakAsync(texto, usuario, lingua);
        }

        private void RefreshCredentialStatus()
        {
            credentialStatus.Text = CredentialStore.Exists
                ? "Chave salva neste usuário do Windows. Use Falar para testar."
                : "Selecione sua chave JSON em Configurar Google Cloud.";
            removeButton.Enabled = CredentialStore.Exists && !speaking;
        }

        private void ConfigureCredentials(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Selecione sua chave JSON de conta de serviço";
                dialog.Filter = "Chave Google Cloud (*.json)|*.json";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    CredentialStore.Import(dialog.FileName);
                    RefreshCredentialStatus();
                    MessageBox.Show(this, "Chave salva com proteção do Windows. Digite um texto e clique em Falar para testar a conexão.", "Google Cloud");
                }
                catch (Exception)
                {
                    MessageBox.Show(this, "Não foi possível importar a chave. Selecione um JSON válido de conta de serviço do Google Cloud e verifique a permissão de acesso ao arquivo. A configuração anterior foi preservada.", "Chave não importada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void RemoveCredentials(object sender, EventArgs e)
        {
            try { CredentialStore.Remove(); RefreshCredentialStatus(); }
            catch (Exception) { MessageBox.Show(this, "Não foi possível remover a configuração local. Verifique as permissões do perfil do Windows.", "Google Cloud"); }
        }

        private async Task SpeakAsync(string texto, string usuario, string lingua)
        {
            if (speaking || String.IsNullOrWhiteSpace(texto)) return;
            if (!CredentialStore.Exists)
            {
                MessageBox.Show(this, "Antes de gerar áudio, clique em Configurar Google Cloud e selecione sua chave JSON.", "Configure sua chave");
                return;
            }
            speaking = true;
            int generation = ++playbackGeneration;
            buttonFalar.Enabled = configureButton.Enabled = removeButton.Enabled = false;
            try
            {
                var credential = CredentialStore.Load();
                string language = lingua == "Espanhol" ? "es-ES" : lingua == "Portugues-PT" ? "pt-PT" : lingua == "Ingles" ? "en-US" : "pt-BR";
                int volume = slideVolume.Value;
                byte[] wav = await Task.Run(() =>
                {
                    var client = new TextToSpeechClientBuilder { ChannelCredentials = credential.ToChannelCredentials() }.Build();
                    var response = client.SynthesizeSpeech(new SynthesisInput
                    { Text = (String.IsNullOrEmpty(usuario) ? "" : usuario + " falou: ") + texto },
                        new VoiceSelectionParams { LanguageCode = language, Name = language + "-Wavenet-C" },
                        new AudioConfig { AudioEncoding = AudioEncoding.Linear16, VolumeGainDb = volume },
                        Google.Api.Gax.Grpc.CallSettings.FromExpiration(Google.Api.Gax.Expiration.FromTimeout(TimeSpan.FromSeconds(30))));
                    return response.AudioContent.ToByteArray();
                });
                if (IsDisposed || Disposing || generation != playbackGeneration) return;
                falador.Stop();
                if (audio != null) audio.Dispose();
                audio = new MemoryStream(wav);
                falador.Stream = audio;
                falador.Play();
                credentialStatus.Text = "Conexão confirmada. Áudio gerado com sua conta Google Cloud.";
            }
            catch (RpcException ex)
            {
                if (IsDisposed || Disposing) return;
                string message;
                switch (ex.StatusCode)
                {
                    case StatusCode.Unauthenticated: message = "Chave recusada. Importe uma chave válida e verifique data e hora do Windows."; break;
                    case StatusCode.PermissionDenied: message = "Acesso negado. Confira a API Text-to-Speech, o faturamento e as permissões no projeto da sua chave."; break;
                    case StatusCode.ResourceExhausted: message = "Cota esgotada. Confira os limites e o faturamento do seu projeto Google Cloud."; break;
                    case StatusCode.InvalidArgument: message = "Texto ou voz não aceitos. Tente um texto menor ou outro idioma."; break;
                    default: message = "Não foi possível acessar o Google Cloud. Confira a internet e tente novamente."; break;
                }
                MessageBox.Show(this, message, "Não foi possível gerar áudio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, "Não foi possível gerar ou reproduzir o áudio. Importe novamente sua chave e confira a conexão e o dispositivo de som.", "TTS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                speaking = false;
                if (!IsDisposed && !Disposing)
                {
                    buttonFalar.Enabled = configureButton.Enabled = true;
                    removeButton.Enabled = CredentialStore.Exists;
                }
            }
        }

        private async void buttonFalar_Click(object sender, EventArgs e)
        { await SpeakAsync(richTextBox1.Text, textBoxUsername.Text, Convert.ToString(comboBox1.SelectedItem)); }
        private void buttonParar_Click(object sender, EventArgs e) { ++playbackGeneration; falador.Stop(); }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            ++playbackGeneration;
            falador.Stop(); falador.Dispose();
            if (audio != null) audio.Dispose();
            Settings.Default.VolumeTTS = slideVolume.Value;
            try { Settings.Default.Save(); } catch (Exception) { }
        }
        private void slideVolume_ValueChanged(object sender, EventArgs e) { }
        private async void slideVolume_MouseUp(object sender, MouseEventArgs e)
        { await SpeakAsync(richTextBox1.Text, textBoxUsername.Text, Convert.ToString(comboBox1.SelectedItem)); }
    }
}


