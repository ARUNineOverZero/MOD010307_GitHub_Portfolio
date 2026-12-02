using UnityEngine;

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
        }
        
        
        public bool IsRowFull(int y)
        {
            for (int x = 0; x < _grid.GetLength(0); x++)
                if (_grid[x, y] == MazeBlockColor.Empty)
                    return false;
            
            return true;
        }
    }

    public enum Orientation
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3 
    }

    public class GridBlock
    {
        private bool[,] _shape;
        public MazeBlockColor color;

        public int x;
        public int y;
        public Orientation orientation = Orientation.North;

        public int Columns => _shape.GetLength(0);
        public int Rows => _shape.GetLength(1);

        public GridBlock(bool[,] shape, MazeBlockColor color)
        {
            _shape = shape;
            this.color = color;
        }

        public MazeBlockColor this[int column, int row]
        {
            get
            {
                if (!TryGetLocal(column, row, out int x, out int y))
                    return MazeBlockColor.Empty;

                return _shape[x, y] ? color : MazeBlockColor.Empty;
            }
        }

        private bool TryGetLocal(int column, int row, out int x, out int y)
        {
            x = 0;
            y = 0;

            int columns = _shape.GetLength(0);
            int rows = _shape.GetLength(1);

            switch (orientation)
            {
                case Orientation.North:
                    x = column;
                    y = row;
                    break;
                case Orientation.East:
                    x = row;
                    y = columns - 1 - column;
                    break;
                case Orientation.South:
                    x = columns - 1 - column;
                    y = rows - 1 - row;
                    break;
                case Orientation.West:
                    x = rows - 1 - row;
                    y = column;
                    break;
                default:
                    return false;
            }

            return x >= 0 && x < columns && y >= 0 && y < rows;
        }
        
        public int GetLeftSolidOffset()
        {
            for (int col = 0; col < Columns; col++)
            for (int row = 0; row < Rows; row++)
                if (this[col, row] != MazeBlockColor.Empty)
                    return col;
            
            return 0;
        }

        public int GetRightSolidOffset()
        {
            for (int col = Columns - 1; col >= 0; col--)
            for (int row = 0; row < Rows; row++)
                if (this[col, row] != MazeBlockColor.Empty)
                    return Columns - 1 - col;
            
            return 0;
        }
        
        public void ClampX(int gridColumns)
        {
            int leftPad  = GetLeftSolidOffset();
            int rightPad = GetRightSolidOffset();

            int minX = -leftPad;
            int maxX = gridColumns - Columns + rightPad;

            x = Mathf.Clamp(x, minX, maxX);
        }
        

        public void RotateClockwise() => orientation = (Orientation) (((int) orientation + 1) % 4);
        public void RotateCounterClockwise() => orientation = (Orientation) (((int) orientation + 3) % 4);
    }
}