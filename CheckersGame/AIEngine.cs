using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace CheckersGame
{
    

    public class BoardEvaluator
    {
        private AIDifficulty difficulty;
        private readonly Dictionary<AIDifficulty, (int piece, int king, int position, int mobility, int defense, int center)> weights;

        // Position weights for the board
        private static readonly int[,] PositionWeights = {
            {0, 0, 0, 0, 0, 0, 0, 0},
            {0, 1, 1, 1, 1, 1, 1, 0},
            {0, 1, 2, 2, 2, 2, 1, 0},
            {0, 1, 2, 3, 3, 2, 1, 0},
            {0, 1, 2, 3, 3, 2, 1, 0},
            {0, 1, 2, 2, 2, 2, 1, 0},
            {0, 1, 1, 1, 1, 1, 1, 0},
            {0, 0, 0, 0, 0, 0, 0, 0}
        };

        public BoardEvaluator()
        {
            this.difficulty = AIDifficulty.Medium;
            weights = new Dictionary<AIDifficulty, (int piece, int king, int position, int mobility, int defense, int center)>
            {
                { AIDifficulty.Easy,   (100, 150, 2, 1, 1, 1) },  // Basic evaluation
                { AIDifficulty.Medium, (100, 200, 4, 2, 2, 2) },  // Balanced evaluation
                { AIDifficulty.Hard,   (100, 250, 6, 3, 3, 3) }   // Strategic evaluation
            };
        }

        public void SetDifficulty(AIDifficulty newDifficulty)
        {
            this.difficulty = newDifficulty;
        }

        public int EvaluateBoard(Board board, PieceColor perspective)
        {
            int score = 0;
            var moveValidator = new MoveValidator(board);
            var (pieceValue, kingValue, positionValue, mobilityValue, defenseValue, centerValue) = weights[difficulty];

            // Get all pieces grouped by color
            var pieces = board.GetAllPieces().ToList();
            var myPieces = pieces.Where(p => p.Color == perspective).ToList();
            var opponentPieces = pieces.Where(p => p.Color != perspective).ToList();

            // Basic material and mobility evaluation
            foreach (var piece in pieces)
            {
                int pieceScore = piece.IsKing ? kingValue : pieceValue;

                // Position evaluation
                pieceScore += PositionWeights[piece.Position.Y, piece.Position.X] * positionValue;

                // Center control bonus
                if ((piece.Position.X >= 2 && piece.Position.X <= 5) &&
                    (piece.Position.Y >= 2 && piece.Position.Y <= 5))
                {
                    pieceScore += centerValue * 2;
                }

                // Mobility evaluation
                int mobilityCount = CountPossibleMoves(board, piece, moveValidator);
                pieceScore += mobilityCount * mobilityValue;

                // Defense evaluation - pieces protecting each other
                int protectingPieces = CountProtectingPieces(board, piece, pieces);
                pieceScore += protectingPieces * defenseValue;

                if (piece.Color == perspective)
                    score += pieceScore;
                else
                    score -= pieceScore;
            }

            // Pawn structure evaluation
            score += EvaluatePawnStructure(myPieces, opponentPieces) * weights[difficulty].position;

            return score;
        }

        private int CountProtectingPieces(Board board, Piece piece, List<Piece> allPieces)
        {
            int count = 0;
            int x = piece.Position.X;
            int y = piece.Position.Y;

            // Check diagonal adjacent positions for friendly pieces
            Point[] adjacentPositions = {
                new Point(x - 1, y - 1),
                new Point(x + 1, y - 1),
                new Point(x - 1, y + 1),
                new Point(x + 1, y + 1)
            };

            foreach (var pos in adjacentPositions)
            {
                if (pos.X >= 0 && pos.X < 8 && pos.Y >= 0 && pos.Y < 8)
                {
                    var protectingPiece = allPieces.FirstOrDefault(p =>
                        p.Position.X == pos.X &&
                        p.Position.Y == pos.Y &&
                        p.Color == piece.Color);
                    if (protectingPiece != null)
                        count++;
                }
            }

            return count;
        }

        private int EvaluatePawnStructure(List<Piece> myPieces, List<Piece> opponentPieces)
        {
            int score = 0;

            // Evaluate pawn chains and formations
            foreach (var piece in myPieces)
            {
                // Bonus for pieces in defensive formations
                var supportingPieces = myPieces.Count(p =>
                    Math.Abs(p.Position.X - piece.Position.X) == 1 &&
                    Math.Abs(p.Position.Y - piece.Position.Y) == 1);
                score += supportingPieces * 2;

                // Penalty for isolated pieces
                if (supportingPieces == 0)
                    score -= 3;
            }

            return score;
        }

        private int CountPossibleMoves(Board board, Piece piece, MoveValidator validator)
        {
            int count = 0;
            for (int row = 0; row < Board.BOARD_SIZE; row++)
            {
                for (int col = 0; col < Board.BOARD_SIZE; col++)
                {
                    if (validator.IsValidMove(piece.Position, new Point(col, row), piece.Color))
                        count++;
                }
            }
            return count;
        }
    }


public class AIEngine
    {
        private readonly Random random;
        private readonly BoardEvaluator evaluator;
        private AIDifficulty difficulty;
        private Dictionary<string, int> transpositionTable;

        // Modified difficulty settings for more distinct differences
        private static readonly Dictionary<AIDifficulty, (int depth, double randomness, int maxTime)> DifficultySettings =
            new Dictionary<AIDifficulty, (int depth, double randomness, int maxTime)>
        {
        { AIDifficulty.Easy,   (2, 0.7, 2000) },    // High randomness, shallow depth, quick decisions
        { AIDifficulty.Medium, (4, 0.3, 5000) },    // Moderate randomness and depth
        { AIDifficulty.Hard,   (6, 0.0, 10000) }    // No randomness, deep search
        };

        public AIEngine(AIDifficulty difficulty = AIDifficulty.Medium)
        {
            this.difficulty = difficulty;
            this.random = new Random();
            this.evaluator = new BoardEvaluator();
            this.evaluator.SetDifficulty(difficulty);
            this.transpositionTable = new Dictionary<string, int>();
        }

        public Point[] GetBestMove(Board board, PieceColor aiColor)
        {
            var moveValidator = new MoveValidator(board);
            var possibleMoves = GetAllPossibleMoves(board, aiColor, moveValidator);

            if (!possibleMoves.Any())
                return null;

            transpositionTable.Clear();
            var (maxDepth, randomness, maxTime) = DifficultySettings[difficulty];

            // Easy mode: High chance of random moves
            if (difficulty == AIDifficulty.Easy)
            {
                if (random.NextDouble() < randomness)
                {
                    return possibleMoves[random.Next(possibleMoves.Count)];
                }
            }

            DateTime startTime = DateTime.Now;
            int bestScore = int.MinValue;
            List<Point[]> bestMoves = new List<Point[]>();

            // Prioritize captures only in Medium and Hard modes
            if (difficulty != AIDifficulty.Easy)
            {
                var captureMoves = possibleMoves.Where(move => Math.Abs(move[1].X - move[0].X) == 2).ToList();
                if (captureMoves.Any())
                {
                    possibleMoves = captureMoves;
                }
            }

            // Simplified search for Easy mode
            if (difficulty == AIDifficulty.Easy)
            {
                foreach (var move in possibleMoves)
                {
                    Board tempBoard = CreateBoardCopy(board);
                    tempBoard.MovePiece(move[0], move[1]);

                    int score = evaluator.EvaluateBoard(tempBoard, aiColor);
                    score += random.Next(-200, 200); // Add significant randomness

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMoves.Clear();
                        bestMoves.Add(move);
                    }
                    else if (score == bestScore)
                    {
                        bestMoves.Add(move);
                    }
                }
            }
            // Full search for Medium and Hard modes
            else
            {
                for (int currentDepth = 1; currentDepth <= maxDepth; currentDepth++)
                {
                    foreach (var move in possibleMoves)
                    {
                        if ((DateTime.Now - startTime).TotalMilliseconds > maxTime)
                        {
                            if (bestMoves.Any())
                                break;
                            continue;
                        }

                        Board tempBoard = CreateBoardCopy(board);
                        tempBoard.MovePiece(move[0], move[1]);

                        int score = -AlphaBeta(tempBoard, currentDepth - 1, int.MinValue, int.MaxValue,
                            aiColor == PieceColor.Red ? PieceColor.Black : PieceColor.Red, startTime, maxTime);

                        // Add moderate randomness for Medium difficulty
                        if (difficulty == AIDifficulty.Medium)
                        {
                            score += (int)(random.NextDouble() * randomness * 100);
                        }

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestMoves.Clear();
                            bestMoves.Add(move);
                        }
                        else if (score == bestScore)
                        {
                            bestMoves.Add(move);
                        }
                    }
                }
            }

            // Return a random move from the best moves found
            return bestMoves[random.Next(bestMoves.Count)];
        }

        public void SetDifficulty(AIDifficulty newDifficulty)
        {
            this.difficulty = newDifficulty;
            this.evaluator.SetDifficulty(newDifficulty);
        }
        private int AlphaBeta(Board board, int depth, int alpha, int beta, PieceColor currentPlayer,
            DateTime startTime, int maxTime)
        {
            // Check time limit
            if ((DateTime.Now - startTime).TotalMilliseconds > maxTime)
            {
                return evaluator.EvaluateBoard(board, currentPlayer);
            }

            // Generate board hash for transposition table
            string boardHash = GenerateBoardHash(board);
            if (transpositionTable.TryGetValue(boardHash, out int cachedScore))
            {
                return cachedScore;
            }

            if (depth == 0)
            {
                int score = evaluator.EvaluateBoard(board, currentPlayer);
                transpositionTable[boardHash] = score;
                return score;
            }

            var moveValidator = new MoveValidator(board);
            var possibleMoves = GetAllPossibleMoves(board, currentPlayer, moveValidator);

            if (!possibleMoves.Any())
            {
                int score = evaluator.EvaluateBoard(board, currentPlayer);
                transpositionTable[boardHash] = score;
                return score;
            }

            // Prioritize capture moves for faster pruning
            var captureMoves = possibleMoves.Where(move => Math.Abs(move[1].X - move[0].X) == 2).ToList();
            if (captureMoves.Any())
            {
                possibleMoves = captureMoves;
            }

            foreach (var move in possibleMoves)
            {
                Board tempBoard = CreateBoardCopy(board);
                tempBoard.MovePiece(move[0], move[1]);

                int score = -AlphaBeta(tempBoard, depth - 1, -beta, -alpha,
                    currentPlayer == PieceColor.Red ? PieceColor.Black : PieceColor.Red,
                    startTime, maxTime);

                if (score >= beta)
                {
                    transpositionTable[boardHash] = beta;
                    return beta;
                }

                if (score > alpha)
                    alpha = score;
            }

            transpositionTable[boardHash] = alpha;
            return alpha;
        }

        private string GenerateBoardHash(Board board)
        {
            // Simple board hash generation
            var pieces = board.GetAllPieces().OrderBy(p => p.Position.X).ThenBy(p => p.Position.Y);
            return string.Join("|", pieces.Select(p =>
                $"{p.Position.X},{p.Position.Y},{p.Color},{p.IsKing}"));
        }


        private List<Point[]> GetAllPossibleMoves(Board board, PieceColor color, MoveValidator validator)
        {
            var moves = new List<Point[]>();
            var pieces = board.GetAllPieces().Where(p => p.Color == color);

            foreach (var piece in pieces)
            {
                for (int row = 0; row < Board.BOARD_SIZE; row++)
                {
                    for (int col = 0; col < Board.BOARD_SIZE; col++)
                    {
                        Point to = new Point(col, row);
                        if (validator.IsValidMove(piece.Position, to, color))
                        {
                            moves.Add(new[] { piece.Position, to });
                        }
                    }
                }
            }

            return moves;
        }

        private Board CreateBoardCopy(Board original)
        {
            Board copy = new Board();
            // Clear the initial setup
            typeof(Board).GetField("pieces", System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance).SetValue(copy,
                new Dictionary<Point, Piece>());

            // Copy all pieces
            foreach (var piece in original.GetAllPieces())
            {
                var newPiece = new Piece(piece.Color, piece.Position);
                if (piece.IsKing)
                    newPiece.MakeKing();
                typeof(Board).GetField("pieces", System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance).GetValue(copy)
                    .GetType().GetMethod("Add").Invoke(
                        typeof(Board).GetField("pieces", System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Instance).GetValue(copy),
                        new object[] { piece.Position, newPiece });
            }

            return copy;
        }
    }

}
