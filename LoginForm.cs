using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MongolHeritage
{
    public class LoginForm : Form
    {
        private const int W = 336;

        private TextBox txtFull, txtUser, txtPass, txtPass2;
        private Label lblFull, lblUser, lblPass, lblPass2, lblMsg;
        private Button btnSubmit;
        private LinkLabel lnkSwitch;
        private bool registerMode;

        public LoginForm()
        {
            Text = "Монгол Өв — Нэвтрэх";
            ClientSize = new Size(460, 660);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = theme.BgPrimary;
            ForeColor = theme.TextPrimary;
            Font = theme.Ui(10.5F);

            CardPanel card = new CardPanel
            {
                Glow = true,
                Location = new Point(30, 30),
                Size = new Size(400, 600),
                Padding = new Padding(32, 28, 32, 20)
            };
            Controls.Add(card);

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };
            card.Controls.Add(flow);

            Label title = theme.MakeLabel("МОНГОЛ ӨВ", 24F, FontStyle.Bold, theme.BorderBlue, ContentAlignment.MiddleCenter);
            title.Dock = DockStyle.None; title.Size = new Size(W, 50);
            Label sub = theme.MakeLabel("Оньсого  ·  Зүйр цэцэн үг", 11F, FontStyle.Regular, theme.TextMuted, ContentAlignment.MiddleCenter);
            sub.Dock = DockStyle.None; sub.Size = new Size(W, 30); sub.Margin = new Padding(0, 0, 0, 14);
            flow.Controls.Add(title);
            flow.Controls.Add(sub);

            txtFull = AddField(flow, "Овог нэр", false, out lblFull);
            txtUser = AddField(flow, "Нэвтрэх нэр", false, out lblUser);
            txtPass = AddField(flow, "Нууц үг", true, out lblPass);
            txtPass2 = AddField(flow, "Нууц үг давтах", true, out lblPass2);

            btnSubmit = new Button { Size = new Size(W, 46), Margin = new Padding(0, 22, 0, 6) };
            theme.StylePrimaryButton(btnSubmit, "Нэвтрэх");
            btnSubmit.Click += (s, e) => Submit();
            flow.Controls.Add(btnSubmit);

            lnkSwitch = new LinkLabel
            {
                Size = new Size(W, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                LinkColor = theme.BorderBlue,
                ActiveLinkColor = theme.AccentHover,
                VisitedLinkColor = theme.BorderBlue,
                LinkBehavior = LinkBehavior.HoverUnderline,
                BackColor = Color.Transparent
            };
            lnkSwitch.LinkClicked += (s, e) => SetMode(!registerMode);
            flow.Controls.Add(lnkSwitch);

            lblMsg = theme.MakeLabel("", 10F, FontStyle.Regular, theme.Danger, ContentAlignment.TopCenter);
            lblMsg.Dock = DockStyle.None; lblMsg.Size = new Size(W, 56);
            flow.Controls.Add(lblMsg);

            AcceptButton = btnSubmit;
            SetMode(false);
            ActiveControl = txtUser;
        }

        private TextBox AddField(FlowLayoutPanel flow, string caption, bool password, out Label label)
        {
            label = theme.MakeLabel(caption, 9.5F, FontStyle.Regular, theme.TextMuted);
            label.Dock = DockStyle.None;
            label.Size = new Size(W, 22);
            label.Margin = new Padding(0, 10, 0, 2);

            TextBox txt = new TextBox { Width = W, Margin = new Padding(0, 0, 0, 2), UseSystemPasswordChar = password };
            theme.StyleInputBox(txt);

            flow.Controls.Add(label);
            flow.Controls.Add(txt);
            return txt;
        }

        private void SetMode(bool register)
        {
            registerMode = register;
            lblFull.Visible = txtFull.Visible = register;
            lblPass2.Visible = txtPass2.Visible = register;
            btnSubmit.Text = register ? "Бүртгүүлэх" : "Нэвтрэх";
            lnkSwitch.Text = register ? "Бүртгэлтэй юу? Нэвтрэх" : "Шинэ хэрэглэгч үү? Бүртгүүлэх";
            lblMsg.Text = string.Empty;
        }

        private void Fail(string message)
        {
            lblMsg.ForeColor = theme.Danger;
            lblMsg.Text = message;
        }

        private void Submit()
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            if (username.Length < 3) { Fail("Нэвтрэх нэр хамгийн багадаа 3 тэмдэгт байна."); return; }
            if (password.Length < 4) { Fail("Нууц үг хамгийн багадаа 4 тэмдэгт байна."); return; }

            try
            {
                UserInfo user;
                if (registerMode)
                {
                    if (string.IsNullOrWhiteSpace(txtFull.Text)) { Fail("Овог нэрээ бичнэ үү."); return; }
                    if (password != txtPass2.Text) { Fail("Нууц үг хоорондоо таарахгүй байна."); return; }
                    user = AuthService.Register(username, txtFull.Text.Trim(), password);
                }
                else
                {
                    user = AuthService.Login(username, password);
                    if (user == null) { Fail("Нэвтрэх нэр эсвэл нууц үг буруу байна."); return; }
                }

                Session.User = user;
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException ex) { Fail(ex.Message); }
            catch (SqlException ex) { Fail("Өгөгдлийн сангийн алдаа: " + ex.Message); }
        }
    }
}
