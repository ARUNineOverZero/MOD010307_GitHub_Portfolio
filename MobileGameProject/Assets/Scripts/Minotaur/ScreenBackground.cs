using UnityEngine;

namespace MobileGameProject.Minotaur
{
    public class ScreenBackground : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private Camera _targetCamera;
        [SerializeField] private float _scaleMultiplier = 1.05f;
        
        private SpriteRenderer sr;
        
        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            FitToScreen();
        }

        private void FitToScreen()
        {
            float worldHeight = _targetCamera.orthographicSize * 2f;
            float worldWidth = worldHeight * _targetCamera.aspect;
            Vector2 spriteSize = sr.sprite.bounds.size;

            float scaleX = worldWidth / spriteSize.x;
            float scaleY = worldHeight / spriteSize.y;
            
            float scale = Mathf.Max(scaleX, scaleY) * _scaleMultiplier;

            transform.localScale = new Vector3(scale, scale, 1f);
            transform.position = new Vector3(_targetCamera.transform.position.x,
                _targetCamera.transform.position.y,
                transform.position.z);
        }
    }
}