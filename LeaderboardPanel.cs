using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MongolHeritage
{
    internal class PodiumCard : CardPanel
    {
        private readonly int place;
        private readonly Label lblStars;
        private readonly Label lblRank;
        private readonly Label lblName;
        private readonly Label lblUser;
        private readonly Label lblPoints;
        private readonly Label lblSolved;

        public PodiumCard(int place)
        {
            this.place = place;
            Glow = true;
            Dock = DockStyle.Fill;
            Padding = new Padding(14);
            Accent = place == 1 ? theme.BorderBlue : (place == 2 ? theme.AccentHover : theme.AccentBlue);

            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, BackColor = Color.Transparent };
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 17));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 12));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 10));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 27));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 14));

            lblStars = theme.MakeLabel(new string('★', 4 - place), 22F, FontStyle.Bold, Accent, ContentAlignment.MiddleCenter);
            lblRank = theme.MakeLabel(place + "-р байр", 12F, FontStyle.Bold, theme.TextMuted, ContentAlignment.MiddleCenter);
            lblName = theme.MakeLabel("—", 15F, FontStyle.Bold, theme.TextPrimary, ContentAlignment.MiddleCenter);
            lblName.AutoEllipsis = true;
            lblUser = theme.MakeLabel("", 10F, FontStyle.Regular, theme.TextMuted, ContentAlignment.MiddleCenter);
            lblPoints = theme.MakeLabel("", 26F, FontStyle.Bold, Accent, ContentAlignment.MiddleCenter);
            lblSolved = theme.MakeLabel("", 10.5F, FontStyle.Regular, theme.TextMuted, ContentAlignment.MiddleCenter);

            t.Controls.Add(lblStars, 0, 0);
            t.Controls.Add(lblRank, 0, 1);
            t.Controls.Add(lblName, 0, 2);
            t.Controls.Add(lblUser, 0, 3);
            t.Controls.Add(lblPoints, 0, 4);
            t.Controls.Add(lblSolved, 0, 5);
            Controls.Add(t);
        }

        public void SetData(LeaderRow r, bool isMe)
        {
            lblName.Text = r.FullName + (isMe ? "  (Та)" : "");
            lblUser.Text = "@" + r.Username;
            lblPoints.Text = r.TotalPoints + " оноо";
            lblSolved.Text = "Таасан: " + r.SolvedCount;
        }

        public void SetEmpty()
        {
            lblName.Text = "Сул байр";
            lblUser.Text = string.Empty;
            lblPoints.Text = "—";
            lblSolved.Text = string.Empty;
        }
    }

    public class LeaderboardPanel : UserControl, IRefreshable
    {
        private readonly PodiumCard[] cards = { new PodiumCard(1), new PodiumCard(2), new PodiumCard(3) };
        private readonly Label lblMy;

        public LeaderboardPanel()
        {
            Dock = DockStyle.Fill;
            BackColor = theme.BgPrimary;

            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = theme.BgPrimary };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            Controls.Add(root);

            root.Controls.Add(theme.MakeLabel("Хамгийн өндөр оноотой эхний 3 тоглогч", 12F, FontStyle.Regular, theme.TextMuted), 0, 0);

            // Подиум: 2-р | 1-р (өндөр) | 3-р
            TableLayoutPanel podium = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = theme.BgPrimary };
            for (int i = 0; i < 3; i++) podium.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards[0].Margin = new Padding(10, 6, 10, 20);
            cards[1].Margin = new Padding(10, 70, 10, 20);
            cards[2].Margin = new Padding(10, 70, 10, 20);
            podium.Controls.Add(cards[1], 0, 0);
            podium.Controls.Add(cards[0], 1, 0);
            podium.Controls.Add(cards[2], 2, 0);
            root.Controls.Add(podium, 0, 1);

            TableLayoutPanel bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
            lblMy = theme.MakeLabel("", 12F, FontStyle.Bold, theme.BorderBlue);
            Button btnReload = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 10) };
            theme.StyleGhostButton(btnReload, "Шинэчлэх");
            btnReload.Click += (s, e) => RefreshData();
            bottom.Controls.Add(lblMy, 0, 0);
            bottom.Controls.Add(btnReload, 1, 0);
            root.Controls.Add(bottom, 0, 2);
        }

        public void RefreshData()
        {
            try
            {
                Session.Reload();
                var top = HeritageService.GetTop3();
                int myId = Session.User.UserID;
                for (int i = 0; i < cards.Length; i++)
                {
                    if (i < top.Count) cards[i].SetData(top[i], top[i].UserID == myId);
                    else cards[i].SetEmpty();
                }
                int rank = HeritageService.GetRank(myId);
                lblMy.Text = "Таны байр: " + rank + "-р   ·   " + Session.User.TotalPoints + " оноо";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Өгөгдлийн сангийн алдаа:\n" + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
