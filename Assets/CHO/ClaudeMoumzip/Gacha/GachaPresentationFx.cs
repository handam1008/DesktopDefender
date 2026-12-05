using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// 가챠 씬 화면 연출 모음
//  1. 파일 클릭마다 화면 흔들림 + 화면 가장자리 어두워짐(클릭할수록 누적)
//  2. 파일이 깨질 때 파일 위치에서 빛 한 번 번쩍
//  3·4. 압축해제창이 튕기며 작아짐 → 파일이 왼쪽에서 날아옴
//  5. 결과 화면 전환 때 흰 화면 → 0.5초 동안 걷힘 → 글자 등장
//
// 씬에 배치하지 않아도 GachaOwner가 실행할 때 자동으로 만든다.
// 값을 조정하고 싶으면 씬의 아무 오브젝트에 이 컴포넌트를 붙이고 인스펙터에서 바꾸면 그 값이 쓰인다.
public class GachaPresentationFx : MonoBehaviour
{
    private static GachaPresentationFx _instance;

    public static GachaPresentationFx Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GachaPresentationFx>();
                // 플레이 중일 때만 새로 만든다 (편집 모드에서 만들면 씬에 저장돼 버림)
                if (_instance == null && Application.isPlaying)
                    _instance = new GameObject(nameof(GachaPresentationFx)).AddComponent<GachaPresentationFx>();
            }
            return _instance;
        }
    }

    [Tooltip("비워두면 GachaOwner가 연결해 준다")]
    [SerializeField] private Canvas targetCanvas;

    [Header("1. 클릭 흔들림")]
    [SerializeField] private float clickShakeStrength = 12f;   // 첫 클릭 흔들림 세기(캔버스 픽셀)
    [SerializeField] private float clickShakeGrow = 6f;        // 클릭마다 더 세지는 양
    [SerializeField] private float clickShakeDuration = 0.18f;

    [Header("1. 클릭 가장자리 어두움 (클릭할수록 누적, 깨지면 풀림)")]
    [SerializeField] private bool useClickVignette = true;     // 끄면 어두워지는 연출 없음
    [SerializeField, Range(0f, 1f)] private float vignetteMaxAlpha = 0.55f; // 깨지는 순간 진하기
    [SerializeField, Range(0f, 1f)] private float vignetteInner = 0.45f;    // 화면 중심에서 이 거리까진 안 어두워짐
    [SerializeField] private float vignetteStepDuration = 0.15f;
    [SerializeField] private float vignetteReleaseDuration = 0.4f;

    [Header("2. 깨질 때 빛")]
    [SerializeField] private Color breakLightColor = new Color(1f, 0.97f, 0.85f, 1f);
    [SerializeField, Range(0.1f, 2f)] private float breakLightSize = 0.75f; // 화면 짧은 변 대비 크기
    [SerializeField] private float breakLightDuration = 0.35f;
    [SerializeField] private float breakShakeStrength = 28f;
    [SerializeField] private float breakShakeDuration = 0.3f;

    [Header("3·4. 압축해제창 → 파일")]
    [SerializeField] private float windowPopScale = 1.08f;     // 작아지기 전에 살짝 커지는 비율
    [SerializeField] private float windowPopDuration = 0.08f;
    [SerializeField] private float windowShrinkDuration = 0.3f;
    [SerializeField] private float fileFlyDelay = 0.2f;        // 창이 작아지는 도중에 파일 출발
    [SerializeField] private float fileFlyDuration = 0.45f;
    [SerializeField] private float fileFlyTilt = 10f;          // 날아올 때 기울기(도)

    [Header("5. 결과 전환 흰 화면")]
    [SerializeField] private float whiteInDuration = 0.1f;     // 흰색으로 밝아지는 시간
    [SerializeField] private float whiteOutDuration = 0.5f;    // 흰색이 걷히는 시간
    [SerializeField] private Ease whiteOutEase = Ease.InQuad;
    [SerializeField] private float textPopDuration = 0.3f;
    [SerializeField] private float textStagger = 0.12f;        // 글자들이 하나씩 나오는 간격

    private RectTransform _overlay;
    private Image _vignette;
    private Image _lightHalo;
    private Image _lightCore;
    private Image _white;

    private Texture2D _vignetteTex;
    private Texture2D _glowTex;
    private Sprite _vignetteSprite;
    private Sprite _glowSprite;

    private readonly List<RectTransform> _shakeTargets = new();
    private readonly List<Vector2> _shakeBase = new();
    private Tween _shakeTween;
    private bool _shaking;

    private readonly Dictionary<RectTransform, Vector2> _flyHome = new();
    private readonly Dictionary<Transform, Vector3> _popHome = new();

    public float TextStagger => textStagger;

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    private void OnDestroy()
    {
        RestoreShake();
        if (_vignetteSprite != null) Destroy(_vignetteSprite);
        if (_glowSprite != null) Destroy(_glowSprite);
        if (_vignetteTex != null) Destroy(_vignetteTex);
        if (_glowTex != null) Destroy(_glowTex);
        if (_instance == this) _instance = null;
    }

    // 연출을 깔 캔버스 지정. 캔버스 안의 아무 UI나 넘기면 된다.
    public void Bind(Transform uiInCanvas)
    {
        if (targetCanvas == null && uiInCanvas != null)
        {
            Canvas canvas = uiInCanvas.GetComponentInParent<Canvas>(true);
            if (canvas != null) targetCanvas = canvas.rootCanvas;
        }
        EnsureOverlay();
    }

    #region 1·2. 클릭 / 깨짐

    public void PlayClickHit(int click, int clicksToBreak)
    {
        if (!EnsureOverlay()) return;

        Shake(clickShakeStrength + clickShakeGrow * (click - 1), clickShakeDuration);

        if (useClickVignette)
        {
            float target = vignetteMaxAlpha * Mathf.Clamp01((float)click / Mathf.Max(1, clicksToBreak));
            FadeAlpha(_vignette, Color.black, CurrentAlpha(_vignette), target, vignetteStepDuration, Ease.OutQuad);
        }
    }

    public void PlayBreak(Transform at)
    {
        if (!EnsureOverlay()) return;

        Shake(breakShakeStrength, breakShakeDuration);

        if (useClickVignette)
        {
            // 가장 어두워졌다가 풀림
            float from = CurrentAlpha(_vignette);
            _vignette.DOKill();
            _vignette.enabled = true;
            DOTween.Sequence()
                .Append(DOVirtual.Float(from, vignetteMaxAlpha, 0.06f, a => SetAlpha(_vignette, Color.black, a)))
                .Append(DOVirtual.Float(vignetteMaxAlpha, 0f, vignetteReleaseDuration, a => SetAlpha(_vignette, Color.black, a))
                    .SetEase(Ease.OutQuad))
                .OnComplete(() => _vignette.enabled = false)
                .SetTarget(_vignette)
                .SetLink(_vignette.gameObject);
        }

        PlayBreakLight(at);
    }

    private void PlayBreakLight(Transform at)
    {
        Vector3 pos = at != null ? at.position : _overlay.position;
        PlayLightBurst(pos, breakLightColor, 1f);
    }

    // 원하는 위치·색·크기로 빛 한 번 번쩍 (HIDDEN 연출 등에서 사용)
    public void PlayLightBurst(Vector3 pos, Color color, float sizeScale)
    {
        if (!EnsureOverlay()) return;
        float size = Mathf.Min(_overlay.rect.width, _overlay.rect.height) * breakLightSize * sizeScale;

        BurstGlow(_lightCore, pos, size, 0.25f, 1f, 1f, breakLightDuration, color);              // 밝은 중심
        BurstGlow(_lightHalo, pos, size * 1.6f, 0.5f, 1.3f, 0.55f, breakLightDuration * 1.4f, color); // 퍼지는 빛
    }

    // 화면 전체 흔들림 (HIDDEN 연출 등에서 사용)
    public void ShakeScreen(float strength, float duration)
    {
        if (!EnsureOverlay()) return;
        Shake(strength, duration);
    }

    private void BurstGlow(Image img, Vector3 pos, float size, float fromScale, float toScale, float startAlpha, float duration, Color color)
    {
        img.DOKill();
        RectTransform rt = img.rectTransform;
        rt.position = pos;
        rt.sizeDelta = new Vector2(size, size);
        rt.localScale = Vector3.one * fromScale;
        img.enabled = true;
        SetAlpha(img, color, startAlpha);

        DOTween.Sequence()
            .Join(DOVirtual.Float(fromScale, toScale, duration, s => rt.localScale = Vector3.one * s).SetEase(Ease.OutCubic))
            .Join(DOVirtual.Float(startAlpha, 0f, duration, a => SetAlpha(img, color, a)).SetEase(Ease.InQuad))
            .OnComplete(() => img.enabled = false)
            .SetTarget(img)
            .SetLink(img.gameObject);
    }

    #endregion

    #region 3·4. 압축해제창 → 파일

    // 창이 살짝 커졌다가 튕기듯 작아지고 꺼진다. 끝나면 원래 크기로 돌려놓는다.
    public Task PlayWindowBounceOut(Transform window)
    {
        if (window == null) return Task.CompletedTask;
        if (!window.gameObject.activeInHierarchy)
        {
            window.gameObject.SetActive(false);
            return Task.CompletedTask;
        }

        window.DOKill();
        Vector3 baseScale = window.localScale;
        Vector3 popScale = baseScale * windowPopScale;

        Sequence seq = DOTween.Sequence()
            .Append(DOVirtual.Float(0f, 1f, windowPopDuration,
                k => window.localScale = Vector3.LerpUnclamped(baseScale, popScale, k)).SetEase(Ease.OutQuad))
            .Append(DOVirtual.Float(0f, 1f, windowShrinkDuration,
                k => window.localScale = Vector3.LerpUnclamped(popScale, Vector3.zero, k)).SetEase(Ease.InBack))
            .OnComplete(() =>
            {
                window.gameObject.SetActive(false);
                window.localScale = baseScale;
            })
            .SetTarget(window)
            .SetLink(window.gameObject);

        return ToTask(seq);
    }

    // 파일이 화면 왼쪽 밖에서 원래 자리로 쓱 날아온다.
    public Task PlayFileFlyIn(RectTransform file)
    {
        if (file == null || !EnsureOverlay()) return Task.CompletedTask;

        if (!_flyHome.TryGetValue(file, out Vector2 home))
        {
            home = file.anchoredPosition;
            _flyHome[file] = home;
        }

        float canvasWidth = _overlay.rect.width;
        float fileWidth = file.rect.width * Mathf.Abs(file.localScale.x);
        Vector2 start = home + Vector2.left * (canvasWidth * 0.5f + fileWidth + home.x);
        Quaternion homeRot = file.localRotation;
        Quaternion startRot = homeRot * Quaternion.Euler(0f, 0f, fileFlyTilt);

        file.DOKill();
        file.anchoredPosition = start;
        file.localRotation = startRot;

        Tween fly = DOVirtual.Float(0f, 1f, fileFlyDuration, k =>
            {
                file.anchoredPosition = Vector2.LerpUnclamped(start, home, k);
                file.localRotation = Quaternion.SlerpUnclamped(startRot, homeRot, k);
            })
            .SetEase(Ease.OutBack, 1.1f)
            .SetDelay(fileFlyDelay)
            .SetTarget(file)
            .SetLink(file.gameObject);

        return ToTask(fly);
    }

    #endregion

    #region 5. 흰 화면 / 글자 등장

    public Task FadeWhiteIn()
    {
        if (!EnsureOverlay()) return Task.CompletedTask;
        return ToTask(FadeAlpha(_white, Color.white, CurrentAlpha(_white), 1f, whiteInDuration, Ease.OutQuad));
    }

    public Task FadeWhiteOut()
    {
        if (!EnsureOverlay()) return Task.CompletedTask;
        return ToTask(FadeAlpha(_white, Color.white, 1f, 0f, whiteOutDuration, whiteOutEase));
    }

    // 크기 0에서 원래 크기로 튀어나온다.
    public void PlayPopIn(Transform target, float delay)
    {
        if (target == null) return;

        if (!_popHome.TryGetValue(target, out Vector3 home))
        {
            home = target.localScale;
            _popHome[target] = home;
        }

        target.DOKill();
        target.localScale = Vector3.zero;
        DOVirtual.Float(0f, 1f, textPopDuration, k => target.localScale = Vector3.LerpUnclamped(Vector3.zero, home, k))
            .SetEase(Ease.OutBack)
            .SetDelay(delay)
            .SetTarget(target)
            .SetLink(target.gameObject);
    }

    #endregion

    #region 화면 흔들림

    // 캔버스 바로 아래 자식들을 같이 움직여서 화면 전체가 흔들리게 한다(카메라가 아닌 UI라서).
    private void Shake(float strength, float duration)
    {
        if (_shaking) _shakeTween?.Kill();
        else CaptureShakeTargets();

        _shaking = true;
        _shakeTween = DOVirtual.Float(1f, 0f, duration, k => ApplyShake(Random.insideUnitCircle * (strength * k)))
            .SetEase(Ease.OutQuad)
            .OnComplete(RestoreShake)
            .SetLink(gameObject);
    }

    private void CaptureShakeTargets()
    {
        _shakeTargets.Clear();
        _shakeBase.Clear();
        if (targetCanvas == null) return;

        foreach (Transform child in targetCanvas.transform)
        {
            if (child == _overlay || child is not RectTransform rt) continue;
            _shakeTargets.Add(rt);
            _shakeBase.Add(rt.anchoredPosition);
        }
    }

    private void ApplyShake(Vector2 offset)
    {
        for (int i = 0; i < _shakeTargets.Count; i++)
        {
            if (_shakeTargets[i] != null) _shakeTargets[i].anchoredPosition = _shakeBase[i] + offset;
        }
    }

    private void RestoreShake()
    {
        if (!_shaking) return;
        ApplyShake(Vector2.zero);
        _shaking = false;
    }

    #endregion

    #region 오버레이 만들기

    private bool EnsureOverlay()
    {
        // 플레이를 끈 뒤 멈춘 연출의 뒷부분이 실행돼도 편집 모드 씬에는 아무것도 만들지 않음
        // (이전에 흰 화면 레이어가 씬에 저장됐던 원인)
        if (!Application.isPlaying) return false;

        if (_overlay != null)
        {
            _overlay.SetAsLastSibling();
            return true;
        }

        if (targetCanvas == null)
        {
            Canvas any = FindAnyObjectByType<Canvas>();
            if (any != null) targetCanvas = any.rootCanvas;
        }
        if (targetCanvas == null)
        {
            Debug.LogWarning("GachaPresentationFx: 연출을 깔 Canvas를 찾지 못했습니다.", this);
            return false;
        }

        RemoveStaleOverlay(targetCanvas.transform, "GachaFx_Overlay");
        _overlay = new GameObject("GachaFx_Overlay", typeof(RectTransform)).GetComponent<RectTransform>();
        _overlay.SetParent(targetCanvas.transform, false);
        Stretch(_overlay);
        _overlay.SetAsLastSibling();

        _vignetteTex = MakeRadialTexture(256, Color.black,
            d => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(vignetteInner, 1.3f, d)));
        _glowTex = MakeRadialTexture(128, Color.white,
            d => Mathf.Pow(Mathf.Clamp01(1f - d), 1.8f));
        _vignetteSprite = Sprite.Create(_vignetteTex, new Rect(0, 0, 256, 256), new Vector2(0.5f, 0.5f));
        _glowSprite = Sprite.Create(_glowTex, new Rect(0, 0, 128, 128), new Vector2(0.5f, 0.5f));

        // 아래에서 위 순서: 어두움 → 빛 → 흰 화면
        _vignette = CreateImage("Vignette", _vignetteSprite, true);
        _lightHalo = CreateImage("BreakLight_Halo", _glowSprite, false);
        _lightCore = CreateImage("BreakLight_Core", _glowSprite, false);
        _white = CreateImage("WhiteFlash", null, true);
        return true;
    }

    // 실행 중에 만든 연출 레이어가 실수로 씬에 저장돼 남아 있으면 먼저 지운다
    // (그대로 두면 저장될 때 켜져 있던 흰 화면 등이 뽑기 화면을 계속 가림)
    public static void RemoveStaleOverlay(Transform canvas, string overlayName)
    {
        for (int i = canvas.childCount - 1; i >= 0; i--)
        {
            Transform child = canvas.GetChild(i);
            if (child.name != overlayName) continue;
            child.gameObject.SetActive(false); // Destroy는 프레임 끝에 되니 바로 안 보이게
            Destroy(child.gameObject);
        }
    }

    private Image CreateImage(string objName, Sprite sprite, bool stretch)
    {
        var go = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(_overlay, false);
        if (stretch) Stretch(rt);

        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false; // 클릭 막지 않게
        img.color = new Color(1f, 1f, 1f, 0f);
        img.enabled = false;
        return img;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    // 가운데에서 바깥으로 갈수록 알파가 바뀌는 원형 텍스처 (d: 중심 0, 변 1, 모서리 약 1.41)
    private static Texture2D MakeRadialTexture(int size, Color rgb, System.Func<float, float> alphaAt)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color32[size * size];
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float a = Mathf.Clamp01(alphaAt(Mathf.Sqrt(dx * dx + dy * dy)));
                pixels[y * size + x] = new Color(rgb.r, rgb.g, rgb.b, a);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply(false, true);
        return tex;
    }

    #endregion

    #region 유틸

    private static float CurrentAlpha(Image img) => img.enabled ? img.color.a : 0f;

    private static void SetAlpha(Image img, Color rgb, float a)
    {
        img.color = new Color(rgb.r, rgb.g, rgb.b, a);
    }

    private static Tween FadeAlpha(Image img, Color rgb, float from, float to, float duration, Ease ease)
    {
        img.DOKill();
        img.enabled = true;
        SetAlpha(img, rgb, from);
        return DOVirtual.Float(from, to, duration, a => SetAlpha(img, rgb, a))
            .SetEase(ease)
            .OnComplete(() => { if (to <= 0.001f) img.enabled = false; })
            .SetTarget(img)
            .SetLink(img.gameObject);
    }

    // 트윈이 끝나거나(또는 중간에 끊기면) 끝나는 Task
    private static Task ToTask(Tween tween)
    {
        if (tween == null || !tween.IsActive()) return Task.CompletedTask;

        var tcs = new TaskCompletionSource<bool>();
        tween.onComplete += () => tcs.TrySetResult(true);
        tween.onKill += () => tcs.TrySetResult(false);
        return tcs.Task;
    }

    #endregion
}
