using System.Collections.Generic;
using Unity.Profiling;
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

        public AFallingBlock fallingBlock;

        private readonly List<(int x, int y)> _destroyBuffer = new List<(int x, int y)>(16);
        private readonly List<(int x, int y)> _groupBuffer = new List<(int x, int y)>(64);
        private bool[,] _visited;

        private static readonly ProfilerMarker awakeMarker = new ProfilerMarker("ConnectAcross.GridView.Awake");
        private static readonly ProfilerMarker createCellSpritesMarker = new ProfilerMarker("ConnectAcross.GridView.CreateCellSprites");
        private static readonly ProfilerMarker refreshCellColorMarker = new ProfilerMarker("ConnectAcross.GridView.RefreshCellColor");
        private static readonly ProfilerMarker hasBlockBelowMarker = new ProfilerMarker("ConnectAcross.GridView.HasBlockBelow");
        private static readonly ProfilerMarker getClosestValidXMarker = new ProfilerMarker("ConnectAcross.GridView.GetClosestValidX");
        private static readonly ProfilerMarker canRotateMarker = new ProfilerMarker("ConnectAcross.GridView.CanRotate");
        private static readonly ProfilerMarker printBlockMarker = new ProfilerMarker("ConnectAcross.GridView.PrintBlock");
        private static readonly ProfilerMarker destroyBlocksBelowMarker = new ProfilerMarker("ConnectAcross.GridView.DestroyBlocksBelow");
        private static readonly ProfilerMarker floodFillClearMarker = new ProfilerMarker("ConnectAcross.GridView.FloodFillClear");
        private static readonly ProfilerMarker applyGroupGravityMarker = new ProfilerMarker("ConnectAcross.GridView.ApplyGroupGravity");
        private static readonly ProfilerMarker getMaxDropDistanceMarker = new ProfilerMarker("ConnectAcross.GridView.GetMaxDropDistance");
        private static readonly ProfilerMarker clearFullLinesMarker = new ProfilerMarker("ConnectAcross.GridView.ClearFullLines");

        private void Awake()
        {
            using (awakeMarker.Auto())
            {
                _columns = Mathf.FloorToInt(_rows * _camera.aspect);
                _grid = new Grid();
                _grid.CreateGrid(_columns, _rows);

                _visited = new bool[_columns, _rows];

                ClearGrid();
                CalculateRenderLayout();
                CreateCellSprites();
            }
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
            using (createCellSpritesMarker.Auto())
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
        }

        private void RefreshCellColor()
        {
            using (refreshCellColorMarker.Auto())
            {
                for (int x = 0; x < _columns; x++)
                for (int y = 0; y < _rows; y++)
                    _renderers[x, y].color = CellToColor(x, y);
            }
        }

        private Color CellToColor(int x, int y)
        {
            if (fallingBlock != null)
            {
                int localX = x - fallingBlock.x;
                int localY = y - fallingBlock.y;

                if (localX >= 0 && localX < fallingBlock.Columns &&
                    localY >= 0 && localY < fallingBlock.Rows)
                {
                    BlockColor pieceColor = fallingBlock[localX, localY];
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
                case BlockColor.Red: return _red;
                case BlockColor.Green: return _green;
                case BlockColor.Blue: return _blue;
                case BlockColor.Yellow: return _yellow;
                case BlockColor.Purple: return _purple;
                default: return _emptyColor;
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
            using (hasBlockBelowMarker.Auto())
            {
                if (fallingBlock == null)
                    return false;

                for (int x = 0; x < fallingBlock.Columns; x++)
                {
                    for (int y = 0; y < fallingBlock.Rows; y++)
                    {
                        if (fallingBlock[x, y] == BlockColor.Empty)
                            continue;

                        int gridX = fallingBlock.x + x;
                        int gridY = fallingBlock.y + y - 1;

                        if (gridY >= _grid.Rows)
                            continue;

                        if (gridY < 0 || gridX < 0 || gridX >= _grid.Columns || _grid[gridX, gridY] != BlockColor.Empty)
                            return true;
                    }
                }

                return false;
            }
        }

        public int GetClosestValidX(int desiredX)
        {
            using (getClosestValidXMarker.Auto())
            {
                int currentX = fallingBlock.x;
                if (desiredX == currentX)
                    return currentX;

                int step = desiredX > currentX ? 1 : -1;
                int bestX = currentX;

                for (int x = currentX + step; x != desiredX + step; x += step)
                {
                    if (!CanBePlacedAt(x, fallingBlock.y))
                        break;

                    bestX = x;
                }

                return bestX;
            }
        }

        private bool CanBePlacedAt(int testX, int testY)
        {
            int originalX = fallingBlock.x;
            int originalY = fallingBlock.y;
            fallingBlock.x = testX;
            fallingBlock.y = testY;

            bool canPlace = true;

            for (int x = 0; x < fallingBlock.Columns; x++)
            {
                for (int y = 0; y < fallingBlock.Rows; y++)
                {
                    BlockColor color = fallingBlock[x, y];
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

            fallingBlock.x = originalX;
            fallingBlock.y = originalY;
            return canPlace;
        }

        public bool CanRotate(bool clockwise)
        {
            using (canRotateMarker.Auto())
            {
                Orientation original = fallingBlock.Orientation;
                int dir = clockwise ? 1 : -1;
                fallingBlock.SetOrientation((Orientation)(((int)original + dir + 4) % 4));

                bool canRotate = CanBePlacedAt(fallingBlock.x, fallingBlock.y);

                fallingBlock.SetOrientation(original);
                return canRotate;
            }
        }

        public void PrintBlock()
        {
            using (printBlockMarker.Auto())
            {
                for (int localX = 0; localX < fallingBlock.Columns; localX++)
                {
                    for (int localY = 0; localY < fallingBlock.Rows; localY++)
                    {
                        BlockColor color = fallingBlock[localX, localY];
                        if (color == BlockColor.Empty)
                            continue;

                        int gridX = fallingBlock.x + localX;
                        int gridY = fallingBlock.y + localY;

                        if (gridY >= 0 && gridY < _grid.Rows &&
                            gridX >= 0 && gridX < _grid.Columns)
                        {
                            _grid[gridX, gridY] = color;
                        }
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
            Debug.Log($"!!! DestroyBlocksBelow ran on frame {Time.frameCount}");
            using (destroyBlocksBelowMarker.Auto())
            {
                if (fallingBlock == null)
                    return;

                _destroyBuffer.Clear();

                for (int x = 0; x < fallingBlock.Columns; x++)
                {
                    for (int y = 0; y < fallingBlock.Rows; y++)
                    {
                        if (fallingBlock[x, y] == BlockColor.Empty)
                            continue;

                        int gridX = fallingBlock.x + x;
                        int gridY = fallingBlock.y + y - 1;

                        if (gridY < 0 || gridY >= _grid.Rows || gridX < 0 || gridX >= _grid.Columns)
                            continue;

                        if (_grid[gridX, gridY] != BlockColor.Empty)
                            _destroyBuffer.Add((gridX, gridY));
                    }
                }

                using (floodFillClearMarker.Auto())
                {
                    for (int i = 0; i < _destroyBuffer.Count; i++)
                    {
                        var (x, y) = _destroyBuffer[i];
                        if (_grid[x, y] == BlockColor.Empty)
                            continue;

                        FloodFillClear(x, y, _grid[x, y]);
                    }
                }

                ApplyGroupGravity();
            }
        }

        private void FloodFillClear(int x, int y, BlockColor color)
        {
            if (x < 0 || x >= _grid.Columns || y < 0 || y >= _grid.Rows || _grid[x, y] != color)
                return;

            _grid[x, y] = BlockColor.Empty;
            FloodFillClear(x + 1, y, color);
            FloodFillClear(x - 1, y, color);
            FloodFillClear(x, y + 1, color);
            FloodFillClear(x, y - 1, color);
        }

        private void ApplyGroupGravity()
        {
            using (applyGroupGravityMarker.Auto())
            {
                bool moved;
                do
                {
                    moved = false;
                    for (int y = 0; y < _grid.Rows; y++)
                        for (int x = 0; x < _grid.Columns; x++)
                            _visited[x, y] = false;

                    for (int y = 0; y < _grid.Rows; y++)
                    {
                        for (int x = 0; x < _grid.Columns; x++)
                        {
                            if (_visited[x, y] || _grid[x, y] == BlockColor.Empty)
                                continue;

                            _groupBuffer.Clear();
                            CollectGroup(x, y, _grid[x, y], _groupBuffer, _visited);

                            int drop = GetMaxDropDistance(_groupBuffer);
                            if (drop > 0)
                            {
                                MoveGroupDown(_groupBuffer, drop);
                                moved = true;
                            }
                        }
                    }
                } while (moved);
            }
        }

        private void CollectGroup(int x, int y, BlockColor color,
            List<(int x, int y)> group, bool[,] visited)
        {
            if (x < 0 || x >= _grid.Columns || y < 0 || y >= _grid.Rows || visited[x, y] || _grid[x, y] != color)
                return;

            visited[x, y] = true;
            group.Add((x, y));

            CollectGroup(x + 1, y, color, group, visited);
            CollectGroup(x - 1, y, color, group, visited);
            CollectGroup(x, y + 1, color, group, visited);
            CollectGroup(x, y - 1, color, group, visited);
        }

        private int GetMaxDropDistance(List<(int x, int y)> group)
        {
            using (getMaxDropDistanceMarker.Auto())
            {
                if (group.Count == 0) return 0;

                int maxDrop = int.MaxValue;

                for (int i = 0; i < group.Count; i++)
                {
                    int col = group[i].x;
                    int lowestY = group[i].y;

                    for (int j = 0; j < group.Count; j++)
                        if (group[j].x == col && group[j].y < lowestY)
                            lowestY = group[j].y;
                    

                    int drop = 0;
                    for (int checkY = lowestY - 1; checkY >= 0; checkY--)
                    {
                        bool isOwn = false;
                        for (int j = 0; j < group.Count; j++)
                        {
                            if (group[j].x == col && group[j].y == checkY)
                            {
                                isOwn = true;
                                break;
                            }
                        }
                        if (isOwn) continue;

                        if (_grid[col, checkY] != BlockColor.Empty)
                            break;

                        drop++;
                    }

                    if (drop < maxDrop)
                        maxDrop = drop;
                }

                return maxDrop == int.MaxValue ? 0 : maxDrop;
            }
        }

        private void MoveGroupDown(List<(int x, int y)> group, int drop)
        {
            if (drop <= 0 || group.Count == 0) return;

            BlockColor color = _grid[group[0].x, group[0].y];

            for (int i = 0; i < group.Count; i++)
                _grid[group[i].x, group[i].y] = BlockColor.Empty;

            for (int i = 0; i < group.Count; i++)
                _grid[group[i].x, group[i].y - drop] = color;
        }

        public int ClearFullLines()
        {
            using (clearFullLinesMarker.Auto())
            {
                int theReturn = 0;
                for (int y = 0; y < _rows; y++)
                {
                    if (!_grid.IsRowFull(y))
                        continue;

                    for (int downY = y; downY < _rows - 1; downY++)
                    for (int x = 0; x < _columns; x++)
                        _grid[x, downY] = _grid[x, downY + 1];

                    for (int x = 0; x < _columns; x++)
                        _grid[x, _rows - 1] = BlockColor.Empty;

                    theReturn++;
                    y--;
                }

                return theReturn;
            }
        }
    }
}