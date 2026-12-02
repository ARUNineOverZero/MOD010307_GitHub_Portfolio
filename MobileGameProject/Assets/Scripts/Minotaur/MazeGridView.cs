using UnityEngine;

namespace MobileGameProject.Minotaur
{
    public class MazeGridView : MonoBehaviour
    {
        [Header("Scene Reference")] 
        [SerializeField] private Camera _camera;
        [SerializeField] private Transform _blockRoot;
        
        [Header("Prefab Reference")] 
        [SerializeField] private Sprite _sprite;

        [Header("Settings")] 
        [SerializeField] private int _rows = 10;
        private int _columns = -1;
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
            _columns = Mathf.FloorToInt(_rows * _camera.aspect);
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

            worldHeight -= _minBuffer * 2;
            worldWidth -= _minBuffer * 2;
            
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
                    sr.color = _blue;
                    
                    _renderers[x,y] = sr;
                }
            }
        }
        
        private void ClearGrid()
        {
            for (int i = _blockRoot.childCount - 1; i >= 0; i--)
                Destroy(_blockRoot.GetChild(i).gameObject);
        }
    }
}