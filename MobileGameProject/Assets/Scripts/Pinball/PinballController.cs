using MobileGameProject.MGPInputSystem.Pinball;
using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class PinballController : MonoBehaviour
    {
        [Header("Scene Objects")]
        [SerializeField] private Camera _camera;
        [SerializeField] private PlayerInputHandler _inputHandler;
        [SerializeField] private Bat _bat;
        [SerializeField] private Ball _ball;

        public void FixedUpdate() => _bat.UpdatePosition(_inputHandler.Position);

        public void OnLeftPressed()
        {
            Debug.Log(nameof(OnLeftPressed));
            _bat.LeftFlipper.OnPress();
        }

        public void OnRightPressed()
        {
            Debug.Log(nameof(OnRightPressed));

            _bat.RightFlipper.OnPress();
        }

        public void OnLeftReleased() => _bat.LeftFlipper.OnRelease();

        public void OnRightReleased() => _bat.RightFlipper.OnRelease();
    }
}