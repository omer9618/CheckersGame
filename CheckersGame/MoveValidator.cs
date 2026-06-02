using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CheckersGame
{
    public class MoveValidator
    {
        private readonly Board board;

        public MoveValidator(Board board)
        {
            this.board = board;
        }

        public bool IsValidMove(Point from, Point to, PieceColor currentPlayer)
        {
            Piece piece = board.GetPiece(from);

            if (piece == null || piece.Color != currentPlayer || !board.IsValidPosition(to))
                return false;

            // Check if destination is empty
            if (board.GetPiece(to) != null)
                return false;

            int rowDiff = to.Y - from.Y;
            int colDiff = Math.Abs(to.X - from.X);

            // Validate direction based on piece type
            if (!IsValidDirection(piece, rowDiff))
                return false;

            // Regular move
            if (Math.Abs(rowDiff) == 1 && colDiff == 1)
            {
                return !HasCaptureMoves(currentPlayer);
            }

            // Capture move
            if (Math.Abs(rowDiff) == 2 && colDiff == 2)
            {
                Point capturedPosition = new Point(
                    (from.X + to.X) / 2,
                    (from.Y + to.Y) / 2
                );

                Piece capturedPiece = board.GetPiece(capturedPosition);
                return capturedPiece != null && capturedPiece.Color != currentPlayer;
            }
            
             
                return false;
            
        }

        private bool IsValidDirection(Piece piece, int rowDiff)
        {
            if (piece.IsKing)
                return true;

            return piece.Color == PieceColor.Red ? rowDiff < 0 : rowDiff > 0;
        }

        public bool HasCaptureMoves(PieceColor currentPlayer)
        {
            foreach (var piece in board.GetAllPieces())
            {
                if (piece.Color == currentPlayer && HasCaptureMoveForPiece(piece))
                {
                    return true;
                }
            }
            return false;
        }

        public bool HasCaptureMoveForPiece(Piece piece)
        {
            int[] rowDirections = piece.IsKing ? new[] { -1, 1 } :
                new[] { piece.Color == PieceColor.Red ? -1 : 1 };

            foreach (int rowDir in rowDirections)
            {
                foreach (int colDir in new[] { -1, 1 })
                {
                    Point current = piece.Position;
                    Point jumpedPos = new Point(
                        current.X + colDir,
                        current.Y + rowDir
                    );
                    Point landingPos = new Point(
                        current.X + colDir * 2,
                        current.Y + rowDir * 2
                    );

                    if (!board.IsValidPosition(landingPos))
                        continue;

                    Piece jumpedPiece = board.GetPiece(jumpedPos);
                    if (jumpedPiece != null &&
                        jumpedPiece.Color != piece.Color &&
                        board.GetPiece(landingPos) == null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
