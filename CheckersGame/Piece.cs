using System.Drawing;

namespace CheckersGame
{
    public class Piece
    {
        public PieceColor Color { get; private set; }
        public bool IsKing { get; private set; }
        public Point Position { get; set; }

        public Piece(PieceColor color, Point position)
        {
            Color = color;
            IsKing = false;
            Position = position;
        }

        public void MakeKing()
        {
            IsKing = true;
        }
    }

    public enum PieceColor
    {
        Red,
        Black
    }
}
