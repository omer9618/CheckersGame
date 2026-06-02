using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CheckersGame
{
    public partial class HomeMenu : Form
    {
        private StyledButton btnPvP;
        private StyledButton btnPvA;
        private StyledButton btnExit;
        private Panel headerPanel;

        public HomeMenu()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            // ── Form ────────────────────────────────────────────────
            Text            = "Checkers";
            ClientSize      = new Size(520, 600);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = GameConstants.BgDark;
            DoubleBuffered  = true;

            // ── Header / logo area ──────────────────────────────────
            headerPanel = new Panel
            {
                Location      = new Point(0, 0),
                Size          = new Size(520, 200),
                BackColor     = Color.Transparent
            };
            headerPanel.Paint += HeaderPanel_Paint;
            Controls.Add(headerPanel);

            // ── Buttons ─────────────────────────────────────────────
            int btnW = 320, btnH = 54, btnX = (520 - 320) / 2;

            btnPvP = new StyledButton("⚔   Player vs Player", GameConstants.Accent)
            {
                Location = new Point(btnX, 230),
                Size     = new Size(btnW, btnH)
            };
            btnPvP.Click += (s, e) => { new MainForm().Show(); Hide(); };

            btnPvA = new StyledButton("🤖   Player vs AI", GameConstants.Accent)
            {
                Location = new Point(btnX, 305),
                Size     = new Size(btnW, btnH)
            };
            btnPvA.Click += (s, e) => { new SelectLevel().Show(); Hide(); };

            btnExit = new StyledButton("✕   Exit", Color.FromArgb(140, 50, 50))
            {
                Location = new Point(btnX, 400),
                Size     = new Size(btnW, btnH)
            };
            btnExit.Click += BtnExit_Click;

            Controls.AddRange(new Control[] { btnPvP, btnPvA, btnExit });

            // ── Subtle footer label ─────────────────────────────────
            var footer = new Label
            {
                Text      = "Classic Checkers  •  Two-player & AI modes",
                ForeColor = GameConstants.TextMuted,
                BackColor = Color.Transparent,
                Font      = GameConstants.FontSmall(8f),
                AutoSize  = false,
                Size      = new Size(520, 20),
                Location  = new Point(0, 565),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(footer);
        }

        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode      = SmoothingMode.AntiAlias;
            g.TextRenderingHint  = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var bounds = new Rectangle(0, 0, headerPanel.Width, headerPanel.Height);

            // Background gradient
            using (var bg = new LinearGradientBrush(bounds, GameConstants.BgMid, GameConstants.BgDark, 90f))
                g.FillRectangle(bg, bounds);

            // Decorative gold line across bottom
            using (var lineBrush = new LinearGradientBrush(
                new Point(60, headerPanel.Height - 1), new Point(headerPanel.Width - 60, headerPanel.Height - 1),
                Color.Transparent, Color.Transparent))
            {
                var blend = new ColorBlend(3);
                blend.Colors    = new[] { Color.Transparent, GameConstants.Accent, Color.Transparent };
                blend.Positions = new[] { 0f, 0.5f, 1f };
                lineBrush.InterpolationColors = blend;
                g.DrawLine(new Pen(lineBrush, 1.5f), 60, headerPanel.Height - 1, headerPanel.Width - 60, headerPanel.Height - 1);
            }

            // Checkerboard pattern (decorative, top area)
            int tileSize = 22;
            using (var darkTile  = new SolidBrush(Color.FromArgb(18, GameConstants.SquareDark)))
            using (var lightTile = new SolidBrush(Color.FromArgb(10, GameConstants.SquareLight)))
            {
                for (int r = 0; r < 5; r++)
                    for (int c = 0; c < 24; c++)
                    {
                        var tileRect = new Rectangle(c * tileSize, r * tileSize, tileSize, tileSize);
                        g.FillRectangle((r + c) % 2 == 0 ? lightTile : darkTile, tileRect);
                    }
            }

            // Title text "CHECKERS"
            string title = "CHECKERS";
            using (var titleFont = GameConstants.FontTitle(34f))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // Shadow
                using (var shadow = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
                    g.DrawString(title, titleFont, shadow, new RectangleF(2, 72, headerPanel.Width, 70), sf);

                // Gold gradient text
                var textRect = new RectangleF(0, 70, headerPanel.Width, 70);
                using (var textBrush = new LinearGradientBrush(
                    new PointF(0, 70), new PointF(0, 140),
                    GameConstants.AccentLight, GameConstants.Accent))
                    g.DrawString(title, titleFont, textBrush, textRect, sf);
            }

            // Subtitle
            using (var subFont = GameConstants.FontBody(10f))
            using (var subBrush = new SolidBrush(GameConstants.TextSecondary))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("Choose your game mode", subFont, subBrush, headerPanel.Width / 2f, 148, sf);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
                Application.Exit();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Dark background fill below header
            using (var bg = new SolidBrush(GameConstants.BgDark))
                g.FillRectangle(bg, new Rectangle(0, 200, Width, Height - 200));
        }
    }
}
