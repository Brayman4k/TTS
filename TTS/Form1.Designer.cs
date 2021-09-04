
namespace TTS
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.buttonFalar = new System.Windows.Forms.Button();
            this.buttonParar = new System.Windows.Forms.Button();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.slideVolume = new System.Windows.Forms.TrackBar();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.slideVolume)).BeginInit();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBox1.Location = new System.Drawing.Point(12, 12);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(370, 169);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            // 
            // buttonFalar
            // 
            this.buttonFalar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonFalar.Location = new System.Drawing.Point(229, 229);
            this.buttonFalar.Name = "buttonFalar";
            this.buttonFalar.Size = new System.Drawing.Size(75, 23);
            this.buttonFalar.TabIndex = 2;
            this.buttonFalar.Text = "Falar";
            this.buttonFalar.UseVisualStyleBackColor = true;
            this.buttonFalar.Click += new System.EventHandler(this.buttonFalar_Click);
            // 
            // buttonParar
            // 
            this.buttonParar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonParar.Location = new System.Drawing.Point(310, 229);
            this.buttonParar.Name = "buttonParar";
            this.buttonParar.Size = new System.Drawing.Size(75, 23);
            this.buttonParar.TabIndex = 3;
            this.buttonParar.Text = "Parar";
            this.buttonParar.UseVisualStyleBackColor = true;
            this.buttonParar.Click += new System.EventHandler(this.buttonParar_Click);
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.textBoxUsername.Location = new System.Drawing.Point(12, 187);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(122, 20);
            this.textBoxUsername.TabIndex = 4;
            this.textBoxUsername.Visible = false;
            // 
            // slideVolume
            // 
            this.slideVolume.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.slideVolume.Location = new System.Drawing.Point(229, 183);
            this.slideVolume.Maximum = 0;
            this.slideVolume.Minimum = -20;
            this.slideVolume.Name = "slideVolume";
            this.slideVolume.Size = new System.Drawing.Size(151, 45);
            this.slideVolume.SmallChange = 2;
            this.slideVolume.TabIndex = 5;
            this.slideVolume.TickFrequency = 2;
            this.slideVolume.ValueChanged += new System.EventHandler(this.slideVolume_ValueChanged);
            this.slideVolume.MouseUp += new System.Windows.Forms.MouseEventHandler(this.slideVolume_MouseUp);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "",
            "Portugues-BR",
            "Espanhol",
            "Portugues-PT",
            "Ingles"});
            this.comboBox1.Location = new System.Drawing.Point(13, 229);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(394, 276);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.slideVolume);
            this.Controls.Add(this.textBoxUsername);
            this.Controls.Add(this.buttonParar);
            this.Controls.Add(this.buttonFalar);
            this.Controls.Add(this.richTextBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(410, 315);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TTS do Braya";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.slideVolume)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        
        
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button buttonFalar;
        private System.Windows.Forms.Button buttonParar;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TrackBar slideVolume;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}

