using MultiGames.Fields;
using MultiGames.Tables;

namespace MultiGames.Games
{
    public class Game<Type>
        where Type : Field
    {
        #region Fields
        protected readonly Table<Type> table;
        protected string message = string.Empty;
        #endregion

        #region Properties
        public virtual string Title => "Game";
        public bool IsGameOver => GetIsGameOver();
        protected string Header => GetHeader();
        protected string GameOverMessage => GetGameOverMessage();
        #endregion

        #region Constructors
        public Game(Size size)
        {
            table = new Table<Type>(size, default!);
        }

        public Game(int dimension, int size)
        {
            table = new Table<Type>(dimension, size, default!);
        }
        #endregion

        #region Methods
        public override string ToString() => table.ToString();

        public virtual void Start() { }
        protected virtual void Validate() { }

        protected virtual void Init() { }
        protected virtual void OnGameOver() => Console.WriteLine(GetGameOverMessage());

        protected virtual bool GetIsGameOver() => false;
        protected virtual string GetHeader() => string.Empty;
        protected virtual string GetGameOverMessage() => "Game Over!";

        protected virtual void Print()
        {
            Console.Clear();
            Console.WriteLine($"{Title}: {Header}");
            Console.WriteLine();
            Console.WriteLine(table);
            Console.WriteLine();
        }

        protected Coordinate? ReadCoordinate()
        {
            if (!string.IsNullOrEmpty(message))
            {
                Console.WriteLine(message);
                message = string.Empty;
            }

            Console.Write("Enter your move (coordinates separated by space): ");
            string input = Console.ReadLine() ?? string.Empty;
            int[] numbers;
            Coordinate? coordinate = null;

            try
            {
                numbers = [.. input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)];
            }
            catch
            {
                message = "Invalid input! Please enter valid numbers!";

                return null;
            }

            try
            {
                coordinate = CoordinateManager.FromOneBasedIndexing(numbers);
            }
            catch
            {
                message = "Invalid input! Please enter a coordinate within in the game space!";

                return null;
            }

            if (coordinate!.Dimensions != table.Dimensions)
            {
                message = $"Invalid input! Please enter a {table.Dimensions} dimensional coordinate!";

                return null;
            }

            if (!coordinate!.In(table.Size))
            {
                message = "Invalid input! Please enter a coordinate within in the game space!";

                return null;
            }

            return coordinate;
        }

        protected Coordinate GenerateCoordinate()
        {
            Random random = new();
            int[] numbers = new int[table.Dimensions];

            for (int i = 0; i < table.Dimensions; i++)
            {
                numbers[i] = random.Next(0, table.Size[i]);
            }

            Thread.Sleep(10);

            return new Coordinate(numbers);
        }
        #endregion
    }
}