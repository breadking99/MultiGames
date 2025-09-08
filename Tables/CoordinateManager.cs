namespace MultiGames.Tables
{
    /// <summary>
    /// Represents a coordinate in a multi-dimensional space.
    /// Each coordinate is defined by a set of integers, one for each dimension.
    /// </summary>
    public static class CoordinateManager
    {
        #region Public Methods
        /// <summary>
        /// Converts a multidimensional coordinate to a one-dimensional index
        /// based on the specified size of each dimension.
        /// </summary>
        /// <remarks>
        /// This method assumes that the coordinate and size arrays are aligned,
        /// meaning that each index in the coordinate corresponds to the same index in the size.
        /// The calculation is performed using a row-major order.
        /// </remarks>
        /// <param name="coordinate">
        /// The multidimensional coordinate to convert.
        /// Each element represents a position in a specific dimension.
        /// </param>
        /// <param name="size">
        /// The size of each dimension.
        /// Each element represents the maximum size of the corresponding dimension.
        /// </param>
        /// <returns>
        /// A zero-based one-dimensional index
        /// that corresponds to the specified multidimensional coordinate.
        /// </returns>
        public static int CoordinateToIndex(Coordinate coordinate, Size size)
        {
            int index = 0;
            int multiplier = 1;

            for (int i = 0; i < coordinate.Dimensions; i++)
            {
                index += coordinate[i] * multiplier;
                multiplier *= size[i];
            }

            return index;
        }

        /// <summary>
        /// Converts a one-dimensional index to a multidimensional coordinate.
        /// </summary>
        /// <remarks>
        /// This method assumes that the index is within the valid range of the size.
        /// The calculation is performed using a row-major order.
        /// </remarks>
        /// <param name="index">
        /// The one-dimensional index to convert.
        /// </param>
        /// <param name="size">
        /// The size of each dimension.
        /// Each element represents the maximum size of the corresponding dimension.
        /// </param>
        /// <returns>
        /// A multidimensional coordinate
        /// that corresponds to the specified one-dimensional index.
        /// </returns>
        public static Coordinate IndexToCoordinate(int index, Size size)
        {
            int[] numbers = new int[size.Dimensions];
            int multiplier = size.Total;
            int remainder = index;

            for (int i = size.Dimensions - 1; i >= 0; i--)
            {
                multiplier = multiplier / size[i];
                numbers[i] = remainder / multiplier;
                remainder = remainder % multiplier;
            }

            return new(numbers);
        }

        public static Coordinate FromOneBasedIndexing(params int[] numbers)
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                if (i < 0) throw new ArgumentException("All numbers must be at least one!");

                numbers[i]--;
            }

            return new(numbers);
        }
        
        //public static bool AreNeighbors(Coordinate coordinate1, Coordinate coordinate2)
        //{
        //    if (coordinate1.Dimensions != coordinate2.Dimensions) return false;

        //    for (int i = 0; i < coordinate1.Dimensions; i++)
        //    {
        //        if (Math.Abs(coordinate1[i] - coordinate2[i]) > 1) return false;
        //    }

        //    return true;
        //}

        public static List<(Coordinate, Direction)> AllNeighbors(Coordinate coordinate, Size size)
        {
            List<(Coordinate, Direction)> neighbors = [];
            var (start, end) = GetBoundNeighbors(coordinate, size);

            for (MultiIndex index = new(start, end); index.Condition; index.Increment())
            {
                Coordinate current = index.Current;
                Direction direction = current.Sub(coordinate);

                if (!direction.IsZero)
                {
                    neighbors.Add((current, direction));
                }
            }

            return neighbors;
        }

        public static List<Direction> AllPositiveNeighborDirections(int dimensions)
        {
            List<Direction> directions = [];
            Naturals start = new([.. Enumerable.Repeat(0, dimensions)]);
            Naturals end = new([.. Enumerable.Repeat(1, dimensions)]);

            for (MultiIndex index = new(start, end); index.Condition; index.Increment())
            {
                Coordinate current = index.Current;
                Direction direction = new(current.Numbers);

                if (!direction.IsZero)
                {
                    directions.Add(direction);
                }
            }

            return directions;
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// Calculates the neighboring coordinates within the bounds of the given size.
        /// </summary>
        /// <param name="coordinate">The coordinate for which neighbors are calculated.</param>
        /// <param name="size">The size of the multi-dimensional space,
        /// used to determine the upper bounds for the neighbors.</param>
        /// <returns>
        /// A tuple containing two <see cref="Coordinate"/> objects:
        /// - The first is the lower bound neighbor (decreased by one in each dimension, if possible).
        /// - The second is the upper bound neighbor (increased by one in each dimension, if within bounds).
        /// </returns>
        private static (Coordinate, Coordinate) GetBoundNeighbors(Coordinate coordinate, Size size)
        {
            Coordinate lowerBound = DecreaseByOneInBounds(coordinate);
            Coordinate upperBound = IncreaseByOneInBounds(coordinate, size);

            return (lowerBound, upperBound);
        }

        /// <summary>
        /// Returns a new coordinate with each dimension increased by one, if it is within the bounds of the given size.
        /// </summary>
        /// <param name="coordinate">The coordinate to modify.</param>
        /// <param name="size">
        /// The size of the multi-dimensional space, used to determine the upper bounds for each dimension.
        /// </param>
        /// <returns>A new <see cref="Coordinate"/> with updated values.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the number of dimensions in the coordinate does not match the number of dimensions in the size.
        /// </exception>
        private static Coordinate IncreaseByOneInBounds(Coordinate coordinate, Size size)
        {
            if (coordinate.Dimensions != size.Dimensions)
                throw new ArgumentException("The coordinate and size must have the same number of dimensions.");

            Coordinate result = (Coordinate)coordinate.Clone();

            for (int i = 0; i < result.Dimensions; i++)
            {
                if (result[i] < size[i]) result[i]++;
            }

            return result;
        }

        /// <summary>
        /// Returns a new coordinate with each dimension decreased by one, if it is greater than zero.
        /// </summary>
        /// <param name="coordinate">The coordinate to modify.</param>
        /// <returns>A new <see cref="Coordinate"/> with updated values.</returns>
        private static Coordinate DecreaseByOneInBounds(Coordinate coordinate)
        {
            Coordinate result = (Coordinate)coordinate.Clone();

            for (int i = 0; i < result.Dimensions; i++)
            {
                if (result[i] > 0) result[i]--;
            }

            return result;
        }
        #endregion
    }
}