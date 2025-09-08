using MultiGames.Enums;

namespace MultiGames.Fields
{
    public class TicTacToeField : Field
    {
        #region Properties
        public TicTacToeEnum Symbol
        {
            get => (TicTacToeEnum)Flag9;
            set => Flag9 = (byte)value;
        }
        #endregion
        #region Methods
        public override string ToString()
        {
            return Symbol switch
            {
                TicTacToeEnum.X => "X",
                TicTacToeEnum.O => "O",
                _ => "_",
            };
        }
        #endregion
    }
}