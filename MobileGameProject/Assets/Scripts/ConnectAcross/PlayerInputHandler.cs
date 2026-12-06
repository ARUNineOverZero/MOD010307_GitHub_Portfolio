using MobileGameProject.MGPInputSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace MobileGameProject.ConnectAcross
{
    public sealed class PlayerInputHandler : APlayerInputHandler
    {
        private Vector2 _position;
        public Vector2 Position => _position;
        
        public  UnityEvent OnRotateClockwise;
        public  UnityEvent OnRotateCounterClockwise;
        

        protected override void RegisterActions()
        {
            var input = _inputSystem.ConnectAcross;
            
            input.Position.performed += OnPositionMove;
            input.RotateClockwise.performed += OnRotateClockwisePerformed;
            input.RotateCounterClockwise.performed += OnRotateAntiClockwisePerformed;
        }
        
        protected override void DeregisterActions()
        {
            var input = _inputSystem.ConnectAcross;
            
            input.Position.performed -= OnPositionMove;
            input.RotateClockwise.performed -= OnRotateClockwisePerformed;
            input.RotateCounterClockwise.performed -= OnRotateAntiClockwisePerformed;
        }

        public void Awake() => SetInputSystem(GameManager.Instance.InputSystem);

        protected override void DisableActions() => _inputSystem.ConnectAcross.Disable();

        protected override void EnableActions() => _inputSystem.ConnectAcross.Enable();

        private void OnPositionMove(InputAction.CallbackContext context) => _position = context.ReadValue<Vector2>();
        
        private void OnRotateAntiClockwisePerformed(InputAction.CallbackContext obj) => OnRotateClockwise?.Invoke();

        private void OnRotateClockwisePerformed(InputAction.CallbackContext obj) => OnRotateCounterClockwise?.Invoke();
    }
}