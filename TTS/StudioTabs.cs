using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Windows.Forms;

namespace TTS
{
    // Panel-based navigation avoids the native TabControl's white frame and tab strip.
    internal sealed class StudioTabs : Panel
    {
        private readonly TableLayoutPanel navigation = new TableLayoutPanel { Dock = DockStyle.Top, Margin = Padding.Empty, Padding = Padding.Empty };
        private readonly Panel content = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        internal PageCollection TabPages { get; private set; }
        private int selectedIndex = -1;
        internal StudioTabs()
        {
            TabPages = new PageCollection(this);
            Controls.Add(content); Controls.Add(navigation);
            Resize += (s, e) => ArrangeNavigation();
            FontChanged += (s, e) => ArrangeNavigation();
            BackColor = StudioTheme.Background;
        }
        private void AddPage(Panel page)
        {
            page.Dock = DockStyle.Fill; page.Visible = false; content.Controls.Add(page);
            var button = new StudioButton { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 6) };
            StudioTheme.Button(button, page.Text);
            button.Click += (s, e) => SelectPage(TabPages.IndexOf(page));
            navigation.Controls.Add(button);
            if (selectedIndex < 0) SelectPage(0);
            ArrangeNavigation(); RefreshTheme();
        }
        private void SelectPage(int index)
        {
            if (index < 0 || index >= TabPages.Count) return;
            selectedIndex = index;
            for (int i = 0; i < TabPages.Count; i++) TabPages[i].Visible = i == index;
            TabPages[index].BringToFront(); RefreshTheme();
        }
        internal void RefreshTheme()
        {
            BackColor = navigation.BackColor = StudioTheme.Background;
            content.BackColor = StudioTheme.Surface;
            for (int i = 0; i < navigation.Controls.Count; i++) {
                var button = (Button)navigation.Controls[i];
                button.BackColor = i == selectedIndex ? StudioTheme.Accent : StudioTheme.Surface;
                button.ForeColor = i == selectedIndex ? Color.White : StudioTheme.Text;
                button.AccessibleDescription = i == selectedIndex ? L.T("Seção selecionada") : L.T("Abrir seção ") + button.Text;
                button.Invalidate();
            }
        }
        private void ArrangeNavigation()
        {
            if (TabPages == null || TabPages.Count == 0) return;
            int width = 156, height = Math.Max(46, Font.Height + 28);
            foreach (Panel page in TabPages) width = Math.Max(width, TextRenderer.MeasureText(page.Text, Font).Width + 64);
            int columns = Math.Max(1, Math.Min(TabPages.Count, Math.Max(1, ClientSize.Width) / width));
            navigation.SuspendLayout();
            navigation.ColumnCount = columns; navigation.RowCount = (TabPages.Count + columns - 1) / columns;
            navigation.ColumnStyles.Clear(); navigation.RowStyles.Clear();
            for (int i = 0; i < columns; i++) navigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
            for (int i = 0; i < navigation.RowCount; i++) navigation.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            for (int i = 0; i < navigation.Controls.Count; i++) navigation.SetCellPosition(navigation.Controls[i], new TableLayoutPanelCellPosition(i % columns, i / columns));
            navigation.Height = height * navigation.RowCount;
            navigation.ResumeLayout();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Tab) || keyData == (Keys.Control | Keys.Shift | Keys.Tab)) {
                int step = (keyData & Keys.Shift) != 0 ? -1 : 1;
                if (TabPages.Count > 0) SelectPage((selectedIndex + step + TabPages.Count) % TabPages.Count);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        internal sealed class PageCollection : Collection<Panel>
        {
            private readonly StudioTabs owner;
            internal PageCollection(StudioTabs owner) { this.owner = owner; }
            protected override void InsertItem(int index, Panel item) { base.InsertItem(index, item); owner.AddPage(item); }
        }
    }
}
