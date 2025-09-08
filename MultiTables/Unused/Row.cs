namespace MultiGames.MultiTables.Unused
{
    public class Row<Type>(params Type[] elements)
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
        public override string ToString() => $"{string.Join(new string(' ', Space), _elements)}";
        //public Row<string> ToStringType()
        //{
        //    string[] elements = new string[_elements.Length];

        //    for (int i = 0; i < _elements.Length; i++)
        //    {
        //        elements[i] = _elements[i]?.ToString() ?? string.Empty;
        //    }

        //    return new(elements);
        //}

        //public static string ReduceRow(Row<string> row, int space)
        //{
        //    string[] elements = new string[row.Size];
        //    for (int i = 0; i < row.Size; i++)
        //    {
        //        elements[i] = row[i]?.ToString() ?? string.Empty;
        //    }
        //    return string.Join(new string(' ', space), elements);
        //}

        //public static Row<string> Reduce(Column<Row<string>> column, int space)
        //{
        //    int columnSize = column.Size;
        //    int rowSize = column[0].Size;

        //    string[] elements = new string[columnSize * rowSize];

        //    for (int i = 0; i < columnSize; i++)
        //    {
        //        for (int j = 0; j < rowSize; j++)
        //        {
        //            elements[i * rowSize + j] = column[i][j].ToStringType().ToString();
        //        }
        //    }
        //    int index = 0;
        //    for (int i = 0; i < rowSize; i++)
        //    {
        //        elements[i] = row[i].ToStringType().ToString();
        //        index++;
        //    }
        //    return new(elements);
        //}
        #endregion
    }
}