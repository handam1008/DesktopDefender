using UnityEngine;

namespace RYU.Script.Feedback
{
    public class HitGlitch : MonoBehaviour
    {
        [SerializeField] private Material hitMaterial;
        [SerializeField] private float duration = 0.5f;

        private HealthSystem _health;
        private SpriteRenderer _renderer;
        private Material _baseMaterial;
        private bool _playing;
        private float _endTime;

        private void Awake()
        {
            _health = GetComponent<HealthSystem>();
            _renderer = GetComponentInChildren<SpriteRenderer>();
            _baseMaterial = _renderer.sharedMaterial;
        }

        private void OnEnable()
        {
            _health.OnDamaged += ChangeMaterial;
            _health.OnDeath += CancelMaterial;
        }

        private void OnDisable()
        {
            _health.OnDamaged -= ChangeMaterial;
            _health.OnDeath -= CancelMaterial;
            CancelMaterial();
        }

        private void ChangeMaterial()
        {
            if (_playing || _renderer.sharedMaterial != _baseMaterial) return;
            _playing = true;
            _endTime = Time.time + duration;
        }

        private void LateUpdate()
        {
            if (!_playing) return;
            if (Time.time >= _endTime) CancelMaterial();
            else _renderer.sharedMaterial = hitMaterial;
        }

        public void CancelMaterial()
        {
            if (!_playing) return;
            _playing = false;
            if (_renderer.sharedMaterial == hitMaterial) 
                _renderer.sharedMaterial = _baseMaterial;
        }
    }
}
