using UnityEngine;

namespace MobileGameProject.Minotaur
{
    public class MazeGridView : MonoBehaviour
    {
        [Header("Scene Reference")] 
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _blockRoot;

        [Header("Settings")] 
        private int _rows = -1;
        [SerializeField] private int _columns = 10;
        [SerializeField] private int _sortingOrder = 1;
        
        [SerializeField] private float _minBuffer = 0.4f;
        [SerializeField] private float _cellGap = 0.03f;
        
        [Header("Colours")]
        [SerializeField] private Color _emptyColor = new Color(0f,0f,0f,0f);
        [SerializeField] private Color _red = Color.red;
        [SerializeField] private Color _green = Color.green;
        [SerializeField] private Color _blue = Color.blue;
        [SerializeField] private Color _yellow = Color.yellow;
        [SerializeField] private Color _purple = new Color(0.6f, 0.2f, 0.8f);

        private MazeGrid _mazeGrid;
        private float _cellSize;
        private Vector2 _pivot;
        private SpriteRenderer[,] _renderers;

        private void Awake()
        {
            _rows = Mathf.FloorToInt(_columns * _camera.aspect);
            _mazeGrid = new MazeGrid();
            _mazeGrid.CreateGrid(_columns, _rows);

            ClearGrid();
            CalculateRenderLayout();
            CreateCellSprites();
        }

        private void CalculateRenderLayout()
        {
            float worldHeight = _camera.orthographicSize * 2f;
            float worldWidth = worldHeight * _camera.aspect;

            worldHeight -= _minBuffer;
            worldWidth -= _minBuffer;
            
            _cellSize = Mathf.Min(worldWidth / _rows, worldHeight / _columns);
            
            float gridWidth = _cellSize * _mazeGrid.Columns;
            float gridHeight = _cellSize * _mazeGrid.Rows;

            float startX = _camera.transform.position.x - gridWidth * 0.5f;
            float startY = _camera.transform.position.y - gridHeight * 0.5f;

            _pivot = new Vector2(startX, startY);
            _blockRoot.position = _pivot;
        }

        private void CreateCellSprites()
        {
            int cols = _mazeGrid.Columns;
            int rows = _mazeGrid.Rows;

            _renderers = new SpriteRenderer[cols, rows];
            float visualSize = _cellSize - _cellGap;

            for (int x = 0; x < cols; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    GameObject cellObj = new GameObject($"Cell_{x}_{y}");
                    cellObj.transform.SetParent(_blockRoot, false);
                    cellObj.transform.localPosition = new Vector3((x + 0.5f) * _cellSize, (y + 0.5f) * _cellSize, 0f);
                    cellObj.transform.localScale = Vector3.one * visualSize;

                    SpriteRenderer sr = cellObj.AddComponent<SpriteRenderer>();
                    sr.sortingOrder = _sortingOrder;

                    sr.color = _blue;
                    

                    _renderers[x, y] = sr;
                }
            }
        }
        
        private void ClearGrid()
        {
            for (int i = _blockRoot.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);
        }

    }
}