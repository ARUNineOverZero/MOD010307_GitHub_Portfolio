using UnityEngine;

namespace MobileGameProject.ConnectAcross
{
    public class GridView : MonoBehaviour
    {
        [Header("Scene Reference")] [SerializeField]
        private Camera _camera;

        [SerializeField] private Transform _blockRoot;

        [Header("Prefab Reference")] [SerializeField]
        private Sprite _sprite;

        [Header("Settings")] [SerializeField] private int _rows = 10;
        private int _columns = -1;

        public int Columns => _columns;
        public int Rows => _rows;
        [SerializeField] private int _sortingOrder = 1;

        [SerializeField] private float _minMargin = 0.4f;
        [SerializeField] private float _cellGap = 0.03f;

        [Header("Colours")] [SerializeField] private Color _emptyColor = new Color(0f, 0f, 0f, 0f);
        [SerializeField] private Color _red = Color.red;
        [SerializeField] private Color _green = Color.green;
        [SerializeField] private Color _blue = Color.blue;
        [SerializeField] private Color _yellow = Color.yellow;
        [SerializeField] private Color _purple = new Color(0.6f, 0.2f, 0.8f);

        private Grid _grid;
        private float _cellSize;
        private Vector2 _pivot;
        private SpriteRenderer[,] _renderers;

        public AFallingBlock FallingBlock;

        private void Awake()
        {
            _columns = Mathf.FloorToInt(_rows * _camera.aspect);
            _grid = new Grid();
            _grid.CreateGrid(_columns, _rows);

            ClearGrid();
            CalculateRenderLayout();
            CreateCellSprites();
        }

        private void Update() => RefreshCellColor();

        private void CalculateRenderLayout()
        {
            float worldHeight = _camera.orthographicSize * 2f;
            float worldWidth = worldHeight * _camera.aspect;

            worldHeight -= _minMargin * 2;
            worldWidth -= _minMargin * 2;

            _cellSize = Mathf.Min(worldWidth / _columns, worldHeight / _rows);

            float gridWidth = _cellSize * _columns;
            float gridHeight = _cellSize * _rows;

            float startX = _camera.transform.position.x - gridWidth * 0.5f;
            float startY = _camera.transform.position.y - gridHeight * 0.5f;

            _pivot = new Vector2(startX, startY);
            _blockRoot.position = _pivot;
        }

        private void CreateCellSprites()
        {
            _renderers = new SpriteRenderer[_columns, _rows];
            float visualSize = _cellSize - _cellGap;

            for (int x = 0; x < _columns; x++)
            {
                for (int y = 0; y < _rows; y++)
                {
                    GameObject cellObj = new GameObject($"Cell_{x}_{y}");
                    cellObj.transform.SetParent(_blockRoot, false);
                    cellObj.transform.localPosition = new Vector3((x + 0.5f) * _cellSize, (y + 0.5f) * _cellSize, 0f);
                    cellObj.transform.localScale = Vector3.one * visualSize;

                    SpriteRenderer sr = cellObj.AddComponent<SpriteRenderer>();
                    sr.sortingOrder = _sortingOrder;
                    sr.sprite = _sprite;

                    _renderers[x, y] = sr;
                }
            }
        }

        private void RefreshCellColor()
        {
            for (int x = 0; x < _columns; x++)
                for (int y = 0; y < _rows; y++)
                    _renderers[x, y].color = CellToColor(x, y);
        }

        private Color CellToColor(int x, int y)
        {
            if (FallingBlock != null)
            {
                int localX = x - FallingBlock.x;
                int localY = y - FallingBlock.y;

                if (localX >= 0 && localX < FallingBlock.Columns &&
                    localY >= 0 && localY < FallingBlock.Rows)
                {
                    BlockColor pieceColor = FallingBlock[localX, localY];
                    if (pieceColor != BlockColor.Empty)
                        return ColorFromEnum(pieceColor);
                }
            }

            return ColorFromEnum(_grid[x, y]);
        }

        private Color ColorFromEnum(BlockColor color)
        {
            switch (color)
            {
                case BlockColor.Red:    return _red;
                case BlockColor.Green:  return _green;
                case BlockColor.Blue:   return _blue;
                case BlockColor.Yellow: return _yellow;
                case BlockColor.Purple: return _purple;
                default:                    return _emptyColor;
            }
        }

        private void ClearGrid()
        {
            for (int i = _blockRoot.childCount - 1; i >= 0; i--)
                Destroy(_blockRoot.GetChild(i).gameObject);
        }

        public int GetColumnFromWorldX(float worldPositionX)
        {
            var localX = worldPositionX - _pivot.x;
            int column = Mathf.RoundToInt(localX / _cellSize);
            return column;
        }
        
        public bool HasBlockBelow()
        {
            if (FallingBlock == null)
                return false;

            for (int x = 0; x < FallingBlock.Columns; x++)
            {
                for (int y = 0; y < FallingBlock.Rows; y++)
                {
                    if (FallingBlock[x, y] == BlockColor.Empty)
                        continue;

                    int gridX = FallingBlock.x + x;
                    int gridY = FallingBlock.y + y - 1;

                    if (gridY >= _grid.Rows)
                        continue;
                    
                    if (gridY < 0 || gridX < 0 || gridX >= _grid.Columns || _grid[gridX, gridY] != BlockColor.Empty)
                        return true;
                }
            }

            return false;
        }
        
        public int GetClosestValidX(int desiredX)
        {
            int currentX = FallingBlock.x;
            if (desiredX == currentX)
                return currentX;

            int step = desiredX > currentX ? 1 : -1;
            int bestX = currentX;

            for (int x = currentX + step; x != desiredX + step; x += step)
            {
                if (!CanBePlacedAt(x, FallingBlock.y))
                    break;

                bestX = x;
            }

            return bestX;
        }
        
        private bool CanBePlacedAt(int testX, int testY)
        {
            int originalX = FallingBlock.x;
            int originalY = FallingBlock.y;
            FallingBlock.x = testX;
            FallingBlock.y = testY;

            bool canPlace = true;

            for (int x = 0; x < FallingBlock.Columns; x++)
            {
                for (int y = 0; y < FallingBlock.Rows; y++)
                {
                    BlockColor color = FallingBlock[x, y];
                    if (color == BlockColor.Empty)
                        continue;

                    int gridX = testX + x;
                    int gridY = testY + y;
                    
                    if (gridY >= _grid.Rows)
                        continue;
                    
                    if (gridY < 0 || gridX < 0 || gridX >= _grid.Columns || _grid[gridX, gridY] != BlockColor.Empty)
                    {
                        canPlace = false;
                        break;
                    }
                }

                if (!canPlace)
                    break;
            }

            FallingBlock.x = originalX;
            FallingBlock.y = originalY;
            return canPlace;
        }
        
        public bool CanRotate(bool clockwise)
        {
            Orientation original = FallingBlock.Orientation;
            int dir = clockwise ? 1 : -1;
            FallingBlock.SetOrientation((Orientation)(((int)original + dir + 4) % 4));

            bool canRotate = CanBePlacedAt(FallingBlock.x, FallingBlock.y);

            FallingBlock.SetOrientation(original);
            return canRotate;
        }

        public void PrintBlock()
        {
            for (int localX = 0; localX < FallingBlock.Columns; localX++)
            {
                for (int localY = 0; localY < FallingBlock.Rows; localY++)
                {
                    BlockColor color = FallingBlock[localX, localY];
                    if (color == BlockColor.Empty)
                        continue;

                    int gridX = FallingBlock.x + localX;
                    int gridY = FallingBlock.y + localY;

                    if (gridY >= 0 && gridY < _grid.Rows &&
                        gridX >= 0 && gridX < _grid.Columns)
                    {
                        _grid[gridX, gridY] = color;
                    }
                }
            }
        }

        public bool HasAFullLine()
        {
            for (int y = 0; y < _rows; y++)
                if (_grid.IsRowFull(y))
                    return true;

            return false;
        }

        public void DestroyBlocksBelow()
        {
            if (FallingBlock == null)
                return;

            for (int x = 0; x < FallingBlock.Columns; x++)
            {
                for (int y = 0; y < FallingBlock.Rows; y++)
                {
                    if (FallingBlock[x, y] == BlockColor.Empty)
                        continue;

                    int gridX = FallingBlock.x + x;
                    int gridY = FallingBlock.y + y - 1;

                    if (gridY < 0 || gridY >= _grid.Rows ||
                        gridX < 0 || gridX >= _grid.Columns)
                        continue;
                    
                    if (_grid[gridX, gridY] != BlockColor.Empty)
                        _grid[gridX, gridY] = BlockColor.Empty;
                }
            }
        }
    }
}