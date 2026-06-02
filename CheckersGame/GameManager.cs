using System.Drawing;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace CheckersGame
{
    public class GameManager
    {
        public AIDifficulty AIDifficulty { get; private set; }
        public Board Board { get; private set; }
        public MoveValidator MoveValidator { get; private set; }
        public PieceColor CurrentPlayer { get; private set; }
        public bool GameOver { get; private set; }
        private AIEngine aiEngine;
        public bool IsAIEnabled { get; private set; }
        public bool IsAITurn => IsAIEnabled && CurrentPlayer == PieceColor.Black;

        public event EventHandler<PieceColor> GameEnded;
        public event EventHandler TurnChanged;
        
       
        public GameManager(bool enableAI = false, AIDifficulty difficulty = AIDifficulty.Medium)
        {
            Board = new Board();
            MoveValidator = new MoveValidator(Board);
            CurrentPlayer = PieceColor.Red;
            GameOver = false;
            IsAIEnabled = enableAI;
            AIDifficulty = difficulty;
            if (enableAI)
                aiEngine = new AIEngine(difficulty);
        }

        public void SetAIDifficulty(AIDifficulty difficulty)
        {
            AIDifficulty = difficulty;
            if (aiEngine != null)
                aiEngine.SetDifficulty(difficulty);
        }


        public bool TryMove(Point from, Point to)
        {
            if (GameOver)
                return false;

            if (!MoveValidator.IsValidMove(from, to, CurrentPlayer))
            {
                MessageBox.Show("Invalid Move! You must capture the opponent's piece.","Cannot Move");
                return false;
            }
            bool moved = Board.MovePiece(from, to);
            if (moved)
            {
                bool isCapture = Math.Abs(to.Y - from.Y) == 2;
                // Only switch turns if there are no more captures available from the new position
                if (!isCapture || !MoveValidator.HasCaptureMoveForPiece(Board.GetPiece(to)))
                {
                    SwitchTurn();
                    CheckGameOver();
                }
                return true;
            }
            return false;
        }

        public void MakeAIMove()
        {
            if (!IsAITurn || GameOver)
                return;
            
            Point[] move = aiEngine.GetBestMove(Board, PieceColor.Black);
            if (move != null)
            {
              
                TryMove(move[0], move[1]);
            }
        }

        private void SwitchTurn()
        {
            CurrentPlayer = CurrentPlayer == PieceColor.Red ? PieceColor.Black : PieceColor.Red;
            OnTurnChanged();
        }

        private void CheckGameOver()
        {
            bool hasValidMoves = false;
            foreach (var piece in Board.GetAllPieces())
            {
                if (piece.Color != CurrentPlayer)
                    continue;

                for (int row = 0; row < Board.BOARD_SIZE; row++)
                {
                    for (int col = 0; col < Board.BOARD_SIZE; col++)
                    {
                        Point to = new Point(col, row);
                        if (MoveValidator.IsValidMove(piece.Position, to, CurrentPlayer))
                        {
                            hasValidMoves = true;
                            break;
                        }
                    }
                    if (hasValidMoves) break;
                }
                if (hasValidMoves) break;
            }

            if (!hasValidMoves)
            {
                GameOver = true;
                PieceColor winner = CurrentPlayer == PieceColor.Red ? PieceColor.Black : PieceColor.Red;
                OnGameEnded(winner);
            }
        }

        public void restartGamebtn(bool enableAI = false, AIDifficulty difficulty = AIDifficulty.Easy)
        {
            Board = new Board();
            MoveValidator = new MoveValidator(Board);
            CurrentPlayer = PieceColor.Red;
            GameOver = false;
            IsAIEnabled = enableAI;
            AIDifficulty = difficulty;
            if (enableAI)
                aiEngine = new AIEngine(difficulty);
        }

        protected virtual void OnGameEnded(PieceColor winner)
        {
            GameEnded?.Invoke(this, winner);
        }

        protected virtual void OnTurnChanged()
        {
            TurnChanged?.Invoke(this, EventArgs.Empty);
        }
        public List<Point> GetPossibleMoves(Point position)
        {
            var moves = new List<Point>();
            var piece = Board.GetPiece(position);
            if (piece != null)
            {
                foreach (var move in Board.GetValidMoves(position))
                {
                    moves.Add(move);
                }
            }
            return moves;
        }

    }
}
