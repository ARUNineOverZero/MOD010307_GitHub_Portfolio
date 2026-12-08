using Unity.Profiling;
using UnityEngine;

namespace MobileGameProject.ConnectAcross
{
    public enum Orientation
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3
    }

    public abstract class AFallingBlock
    {
        protected bool[,] _shape;
        public abstract BlockColor Color { get; }

        public int x;
        public int y;

        protected Orientation _orientation = Orientation.North;
        public Orientation Orientation => _orientation;
        
        public virtual BlockColor this[int column, int row]
        {
            get
            {
                if (!TryGetLocal(column, row, out int x, out int y))
                    return BlockColor.Empty;

                return _shape[x, y] ? Color : BlockColor.Empty;
            }
        }

        public int Columns => _shape.GetLength(0);
        public int Rows => _shape.GetLength(1);

        public int GetLeftSolidOffset()
        {
            for (int col = 0; col < Columns; col++)
            for (int row = 0; row < Rows; row++)
                if (this[col, row] != BlockColor.Empty)
                    return col;

            return 0;
        }

        public int GetRightSolidOffset()
        {
            for (int col = Columns - 1; col >= 0; col--)
            for (int row = 0; row < Rows; row++)
                if (this[col, row] != BlockColor.Empty)
                    return Columns - 1 - col;

            return 0;
        }

        private static readonly ProfilerMarker clampXMarker = new ProfilerMarker("ConnectAcross.Block.ClampX");

        public void ClampX(int gridColumns)
        {
            using (clampXMarker.Auto())
            {
                int leftPad = GetLeftSolidOffset();
                int rightPad = GetRightSolidOffset();

                int minX = -leftPad;
                int maxX = gridColumns - Columns + rightPad;

                x = Mathf.Clamp(x, minX, maxX);
            }
        }
        
        public virtual void RotateClockwise() => _orientation = (Orientation) (((int) _orientation + 1) % 4);
        public virtual void RotateCounterClockwise() => _orientation = (Orientation) (((int) _orientation + 3) % 4);

        protected bool TryGetLocal(int column, int row, out int x, out int y)
        {
            x = 0;
            y = 0;

            int columns = _shape.GetLength(0);
            int rows = _shape.GetLength(1);

            switch (_orientation)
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
        
        public virtual void SetOrientation (Orientation orientation) => _orientation = orientation;
        
    }

    public class FallingBlock : AFallingBlock
    {
        private BlockColor _color;

        public override BlockColor Color => _color;

        public FallingBlock(bool[,] shape, BlockColor color)
        {
            _shape = shape;
            _color = color;
        }

        public void SetColor(BlockColor color) => _color = color;
    }

    public class DestructionBlock : AFallingBlock
    {
        public override BlockColor Color => (BlockColor)Random.Range(1, 6);

        public DestructionBlock(bool[,] shape) => _shape = shape;
        
        public override void RotateClockwise()
        {
            base.RotateClockwise();
            if (Orientation == Orientation.North)
                _orientation = Orientation.East;
        }

        public override void RotateCounterClockwise()
        {
            base.RotateCounterClockwise();
            if (Orientation == Orientation.North)
                _orientation = Orientation.West;
        }

        public override void SetOrientation(Orientation orientation)
        {
            base.SetOrientation(orientation);
            if (Orientation == Orientation.North)
                _orientation = Orientation.East;
        }
    }
}