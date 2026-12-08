using MobileGameProject.MGPInputSystem.Pinball;
using Unity.VectorGraphics;
using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class Bat : MonoBehaviour
    {
        [Header("Scene Reference")]
        [SerializeField] private Camera _camera;
        [SerializeField] private Rigidbody _rigidbody;

        [Header("Local Reference")]
        [SerializeField] private Flipper _leftFlipper;
        public Flipper LeftFlipper => _leftFlipper;
        [SerializeField] private Flipper _rightFlipper;
        public Flipper RightFlipper => _rightFlipper;

        [Header("Settings")]
        [SerializeField] private float _minX;
        [SerializeField] private float _maxX;
        [SerializeField] private float _speed = 1;


        private float _desiredPositionX = 0;

        private void Start() => _desiredPositionX = _rigidbody.position.x;

        private void FixedUpdate()
        {
            var worldPosition = _rigidbody.position;
            var desiredPosition = new Vector3(_desiredPositionX, worldPosition.y, worldPosition.z);
            worldPosition = Vector3.MoveTowards(worldPosition, desiredPosition, _speed * Time.deltaTime);
            _rigidbody.MovePosition(worldPosition);
        }

        public void UpdatePosition(Vector3 position)
        {
            var ray = _camera.ScreenPointToRay(position);
            if(Physics.Raycast(ray, out RaycastHit hit))
            {
                var localPosition = transform.parent.InverseTransformPoint(hit.point);
                SetXLocalPosition(localPosition.x);
            }
        }

        public void SetXLocalPosition(float localX)
        {
            Vector3 localPosition = _rigidbody.transform.localPosition;
            localPosition.x = Mathf.Clamp(localX, _minX, _maxX);
            var worldPosition = transform.TransformPoint(localPosition);
            _desiredPositionX = worldPosition.x;
            
        }
    }
}