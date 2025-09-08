namespace MultiGames.MultiTables.Unused
{
    public class OriginSpace
    {
        #region Fields
        private readonly int[] _distances;
        #endregion

        #region Properties
        public int[] Distances { get => _distances; }
        public int Dimensions => Distances.Length;
        #endregion

        #region Constructors
        public OriginSpace(int[] distances)
        {
            if (distances.Length == 0) throw new ArgumentException("The space can't be zero dimensional!");

            foreach (int i in distances)
            {
                if (i < 1) throw new ArgumentException("The space size must be greater than zero for all dimensions!");
            }

            _distances = distances;
        }
        #endregion

        #region Methods
        public static OriginSpace Create(params int[] distances) => new (distances);
        public static OriginSpace CreateSymmetric(int dimension, int distance)
        {
            int[] distances = new int[dimension];

            for (int i = 0; i < distances.Length; i++)
            {
                distances[i] = distance;
            }

            return Create(distances);
        }
        public override string ToString() => $"[{string.Join("; ", Distances)}]";
        #endregion
    }
}