using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MongolHeritage
{
    public class ProverbsPanel : UserControl, IRefreshable
    {
        private readonly TextBox txtSearch = new TextBox();
        private readonly Button btnRandom = new Button();
        private readonly Label lblFeatured;
        private readonly Label lblFeaturedHint;
        private readonly DataGridView grid = new DataGridView();
        private readonly System.Windows.Forms.Timer debounce = new System.Windows.Forms.Timer { Interval = 250 };

        public ProverbsPanel()
        {
            Dock = DockStyle.Fill;
            BackColor = theme.BgPrimary;

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = theme.BgPrimary
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 180));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            // --- хайлт + санамсаргүй ---
            TableLayoutPanel bar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));

            theme.StyleInputBox(txtSearch);
            txtSearch.Font = theme.Ui(12F);
            txtSearch.PlaceholderText = "Түлхүүр үгээр хайх...";
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Margin = new Padding(0, 8, 12, 8);
            txtSearch.TextChanged += (s, e) => { debounce.Stop(); debounce.Start(); };
            debounce.Tick += (s, e) => { debounce.Stop(); LoadList(); };

            btnRandom.Dock = DockStyle.Fill;
            btnRandom.Margin = new Padding(0, 4, 0, 4);
            theme.StylePrimaryButton(btnRandom, "Санамсаргүй зүйр үг");
            btnRandom.Click += (s, e) => ShowRandom();

            bar.Controls.Add(txtSearch, 0, 0);
            bar.Controls.Add(btnRandom, 1, 0);
            root.Controls.Add(bar, 0, 0);

            // --- онцлох карт ---
            CardPanel featured = new CardPanel { Dock = DockStyle.Fill, Glow = true, Margin = new Padding(0, 4, 0, 12), Padding = new Padding(28, 14, 28, 14) };
            TableLayoutPanel ft = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
            ft.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            ft.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            lblFeatured = theme.MakeLabel("", 19F, FontStyle.Italic, theme.TextPrimary, ContentAlignment.MiddleCenter);
            lblFeaturedHint = theme.MakeLabel("", 11F, FontStyle.Regular, theme.BorderBlue, ContentAlignment.MiddleCenter);
            ft.Controls.Add(lblFeatured, 0, 0);
            ft.Controls.Add(lblFeaturedHint, 0, 1);
            featured.Controls.Add(ft);
            root.Controls.Add(featured, 0, 1);

            // --- жагсаалт ---
            theme.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ContentText", HeaderText = "Зүйр цэцэн үг", FillWeight = 65 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HintText", HeaderText = "Утга / санамж", FillWeight = 35 });
            grid.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                DataRowView row = grid.Rows[e.RowIndex].DataBoundItem as DataRowView;
                if (row == null) return;
                ShowFeatured(row["ContentText"] as string, row["HintText"] as string);
            };
            root.Controls.Add(grid, 0, 2);
        }

        public void RefreshData()
        {
            LoadList();
            ShowRandom();
        }

        private void LoadList()
        {
            try
            {
                grid.DataSource = HeritageService.SearchProverbs(txtSearch.Text);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Өгөгдлийн сангийн алдаа:\n" + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowRandom()
        {
            try
            {
                HeritageItem item = HeritageService.GetRandomProverb();
                if (item == null) ShowFeatured("Зүйр цэцэн үг бүртгэгдээгүй байна.", null);
                else ShowFeatured(item.ContentText, item.HintText);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Өгөгдлийн сангийн алдаа:\n" + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowFeatured(string text, string hint)
        {
            lblFeatured.Text = string.IsNullOrEmpty(text) ? string.Empty : "«" + text + "»";
            lblFeaturedHint.Text = string.IsNullOrWhiteSpace(hint) ? string.Empty : hint;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) debounce.Dispose();
            base.Dispose(disposing);
        }
    }
}
