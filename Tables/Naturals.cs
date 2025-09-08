namespace MultiGames.Tables
{
    /// <summary>
    /// Represents a collection of natural numbers.
    /// </summary>
    /// <remarks>The <see cref="Naturals"/> class provides functionality to store and manipulate a collection
    /// of natural numbers. It supports indexed access to elements, retrieving the total number of elements,
    /// and creating a shallow copy of the collection.</remarks>
    public class Naturals : Numbers
    {
        #region Properties
        /// <summary>
        /// Gets the array of numbers.
        /// </summary>
        public int[] Numbers => numbers;

        /// <summary>
        /// Gets the minimum value for the collection's elements.
        /// </summary>
        protected virtual int Minimum => 0;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Naturals"/> class with the specified numbers.
        /// </summary>
        /// <param name="numbers">An array of integers representing the natural numbers.</param>
        /// <exception cref="ArgumentException">
        /// Thrown if the array is empty or if any number in the array is negative.
        /// </exception>
        public Naturals(params int[] numbers) : base(numbers)
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] < Minimum)
                    throw new ArgumentException($"All numbers must be positive and at least {Minimum}!");
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Creates a shallow copy of the current <see cref="Naturals"/> instance.
        /// </summary>
        /// <returns>A new <see cref="Naturals"/> instance with the same numbers.</returns>
        public override object Clone() => new Naturals([.. numbers]);

        /// <summary>
        /// Sets the value at the specified index in the collection.
        /// </summary>
        /// <param name="index">The zero-based index of the element to set.</param>
        /// <param name="value">The new value to set at the specified index.</param>
        /// <exception cref="ArgumentException">Thrown if the value is negative.</exception>
        protected override void Set(int index, int value)
        {
            if (value < 0)
                throw new ArgumentException("All numbers must be positive!");

            numbers[index] = value;
        }
        #endregion
    }
}