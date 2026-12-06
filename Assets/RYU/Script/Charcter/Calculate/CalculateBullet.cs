using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RYU.Script.Charcter.Calculate
{
    public class CalculateBullet : MonoBehaviour
    {
        //띠링! 하고 숫자가 한 번 더해지는 횟수와 간격. 마지막 띠링 뒤 잠깐 멈췄다가 쏜다
        [SerializeField] private int count = 4;
        [SerializeField] private float scaleUpTimer = 0.7f;
        [SerializeField] private float shootDelay = 0.45f;
        [SerializeField] private float punch = 0.35f;
        //숫자가 올라갈 때마다 좌우로 흔들리는 폭과 시간
        [SerializeField] private float shake = 0.12f;
        [SerializeField] private float shakeTime = 0.4f;
        [SerializeField] private DevLib.SoundSystem.Runtime.SoundClipSO dingSound;
        [SerializeField] private float speed = 20;
        [SerializeField] private float lifeTime = 5f;
        public event Action<CalculateBullet> onReadyEnd;
        
        
        
        private TextMeshPro _text;
        private int _attackDamage;
        private int _random;
        private Tween _tween;
        private Vector3 _baseScale;
        private Rigidbody2D _rigidbody2D;
        
        
        private Tween _shake;
        private Vector3 _basePosition;
        private float _timer;
        private int _count;
        private bool _shot;
        private bool _hit;

        private void Awake()
        {
            _text = GetComponent<TextMeshPro>();
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _baseScale = transform.localScale;
        }

        private void OnDestroy()
        {
            _tween.Stop();
            _shake.Stop();
        }

        public void Init(int attackdamage)
        {
            _attackDamage = attackdamage;
            _random = Random.Range(attackdamage - 10, attackdamage);
            _text.SetText("0");
            _basePosition = transform.position;
        }

        private void Update()
        {
            if (_shot) return;
            _timer += Time.deltaTime;

            //마지막 띠링 뒤에는 잠깐 멈췄다가 쏜다
            if (_count >= count)
            {
                if (_timer < shootDelay) return;
                _shot = true;
                onReadyEnd?.Invoke(this);
                return;
            }

            if (_timer < scaleUpTimer) return;
            _timer = 0;
            _count++;
            //띠링! 숫자가 한 칸씩 더해지며 커지고 튄다. 마지막 칸에서 전체 피해량이 된다
            _text.SetText(Mathf.RoundToInt((float)_random * _count / count).ToString());
            _text.fontSize += 5;
            _tween.Stop();
            transform.localScale = _baseScale;
            float strength = _count >= count ? punch * 2f : punch;
            _tween = Tween.PunchScale(transform, _baseScale * strength, 0.25f, 2);
            _shake.Stop();
            transform.position = _basePosition;
            _shake = Tween.ShakeLocalPosition(transform, new Vector3(shake, 0f, 0f), shakeTime, 12);
            Sound.GameSound.Play(dingSound);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Character")) return;
            if (_hit) return;
            if (other.TryGetComponent(out AbstractUnit healthSystem) && !healthSystem.HpCompo.Dead)
            {
                _hit = true;
                healthSystem.HpCompo.Damage(_random,healthSystem);
                Destroy(gameObject);
            }
        }

        public void Shoot(Transform target, float fallbackDir)
        {
            _tween.Stop();
            _shake.Stop();
            transform.localScale = _baseScale;
            transform.position = _basePosition;
            Vector2 launchDir = target != null
                ? ((Vector2)(target.position - transform.position)).normalized
                : Vector2.right * fallbackDir;

            _rigidbody2D.linearVelocity = launchDir * speed;
            Destroy(gameObject, lifeTime);
        }
        
        
    }
}