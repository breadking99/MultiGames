using System.Text;

namespace MultiGames.Tables
{
    /// <summary>
    /// Represents a utility class for drawing a table in a formatted string representation.
    /// </summary>
    public class TableDraw
    {
        #region Fields
        /// <summary>
        /// Represents the size of the table in each dimension.
        /// </summary>
        private readonly Size _size;

        /// <summary>
        /// Stores the sizes of the horizontal dimensions of the table.
        /// </summary>
        private readonly Size _horizontals;

        /// <summary>
        /// Stores the sizes of the vertical dimensions of the table.
        /// </summary>
        private readonly Size _verticals;

        /// <summary>
        /// Represents the total width of the table in terms of horizontal elements.
        /// </summary>
        private readonly int _width;

        /// <summary>
        /// Represents the total height of the table in terms of vertical elements.
        /// </summary>
        private readonly int _height;

        /// <summary>
        /// A two-dimensional array that stores the string representation of the table's elements.
        /// </summary>
        private readonly string[,] _elements;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="TableDraw"/> class using the specified table.
        /// </summary>
        /// <param name="table">The table to be drawn.</param>
        public TableDraw(Table<string> table)
        {
            _size = table.Size;
            int[] horizontals = new int[_size.Dimensions / 2 + _size.Dimensions % 2];
            int[] verticals = new int[_size.Dimensions / 2];

            for (int i = 0; i < _size.Dimensions; i++)
            {
                if (i % 2 == 0)
                {
                    horizontals[i / 2] = _size[i];
                }
                else
                {
                    verticals[i / 2] = _size[i];
                }
            }

            _horizontals = new(horizontals);
            _verticals = new(verticals);
            _width = 1;
            _height = 1;

            for (int i = 0; i < _horizontals.Dimensions; i++)
            {
                _width *= _horizontals[i];
            }

            for (int i = 0; i < _verticals.Dimensions; i++)
            {
                _height *= _verticals[i];
            }

            _elements = new string[_width, _height];

            for (int i = 0; i < _size.Total; i++)
            {
                Coordinate coordinate = table.Coordinates[i];
                var (x, y) = GetPosition(coordinate);
                _elements[x, y] = table[i].ToString();
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Returns a string representation of the table.
        /// </summary>
        /// <returns>A formatted string representation of the table.</returns>
        public override string ToString() => FromRows(FromColumns());

        /// <summary>
        /// Combines rows into a single string with appropriate line breaks.
        /// </summary>
        /// <param name="rows">An array of strings representing the rows of the table.</param>
        /// <returns>A single string representing the table with line breaks.</returns>
        private string FromRows(string[] rows)
        {
            StringBuilder sb = new(_height);

            for (int i = 0; i < _height; i++)
            {
                sb.Append(rows[i]);
                sb.Append(new string('\n', 1 + CountMultiplier(i, _horizontals.Numbers)));
            }

            return sb.ToString().TrimEnd('\n');
        }

        /// <summary>
        /// Converts the table's columns into an array of strings representing rows.
        /// </summary>
        /// <returns>An array of strings where each string represents a row of the table.</returns>
        private string[] FromColumns()
        {
            string[] rows = new string[_height];

            for (int i = 0; i < _height; i++)
            {
                StringBuilder sb = new(_width);

                for (int j = 0; j < _width; j++)
                {
                    sb.Append(_elements[j, i]);
                    sb.Append(new string(' ', 1 + CountMultiplier(j, _horizontals.Numbers)));
                }

                rows[i] = sb.ToString().TrimEnd(' ');
            }

            return rows;
        }

        /// <summary>
        /// Calculates the position of an element in the two-dimensional array based on its coordinate.
        /// </summary>
        /// <param name="coordinate">The coordinate of the element.</param>
        /// <returns>A tuple containing the x and y positions of the element.</returns>
        private (int, int) GetPosition(Coordinate coordinate)
        {
            int x = 0;
            int y = 0;
            int multiplierX = 1;
            int multiplierY = 1;

            for (int i = 0; i < coordinate.Dimensions; i++)
            {
                if (i % 2 == 0)
                {
                    x += coordinate[i] * multiplierX;
                    multiplierX *= _horizontals[i / 2];
                }
                else
                {
                    y += coordinate[i] * multiplierY;
                    multiplierY *= _verticals[i / 2];
                }
            }

            return (x, y);
        }

        /// <summary>
        /// Counts the number of multipliers for a given index based on the provided numbers array.
        /// </summary>
        /// <param name="index">The index to evaluate.</param>
        /// <param name="numbers">An array of numbers representing the multipliers.</param>
        /// <returns>The count of multipliers for the given index.</returns>
        private static int CountMultiplier(int index, int[] numbers)
        {
            int count = 0;
            int multiplier = numbers[0];
            int i = 1;

            while ((index + 1) % multiplier == 0 && i < numbers.Length)
            {
                count++;
                multiplier *= numbers[i];
                i++;
            }

            return count;
        }
        #endregion
    }
}