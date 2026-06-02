using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CheckersGame
{
    /// <summary>
    /// A clickable difficulty selection card with icon, name, description, and star rating.
    /// </summary>
    public class DifficultyCard : Control
    {
        private bool   _hover;
        private bool   _pressed;
        private string _title;
        private string _desc;
        private string _stars;
        private Color  _accent;
        private Color  _accentDim;

        public DifficultyCard(string title, string desc, Color accent, Color accentDim, string stars)
        {
            _title    = title;
            _desc     = desc;
            _accent   = accent;
            _accentDim = accentDim;
            _stars    = stars;

            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover   = true;  Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover   = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true;  Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp  (MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e);   }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var bounds = new Rectangle(0, 0, Width, Height);
            int r      = 12;

            // Background
            Color bgTop = _hover
                ? Color.FromArgb(60, _accent)
                : Color.FromArgb(30, 30, 48);
            Color bgBot = _hover
                ? Color.FromArgb(25, _accent)
                : Color.FromArgb(20, 20, 32);

            if (_pressed)
            {
                bgTop = Color.FromArgb(80, _accentDim);
                bgBot = Color.FromArgb(40, _accentDim);
            }

            GameConstants.FillRoundedGradient(g, bounds, r, bgTop, bgBot);

            // Border
            Color border = _hover ? _accent : Color.FromArgb(50, _accent);
            GameConstants.DrawRoundedBorder(g, bounds, r, border, _hover ? 2f : 1f);

            if (_hover && !_pressed)
                GameConstants.DrawGlow(g, bounds, r, _accent, 3);

            // Left accent bar
            var bar = new Rectangle(0, 10, 4, Height - 20);
            using (var barB = new LinearGradientBrush(bar, _accent, _accentDim, 90f))
            using (var barPath = GameConstants.RoundedRect(bar, 2))
                g.FillPath(barB, barPath);

            // Title
            using (var tf = GameConstants.FontHeading(13f))
            using (var tb = new SolidBrush(_hover ? Color.White : GameConstants.TextPrimary))
                g.DrawString(_title, tf, tb, new PointF(18, 12));

            // Description
            using (var df = GameConstants.FontBody(8.5f))
            using (var db = new SolidBrush(GameConstants.TextSecondary))
                g.DrawString(_desc, df, db, new PointF(18, 42));

            // Stars (right aligned)
            using (var sf2 = GameConstants.FontSemi(12f))
            using (var sb2 = new SolidBrush(_hover ? _accent : Color.FromArgb(150, _accent)))
            {
                var fmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
                g.DrawString(_stars, sf2, sb2,
                    new RectangleF(0, 0, Width - 16, Height), fmt);
            }
        }
    }
}
