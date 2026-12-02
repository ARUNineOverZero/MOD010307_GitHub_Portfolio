using UnityEngine;

namespace MobileGameProject.Minotaur
{
    public class MazeGridView : MonoBehaviour
    {
        [Header("Scene Reference")] [SerializeField]
        private Camera _camera;

        [SerializeField] private Transform _blockRoot;

        [Header("Prefab Reference")] [SerializeField]
        private Sprite _sprite;

        [Header("Settings")] [SerializeField] private int _rows = 10;
        private int _columns = -1;
        [SerializeField] private int _sortingOrder = 1;

        [SerializeField] private float _minMargin = 0.4f;
        [SerializeField] private float _cellGap = 0.03f;

        [Header("Colours")] [SerializeField] private Color _emptyColor = new Color(0f, 0f, 0f, 0f);
        [SerializeField] private Color _red = Color.red;
        [SerializeField] private Color _green = Color.green;
        [SerializeField] private Color _blue = Color.blue;
        [SerializeField] private Color _yellow = Color.yellow;
        [SerializeField] private Color _purple = new Color(0.6f, 0.2f, 0.8f);

        private MazeGrid _mazeGrid;
        private float _cellSize;
        private Vector2 _pivot;
        private SpriteRenderer[,] _renderers;

        public GridBlock gridBlock;

        private void Awake()
        {
            _columns = Mathf.FloorToInt(_rows * _camera.aspect);
            _mazeGrid = new MazeGrid();
            _mazeGrid.CreateGrid(_columns, _rows);

            ClearGrid();
            CalculateRenderLayout();
            CreateCellSprites();
        }

        private int _blockCounter = 0;

        private void Update()
        {
            if (gridBlock == null)
            {
                gridBlock = new GridBlock(new bool[,]
                    {
                        {false, true, false},
                        {true, true, true},
                        {false, false, false},
                    },
                    MazeBlockColor.Red);

                gridBlock.x = _columns / 2 - gridBlock.Columns / 2;
                gridBlock.y = _rows + gridBlock.Rows / 2;

                gridBlock.orientation = (Orientation) (_blockCounter % 4);
                gridBlock.orientation = (Orientation) (_blockCounter % 4);
                _blockCounter++;
            }
            
            RefreshCellColor();

            gridBlock.x++;
            gridBlock.ClampX(_columns);

            gridBlock.y--;
            if (gridBlock.y < 0 - gridBlock.Rows / 2)
                gridBlock = null;
        }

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
            if (gridBlock != null)
            {
                int localX = x - gridBlock.x;
                int localY = y - gridBlock.y;

                if (localX >= 0 && localX < gridBlock.Columns &&
                    localY >= 0 && localY < gridBlock.Rows)
                {
                    MazeBlockColor pieceColor = gridBlock[localX, localY];
                    if (pieceColor != MazeBlockColor.Empty)
                        return ColorFromEnum(pieceColor);
                }
            }

            return ColorFromEnum(_mazeGrid[x, y]);
        }

        private Color ColorFromEnum(MazeBlockColor color)
        {
            switch (color)
            {
                case MazeBlockColor.Red:    return _red;
                case MazeBlockColor.Green:  return _green;
                case MazeBlockColor.Blue:   return _blue;
                case MazeBlockColor.Yellow: return _yellow;
                case MazeBlockColor.Purple: return _purple;
                default:                    return _emptyColor;
            }
        }

        private void ClearGrid()
        {
            for (int i = _blockRoot.childCount - 1; i >= 0; i--)
                Destroy(_blockRoot.GetChild(i).gameObject);
        }
    }
}