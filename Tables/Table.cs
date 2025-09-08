namespace MultiGames.Tables
{
    /// <summary>
    /// Represents a multi-dimensional table of elements,
    /// where each element is accessible via one-dimensional or
    /// multi-dimensional indexing.
    /// </summary>
    /// <remarks>
    /// The <see cref="Table{Type}"/> class provides functionality
    /// for creating and managing a table with arbitrary dimensions.
    /// Elements can be accessed using one-dimensional indices,
    /// multi-dimensional coordinates, or <see cref="Coordinate"/> objects.
    /// The table supports initialization with a default value and
    /// offers properties to retrieve its size, dimensions,
    /// and total element count.
    /// </remarks>
    /// <typeparam name="Type">
    /// The type of elements stored in the table.
    /// </typeparam>
    public class Table<Type>
    {
        #region Fields
        /// <summary>
        /// Represents the size of the table in each dimension.
        /// </summary>
        private readonly Size _size;

        /// <summary>
        /// A one-dimensional array that stores the elements of the table.
        /// </summary>
        private readonly Type[] _elements;

        /// <summary>
        /// A list that maps each index to its corresponding coordinate in the table.
        /// </summary>
        private readonly List<Coordinate> _indexToCoordinate;

        /// <summary>
        /// A dictionary that maps each coordinate to its corresponding index in the table.
        /// </summary>
        private readonly Dictionary<Coordinate, int> _coordinateToIndex;
        #endregion

        #region Properties
        /// <summary>
        /// Gets the size of the table in each dimension.
        /// </summary>
        public Size Size => _size;

        /// <summary>
        /// Gets the number of dimensions in the table.
        /// </summary>
        public int Dimensions => Size.Dimensions;

        /// <summary>
        /// Gets the total number of elements in the table.
        /// </summary>
        public int Count => _elements.Length;

        /// <summary>
        /// Gets the list of coordinates corresponding to each index in the table.
        /// </summary>
        public List<Coordinate> Coordinates => _indexToCoordinate;

        /// <summary>
        /// Gets the dictionary that maps coordinates to their corresponding indices.
        /// </summary>
        public Dictionary<Coordinate, int> Indexes => _coordinateToIndex;

        /// <summary>
        /// Gets or sets the element at the specified one-dimensional index.
        /// </summary>
        /// <param name="index">
        /// The one-dimensional index of the element.
        /// </param>
        /// <returns>
        /// The element at the specified index.
        /// </returns>
        public Type this[int index]
        {
            get => _elements[index];
            set => _elements[index] = value;
        }

        /// <summary>
        /// Gets or sets the element at the specified multi-dimensional coordinate.
        /// </summary>
        /// <param name="coordinate">
        /// The multi-dimensional coordinate of the element.
        /// </param>
        /// <returns>
        /// The element at the specified coordinate.
        /// </returns>
        public Type this[params int[] coordinate]
        {
            get => _elements[GetIndex(coordinate)];
            set => _elements[GetIndex(coordinate)] = value;
        }

        /// <summary>
        /// Gets or sets the element at the specified <see cref="Coordinate"/>.
        /// </summary>
        /// <param name="coordinate">
        /// The <see cref="Coordinate"/> of the element.
        /// </param>
        /// <returns>
        /// The element at the specified coordinate.
        /// </returns>
        public Type this[Coordinate coordinate]
        {
            get => _elements[GetIndex(coordinate)];
            set => _elements[GetIndex(coordinate)] = value;
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Table{Type}"/>
        /// class with the specified size and default value.
        /// </summary>
        /// <param name="size">
        /// The size of the table in each dimension.
        /// </param>
        /// <param name="def">
        /// The default value for all elements in the table.
        /// </param>
        public Table(Size size, Type def)
        {
            _size = size;
            _elements = new Type[_size.Total];
            _indexToCoordinate = new(_size.Total);
            _coordinateToIndex = new(_size.Total);

            for (int i = 0; i < _size.Total; i++)
            {
                _elements[i] = def;
                Coordinate coordinate = IndexToCoordinate(i);
                _indexToCoordinate.Add(coordinate);
                _coordinateToIndex.Add(coordinate, i);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Table{Type}"/> class with symmetric dimensions.
        /// </summary>
        /// <param name="dimension">
        /// The number of dimensions.
        /// </param>
        /// <param name="size">
        /// The size of each dimension.
        /// </param>
        /// <param name="def">
        /// The default value for all elements in the table.
        /// </param>
        public Table(int dimension, int size, Type def)
            : this(Size.Symmetric(dimension, size), def) { }
        #endregion

        #region Methods
        /// <summary>
        /// Returns a string representation of the table.
        /// </summary>
        /// <returns>
        /// A string representation of the table.
        /// </returns>
        public override string ToString()
        {
            Table<string> table = ToStringTable();
            TableDraw draw = new(table);

            return draw.ToString();
        }

        /// <summary>
        /// Gets the one-dimensional index corresponding to the specified multi-dimensional coordinate.
        /// </summary>
        /// <param name="coordinate">
        /// The multi-dimensional coordinate.
        /// </param>
        /// <returns>
        /// The one-dimensional index.
        /// </returns>
        private int GetIndex(int[] coordinate) => _coordinateToIndex[new(coordinate)];

        /// <summary>
        /// Gets the one-dimensional index corresponding to the specified <see cref="Coordinate"/>.
        /// </summary>
        /// <param name="coordinate">
        /// The <see cref="Coordinate"/>.
        /// </param>
        /// <returns>
        /// The one-dimensional index.
        /// </returns>
        private int GetIndex(Coordinate coordinate) => _coordinateToIndex[coordinate];

        /// <summary>
        /// Gets the <see cref="Coordinate"/> corresponding to the specified one-dimensional index.
        /// </summary>
        /// <param name="index">
        /// The one-dimensional index.
        /// </param>
        /// <returns>
        /// The <see cref="Coordinate"/>.
        /// </returns>
        private Coordinate IndexToCoordinate(int index) => CoordinateManager.IndexToCoordinate(index, Size);

        /// <summary>
        /// Converts the table to a string table where each element is represented as a string.
        /// </summary>
        /// <returns>
        /// A <see cref="Table{string}"/> containing string representations of the elements.
        /// </returns>
        private Table<string> ToStringTable()
        {
            Table<string> table = new(_size, string.Empty);
            for (int i = 0; i < _elements.Length; i++)
            {
                table[i] = _elements[i]?.ToString() ?? string.Empty;
            }
            return table;
        }
        #endregion
    }
}