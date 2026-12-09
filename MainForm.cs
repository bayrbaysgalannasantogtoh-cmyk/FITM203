using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MongolHeritage
{
    public class MainForm : Form
    {
        private readonly Panel host = new Panel();
        private readonly FlowLayoutPanel nav = new FlowLayoutPanel();
        private readonly Label lblTitle;
        private readonly Label lblUser;
        private readonly Label lblPoints;
        private readonly Dictionary<Button, UserControl> pages = new Dictionary<Button, UserControl>();
        private readonly Dictionary<Button, string> titles = new Dictionary<Button, string>();
        private Button firstButton;

        public MainForm()
        {
            Text = "Монгол Өв — Оньсого ба Зүйр цэцэн үг";
            ClientSize = new Size(1120, 720);
            MinimumSize = new Size(1000, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Dizain.BgPrimary;
            ForeColor = Dizain.TextPrimary;
            Font = Dizain.Ui(10.5F);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Dizain.BgPrimary
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            // ---- Хажуугийн цэс ----
            Panel side = BuildSidebar();
            root.Controls.Add(side, 0, 0);
            root.SetRowSpan(side, 2);

            // ---- Дээд толгой ----
            lblTitle = Dizain.MakeLabel("", 20F, FontStyle.Bold, Dizain.TextPrimary);
            lblTitle.Padding = new Padding(28, 0, 0, 0);
            lblUser = Dizain.MakeLabel("", 11F, FontStyle.Bold, Dizain.TextPrimary, ContentAlignment.BottomRight);
            lblPoints = Dizain.MakeLabel("", 10F, FontStyle.Regular, Dizain.BorderBlue, ContentAlignment.TopRight);

            TableLayoutPanel chip = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 0, 28, 0) };
            chip.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            chip.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            chip.Controls.Add(lblUser, 0, 0);
            chip.Controls.Add(lblPoints, 0, 1);

            TableLayoutPanel header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Dizain.BgPrimary };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 380));
            header.Controls.Add(lblTitle, 0, 0);
            header.Controls.Add(chip, 1, 0);
            root.Controls.Add(header, 1, 0);

            // ---- Агуулгын хэсэг ----
            host.Dock = DockStyle.Fill;
            host.BackColor = Dizain.BgPrimary;
            host.Padding = new Padding(24, 8, 24, 24);
            root.Controls.Add(host, 1, 1);

            AddPage("Оньсого таах", "Оньсого таах", new Onisogo());
            AddPage("Зүйр цэцэн үг", "Монгол ардын зүйр цэцэн үг", new ZuirUg());
            AddPage("Тэргүүлэгчид", "Top 3 тэргүүлэгчид", new Terguulegchid());
            if (Session.User.IsAdmin)
                AddPage("Удирдлага", "Агуулга удирдах", new UdirdlagaSambar());

            UpdateUserChip();
            Session.Changed += UpdateUserChip;
            FormClosed += (s, e) => Session.Changed -= UpdateUserChip;

            ShowPage(firstButton);
        }

        private Panel BuildSidebar()
        {
            Panel side = new Panel { Dock = DockStyle.Fill, BackColor = Dizain.BgCard };

            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            side.Controls.Add(t);

            Label brand = Dizain.MakeLabel("МОНГОЛ ӨВ", 17F, FontStyle.Bold, Dizain.BorderBlue, ContentAlignment.MiddleLeft);
            brand.Padding = new Padding(22, 0, 0, 0);
            t.Controls.Add(brand, 0, 0);

            nav.Dock = DockStyle.Fill;
            nav.FlowDirection = FlowDirection.TopDown;
            nav.WrapContents = false;
            nav.BackColor = Dizain.BgCard;
            t.Controls.Add(nav, 0, 1);

            Button logout = new Button { Dock = DockStyle.Fill, Margin = new Padding(18, 12, 18, 16) };
            Dizain.StyleGhostButton(logout, "Гарах");
            logout.Click += (s, e) => DialogResult = DialogResult.Retry;
            t.Controls.Add(logout, 0, 2);

            // Цэсийн баруун ирмэгийн цэнхэр зураас
            side.Paint += (s, e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(90, Dizain.BorderBlue), 1F))
                    e.Graphics.DrawLine(p, side.Width - 1, 0, side.Width - 1, side.Height);
            };
            return side;
        }

        private void AddPage(string navText, string title, UserControl page)
        {
            Button btn = new Button
            {
                Text = "   " + navText,
                Width = 240,
                Height = 54,
                Margin = new Padding(0),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = Dizain.Ui(11F),
                ForeColor = Dizain.TextMuted,
                BackColor = Dizain.BgCard,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Dizain.BgSelected;
            btn.Click += (s, e) => ShowPage(btn);
            nav.Controls.Add(btn);

            page.Dock = DockStyle.Fill;
            page.Visible = false;
            host.Controls.Add(page);

            pages[btn] = page;
            titles[btn] = title;
            if (firstButton == null) firstButton = btn;
        }

        private void ShowPage(Button active)
        {
            foreach (KeyValuePair<Button, UserControl> kv in pages)
            {
                bool on = kv.Key == active;
                kv.Value.Visible = on;
                kv.Key.BackColor = on ? Dizain.BgSelected : Dizain.BgCard;
                kv.Key.ForeColor = on ? Dizain.TextPrimary : Dizain.TextMuted;
            }
            lblTitle.Text = titles[active];
            IRefreshable r = pages[active] as IRefreshable;
            if (r != null) r.RefreshData();
        }

        private void UpdateUserChip()
        {
            UserInfo u = Session.User;
            if (u == null) return;
            lblUser.Text = u.FullName + (u.IsAdmin ? "   ·   Админ" : "");
            lblPoints.Text = "★ " + u.TotalPoints + " оноо   ·   " + u.SolvedCount + " оньсого таасан";
        }
    }
}
