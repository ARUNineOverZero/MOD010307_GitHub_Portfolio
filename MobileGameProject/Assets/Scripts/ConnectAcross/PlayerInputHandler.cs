using MobileGameProject.MGPInputSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace MobileGameProject.Minotaur
{
    public sealed class PlayerInputHandler : APlayerInputHandler
    {
        private Vector2 _position;
        public Vector2 Position => _position;
        
        public  UnityEvent OnRotateClockwise;
        public  UnityEvent OnRotateCounterClockwise;
        

        protected override void RegisterActions()
        {
            _inputSystem.Minotaur.Position.performed += OnPositionMove;
            _inputSystem.Minotaur.RotateClockwise.performed += OnRotateClockwisePerformed;
            _inputSystem.Minotaur.RotateCounterClockwise.performed += OnRotateAntiClockwisePerformed;
        }

       
        protected override void DeregisterActions()
        {
            _inputSystem.Minotaur.Position.performed -= OnPositionMove;
            _inputSystem.Minotaur.RotateClockwise.performed -= OnRotateClockwisePerformed;
            _inputSystem.Minotaur.RotateCounterClockwise.performed -= OnRotateAntiClockwisePerformed;
        }

        public void Awake() => SetInputSystem(GameManager.Instance.InputSystem);

        protected override void DisableActions() => _inputSystem.Minotaur.Disable();

        protected override void EnableActions() => _inputSystem.Minotaur.Enable();

        private void OnPositionMove(InputAction.CallbackContext context) => _position = context.ReadValue<Vector2>();
        
        private void OnRotateAntiClockwisePerformed(InputAction.CallbackContext obj) => OnRotateClockwise?.Invoke();

        private void OnRotateClockwisePerformed(InputAction.CallbackContext obj) => OnRotateCounterClockwise?.Invoke();
    }
}