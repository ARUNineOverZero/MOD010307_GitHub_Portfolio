using TMPro;
using UnityEngine;

namespace MobileGameProject.ConnectAcross
{
    public class TestGetCurrentAndPreviousZ : MonoBehaviour
    {
        public PlayerInputHandler playerInputHandler;
        public TextMeshProUGUI currentZ, previousZ;

        public void Update()
        {
            var item = playerInputHandler.GetCurrentAndPreviousZ();

            currentZ.text = $"Current Z: {item.Item1}";
            previousZ.text = $"Previous Z: {item.Item2}";
            
        }


    }
}