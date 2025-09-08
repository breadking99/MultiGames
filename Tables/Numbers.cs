namespace MultiGames.Tables
{
    /// <summary>
    /// Represents a collection of integers with indexed access and cloning capabilities.
    /// </summary>
    /// <remarks>The <see cref="Numbers"/> class provides functionality to store and manipulate a collection
    /// of integers. It supports indexed access to elements, retrieving the total number of elements,
    /// and creating a shallow copy of the collection.</remarks>
    public class Numbers : ICloneable
    {
        #region Fields
        /// <summary>
        /// The internal array that stores the numbers.
        /// </summary>
        protected readonly int[] numbers;
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the value at the specified index in the collection.
        /// </summary>
        /// <param name="index">The zero-based index of the element to get or set.</param>
        /// <returns>The value at the specified index.</returns>
        public int this[int index]
        {
            get => numbers[index];
            set => Set(index, value);
        }

        /// <summary>
        /// Gets the number of elements in the collection.
        /// </summary>
        public int Dimensions => numbers.Length;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Numbers"/> class with the specified numbers.
        /// </summary>
        /// <param name="numbers">An array of integers representing the numbers.</param>
        /// <exception cref="ArgumentException">
        /// Thrown if the array is empty.
        /// </exception>
        public Numbers(params int[] numbers)
        {
            if (numbers.Length == 0)
                throw new ArgumentException("There must be at least one element!");

            this.numbers = new int[numbers.Length];

            for (int i = 0; i < numbers.Length; i++)
            {
                this.numbers[i] = numbers[i];
            }
        }
        #endregion

        #region Methods
        public override string ToString() => $"[{string.Join(", ", numbers)}]";

        /// <summary>
        /// Creates a shallow copy of the current <see cref="Numbers"/> instance.
        /// </summary>
        /// <returns>A new <see cref="Numbers"/> instance with the same numbers.</returns>
        public virtual object Clone() => new Numbers([.. numbers]);

        /// <summary>
        /// Sets the value at the specified index in the collection.
        /// </summary>
        /// <param name="index">The zero-based index of the element to set.</param>
        /// <param name="value">The new value to set at the specified index.</param>
        protected virtual void Set(int index, int value) => numbers[index] = value;
        #endregion
    }
}