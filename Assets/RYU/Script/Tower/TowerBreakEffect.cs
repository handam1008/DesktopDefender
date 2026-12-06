using System;
using System.Collections;
using System.Collections.Generic;
using RYU.Script.CameraControl;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RYU.Script.Tower
{
    //타워 피격 시 붉게 깜빡이며 흔들리고, 파괴 시 카메라를 타워에 고정·확대한 뒤 스프라이트를 조각내 흩뿌린다
    public class TowerBreakEffect : MonoBehaviour
    {
        [Header("피격")]
        [SerializeField] private Color hitColor = new Color(1f, 0.45f, 0.45f);
        [SerializeField] private float hitTime = 0.12f;
        [SerializeField] private float hitShake = 0.05f;

        [Header("파괴")]
        [SerializeField] private float zoomSize = 3.5f;
        [SerializeField] private float zoomTime = 0.5f;
        [SerializeField] private float shakeTime = 0.9f;
        [SerializeField] private float shakePower = 0.12f;
        [SerializeField] private int pieceGrid = 6;
        [SerializeField] private float pieceSpeed = 4f;
        [SerializeField] private float pieceGravity = 15f;
        [SerializeField] private float pieceTime = 1.2f;
        [SerializeField] private float cameraShake = 0.15f;
        [SerializeField] private float endDelay = 0.8f;

        //한쪽 타워가 부서지는 동안에는 다른 타워가 죽지 않게 한다 (승리 연출 중 패배 방지)
        private static TowerBreakEffect _breaking;

        private HealthSystem _health;
        private SpriteRenderer _renderer;
        private Transform _visual;
        private Vector3 _visualPos;
        private Coroutine _hit;
        private readonly List<GameObject> _pieces = new();

        private Camera _camera;
        private BattleCameraPan _pan;
        private Vector3 _cameraPos;
        private float _cameraSize;
        private bool _cameraLocked;

        private void Awake()
        {
            _health = GetComponent<HealthSystem>();
            _renderer = GetComponentInChildren<SpriteRenderer>(true); //보스 스테이지는 Tower.OnEnable이 먼저 모습을 꺼 둔다
            _visual = _renderer.transform;
            _visualPos = _visual.localPosition;
            _health.OnDamaged += OnHit;
            _health.CanTakedamage += CanTakeDamage;
        }

        private void OnDestroy()
        {
            _health.OnDamaged -= OnHit;
            _health.CanTakedamage -= CanTakeDamage;
        }

        private bool CanTakeDamage(int damage) => _breaking == null;

        private void OnHit()
        {
            if (_breaking == this || !isActiveAndEnabled) return;
            if (TryGetComponent(out Tower _)) Sound.GameSound.Play(lib => lib.enemyTowerHit);
            if (_hit != null) StopCoroutine(_hit);
            _hit = StartCoroutine(Hit());
        }

        private IEnumerator Hit()
        {
            _renderer.color = hitColor;
            for (float t = 0f; t < hitTime; t += Time.deltaTime)
            {
                _visual.localPosition = _visualPos + (Vector3)(Random.insideUnitCircle * hitShake);
                yield return null;
            }
            ResetVisual();
            _hit = null;
        }

        //파괴 연출이 끝나면 onFinished(승리·패배 처리)를 호출한다
        public void PlayBreak(Action onFinished)
        {
            if (_breaking != null) return;
            _breaking = this;
            if (_hit != null) StopCoroutine(_hit);
            StartCoroutine(Break(onFinished));
        }

        private IEnumerator Break(Action onFinished)
        {
            LockCamera();
            Vector3 from = _camera.transform.position;
            float fromSize = _camera.orthographicSize;
            Vector3 focus = _renderer.bounds.center;
            focus.z = from.z;
            //확대해도 원래 화면의 위·아래 밖(배경이 없는 곳)은 보이지 않게 한다
            focus.y = Mathf.Clamp(focus.y, from.y - fromSize + zoomSize, from.y + fromSize - zoomSize);

            for (float t = 0f; t < zoomTime; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / zoomTime);
                _camera.transform.position = Vector3.Lerp(from, focus, k);
                _camera.orthographicSize = Mathf.Lerp(fromSize, zoomSize, k);
                yield return null;
            }
            _camera.transform.position = focus;
            _camera.orthographicSize = zoomSize;

            //흔들림이 점점 세지며 붉게 깜빡인다
            for (float t = 0f; t < shakeTime; t += Time.deltaTime)
            {
                _visual.localPosition = _visualPos + (Vector3)(Random.insideUnitCircle * (shakePower * t / shakeTime));
                _renderer.color = (int)(t * 16f) % 2 == 0 ? hitColor : Color.white;
                yield return null;
            }
            ResetVisual();

            Shatter();
            _renderer.enabled = false;
            SetHpTextVisible(false);

            for (float t = 0f; t < endDelay; t += Time.deltaTime)
            {
                _camera.transform.position = focus + (Vector3)(Random.insideUnitCircle * (cameraShake * (1f - t / endDelay)));
                yield return null;
            }
            _camera.transform.position = focus;

            onFinished?.Invoke();
        }

        //지금 보이는 타워 스프라이트를 격자로 잘라 조각마다 바깥·위로 튕겨 낸다
        private void Shatter()
        {
            Sprite sprite = _renderer.sprite;
            Rect rect = sprite.rect;
            float ppu = sprite.pixelsPerUnit;
            int w = Mathf.Max(1, Mathf.RoundToInt(rect.width / pieceGrid));
            int h = Mathf.Max(1, Mathf.RoundToInt(rect.height / pieceGrid));
            Vector2 center = rect.size / 2f;

            for (int x = 0; x < pieceGrid; x++)
            for (int y = 0; y < pieceGrid; y++)
            {
                var sub = new Rect(rect.x + x * w, rect.y + y * h, w, h);
                if (sub.xMax > rect.xMax || sub.yMax > rect.yMax) continue;

                Sprite pieceSprite = Sprite.Create(sprite.texture, sub, new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
                var piece = new GameObject("Tower Piece");
                var pieceRenderer = piece.AddComponent<SpriteRenderer>();
                pieceRenderer.sprite = pieceSprite;
                pieceRenderer.sharedMaterial = _renderer.sharedMaterial;
                pieceRenderer.sortingLayerID = _renderer.sortingLayerID;
                pieceRenderer.sortingOrder = _renderer.sortingOrder + 1;
                pieceRenderer.flipX = _renderer.flipX;

                Vector2 pixel = new Vector2(x * w + w / 2f, y * h + h / 2f);
                Vector2 local = (pixel - sprite.pivot) / ppu;
                if (_renderer.flipX) local.x = -local.x;
                piece.transform.position = _visual.TransformPoint(local);
                piece.transform.localScale = _visual.lossyScale;

                Vector2 dir = ((pixel - center) / rect.size).normalized;
                var velocity = new Vector2(dir.x * pieceSpeed, Random.Range(2f, 6f)) * Random.Range(0.6f, 1.2f);
                _pieces.Add(piece);
                StartCoroutine(Fly(piece, pieceRenderer, velocity));
            }
        }

        private IEnumerator Fly(GameObject piece, SpriteRenderer pieceRenderer, Vector2 velocity)
        {
            for (float t = 0f; t < pieceTime && piece != null; t += Time.deltaTime)
            {
                velocity.y -= pieceGravity * Time.deltaTime;
                piece.transform.position += (Vector3)(velocity * Time.deltaTime);
                //사라지기 직전에는 픽셀 게임처럼 깜빡인다
                if (t > pieceTime * 0.7f) pieceRenderer.enabled = (int)(t * 20f) % 2 == 0;
                yield return null;
            }
            RemovePiece(piece);
        }

        private void RemovePiece(GameObject piece)
        {
            if (piece == null) return;
            _pieces.Remove(piece);
            Destroy(piece.GetComponent<SpriteRenderer>().sprite);
            Destroy(piece);
        }

        private void LockCamera()
        {
            _camera = Camera.main;
            _pan = _camera.GetComponent<BattleCameraPan>();
            _cameraPos = _camera.transform.position;
            _cameraSize = _camera.orthographicSize;
            if (_pan != null) _pan.enabled = false;
            _cameraLocked = true;
        }

        private void UnlockCamera()
        {
            if (!_cameraLocked) return;
            _cameraLocked = false;
            if (_camera == null) return;
            _camera.transform.position = _cameraPos;
            _camera.orthographicSize = _cameraSize;
            if (_pan != null) _pan.enabled = true;
        }

        private void SetHpTextVisible(bool visible)
        {
            foreach (TowerHpText hpText in GetComponentsInChildren<TowerHpText>(true))
                hpText.gameObject.SetActive(visible);
        }

        private void ResetVisual()
        {
            _visual.localPosition = _visualPos;
            _renderer.color = Color.white;
        }

        //스테이지가 끝나 타워가 꺼지면 카메라·타워 모습을 원래대로 되돌린다
        private void OnDisable()
        {
            StopAllCoroutines();
            _hit = null;
            ResetVisual();
            _renderer.enabled = true;
            SetHpTextVisible(true);
            for (int i = _pieces.Count - 1; i >= 0; i--) RemovePiece(_pieces[i]);
            UnlockCamera();
            if (_breaking == this) _breaking = null;
        }
    }
}
