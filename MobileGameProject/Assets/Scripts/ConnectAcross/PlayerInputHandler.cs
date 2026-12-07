using MobileGameProject.MGPInputSystem;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace MobileGameProject.ConnectAcross
{
    public sealed class PlayerInputHandler : APlayerInputHandler
    {
        private Vector2 _position;
        public Vector2 Position => _position;

        public UnityEvent OnRotateClockwise;
        public UnityEvent OnRotateCounterClockwise;

        private int _primaryTouchId = -1;
        private bool _hasPrimary;

        private Vector3 _previousAccel;
        private float _jerkThreshold = 1.8f;
        private float _lastJerkTime;
        private float _jerkCooldown = 0.3f;

        private bool _calibrated;
        private Vector3 _gravityBias;

        private static readonly ProfilerMarker updateMarker = new ProfilerMarker("ConnectAcross.PlayerInputHandler.Update");
        private static readonly ProfilerMarker updateTouchMarker = new ProfilerMarker("ConnectAcross.PlayerInputHandler.UpdateTouch");
        private static readonly ProfilerMarker updateAccelerometerMarker = new ProfilerMarker("ConnectAcross.PlayerInputHandler.UpdateAccelerometer");


        protected override void RegisterActions()
        {
            var input = _inputSystem.ConnectAcross;

            input.Position.performed += OnPositionMove;
            input.RotateClockwise.performed += OnRotateClockwisePerformed;
            input.RotateCounterClockwise.performed += OnRotateCounterClockwisePerformed;
        }

        protected override void DeregisterActions()
        {
            var input = _inputSystem.ConnectAcross;

            input.Position.performed -= OnPositionMove;
            input.RotateClockwise.performed -= OnRotateClockwisePerformed;
            input.RotateCounterClockwise.performed -= OnRotateCounterClockwisePerformed;
        }

        private void Update()
        {
            using (updateMarker.Auto())
            {
                ReadOnlyArray<Touch> touches = Touch.activeTouches;

                UpdateTouch(touches);
                UpdateCalibration(touches);
                UpdateAccelerometer();
            }
        }

        private void UpdateTouch(ReadOnlyArray<Touch> touches)
        {
            using (updateTouchMarker.Auto())
            {
                if (touches.Count == 0)
                {
                    _hasPrimary = false;
                    _primaryTouchId = -1;
                    return;
                }

                var primary = touches[0];
                if (!_hasPrimary || primary.touchId != _primaryTouchId)
                {
                    _primaryTouchId = primary.touchId;
                    _hasPrimary = true;
                    _calibrated = false;
                }

                _position = primary.screenPosition;
                if (touches.Count >= 2)
                {
                    var secondary = touches[1];
                    if (secondary.phase == UnityEngine.InputSystem.TouchPhase.Began)
                    {
                        if (secondary.screenPosition.x < _position.x)
                            OnRotateCounterClockwise?.Invoke();
                        else
                            OnRotateClockwise?.Invoke();
                    }
                }
            }
        }

        private void UpdateCalibration(ReadOnlyArray<Touch> touches)
        {
            if (!_calibrated && touches.Count > 0 && _inputSystem.ConnectAcross.Accelerometer.enabled)
            {
                _gravityBias = _inputSystem.ConnectAcross.Accelerometer.ReadValue<Vector3>();
                _calibrated = true;
            }
        }

        private void UpdateAccelerometer()
        {
            using (updateAccelerometerMarker.Auto())
            {
                if (!_inputSystem.ConnectAcross.Accelerometer.enabled || !_calibrated)
                    return;

                Vector3 acc = _inputSystem.ConnectAcross.Accelerometer.ReadValue<Vector3>() - _gravityBias;
                Vector3 delta = acc - _previousAccel;

                if (Time.time > _lastJerkTime + _jerkCooldown)
                {
                    if (delta.z > _jerkThreshold)
                    {
                        OnRotateClockwise?.Invoke();
                        _lastJerkTime = Time.time;
                    }
                    else if (delta.z < -_jerkThreshold)
                    {
                        OnRotateCounterClockwise?.Invoke();
                        _lastJerkTime = Time.time;
                    }
                }

                _previousAccel = acc;
            }
        }

        public void Awake()
        {
            SetInputSystem(GameManager.Instance.InputSystem);
            UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable();

            if (Accelerometer.current != null)
            {
                UnityEngine.InputSystem.InputSystem.EnableDevice(Accelerometer.current);
                Accelerometer.current.samplingFrequency = 60f;
            }
        }

        protected override void DisableActions() => _inputSystem.ConnectAcross.Disable();

        protected override void EnableActions() => _inputSystem.ConnectAcross.Enable();

        private void OnPositionMove(InputAction.CallbackContext context) => _position = context.ReadValue<Vector2>();

        private void OnRotateCounterClockwisePerformed(InputAction.CallbackContext obj) => OnRotateCounterClockwise?.Invoke();

        private void OnRotateClockwisePerformed(InputAction.CallbackContext obj) => OnRotateClockwise?.Invoke();
    }
}