using MobileGameProject.MGPInputSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MobileGameProject.Minotaur
{
    public sealed class PlayerInputHandler : APlayerInputHandler
    {
        private Vector2 _position;
        public Vector2 Position => _position;

        protected override void RegisterActions() => _inputSystem.Minotaur.Position.performed += OnPositionMove;

        protected override void DeregisterActions() => _inputSystem.Minotaur.Position.performed -= OnPositionMove;

        public void Awake() => SetInputSystem(GameManager.Instance.InputSystem);

        protected override void DisableActions() => _inputSystem.Minotaur.Disable();

        protected override void EnableActions() => _inputSystem.Minotaur.Enable();

        private void OnPositionMove(InputAction.CallbackContext context) => _position = context.ReadValue<Vector2>();
    }
}