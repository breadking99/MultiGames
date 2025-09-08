namespace MultiGames.Tables
{
    /// <summary>
    /// Represents an iterator for multi-dimensional indices.
    /// Allows iteration over a range of indices defined by a start and end point.
    /// </summary>
    public class MultiIndex
    {
        #region Fields
        /// <summary>
        /// The starting point of the multi-dimensional index range.
        /// </summary>
        private readonly Naturals _start;

        /// <summary>
        /// The ending point of the multi-dimensional index range.
        /// </summary>
        private readonly Naturals _end;

        /// <summary>
        /// The current position of the iterator within the multi-dimensional index range.
        /// </summary>
        private readonly Naturals _index;

        /// <summary>
        /// Indicates whether the iterator has reached the end of the range.
        /// </summary>
        private bool _isEnd = false;
        #endregion

        #region Properties
        /// <summary>
        /// Gets the current position of the iterator as a <see cref="Coordinate"/>.
        /// </summary>
        public Coordinate Current => new(_index.Numbers);

        /// <summary>
        /// Gets a value indicating whether the iterator should continue iterating.
        /// </summary>
        public bool Condition => GetCondition();
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiIndex"/> class with the specified start and end points.
        /// </summary>
        /// <param name="start">The starting point of the multi-dimensional index range.</param>
        /// <param name="end">The ending point of the multi-dimensional index range.</param>
        /// <exception cref="ArgumentException">
        /// Thrown if the dimensions of <paramref name="start"/> and <paramref name="end"/> do not match.
        /// </exception>
        public MultiIndex(Naturals start, Naturals end)
        {
            if (start.Dimensions != end.Dimensions)
                throw new ArgumentException("The start and end length must be the same!");

            _start = start;
            _end = end;
            _index = new(start.Numbers);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Advances the iterator to the next position in the multi-dimensional index range.
        /// </summary>
        /// <remarks>
        /// If the current dimension overflows,
        /// it resets to the start value and increments the next dimension.
        /// </remarks>
        public void Increment()
        {
            int i = 0;
            bool overflow = true;

            while (overflow && i < _index.Dimensions)
            {
                if (_index[i] < _end[i])
                {
                    overflow = false;
                    _index[i]++;
                }
                else
                {
                    _index[i] = _start[i];
                    i++;
                }
            }
        }

        /// <summary>
        /// Determines whether the iterator should continue iterating.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if the iterator has not reached the end of the range;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        private bool GetCondition()
        {
            if (_isEnd) return false;

            for (int i = _index.Dimensions - 1; i >= 1; i--)
            {
                if (_index[i] != _end[i]) return true;
            }
            
            if (_index[0] == _end[0])
            {
                _isEnd = true;
            }

            return true;
        }
        #endregion
    }
}