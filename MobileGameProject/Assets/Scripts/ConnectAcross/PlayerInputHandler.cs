using System;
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
        private Vector3 _previousTilt;
        private float _tiltThreshhold = 25f;

        private AccelerometerTilt _accelerometerTilt = new AccelerometerTilt();
        private bool _calibrated;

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
                _accelerometerTilt.Calibrate(_inputSystem.ConnectAcross.Accelerometer.ReadValue<Vector3>());
                _calibrated = true;
            }
        }

        private void UpdateAccelerometer()
        {
            using (updateAccelerometerMarker.Auto())
            {
                if (!_inputSystem.ConnectAcross.Accelerometer.enabled || !_calibrated)
                    return;

                Vector3 tilt = _accelerometerTilt.GetRelativeAngles(_inputSystem.ConnectAcross.Accelerometer.ReadValue<Vector3>());
                float currentZ = tilt.z;
                float previousZ = _previousTilt.z;

                if (previousZ <= _tiltThreshhold && currentZ > _tiltThreshhold)
                    OnRotateCounterClockwise?.Invoke();
                else if (previousZ >= -_tiltThreshhold && currentZ < -_tiltThreshhold)
                    OnRotateClockwise?.Invoke();

                _previousTilt = tilt;
            }
        }

        public Vector3 GetAccelerometerTiltDelta() => _accelerometerTilt.GetRelativeAngles(_inputSystem.ConnectAcross.Accelerometer.ReadValue<Vector3>());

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

        public void Recalibrate() => _calibrated = false;

        protected override void DisableActions() => _inputSystem.ConnectAcross.Disable();

        protected override void EnableActions() => _inputSystem.ConnectAcross.Enable();

        private void OnPositionMove(InputAction.CallbackContext context) => _position = context.ReadValue<Vector2>();

        private void OnRotateCounterClockwisePerformed(InputAction.CallbackContext obj) => OnRotateCounterClockwise?.Invoke();

        private void OnRotateClockwisePerformed(InputAction.CallbackContext obj) => OnRotateClockwise?.Invoke();
    }
}