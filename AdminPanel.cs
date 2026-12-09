using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MongolHeritage
{
    public class AdminPanel : UserControl, IRefreshable
    {
        private const int W = 330;

        private readonly ComboBox cmbType = new ComboBox();
        private readonly TextBox txtContent = new TextBox();
        private readonly TextBox txtAnswer = new TextBox();
        private readonly TextBox txtHint = new TextBox();
        private readonly NumericUpDown numPoints = new NumericUpDown();
        private readonly Label lblMsg;
        private readonly DataGridView grid = new DataGridView();

        public AdminPanel()
        {
            Dock = DockStyle.Fill;
            BackColor = theme.BgPrimary;

            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = theme.BgPrimary };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(root);

            // ---- зүүн: нэмэх маягт ----
            CardPanel form = new CardPanel { Dock = DockStyle.Fill, Glow = true, Margin = new Padding(0, 4, 16, 4), Padding = new Padding(26, 20, 26, 20) };
            FlowLayoutPanel flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.Transparent };
            form.Controls.Add(flow);

            AddCaption(flow, "Төрөл");
            theme.StyleCombo(cmbType);
            cmbType.Items.AddRange(new object[] { "Оньсого", "Зүйр цэцэн үг" });
            cmbType.SelectedIndex = 0;
            cmbType.Width = W;
            cmbType.SelectedIndexChanged += (s, e) => ToggleType();
            flow.Controls.Add(cmbType);

            AddCaption(flow, "Агуулга (асуулт / зүйр цэцэн үг)");
            theme.StyleInputBox(txtContent);
            txtContent.Multiline = true;
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.Size = new Size(W, 100);
            flow.Controls.Add(txtContent);

            AddCaption(flow, "Хариулт (олон хувилбарыг таслалаар: Гол ус, Гол)");
            theme.StyleInputBox(txtAnswer);
            txtAnswer.Width = W; txtAnswer.MaxLength = 300;
            flow.Controls.Add(txtAnswer);

            AddCaption(flow, "Санамж / утга");
            theme.StyleInputBox(txtHint);
            txtHint.Width = W; txtHint.MaxLength = 250;
            flow.Controls.Add(txtHint);

            AddCaption(flow, "Зөв таасан оноо");
            numPoints.Minimum = 0; numPoints.Maximum = 1000; numPoints.Value = 10;
            numPoints.BackColor = theme.BgInput; numPoints.ForeColor = theme.TextPrimary;
            numPoints.Font = theme.Ui(11F); numPoints.Width = 120;
            flow.Controls.Add(numPoints);

            Button btnAdd = new Button { Size = new Size(W, 46), Margin = new Padding(0, 20, 0, 6) };
            theme.StylePrimaryButton(btnAdd, "Нэмэх");
            btnAdd.Click += (s, e) => OnAdd();
            flow.Controls.Add(btnAdd);

            lblMsg = theme.MakeLabel("", 10F, FontStyle.Regular, theme.Success, ContentAlignment.TopLeft);
            lblMsg.Dock = DockStyle.None; lblMsg.Size = new Size(W, 44);
            flow.Controls.Add(lblMsg);

            root.Controls.Add(form, 0, 0);

            // ---- баруун: жагсаалт ----
            TableLayoutPanel right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = theme.BgPrimary };
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            theme.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", DataPropertyName = "ItemID", HeaderText = "ID", FillWeight = 9 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TypeName", HeaderText = "Төрөл", FillWeight = 16 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ContentText", HeaderText = "Агуулга", FillWeight = 45 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AnswerText", HeaderText = "Хариулт", FillWeight = 22 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PointValue", HeaderText = "Оноо", FillWeight = 10 });
            right.Controls.Add(grid, 0, 0);

            TableLayoutPanel actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            Button btnReload = new Button { Dock = DockStyle.Fill, Margin = new Padding(8, 10, 0, 6) };
            theme.StyleGhostButton(btnReload, "Шинэчлэх");
            btnReload.Click += (s, e) => LoadItems();
            Button btnDelete = new Button { Dock = DockStyle.Fill, Margin = new Padding(8, 10, 0, 6) };
            theme.StyleGhostButton(btnDelete, "Сонгосныг устгах");
            btnDelete.ForeColor = theme.Danger;
            btnDelete.Click += (s, e) => OnDelete();
            actions.Controls.Add(btnReload, 1, 0);
            actions.Controls.Add(btnDelete, 2, 0);
            right.Controls.Add(actions, 0, 1);

            root.Controls.Add(right, 1, 0);
        }

        private static void AddCaption(FlowLayoutPanel flow, string text)
        {
            Label l = theme.MakeLabel(text, 9.5F, FontStyle.Regular, theme.TextMuted);
            l.Dock = DockStyle.None;
            l.Size = new Size(W, 22);
            l.Margin = new Padding(0, 10, 0, 2);
            flow.Controls.Add(l);
        }

        public void RefreshData()
        {
            LoadItems();
        }

        private bool IsRiddle { get { return cmbType.SelectedIndex == 0; } }

        private void ToggleType()
        {
            txtAnswer.Enabled = IsRiddle;
            numPoints.Enabled = IsRiddle;
            if (!IsRiddle) { txtAnswer.Clear(); numPoints.Value = 0; }
            else if (numPoints.Value == 0) numPoints.Value = 10;
        }

        private void LoadItems()
        {
            try
            {
                grid.DataSource = HeritageService.GetAllItems();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Өгөгдлийн сангийн алдаа:\n" + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnAdd()
        {
            try
            {
                HeritageService.AddItem(
                    IsRiddle ? "Riddle" : "Proverb",
                    txtContent.Text,
                    IsRiddle ? txtAnswer.Text : null,
                    txtHint.Text,
                    IsRiddle ? (int)numPoints.Value : 0);

                txtContent.Clear(); txtAnswer.Clear(); txtHint.Clear();
                lblMsg.ForeColor = theme.Success;
                lblMsg.Text = "Амжилттай нэмлээ.";
                LoadItems();
                txtContent.Focus();
            }
            catch (InvalidOperationException ex)
            {
                lblMsg.ForeColor = theme.Danger;
                lblMsg.Text = ex.Message;
            }
            catch (SqlException ex)
            {
                lblMsg.ForeColor = theme.Danger;
                lblMsg.Text = "Өгөгдлийн сангийн алдаа: " + ex.Message;
            }
        }

        private void OnDelete()
        {
            if (grid.CurrentRow == null) return;
            DataRowView row = grid.CurrentRow.DataBoundItem as DataRowView;
            if (row == null) return;

            int id = Convert.ToInt32(row["ItemID"]);
            string text = row["ContentText"] as string ?? string.Empty;
            if (text.Length > 60) text = text.Substring(0, 60) + "...";

            if (MessageBox.Show("Устгах уу?\n\n" + text, "Баталгаажуулалт",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                HeritageService.DeactivateItem(id);
                LoadItems();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Өгөгдлийн сангийн алдаа:\n" + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
