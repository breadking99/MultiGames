namespace MultiGames.Fields
{
    /// <summary>
    /// Represents a field with various flags and properties.
    /// </summary>
    public class Field
    {
        #region Properties
        public bool Flag1 { get; set; } = false;
        public bool Flag2 { get; set; } = false;
        public bool Flag3 { get; set; } = false;
        public bool Flag4 { get; set; } = false;
        public bool Flag5 { get; set; } = false;
        public bool Flag6 { get; set; } = false;
        public bool Flag7 { get; set; } = false;
        public bool Flag8 { get; set; } = false;
        public byte Flag9 { get; set; } = 0;
        public byte Flag10 { get; set; } = 0;
        public byte Flag11 { get; set; } = 0;
        public byte Flag12 { get; set; } = 0;
        public int Value { get; set; } = 0;
        public int Index { get; set; } = 0;
        #endregion

        #region Methods
        public override string ToString() => "#";
        #endregion
    }
}