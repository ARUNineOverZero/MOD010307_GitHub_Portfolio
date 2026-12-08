using UnityEngine;

namespace MobileGameProject
{
    public class PerspectiveACameraFitter : ACameraFitter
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
}