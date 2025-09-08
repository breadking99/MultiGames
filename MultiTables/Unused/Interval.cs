namespace MultiGames.MultiTables.Unused
{
    public class Interval
    {
        #region Properties
        public int Start { get; set; }
        public int End { get; set; }
        public int Distance => End - Start;
        #endregion

        #region Constructors
        public Interval(int start = 0, int end = 1)
        {
            if (start >= end) throw new ArgumentException("Interval start cannot be greater then end!");
            Start = start;
            End = end;
        }
        #endregion

        #region Methods
        public override string ToString() => $"[{Start}, {End}]";
        #endregion
    }
}