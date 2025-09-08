namespace MultiGames.MultiTables.Unused
{
    public class Space(Interval[] intervals)
    {
        #region Fields
        private readonly Interval[] _intervals = intervals;
        #endregion

        #region Properties
        public Interval[] Intervals { get => _intervals; }
        public int Dimensions => Intervals.Length;
        public OriginSpace Origin => Split().Item1;
        #endregion

        #region Methods
        public static Space Create(params Interval[] intervals) => new(intervals);
        public static Space Create(OriginSpace space, Shift shift) => shift.Add(space);
        public (OriginSpace, Shift) Split() => Shift.Split(this);
        public override string ToString() => $"[{string.Join("; ", _intervals.Select(x => x.ToString()))}]";
        #endregion
    }
}