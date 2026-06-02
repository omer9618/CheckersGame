using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CheckersGame
{
    /// <summary>
    /// Custom game-over overlay dialog with winner display and action buttons.
    /// </summary>
    public class GameOverDialog : Form
    {
        private PieceColor _winner;
        private bool       _vsAI;

        public GameOverDialog(PieceColor winner, bool vsAI)
        {
            _winner = winner;
            _vsAI   = vsAI;

            Text            = "Game Over";
            ClientSize      = new Size(380, 280);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor       = GameConstants.BgDark;
            DoubleBuffered  = true;

            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            BuildControls();
        }

        private void BuildControls()
        {
            int btnW = 140, btnH = 44;
            int centerX = ClientSize.Width / 2;

            // Play Again
            var btnRetry = new StyledButton("↺  Play Again", GameConstants.Accent)
            {
                Location = new Point(centerX - btnW - 10, 200),
                Size     = new Size(btnW, btnH)
            };
            btnRetry.Click += (s, e) => { DialogResult = DialogResult.Retry; Close(); };

            // Menu
            var btnMenu = new StyledButton("⌂  Main Menu", Color.FromArgb(55, 55, 80))
            {
                Location = new Point(centerX + 10, 200),
                Size     = new Size(btnW, btnH)
            };
            btnMenu.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[] { btnRetry, btnMenu });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var bounds = new Rectangle(0, 0, Width, Height);

            // Background
            GameConstants.FillRoundedGradient(g, bounds, 16, GameConstants.BgMid, GameConstants.BgPanel);
            GameConstants.DrawRoundedBorder(g, bounds, 16, GameConstants.Accent, 2f);
            GameConstants.DrawGlow(g, bounds, 16, GameConstants.Accent, 4);

            bool isRed    = _winner == PieceColor.Red;
            Color wColor  = isRed ? GameConstants.PieceRedBase : GameConstants.PieceBlackTop;
            string wName  = isRed ? "Red" : "Black";

            // Trophy icon area
            var trophyRect = new Rectangle(Width / 2 - 28, 20, 56, 56);
            using (var tBg = new SolidBrush(Color.FromArgb(40, wColor)))
                g.FillEllipse(tBg, trophyRect);
            using (var tBorder = new Pen(Color.FromArgb(120, wColor), 2f))
                g.DrawEllipse(tBorder, trophyRect);
            using (var tFont = GameConstants.FontHeading(22f))
            using (var tBrush = new SolidBrush(GameConstants.AccentLight))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("♛", tFont, tBrush, new RectangleF(trophyRect.X, trophyRect.Y, trophyRect.Width, trophyRect.Height), sf);
            }

            // "GAME OVER" label
            using (var goFont = GameConstants.FontHeading(11f))
            using (var goBrush = new SolidBrush(GameConstants.TextSecondary))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("GAME OVER", goFont, goBrush, Width / 2f, 88f, sf);
            }

            // Winner text
            string winText = _vsAI && !isRed ? "AI Wins!" : $"{wName} Wins!";
            using (var wFont  = GameConstants.FontTitle(26f))
            using (var wBrush = new LinearGradientBrush(
                new PointF(0, 108), new PointF(0, 155), GameConstants.AccentLight, wColor))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(winText, wFont, wBrush, Width / 2f, 108f, sf);
            }

            // Subtitle
            string sub = _vsAI
                ? (isRed ? "You beat the AI!" : "The AI wins this round.")
                : "Well played!";
            using (var sFont  = GameConstants.FontBody(9.5f))
            using (var sBrush = new SolidBrush(GameConstants.TextSecondary))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(sub, sFont, sBrush, Width / 2f, 160f, sf);
            }
        }
    }
}
