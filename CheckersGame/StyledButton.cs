using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CheckersGame
{
    /// <summary>
    /// A fully owner-drawn button with gradient fill, rounded corners, and hover/press states.
    /// </summary>
    public class StyledButton : Control
    {
        private bool   _hover;
        private bool   _pressed;
        private Color  _accentColor;
        private string _text;

        public new string Text
        {
            get => _text;
            set { _text = value; Invalidate(); }
        }

        public StyledButton(string text, Color accentColor)
        {
            _text        = text;
            _accentColor = accentColor;

            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            Cursor = Cursors.Hand;
            Font   = GameConstants.FontSemi(10.5f);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover   = true;  Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover   = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true;  Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp  (MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e);   }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g      = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var bounds = new Rectangle(0, 0, Width, Height);
            int radius = 10;

            // Choose state colors
            Color topColor, botColor;
            if (_pressed)
            {
                topColor = Darken(_accentColor, 0.55f);
                botColor = Darken(_accentColor, 0.40f);
            }
            else if (_hover)
            {
                topColor = Blend(_accentColor, Color.White, 0.18f);
                botColor = _accentColor;
            }
            else
            {
                topColor = GameConstants.BtnNormal;
                botColor = Darken(GameConstants.BtnNormal, 0.75f);
            }

            // Fill
            GameConstants.FillRoundedGradient(g, bounds, radius, topColor, botColor);

            // Border
            Color borderColor = _hover || _pressed
                ? _accentColor
                : Color.FromArgb(80, _accentColor);
            GameConstants.DrawRoundedBorder(g, bounds, radius, borderColor, 1.5f);

            // Glow on hover
            if (_hover && !_pressed)
                GameConstants.DrawGlow(g, bounds, radius, _accentColor, 3);

            // Text
            Color textColor = _hover || _pressed
                ? GameConstants.BtnText
                : GameConstants.TextSecondary;

            using (var tb = new SolidBrush(textColor))
            {
                var sf = new StringFormat
                {
                    Alignment     = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString(_text, Font, tb, new RectangleF(0, 0, Width, Height), sf);
            }
        }

        private static Color Darken(Color c, float factor)
            => Color.FromArgb(c.A,
                Clamp((int)(c.R * factor)),
                Clamp((int)(c.G * factor)),
                Clamp((int)(c.B * factor)));

        private static Color Blend(Color a, Color b, float t)
            => Color.FromArgb(
                Clamp((int)(a.R + (b.R - a.R) * t)),
                Clamp((int)(a.G + (b.G - a.G) * t)),
                Clamp((int)(a.B + (b.B - a.B) * t)));

        private static int Clamp(int v) => Math.Max(0, Math.Min(255, v));
    }
}
