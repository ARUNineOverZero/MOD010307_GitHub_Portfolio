using UnityEngine;

namespace MobileGameProject
{
    public class CameraTarget : MonoBehaviour
    {
        [SerializeField] private Vector3 _center = Vector3.zero;
        [SerializeField] private Vector3 _size = Vector3.one;

        public Bounds LocalBounds => new Bounds(_center, _size);

        public Bounds WorldBounds
        {
            get
            {
                Vector3 worldCenter = transform.TransformPoint(_center);
                Vector3 worldSize = Vector3.Scale(_size, transform.lossyScale);
                return new Bounds(worldCenter, worldSize);
            }
        }

        [ContextMenu("Fit to Renderers")]
        public void FitToRenderers()
        {
            var renderers = GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;

            Bounds world = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                world.Encapsulate(renderers[i].bounds);

            ApplyWorldBounds(world);
        }

        [ContextMenu("Fit to Colliders")]
        public void FitToColliders()
        {
            var colliders = GetComponentsInChildren<Collider>();
            if (colliders.Length == 0) return;

            Bounds world = colliders[0].bounds;
            for (int i = 1; i < colliders.Length; i++)
                world.Encapsulate(colliders[i].bounds);

            ApplyWorldBounds(world);
        }

        private void ApplyWorldBounds(Bounds worldBounds)
        {
            _center = transform.InverseTransformPoint(worldBounds.center);

            Vector3 scale = transform.lossyScale;
            _size = new Vector3(
                worldBounds.size.x / Mathf.Max(Mathf.Abs(scale.x), 0.0001f),
                worldBounds.size.y / Mathf.Max(Mathf.Abs(scale.y), 0.0001f),
                worldBounds.size.z / Mathf.Max(Mathf.Abs(scale.z), 0.0001f)
            );
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;

            Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.9f);
            Gizmos.DrawWireCube(_center, _size);

            Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.08f);
            Gizmos.DrawCube(_center, _size);
        }
    }
}