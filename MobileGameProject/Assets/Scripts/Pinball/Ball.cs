using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class Ball : MonoBehaviour
    {
        [Header("Self Reference")]
        [SerializeField] private Rigidbody _rigidbody;
        [Header("Settings")]

        [SerializeField] private float _maxXVelocity = 3f;
        [SerializeField] private float _maxZVelocity = 3f;


        public Rigidbody Rigidbody => _rigidbody;
        private Vector3 startPosition;

        public void Awake() => startPosition = transform.position;

        public void Update()
        {
            var linearVelocity = _rigidbody.linearVelocity;
            if (Mathf.Abs(linearVelocity.x) > _maxXVelocity)
                linearVelocity.x = linearVelocity.x < 0 ? -_maxXVelocity : _maxXVelocity;

            if (Mathf.Abs(linearVelocity.z) > _maxZVelocity)
                linearVelocity.z = linearVelocity.z < 0 ? -_maxZVelocity : _maxZVelocity;

            _rigidbody.linearVelocity = linearVelocity;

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