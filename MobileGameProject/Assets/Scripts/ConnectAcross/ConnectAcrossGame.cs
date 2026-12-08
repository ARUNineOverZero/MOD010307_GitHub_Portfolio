using System;
using MobileGameProject.DragRacer;
using MobileGameProject.Framework;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using Random = UnityEngine.Random;

namespace MobileGameProject.ConnectAcross
{
    public class ConnectAcrossGame : AMicrogameBehaviour
    {
        [Header("Scene References")] 
        [SerializeField] private GridView _gridView;
        [SerializeField] private TextMeshProUGUI _score;

        [SerializeField] private PlayerInputHandler _inputHandler;

        [Header("Settings")] [SerializeField] private float _speed = 1;
        [SerializeField] private float _maxSpeed = 20;
        [SerializeField] private float _additionalSpeed = .05f;
        [SerializeField] private float _chanceForDestructiveBlock = .25f;
        [SerializeField] private int _linesToWin = 5;
        public int LinesToWin => _linesToWin;

        private FallingBlock[][] _blocks;
        private DestructionBlock[] _destructionBlocks;
        private AFallingBlock _activeBlock;

        private int _destructionBlocksInARow;
        private int _linesCleared = 0;
        public int LinesCleared => _linesCleared;

        private float _currentDrop;

        private static readonly ProfilerMarker awakeMarker = new ProfilerMarker("ConnectAcross.ConnectAcrossGame.Awake");
        private static readonly ProfilerMarker updateXMovementMarker = new ProfilerMarker("ConnectAcross.ConnectAcrossGame.UpdateXMovement");
        private static readonly ProfilerMarker updateYMovementMarker = new ProfilerMarker("ConnectAcross.ConnectAcrossGame.UpdateYMovement");

        public override void Awake()
        {
            using (awakeMarker.Auto())
            {
                base.Awake();
                _blocks = new FallingBlock[][]
                {
                    new FallingBlock[]
                    {
                        new FallingBlock(new bool[,]
                        {
                            { false, true,  false },
                            { true,  true,  true  },
                            { false, false, false },
                        }, BlockColor.Red)
                    },
                    new FallingBlock[]
                    {
                        new FallingBlock(new bool[,]
                        {
                            { false, true,  false },
                            { true,  true,  true  },
                            { false, true,  false },
                        }, BlockColor.Red)
                    },
                    new FallingBlock[]
                    {
                        new FallingBlock(new bool[,]
                        {
                            { true, true },
                            { true, true }
                        }, BlockColor.Red)
                    },
                    new FallingBlock[]
                    {
                        new FallingBlock(new bool[,]
                        {
                            { false, false, false, false },
                            { true,  false, false, false },
                            { true,  true,  true,  true  },
                            { false, false, false, false },
                        }, BlockColor.Red),
                        new FallingBlock(new bool[,]
                        {
                            { false, false, false, false },
                            { false, false, false, true  },
                            { true,  true,  true,  true  },
                            { false, false, false, false },
                        }, BlockColor.Red)
                    },
                    new FallingBlock[]
                    {
                        new FallingBlock(new bool[,]
                        {
                            { false, false, true,  false, false },
                            { false, false, true,  false, false },
                            { false, false, true,  false, false },
                            { false, false, true,  false, false },
                            { false, false, true,  false, false },
                        }, BlockColor.Red)
                    }
                };
                _destructionBlocks = new []{
                    new DestructionBlock(new[,]
                    {
                        {true}
                    }),
                    new DestructionBlock(new[,]
                    {
                        {true,true},
                        {true,true}
                    }),
                    new DestructionBlock(new[,]
                    {
                        {false,true, false},
                        {false,true, false},
                        {false,true, false}
                    })
                };

                _inputHandler.OnRotateClockwise.AddListener(TryRotateClockwise);
                _inputHandler.OnRotateCounterClockwise.AddListener(TryRotateCounterClockwise);

                SetBlock();
            }
        }

        public void Update()
        {
            if (!IsRunning) return;
            
            UpdateXMovement();
            UpdateYMovement();
            UpdateSpeed();
        }

        private void UpdateSpeed()
        {
            if (_speed != 20)
                _speed = Mathf.Min(20, _speed + _additionalSpeed * Time.deltaTime);
        }

        private void TryRotateClockwise()
        {
            if (!_gridView.CanRotate(true))
                return;

            _activeBlock.RotateClockwise();
        }

        private void TryRotateCounterClockwise()
        {
            if (!_gridView.CanRotate(false))
                return;

            _activeBlock.RotateCounterClockwise();
        }


        private void UpdateXMovement()
        {
            using (updateXMovementMarker.Auto())
            {
                Vector3 screenPos = _inputHandler.Position;
                screenPos.z = Mathf.Abs(_mainCamera.transform.position.z);
                Vector3 worldPosition = _mainCamera.ScreenToWorldPoint(screenPos);

                int desiredColumn = _gridView.GetColumnFromWorldX(worldPosition.x);
                int desiredX = desiredColumn - _activeBlock.Columns / 2;


                int originalX = _activeBlock.x;
                _activeBlock.x = desiredX;
                _activeBlock.ClampX(_gridView.Columns);

                desiredX = _activeBlock.x;
                _activeBlock.x = originalX;

                int validX = _gridView.GetClosestValidX(desiredX);
                _activeBlock.x = validX;
            }
        }

        private void UpdateYMovement()
        {
            using (updateYMovementMarker.Auto())
            {
                _currentDrop += Time.deltaTime * _speed;

                if (_currentDrop > 1)
                {
                    if (_gridView.HasBlockBelow())
                    {
                        if (IsLockingAboveTop())
                            Lose();

                        if (_activeBlock is DestructionBlock)
                            _gridView.DestroyBlocksBelow();
                        else
                            _gridView.PrintBlock();

                        int cleared = _gridView.ClearFullLines();
                        _linesCleared += cleared;
                        _score.text = _linesCleared.ToString();

                        if (_linesCleared >= _linesToWin)
                            Win();

                        SetBlock();
                    }
                    else
                    {
                        _activeBlock.y--;
                        _currentDrop--;
                    }
                }
            }
        }

        private bool IsLockingAboveTop()
        {
            for (int x = 0; x < _activeBlock.Columns; x++)
            {
                for (int y = 0; y < _activeBlock.Rows; y++)
                {
                    if (_activeBlock[x, y] == BlockColor.Empty)
                        continue;

                    int gridY = _activeBlock.y + y;
                    if (gridY >= _gridView.Rows)
                        return true;
                }
            }

            return false;
        }

        private void SetBlock()
        {
            _activeBlock = GetRandomBlock();
            if (_activeBlock is FallingBlock fb)
                fb.SetColor((BlockColor) Random.Range(1, 6));

            _activeBlock.x = _gridView.Columns / 2 + _activeBlock.Columns / 2;
            _activeBlock.y = _gridView.Rows + Mathf.FloorToInt(_activeBlock.Rows / 2f);
            _activeBlock.SetOrientation((Orientation) Random.Range(0, 4));
            _gridView.fallingBlock = _activeBlock;
        }

        private AFallingBlock GetRandomBlock()
        {
            if (_destructionBlocksInARow < 2)
            {
                var t = Random.Range(0f, 1f);
                if (t < _chanceForDestructiveBlock)
                {
                    _destructionBlocksInARow++;
                    return _destructionBlocks[Random.Range(0, _destructionBlocks.Length)];
                }
            }

            _destructionBlocksInARow = 0;
            var selection = _blocks[Random.Range(0, _blocks.Length)];
            if (selection.Length == 1)
                return selection[0];
                
            return selection[Random.Range(0, selection.Length)];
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