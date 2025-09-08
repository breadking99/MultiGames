using MultiGames.Enums;
using MultiGames.Fields;
using MultiGames.Tables;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiGames.Games
{
    public class TicTacToeGame : Game<TicTacToeField>
    {
        #region Fields
        protected bool player = true; // true for player 1, false for player 2
        protected bool isOver = false;
        protected int countOfPlaced = 0;
        private bool _isAuto;
        private readonly int _countToWin;
        private readonly List<Direction> _directions;
        #endregion

        #region Properties
        public override string Title => "TicTacToe";
        public bool Player => player;
        public bool PreviousPlayer => !player;
        public TicTacToeEnum Symbol => player ? TicTacToeEnum.X : TicTacToeEnum.O;
        public int CountToWin => _countToWin;
        #endregion

        #region Constructors
        public TicTacToeGame(Size size, int countToWin = 3, bool isAuto = false) : base(size)
        {
            _countToWin = countToWin;
            _isAuto = isAuto;
            _directions = CoordinateManager.AllPositiveNeighborDirections(table.Dimensions);
            Validate();
            Init();
        }

        public TicTacToeGame(int dimension, int size, int countToWin = 3, bool isAuto = false) : base(dimension, size)
        {
            _countToWin = countToWin;
            _isAuto = isAuto;
            _directions = CoordinateManager.AllPositiveNeighborDirections(table.Dimensions);
            Validate();
            Init();
        }
        #endregion

        #region Methods
        public override void Start()
        {
            while (!IsGameOver)
            {
                Print();
                Coordinate? index = _isAuto ? GenerateCoordinate() : ReadCoordinate();

                if (index != null)
                {
                    Place(index);
                }
            }

            Print();
        }
        protected override void Validate()
        {
            if (table.Size.MinValue < 3)
                throw new ArgumentException("Every dimension must be at least the size of 3!");

            if (table.Size.MinValue < CountToWin)
                throw new ArgumentException("Every dimension must be at least the size of the count needed to win!");
        }

        protected override void Init()
        {
            for (int i = 0; i < table.Count; i++)
            {
                table[i] = new();
            }
        }

        protected override bool GetIsGameOver() => isOver;
        protected override string GetHeader() => $"Dimension: {table.Size}; Match: {CountToWin}";
        protected override string GetGameOverMessage() => "Game Over!";

        protected override void Print()
        {
            base.Print();

            if (IsGameOver)
            {
                Console.WriteLine(message);
            }
            else
            {
                Console.WriteLine($"Player {(player ? "1" : "2")}'s turn ({Symbol}):");
            }
        }

        protected virtual void Place(Coordinate coordinate)
        {
            if (table[coordinate].Symbol != TicTacToeEnum.Empty)
            {
                message = "Invalid move! Try again.";
                return;
            }

            table[coordinate].Symbol = Symbol;
            countOfPlaced++;
            int count = CheckMatchAllDirection(coordinate).Max();

            if (count >= CountToWin)
            {
                isOver = true;
                message = $"Player {(player ? "1" : "2")} wins! ({Symbol})";
            }
            else if (!IsDraw())
            {
                player = !player; // Switch player turn
            }
        }

        private bool IsDraw()
        {
            if (table.Count == countOfPlaced)
            {
                isOver = true;
                message = "It's a draw!";

                return true;
            }

            return false;
        }

        private List<int> CheckMatchAllDirection(Coordinate coordinate)
        {
            ConcurrentBag<int> counts = [];

            Parallel.ForEach(_directions, direction =>
            {
                int count = 1;
                count += CheckMatchesOneDirection(coordinate, direction);
                count += CheckMatchesOneDirection(coordinate, direction.Negate);
                counts.Add(count);
            });

            return [.. counts];
        }

        private int CheckMatchesOneDirection(Coordinate coordinate, Direction direction)
        {
            int count = 0;
            bool condition = true;
            Coordinate? current = coordinate;

            while (condition)
            {
                current = current!.AddOptional(direction, table.Size);

                if (current != null && current.In(table.Size) && table[current].Symbol == Symbol)
                {
                    count++;
                }
                else
                {
                    condition = false;
                }
            }

            return count;
        }

        //public void StartGame()
        //{
        //    bool player = true; // true for player 1, false for player 2

        //    while (true)
        //    {
        //        TicTacToeEnum symbol = player ? TicTacToeEnum.X : TicTacToeEnum.O;
        //        Console.Clear();
        //        Console.WriteLine("TICTACTOE:");
        //        Console.WriteLine();
        //        Console.WriteLine(ToString()); // Display the current game board
        //        Console.WriteLine();
        //        Console.WriteLine($"Player {(player ? "1" : "2")}'s turn ({symbol}):");
        //        PrintMessage();
        //        message = string.Empty;
        //        Console.Write("Enter your move (coordinates separated by space): ");
        //        string choice = Console.ReadLine() ?? string.Empty;
        //        int[] numbers = [.. choice.Split(' ').Select(int.Parse)];
        //        Coordinate coordinate = CoordinateManager.FromOneBasedIndexing(numbers);
        //        Place(coordinate);
        //    }
        //}

        //public bool Place(Coordinate coordinate)
        //{
        //    if (table[coordinate].Symbol == TicTacToeEnum.Empty)
        //    {
        //        table[coordinate].Symbol = Symbol;
        //        player = !player; // Switch player turn

        //        return true;
        //    }
        //    else
        //    {
        //        message = "Invalid move! Try again.";

        //        return false;
        //    }
        //}

        //public bool CheckMatch(Coordinate coordinate)
        //{
        //    return false;
        //}

        //public void PrintMessage()
        //{
        //    if (!string.IsNullOrEmpty(message))
        //    {
        //        Console.WriteLine(message);
        //    }
        //}

        //public void PrintTable()
        //{
        //    Console.Clear();
        //    Console.WriteLine("TICTACTOE:");
        //    Console.WriteLine();
        //    Console.WriteLine(ToString()); // Display the current game board
        //    Console.WriteLine();
        //    Console.WriteLine($"Player {(player ? "1" : "2")}'s turn ({Symbol}):");
        //    PrintMessage();
        //    message = string.Empty;
        //    Console.Write("Enter your move (coordinates separated by space): ");
        //}

        //public Coordinate ReadCoordinate()
        //{
        //    bool success = false;

        //    try
        //    {
        //        string input = Console.ReadLine() ?? string.Empty;
        //        int[] numbers = [.. input.Split(' ').Select(int.Parse)];
        //        Coordinate coordinate = CoordinateManager.FromOneBasedIndexing(numbers);
        //        Place(coordinate);
        //    }
        //    catch
        //    { }
        //}
        #endregion

    }
}