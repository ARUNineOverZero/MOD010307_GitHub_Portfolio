using Unity.Profiling;
using UnityEngine;

namespace MobileGameProject.ConnectAcross
{
    public class ScreenBackground : MonoBehaviour
    {
        [Header("Scene References")] [SerializeField]
        private Camera _camera;

        [Header("Settings")]
        [SerializeField] private float _scaleMultiplier = 1.05f;
        [SerializeField] private float _margin = 0.4f;

        private SpriteRenderer sr;

        private static readonly ProfilerMarker fitToScreenMarker = new ProfilerMarker("ConnectAcross.ScreenBackground.FitToScreen");

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            FitToScreen();
        }

        private void FitToScreen()
        {
            using (fitToScreenMarker.Auto())
            {
                float worldHeight = _camera.orthographicSize * 2f;
                float worldWidth = worldHeight * _camera.aspect;
                
                worldHeight -= _margin * 2;
                worldWidth -= _margin * 2;
                
                Vector2 spriteSize = sr.sprite.bounds.size;

                float scaleX = worldWidth / spriteSize.x;
                float scaleY = worldHeight / spriteSize.y;

                transform.localScale = new Vector3(scaleX * _scaleMultiplier, scaleY * _scaleMultiplier, 1f);
                transform.position = new Vector3(_camera.transform.position.x,
                    _camera.transform.position.y,
                    transform.position.z);
            }
        }
    }
}