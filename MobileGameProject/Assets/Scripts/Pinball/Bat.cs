using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class Bat : MonoBehaviour
    {
        [Header("Local Reference")]
        [SerializeField] private Flipper _leftFlipper;
        [SerializeField] private Flipper _rightFlipper;
        [Header("Settings")]
        [SerializeField] private float _torque;
        [SerializeField] private float _minX;
        [SerializeField] private float _maxX;

        public void SetXLocalPosition(float localX)
        {
            Vector3 localPosition = transform.localPosition;

            localPosition.x = Mathf.Clamp(localX, _minX, _maxX);
            transform.localPosition = localPosition;
        }

        public void FlipLeft() => _leftFlipper.Flip(_torque);

        public void FlipRight() => _rightFlipper.Flip(_torque);
    }
}