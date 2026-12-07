using System.Drawing;
using System.Windows.Forms;
namespace TTS
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components;
        private RichTextBox richTextBox1;
        private Button buttonFalar, buttonParar;
        private TextBox textBoxUsername;
        private ComboBox comboBox1;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            richTextBox1 = new RichTextBox();
            buttonFalar = new StudioButton(); buttonParar = new StudioButton();
            textBoxUsername = new TextBox(); comboBox1 = new ComboBox();
            comboBox1.Items.AddRange(new object[] { "Portugues-BR", "Espanhol", "Portugues-PT", "Ingles" });
            buttonFalar.Click += buttonFalar_Click;
            buttonParar.Click += buttonParar_Click;
            FormClosed += Form1_FormClosed;
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            Icon = (Icon)resources.GetObject("$this.Icon");
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "TTS 4K";
            StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
