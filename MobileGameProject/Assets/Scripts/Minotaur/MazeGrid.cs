namespace MobileGameProject.Minotaur
{
    public enum MazeBlockColor
    {
        Empty = 0,
        Red = 1,
        Green = 2,
        Blue = 3,
        Yellow = 4,
        Purple = 5
    }
    
    public class MazeGrid
    {
        private int _columns = 10;
        public int Columns => _columns;
        private int _rows = 18;
        public int Rows => _rows;

        private MazeBlockColor[,] _grid;

        public MazeBlockColor this[int column, int row]
        {
            get => _grid[column, row];
            set => _grid[column, row] = value;
        }

        public void CreateGrid(int columnCount, int rowCount)
        {
            _columns = columnCount;
            _rows = rowCount;

            _grid = new MazeBlockColor[_columns, _rows];
            for (int i = 0; i < _columns; i++)
            for (int j = 0; j < _rows; j++)
                _grid[i, j] = MazeBlockColor.Empty;

            _grid[0, 0] = MazeBlockColor.Red;
            _grid[_columns - 1, _rows - 1] = MazeBlockColor.Blue;
        }
    }
}