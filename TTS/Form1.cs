using System;
using System.Windows.Forms;
using System.Speech;
using System.Speech.Synthesis;
using Google.Cloud.TextToSpeech.V1;
using System.IO;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using System.Threading;
using TTS.Properties;

namespace TTS
{
    public partial class Form1 : Form
    {
        SpeechSynthesizer Speaker = new SpeechSynthesizer();
        System.Media.SoundPlayer falador = new System.Media.SoundPlayer();
        bool logado = PegarCredenciaisGoogle();


        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Normal;
            this.slideVolume.Value = int.Parse(Settings.Default["VolumeTTS"].ToString());
        }

        void SampleFunction()
        {
            // Gets executed on a seperate thread and 
            // doesn't block the UI while sleeping
            for (int i = 0; i < 5; i++)
            {
                AppendTextBox("   ");
                Thread.Sleep(6000);
            }
        }
        public void AppendTextBox(string value)
        {
            if (InvokeRequired)
            {
                this.Invoke(new Action<string>(AppendTextBox), new object[] { value });
                return;
            }
            richTextBox1.Text += value;
        }

        public Form1(string Texto, string Usuario, string Lingua)
        {
            InitializeComponent();
            this.slideVolume.Value = int.Parse(Settings.Default["VolumeTTS"].ToString());
            //this.comboBox1.SelectedItem = Lingua;

            new Thread(SampleFunction).Start();
            if (Texto != "")
            {
                //Speaker.SpeakAsync(Usuario + " mandou, " + Texto);

                FalarGoogle(Texto, Usuario, Lingua);
            }
        }


        //public Form1(string Texto, string Usuario, bool mensagemNova)
        //{
        //    //InitializeComponent();

        //    //if (mensagemNova)
        //    //{
        //    //    Usuario = textBoxUsername.Text;
        //    //}

        //    if (Texto != "")
        //    {
        //        //Speaker.SpeakAsync(Usuario + " mandou, " + Texto);

        //        FalarGoogle(Texto, Usuario);
        //    }
        //}

        public void FalarGoogle(string Texto, string Usuario, string Lingua)
        {
            AuthImplicit("tts-325012");

            TextToSpeechClient client = TextToSpeechClient.Create();
            SynthesizeSpeechResponse response = client.SynthesizeSpeech(
                new SynthesisInput()
                {
                    Text = (Usuario == "" ? "" : Usuario + " falou: ") + Texto
                },
                new VoiceSelectionParams()
                {
                    LanguageCode = (Lingua.Contains("Portugues-BR") ? "pt-BR" : Lingua.Contains("Espanhol") ? "es-ES" : Lingua.Contains("Portugues-PT") ? "pt-PT" : Lingua.Contains("Ingles") ? "en-US" : "pt-BR"),
                    Name = (Lingua.Contains("Portugues-BR") ? "pt-BR-Wavenet-C" : Lingua.Contains("Espanhol") ? "es-ES-Wavenet-C" : Lingua.Contains("Portugues-PT") ? "pt-PT-Wavenet-C" : Lingua.Contains("Ingles") ? "en-US-Wavenet-C" : "pt-BR-Wavenet-C")
                },
                new AudioConfig()
                {
                    AudioEncoding = AudioEncoding.Linear16,
                    VolumeGainDb = slideVolume.Value
                }
            );

            string speechFile = Path.Combine(Directory.GetCurrentDirectory(), "sample.wav");

            File.WriteAllBytes(speechFile, response.AudioContent.ToByteArray());

            //Process.Start(speechFile);
            falador.SoundLocation = speechFile;
            falador.Play();

        }


        private void buttonFalar_Click(object sender, EventArgs e)
        {
            //Speaker.SpeakAsync(richTextBox1.Text);            
            FalarGoogle(richTextBox1.Text, textBoxUsername.Text, comboBox1.SelectedItem.ToString());
        }

        private void buttonParar_Click(object sender, EventArgs e)
        {
            //Speaker.SpeakAsyncCancelAll();
            falador.Stop();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            //Speaker.Dispose();
            Settings.Default["VolumeTTS"] = slideVolume.Value;
            Settings.Default.Save();
        }


        public object AuthImplicit(string projectId)
        {
            // If you don't specify credentials when constructing the client, the
            // client library will look for credentials in the environment.
            var credential = GoogleCredential.GetApplicationDefault();
            var storage = StorageClient.Create(credential);
            // Make an authenticated API request.
            var buckets = storage.ListBuckets(projectId);
            foreach (var bucket in buckets)
            {
                Console.WriteLine(bucket.Name);
            }
            return null;
        }

        private static bool PegarCredenciaisGoogle()
        {
            var value = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");

            if (value == null)
            {
                Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", @"C:\Users\braya\Downloads\tts-325012-575e761556a5.json");
                // Now retrieve it.
                value = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS");
            }

            return value != null;
        }

        public void AtualizarTextoTTS(string texto, string username, string lingua)
        {
            richTextBox1.Text = texto;
            textBoxUsername.Text = username;
            //comboBox1.SelectedItem = lingua;

            richTextBox1.Update();
            textBoxUsername.Update();
            //comboBox1.Update();


            buttonFalar.PerformClick();

            buttonFalar.Click += new System.EventHandler(this.buttonFalar_Click);
        }

        private void slideVolume_ValueChanged(object sender, EventArgs e)
        {

        }

        private void slideVolume_MouseUp(object sender, MouseEventArgs e)
        {
            FalarGoogle(this.richTextBox1.Text, this.textBoxUsername.Text, this.comboBox1.SelectedItem.ToString());
        }
    }
}

