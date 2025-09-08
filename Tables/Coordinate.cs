namespace MultiGames.Tables
{
    /// <summary>
    /// Represents a coordinate in a multi-dimensional space.
    /// Each coordinate is defined by a set of integers, one for each dimension.
    /// </summary>
    public class Coordinate(params int[] numbers) : Naturals(numbers)
    {
        #region Constuctors
        /// <summary>
        /// Initializes a new instance of the <see cref="Coordinate"/>
        /// class using the specified <see cref="Naturals"/> object.
        /// </summary>
        /// <remarks>This constructor delegates to another constructor that accepts a collection of numbers.
        /// Ensure that the <paramref name="naturals"/> parameter is not null and contains valid data.</remarks>
        /// <param name="naturals">An instance of <see cref="Naturals"/>
        /// that provides the numbers used to initialize the coordinate.</param>
        public Coordinate(Naturals naturals) : this(naturals.Numbers) { }
        #endregion

        #region Methods
        /// <summary>
        /// Creates a shallow copy of the current <see cref="Coordinate"/> instance.
        /// </summary>
        /// <returns>A new <see cref="Coordinate"/> instance with the same numbers.</returns>
        public override object Clone() => new Coordinate([.. numbers]);

        public override bool Equals(object? obj)
        {
            if (obj is not Coordinate other) return false;
            if (other.Dimensions != Dimensions) return false;

            for (int i = 0; i < Dimensions; i++)
            {
                if (this[i] != other[i]) return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            foreach (int number in numbers)
            {
                hash = hash * 31 + number;
            }
            return hash;
        }

        /// <summary>
        /// Calculates a new coordinate by adding the specified direction to the current coordinate,
        /// while ensuring the result remains within the bounds of the given size.
        /// </summary>
        /// <param name="direction">The direction to add to the current coordinate.
        /// Must have the same dimensions as the current coordinate.</param>
        /// <param name="size">The size representing the bounds within which the resulting coordinate must remain.
        /// Must have the same dimensions as the current coordinate.</param>
        /// <returns>A <see cref="Coordinate"/> representing the new position if the resulting coordinate is within bounds; 
        /// otherwise, <see langword="null"/>.</returns>
        /// <exception cref="ArgumentException">Thrown if the dimensions of <paramref name="direction"/>
        /// or <paramref name="size"/> do not match the dimensions of the current coordinate.</exception>
        public Coordinate? AddOptional(Direction direction, Size size)
        {
            if (Dimensions != direction.Dimensions && Dimensions != size.Dimensions)
                throw new ArgumentException("The dimensions must be the same!");

            int[] numbers = new int[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                int number = this[i] + direction[i];

                if (number >= size[i] || number < 0) return null;

                numbers[i] = number;
            }

            return new(numbers);
        }

        /// <summary>
        /// Adds the components of the specified direction to this coordinate
        /// and returns the resulting coordinate.
        /// </summary>
        /// <param name="direction">The direction to add.
        /// Must have the same number of dimensions as this coordinate.</param>
        /// <returns>A <see cref="Coordinate"/> representing the result of adding the components of 
        /// <paramref name="direction"/> to this coordinate.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the dimensions of <paramref name="direction"/> do not match the dimensions of this coordinate.
        /// </exception>
        public Coordinate Add(Direction direction)
        {
            if (Dimensions != direction.Dimensions)
                throw new ArgumentException("The dimensions must be the same!");

            int[] numbers = new int[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                numbers[i] = this[i] + direction[i];
            }

            return new(numbers);
        }

        /// <summary>
        /// Subtracts the corresponding components of the specified coordinate from this coordinate
        /// and returns the resulting direction.
        /// </summary>
        /// <param name="other">The coordinate to subtract.
        /// Must have the same number of dimensions as this coordinate.</param>
        /// <returns>A <see cref="Direction"/> representing the result of subtracting the components of 
        /// <paramref name="other"/> from this coordinate.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the dimensions of <paramref name="other"/> do not match the dimensions of this coordinate.
        /// </exception>
        public Direction Sub(Coordinate other)
        {
            if (Dimensions != other.Dimensions)
                throw new ArgumentException("The dimensions must be the same!");

            int[] numbers = new int[Dimensions];

            for (int i = 0; i < Dimensions; i++)
            {
                numbers[i] = this[i] - other[i];
            }

            return new(numbers);
        }

        /// <summary>
        /// Determines whether the current coordinate is within the bounds of the specified size.
        /// </summary>
        /// <param name="size">
        /// The size of the multi-dimensional space, used to define the upper bounds for each dimension.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the coordinate is within the bounds of the specified size; 
        /// otherwise, <see langword="false"/>.
        /// </returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the dimensions of the current coordinate and the specified size do not match.
        /// </exception>
        public bool In(Size size)
        {
            if (Dimensions != size.Dimensions)
                throw new ArgumentException("The dimensions must be the same!");

            for (int i = 0; i < Dimensions; ++i)
            {
                if (numbers[i] >= size[i]) return false;
            }

            return true;
        }
        #endregion
    }
}