using TMPro;
using UnityEngine;

namespace MobileGameProject.ConnectAcross
{
    public class TestAccelerometerTilt : MonoBehaviour
    {
        public PlayerInputHandler playerInputHandler;
        public TextMeshProUGUI currentTilt;

        public void Update() => currentTilt.text = $"Tilt Delta: {playerInputHandler.GetAccelerometerTiltDelta()}";
    }
}