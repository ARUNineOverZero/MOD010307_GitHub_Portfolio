using UnityEngine;

namespace MobileGameProject
{
    public abstract class ACameraFitter : MonoBehaviour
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
        
        [ContextMenu("Fit")]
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
}