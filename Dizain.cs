using System;
using System.Drawing;
using System.Windows.Forms;

namespace MongolHeritage
{
    public static class theme
    {
        public static readonly Color BgPrimary = Color.FromArgb(11, 15, 23);
        public static readonly Color BgCard = Color.FromArgb(18, 24, 38);
        public static readonly Color BgInput = Color.FromArgb(15, 23, 42);
        public static readonly Color BgSelected = Color.FromArgb(23, 37, 84);
        public static readonly Color TextPrimary = Color.FromArgb(248, 250, 252);
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);
        public static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentHover = Color.FromArgb(59, 130, 246);
        public static readonly Color BorderBlue = Color.FromArgb(56, 189, 248);
        public static readonly Color Success = Color.FromArgb(52, 211, 153);
        public static readonly Color Danger = Color.FromArgb(248, 113, 113);

        public static Font Ui(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font("Segoe UI", size, style);
        }

        public static Label MakeLabel(string text, float size, FontStyle style, Color color,
                                      ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            return new Label
            {
                Text = text,
                Font = Ui(size, style),
                ForeColor = color,
                BackColor = Color.Transparent,
                TextAlign = align,
                AutoSize = false,
                Dock = DockStyle.Fill
            };
        }

        public static void StylePrimaryButton(Button btn, string text)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = BorderBlue;
            btn.UseVisualStyleBackColor = false;
            btn.BackColor = AccentBlue;
            btn.ForeColor = TextPrimary;
            btn.Font = Ui(10.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => { if (btn.Enabled) btn.BackColor = AccentHover; };
            btn.MouseLeave += (s, e) => btn.BackColor = AccentBlue;
        }

        public static void StyleGhostButton(Button btn, string text)
        {
            btn.Text = text;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = AccentBlue;
            btn.UseVisualStyleBackColor = false;
            btn.BackColor = BgInput;
            btn.ForeColor = TextPrimary;
            btn.Font = Ui(10.5F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => { if (btn.Enabled) btn.BackColor = BgSelected; };
            btn.MouseLeave += (s, e) => btn.BackColor = BgInput;
        }

        public static void StyleInputBox(TextBox txt)
        {
            txt.BackColor = BgInput;
            txt.ForeColor = TextPrimary;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = Ui(11F);
        }

        public static void StyleCombo(ComboBox cmb)
        {
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = BgInput;
            cmb.ForeColor = TextPrimary;
            cmb.Font = Ui(11F);
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = BgPrimary;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(30, 41, 59);
            g.EnableHeadersVisualStyles = false;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.AutoGenerateColumns = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 40;

            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = BgCard,
                ForeColor = BorderBlue,
                Font = Ui(10F, FontStyle.Bold),
                SelectionBackColor = BgCard,
                SelectionForeColor = BorderBlue,
                Padding = new Padding(8, 0, 0, 0)
            };
            g.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = BgPrimary,
                ForeColor = TextPrimary,
                SelectionBackColor = BgSelected,
                SelectionForeColor = TextPrimary,
                Font = Ui(10.5F),
                WrapMode = DataGridViewTriState.True,
                Padding = new Padding(8, 6, 8, 6)
            };
            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle(g.DefaultCellStyle)
            {
                BackColor = Color.FromArgb(14, 20, 32)
            };
        }
    }
}
