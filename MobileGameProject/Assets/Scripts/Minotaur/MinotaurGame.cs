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
            
            SetBlock();
        }

        public void Update()
        {
            UpdateXMovement();
            UpdateYMovement();
        }

        private void UpdateXMovement()
        {
            Vector3 screenPos = _inputHandler.Position;
            screenPos.z = Mathf.Abs(_mainCamera.transform.position.z);
            Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(screenPos);

            int desiredColumn = _mazeGridView.GetColumnFromWorldX(worldPosition.x);
            int desiredX = desiredColumn - _activeBlock.Columns / 2;
            
            _activeBlock.x = _mazeGridView.GetClosestValidX(desiredX);
        }

        private void UpdateYMovement()
        {
            _currentDrop += Time.deltaTime * _speed;

            if (_currentDrop > 1)
            {
                if (_mazeGridView.HasBlockBelow())
                {
                    _mazeGridView.PrintBlock();
                    SetBlock();
                }
                else
                {
                    _activeBlock.y--;
                    _currentDrop--;
                }

            }
        }

        private void SetBlock()
        {
            _activeBlock = _blocks[Random.Range(0, _blocks.Length)];
            _activeBlock.color = (MazeBlockColor) Random.Range(1, 6);
            _activeBlock.y = _mazeGridView.Rows + Mathf.FloorToInt(_activeBlock.Rows / 2f);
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