using System;
using System.Collections.Generic;
using System.Drawing;

namespace CheckersGame
{
    public class Board
    {
        public const int BOARD_SIZE = 8;
        private Dictionary<Point, Piece> pieces;
        public event EventHandler BoardChanged;

        public Board()
        {
            pieces = new Dictionary<Point, Piece>();
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            pieces.Clear();

            // Initialize black pieces
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < BOARD_SIZE; col++)
                {
                    if ((row + col) % 2 == 1)
                    {
                        var position = new Point(col, row);
                        pieces.Add(position, new Piece(PieceColor.Black, position));
                    }
                }
            }

            // Initialize red pieces
            for (int row = 5; row < BOARD_SIZE; row++)
            {
                for (int col = 0; col < BOARD_SIZE; col++)
                {
                    if ((row + col) % 2 == 1)
                    {
                        var position = new Point(col, row);
                        pieces.Add(position, new Piece(PieceColor.Red, position));
                    }
                }
            }

            OnBoardChanged();
        }

        public Piece GetPiece(Point position)
        {
            return pieces.TryGetValue(position, out Piece piece) ? piece : null;
        }

        public bool MovePiece(Point from, Point to)
        {
            if (!pieces.TryGetValue(from, out Piece piece))
                return false;

            // Remove captured piece if this is a jump move
            if (Math.Abs(to.X - from.X) == 2)
            {
                Point capturedPosition = new Point(
                    (from.X + to.X) / 2,
                    (from.Y + to.Y) / 2
                );
                pieces.Remove(capturedPosition);
            }

            // Move piece
            pieces.Remove(from);
            piece.Position = to;
            pieces[to] = piece;

            // Check if piece should be kinged
            if ((piece.Color == PieceColor.Red && to.Y == 0) ||
                (piece.Color == PieceColor.Black && to.Y == BOARD_SIZE - 1))
            {
                piece.MakeKing();
            }

            OnBoardChanged();
            return true;
        }

        public IEnumerable<Piece> GetAllPieces()
        {
            return pieces.Values;
        }

        public bool IsValidPosition(Point position)
        {
            return position.X >= 0 && position.X < BOARD_SIZE &&
                   position.Y >= 0 && position.Y < BOARD_SIZE;
        }

        protected virtual void OnBoardChanged()
        {
            BoardChanged?.Invoke(this, EventArgs.Empty);
        }
        public List<Point> GetValidMoves(Point position)
        {
            var moves = new List<Point>();
            var piece = GetPiece(position);
            if (piece == null) return moves;

            int[] directions = piece.IsKing ? new int[] { 1, -1 } : new int[] { piece.Color == PieceColor.Black ? 1 : -1 };

            foreach (int dy in directions)
            {
                foreach (int dx in new int[] { -1, 1 })
                {
                    Point normalMove = new Point(position.X + dx, position.Y + dy);
                    Point jumpMove = new Point(position.X + dx * 2, position.Y + dy * 2);

                    if (IsValidPosition(normalMove) && GetPiece(normalMove) == null)
                    {
                        moves.Add(normalMove);
                    }
                    else if (IsValidPosition(jumpMove) && GetPiece(jumpMove) == null &&
                             GetPiece(normalMove)?.Color != piece.Color)
                    {
                        moves.Add(jumpMove);
                    }
                }
            }

            return moves;
        }

        
    }
}
