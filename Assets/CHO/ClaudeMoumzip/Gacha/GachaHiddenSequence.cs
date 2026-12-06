using System.Threading.Tasks;
using DevLib.SoundSystem.Runtime;
using DG.Tweening;
using MoreMountains.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HIDDEN 등급 전용 뽑기 연출. GachaOwner가 HIDDEN이 뽑혔을 때 파일 깨기 단계 대신 실행한다.
//  1. 압축해제 창의 새가 날아가다가 새총 돌에 맞아 떨어짐 (명중 순간 슬로우 모션, 진행바도 거기서 멈춤)
//  2. 압축 해제 실패 → "압축 경고" 창이 화면을 뒤덮을 만큼 뜸
//  3. 화면 0.5초 암전
//  4. 빛이 터지면서 큰 글자 등장 (titles 목록 중 랜덤, 한 글자 나올 때마다 화면 흔들림 + 쿵 소리)
//  5. 흰 화면으로 덮고 끝 → GachaOwner가 흰 화면 뒤에서 결과 화면으로 넘긴다
//
// 씬에 배치하지 않아도 자동으로 만들어진다.
// 값 조절이나 테스트(forceForTest)는 씬의 아무 오브젝트에 이 컴포넌트를 붙이고 인스펙터에서 한다.
public class GachaHiddenSequence : MonoBehaviour
{
    private static GachaHiddenSequence _instance;

    public static GachaHiddenSequence Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<GachaHiddenSequence>();
                // 플레이 중일 때만 새로 만든다 (편집 모드에서 만들면 씬에 저장돼 버림)
                if (_instance == null && Application.isPlaying)
                    _instance = new GameObject(nameof(GachaHiddenSequence)).AddComponent<GachaHiddenSequence>();
            }
            return _instance;
        }
    }

    [Header("테스트")]
    [Tooltip("켜면 등급과 상관없이 항상 이 연출로 뽑는다 (확인용, 끝나면 꼭 끄기)")]
    [SerializeField] private bool forceForTest;

    [Header("씬 참조 (비워두면 이름으로 찾음)")]
    [SerializeField] private RectTransform bird;            // "Brid"
    [SerializeField] private Transform progressSegments;    // "Progress Segments"
    [SerializeField] private TMP_Text extractionMessage;    // "Extraction Message"
    [SerializeField] private TMP_Text remainingTime;        // "Remaining Time"
    [SerializeField] private GameObject warningTemplate;    // "Wizard Window" (복제해서 경고창으로 씀)
    [SerializeField] private TMP_Text fontSource;           // "Rank_Text" (한글 폰트를 빌려 씀)

    [Header("1. 새 격추")]
    [SerializeField] private float progressStep = 0.03f;    // 진행바 한 칸 켜지는 간격
    [SerializeField] private float shotDelay = 0.3f;        // 진행 시작 → 새총 발사
    [SerializeField] private float shotDuration = 0.35f;
    [SerializeField] private float shotArcHeight = 220f;
    [SerializeField] private float birdFallDistance = 700f;
    [SerializeField] private float birdFallDuration = 0.7f;
    [SerializeField] private float afterHitDelay = 0.5f;
    [Tooltip("새총 크기 배율 (1 = 원래 크기)")]
    [SerializeField] private float slingshotScale = 2f;
    [SerializeField] private float stoneSize = 30f;
    [SerializeField] private Color slingshotWood = new Color(0.55f, 0.35f, 0.17f);
    [SerializeField] private Color slingshotBand = new Color(0.62f, 0.16f, 0.16f);
    [SerializeField] private Color stoneColor = new Color(0.33f, 0.35f, 0.38f);

    [Header("1-1. 명중 슬로우 모션")]
    [SerializeField, Range(0.05f, 1f)] private float slowTimeScale = 0.15f;   // 느려졌을 때 게임 속도
    [SerializeField, Range(0f, 1f)] private float slowStartAt = 0.75f;        // 돌이 이만큼 날아갔을 때부터 느려짐
    [SerializeField] private float slowHold = 0.6f;                           // 명중 후 느린 채로 유지 (실제 초)
    [SerializeField] private float slowRecover = 0.35f;                       // 원래 속도로 돌아오는 시간 (실제 초)

    [Header("2. 압축 경고 폭주")]
    [SerializeField] private int warningCount = 18;
    [SerializeField] private float warningFirstInterval = 0.16f;
    [SerializeField] private float warningAccel = 0.85f;           // 창이 뜰수록 간격이 이 비율로 짧아짐
    [SerializeField] private float warningMinInterval = 0.03f;
    [SerializeField] private float warningScale = 0.45f;
    [SerializeField] private float afterWarningDelay = 0.4f;
    [SerializeField] private string failMessage = "압축 해제 실패!";
    [SerializeField] private string warningTitle = "압축 경고";
    [SerializeField] private string[] warningHeadings =
    {
        "압축 해제 실패!", "CRC 오류", "파일이 손상되었습니다", "치명적인 오류", "알 수 없는 압축 형식"
    };
    [SerializeField] private string[] warningBodies =
    {
        "압축 파일의 데이터가 올바르지 않습니다.",
        "알 수 없는 파일이 압축을 거부했습니다.",
        "새가 추락하여 전송이 중단되었습니다.",
        "이 파일은 압축 해제할 수 없습니다.\n그래도 계속하시겠습니까?",
        "메모리가 부족합니다. 기가막힌 것이 들어 있습니다."
    };

    [Header("3. 암전")]
    [SerializeField] private float blackoutTime = 0.5f;

    [Header("4. 큰 글자 (목록 중 하나가 랜덤으로 나옴)")]
    [Tooltip("뽑을 때마다 이 중 하나가 랜덤으로 나온다. 칸 수를 늘려서 원하는 만큼 넣으면 된다")]
    [SerializeField] private string[] titles = { "큰거등장" };
    [SerializeField, HideInInspector] private string title;   // 예전 한 개짜리 값. 있으면 titles 맨 앞으로 자동으로 옮겨짐
    [Tooltip("글자가 길어서 화면을 넘으면 자동으로 이보다 작아짐")]
    [SerializeField] private float titleFontSize = 220f;
    [SerializeField] private Color titleColor = new Color(1f, 0.84f, 0.29f);
    [SerializeField] private Color titleOutline = new Color(0.24f, 0.27f, 0.31f);
    [SerializeField] private Color burstColor = new Color(1f, 0.9f, 0.55f);
    [SerializeField] private float letterInterval = 0.35f;
    [SerializeField] private float letterShake = 22f;
    [SerializeField] private float letterShakeGrow = 10f;   // 뒤 글자일수록 더 세게
    [SerializeField] private float titleHold = 0.9f;
    [Tooltip("한 글자 나올 때마다 나는 소리. 비워두면 Resources의 GachaHiddenLetterThud(쿵)를 씀")]
    [SerializeField] private SoundClipSO letterSound;
    [Tooltip("10회 뽑기에서 글자만 띄울 때 뒤를 어둡게 하는 정도")]
    [SerializeField, Range(0f, 1f)] private float titleOnlyDim = 0.75f;

    private RectTransform _overlay;
    private RectTransform _warningLayer;
    private RectTransform _propLayer;
    private Image _black;
    private RectTransform _titleLayer;

    public bool ForceForTest => forceForTest;

    // 이 컴포넌트는 씬에 없으면 코드로 만들어져 인스펙터 값이 비어 있으므로, 비었을 때는 Resources에서 기본 쿵 소리를 불러옴
    private const string DefaultLetterSound = "GachaHiddenLetterThud";
    private SoundClipSO LetterSound
    {
        get
        {
            if (letterSound == null) letterSound = Resources.Load<SoundClipSO>(DefaultLetterSound);
            return letterSound;
        }
    }

    // 플레이를 끄는 순간 DOTween이 연출을 멈추면 기다리던 코드가 이어서 실행되는데,
    // 그때는 이미 편집 모드라 씬 오브젝트를 건드리면 씬이 바뀌어 버린다. 그래서 플레이 중이 아니면 바로 멈춘다.
    private bool Stopped => this == null || !Application.isPlaying;

    private void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
        RestoreTime();
        if (_instance == this) _instance = null;
    }

    public async Task PlayAsync()
    {
        if (Stopped) return;
        FindMissingRefs();
        if (!EnsureOverlay()) return;

        await ShootBirdAsync();
        if (Stopped) return;
        await FloodWarningsAsync();
        if (Stopped) return;
        await BlackoutAsync();
        if (Stopped) return;
        await RevealTitleAsync();
        if (Stopped) return;

        await GachaPresentationFx.Instance.FadeWhiteIn();
        if (Stopped) return;
        Clear(); // 흰 화면 뒤에서 이 연출에 쓴 것들을 치움
    }

    // 10회 뽑기용 HIDDEN 연출: 새총·경고창·암전 없이 화면을 살짝 어둡게 하고 금색 큰 글자만 띄운다.
    // 글자는 남겨 두니, 호출한 쪽이 빛·흰 화면으로 덮은 뒤 ClearTitle()로 치운다.
    public async Task PlayTitleOnlyAsync()
    {
        if (Stopped) return;
        FindMissingRefs();
        if (!EnsureOverlay()) return;

        _black.enabled = true;
        _black.color = new Color(0f, 0f, 0f, 0f);
        await ToTask(DOVirtual.Float(0f, titleOnlyDim, 0.15f, a => _black.color = new Color(0f, 0f, 0f, a))
            .SetLink(_black.gameObject));
        if (Stopped) return;

        await RevealLettersAsync();
    }

    public void ClearTitle()
    {
        if (this != null) Clear();
    }

    #region 1. 새 격추

    private async Task ShootBirdAsync()
    {
        GachaPresentationFx fx = GachaPresentationFx.Instance;
        bool hit = false;
        _ = FillProgressAsync(() => hit);

        await Delay(shotDelay);
        if (Stopped) return;
        if (bird == null || !bird.gameObject.activeInHierarchy)
        {
            hit = true;
            return;
        }

        // 화면 왼쪽 아래에 새총이 튀어나와 돌을 쏜다
        RectTransform slingshot = CreateSlingshot();
        slingshot.localScale = Vector3.zero;
        await ToTask(slingshot.DOScale(slingshotScale, 0.15f).SetEase(Ease.OutBack).SetLink(slingshot.gameObject));
        if (Stopped) return;

        RectTransform stone = CreateBlock("Stone", _propLayer, new Vector2(stoneSize, stoneSize), stoneColor);
        stone.localRotation = Quaternion.Euler(0f, 0f, 45f);
        Vector3 from = slingshot.TransformPoint(new Vector3(0f, 112f, 0f)); // 고무줄 위치
        stone.position = from;
        slingshot.DOPunchRotation(new Vector3(0f, 0f, -12f), 0.25f, 8).SetLink(slingshot.gameObject);

        // 새가 계속 움직여도 맞도록 매 프레임 새 위치를 향해 포물선으로 날아감
        // 거의 다 와서부터 슬로우 모션 → 느린 화면에서 명중
        Vector3 up = _overlay.TransformVector(Vector3.up * shotArcHeight);
        await ToTask(DOVirtual.Float(0f, 1f, shotDuration, t =>
            {
                if (t >= slowStartAt && !_slowMotion) StartSlowMotion();
                if (bird == null || stone == null) return;
                Vector3 to = bird.position;
                Vector3 mid = (from + to) * 0.5f + up;
                stone.position = Vector3.Lerp(Vector3.Lerp(from, mid, t), Vector3.Lerp(mid, to, t), t);
                stone.Rotate(0f, 0f, -900f * Time.deltaTime);
            })
            .SetEase(Ease.Linear)
            .SetLink(stone.gameObject));
        if (Stopped) return;
        if (bird == null)
        {
            await EndSlowMotionAsync();
            return;
        }

        // 명중: 진행바 멈춤, 새 연출 정지 후 빙글 돌며 추락
        hit = true;
        fx.ShakeScreen(14f, 0.2f);
        fx.PlayLightBurst(bird.position, Color.white, 0.2f);

        MMF_Player birdFeedback = bird.GetComponent<MMF_Player>();
        if (birdFeedback != null) birdFeedback.StopFeedbacks();
        bird.DOKill();

        Vector3 fallTo = bird.position + _overlay.TransformVector(Vector3.down * birdFallDistance);
        DOTween.Sequence()
            .Append(bird.DOPunchScale(Vector3.one * 0.35f, 0.15f, 6))
            .Append(bird.DOMove(fallTo, birdFallDuration).SetEase(Ease.InQuad))
            .Join(bird.DORotate(new Vector3(0f, 0f, 540f), birdFallDuration, RotateMode.FastBeyond360).SetEase(Ease.InQuad))
            .SetLink(bird.gameObject);

        // 돌은 튕겨 나가고 새총은 들어감
        stone.DOMove(stone.position + _overlay.TransformVector(new Vector3(-90f, 140f, 0f)), 0.35f)
            .SetEase(Ease.OutQuad).SetLink(stone.gameObject);
        stone.DOScale(0f, 0.35f).SetEase(Ease.InQuad).SetLink(stone.gameObject);
        slingshot.DOScale(0f, 0.2f).SetDelay(0.2f).SetEase(Ease.InBack).SetLink(slingshot.gameObject);

        // 느린 채로 맞는 순간을 보여준 뒤 원래 속도로 돌아옴
        await Delay(slowHold);
        if (Stopped) return;
        await EndSlowMotionAsync();
        if (Stopped) return;

        await Delay(afterHitDelay);
    }

    private bool _slowMotion;

    private void StartSlowMotion()
    {
        _slowMotion = true;
        DOTween.Kill(this);
        Time.timeScale = slowTimeScale;
    }

    private Task EndSlowMotionAsync()
    {
        if (!_slowMotion) return Task.CompletedTask;
        DOTween.Kill(this);
        Tween recover = DOTween.To(() => Time.timeScale, v => Time.timeScale = v, 1f, slowRecover)
            .SetEase(Ease.InQuad)
            .SetUpdate(true) // 게임 속도와 상관없이 실제 시간으로 진행
            .SetTarget(this)
            .OnComplete(RestoreTime)
            .OnKill(RestoreTime);
        return ToTask(recover);
    }

    // 중간에 씬이 바뀌거나 꺼져도 게임 속도가 느린 채로 남지 않게
    private void RestoreTime()
    {
        if (!_slowMotion) return;
        _slowMotion = false;
        Time.timeScale = 1f;
    }

    // 진행바가 한 칸씩 차다가 stop()이 true가 되면 그 자리에서 멈춘다
    private async Task FillProgressAsync(System.Func<bool> stop)
    {
        if (progressSegments == null) return;
        int ms = Mathf.Max(1, (int)(progressStep * 1000f));
        foreach (Transform segment in progressSegments)
        {
            if (Stopped || stop()) return;
            segment.gameObject.SetActive(true);
            await Task.Delay(ms);
        }
    }

    // Y자 새총 (그림 없이 사각형 조합)
    private RectTransform CreateSlingshot()
    {
        RectTransform root = CreateBlock("Slingshot", _propLayer, Vector2.zero, Color.clear);
        root.GetComponent<Image>().enabled = false;
        root.anchorMin = root.anchorMax = Vector2.zero;
        root.anchoredPosition = new Vector2(80f + 80f * slingshotScale, 40f); // 커져도 화면 밖으로 안 나가게
        root.pivot = new Vector2(0.5f, 0f);

        RectTransform handle = CreateBlock("Handle", root, new Vector2(16f, 70f), slingshotWood);
        handle.anchoredPosition = new Vector2(0f, 35f);

        RectTransform left = CreateBlock("ProngL", root, new Vector2(14f, 60f), slingshotWood);
        left.anchoredPosition = new Vector2(-16f, 92f);
        left.localRotation = Quaternion.Euler(0f, 0f, 22f);

        RectTransform right = CreateBlock("ProngR", root, new Vector2(14f, 60f), slingshotWood);
        right.anchoredPosition = new Vector2(16f, 92f);
        right.localRotation = Quaternion.Euler(0f, 0f, -22f);

        RectTransform band = CreateBlock("Band", root, new Vector2(64f, 6f), slingshotBand);
        band.anchoredPosition = new Vector2(0f, 116f);
        return root;
    }

    #endregion

    #region 2. 압축 경고 폭주

    private async Task FloodWarningsAsync()
    {
        if (extractionMessage != null)
        {
            extractionMessage.text = failMessage;
            extractionMessage.color = new Color(0.85f, 0.1f, 0.1f);
        }
        if (remainingTime != null) remainingTime.text = "남은 시간: 알 수 없음";

        if (warningTemplate == null)
        {
            Debug.LogWarning("[GachaHiddenSequence] 경고창으로 쓸 Wizard Window를 찾지 못해 경고 연출을 건너뜁니다.");
            return;
        }

        GachaPresentationFx fx = GachaPresentationFx.Instance;
        float interval = warningFirstInterval;
        Rect area = _overlay.rect;

        for (int i = 0; i < warningCount; i++)
        {
            RectTransform window = CreateWarning();
            Vector2 half = window.rect.size * (warningScale * 0.5f);
            window.anchoredPosition = new Vector2(
                Random.Range(-area.width * 0.5f + half.x, area.width * 0.5f - half.x),
                Random.Range(-area.height * 0.5f + half.y, area.height * 0.5f - half.y));
            window.localScale = Vector3.zero;
            window.DOScale(warningScale, 0.15f).SetEase(Ease.OutBack).SetLink(window.gameObject);
            fx.ShakeScreen(4f + i * 0.6f, 0.1f);

            await Delay(interval);
            if (Stopped) return;
            interval = Mathf.Max(warningMinInterval, interval * warningAccel);
        }

        await Delay(afterWarningDelay);
    }

    private RectTransform CreateWarning()
    {
        GameObject go = Instantiate(warningTemplate, _warningLayer, false);
        go.name = warningTitle;
        go.SetActive(true);

        // 클릭은 막아 둠 (원본 마법사 창의 버튼 기능이 복사돼 있음)
        CanvasGroup group = go.GetComponent<CanvasGroup>();
        if (group == null) group = go.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.interactable = false;
        group.alpha = 1f;

        Transform t = go.transform;
        SetText(t, "Title Bar/Window Title", warningTitle);
        SetText(t, "Window Body/Content/Heading", Pick(warningHeadings));
        SetText(t, "Window Body/Content/Body", Pick(warningBodies));
        SetText(t, "Window Body/Confirm Button", "확인");
        Transform back = t.Find("Window Body/Back Button");
        if (back != null) back.gameObject.SetActive(false);

        // 원래 크기는 유지한 채 화면 가운데 기준으로 배치
        var rt = (RectTransform)t;
        Vector2 size = rt.rect.size;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.localRotation = Quaternion.identity;
        return rt;
    }

    private static void SetText(Transform root, string path, string text)
    {
        Transform t = root.Find(path);
        if (t == null) return;
        TMP_Text tmp = t.GetComponentInChildren<TMP_Text>(true);
        if (tmp != null) tmp.text = text;
    }

    private static string Pick(string[] list) =>
        list == null || list.Length == 0 ? "" : list[Random.Range(0, list.Length)];

    #endregion

    #region 3. 암전

    private async Task BlackoutAsync()
    {
        _black.enabled = true;
        _black.color = Color.black;
        await Delay(blackoutTime);
        if (Stopped) return;

        // 검은 화면 뒤에서 경고창·새총 정리
        DestroyChildren(_warningLayer);
        DestroyChildren(_propLayer);
    }

    #endregion

    #region 4. 큰 글자

    private async Task RevealTitleAsync()
    {
        GachaPresentationFx fx = GachaPresentationFx.Instance;

        // 빛이 터지면서 어둠이 살짝 걷힘
        fx.PlayLightBurst(_overlay.position, burstColor, 1.8f);
        fx.ShakeScreen(30f, 0.35f);
        DOVirtual.Float(1f, 0.8f, 0.4f, a => _black.color = new Color(0f, 0f, 0f, a)).SetLink(_black.gameObject);
        await Delay(0.25f);
        if (Stopped) return;

        await RevealLettersAsync();
    }

    // 큰 글자를 한 글자씩 띄우고 잠깐 유지 (1회 HIDDEN 연출과 10회 뽑기 HIDDEN이 같이 씀)
    private async Task RevealLettersAsync()
    {
        GachaPresentationFx fx = GachaPresentationFx.Instance;
        string text = PickTitle();

        // 글자가 많아 화면을 넘으면 그만큼 작게
        float fontSize = Mathf.Min(titleFontSize, _overlay.rect.width * 0.9f / (text.Length * 1.05f));
        float spacing = fontSize * 1.05f;
        float x = -(text.Length - 1) * spacing * 0.5f;
        int shown = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (char.IsWhiteSpace(text[i])) continue; // 띄어쓰기는 자리만 비워 둠

            RectTransform letter = CreateLetter(text[i].ToString(), spacing, fontSize);
            letter.anchoredPosition = new Vector2(x + i * spacing, 0f);
            letter.localScale = Vector3.one * 2.4f;
            letter.DOScale(1f, 0.25f).SetEase(Ease.OutBack).SetLink(letter.gameObject);

            // 한 글자마다 화면 흔들림(뒤로 갈수록 세게)과 쿵 소리
            fx.ShakeScreen(letterShake + shown * letterShakeGrow, 0.28f);
            fx.PlayLightBurst(letter.position, burstColor, 0.45f);
            RYU.Script.Sound.GameSound.Play(LetterSound);
            shown++;

            await Delay(letterInterval);
            if (Stopped) return;
        }

        await Delay(titleHold);
    }

    // titles 중 하나를 랜덤으로 고름 (빈 칸은 무시)
    private string PickTitle()
    {
        MergeLegacyTitle();
        var candidates = new System.Collections.Generic.List<string>();
        if (titles != null)
        {
            foreach (string t in titles)
                if (!string.IsNullOrWhiteSpace(t)) candidates.Add(t.Trim());
        }
        string pick = candidates.Count > 0 ? candidates[Random.Range(0, candidates.Count)] : "큰거등장";
        Debug.Log($"[GachaHiddenSequence] 큰 글자 후보 {candidates.Count}개 [{string.Join(", ", candidates)}] 중 '{pick}' 선택", this);
        return pick;
    }

    // 예전 버전에서 한 개만 넣던 title 값이 남아 있으면 titles 맨 앞으로 옮김
    private void MergeLegacyTitle()
    {
        if (string.IsNullOrWhiteSpace(title)) return;
        if (titles == null || System.Array.IndexOf(titles, title) < 0)
        {
            var merged = new System.Collections.Generic.List<string> { title };
            if (titles != null) merged.AddRange(titles);
            titles = merged.ToArray();
        }
        title = "";
    }

    private void OnValidate() => MergeLegacyTitle();

    private RectTransform CreateLetter(string ch, float width, float fontSize)
    {
        var go = new GameObject("Title_" + ch, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(_titleLayer, false);
        rt.sizeDelta = new Vector2(width, fontSize * 1.3f);

        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (fontSource != null) tmp.font = fontSource.font;
        tmp.text = ch;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = titleColor;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        tmp.outlineWidth = 0.2f;
        tmp.outlineColor = titleOutline;
        return rt;
    }

    #endregion

    #region 준비 / 정리

    private void FindMissingRefs()
    {
        if (bird == null) bird = FindByName("Brid") as RectTransform;
        if (progressSegments == null) progressSegments = FindByName("Progress Segments");
        if (extractionMessage == null) extractionMessage = FindByName("Extraction Message")?.GetComponent<TMP_Text>();
        if (remainingTime == null) remainingTime = FindByName("Remaining Time")?.GetComponent<TMP_Text>();
        if (warningTemplate == null) warningTemplate = FindByName("Wizard Window")?.gameObject;
        if (fontSource == null) fontSource = FindByName("Rank_Text")?.GetComponent<TMP_Text>();
    }

    // 꺼져 있는 오브젝트도 이름으로 찾음
    private static Transform FindByName(string objectName)
    {
        foreach (Transform t in FindObjectsByType<Transform>(FindObjectsInactive.Include))
            if (t.name == objectName) return t;
        return null;
    }

    private bool EnsureOverlay()
    {
        if (!Application.isPlaying) return false; // 편집 모드에서는 씬에 아무것도 만들지 않음

        if (_overlay != null)
        {
            _overlay.SetAsLastSibling();
            return true;
        }

        Canvas canvas = bird != null ? bird.GetComponentInParent<Canvas>(true) : FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("[GachaHiddenSequence] 연출을 깔 Canvas를 찾지 못했습니다.", this);
            return false;
        }

        GachaPresentationFx.RemoveStaleOverlay(canvas.rootCanvas.transform, "GachaHidden_Overlay");
        _overlay = CreateLayer("GachaHidden_Overlay", canvas.rootCanvas.transform);
        _overlay.SetAsLastSibling();

        // 아래에서 위 순서: 경고창 → 새총·돌 → 암전 → 큰 글자
        _warningLayer = CreateLayer("Warnings", _overlay);
        _propLayer = CreateLayer("Props", _overlay);
        _black = CreateLayer("Blackout", _overlay).gameObject.AddComponent<Image>();
        _black.raycastTarget = false;
        _black.enabled = false;
        _titleLayer = CreateLayer("Title", _overlay);
        return true;
    }

    private void Clear()
    {
        if (_overlay != null) Destroy(_overlay.gameObject);
        _overlay = null;
    }

    private static RectTransform CreateLayer(string objName, Transform parent)
    {
        var rt = new GameObject(objName, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    private static RectTransform CreateBlock(string objName, Transform parent, Vector2 size, Color color)
    {
        var go = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.sizeDelta = size;
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return rt;
    }

    private static void DestroyChildren(Transform parent)
    {
        if (parent == null) return;
        for (int i = parent.childCount - 1; i >= 0; i--) Destroy(parent.GetChild(i).gameObject);
    }

    private static Task Delay(float seconds) => Task.Delay(Mathf.Max(1, (int)(seconds * 1000f)));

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
