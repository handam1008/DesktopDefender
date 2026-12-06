using Assets.PJW._0._4Clean_Up_Code;
using MoreMountains.Feedbacks;
using RYU.Script.Charcter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 10회 뽑기 진행자 (Gacha10Scene 전용). GachaOwner와 같은 모듈들을 그대로 쓰고 흐름만 다르다.
//  1번째 유닛: 1회 뽑기와 똑같이 진행 (파일 선택 → 압축 풀기 마법사 → 압축 해제 → 파일 깨기 → 결과)
//  2~10번째 유닛: 화면을 클릭할 때마다 앞 연출 없이 빛만 터지고 다음 유닛 결과가 나온다
//  "돌아가기" 버튼은 마지막(10번째) 유닛에서만 나온다
// 씬의 버튼·MMF 이벤트가 부르는 함수 이름(OnFristClickAsync 등)과 인스펙터 값 이름은 GachaOwner와 같게 유지한다.
public class Gacha10Owner : MonoBehaviour
{
    private const int ClicksToBreak = 4;

    [SerializeField] private Material material;

    [SerializeField] private MMF_Player vfx0040;

    [SerializeField] private GameObject cutfilevfxvisual;

    [Header("10회 뽑기")]
    [SerializeField, Min(1)] private int drawCount = 10;
    [Tooltip("다음 유닛을 보기 전에 결과가 다 나올 때까지 클릭을 막는 시간(초)")]
    [SerializeField] private float revealLockTime = 1f;
    [Tooltip("비워두면 결과 화면에서 이름이 \"Return to Main\"인 버튼을 찾아 씀")]
    [SerializeField] private GameObject returnButton;
    [Tooltip("돌아가기 버튼과 같이 보이고 숨는 다시 뽑기 버튼")]
    [SerializeField] private GameObject repullButton;
    [Tooltip("비워두면 \"Rank_Text\"의 한글 폰트를 빌려 씀")]
    [SerializeField] private TMP_Text fontSource;
    [SerializeField] private string nextHint = "화면을 클릭하면 다음 유닛  ({0} / {1})";
    [SerializeField] private float nextLightSize = 1.4f;
    [SerializeField] private float nextShake = 10f;
    [SerializeField] private Color trashLight = new Color(0.8f, 0.8f, 0.8f);
    [SerializeField] private Color normalLight = new Color(1f, 0.97f, 0.85f);
    [SerializeField] private Color rareLight = new Color(0.78f, 0.55f, 1f);
    [SerializeField] private Color hiddenLight = new Color(1f, 0.84f, 0.3f);

    [Header("HIDDEN (빛이 나오기 전에 금색 큰 글자가 뜸)")]
    [Tooltip("켜면 10번 중 한 번(순서는 랜덤)은 무조건 HIDDEN 유닛이 나온다 (확인용, 끝나면 꼭 끄기)")]
    [SerializeField] private bool forceHiddenForTest;
    [Tooltip("HIDDEN 강제 뽑기에 쓰는 캐릭터 목록. 비워두면 불러와진 목록을 찾아 씀")]
    [SerializeField] private CharacterDataSoList characterList;

    [Header("10개 연출 (압축 해제 창 10개 + 파일 10개)")]
    [Tooltip("비워두면 이름이 \"UnzipPanel_UI\"인 압축 해제 창을 찾아 씀")]
    [SerializeField] private RectTransform unzipWindow;
    [Tooltip("비워두면 cutfilevfxvisual 옆에 있는, 그림+버튼이 달린 파일(클릭해서 깨는 파일)을 찾아 씀")]
    [SerializeField] private RectTransform mainFile;
    [SerializeField] private Gacha10Spread spread = new();

    private Dictionary<Type, IGachaModule> _moduleDict = new();

    private IGachaModule _currentModule;

    private TaskCompletionSource<bool> firstClickSource;

    private TaskCompletionSource<bool> finshThevfx0010;

    private TaskCompletionSource<bool> finshThevfx0030;

    private TaskCompletionSource<bool> wizardConfirmSource;

    private TaskCompletionSource<bool> nextClickSource;

    private CharacterDataSO currentCharacterData;

    private readonly List<CharacterDataSO> _results = new();

    private bool isFristClick = false;

    private bool isLastClick = false;

    private int clickcount = 0;

    private RectTransform _clickArea;
    private TextMeshProUGUI _hintText;

    private int _forcedHiddenNumber = -1;   // 테스트로 HIDDEN을 강제할 순번 (1~drawCount), 없으면 -1
    private GameObject _levelUpObject;      // 결과 화면 "레벨업!!"
    private TMP_Text _levelUpText;
    private string _levelUpOriginalText;    // 씬에 적힌 원래 레벨업 글자 (무지개색 통통 튀는 한국어)
    private GameObject _newObject;          // 결과 화면 "NEW"

    public IReadOnlyList<CharacterDataSO> Results => _results;

    // 플레이를 끈 뒤 멈춘 연출의 뒷부분이 이어서 실행되면 편집 모드 씬을 건드리므로 바로 멈춘다
    private bool Stopped => this == null || !Application.isPlaying;

    private void Awake()
    {
        Init();

        //연출(흔들림, 빛, 흰 화면 등)을 깔 캔버스 연결
        GachaPresentationFx.Instance.Bind(cutfilevfxvisual != null ? cutfilevfxvisual.transform : null);
    }

    private void Start()
    {
        ShowGachaAsync();
    }

    private void Init()
    {
        _moduleDict = GetComponentsInChildren<IGachaModule>().ToDictionary(module => module.GetType(), module => module);
        _currentModule = _moduleDict[typeof(GachaArchiveRevealModule)];

        firstClickSource = new TaskCompletionSource<bool>();
        finshThevfx0010 = new TaskCompletionSource<bool>();
        finshThevfx0030 = new TaskCompletionSource<bool>();
        wizardConfirmSource = new TaskCompletionSource<bool>();

        if (returnButton == null) returnButton = FindInactive("Return to Main")?.gameObject;
        if (fontSource == null) fontSource = FindInactive("Rank_Text")?.GetComponent<TMP_Text>();

        _levelUpObject = FindInactive("Level_Up")?.gameObject;
        _levelUpText = _levelUpObject != null ? _levelUpObject.GetComponent<TMP_Text>() : null;
        _levelUpOriginalText = Gacha_probability_Manger.GetOriginalText(_levelUpText);
        _newObject = FindInactive("NewText")?.gameObject;
        if (characterList == null) characterList = Resources.FindObjectsOfTypeAll<CharacterDataSoList>().FirstOrDefault();
        if (forceHiddenForTest) _forcedHiddenNumber = UnityEngine.Random.Range(1, drawCount + 1);

        if (unzipWindow == null) unzipWindow = FindInactive("UnzipPanel_UI") as RectTransform;
        if (mainFile == null) mainFile = FindMainFile();
        if (unzipWindow == null) Debug.LogWarning("[Gacha10Owner] 압축 해제 창(UnzipPanel_UI)을 찾지 못해 창 10개 연출을 건너뜁니다.", this);
        if (mainFile == null) Debug.LogWarning("[Gacha10Owner] 깨는 파일을 찾지 못해 파일 10개 연출을 건너뜁니다. 인스펙터의 Main File을 채워주세요.", this);
        spread ??= new Gacha10Spread();
    }

    // 깨는 파일 = 깨진 파일 이미지(cutfilevfxvisual)와 같은 부모 아래에서 그림과 버튼이 함께 달린 오브젝트
    private RectTransform FindMainFile()
    {
        if (cutfilevfxvisual == null || cutfilevfxvisual.transform.parent == null) return null;
        foreach (Transform sibling in cutfilevfxvisual.transform.parent)
        {
            if (sibling.GetComponent<Button>() != null && sibling.GetComponent<Image>() != null)
                return sibling as RectTransform;
        }
        return null;
    }

    #region 모듈 (GachaOwner와 같은 방식)

    public void InitModule<T>()
    {
        if (!Application.isPlaying) return;

        if (_currentModule is not IGachaEnterModule initmodule)
            throw new OperationCanceledException("지금 접근한 모듈은 진입점이 존재하지 않는 모듈입니다.");

        initmodule.Init();
        initmodule.Enter();
    }

    public void PlayModule<T>()
    {
        if (!Application.isPlaying) return;

        if (_currentModule is not IGachaPlayModule playmodule)
            throw new OperationCanceledException("지금 접근한 모듈은 실행점이 존재하지 않는 모듈입니다.");

        playmodule.Play();
    }

    public void MarkModule<T>()
    {
        if (!Application.isPlaying) return;

        if (_currentModule is not IGachaMarkModule markmodule)
            throw new InvalidOperationException("지금 접근한 모듈은 표시점이 존재하지 않는 모듈입니다.");

        markmodule.Mark(currentCharacterData);
    }

    public void ChangeModule<T>()
    {
        if (!Application.isPlaying) return;

        if (!_moduleDict.TryGetValue(typeof(T), out var nextmodule))
            throw new OperationCanceledException("지금 접근한 모듈은 현제 등록되어 있지 않는 모듈입니다.");

        if (nextmodule is not IGachaEnterModule entermodule)
            throw new OperationCanceledException("지금 접근한 모듈은 진입점이 존재하지 않는 모듈입니다.");

        if (ReferenceEquals(_currentModule, nextmodule))
            return;

        if (_currentModule is not null)
        {
            if (_currentModule is not IGachaExitModule exitmodule)
                throw new OperationCanceledException("지금 접근한 모듈은 종료점이 존재하지 않는 모듈입니다.");

            exitmodule.Exit();
        }

        _currentModule = nextmodule;

        entermodule.Init();
        entermodule.Enter();
    }

    #endregion

    #region 1번째 유닛: 1회 뽑기와 같은 연출

    async Task ShowArchiveAsync()
    {
        //-------------------[뽑기 시작]---------------------
        InitModule<GachaArchiveRevealModule>();
        RYU.Script.Sound.GameSound.Play(lib => lib.gachaStart);

        //파일 이름 초기화하기
        GachaFileTextManger.Instance.NameFileTitle();

        //1번째 유닛 뽑기
        currentCharacterData = SelectUnit(1);

        //파일 내려가는 연출
        PlayModule<GachaArchiveRevealModule>();

        //파일 클릭 대기 → 압축 풀기 마법사 확인 대기
        await firstClickSource.Task;
        if (Stopped) return;
        ChangeModule<GachaUnzipWizardModule>();
        await wizardConfirmSource.Task;
        if (Stopped) return;

        ChangeModule<GachaFileSelectionMoudule>();
    }

    async Task ShowFielAsync()
    {
        //압축해제 창이 내려오기 전(창 속 새가 날기 전)에 나머지 9개 창을 꺼둔 채로 미리 복사
        spread.PrepareWindows(unzipWindow);

        //압축해제 창이 내려온 뒤 압축 해제 진행
        await finshThevfx0010.Task;
        if (Stopped) return;
        PlayModule<GachaFileSelectionMoudule>();
        //원본 창 뒤로 나머지 창들이 계단처럼 겹쳐 뜨고 각자 압축 해제
        spread.ShowWindows(unzipWindow, RootCanvas());

        await Task.Delay(1500);
        if (Stopped) return;

        //압축 해제 끝 → 창들이 닫히고, 깨는 파일 1개가 앞에 날아오고 나머지 9개는 양옆 뒤로 퍼짐
        spread.CloseWindows();
        spread.SpawnFiles(mainFile, RootCanvas()); //파일이 날아가기 전 제자리 기준으로 배치
        ChangeModule<GachaResultDisplayMoudule>();
    }

    async Task InteractioFielAsync()
    {
        //파일을 다 깰 때까지 대기
        await finshThevfx0030.Task;
        if (Stopped) return;

        //HIDDEN이면 흰 화면 전에 금색 큰 글자부터
        GachaHiddenSequence hidden = await PlayHiddenTitleIfNeeded(currentCharacterData);
        if (Stopped) return;

        //화면이 완전히 하얘진 다음에 결과 화면으로 교체 (흰색이 걷히는 건 결과 모듈에서)
        await GachaPresentationFx.Instance.FadeWhiteIn();
        if (Stopped) return;
        if (hidden != null) hidden.ClearTitle();

        //결과 화면 모듈이 Init 때 켜져 있는 것만 보여주므로, 돌아가기 버튼은 마지막 유닛에서만 켠다
        SetReturnButton(drawCount <= 1);
        ChangeModule<GachaRealResultDisplayMoudule>();
    }

    #endregion

    #region 2~10번째 유닛: 클릭 → 빛 → 결과

    private async Task ShowRestAsync()
    {
        for (int number = 2; number <= drawCount; number++)
        {
            await WaitNextClickAsync(number);
            if (Stopped) return;

            bool ok = await RevealNextAsync(number, number == drawCount);
            if (Stopped || !ok) return;
        }
    }

    private async Task WaitNextClickAsync(int number)
    {
        //결과가 다 나오기 전에 넘어가지 않도록 잠깐 기다렸다가 클릭을 받는다
        await Task.Delay(Mathf.Max(1, (int)(revealLockTime * 1000f)));
        if (Stopped) return;

        nextClickSource = new TaskCompletionSource<bool>();
        ShowClickArea(number);
        await nextClickSource.Task;
        HideClickArea();
    }

    // 다음 유닛을 뽑아서 빛과 함께 보여준다. 뽑기에 실패하면 false
    private async Task<bool> RevealNextAsync(int number, bool isLast)
    {
        CharacterDataSO next = SelectUnit(number);
        if (next == null)
        {
            Debug.LogWarning("[Gacha10Owner] 다음 유닛을 뽑지 못했습니다. 캐릭터 가중치(Weight)를 확인하세요.", this);
            return false;
        }
        currentCharacterData = next;
        _results.Add(next);

        //HIDDEN이면 빛이 나오기 전에 금색 큰 글자부터
        GachaHiddenSequence hidden = await PlayHiddenTitleIfNeeded(next);
        if (Stopped) return false;

        //앞 연출 없이 빛만 터지고 흰 화면으로 바뀜
        GachaPresentationFx fx = GachaPresentationFx.Instance;
        fx.PlayLightBurst(ScreenCenter(), LightColor(next.charcterRank), nextLightSize);
        fx.ShakeScreen(nextShake, 0.25f);
        await fx.FadeWhiteIn();
        if (Stopped) return false;
        if (hidden != null) hidden.ClearTitle(); //흰 화면 뒤에서 큰 글자 치움

        //흰 화면 뒤에서 결과 화면을 다음 유닛으로 다시 채움 (흰색이 걷히면서 글자들이 다시 튀어나옴)
        SetReturnButton(isLast);
        if (_currentModule is IGachaEnterModule result)
        {
            result.Init();
            result.Enter();
        }
        MarkModule<GachaRealResultDisplayMoudule>();
        return true;
    }

    #endregion

    #region 유닛 뽑기 / HIDDEN

    // number번째 유닛을 뽑는다. 테스트로 HIDDEN을 강제한 순번이면 HIDDEN을 뽑는다.
    private CharacterDataSO SelectUnit(int number)
    {
        Gacha_probability_Manger probability = Gacha_probability_Manger.instance;
        probability.Init(); //가중치 다시 계산 + NEW/레벨업 글자 끔

        if (number == _forcedHiddenNumber)
        {
            CharacterDataSO forced = SelectForcedHidden();
            if (forced != null) return forced;
            Debug.LogWarning("[Gacha10Owner] HIDDEN 등급 캐릭터를 찾지 못해 평소처럼 뽑습니다.", this);
        }
        return probability.SelectCharacter();
    }

    // 테스트 전용: 확률과 상관없이 HIDDEN 캐릭터를 뽑는다.
    // Gacha_probability_Manger.SelectCharacter가 하는 일(중복이면 레벨업 + "레벨업!!", 처음이면 "NEW", 보유 목록 추가)을 같은 순서로 한다.
    private CharacterDataSO SelectForcedHidden()
    {
        if (characterList == null || characterList.charcterDatas == null) return null;

        int index = Array.FindIndex(characterList.charcterDatas, c => c != null && c.charcterRank == CharcterRank.HIDDEN);
        if (index < 0) return null;

        CharacterDataSO data = characterList.charcterDatas[index];
        CharacterDataSO[] owned = characterList.currentCharacter ?? Array.Empty<CharacterDataSO>();
        if (owned.Contains(data))
        {
            bool upgraded = true;
            if (PowerUpManger.instance != null)
            {
                PowerUpManger.instance.ChageNumberCharacter(index);
                upgraded = PowerUpManger.instance.TryLevelPowerUp();
            }
            if (_levelUpText != null) _levelUpText.text = upgraded ? _levelUpOriginalText : "MAX LEVEL";
            if (_levelUpObject != null) _levelUpObject.SetActive(true);
        }
        else if (_newObject != null)
        {
            _newObject.SetActive(true);
        }

        characterList.currentCharacter = owned.Append(data).Distinct().ToArray();
        return data;
    }

    private static bool IsHidden(CharacterDataSO data) => data != null && data.charcterRank == CharcterRank.HIDDEN;

    // HIDDEN이면 금색 큰 글자를 띄우고, 나중에 치울 수 있게 연출 객체를 돌려준다 (HIDDEN이 아니면 null)
    private async Task<GachaHiddenSequence> PlayHiddenTitleIfNeeded(CharacterDataSO data)
    {
        if (!IsHidden(data)) return null;

        GachaHiddenSequence hidden = GachaHiddenSequence.Instance;
        if (hidden == null) return null;

        await hidden.PlayTitleOnlyAsync();
        return hidden;
    }

    #endregion

    #region 화면

    // 화면 가운데 (최상위 캔버스의 중심)
    private Vector3 ScreenCenter()
    {
        Canvas canvas = RootCanvas();
        return canvas != null ? canvas.transform.position : Vector3.zero;
    }

    private Canvas RootCanvas()
    {
        Canvas canvas = cutfilevfxvisual != null ? cutfilevfxvisual.GetComponentInParent<Canvas>(true) : FindAnyObjectByType<Canvas>();
        return canvas != null ? canvas.rootCanvas : null;
    }

    private Color LightColor(CharcterRank rank) => rank switch
    {
        CharcterRank.TRASH => trashLight,
        CharcterRank.RARE => rareLight,
        CharcterRank.HIDDEN => hiddenLight,
        _ => normalLight
    };

    private void SetReturnButton(bool visible)
    {
        if (returnButton != null) returnButton.SetActive(visible);
        if (repullButton != null) repullButton.SetActive(visible);
    }

    #endregion

    #region 다음 유닛 클릭 영역

    // 결과 화면 위를 덮는 투명한 클릭 영역 + 안내 글자
    private void ShowClickArea(int number)
    {
        if (_clickArea == null) CreateClickArea();
        if (_clickArea == null)
        {
            //캔버스를 못 찾았으면 클릭 없이 바로 넘어감
            nextClickSource.TrySetResult(true);
            return;
        }

        _hintText.text = string.Format(nextHint, number, drawCount);
        _clickArea.gameObject.SetActive(true);
        _clickArea.SetAsLastSibling();
    }

    private void HideClickArea()
    {
        if (_clickArea != null) _clickArea.gameObject.SetActive(false);
    }

    private void CreateClickArea()
    {
        Canvas canvas = RootCanvas();
        if (canvas == null)
        {
            Debug.LogWarning("[Gacha10Owner] 클릭 영역을 깔 Canvas를 찾지 못했습니다.", this);
            return;
        }
        Transform root = canvas.transform;
        GachaPresentationFx.RemoveStaleOverlay(root, "Gacha10_ClickArea");

        var area = new GameObject("Gacha10_ClickArea", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        _clickArea = (RectTransform)area.transform;
        _clickArea.SetParent(root, false);
        _clickArea.anchorMin = Vector2.zero;
        _clickArea.anchorMax = Vector2.one;
        _clickArea.offsetMin = Vector2.zero;
        _clickArea.offsetMax = Vector2.zero;

        Image image = area.GetComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0f); //투명하지만 클릭은 받음
        Button button = area.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(() => nextClickSource?.TrySetResult(true));

        var hint = new GameObject("Hint", typeof(RectTransform));
        var hintRect = (RectTransform)hint.transform;
        hintRect.SetParent(_clickArea, false);
        hintRect.anchorMin = new Vector2(0f, 0f);
        hintRect.anchorMax = new Vector2(1f, 0f);
        hintRect.pivot = new Vector2(0.5f, 0f);
        hintRect.anchoredPosition = new Vector2(0f, 90f);
        hintRect.sizeDelta = new Vector2(0f, 60f);

        _hintText = hint.AddComponent<TextMeshProUGUI>();
        if (fontSource != null) _hintText.font = fontSource.font;
        _hintText.fontSize = 36f;
        _hintText.color = Color.white;
        _hintText.alignment = TextAlignmentOptions.Center;
        _hintText.textWrappingMode = TextWrappingModes.NoWrap;
        _hintText.raycastTarget = false;
        _hintText.outlineWidth = 0.2f;
        _hintText.outlineColor = new Color(0.24f, 0.27f, 0.31f);

        area.SetActive(false);
    }

    #endregion

    public async void ShowGachaAsync()
    {
        await ShowArchiveAsync();
        if (Stopped) return;
        await ShowFielAsync();
        if (Stopped) return;
        await InteractioFielAsync();
        if (Stopped) return;

        //1번째 유닛 결과 표시
        _results.Add(currentCharacterData);
        MarkModule<GachaRealResultDisplayMoudule>();

        await ShowRestAsync();
    }

    #region 씬의 버튼·MMF 이벤트가 부르는 함수 (GachaOwner와 같은 이름)

    public void OnFristClickAsync()
    {
        if (isFristClick) return;
        isFristClick = true;
        firstClickSource?.TrySetResult(true);
    }

    public void OnWizardConfirm()
    {
        wizardConfirmSource?.TrySetResult(true);
    }

    public void OnEndVfxAsync()
    {
        finshThevfx0010?.TrySetResult(true);
    }

    public void OnFinshedAsync()
    {
        finshThevfx0030?.TrySetResult(true);
    }

    public void OnLastClickAsync()
    {
        if (isLastClick) return;
        clickcount++;
        material.SetFloat("_VibrateOffset", clickcount * 5);
        if (clickcount == ClicksToBreak)
        {
            clickcount = 0;
            cutfilevfxvisual.SetActive(true);
            vfx0040.PlayFeedbacks();
            isLastClick = true;
            material.SetFloat("_VibrateOffset", 0);

            //깨질 때: 강한 흔들림 + 파일 위치에서 빛 + 어두워진 가장자리 풀림
            GachaPresentationFx.Instance.PlayBreak(cutfilevfxvisual.transform);
            //뒤의 장식 파일 9개는 사라지고 깨지는 파일에만 시선
            spread.HideFiles();
            return;
        }

        //클릭마다: 화면 흔들림 + 가장자리 조금씩 더 어두워짐
        GachaPresentationFx.Instance.PlayClickHit(clickcount, ClicksToBreak);
    }

    #endregion

    // 꺼져 있는 오브젝트도 이름으로 찾음
    private static Transform FindInactive(string objectName)
    {
        foreach (Transform t in FindObjectsByType<Transform>(FindObjectsInactive.Include))
            if (t.name == objectName) return t;
        return null;
    }
}
