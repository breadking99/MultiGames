namespace MultiGames.MultiTables.Unused
{
    public class Shift(int[] distances)
    {
        #region Properties
        public static Shift Zero => new([]);
        public int[] Distances { get; set; } = distances;
        public int Dimensions => Distances.Length;
        #endregion

        #region Methods
        public static Shift Create(params int[] distances) => new(distances);
        public static (OriginSpace,Shift) Split(Space space)
        {
            int dimension = space.Dimensions;
            int[] originDistances = new int[dimension];
            int[] shiftDistances = new int[dimension];

            for (int i = 0; i < dimension; i++)
            {
                originDistances[i] = space.Intervals[i].Distance;
                shiftDistances[i] = space.Intervals[i].Start;
            }

            return (new(originDistances), new(shiftDistances));
        }
        public Space Add(OriginSpace space)
        {
            int dimensions = Math.Max(Dimensions, space.Dimensions);
            Interval[] intervals = new Interval[dimensions];

            for (int i = 0; i < space.Dimensions; i++)
            {
                int start = i < Dimensions ? Distances[i] : 0;
                int end = space.Distances[i] + start;
                intervals[i] = new (start, end);
            }

            return new(intervals);
        }
        public Space Sub(OriginSpace space)
        {
            int dimensions = Math.Max(Dimensions, space.Dimensions);
            Interval[] intervals = new Interval[dimensions];

            for (int i = 0; i < space.Dimensions; i++)
            {
                int start = i < Dimensions ? Distances[i] : 0;
                int end = space.Distances[i] - start;
                intervals[i] = new(start, end);
            }

            return new(intervals);
        }
        public void Add(Shift other)
        {
            int dimensions = Math.Max(Dimensions, other.Dimensions);
            int[] intervals = new int[dimensions];

            for (int i = 0; i < dimensions; i++)
            {
                int a = i < Dimensions ? Distances[i] : 0;
                int b = i < other.Dimensions ? other.Distances[i] : 0;
                intervals[i] = a + b;
            }

            Distances = intervals;
        }
        public void Sub(Shift other)
        {
            int dimensions = Math.Max(Dimensions, other.Dimensions);
            int[] intervals = new int[dimensions];

            for (int i = 0; i < dimensions; i++)
            {
                int a = i < Dimensions ? Distances[i] : 0;
                int b = i < other.Dimensions ? other.Distances[i] : 0;
                intervals[i] = a - b;
            }

            Distances = intervals;
        }
        #endregion

    }
}