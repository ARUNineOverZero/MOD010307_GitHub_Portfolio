using Unity.Profiling;

namespace MobileGameProject.ConnectAcross
{
    public enum BlockColor
    {
        DestructionBlock = -1,
        Empty = 0,
        Red = 1,
        Green = 2,
        Blue = 3,
        Yellow = 4,
        Purple = 5
    }

    public class Grid
    {
        private int _columns = 10;
        public int Columns => _columns;
        private int _rows = 18;
        public int Rows => _rows;

        private BlockColor[,] _grid;

        private static readonly ProfilerMarker createGridMarker = new ProfilerMarker("ConnectAcross.Grid.CreateGrid");

        public BlockColor this[int column, int row]
        {
            get => _grid[column, row];
            set => _grid[column, row] = value;
        }

        public void CreateGrid(int columnCount, int rowCount)
        {
            using (createGridMarker.Auto())
            {
                _columns = columnCount;
                _rows = rowCount;

                _grid = new BlockColor[_columns, _rows];
                for (int i = 0; i < _columns; i++)
                for (int j = 0; j < _rows; j++)
                    _grid[i, j] = BlockColor.Empty;
            }
        }
        
        
        public bool IsRowFull(int y)
        {
            for (int x = 0; x < _grid.GetLength(0); x++)
                if (_grid[x, y] == BlockColor.Empty)
                    return false;
            
            return true;
        }
    }

    
}