using UnityEngine;

namespace MobileGameProject
{
    public abstract class CameraFitter : MonoBehaviour
    {
        [SerializeField] protected Camera _camera;
        [SerializeField] protected CameraTarget _target;
        [SerializeField] protected float _padding = 1.1f;
        [SerializeField] protected Vector3 _directionFromTarget = new Vector3(0f, 0.3f, -1f);
        [SerializeField] protected bool _lookAtTarget = true;

        protected Bounds _bounds;
        protected Vector3 _boundsCenter;

        protected virtual void Awake()
        {
            if (_camera == null)
                _camera = GetComponent<Camera>();
        }
        
        public void Fit()
        {
            if (!TryPrepare()) return;

            _camera.transform.position = _boundsCenter;
            ApplyFit();
        }

        protected bool TryPrepare()
        {
            if (_camera == null || _target == null)
                return false;

            _bounds = _target.WorldBounds;
            _boundsCenter = _bounds.center;
            return true;
        }

        protected abstract void ApplyFit();

        public void SetTarget(CameraTarget target) => _target = target;
        public void SetPadding(float padding) => _padding = Mathf.Max(1f, padding);
    }

    public class PerspectiveCameraFitter : CameraFitter
    {
        protected override void ApplyFit()
        {
            Vector3 fitPosition = CalculateFitPosition();
            _camera.transform.position = fitPosition;

            if (_lookAtTarget)
                _camera.transform.LookAt(_boundsCenter);
        }

        private Vector3 CalculateFitPosition()
        {
            float verticalFovRad = _camera.fieldOfView * Mathf.Deg2Rad;
            float horizontalFovRad = 2f * Mathf.Atan(Mathf.Tan(verticalFovRad * 0.5f) * _camera.aspect);

            float verticalDistance = _bounds.extents.y / Mathf.Tan(verticalFovRad * 0.5f);
            float horizontalDistance = _bounds.extents.x / Mathf.Tan(horizontalFovRad * 0.5f);

            float distance = Mathf.Max(verticalDistance, horizontalDistance) * _padding + _bounds.extents.z;

            Vector3 direction = _directionFromTarget.normalized;
            return _boundsCenter + direction * distance;
        }
    }

    public class OrthographicCameraFitter : CameraFitter
    {
        protected override void ApplyFit()
        {
            float halfHeight = _bounds.extents.y;
            float halfWidth = _bounds.extents.x;

            _camera.orthographicSize = Mathf.Max(halfHeight, halfWidth / _camera.aspect) * _padding;

            float distance = _bounds.extents.magnitude * _padding + 1f;
            Vector3 direction = _directionFromTarget.normalized;
            _camera.transform.position = _boundsCenter + direction * distance;

            if (_lookAtTarget)
                _camera.transform.LookAt(_boundsCenter);
        }
    }
}