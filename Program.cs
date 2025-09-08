// See https://aka.ms/new-console-template for more information
using MultiGames.Games;
using MultiGames.Tables;

// LIMMITS
/*
TOTAL: 10K
    1D: 10K
    2D: 100 * 100
    3D: 21 * 21 * 21
    4D: 10 * 10 * 10 * 10
    5D: 6 * 6 * 6 * 6 * 6
    6D: 4 * 4 * 4 * 4 * 4 * 4
    7D: 3 * 3 * 3 * 3 * 3 * 3 * 3
    8D: 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3
    9D: 2 * 2 * 2 * 2 * 2 * 2 * 2 * 2 * 2
    10D: 2 * 2 * 2 * 2 * 2 * 2 * 2 * 2 * 2 * 2
TOTAL: 100K
    1D: 100K
    2D: 316 * 316
    3D: 46 * 46 * 46
    4D: 17 * 17 * 17 * 17
    5D: 10 * 10 * 10 * 10 * 10
    6D: 6 * 6 * 6 * 6 * 6 * 6
    7D: 5 * 5 * 5 * 5 * 5 * 5 * 5
    8D: 4 * 4 * 4 * 4 * 4 * 4 * 4 * 4
    9D: 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3
    10D: 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3
TOTAL: 1M
    1D: 1M
    2D: 1K * 1K
    3D: 100 * 100 * 100
    4D: 31 * 31 * 31 * 31
    5D: 15 * 15 * 15 * 15 * 15
    6D: 10 * 10 * 10 * 10 * 10 * 10
    7D: 6 * 6 * 6 * 6 * 6 * 6 * 6
    8D: 5 * 5 * 5 * 5 * 5 * 5 * 5 * 5
    9D: 4 * 4 * 4 * 4 * 4 * 4 * 4 * 4 * 4
    10D: 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3 * 3
*/

//Table<string> chess = new(4, 10, "X");

//for (int i = 0; i < chess.Count; i++)
//{
//    if (i % 2 == 1)
//    {
//        chess[i] = "O";
//    }
//}

//Console.WriteLine(chess);

//TicTacToeGame game = new(2, 3);
//game.StartGame();

//Coordinate coordinate = new(0, 0, 0);
//List<Coordinate> coordinates = CoordinateManager.AllNeighbors(coordinate, new(5,5,5));

//foreach (Coordinate c in coordinates)
//{
//    Console.WriteLine(c);
//}

//Console.WriteLine(CoordinateManager.AreNeighbors(new(1, 1, 1), new(1, 1, 1)));
//Console.WriteLine(CoordinateManager.AreNeighbors(new(1, 1, 1), new(1, 1, 2)));
//Console.WriteLine(CoordinateManager.AreNeighbors(new(1, 1, 1), new(1, 2, 2)));
//Console.WriteLine(CoordinateManager.AreNeighbors(new(1, 1, 1), new(2, 2, 2)));

//Loop loop = new(new(1, 1, 1), new(4, 5, 6));




//Size size = new(2, 3, 4);
//Coordinate coordinate = new(1, 2, 3);
//var neighbors = CoordinateManager.AllNeighbors(coordinate, size);

//Console.WriteLine($"Neighbors of {coordinate}:");

//for (int i = 0; i < neighbors.Count; i++)
//{
//    Console.WriteLine($"{neighbors[i].Item1} - {neighbors[i].Item2}");
//}





//var (start, end) = coordinate.GetBoundNeighbors(size);

//for (MultiIndex index = new(start, end); index.Condition; index.Increment())
//{
//    Console.WriteLine(index.Current);
//}
//while (!loop.End())
//{
//    Console.WriteLine(loop.Current());
//    loop.Next();
//}

Console.WriteLine("Two Player or Auto? (t/a)");
string? input = Console.ReadLine();
bool auto = input != null && input.ToLower() == "a";

int dim = 6;
int size = 3;
int countToWin = 3;

TicTacToeGame game = new(dim, size, countToWin, auto);
game.Start();