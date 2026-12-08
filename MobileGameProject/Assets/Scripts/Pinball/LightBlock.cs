using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace MobileGameProject.Pinball
{
    public class LightBlock : Block
    {
        [SerializeField] private AnimationCurve _lightIntensityCurve;
        [SerializeField, Min(0.001f)] private float _lightIntensitySpeed = 1f;
        [SerializeField, Min(0.001f)] private float _lightIntensity = 1f;
        [SerializeField] private Light _light;
        private MaterialPropertyBlock _propertyBlock;
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private float _current = 0;

        private Coroutine _blinkLightCoroutine;

        protected override void OnValidate()
        {
            base.OnValidate();

            if (_light != null)
                _light.color = _color;
        }

        public void SetColor(Color color)
        {
            _color = color;
            base.OnValidate();
            
            if (_light != null)
                _light.color = _color;
        }

        protected override void TriggerCoroutines()
        {
            base.TriggerCoroutines();

            SetCollidersToTriggers();

            if (_blinkLightCoroutine == null)
                _blinkLightCoroutine = StartCoroutine(BlinkLight());
            else if (_current > 1)
            {
                var oldCurrent = _current;
                _current = 1 - (_current - 1);
                Debug.Log($"Current was: {oldCurrent}\nNow is: {_current}");
            }
        }

        private void SetCollidersToTriggers()
        {
            var colliders = GetComponentsInChildren<Collider>();
            foreach(var collider in colliders)
                collider.isTrigger = true;
        }

        private IEnumerator BlinkLight()
        {
            _light.enabled = true;
            while (_current != 2)
            {
                if (_ballContacts > 0)
                {
                    _current += Time.deltaTime / _lightIntensitySpeed * 2;
                    if (_current > 1)
                        _current = 1;
                }
                else
                    _current += Time.deltaTime / _lightIntensitySpeed * 2;

                if (_current > 2)
                    _current = 2;

                Debug.Log($"Current is: {_current}");

                float currentPosition = _current > 1 ? 1 - (_current - 1) : _current;
                float intensity = _lightIntensity * _lightIntensityCurve.Evaluate(currentPosition);
                _light.intensity = intensity;
                ApplyColor(ref _propertyBlock, EmissionColorId, _color * intensity);

                yield return null;
            }

            _current = 0;
            Debug.Log($"Current is: {_current}");
            _light.enabled = false;
            _blinkLightCoroutine = null;
        }

        private void OnTriggerEnter(Collider other)
        {
            Ball ball = other.gameObject.GetComponent<Ball>();
            if (ball != null)
            {
                TriggerCoroutines();
                _ballContacts++;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            Ball ball = collision.gameObject.GetComponent<Ball>();
            if (ball != null)
            {
                TriggerCoroutines();
                _ballContacts++;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            Ball ball = other.gameObject.GetComponent<Ball>();
            if (ball != null)
                _ballContacts--;
        }
    }
}
