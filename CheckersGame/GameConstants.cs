using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CheckersGame
{
    public static class GameConstants
    {
        // ── Game logic ──────────────────────────────────────────────
        public const int BOARD_SIZE          = 8;
        public const int MAX_AI_DEPTH_EASY   = 2;
        public const int MAX_AI_DEPTH_MEDIUM = 4;
        public const int MAX_AI_DEPTH_HARD   = 6;

        // ── Board sizing ────────────────────────────────────────────
        public const int SQUARE_SIZE  = 65;
        public const int PIECE_MARGIN = 7;
        public const int BOARD_BORDER = 6;

        // ── Palette ─────────────────────────────────────────────────
        public static readonly Color BgDark     = Color.FromArgb(15,  15,  23);
        public static readonly Color BgMid      = Color.FromArgb(24,  24,  38);
        public static readonly Color BgPanel    = Color.FromArgb(20,  20,  32);
        public static readonly Color BgSidebar  = Color.FromArgb(18,  18,  30);

        // Accent – warm gold
        public static readonly Color Accent      = Color.FromArgb(195, 140, 50);
        public static readonly Color AccentLight = Color.FromArgb(230, 185, 90);
        public static readonly Color AccentDim   = Color.FromArgb(100, 75,  25);

        // Board squares
        public static readonly Color SquareLight = Color.FromArgb(240, 217, 181);
        public static readonly Color SquareDark  = Color.FromArgb(101, 67,  33);

        // Board border / frame
        public static readonly Color BoardFrame      = Color.FromArgb(60,  42,  18);
        public static readonly Color BoardFrameLight = Color.FromArgb(120, 88,  40);

        // Pieces – Red player
        public static readonly Color PieceRedBase = Color.FromArgb(200, 40,  40);
        public static readonly Color PieceRedTop  = Color.FromArgb(240, 90,  80);
        public static readonly Color PieceRedRim  = Color.FromArgb(140, 20,  20);

        // Pieces – Black player  (shown as deep blue-grey)
        public static readonly Color PieceBlackBase = Color.FromArgb(35,  35,  55);
        public static readonly Color PieceBlackTop  = Color.FromArgb(80,  80, 115);
        public static readonly Color PieceBlackRim  = Color.FromArgb(15,  15,  28);

        // Highlights
        public static readonly Color HighlightSelect  = Color.FromArgb(210, 255, 210,   0);
        public static readonly Color HighlightMove    = Color.FromArgb(150,  70, 200,  70);
        public static readonly Color HighlightCapture = Color.FromArgb(160, 220,  60,  60);

        // Text
        public static readonly Color TextPrimary   = Color.FromArgb(235, 225, 205);
        public static readonly Color TextSecondary = Color.FromArgb(145, 135, 115);
        public static readonly Color TextAccent    = Color.FromArgb(225, 180, 80);
        public static readonly Color TextMuted     = Color.FromArgb(90,  85,  75);

        // Buttons
        public static readonly Color BtnNormal = Color.FromArgb(35,  35,  55);
        public static readonly Color BtnHover  = Color.FromArgb(55,  50,  80);
        public static readonly Color BtnPress  = Color.FromArgb(25,  25,  40);
        public static readonly Color BtnBorder = Color.FromArgb(110, 85,  45);
        public static readonly Color BtnText   = Color.FromArgb(230, 210, 170);

        // Dividers
        public static readonly Color DividerColor = Color.FromArgb(45, 40, 60);

        // ── Font helpers ────────────────────────────────────────────
        public static Font FontTitle  (float sz = 30f) => new Font("Segoe UI", sz, FontStyle.Bold,    GraphicsUnit.Point);
        public static Font FontHeading(float sz = 15f) => new Font("Segoe UI", sz, FontStyle.Bold,    GraphicsUnit.Point);
        public static Font FontSemi   (float sz = 12f) => new Font("Segoe UI", sz, FontStyle.Bold,    GraphicsUnit.Point);
        public static Font FontBody   (float sz = 10f) => new Font("Segoe UI", sz, FontStyle.Regular, GraphicsUnit.Point);
        public static Font FontSmall  (float sz =  8f) => new Font("Segoe UI", sz, FontStyle.Regular, GraphicsUnit.Point);
        public static Font FontKing   (float sz = 11f) => new Font("Segoe UI", sz, FontStyle.Bold,    GraphicsUnit.Point);

        // ── GDI+ helpers ────────────────────────────────────────────
        public static GraphicsPath RoundedRect(Rectangle b, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(b.X,          b.Y,           d, d, 180, 90);
            p.AddArc(b.Right - d,  b.Y,           d, d, 270, 90);
            p.AddArc(b.Right - d,  b.Bottom - d,  d, d,   0, 90);
            p.AddArc(b.X,          b.Bottom - d,  d, d,  90, 90);
            p.CloseFigure();
            return p;
        }

        public static void FillRoundedGradient(Graphics g, Rectangle b, int r,
                                               Color top, Color bottom, float angle = 90f)
        {
            using (var path  = RoundedRect(b, r))
            using (var brush = new LinearGradientBrush(b, top, bottom, angle))
                g.FillPath(brush, path);
        }

        public static void DrawRoundedBorder(Graphics g, Rectangle b, int r,
                                             Color color, float width = 1.5f)
        {
            using (var path = RoundedRect(b, r))
            using (var pen  = new Pen(color, width) { LineJoin = LineJoin.Round })
                g.DrawPath(pen, path);
        }

        public static void DrawGlow(Graphics g, Rectangle b, int r,
                                    Color glowColor, int layers = 4)
        {
            for (int i = layers; i >= 1; i--)
            {
                var inflated = Rectangle.Inflate(b, i, i);
                using (var path = RoundedRect(inflated, r + i))
                {
                    int alpha = (int)(55.0 * (layers - i + 1) / layers);
                    using (var pen = new Pen(Color.FromArgb(alpha, glowColor), i * 1.5f)
                                    { LineJoin = LineJoin.Round })
                        g.DrawPath(pen, path);
                }
            }
        }
    }

    public enum AIDifficulty
    {
        Easy   = 0,
        Medium = 1,
        Hard   = 2
    }
}
