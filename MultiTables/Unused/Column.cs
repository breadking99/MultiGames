namespace MultiGames.MultiTables.Unused
{
    public class Column<Type>(params Type[] elements)
    {
        #region Fields
        private readonly Type[] _elements = elements;
        #endregion
        #region Properties
        public Type this[int index] => _elements[index];
        public int Size => _elements.Length;
        public int Space { get; set; } = 1;
        #endregion

        #region Methods
        public override string ToString() => $"{string.Join(new string('\n', Space), _elements)}";
        #endregion
    }
}