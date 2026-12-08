using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace MobileGameProject.MGPInputSystem.Pinball
{
    public sealed class PlayerInputHandler : APlayerInputHandler
    {
        private Vector2 _position;
        public Vector2 Position => _position;

        public UnityEvent OnLeftPressed;
        public UnityEvent OnLeftRelease;
        public UnityEvent OnRightPressed;
        public UnityEvent OnRightRelease;

        private Vector3 _tilt;
        public Vector3 Tilt => _tilt;

        private bool _leftActive;
        private bool _rightActive;

        protected override void RegisterActions()
        {
            var input = _inputSystem.Pinball;

#if UNITY_EDITOR
            input.Position.performed += OnPositionMove;
#endif
            input.Tilt.performed += OnTiltPerformed;
#if UNITY_EDITOR
            input.FlipLeft.performed += OnFlipLeftPressed;
            input.FlipLeft.canceled += OnFlipLeftCanceled;
            input.FlipRight.performed += OnFlipRightPressed;
            input.FlipRight.canceled += OnFlipRightCanceled;
#endif
        }

        protected override void DeregisterActions()
        {
            var input = _inputSystem.Pinball;
#if UNITY_EDITOR
            input.Position.performed -= OnPositionMove;
#endif
            input.Tilt.performed -= OnTiltPerformed;
#if UNITY_EDITOR
            input.FlipLeft.performed -= OnFlipLeftPressed;
            input.FlipLeft.canceled -= OnFlipLeftCanceled;
            input.FlipRight.performed -= OnFlipRightPressed;
            input.FlipRight.canceled -= OnFlipRightCanceled;
#endif
        }

        private void Awake()
        {
            SetInputSystem(GameManager.Instance.InputSystem);
            EnhancedTouchSupport.Enable();
        }

        private void OnDestroy() => EnhancedTouchSupport.Disable();

        protected override void DisableActions() => _inputSystem.Pinball.Disable();

        protected override void EnableActions() => _inputSystem.Pinball.Enable();

        private void Update() => EvaluatePointerAndFlippers();

        private void EvaluatePointerAndFlippers()
        {
            bool leftActive = false;
            bool rightActive = false;
#if UNITY_EDITOR
            if (Mouse.current != null)
            {
                _position = Mouse.current.position.ReadValue();

                if (Mouse.current.leftButton.isPressed)
                    leftActive = true;
                if (Mouse.current.rightButton.isPressed)
                    rightActive = true;
            }
#endif

            var touches = Touch.activeTouches;
            if (touches.Count > 0)
            {
                Touch primary = touches[0];
                for (int i = 1; i < touches.Count; i++)
                {
                    if (touches[i].touchId < primary.touchId)
                        primary = touches[i];
                }

                _position = primary.screenPosition;

                foreach (var touch in touches)
                {
                    if (touch.touchId == primary.touchId)
                        continue;
                    if (touch.phase == UnityEngine.InputSystem.TouchPhase.Ended ||
                        touch.phase == UnityEngine.InputSystem.TouchPhase.Canceled)
                        continue;

                    if (touch.screenPosition.x < primary.screenPosition.x)
                        leftActive = true;
                    else
                        rightActive = true;
                }
            }

            if (leftActive && !_leftActive)
                OnLeftPressed?.Invoke();
            else if (!leftActive && _leftActive)
                OnLeftRelease?.Invoke();

            if (rightActive && !_rightActive)
                OnRightPressed?.Invoke();
            else if (!rightActive && _rightActive)
                OnRightRelease?.Invoke();

            _leftActive = leftActive;
            _rightActive = rightActive;
        }

        private void OnPositionMove(InputAction.CallbackContext context)
        {
            if (Touch.activeTouches.Count == 0)
                _position = context.ReadValue<Vector2>();
        }

        private void OnTiltPerformed(InputAction.CallbackContext context) => _tilt = context.ReadValue<Vector3>();

        private void OnFlipLeftPressed(InputAction.CallbackContext context)
        {
            if (!_leftActive)
            {
                _leftActive = true;
                OnLeftPressed?.Invoke();
            }
        }

        private void OnFlipLeftCanceled(InputAction.CallbackContext context)
        {
            if (_leftActive)
            {
                _leftActive = false;
                OnLeftRelease?.Invoke();
            }
        }

        private void OnFlipRightPressed(InputAction.CallbackContext context)
        {
            if (!_rightActive)
            {
                _rightActive = true;
                OnRightPressed?.Invoke();
            }
        }

        private void OnFlipRightCanceled(InputAction.CallbackContext context)
        {
            if (_rightActive)
            {
                _rightActive = false;
                OnRightRelease?.Invoke();
            }
        }
    }
}