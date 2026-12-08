using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace TTS
{
    internal static class StudioTheme
    {
        internal static Color Background = Color.FromArgb(16, 16, 16), Surface = Color.FromArgb(32, 32, 32), Border = Color.FromArgb(72, 72, 72), Text = Color.FromArgb(245, 245, 245), Muted = Color.FromArgb(185, 185, 185), Accent = Color.FromArgb(200, 45, 45), AccentText = Color.FromArgb(255, 115, 115);
        internal static Label Label(string text, float size = 10, bool bold = false)
        { return new Label { Text = text, ForeColor = Text, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }; }
        internal static void Button(Button b, string text, bool primary = false)
        {
            b.Text = text; b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderColor = Border; b.FlatAppearance.BorderSize = primary ? 0 : 1;
            b.BackColor = primary ? Accent : Surface; b.ForeColor = primary ? Color.White : Text; b.Font = new Font("Segoe UI", 10, FontStyle.Bold); b.Cursor = Cursors.Hand; b.Height = 40; b.AutoSize = false; b.UseVisualStyleBackColor = false;
        }
        internal static void Combo(ComboBox c)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList; c.FlatStyle = FlatStyle.Flat;
            c.BackColor = Surface; c.ForeColor = Text; c.Font = new Font("Segoe UI", 11); c.Dock = DockStyle.Fill;
            c.DrawMode = DrawMode.OwnerDrawFixed; c.ItemHeight = 27;
            c.DrawItem += (sender, e) => {
                bool selected = (e.State & DrawItemState.Selected) != 0;
                Color background = selected && c.Enabled ? Accent : Surface;
                using (var brush = new SolidBrush(background)) e.Graphics.FillRectangle(brush, e.Bounds);
                string label = e.Index >= 0 && e.Index < c.Items.Count ? c.GetItemText(c.Items[e.Index]) : c.Text;
                var bounds = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 12), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, label, c.Font, bounds, c.Enabled ? (selected ? Color.White : Text) : Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                if ((e.State & DrawItemState.Focus) != 0) e.DrawFocusRectangle();
            };
        }
        internal static void SetLight(bool light)
        {
            Background = light ? Color.FromArgb(242, 243, 245) : Color.FromArgb(16, 16, 16);
            Surface = light ? Color.White : Color.FromArgb(32, 32, 32);
            Border = light ? Color.FromArgb(205, 208, 214) : Color.FromArgb(72, 72, 72);
            Text = light ? Color.FromArgb(28, 30, 34) : Color.FromArgb(245, 245, 245);
            Muted = light ? Color.FromArgb(94, 99, 108) : Color.FromArgb(185, 185, 185);
            AccentText = light ? Color.FromArgb(173, 30, 38) : Color.FromArgb(255, 115, 115);
        }
        internal static void ChangeTheme(bool light, params Control[] roots)
        {
            Color[] previous = { Background, Surface, Border, Text, Muted, AccentText };
            SetLight(light);
            Color[] current = { Background, Surface, Border, Text, Muted, AccentText };
            foreach (var root in roots) if (root != null && !root.IsDisposed) Recolor(root, previous, current);
        }
        private static Color Translate(Color value, Color[] previous, Color[] current)
        {
            for (int i = 0; i < previous.Length; i++) if (value.ToArgb() == previous[i].ToArgb()) return current[i];
            return value;
        }
        private static void Recolor(Control control, Color[] previous, Color[] current)
        {
            control.BackColor = Translate(control.BackColor, previous, current);
            control.ForeColor = control is Button && control.BackColor == Accent ? Color.White : Translate(control.ForeColor, previous, current);
            var button = control as Button;
            if (button != null) button.FlatAppearance.BorderColor = Border;
            var link = control as LinkLabel;
            if (link != null) { link.LinkColor = AccentText; link.ActiveLinkColor = Text; }
            foreach (Control child in control.Controls) Recolor(child, previous, current);
            var tabs = control as StudioTabs;
            if (tabs != null) tabs.RefreshTheme();
            control.Invalidate(true);
        }
        internal static void Number(NumericUpDown number) { number.BackColor = Background; number.ForeColor = Text; number.BorderStyle = BorderStyle.FixedSingle; }
        internal static void Menu(ContextMenuStrip menu)
        {
            menu.Renderer = new ToolStripProfessionalRenderer(new MenuColors());
            menu.Opening += (sender, e) => {
                menu.BackColor = Background; menu.ForeColor = Text;
                foreach (ToolStripItem item in menu.Items) item.ForeColor = Text;
            };
        }
        private sealed class MenuColors : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground { get { return Background; } }
            public override Color ImageMarginGradientBegin { get { return Background; } }
            public override Color ImageMarginGradientMiddle { get { return Background; } }
            public override Color ImageMarginGradientEnd { get { return Background; } }
            public override Color MenuBorder { get { return Border; } }
            public override Color MenuItemBorder { get { return Border; } }
            public override Color MenuItemSelected { get { return Surface; } }
            public override Color SeparatorDark { get { return Border; } }
            public override Color SeparatorLight { get { return Border; } }
        }
        internal static void HistoryList(ListView list)
        {
            list.OwnerDraw = true;
            list.DrawColumnHeader += (sender, e) => {
                using (var brush = new SolidBrush(Border)) e.Graphics.FillRectangle(brush, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, list.Font, Rectangle.Inflate(e.Bounds, -5, 0), Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            };
            list.DrawItem += (sender, e) => { if (list.View != View.Details) e.DrawDefault = true; };
            list.DrawSubItem += (sender, e) => {
                using (var brush = new SolidBrush(e.Item.Selected ? Accent : Surface)) e.Graphics.FillRectangle(brush, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.SubItem.Text, list.Font, Rectangle.Inflate(e.Bounds, -5, 0), e.Item.Selected ? Color.White : Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                if (e.Item.Focused && list.Focused && e.ColumnIndex == 0) ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, Text, e.Item.Selected ? Accent : Surface);
            };
        }
    }

    internal sealed class StudioButton : Button
    {
        private bool hovered, pressed;
        internal bool SingleLineText { get; set; }
        internal StudioButton() { SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true); }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovered = false; pressed = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); pressed = e.Button == MouseButtons.Left; Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); pressed = false; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Color background = Enabled ? BackColor : StudioTheme.Surface;
            if (Enabled && hovered) background = pressed ? ControlPaint.Dark(background, .1f) : ControlPaint.Light(background, .1f);
            e.Graphics.Clear(background);
            using(var pen=new Pen(Focused ? StudioTheme.AccentText : StudioTheme.Border)) e.Graphics.DrawRectangle(pen,0,0,Width-1,Height-1);
            StudioIcons.DrawContent(e.Graphics, Text, Font, Rectangle.Inflate(ClientRectangle, -7, -3), Enabled ? ForeColor : StudioTheme.Muted, StudioIcons.ForAction(Text), SingleLineText);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -4, -4), StudioTheme.Text, background);
        }
    }

    internal sealed class VolumeSlider : Control
    {
        private int value;
        internal event EventHandler ValueChanged;
        internal int Value { get { return value; } set { int v = Math.Max(0, Math.Min(100, value)); if (this.value == v) return; this.value = v; Invalidate(); if (ValueChanged != null) ValueChanged(this, EventArgs.Empty); } }
        internal VolumeSlider() { SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.Selectable, true); Height = 40; TabStop = true; AccessibleName = L.T("Volume, de zero a cem por cento"); AccessibleRole = AccessibleRole.Slider; Cursor = Cursors.Hand; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float y = Height / 2f, x = 10 + (Width - 20) * value / 100f;
            using (var track = new Pen(StudioTheme.Border, 5)) e.Graphics.DrawLine(track, 10, y, Width - 10, y);
            using (var fill = new Pen(StudioTheme.Accent, 5)) e.Graphics.DrawLine(fill, 10, y, x, y);
            using (var thumb = new SolidBrush(StudioTheme.Accent)) e.Graphics.FillEllipse(thumb, x - 7, y - 7, 14, 14);
            if (Focused) ControlPaint.DrawFocusRectangle(e.Graphics, ClientRectangle);
        }
        private void At(int x) { Value = (int)Math.Round((x - 10) * 100.0 / Math.Max(1, Width - 20)); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { Focus(); Capture = true; At(e.X); } }
        protected override void OnMouseMove(MouseEventArgs e) { base.OnMouseMove(e); if (Capture) At(e.X); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); Capture = false; }
        protected override bool IsInputKey(Keys keyData) { return keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData); }
        protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e); if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down) Value -= 5; if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up) Value += 5; if (e.KeyCode == Keys.Home) Value = 0; if (e.KeyCode == Keys.End) Value = 100; }
    }

    public partial class Form1
    {
        private Form settingsForm;
        private readonly NotifyIcon trayIcon = new NotifyIcon();
        private readonly Timer playbackTimer = new Timer { Interval = 250 };
        private readonly VolumeSlider volumeSlider = new VolumeSlider();
        private readonly Button pauseButton = new StudioButton(), replayButton = new StudioButton(), exportButton = new StudioButton(), muteButton = new StudioButton();
        private Label voiceSummary, providerSummary, volumeLabel, countLabel;
        private bool exitRequested;
        private StudioTabs settingsTabs;
        private Label googleLanguageLabel;
        private TableLayoutPanel voiceSettingsGrid;
        private void BuildInterface()
        {
            SuspendLayout(); Font = new Font("Segoe UI", 10); BackColor = StudioTheme.Background; ForeColor = StudioTheme.Text;
            ClientSize = new Size(940, 760); MinimumSize = new Size(820, 750); KeyPreview = true; TopMost = options.AlwaysOnTop;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 20), RowCount = 4, ColumnCount = 1 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 94)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); Controls.Add(layout);
            var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
            header.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); header.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144)); header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            header.Controls.Add(StudioTheme.Label("TTS 4K", 27, true), 0, 0);
            updateNotice = new LinkLabel { Text = L.T("Sua voz. Seu canal. Do seu jeito."), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = StudioTheme.Muted, LinkColor = StudioTheme.AccentText, ActiveLinkColor = StudioTheme.Text, LinkArea = new LinkArea(0, 0) }; updateNotice.LinkClicked += (s,e) => ShowUpdatePrompt(); header.Controls.Add(updateNotice, 0, 1);
            var settings = new StudioButton { Dock = DockStyle.Fill, Margin = new Padding(4, 8, 0, 8) }; StudioTheme.Button(settings, L.T("Configurações")); settings.Click += (s,e) => OpenSettings(); header.Controls.Add(settings, 2, 0); header.SetRowSpan(settings, 2); layout.Controls.Add(header, 0, 0);
            var historyButton=new StudioButton{Dock=DockStyle.Fill,Margin=new Padding(4,8,4,8)};StudioTheme.Button(historyButton,L.T("Histórico"));historyButton.Click+=(s,e)=>OpenHistory();header.Controls.Add(historyButton,1,0);header.SetRowSpan(historyButton,2);
            var workspace = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 10, 0, 8) };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70)); workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30)); layout.Controls.Add(workspace, 0, 1);
            var editor = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = StudioTheme.Surface, Padding = new Padding(20), ColumnCount = 1, RowCount = 4, Margin = new Padding(0, 0, 16, 0) };
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 38)); editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            editor.Controls.Add(StudioTheme.Label(L.T("O que vamos falar?"), 14, true), 0, 0);
            richTextBox1.Dock = DockStyle.Fill; richTextBox1.BorderStyle = BorderStyle.None; richTextBox1.BackColor = StudioTheme.Surface; richTextBox1.ForeColor = StudioTheme.Text; richTextBox1.Font = new Font("Segoe UI", 14); richTextBox1.AccessibleName = L.T("Mensagem para converter em voz"); richTextBox1.DetectUrls = false; richTextBox1.Margin = new Padding(0, 12, 0, 0); editor.Controls.Add(richTextBox1, 0, 1);
            countLabel = StudioTheme.Label(L.T("0 caracteres · Ctrl + Enter para falar"), 9); countLabel.ForeColor = StudioTheme.Muted; editor.Controls.Add(countLabel, 0, 2); richTextBox1.TextChanged += (s,e) => countLabel.Text = richTextBox1.TextLength + L.T(" caracteres · Ctrl + Enter para falar");
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
            StudioTheme.Button(buttonFalar, L.T("Gerar e falar"), true); buttonFalar.Width = 210;
            StudioTheme.Button(buttonParar, L.T("Parar")); buttonParar.Width = 104;
            var clear = new StudioButton { Width = 104 }; StudioTheme.Button(clear, L.T("Limpar")); clear.Click += (s,e) => { richTextBox1.Clear(); richTextBox1.Focus(); };
            actions.Controls.AddRange(new Control[] { buttonFalar, buttonParar, clear }); editor.Controls.Add(actions, 0, 3); workspace.Controls.Add(editor, 0, 0);
            var side = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = StudioTheme.Surface, Padding = new Padding(16), ColumnCount = 1, RowCount = 7, Margin = Padding.Empty };
            foreach (int h in new[] {28,34,74,40,48,48}) side.RowStyles.Add(new RowStyle(SizeType.Absolute,h)); side.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var tag=StudioTheme.Label(L.T("VOZ ATIVA"), 9, true); tag.ForeColor=StudioTheme.AccentText; side.Controls.Add(tag,0,0);
            providerSummary=StudioTheme.Label("",12,true); voiceSummary=StudioTheme.Label("",10); voiceSummary.ForeColor=StudioTheme.Muted; side.Controls.Add(providerSummary,0,1); side.Controls.Add(voiceSummary,0,2);
            side.Controls.Add(StudioTheme.Label(L.T("Último áudio"),11,true),0,3);
            StudioTheme.Button(replayButton,L.T("Ouvir novamente")); replayButton.Dock=DockStyle.Fill; replayButton.Click+=(s,e)=>Replay(); side.Controls.Add(replayButton,0,4);
            StudioTheme.Button(exportButton,L.T("Salvar WAV")); exportButton.Dock=DockStyle.Fill; exportButton.Click+=(s,e)=>ExportAudio(); side.Controls.Add(exportButton,0,5);
            var note=StudioTheme.Label(L.T("Repetir e salvar usam o áudio já gerado, sem consumir novos créditos."),9); note.ForeColor=StudioTheme.Muted; note.TextAlign=ContentAlignment.TopLeft; note.Padding=new Padding(0,12,0,0);side.Controls.Add(BuildQueuePanel(),0,6);workspace.Controls.Add(side,1,0);
            var playback = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=5, RowCount=1, Margin=new Padding(0,12,0,8), Padding=new Padding(12,6,12,6), BackColor=StudioTheme.Surface };
            playback.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,132)); playback.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,76)); playback.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); playback.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,60)); playback.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,132));
            StudioTheme.Button(pauseButton,L.T("Pausar")); pauseButton.Dock=DockStyle.Fill; pauseButton.Click+=(s,e)=>{ try { falador.TogglePause(); RefreshPlayback(); } catch(Exception ex) { ShowError(ex); } }; playback.Controls.Add(pauseButton,0,0);
            playback.Controls.Add(StudioTheme.Label(L.T("Volume"),10),1,0);volumeSlider.Dock=DockStyle.Fill;volumeSlider.Value=options.VolumePercent;volumeSlider.ValueChanged+=(s,e)=>{options.VolumePercent=volumeSlider.Value;ApplyVolume();};playback.Controls.Add(volumeSlider,2,0);
            volumeLabel=StudioTheme.Label("",11,true);playback.Controls.Add(volumeLabel,3,0);StudioTheme.Button(muteButton,L.T("Mudo"));muteButton.Dock=DockStyle.Fill;muteButton.Click+=(s,e)=>{options.Muted=!options.Muted;ApplyVolume();};playback.Controls.Add(muteButton,4,0);layout.Controls.Add(playback,0,2);
            credentialStatus.Dock=DockStyle.Fill;credentialStatus.ForeColor=StudioTheme.Muted;credentialStatus.Font=new Font("Segoe UI",9);credentialStatus.TextAlign=ContentAlignment.MiddleLeft;layout.Controls.Add(credentialStatus,0,3);
            BuildSettings(); SetupTray(); ApplyVolume(); playbackTimer.Tick+=async(s,e)=>{RefreshPlayback();MaintainHistory();await ProcessRedemption();};playbackTimer.Start();
            KeyDown+=(s,e)=>{if(e.Control && e.KeyCode==Keys.Enter){ e.SuppressKeyPress=true; buttonFalar.PerformClick(); } else if(e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;buttonParar.PerformClick();} else if(e.Control && e.KeyCode==Keys.Oemcomma){e.SuppressKeyPress=true;OpenSettings();}};
            ResumeLayout(true);
        }
        private void BuildSettings()
        {
            settingsForm=new Form {Text=L.T("Configurações · TTS 4K"),BackColor=StudioTheme.Background,ForeColor=StudioTheme.Text,Font=new Font("Segoe UI",10),ClientSize=new Size(720,680),MinimumSize=new Size(700,710),StartPosition=FormStartPosition.CenterParent,ShowInTaskbar=false,MinimizeBox=false,Icon=Icon,Padding=new Padding(20)};
            settingsForm.FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing && !exitRequested){e.Cancel=true;settingsForm.Hide();SavePreferences();}};
            var root=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=3};root.RowStyles.Add(new RowStyle(SizeType.Absolute,52));root.RowStyles.Add(new RowStyle(SizeType.Percent,100));root.RowStyles.Add(new RowStyle(SizeType.Absolute,64));settingsForm.Controls.Add(root);
            root.Controls.Add(StudioTheme.Label(L.T("Configurações"),21,true),0,0);settingsTabs=new StudioTabs {Dock=DockStyle.Fill};root.Controls.Add(settingsTabs,0,1);
            var voicePage=new Panel {Text=L.T("Voz e API"),BackColor=StudioTheme.Surface,Padding=new Padding(20),AutoScroll=true};settingsTabs.TabPages.Add(voicePage);
            var grid=new TableLayoutPanel {Dock=DockStyle.Top,Height=530,ColumnCount=2,RowCount=9};grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,156));grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));voicePage.Controls.Add(grid);voiceSettingsGrid=grid;
            for(int i=0;i<8;i++)grid.RowStyles.Add(new RowStyle(SizeType.Absolute,48));grid.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            providerBox.Items.AddRange(new object[]{"Google Cloud","ElevenLabs"});providerBox.SelectedItem=options.Provider;InitializeSpeechLanguages();
            var controls=new ComboBox[]{providerBox,comboBox1,voiceBox,modelBox};var names=new[]{L.T("Provedor"),L.T("Idioma (Google)"),L.T("Voz"),L.T("Modelo ElevenLabs")};
            for(int i=0;i<4;i++){StudioTheme.Combo(controls[i]);var label=i==3?modelLabel:StudioTheme.Label(names[i]);if(i==3){modelLabel.Text=names[i];modelLabel.ForeColor=StudioTheme.Text;modelLabel.Dock=DockStyle.Fill;}if(i==1)googleLanguageLabel=label;int row=i==0?0:i+1;grid.Controls.Add(label,0,row);grid.Controls.Add(controls[i],1,row);}
            StudioTheme.Button(refreshButton,L.T("Atualizar vozes"));refreshButton.Dock=DockStyle.Fill;grid.Controls.Add(refreshButton,1,5);
            StudioTheme.Button(configureButton,L.T("Configurar chave"));configureButton.Dock=DockStyle.Fill;grid.Controls.Add(configureButton,1,1);
            StudioTheme.Button(removeButton,L.T("Remover chave local"));removeButton.Dock=DockStyle.Fill;grid.Controls.Add(removeButton,1,6);
            grid.Controls.Add(StudioTheme.Label(L.T("Nome antes da mensagem (opcional)")),0,7);textBoxUsername.Dock=DockStyle.Fill;textBoxUsername.BackColor=StudioTheme.Background;textBoxUsername.ForeColor=StudioTheme.Text;textBoxUsername.BorderStyle=BorderStyle.FixedSingle;grid.Controls.Add(textBoxUsername,1,7);
            var hint=StudioTheme.Label(L.T("O nome opcional é lido antes da mensagem. Na Twitch, o nome vem do resgate. Vozes e modelos vêm da API."),9);hint.ForeColor=StudioTheme.Muted;grid.Controls.Add(hint,0,8);grid.SetColumnSpan(hint,2);
            var behavior=new Panel {Text=L.T("Aplicativo"),BackColor=StudioTheme.Surface,Padding=new Padding(22)};settingsTabs.TabPages.Add(behavior);
            var flow=new FlowLayoutPanel {Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};behavior.Controls.Add(flow);
            var themeRow = new FlowLayoutPanel { Width = 580, Height = 50, WrapContents = false };
            var themeLabel = StudioTheme.Label(L.T("Tema"), 10, true); themeLabel.Dock = DockStyle.None; themeLabel.Size = new Size(100, 38);
            var themeChoice = new ComboBox { Width = 220 }; StudioTheme.Combo(themeChoice); themeChoice.Dock = DockStyle.None;
            themeChoice.Items.AddRange(new object[] { L.T("Escuro"), L.T("Claro") }); themeChoice.SelectedIndex = options.LightTheme ? 1 : 0;
            themeChoice.SelectedIndexChanged += (sender, e) => {
                options.LightTheme = themeChoice.SelectedIndex == 1;
                StudioTheme.ChangeTheme(options.LightTheme, this, settingsForm, historyForm);
                SavePreferences();
            };
            themeRow.Controls.Add(themeLabel); themeRow.Controls.Add(themeChoice); flow.Controls.Add(themeRow);
            BuildLanguagePreference(flow);
            AddPreference(flow,L.T("Iniciar minimizado"),options.StartMinimized,v=>options.StartMinimized=v);
            AddPreference(flow,L.T("Minimizar para a bandeja do Windows"),options.MinimizeToTray,v=>options.MinimizeToTray=v);
            AddPreference(flow,L.T("Manter aberto na bandeja ao fechar a janela"),options.CloseToTray,v=>options.CloseToTray=v);
            AddPreference(flow,L.T("Manter a janela sempre visível"),options.AlwaysOnTop,v=>{options.AlwaysOnTop=v;TopMost=v;});
            BuildApplicationPreferences(flow);
            var help=StudioTheme.Label(L.T("Na bandeja, dê dois cliques no ícone para abrir.\nPara encerrar de verdade, use Sair no menu do ícone.\n\nAtalhos\nCtrl + Enter  —  gerar e falar\nEsc  —  parar áudio e geração\nCtrl + ,  —  configurações"),10);help.Dock=DockStyle.None;help.Size=new Size(580,210);help.Margin=new Padding(0,28,0,0);help.ForeColor=StudioTheme.Muted;flow.Controls.Add(help);
            BuildTwitchSettings();
            BuildHistorySettings();
            var footer=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2};footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,142));var status=StudioTheme.Label(credentialStatus.Text,9);status.ForeColor=StudioTheme.Muted;credentialStatus.TextChanged+=(s,e)=>status.Text=credentialStatus.Text;footer.Controls.Add(status,0,0);var done=new StudioButton{Dock=DockStyle.Fill,Margin=new Padding(10)};StudioTheme.Button(done,L.T("Concluir"),true);done.Click+=(s,e)=>settingsForm.Close();footer.Controls.Add(done,1,0);root.Controls.Add(footer,0,2);
        }
        private void AddPreference(FlowLayoutPanel flow,string title,bool value,Action<bool> set)
        { var c=new CheckBox{Text=title,Checked=value,ForeColor=StudioTheme.Text,AutoSize=false,Size=new Size(580,40)};c.CheckedChanged+=(s,e)=>{set(c.Checked);SavePreferences();};flow.Controls.Add(c); }
        private void OpenSettings() { RefreshStartupPreference(); if(!settingsForm.Visible){var area=Screen.FromControl(this).WorkingArea;settingsForm.StartPosition=FormStartPosition.Manual;settingsForm.Location=new Point(Math.Max(area.Left,Math.Min(area.Right-settingsForm.Width,Left+(Width-settingsForm.Width)/2)),Math.Max(area.Top,Math.Min(area.Bottom-settingsForm.Height,Top+(Height-settingsForm.Height)/2)));settingsForm.Show(this);}settingsForm.WindowState=FormWindowState.Normal;settingsForm.Activate(); }
        private void RefreshSummary() {if(providerSummary==null)return;providerSummary.Text=providerBox.Text;var voice=voiceBox.SelectedItem as SpeechChoice;voiceSummary.Text=voice==null?L.T("Escolha uma voz em Configurações."):voice.Name;}
        private void RefreshPlayback() {if(pauseButton==null)return;pauseButton.Enabled=falador.IsPlaying;pauseButton.Text=falador.Paused?L.T("Continuar"):L.T("Pausar");replayButton.Enabled=exportButton.Enabled=lastAudio!=null && !busy;}
        private void ApplyVolume() {try {falador.SetVolume(options.Muted?0:options.VolumePercent);}catch(Exception ex){ShowError(ex);}volumeLabel.Text=options.VolumePercent+"%";muteButton.Text=options.Muted?L.T("Ativar som"):L.T("Mudo");muteButton.ForeColor=options.Muted?StudioTheme.AccentText:StudioTheme.Text;SavePreferences();}
        private void SavePreferences() {try{options.Save();}catch(Exception){credentialStatus.Text=L.T("Não foi possível salvar as preferências.");}}
        private void Replay() {if(lastAudio==null || busy)return;try{falador.Play(lastAudio,options.Muted?0:options.VolumePercent);credentialStatus.Text=L.T("Reproduzindo o último áudio. Sem nova geração.");RefreshPlayback();}catch(Exception ex){ShowError(ex);}}
        private void ExportAudio() {if(lastAudio==null)return;using(var dialog=new SaveFileDialog{Filter=L.T("Áudio WAV (*.wav)|*.wav"),FileName="TTS-4K.wav"}){if(dialog.ShowDialog(this)!=DialogResult.OK)return;try{File.WriteAllBytes(dialog.FileName,lastAudio);credentialStatus.Text=L.T("Áudio salvo. O arquivo mantém o volume original da geração.");}catch(Exception){credentialStatus.Text=L.T("Não foi possível salvar o áudio nesta pasta.");}}}
        private void SetupTray()
        {
            trayIcon.Icon=Icon ?? SystemIcons.Application;trayIcon.Text="TTS 4K";var menu=new ContextMenuStrip();StudioTheme.Menu(menu);menu.Items.Add(L.T("Abrir TTS 4K"),null,(s,e)=>RestoreFromTray());menu.Items.Add(L.T("Configurações"),null,(s,e)=>{RestoreFromTray();OpenSettings();});menu.Items.Add(L.T("Parar áudio"),null,(s,e)=>buttonParar.PerformClick());menu.Items.Add(new ToolStripSeparator());menu.Items.Add(L.T("Sair"),null,(s,e)=>{exitRequested=true;Close();});trayIcon.ContextMenuStrip=menu;trayIcon.DoubleClick+=(s,e)=>RestoreFromTray();
            Resize+=(s,e)=>{if(startupVisibilityApplied && WindowState==FormWindowState.Minimized && options.MinimizeToTray)HideToTray();};
            FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing && options.CloseToTray && !exitRequested){e.Cancel=true;HideToTray();}};
        }
        private void HideToTray(){settingsForm.Hide();if(historyForm!=null)historyForm.Hide();trayIcon.Visible=true;ShowInTaskbar=false;Hide();}
        private void RestoreFromTray(){ShowInTaskbar=true;Show();WindowState=FormWindowState.Normal;Activate();trayIcon.Visible=false;}
    }
}
