using UnityEngine;

namespace MobileGameProject
{
    public class PerspectiveCameraFitter : ACameraFitter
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
            Vector3 direction = _directionFromTarget.normalized;

            Vector3 cameraForward = -direction; 
            Vector3 cameraUp = Vector3.up;

            if (Mathf.Abs(Vector3.Dot(cameraForward, cameraUp)) > 0.999f)
                cameraUp = Vector3.forward;

            Vector3 cameraRight = Vector3.Cross(cameraUp, cameraForward).normalized;
            cameraUp = Vector3.Cross(cameraForward, cameraRight).normalized;

            float tanHalfVert = Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float tanHalfHoriz = tanHalfVert * _camera.aspect;

            Vector3[] corners = GetBoundsCorners(_bounds);
            float requiredDistance = 0f;

            foreach (Vector3 corner in corners)
            {
                Vector3 offset = corner - _boundsCenter;

                float along = Vector3.Dot(offset, cameraForward);
                float horiz = Mathf.Abs(Vector3.Dot(offset, cameraRight));
                float vert  = Mathf.Abs(Vector3.Dot(offset, cameraUp));

                float distHoriz = horiz / tanHalfHoriz - along;
                float distVert  = vert  / tanHalfVert  - along;

                requiredDistance = Mathf.Max(requiredDistance, distHoriz, distVert);
            }

            float distance = Mathf.Max(requiredDistance * _padding, 0.1f);
            return _boundsCenter + direction * distance;
        }

        private static Vector3[] GetBoundsCorners(Bounds b)
        {
            Vector3 c = b.center;
            Vector3 e = b.extents;
            return new[]
            {
                c + new Vector3( e.x,  e.y,  e.z),
                c + new Vector3( e.x,  e.y, -e.z),
                c + new Vector3( e.x, -e.y,  e.z),
                c + new Vector3( e.x, -e.y, -e.z),
                c + new Vector3(-e.x,  e.y,  e.z),
                c + new Vector3(-e.x,  e.y, -e.z),
                c + new Vector3(-e.x, -e.y,  e.z),
                c + new Vector3(-e.x, -e.y, -e.z)
            };
        }
    }
}