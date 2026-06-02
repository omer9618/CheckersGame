using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CheckersGame
{
    public partial class SelectLevel : Form
    {
        public AIDifficulty SelectedDifficulty { get; private set; }

        private Panel headerPanel;
        private DifficultyCard cardEasy;
        private DifficultyCard cardMed;
        private DifficultyCard cardHard;
        private StyledButton   btnBack;

        public SelectLevel()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            Text            = "Select Difficulty";
            ClientSize      = new Size(520, 620);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = GameConstants.BgDark;
            DoubleBuffered  = true;

            // ── Header ──────────────────────────────────────────────
            headerPanel = new Panel
            {
                Location  = new Point(0, 0),
                Size      = new Size(520, 160),
                BackColor = Color.Transparent
            };
            headerPanel.Paint += HeaderPanel_Paint;
            Controls.Add(headerPanel);

            // ── Difficulty cards ────────────────────────────────────
            int cardW = 420, cardH = 90, cardX = (520 - cardW) / 2;

            cardEasy = new DifficultyCard("Easy",
                "Relaxed play — perfect for beginners",
                Color.FromArgb(60, 160, 80),
                Color.FromArgb(40, 120, 60), "★☆☆")
            {
                Location = new Point(cardX, 185),
                Size     = new Size(cardW, cardH)
            };
            cardEasy.Click += (s, e) => LaunchGame(AIDifficulty.Easy);

            cardMed = new DifficultyCard("Medium",
                "A balanced challenge for most players",
                Color.FromArgb(195, 140, 50),
                Color.FromArgb(140, 95,  30), "★★☆")
            {
                Location = new Point(cardX, 295),
                Size     = new Size(cardW, cardH)
            };
            cardMed.Click += (s, e) => LaunchGame(AIDifficulty.Medium);

            cardHard = new DifficultyCard("Hard",
                "Maximum depth — bring your A-game",
                Color.FromArgb(190, 55, 55),
                Color.FromArgb(140, 30, 30), "★★★")
            {
                Location = new Point(cardX, 405),
                Size     = new Size(cardW, cardH)
            };
            cardHard.Click += (s, e) => LaunchGame(AIDifficulty.Hard);

            Controls.AddRange(new Control[] { cardEasy, cardMed, cardHard });

            // ── Back button ─────────────────────────────────────────
            btnBack = new StyledButton("← Back", Color.FromArgb(55, 55, 80))
            {
                Location = new Point(50, 530),
                Size     = new Size(120, 42)
            };
            btnBack.Click += (s, e) => { new HomeMenu().Show(); Hide(); };
            Controls.Add(btnBack);

            // Footer hint
            var hint = new Label
            {
                Text      = "You play as Red  •  AI plays as Black",
                ForeColor = GameConstants.TextMuted,
                BackColor = Color.Transparent,
                Font      = GameConstants.FontSmall(8f),
                AutoSize  = false,
                Size      = new Size(520, 20),
                Location  = new Point(0, 590),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(hint);
        }

        private void HeaderPanel_Paint(object sender, PaintEventArgs e)
        {
            var g      = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            var bounds = new Rectangle(0, 0, headerPanel.Width, headerPanel.Height);
            using (var bg = new LinearGradientBrush(bounds, GameConstants.BgMid, GameConstants.BgDark, 90f))
                g.FillRectangle(bg, bounds);

            // Bottom accent line
            using (var lb = new LinearGradientBrush(
                new Point(60, headerPanel.Height - 1), new Point(headerPanel.Width - 60, headerPanel.Height - 1),
                Color.Transparent, Color.Transparent))
            {
                var blend = new ColorBlend(3)
                {
                    Colors    = new[] { Color.Transparent, GameConstants.Accent, Color.Transparent },
                    Positions = new[] { 0f, 0.5f, 1f }
                };
                lb.InterpolationColors = blend;
                g.DrawLine(new Pen(lb, 1.5f), 60, headerPanel.Height - 1, headerPanel.Width - 60, headerPanel.Height - 1);
            }

            // Title
            using (var f  = GameConstants.FontTitle(26f))
            using (var tb = new LinearGradientBrush(new PointF(0, 40), new PointF(0, 100),
                                                    GameConstants.AccentLight, GameConstants.Accent))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("SELECT DIFFICULTY", f, tb, new RectangleF(0, 30, headerPanel.Width, 70), sf);
            }

            using (var sf = new SolidBrush(GameConstants.TextSecondary))
            using (var f  = GameConstants.FontBody(9.5f))
            {
                var fmt = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("Player vs AI", f, sf, headerPanel.Width / 2f, 112f, fmt);
            }
        }

        private void LaunchGame(AIDifficulty difficulty)
        {
            SelectedDifficulty = difficulty;
            var mainForm = new MainForm(true, difficulty);
            Hide();
            mainForm.FormClosed += (s, args) => Close();
            mainForm.ShowDialog(this);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
                Application.Exit();
        }
    }
}
