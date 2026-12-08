using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TTS
{
    public partial class Form1
    {
        private readonly AudioHistory audioHistory = new AudioHistory();
        private Form historyForm;
        private ListView historyList;
        private Label historyStatus;
        private string lastHistoryId;
        private DateTime nextHistoryCleanup = DateTime.MinValue;

        private string RememberAudio(byte[] wav, string text, string provider, string voice)
        {
            lastHistoryId = null;
            if (!options.HistoryEnabled) return L.T(" Histórico desativado: áudio apenas na memória.");
            try {
                lastHistoryId = audioHistory.Add(wav, text, provider, voice);
                audioHistory.Cleanup(options.HistoryDays, options.HistoryMaxMb);
                nextHistoryCleanup = DateTime.UtcNow.AddHours(1);
                if (historyForm != null && historyForm.Visible) RefreshHistory();
                return L.T(" Adicionado ao histórico.");
            } catch (Exception) { return L.T(" Não foi possível gravar ou limpar o histórico; o áudio continua disponível na memória."); }
        }
        private void MaintainHistory()
        {
            if (DateTime.UtcNow < nextHistoryCleanup) return;
            nextHistoryCleanup = DateTime.UtcNow.AddHours(1);
            try { audioHistory.Cleanup(options.HistoryDays, options.HistoryMaxMb); if (historyForm != null && historyForm.Visible) RefreshHistory(); }
            catch (Exception) { credentialStatus.Text = L.T("Não foi possível limpar o histórico. Confira a pasta em Configurações → Histórico."); }
        }
        private void OpenHistory()
        {
            if (historyForm == null || historyForm.IsDisposed) {
                historyForm = new Form { Text = L.T("Histórico de áudios · TTS 4K"), ClientSize = new Size(940, 570), MinimumSize = new Size(900, 560), BackColor = StudioTheme.Background, ForeColor = StudioTheme.Text, Font = new Font("Segoe UI", 10), Icon = Icon, ShowInTaskbar = false, Padding = new Padding(20) };
                historyForm.FormClosing += (s,e) => { if (e.CloseReason == CloseReason.UserClosing && !exitRequested) { e.Cancel = true; historyForm.Hide(); } };
                var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.AutoSize)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
                historyForm.Controls.Add(root); root.Controls.Add(StudioTheme.Label(L.T("Histórico de áudios"), 22, true), 0, 0);
                var hint = StudioTheme.Label(L.T("Selecione um áudio para ouvir. Use Ctrl ou Shift para selecionar vários."), 9); hint.ForeColor = StudioTheme.Muted; root.Controls.Add(hint, 0, 1);
                historyList = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, MultiSelect = true, HideSelection = false, BackColor = StudioTheme.Surface, ForeColor = StudioTheme.Text, BorderStyle = BorderStyle.None, ShowItemToolTips = true };
                StudioTheme.HistoryList(historyList);
                historyList.Columns.Add(L.T("Data"), 140); historyList.Columns.Add(L.T("Mensagem"), 310); historyList.Columns.Add(L.T("Voz / provedor"), 210); historyList.Columns.Add(L.T("Tamanho"), 85); historyList.Columns.Add(L.T("Estado"), 85);
                historyList.DoubleClick += (s,e) => PlayHistory(); root.Controls.Add(historyList, 0, 2);
                var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, Margin = new Padding(0, 8, 0, 0) };
                AddHistoryButton(actions, L.T("Ouvir selecionado"), 158, PlayHistory);
                AddHistoryButton(actions, L.T("Salvar selecionados"), 174, SaveHistorySelection);
                AddHistoryButton(actions, L.T("Excluir selecionados"), 176, DeleteHistorySelection);
                AddHistoryButton(actions, L.T("Selecionar todos"), 146, () => { foreach (ListViewItem row in historyList.Items) row.Selected = true; });
                AddHistoryButton(actions, L.T("Atualizar"), 90, RefreshHistory);
                root.Controls.Add(actions, 0, 3); historyStatus = StudioTheme.Label("", 9); historyStatus.ForeColor = StudioTheme.Muted; root.Controls.Add(historyStatus, 0, 4);
            }
            var area = Screen.FromControl(this).WorkingArea;
            historyForm.StartPosition = FormStartPosition.Manual;
            historyForm.Location = new Point(Math.Max(area.Left, Left + (Width - historyForm.Width) / 2), Math.Max(area.Top, Math.Min(area.Bottom - historyForm.Height, Top + (Height - historyForm.Height) / 2)));
            RefreshHistory(); historyForm.Show(this); historyForm.WindowState = FormWindowState.Normal; historyForm.Activate();
        }
        private static void AddHistoryButton(FlowLayoutPanel panel, string text, int width, Action click)
        {
            var button = new StudioButton { Width = width, SingleLineText = true, Margin = new Padding(0, 0, 8, 8) };
            StudioTheme.Button(button, text);
            Action fit = () => {
                if (!button.IsHandleCreated) return;
                using (var graphics = button.CreateGraphics()) {
                    float scale = graphics.DpiX / 96f;
                    int textWidth = TextRenderer.MeasureText(graphics, button.Text, button.Font, Size.Empty, TextFormatFlags.SingleLine).Width;
                    button.Width = Math.Max((int)Math.Ceiling(width * scale), textWidth + (int)Math.Ceiling(48 * scale));
                    button.Height = Math.Max((int)Math.Ceiling(40 * scale), button.Font.Height + 16);
                }
            };
            button.HandleCreated += (s,e) => fit(); button.FontChanged += (s,e) => fit();
            button.Click += (s,e) => click(); panel.Controls.Add(button);
        }
        private AudioHistoryEntry[] HistorySelection()
        {
            return historyList.SelectedItems.Cast<ListViewItem>().Select(row => (AudioHistoryEntry)row.Tag).ToArray();
        }
        private void RefreshHistory()
        {
            if (historyList == null || historyList.IsDisposed) return;
            try {
                var selected = HistorySelection().Select(e => e.Id).ToArray();
                var entries = audioHistory.List(); historyList.BeginUpdate();
                try {
                    historyList.Items.Clear();
                    foreach (var e in entries) {
                        var item = new ListViewItem(new[] { e.CreatedUtc.ToLocalTime().ToString("g", L.Culture), (e.Text ?? "").Replace("\r", " ").Replace("\n", " "), (e.Voice ?? "") + " · " + (e.Provider ?? ""), (e.Bytes / 1048576.0).ToString("0.00", L.Culture) + " MB", e.Saved ? L.T("Salvo") : L.T("Recente") }) { Tag = e, ToolTipText = e.Text ?? "", Selected = selected.Contains(e.Id) };
                        historyList.Items.Add(item);
                    }
                } finally { historyList.EndUpdate(); }
                long recent = entries.Where(e => !e.Saved).Sum(e => e.Bytes), saved = entries.Where(e => e.Saved).Sum(e => e.Bytes);
                historyStatus.Text = entries.Count + L.T(" áudios · Recentes: ") + (recent / 1048576.0).ToString("0.0", L.Culture) + " / " + options.HistoryMaxMb + L.T(" MB · Salvos: ") + (saved / 1048576.0).ToString("0.0", L.Culture) + L.T(" MB\nRecentes expiram em ") + options.HistoryDays + L.T(" dias. Salvos permanecem até você excluir. Ouvir não consome créditos.");
            } catch (Exception) { historyStatus.Text = L.T("Não foi possível carregar o histórico. Confira as permissões da pasta."); }
        }
        private void PlayHistory()
        {
            var selection = HistorySelection();
            if (selection.Length != 1) { historyStatus.Text = L.T("Selecione apenas um áudio para reproduzir."); return; }
            if (busy) { historyStatus.Text = L.T("Aguarde a geração atual ou interrompa-a na tela principal."); return; }
            try {
                byte[] wav = audioHistory.Read(selection[0]);
                queuePaused = true; RefreshQueue();
                falador.Play(wav, options.Muted ? 0 : options.VolumePercent); lastAudio = wav; lastHistoryId = selection[0].Id;
                RefreshPlayback(); historyStatus.Text = L.T("Reproduzindo o áudio selecionado, sem nova geração. A fila Twitch foi pausada.");
            } catch (Exception) { RefreshHistory(); historyStatus.Text = L.T("Não foi possível reproduzir. O áudio pode ter sido removido ou estar danificado."); }
        }
        private void SaveHistorySelection()
        {
            var selection = HistorySelection(); if (selection.Length == 0) { historyStatus.Text = L.T("Selecione os áudios que deseja guardar."); return; }
            try { audioHistory.SaveSelected(selection); RefreshHistory(); historyStatus.Text = L.T("Áudios guardados em ") + audioHistory.SavedRoot + L.T(". Eles não entram na limpeza automática."); }
            catch (Exception) { RefreshHistory(); historyStatus.Text = L.T("Não foi possível guardar todos os selecionados. Confira o estado de cada áudio e o espaço em disco."); }
        }
        private void DeleteHistorySelection()
        {
            var selection = HistorySelection(); if (selection.Length == 0) { historyStatus.Text = L.T("Selecione os áudios que deseja excluir."); return; }
            if (MessageBox.Show(historyForm, L.T("Excluir definitivamente ") + selection.Length + L.T(" áudio(s) selecionado(s), incluindo os marcados como salvos?"), L.T("Excluir áudios"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (selection.Any(e => e.Id == lastHistoryId)) { falador.Stop(); lastAudio = null; lastHistoryId = null; RefreshPlayback(); }
            try { audioHistory.Delete(selection); RefreshHistory(); }
            catch (Exception) { RefreshHistory(); historyStatus.Text = L.T("Alguns arquivos não puderam ser excluídos. Confira as permissões e tente novamente."); }
        }
        private void BuildHistorySettings()
        {
            var page = new Panel {Text=L.T("Histórico"), BackColor = StudioTheme.Surface, Padding = new Padding(22) }; settingsTabs.TabPages.Add(page);
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7 };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65)); grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            foreach (int height in new[] { 52, 48, 48, 96, 78, 52 }) grid.RowStyles.Add(new RowStyle(SizeType.Absolute, height)); grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); page.Controls.Add(grid);
            var enabled = new CheckBox { Text = L.T("Adicionar novos áudios ao histórico"), Checked = options.HistoryEnabled, Dock = DockStyle.Fill, ForeColor = StudioTheme.Text }; grid.Controls.Add(enabled, 0, 0); grid.SetColumnSpan(enabled, 2);
            grid.Controls.Add(StudioTheme.Label(L.T("Manter recentes por (dias)")), 0, 1); var days = new NumericUpDown { Minimum = 1, Maximum = 365, Value = options.HistoryDays, Dock = DockStyle.Fill }; StudioTheme.Number(days); grid.Controls.Add(days, 1, 1);
            grid.Controls.Add(StudioTheme.Label(L.T("Espaço máximo dos recentes (MB)")), 0, 2); var size = new NumericUpDown { Minimum = 10, Maximum = 10240, Value = options.HistoryMaxMb, Dock = DockStyle.Fill }; StudioTheme.Number(size); grid.Controls.Add(size, 1, 2);
            var help = StudioTheme.Label(L.T("A limpeza remove os mais antigos ao abrir o app, após gerar áudio e a cada hora. Os itens marcados como Salvos não são apagados automaticamente e podem ultrapassar esse limite. Desativar o histórico não apaga os itens existentes."), 10); grid.Controls.Add(help, 0, 3); grid.SetColumnSpan(help, 2);
            var location = new TextBox { Text = audioHistory.Root, ReadOnly = true, Multiline = true, Dock = DockStyle.Fill, BackColor = StudioTheme.Background, ForeColor = StudioTheme.Muted, BorderStyle = BorderStyle.None }; grid.Controls.Add(location, 0, 4); grid.SetColumnSpan(location, 2);
            var apply = new StudioButton { Dock = DockStyle.Fill }; StudioTheme.Button(apply, L.T("Aplicar e limpar recentes"), true); grid.Controls.Add(apply, 0, 5); grid.SetColumnSpan(apply, 2);
            var notice = StudioTheme.Label(L.T("O histórico guarda os arquivos WAV e o texto lido no seu computador. Exportações feitas com Salvar WAV ficam fora desta limpeza."), 9); notice.ForeColor = StudioTheme.Muted; grid.Controls.Add(notice, 0, 6); grid.SetColumnSpan(notice, 2);
            enabled.CheckedChanged += (s,e) => { options.HistoryEnabled = enabled.Checked; SavePreferences(); };
            apply.Click += (s,e) => {
                options.HistoryDays = (int)days.Value; options.HistoryMaxMb = (int)size.Value; SavePreferences();
                try { int removed = audioHistory.Cleanup(options.HistoryDays, options.HistoryMaxMb); notice.Text = removed + L.T(" áudio(s) recente(s) removido(s). Os salvos foram preservados."); if (historyForm != null && historyForm.Visible) RefreshHistory(); }
                catch (Exception) { notice.Text = L.T("Não foi possível concluir a limpeza. Confira as permissões da pasta."); }
            };
        }
    }
}
