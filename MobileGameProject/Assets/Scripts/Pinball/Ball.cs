using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class Ball : MonoBehaviour
    {
        [Header("Self Reference")]
        [SerializeField] private Rigidbody _rigidbody;
        [Header("Settings")]

        [SerializeField] private float _maxVelocity = 3f;


        public Rigidbody Rigidbody => _rigidbody;
        private Vector3 startPosition;

        public void Awake() => startPosition = transform.position;

        public void Update()
        {
            var sqrVelocity = _maxVelocity * _maxVelocity;

            if (_rigidbody.linearVelocity.sqrMagnitude > sqrVelocity)
                _rigidbody.linearVelocity = _rigidbody.linearVelocity.normalized * _maxVelocity;

        }

        [ContextMenu("RespawnBall")]
        public void RespawnBall()
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
            _rigidbody.MovePosition(startPosition);
        }
    }
}