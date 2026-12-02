using System;
using MobileGameProject.DragRacer;
using MobileGameProject.Framework;
using UnityEngine;
using Random = UnityEngine.Random;

namespace MobileGameProject.Minotaur
{
    public class MinotaurGame : AMicrogameBehaviour
    {
        [Header("Scene References")] [SerializeField]
        private MazeGridView _mazeGridView;

        [SerializeField] private PlayerInputHandler _inputHandler;

        [Header("Settings")] [SerializeField] private float _speed = 1;

        private GridBlock[] _blocks;
        private GridBlock _activeBlock;

        private float _currentDrop;

        public override void Awake()
        {
            base.Awake();
            _blocks = new[]
            {
                new GridBlock(new bool[,]
                    {
                        {false, true, false},
                        {true, true, true},
                        {false, false, false},
                    },
                    MazeBlockColor.Red),
                new GridBlock(new bool[,]
                    {
                        {false, true, false},
                        {true, true, true},
                        {false, true, false},
                    },
                    MazeBlockColor.Red),
                new GridBlock(new bool[,]
                    {
                        {true, true},
                        {true, true}
                    },
                    MazeBlockColor.Red),
                new GridBlock(new bool[,]
                    {
                        {false, false, false, false},
                        {true, false, false, false},
                        {true, true, true, true},
                        {false, false, false, false},
                    },
                    MazeBlockColor.Red),
            };
        }

        public void Update()
        {
            if (_activeBlock == null)
                SetBlock();

            UpdateXMovement();

            UpdateYMovement();
            if (_activeBlock.y < 0 - _mazeGridView.Rows / 2)
                _activeBlock = _mazeGridView.gridBlock = null;
        }

        private void UpdateXMovement()
        {
            Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(_inputHandler.Position);
            int x = _mazeGridView.GetColumnFromWorldX(worldPosition.x);

            _activeBlock.x = x - _activeBlock.Columns / 2;
            _activeBlock.ClampX(_mazeGridView.Columns);
        }

        private void UpdateYMovement()
        {
            _currentDrop += Time.deltaTime * _speed;

            if (_currentDrop > 1)
            {
                _activeBlock.y--;
                _currentDrop--;
            }
        }

        private void SetBlock()
        {
            _activeBlock = _blocks[Random.Range(0, _blocks.Length)];
            _activeBlock.color = (MazeBlockColor) Random.Range(1, 6);
            _activeBlock.y = _mazeGridView.Rows + Mathf.CeilToInt(_activeBlock.Rows / 2f);
            _activeBlock.orientation = (Orientation)Random.Range(0, 4);
            _mazeGridView.gridBlock = _activeBlock;
        }


        public override void EndGame()
        {
            if (true)
                Win();
            else
                Lose();
        }
    }
}