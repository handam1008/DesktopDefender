using System;
using System.Collections.Generic;
using DG.Tweening;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// 10회 뽑기 전용 "10개" 연출 (Gacha10Owner가 인스펙터 값과 함께 갖고 쓰는 묶음)
//  1. 압축 해제 창 10개: 원본 창 뒤로 복사 창 9개가 계단처럼 겹쳐 뜨고, 창마다 진행바가 다른 속도로 차고 새가 난다
//  2. 파일 10개: 깨는 진짜 파일 1개는 가운데 앞(원래 색), 나머지 9개는 양옆·뒤로 갈수록 작고 어둡게 배치
// 복사 창·장식 파일은 클릭을 막고(진짜 창·파일만 동작), 연출이 끝나면 스스로 지워진다.
[Serializable]
public class Gacha10Spread
{
    [Header("압축 해제 창 10개")]
    [Min(1)] public int windowCount = 10;
    [Tooltip("창이 하나씩 뒤로 겹쳐 쌓이는 방향과 간격 (캔버스 픽셀)")]
    public Vector2 windowStep = new Vector2(-40f, 30f);
    [Tooltip("복사 창이 하나씩 튀어나오는 간격(초)")]
    public float windowPopInterval = 0.06f;
    [Tooltip("복사 창 진행바 한 칸이 차는 시간(초). 창마다 이 범위에서 랜덤")]
    public Vector2 windowSegmentTime = new Vector2(0.02f, 0.04f);

    [Header("파일 10개 (진짜 파일 1개 + 뒤 장식 파일)")]
    [Min(1)] public int fileCount = 10;
    [Tooltip("진짜 파일 중심에서 가장 가까운 옆 파일 중심까지 거리 (캔버스 픽셀)")]
    public float fileFirstGap = 300f;
    [Tooltip("옆 파일끼리의 간격 (캔버스 픽셀). 화면을 넘으면 자동으로 좁힘")]
    public float fileSpacing = 170f;
    [Tooltip("한 칸 뒤로 갈 때마다 올라가는 높이 (캔버스 픽셀)")]
    public float fileRise = 40f;
    [Tooltip("개수가 홀수라 가운데 뒤에 놓이는 파일의 높이 (캔버스 픽셀)")]
    public float centerBackRise = 260f;
    [Tooltip("가장 가까운 장식 파일 크기 (진짜 파일 = 1)")]
    public float nearScale = 0.78f;
    [Tooltip("한 칸 뒤로 갈 때마다 줄어드는 크기")]
    public float scaleStep = 0.1f;
    [Tooltip("가장 가까운 장식 파일 밝기 (진짜 파일 = 1)")]
    [Range(0f, 1f)] public float nearBrightness = 0.7f;
    [Tooltip("한 칸 뒤로 갈 때마다 어두워지는 정도")]
    [Range(0f, 1f)] public float brightnessStep = 0.1f;
    [Tooltip("진짜 파일이 날아오기 시작한 뒤 장식 파일이 뒤에서 퍼져 나오기까지(초)")]
    public float fileAppearDelay = 0.55f;
    public float fileAppearTime = 0.35f;

    private const float ScreenMargin = 20f;

    [NonSerialized] private List<RectTransform> _windows;
    [NonSerialized] private List<Image> _files;
    private List<RectTransform> Windows => _windows ??= new List<RectTransform>();
    private List<Image> Files => _files ??= new List<Image>();

    #region 압축 해제 창

    // 원본 창이 내려오기 전(새가 날기 전)에 꺼둔 복사 창을 미리 만든다.
    // 창이 다 내려온 뒤에 복사하면 원본 새가 날아가는 도중 위치까지 복사되므로 미리 만든다.
    public void PrepareWindows(RectTransform original)
    {
        if (!Application.isPlaying) return; //편집 모드에서는 아무것도 만들거나 지우지 않음
        ClearWindows();
        if (original == null) return;

        // 먼 창부터 원본 바로 앞 순서에 끼워 넣음 → 원본이 맨 앞, 가까운 창일수록 앞에 그려짐
        for (int k = windowCount - 1; k >= 1; k--)
        {
            RectTransform clone = Object.Instantiate(original, original.parent);
            clone.gameObject.SetActive(false);
            clone.name = $"{original.name}_Copy{k}";
            clone.SetSiblingIndex(original.GetSiblingIndex());

            //복사 창은 보기만: 버튼 끄고 클릭이 통과하게
            foreach (Selectable selectable in clone.GetComponentsInChildren<Selectable>(true))
                selectable.enabled = false;
            CanvasGroup group = clone.GetComponent<CanvasGroup>();
            if (group == null) group = clone.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            Windows.Add(clone);
        }
    }

    // 원본 창이 자리를 잡은 뒤 호출: 복사 창들을 원본 뒤로 계단처럼 띄운다
    public void ShowWindows(RectTransform original, Canvas rootCanvas)
    {
        if (original == null || rootCanvas == null || !Application.isPlaying) return;

        Vector3 step = rootCanvas.transform.TransformVector(new Vector3(windowStep.x, windowStep.y, 0f));
        Vector3 baseScale = original.localScale;
        int count = Windows.Count;
        for (int i = 0; i < count; i++)
        {
            RectTransform clone = Windows[i];
            if (clone == null) continue;
            int k = count - i; //원본에서 몇 칸 뒤인지 (리스트는 먼 창부터)

            clone.position = original.position + step * k;
            clone.localRotation = original.localRotation;
            clone.localScale = Vector3.zero;
            clone.gameObject.SetActive(true);

            //원본 가까운 창부터 차례로 튀어나옴
            float delay = (k - 1) * windowPopInterval;
            clone.DOScale(baseScale, 0.18f).SetDelay(delay).SetEase(Ease.OutBack).SetLink(clone.gameObject);

            FillProgress(clone, delay + 0.1f);
            PlayBird(clone, delay + 0.1f + UnityEngine.Random.Range(0f, 0.3f));
        }
    }

    // 복사 창들을 원본처럼 튕기며 닫고 지운다 (원본 창은 기존 모듈이 닫음)
    public void CloseWindows()
    {
        if (!Application.isPlaying) return;
        GachaPresentationFx fx = GachaPresentationFx.Instance;
        int count = Windows.Count;
        for (int i = 0; i < count; i++)
        {
            RectTransform window = Windows[i];
            if (window == null) continue;
            GameObject go = window.gameObject;
            int k = count - i;

            //가까운 창부터 차례로 닫힘
            DOVirtual.DelayedCall((k - 1) * 0.03f, () =>
            {
                if (go == null || !Application.isPlaying) return;
                if (fx != null) _ = fx.PlayWindowBounceOut(go.transform);
                else go.SetActive(false);
            }).SetLink(go);
            Object.Destroy(go, 1f);
        }
        Windows.Clear();
    }

    private void ClearWindows()
    {
        foreach (RectTransform window in Windows)
            if (window != null) Object.Destroy(window.gameObject);
        Windows.Clear();
    }

    // 복사 창의 진행바(Progress Segments의 칸들)를 창마다 다른 속도로 채움
    private void FillProgress(RectTransform window, float delay)
    {
        Transform segments = FindDeep(window, "Progress Segments");
        if (segments == null) return;

        foreach (Transform segment in segments) segment.gameObject.SetActive(false);

        float interval = UnityEngine.Random.Range(windowSegmentTime.x, Mathf.Max(windowSegmentTime.x, windowSegmentTime.y));
        Sequence seq = DOTween.Sequence().SetLink(window.gameObject).AppendInterval(delay);
        foreach (Transform segment in segments)
        {
            GameObject s = segment.gameObject;
            seq.AppendInterval(interval).AppendCallback(() => { if (s != null) s.SetActive(true); });
        }
    }

    // 복사 창 안의 새(MMF)도 날게 함
    private static void PlayBird(RectTransform window, float delay)
    {
        MMF_Player bird = window.GetComponentInChildren<MMF_Player>(true);
        if (bird == null) return;
        DOVirtual.DelayedCall(delay, () =>
        {
            if (bird == null || !Application.isPlaying) return;
            bird.Initialization();
            bird.PlayFeedbacks();
        }).SetLink(window.gameObject);
    }

    #endregion

    #region 파일 10개

    // 진짜 파일이 날아오기 전(제자리에 있을 때) 호출: 진짜 파일 뒤에 장식 파일을 만들고,
    // 진짜 파일이 날아와 자리 잡을 즈음 뒤에서 양옆으로 퍼져 나오게 한다.
    public void SpawnFiles(RectTransform mainFile, Canvas rootCanvas)
    {
        if (!Application.isPlaying) return; //편집 모드에서는 아무것도 만들거나 지우지 않음
        ClearFiles();
        if (mainFile == null || rootCanvas == null) return;

        Image mainImage = mainFile.GetComponent<Image>();
        if (mainImage == null)
        {
            Debug.LogWarning($"[Gacha10Spread] '{mainFile.name}'에 Image가 없어 파일 10개 연출을 건너뜁니다.", mainFile);
            return;
        }

        // 슬롯: 양옆으로 한 쌍씩(깊이 1, 2, ...), 장식 개수가 홀수면 가운데 뒤에 하나 더.
        // 먼 것부터 만들어야 뒤에 그려진다.
        int decoys = Mathf.Max(0, fileCount - 1);
        int pairs = decoys / 2;
        var slots = new List<(float x, float y, int depth)>();
        if (decoys % 2 == 1) slots.Add((0f, centerBackRise, pairs + 1));
        for (int d = pairs; d >= 1; d--)
        {
            float x = fileFirstGap + fileSpacing * (d - 1);
            slots.Add((-x, fileRise * d, d));
            slots.Add((x, fileRise * d, d));
        }

        // 가장 바깥 파일이 화면 밖으로 나가면 가로 간격을 줄임
        Transform canvasTransform = rootCanvas.transform;
        float canvasHalf = ((RectTransform)canvasTransform).rect.width * 0.5f;
        float mainHalf = mainFile.rect.width * 0.5f * Mathf.Abs(mainFile.lossyScale.x / canvasTransform.lossyScale.x);
        float squeeze = 1f;
        if (pairs > 0)
        {
            float outerX = fileFirstGap + fileSpacing * (pairs - 1);
            float outerHalf = mainHalf * DecoyScale(pairs);
            float room = canvasHalf - ScreenMargin - outerHalf;
            if (outerX > room && outerX > 0f) squeeze = Mathf.Max(0.3f, room / outerX);
        }

        Vector3 home = mainFile.position;
        Vector3 homeScale = mainFile.localScale;
        for (int i = 0; i < slots.Count; i++)
        {
            (float x, float y, int depth) = slots[i];
            float scale = DecoyScale(depth);
            float brightness = Mathf.Clamp01(nearBrightness - brightnessStep * (depth - 1));
            Vector3 target = home + canvasTransform.TransformVector(new Vector3(x * squeeze, y, 0f));
            Vector3 fullScale = homeScale * scale;
            Vector3 startScale = fullScale * 0.4f;

            Image decoy = CreateDecoy(mainFile, mainImage, i);
            RectTransform rt = decoy.rectTransform;
            rt.position = home;
            rt.localScale = startScale;
            decoy.color = new Color(brightness, brightness, brightness, 0f);

            //진짜 파일 뒤에서 작게 시작해 자기 자리로 퍼져 나감 (가까운 것부터)
            DOVirtual.Float(0f, 1f, fileAppearTime, k =>
                {
                    if (rt == null) return;
                    rt.position = Vector3.LerpUnclamped(home, target, k);
                    rt.localScale = Vector3.LerpUnclamped(startScale, fullScale, k);
                    decoy.color = new Color(brightness, brightness, brightness, Mathf.Clamp01(k));
                })
                .SetDelay(fileAppearDelay + depth * 0.04f)
                .SetEase(Ease.OutCubic)
                .SetTarget(rt)
                .SetLink(rt.gameObject);

            Files.Add(decoy);
        }
    }

    // 진짜 파일이 깨질 때 호출: 장식 파일들이 작아지며 사라짐 → 깨지는 파일에만 시선
    public void HideFiles()
    {
        if (!Application.isPlaying) return;
        foreach (Image decoy in Files)
        {
            if (decoy == null) continue;
            RectTransform rt = decoy.rectTransform;
            DOTween.Kill(rt); //아직 퍼져 나오는 중이면 멈춤
            Color start = decoy.color;
            Vector3 scale = rt.localScale;
            DOVirtual.Float(0f, 1f, 0.25f, k =>
                {
                    if (rt == null) return;
                    rt.localScale = Vector3.LerpUnclamped(scale, scale * 0.8f, k);
                    decoy.color = new Color(start.r, start.g, start.b, start.a * (1f - k));
                })
                .SetEase(Ease.InQuad)
                .SetTarget(rt)
                .SetLink(rt.gameObject);
            Object.Destroy(rt.gameObject, 0.3f);
        }
        Files.Clear();
    }

    private void ClearFiles()
    {
        foreach (Image decoy in Files)
            if (decoy != null) Object.Destroy(decoy.gameObject);
        Files.Clear();
    }

    private float DecoyScale(int depth) => Mathf.Max(0.3f, nearScale - scaleStep * (depth - 1));

    // 진짜 파일과 같은 그림만 있는 장식 파일 (버튼·흔들림 머티리얼·MMF 없음)
    private static Image CreateDecoy(RectTransform mainFile, Image mainImage, int index)
    {
        var go = new GameObject($"DecoyFile{index}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(mainFile.parent, false);
        rt.SetSiblingIndex(mainFile.GetSiblingIndex()); //진짜 파일 바로 뒤 (먼저 만든 것일수록 더 뒤)
        rt.anchorMin = mainFile.anchorMin;
        rt.anchorMax = mainFile.anchorMax;
        rt.pivot = mainFile.pivot;
        rt.sizeDelta = mainFile.sizeDelta;
        rt.localRotation = mainFile.localRotation;

        Image image = go.GetComponent<Image>();
        image.sprite = mainImage.sprite;
        image.type = mainImage.type;
        image.preserveAspect = mainImage.preserveAspect;
        image.raycastTarget = false; //진짜 파일 클릭을 막지 않게
        return image;
    }

    #endregion

    // 이름으로 자식 찾기 (깊이 상관없이, 꺼진 것 포함)
    private static Transform FindDeep(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }
}
