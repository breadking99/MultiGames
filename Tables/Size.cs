using System.Text;

namespace MultiGames.Tables
{
    /// <summary>
    /// Represents the size of a multi-dimensional space,
    /// including the size of each dimension and the total number of
    /// elements in the space.
    /// </summary>
    /// <remarks>The <see cref="Size"/> class provides functionality to define
    /// and work with the sizes of multi-dimensional spaces.
    /// It supports accessing individual dimension sizes,
    /// calculating the total number of elements in the space,
    /// and creating symmetric spaces where all dimensions have the same size.</remarks>
    public class Size(params int[] numbers) : Naturals(numbers)
    {
        #region Properties
        /// <summary>
        /// Gets the total number of elements in the multi-dimensional space (product of all dimension sizes).
        /// </summary>
        public int Total => GetTotal();

        /// <summary>
        /// Gets the interval value as a string.
        /// </summary>
        public string Interval => GetInterval();

        /// <summary>
        /// Gets the minimum value from the collection of numbers.
        /// </summary>
        public int MinValue => numbers.Min();

        protected override int Minimum => 2;
        #endregion

        #region Methods
        /// <summary>
        /// Creates a symmetric <see cref="Size"/> instance where all dimensions have the same size.
        /// </summary>
        /// <param name="dimension">The number of dimensions.</param>
        /// <param name="size">The size of each dimension.</param>
        /// <returns>A new <see cref="Size"/> instance with the specified dimensions and size.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if the array is empty or if any dimension size is less than 2.
        /// </exception>
        public static Size Symmetric(int dimension, int size)
        {
            int[] numbers = new int[dimension];

            for (int i = 0; i < dimension; i++)
            {
                numbers[i] = size;
            }

            return new (numbers);
        }

        public override string ToString() => $"{string.Join("x", numbers)}";

        /// <summary>
        /// Sets the value at the specified index in the collection.
        /// </summary>
        /// <param name="index">The zero-based index of the element to set.</param>
        /// <param name="value">The new value to set at the specified index.</param>
        /// <exception cref="ArgumentException">Size is immutable, it's values cannot be changed.</exception>
        protected override void Set(int index, int value) => throw new Exception("Size is immutable!");

        /// <summary>
        /// Calculates the total number of elements in the multi-dimensional space
        /// by multiplying the sizes of all dimensions.
        /// </summary>
        /// <returns>The total number of elements in the space.</returns>
        private int GetTotal()
        {
            int linear = 1;

            foreach (int number in numbers)
            {
                linear *= number;
            }

            return linear;
        }

        /// <summary>
        /// Generates a formatted string representing intervals for a collection of numbers.
        /// </summary>
        /// <remarks>This method assumes that the collection of numbers is defined
        /// and accessible within the class. The intervals are always formatted to start from 1.</remarks>
        /// <returns>A string where each number in the collection is represented as an interval
        /// in the format "1 - X", separated by commas.
        /// Returns an empty string if the collection is empty.</returns>
        private string GetInterval() => $"{string.Join(", ", numbers.Select(number => $"1 - {number}"))}";
        #endregion
    }
}