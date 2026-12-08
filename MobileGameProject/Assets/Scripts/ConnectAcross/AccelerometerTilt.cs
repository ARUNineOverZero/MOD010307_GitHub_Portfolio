using UnityEngine;
using UnityEngine.InputSystem;

namespace MobileGameProject.ConnectAcross
{
    public class AccelerometerTilt
    {
        private Vector3 _calibratedGravity;
        private float _calibratedPitch;
        private float _calibratedRoll;
        private bool _calibrated;
        public bool IsCalibrated => _calibrated;

        public void Calibrate(Vector3 gravity)
        {
            _calibratedGravity = gravity;
            _calibratedPitch = Mathf.Atan2(_calibratedGravity.z, _calibratedGravity.y) * Mathf.Rad2Deg;
            _calibratedRoll = Mathf.Atan2(_calibratedGravity.x, _calibratedGravity.y) * Mathf.Rad2Deg;

            _calibrated = true;
        }

        public Vector3 GetRelativeAngles(Vector3 gravity)
        {
            if (!_calibrated || Accelerometer.current == null)
                return Vector3.zero;

            float pitch = Mathf.Atan2(gravity.z, gravity.y) * Mathf.Rad2Deg;
            float roll = Mathf.Atan2(gravity.x, gravity.y) * Mathf.Rad2Deg;

            return new Vector3(Mathf.DeltaAngle(_calibratedPitch, pitch), 0f, Mathf.DeltaAngle(_calibratedRoll, roll));
        }
    }
}