using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MongolHeritage
{
    
    public class CardPanel : Panel
    {
        public bool Glow { get; set; }
        public Color Accent { get; set; } = theme.BorderBlue;

        public CardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = theme.BgCard;
            ForeColor = theme.TextPrimary;
            Padding = new Padding(16);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);

            if (Glow)
            {
                foreach (var layer in new[] { (12F, 22), (8F, 40), (4F, 80) })
                {
                    using (Pen glow = new Pen(Color.FromArgb(layer.Item2, Accent), layer.Item1))
                    {
                        g.DrawRectangle(glow, r);
                    }
                }
            }
            using (Pen border = new Pen(Accent, 1.5F))
            {
                g.DrawRectangle(border, r);
            }
        }
    }
}
