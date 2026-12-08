using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class Lives : MonoBehaviour
    {
        [SerializeField] private GameObject[] _lives;
        [SerializeField] private float _rotationSpeed;
        private int _activeLife;
        public int Count => _activeLife;

        private void Awake() => _activeLife = _lives.Length;

        private void Update() => RotateAroundUpAxis();

        private void RotateAroundUpAxis() => transform.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime, Space.Self);

        public void RemoveLife()
        {
            _lives[_activeLife - 1].SetActive(false);
            _activeLife--;
        }
    }
}