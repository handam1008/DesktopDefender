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
        //적 사망 애니가 _GlitchFade를 움직여서 Animator가 평소에 0을 덮어쓴다. 맞는 동안은 그 뒤(LateUpdate)에 1로 되돌린다
        private static readonly int GlitchFade = Shader.PropertyToID("_GlitchFade");
        private MaterialPropertyBlock _block;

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
            else
            {
                _renderer.sharedMaterial = hitMaterial;
                _block ??= new MaterialPropertyBlock();
                _renderer.GetPropertyBlock(_block);
                _block.SetFloat(GlitchFade, 1f);
                _renderer.SetPropertyBlock(_block);
            }
        }

        public void CancelMaterial()
        {
            if (!_playing) return;
            _playing = false;
            if (_renderer.sharedMaterial == hitMaterial) 
                _renderer.sharedMaterial = _baseMaterial;
            if (_block != null)
            {
                _renderer.GetPropertyBlock(_block);
                _block.SetFloat(GlitchFade, _baseMaterial.HasProperty(GlitchFade) ? _baseMaterial.GetFloat(GlitchFade) : 0f);
                _renderer.SetPropertyBlock(_block);
            }
        }
    }
}
