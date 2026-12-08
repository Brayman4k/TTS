using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TTS
{
    public partial class Form1
    {
        private bool startupVisibilityApplied;

        // Set the first window state before Windows displays it. Shown still runs
        // initialization; the tray path hides the minimized window there.
        protected override void SetVisibleCore(bool value)
        {
            if (value && !startupVisibilityApplied) {
                if (autoText == null && options.StartMinimized) {
                    ShowInTaskbar = !options.MinimizeToTray;
                    WindowState = FormWindowState.Minimized;
                }
                startupVisibilityApplied = true;
            }
            base.SetVisibleCore(value);
        }

        private void InitializeSpeechLanguages()
        {
            comboBox1.Items.Clear();
            foreach (var pair in new[] {
                new[] { "pt-BR", "Português (Brasil)" }, new[] { "pt-PT", "Português (Portugal)" },
                new[] { "en-US", "English" }, new[] { "es-ES", "Español" }, new[] { "fr-FR", "Français" },
                new[] { "de-DE", "Deutsch" }, new[] { "cmn-CN", "中文（普通话）" },
                new[] { "ja-JP", "日本語" }, new[] { "hi-IN", "हिन्दी" }
            }) comboBox1.Items.Add(new SpeechChoice { Id = pair[0], Name = pair[1] });
            SelectSpeechLanguage(options.Language);
        }

        private void SelectSpeechLanguage(string language)
        {
            // Keep existing profiles and command-line integrations compatible.
            switch (language) {
                case "Portugues-BR": language = "pt-BR"; break;
                case "Portugues-PT": language = "pt-PT"; break;
                case "Ingles": language = "en-US"; break;
                case "Espanhol": language = "es-ES"; break;
            }
            comboBox1.SelectedItem = comboBox1.Items.Cast<SpeechChoice>().FirstOrDefault(x => x.Id == language)
                ?? comboBox1.Items[0];
        }

        private void BuildLanguagePreference(FlowLayoutPanel flow)
        {
            var label = StudioTheme.Label(L.T("Idioma da interface"), 10, true);
            label.Dock = DockStyle.None; label.Size = new Size(550, 30); flow.Controls.Add(label);
            var choice = new ComboBox { Width = 450 }; StudioTheme.Combo(choice); choice.Dock = DockStyle.None;
            choice.Items.Add(new SpeechChoice { Id = "auto", Name = L.T("Automático (idioma do Windows)") });
            foreach (var pair in L.SupportedLanguages) choice.Items.Add(new SpeechChoice { Id = pair.Key, Name = pair.Value });
            choice.SelectedItem = choice.Items.Cast<SpeechChoice>().FirstOrDefault(x => x.Id == options.UiLanguage) ?? choice.Items[0];
            choice.SelectedIndexChanged += (s, e) => { options.UiLanguage = ((SpeechChoice)choice.SelectedItem).Id; SavePreferences(); };
            flow.Controls.Add(choice);
            var note = StudioTheme.Label(L.T("A alteração do idioma da interface será aplicada ao abrir o aplicativo novamente. O idioma da fala é independente."), 9);
            note.Dock = DockStyle.None; note.Size = new Size(550, 65); flow.Controls.Add(note);
        }

        private string SpeechNamePrefix()
        {
            string language = IsEleven ? "auto" : Language;
            switch ((language ?? "auto").Split('-')[0]) {
                case "pt": return " falou: "; case "en": return " said: ";
                case "es": return " dijo: "; case "fr": return " a dit : ";
                case "de": return " sagte: "; case "zh": case "cmn": return "说：";
                case "ja": return "さん："; case "hi": return " ने कहा: ";
                default: return ": ";
            }
        }
    }
}
