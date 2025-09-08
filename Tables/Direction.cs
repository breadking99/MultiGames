namespace MultiGames.Tables
{
    /// <summary>
    /// Represents a collection of numbers.
    /// </summary>
    /// <remarks>It used to represent a direction in a multi-dimensional space.</remarks>
    public class Direction(params int[] numbers) : Numbers(numbers)
    {
        #region Properties
        /// <summary>
        /// Gets a value indicating whether the current object represents a zero value.
        /// </summary>
        public bool IsZero => GetIsZero();

        /// <summary>
        /// Gets the negate of the current <see cref="Direction"/> instance.
        /// which is a new <see cref="Direction"/> instance with all elements negated.
        /// </summary>
        public Direction Negate => GetNegate();
        #endregion

        #region Methods
        public override object Clone() => new Direction([.. numbers]);

        /// <summary>
        /// Determines whether the specified <see cref="Direction"/> is the reverse of the current instance.
        /// </summary>
        /// <param name="other">The <see cref="Direction"/> to compare with the current instance.</param>
        /// <returns><see langword="true"/> if the specified <see cref="Direction"/>
        /// is the reverse of the current instance; otherwise, <see langword="false"/>.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the dimensions of the current instance and <paramref name="other"/> are not the same.
        /// </exception>
        public bool IsReverse(Direction other)
        {
            if (Dimensions != other.Dimensions)
                throw new ArgumentException("The dimensions must be the same!");

            for (int i = 0; i < Dimensions; i++)
            {
                if (numbers[i] != -other[i])
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Determines whether all elements in the <c>numbers</c> array are zero.
        /// </summary>
        /// <remarks>This method iterates through the <c>numbers</c> array to check if any element is non-zero.
        /// If a non-zero element is found, the method returns <see langword="false"/> immediately.</remarks>
        /// <returns><see langword="true"/> if all elements in the <c>numbers</c> array are zero;
        /// otherwise, <see langword="false"/>.</returns>
        private bool GetIsZero()
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0) return false;
            }

            return true;
        }

        /// <summary>
        /// Gets a new <see cref="Direction"/> instance that represents the negate of the current instance.
        /// </summary>
        private Direction GetNegate()
        {
            int[] reversed = new int[numbers.Length];

            for (int i = 0; i < numbers.Length; i++)
            {
                reversed[i] = -numbers[i];
            }

            return new(reversed);
        }
        #endregion
    }
}