using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MongolHeritage
{
    public class RiddleGamePanel : UserControl, IRefreshable
    {
        private readonly Label lblProgress;
        private readonly Label lblPoints;
        private readonly Label lblQuestion;
        private readonly Label lblHint;
        private readonly Label lblResult;
        private readonly TextBox txtAnswer;
        private readonly Button btnCheck;
        private readonly Button btnHint;
        private readonly Button btnSkip;

        private HeritageItem current;
        private bool solved;

        public RiddleGamePanel()
        {
            Dock = DockStyle.Fill;
            BackColor = theme.BgPrimary;

            CardPanel card = new CardPanel { Dock = DockStyle.Fill, Glow = true, Padding = new Padding(40, 28, 40, 28) };
            Controls.Add(card);

            TableLayoutPanel t = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = Color.Transparent
            };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));    // 0 progress + points
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100));    // 1 question
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));    // 2 hint
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));    // 3 answer
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));    // 4 buttons
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));    // 5 result
            card.Controls.Add(t);

            // 0: progress (зүүн) + оноо (баруун)
            lblProgress = theme.MakeLabel("", 10.5F, FontStyle.Regular, theme.TextMuted);
            lblProgress.Dock = DockStyle.Left; lblProgress.AutoSize = true;
            lblPoints = theme.MakeLabel("", 12F, FontStyle.Bold, theme.BorderBlue, ContentAlignment.MiddleRight);
            lblPoints.Dock = DockStyle.Right; lblPoints.AutoSize = true;
            Panel top = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            top.Controls.Add(lblProgress);
            top.Controls.Add(lblPoints);
            t.Controls.Add(top, 0, 0);

            // 1: асуулт
            lblQuestion = theme.MakeLabel("", 21F, FontStyle.Bold, theme.TextPrimary, ContentAlignment.MiddleCenter);
            t.Controls.Add(lblQuestion, 0, 1);

            // 2: санамж
            lblHint = theme.MakeLabel("", 11F, FontStyle.Italic, theme.TextMuted, ContentAlignment.MiddleCenter);
            t.Controls.Add(lblHint, 0, 2);

            // 3: хариулт
            txtAnswer = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0, 8, 0, 8) };
            theme.StyleInputBox(txtAnswer);
            txtAnswer.Font = theme.Ui(16F);
            txtAnswer.MaxLength = 150;
            txtAnswer.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; OnCheck(); }
            };
            t.Controls.Add(txtAnswer, 0, 3);

            // 4: товчнууд
            TableLayoutPanel btns = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = Color.Transparent };
            btns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44));
            btns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            btns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));

            btnCheck = new Button { Dock = DockStyle.Fill, Margin = new Padding(0, 6, 6, 6) };
            theme.StylePrimaryButton(btnCheck, "Шалгах");
            btnCheck.Click += (s, e) => OnCheck();

            btnHint = new Button { Dock = DockStyle.Fill, Margin = new Padding(6, 6, 6, 6) };
            theme.StyleGhostButton(btnHint, "Санамж");
            btnHint.Click += (s, e) => OnHint();

            btnSkip = new Button { Dock = DockStyle.Fill, Margin = new Padding(6, 6, 0, 6) };
            theme.StyleGhostButton(btnSkip, "Алгасах");
            btnSkip.Click += (s, e) => LoadNext(current != null ? current.ItemID : 0);

            btns.Controls.Add(btnCheck, 0, 0);
            btns.Controls.Add(btnHint, 1, 0);
            btns.Controls.Add(btnSkip, 2, 0);
            t.Controls.Add(btns, 0, 4);

            // 5: үр дүн
            lblResult = theme.MakeLabel("", 12F, FontStyle.Bold, theme.TextMuted, ContentAlignment.MiddleCenter);
            t.Controls.Add(lblResult, 0, 5);
        }

        public void RefreshData()
        {
            LoadNext(0);
        }

        private void LoadNext(int excludeItemId)
        {
            try
            {
                current = HeritageService.GetNextRiddle(Session.User.UserID, excludeItemId);
                solved = false;
                UpdateProgress();

                lblHint.Text = string.Empty;
                lblResult.Text = string.Empty;
                txtAnswer.Clear();
                btnCheck.Text = "Шалгах";

                if (current == null)
                {
                    lblQuestion.Text = "Баяр хүргэе! Та бүх оньсогыг таасан байна.\nШинэ оньсого нэмэгдэхийг хүлээнэ үү.";
                    lblPoints.Text = string.Empty;
                    SetInputsEnabled(false);
                    return;
                }

                lblQuestion.Text = current.ContentText;
                lblPoints.Text = "+" + current.PointValue + " оноо";
                SetInputsEnabled(true);
                txtAnswer.Focus();
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void SetInputsEnabled(bool on)
        {
            txtAnswer.Enabled = on;
            btnCheck.Enabled = on;
            btnHint.Enabled = on;
            btnSkip.Enabled = on;
        }

        private void UpdateProgress()
        {
            var stats = HeritageService.GetRiddleStats(Session.User.UserID);
            lblProgress.Text = "Таасан: " + stats.solved + " / " + stats.total + " оньсого";
        }

        private void OnHint()
        {
            if (current == null) return;
            lblHint.Text = string.IsNullOrWhiteSpace(current.HintText)
                ? "Энэ оньсогод санамж алга."
                : "Санамж: " + current.HintText;
        }

        private void OnCheck()
        {
            if (solved) { LoadNext(current != null ? current.ItemID : 0); return; }
            if (current == null) return;

            string answer = txtAnswer.Text.Trim();
            if (answer.Length == 0)
            {
                SetResult("Хариултаа бичнэ үү.", theme.TextMuted);
                return;
            }

            try
            {
                AnswerResult res = HeritageService.SubmitAnswer(Session.User.UserID, current.ItemID, answer);
                if (res.Correct)
                {
                    solved = true;
                    string shown = TextUtil.FirstAnswer(res.CorrectAnswer);
                    SetResult(res.AlreadySolved
                        ? "Та энэ оньсогыг өмнө нь таасан байна."
                        : "Зөв! +" + res.PointsAwarded + " оноо.   Хариулт: " + shown,
                        theme.Success);

                    txtAnswer.Enabled = false;
                    btnHint.Enabled = false;
                    btnSkip.Enabled = false;
                    btnCheck.Text = "Дараагийн оньсого  →";

                    Session.Reload();
                    UpdateProgress();
                }
                else
                {
                    SetResult("Буруу байна, дахин оролдоно уу.", theme.Danger);
                    txtAnswer.SelectAll();
                    txtAnswer.Focus();
                }
            }
            catch (InvalidOperationException ex)
            {
                SetResult(ex.Message, theme.Danger);
            }
            catch (SqlException ex)
            {
                ShowDbError(ex);
            }
        }

        private void SetResult(string text, Color color)
        {
            lblResult.ForeColor = color;
            lblResult.Text = text;
        }

        private static void ShowDbError(SqlException ex)
        {
            MessageBox.Show("Өгөгдлийн сангийн алдаа:\n" + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
