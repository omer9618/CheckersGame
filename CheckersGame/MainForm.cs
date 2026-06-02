using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace CheckersGame
{
    public partial class MainForm : Form
    {
        // ── Constants ────────────────────────────────────────────────
        private const int SQ   = GameConstants.SQUARE_SIZE;   // 65
        private const int MARG = GameConstants.PIECE_MARGIN;  // 7
        private const int BORD = GameConstants.BOARD_BORDER;  // 6
        private const int BOARD_PX = SQ * 8;                  // 520

        // ── State ────────────────────────────────────────────────────
        private GameManager  gameManager;
        private Point?       selectedPosition;
        private List<Point>  possibleMoves = new List<Point>();
        private bool         aiMode;

        // ── Controls ─────────────────────────────────────────────────
        private Panel        boardPanel;
        private Panel        sidePanel;
        private Label        lblTurnName;
        private Label        lblTurnSub;
        private Label        lblRedCount;
        private Label        lblBlackCount;
        private StyledButton btnRestart;
        private StyledButton btnBack;
        private Panel        redPlayerCard;
        private Panel        blackPlayerCard;

        // ── Layout dims ──────────────────────────────────────────────
        private const int SIDE_W     = 210;
        private const int MARGIN     = 24;
        private const int FORM_W     = BOARD_PX + SIDE_W + MARGIN * 3 + BORD * 2;
        private const int FORM_H     = BOARD_PX + MARGIN * 2 + BORD * 2;

        public MainForm(bool aiMode = false, AIDifficulty difficulty = AIDifficulty.Medium)
        {
            this.aiMode = aiMode;
            InitializeComponent();
            BuildUI();
            InitGame();

            if (aiMode)
            {
                gameManager.restartGamebtn(true, difficulty);
                RefreshSidebar();
            }
        }

        // ─────────────────────────────────────────────────────────────
        // UI Construction
        // ─────────────────────────────────────────────────────────────
        private void BuildUI()
        {
            Text            = "Checkers";
            ClientSize      = new Size(FORM_W, FORM_H);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = GameConstants.BgDark;
            DoubleBuffered  = true;

            // ── Board panel ─────────────────────────────────────────
            int boardLeft = MARGIN;
            int boardTop  = MARGIN;

            boardPanel = new Panel
            {
                Location      = new Point(boardLeft, boardTop),
                Size          = new Size(BOARD_PX + BORD * 2, BOARD_PX + BORD * 2),
                BackColor     = Color.Transparent
            };
            boardPanel.Paint     += BoardPanel_Paint;
            boardPanel.MouseDown += BoardPanel_MouseDown;
            Controls.Add(boardPanel);

            // ── Sidebar ─────────────────────────────────────────────
            int sideLeft = boardPanel.Right + MARGIN;
            int sideTop  = MARGIN;

            sidePanel = new Panel
            {
                Location  = new Point(sideLeft, sideTop),
                Size      = new Size(SIDE_W, FORM_H - MARGIN * 2),
                BackColor = Color.Transparent
            };
            sidePanel.Paint += SidePanel_Paint;
            Controls.Add(sidePanel);

            int y = 20;

            // Turn indicator card
            var turnCard = new Panel
            {
                Location  = new Point(10, y),
                Size      = new Size(SIDE_W - 20, 90),
                BackColor = Color.Transparent
            };
            turnCard.Paint += TurnCard_Paint;
            sidePanel.Controls.Add(turnCard);

            lblTurnName = new Label
            {
                Location  = new Point(10, y + 16),
                Size      = new Size(SIDE_W - 20, 30),
                BackColor = Color.Transparent,
                ForeColor = GameConstants.TextAccent,
                Font      = GameConstants.FontHeading(13f),
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidePanel.Controls.Add(lblTurnName);

            lblTurnSub = new Label
            {
                Location  = new Point(10, y + 48),
                Size      = new Size(SIDE_W - 20, 22),
                BackColor = Color.Transparent,
                ForeColor = GameConstants.TextSecondary,
                Font      = GameConstants.FontBody(8.5f),
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidePanel.Controls.Add(lblTurnSub);

            y += 110;

            // Section header
            var lblPieces = MakeSideLabel("PIECES", GameConstants.TextMuted, GameConstants.FontSmall(8f), new Point(10, y));
            sidePanel.Controls.Add(lblPieces);
            y += 20;

            // Red player card
            redPlayerCard = MakePlayerCard(new Point(10, y), true);
            sidePanel.Controls.Add(redPlayerCard);
            y += 58;

            // Black player card
            blackPlayerCard = MakePlayerCard(new Point(10, y), false);
            sidePanel.Controls.Add(blackPlayerCard);
            y += 70;

            // Count labels (inside cards, positioned over them)
            lblRedCount = new Label
            {
                Location  = new Point(10 + 110, y - 128 + 16),
                Size      = new Size(60, 30),
                BackColor = Color.Transparent,
                ForeColor = GameConstants.TextPrimary,
                Font      = GameConstants.FontHeading(18f),
                TextAlign = ContentAlignment.MiddleRight
            };
            sidePanel.Controls.Add(lblRedCount);

            lblBlackCount = new Label
            {
                Location  = new Point(10 + 110, y - 70 + 16),
                Size      = new Size(60, 30),
                BackColor = Color.Transparent,
                ForeColor = GameConstants.TextPrimary,
                Font      = GameConstants.FontHeading(18f),
                TextAlign = ContentAlignment.MiddleRight
            };
            sidePanel.Controls.Add(lblBlackCount);

            // Divider
            y += 10;
            var div = new Panel
            {
                Location  = new Point(10, y),
                Size      = new Size(SIDE_W - 20, 1),
                BackColor = GameConstants.DividerColor
            };
            sidePanel.Controls.Add(div);
            y += 16;

            // Restart button
            btnRestart = new StyledButton("↺  Restart", GameConstants.Accent)
            {
                Location = new Point(10, y),
                Size     = new Size(SIDE_W - 20, 44)
            };
            btnRestart.Click += BtnRestart_Click;
            sidePanel.Controls.Add(btnRestart);
            y += 56;

            // Back button
            btnBack = new StyledButton("← Back", Color.FromArgb(55, 55, 80))
            {
                Location = new Point(10, y),
                Size     = new Size(SIDE_W - 20, 44)
            };
            btnBack.Click += BtnBack_Click;
            sidePanel.Controls.Add(btnBack);
        }

        private Panel MakePlayerCard(Point loc, bool isRed)
        {
            var card = new Panel
            {
                Location  = loc,
                Size      = new Size(SIDE_W - 20, 52),
                BackColor = Color.Transparent,
                Tag       = isRed
            };
            card.Paint += PlayerCard_Paint;

            var icon = new Panel
            {
                Location  = new Point(12, 11),
                Size      = new Size(30, 30),
                BackColor = Color.Transparent,
                Tag       = isRed
            };
            icon.Paint += PieceIcon_Paint;
            card.Controls.Add(icon);

            var lbl = new Label
            {
                Location  = new Point(52, 8),
                Size      = new Size(80, 36),
                BackColor = Color.Transparent,
                ForeColor = GameConstants.TextPrimary,
                Font      = GameConstants.FontSemi(10f),
                Text      = isRed ? "Red" : "Black",
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lbl);

            return card;
        }

        private Label MakeSideLabel(string text, Color color, Font font, Point loc)
        {
            return new Label
            {
                Text      = text,
                Location  = loc,
                AutoSize  = true,
                ForeColor = color,
                BackColor = Color.Transparent,
                Font      = font
            };
        }

        // ─────────────────────────────────────────────────────────────
        // Game init / restart
        // ─────────────────────────────────────────────────────────────
        private void InitGame()
        {
            gameManager = new GameManager();
            gameManager.GameEnded    += GameManager_GameEnded;
            gameManager.TurnChanged  += GameManager_TurnChanged;
            RefreshSidebar();
        }

        private void RefreshSidebar()
        {
            if (gameManager == null) return;

            bool isRed = gameManager.CurrentPlayer == PieceColor.Red;

            if (gameManager.GameOver)
            {
                lblTurnName.Text = "Game Over";
                lblTurnSub.Text  = "";
            }
            else
            {
                lblTurnName.Text = isRed ? "Red's Turn" : "Black's Turn";
                lblTurnSub.Text  = gameManager.IsAIEnabled
                    ? (isRed ? "Your move" : $"AI thinking… ({gameManager.AIDifficulty})")
                    : "Your move";
            }

            // Piece counts
            int redCount = 0, blackCount = 0;
            foreach (var p in gameManager.Board.GetAllPieces())
            {
                if (p.Color == PieceColor.Red)   redCount++;
                else                             blackCount++;
            }
            lblRedCount.Text   = redCount.ToString();
            lblBlackCount.Text = blackCount.ToString();

            // Repaint cards (active player highlight)
            redPlayerCard.Invalidate();
            blackPlayerCard.Invalidate();
            sidePanel.Invalidate();
        }

        // ─────────────────────────────────────────────────────────────
        // Paint handlers
        // ─────────────────────────────────────────────────────────────
        private void BoardPanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode      = SmoothingMode.AntiAlias;
            g.InterpolationMode  = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint  = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            // ── Outer frame ─────────────────────────────────────────
            var frameBounds = new Rectangle(0, 0, boardPanel.Width, boardPanel.Height);
            GameConstants.FillRoundedGradient(g, frameBounds, 8,
                GameConstants.BoardFrameLight, GameConstants.BoardFrame);
            GameConstants.DrawRoundedBorder(g, frameBounds, 8, GameConstants.Accent, 1.5f);

            // ── Squares ─────────────────────────────────────────────
            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var r = SquareRect(col, row);
                    bool light = (row + col) % 2 == 0;
                    using (var b = new SolidBrush(light ? GameConstants.SquareLight : GameConstants.SquareDark))
                        g.FillRectangle(b, r);
                }
            }

            // ── Row / col labels ────────────────────────────────────
            using (var lf = GameConstants.FontSmall(7f))
            {
                for (int i = 0; i < 8; i++)
                {
                    string col = ((char)('A' + i)).ToString();
                    string row = (8 - i).ToString();

                    var colRect = new RectangleF(BORD + i * SQ, BORD + BOARD_PX, SQ, BORD - 1);
                    var rowRect = new RectangleF(0, BORD + i * SQ, BORD - 1, SQ);

                    var sf = new StringFormat
                    {
                        Alignment     = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };

                    bool lightSq = i % 2 == 0;
                    using (var lb = new SolidBrush(lightSq ? GameConstants.SquareDark : GameConstants.SquareLight))
                    {
                        g.DrawString(col, lf, lb, colRect, sf);
                        g.DrawString(row, lf, lb, rowRect, sf);
                    }
                }
            }

            // ── Move highlights ──────────────────────────────────────
            foreach (var move in possibleMoves)
            {
                var r    = SquareRect(move.X, move.Y);
                var occupied = gameManager.Board.GetPiece(move) != null;
                var color    = occupied ? GameConstants.HighlightCapture : GameConstants.HighlightMove;

                // Dot in centre
                int dotSize = SQ / 3;
                var dotRect = new Rectangle(r.X + (SQ - dotSize) / 2,
                                            r.Y + (SQ - dotSize) / 2,
                                            dotSize, dotSize);
                using (var db = new SolidBrush(color))
                    g.FillEllipse(db, dotRect);
            }

            // ── Pieces ──────────────────────────────────────────────
            foreach (var piece in gameManager.Board.GetAllPieces())
            {
                DrawPiece(g, piece);
            }

            // ── Selection ring ──────────────────────────────────────
            if (selectedPosition.HasValue)
            {
                var r = SquareRect(selectedPosition.Value.X, selectedPosition.Value.Y);
                var inner = Rectangle.Inflate(r, -3, -3);
                using (var selPen = new Pen(GameConstants.HighlightSelect, 3f))
                {
                    selPen.DashStyle = DashStyle.Solid;
                    g.DrawRectangle(selPen, r);
                }
                // Corner accents
                int ca = 8;
                using (var capPen = new Pen(GameConstants.AccentLight, 2.5f))
                {
                    g.DrawLine(capPen, r.X,          r.Y,          r.X + ca,    r.Y);
                    g.DrawLine(capPen, r.X,          r.Y,          r.X,         r.Y + ca);
                    g.DrawLine(capPen, r.Right,       r.Y,          r.Right - ca,r.Y);
                    g.DrawLine(capPen, r.Right,       r.Y,          r.Right,     r.Y + ca);
                    g.DrawLine(capPen, r.X,          r.Bottom,     r.X + ca,    r.Bottom);
                    g.DrawLine(capPen, r.X,          r.Bottom,     r.X,         r.Bottom - ca);
                    g.DrawLine(capPen, r.Right,       r.Bottom,     r.Right - ca,r.Bottom);
                    g.DrawLine(capPen, r.Right,       r.Bottom,     r.Right,     r.Bottom - ca);
                }
            }
        }

        private void DrawPiece(Graphics g, Piece piece)
        {
            var sq      = SquareRect(piece.Position.X, piece.Position.Y);
            var pr      = new Rectangle(sq.X + MARG, sq.Y + MARG,
                                        SQ - MARG * 2, SQ - MARG * 2);
            bool isRed  = piece.Color == PieceColor.Red;

            Color baseC = isRed ? GameConstants.PieceRedBase  : GameConstants.PieceBlackBase;
            Color topC  = isRed ? GameConstants.PieceRedTop   : GameConstants.PieceBlackTop;
            Color rimC  = isRed ? GameConstants.PieceRedRim   : GameConstants.PieceBlackRim;

            // Drop shadow
            var shadow = Rectangle.Inflate(pr, 2, 2);
            shadow.Offset(3, 4);
            using (var sb = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                g.FillEllipse(sb, shadow);

            // Rim
            using (var rb = new SolidBrush(rimC))
                g.FillEllipse(rb, pr);

            // Body gradient
            var inner = Rectangle.Inflate(pr, -3, -3);
            using (var gb = new LinearGradientBrush(inner, topC, baseC, 130f))
                g.FillEllipse(gb, inner);

            // Shine highlight
            var shineRect = new RectangleF(
                inner.X + inner.Width * 0.2f,
                inner.Y + inner.Height * 0.1f,
                inner.Width * 0.45f,
                inner.Height * 0.35f);
            using (var pg = new PathGradientBrush(new PointF[]
            {
                new PointF(shineRect.Left,  shineRect.Top),
                new PointF(shineRect.Right, shineRect.Top),
                new PointF(shineRect.Right, shineRect.Bottom),
                new PointF(shineRect.Left,  shineRect.Bottom)
            }))
            {
                pg.CenterColor    = Color.FromArgb(70, 255, 255, 255);
                pg.SurroundColors = new[] { Color.Transparent };
                g.FillEllipse(pg, shineRect);
            }

            // King crown
            if (piece.IsKing)
            {
                using (var kf = GameConstants.FontKing(11f))
                {
                    var sf = new StringFormat
                    {
                        Alignment     = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    // Gold crown symbol
                    using (var shadow2 = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                        g.DrawString("♛", kf, shadow2, new RectangleF(inner.X + 1, inner.Y + 2, inner.Width, inner.Height), sf);
                    using (var goldB = new SolidBrush(GameConstants.AccentLight))
                        g.DrawString("♛", kf, goldB, new RectangleF(inner.X, inner.Y, inner.Width, inner.Height), sf);
                }
            }
        }

        private void SidePanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = new Rectangle(0, 0, sidePanel.Width, sidePanel.Height);
            GameConstants.FillRoundedGradient(g, bounds, 12,
                GameConstants.BgMid, GameConstants.BgPanel);
            GameConstants.DrawRoundedBorder(g, bounds, 12, GameConstants.DividerColor, 1f);
        }

        private void TurnCard_Paint(object sender, PaintEventArgs e)
        {
            var g      = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var panel  = (Panel)sender;
            var bounds = new Rectangle(0, 0, panel.Width, panel.Height);

            bool isRed   = gameManager?.CurrentPlayer == PieceColor.Red;
            Color accent = isRed ? GameConstants.PieceRedBase : GameConstants.PieceBlackTop;

            GameConstants.FillRoundedGradient(g, bounds, 10,
                Color.FromArgb(40, accent), Color.FromArgb(15, accent));
            GameConstants.DrawRoundedBorder(g, bounds, 10, Color.FromArgb(80, accent), 1.5f);
        }

        private void PlayerCard_Paint(object sender, PaintEventArgs e)
        {
            var g     = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var panel = (Panel)sender;
            bool isRed    = (bool)panel.Tag;
            bool isActive = gameManager != null &&
                            !gameManager.GameOver &&
                            gameManager.CurrentPlayer == (isRed ? PieceColor.Red : PieceColor.Black);

            var bounds = new Rectangle(0, 0, panel.Width, panel.Height);
            Color accent = isRed ? GameConstants.PieceRedBase : GameConstants.PieceBlackTop;

            if (isActive)
            {
                GameConstants.FillRoundedGradient(g, bounds, 8,
                    Color.FromArgb(50, accent), Color.FromArgb(20, accent));
                GameConstants.DrawRoundedBorder(g, bounds, 8, Color.FromArgb(160, accent), 1.5f);
                GameConstants.DrawGlow(g, bounds, 8, accent, 3);
            }
            else
            {
                GameConstants.FillRoundedGradient(g, bounds, 8,
                    Color.FromArgb(20, 255, 255, 255), Color.FromArgb(5, 255, 255, 255));
                GameConstants.DrawRoundedBorder(g, bounds, 8, GameConstants.DividerColor, 1f);
            }
        }

        private void PieceIcon_Paint(object sender, PaintEventArgs e)
        {
            var g      = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var panel  = (Panel)sender;
            bool isRed = (bool)panel.Tag;
            var bounds = new Rectangle(0, 0, panel.Width, panel.Height);

            Color baseC = isRed ? GameConstants.PieceRedBase  : GameConstants.PieceBlackBase;
            Color topC  = isRed ? GameConstants.PieceRedTop   : GameConstants.PieceBlackTop;
            Color rimC  = isRed ? GameConstants.PieceRedRim   : GameConstants.PieceBlackRim;

            using (var rb = new SolidBrush(rimC))   g.FillEllipse(rb, bounds);
            var inner = Rectangle.Inflate(bounds, -3, -3);
            using (var gb = new LinearGradientBrush(inner, topC, baseC, 130f))
                g.FillEllipse(gb, inner);
        }

        // ─────────────────────────────────────────────────────────────
        // Mouse input
        // ─────────────────────────────────────────────────────────────
        private void BoardPanel_MouseDown(object sender, MouseEventArgs e)
        {
            int col = (e.X - BORD) / SQ;
            int row = (e.Y - BORD) / SQ;
            if (col < 0 || col > 7 || row < 0 || row > 7) return;

            var boardPos = new Point(col, row);

            if (selectedPosition.HasValue)
            {
                if (possibleMoves.Contains(boardPos))
                {
                    if (gameManager.TryMove(selectedPosition.Value, boardPos))
                    {
                        if (gameManager.IsAITurn)
                            gameManager.MakeAIMove();
                    }
                }
                selectedPosition = null;
                possibleMoves.Clear();
            }
            else if (gameManager.Board.GetPiece(boardPos)?.Color == gameManager.CurrentPlayer)
            {
                selectedPosition = boardPos;
                possibleMoves    = gameManager.GetPossibleMoves(boardPos);
            }

            boardPanel.Invalidate();
            RefreshSidebar();
        }

        // ─────────────────────────────────────────────────────────────
        // Event handlers
        // ─────────────────────────────────────────────────────────────
        private void BtnRestart_Click(object sender, EventArgs e)
        {
            gameManager.restartGamebtn(gameManager.IsAIEnabled, gameManager.AIDifficulty);
            selectedPosition = null;
            possibleMoves.Clear();
            boardPanel.Invalidate();
            RefreshSidebar();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            if (aiMode) { new SelectLevel().Show(); }
            else        { new HomeMenu().Show(); }
            Hide();
        }

        private void GameManager_GameEnded(object sender, PieceColor winner)
        {
            RefreshSidebar();
            boardPanel.Invalidate();

            // Custom game-over overlay via timed show
            using (var dlg = new GameOverDialog(winner, gameManager.IsAIEnabled))
            {
                var result = dlg.ShowDialog(this);
                if (result == DialogResult.Retry)
                    BtnRestart_Click(this, EventArgs.Empty);
                else
                {
                    if (aiMode) { new SelectLevel().Show(); Hide(); }
                    else        { new HomeMenu().Show();    Hide(); }
                }
            }
        }

        private void GameManager_TurnChanged(object sender, EventArgs e)
        {
            RefreshSidebar();
            if (gameManager.IsAITurn)
                gameManager.MakeAIMove();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
                Application.Exit();
        }

        // ─────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────
        private Rectangle SquareRect(int col, int row)
            => new Rectangle(BORD + col * SQ, BORD + row * SQ, SQ, SQ);
    }
}
