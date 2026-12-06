using RYU.Script.Apps;
using RYU.Script.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    //게임을 켜고 메인 화면에 처음 들어오면 Mac·Linux가 보낸 '공동 보안 업데이트' 설치 창을 띄운다.
    //설치를 누르기 전까지 바탕화면 배경음과 튜토리얼을 멈춰 두고, 누르면 둘 다 시작한다
    public class InstallWizard : MonoBehaviour
    {
        [SerializeField] private BgmPlayer desktopBgm;
        [SerializeField] private TutorialFlow tutorialFlow;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Sprite titleBar;
        [SerializeField] private Sprite xpLogo;
        [SerializeField] private Sprite macIcon;
        [SerializeField] private Sprite tuxIcon;

        private const float W = 1000f;
        private const float H = 520f;
        private static readonly Color Dark = new(0.25f, 0.25f, 0.25f);
        private static readonly Color Face = new(0.83137f, 0.81569f, 0.78431f);
        private static readonly Color Ink = new(0.1f, 0.1f, 0.1f);
        private static readonly Color SideBlue = new(0.133f, 0.357f, 0.741f);

        //메인 씬을 다시 불러와도(가챠에서 돌아올 때 등) 게임을 켠 뒤 한 번만 띄운다
        private static bool _shown;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetShown() => _shown = false;

        private GameObject _canvas;

        //다른 컴포넌트의 Start보다 먼저 꺼야 배경음과 튜토리얼이 시작되지 않는다
        private void Awake()
        {
            if (_shown) return;
            _shown = true;
            desktopBgm.enabled = false;
            tutorialFlow.enabled = false;
            Build();
        }

        private void Install()
        {
            Destroy(_canvas);
            desktopBgm.enabled = true;
            tutorialFlow.enabled = true;
        }

        private void Build()
        {
            _canvas = new GameObject("Install Wizard Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _canvas.transform.SetParent(transform, false);
            var canvas = _canvas.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;
            var scaler = _canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            //창 밖 바탕화면을 누르지 못하게 막는 투명판
            RectTransform blocker = Box(_canvas.transform, "Blocker", Color.clear, 0, 0, 0, 0);
            blocker.anchorMin = Vector2.zero;
            blocker.anchorMax = Vector2.one;
            blocker.pivot = new Vector2(0.5f, 0.5f);

            //기존 XP 창(압축 해제 창)과 같은 테두리: 어두운 바깥선, 흰 안쪽 밝은 선, 회색 본문
            RectTransform frame = Box(blocker, "Install Wizard", Dark, 0, 0, W, H);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
            Box(frame, "Frame Highlight", Color.white, 0, 0, W - 2, H - 2);
            Box(frame, "Window Body", Face, 2, -2, W - 6, H - 6);

            Image bar = Box(frame, "Title Bar", Color.white, 2, -2, W - 10, 32).GetComponent<Image>();
            bar.sprite = titleBar;
            Label(bar.transform, "공동 보안 업데이트 — 설치 마법사", 10, 0, W - 70, 32, 22, Color.white, FontStyles.Bold);

            Button close = BevelButton(frame, "Close Button", "×", W - 41, -4, 26, 24, 21);
            close.onClick.AddListener(() => GameSound.Play(l => l.error));

            Box(frame, "Side", SideBlue, 2, -34, 230, H - 36);
            Icon(frame, "XP Logo", xpLogo, 42, -210, 150, 132);

            //두 스프라이트 모두 그림 둘레가 비어 있어서, 보이는 부분이 y -50~-120에 맞도록 칸을 잡는다
            Icon(frame, "Mac", macIcon, 270, 23, 90, 143);
            Icon(frame, "Linux", tuxIcon, 340, -17, 140, 140);
            Label(frame, "보낸 사람: Mac · Linux", 480, -65, 480, 40, 26, Ink, FontStyles.Bold);

            Label(frame, "“XP, 우리가 준비한 선물이야.”", 280, -180, 690, 48, 34, Ink, FontStyles.Bold);
            Label(frame, "안전한 사용을 위해 업데이트를 설치하세요.", 280, -248, 690, 36, 24, Ink, FontStyles.Normal);
            Label(frame, "공동 보안 업데이트.exe", 280, -310, 690, 34, 22, new Color(0.45f, 0.45f, 0.45f), FontStyles.Normal);

            Button install = BevelButton(frame, "Install Button", "설치", W - 230, -(H - 84), 190, 46, 24);
            install.onClick.AddListener(Install);
        }

        //왼쪽 위 기준 좌표로 단색 상자를 만든다
        private static RectTransform Box(Transform parent, string name, Color color, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        private static void Icon(Transform parent, string name, Sprite sprite, float x, float y, float w, float h)
        {
            Image image = Box(parent, name, Color.white, x, y, w, h).GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        private TextMeshProUGUI Label(Transform parent, string text, float x, float y, float w, float h, float size, Color color, FontStyles style)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            var label = go.GetComponent<TextMeshProUGUI>();
            label.font = font;
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.fontStyle = style;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.raycastTarget = false;
            return label;
        }

        //압축 해제 창의 취소 버튼과 같은 입체 버튼
        private Button BevelButton(Transform parent, string name, string text, float x, float y, float w, float h, float size)
        {
            RectTransform rt = Box(parent, name, Dark, x, y, w, h);
            Box(rt, "Highlight", Color.white, 0, 0, w - 1, h - 1).GetComponent<Image>().raycastTarget = false;
            Box(rt, "Face", Face, 2, -2, w - 4, h - 4).GetComponent<Image>().raycastTarget = false;
            TextMeshProUGUI label = Label(rt, text, 0, -1, w, h, size, new Color(0.08f, 0.08f, 0.08f), FontStyles.Normal);
            label.alignment = TextAlignmentOptions.Center;
            return rt.gameObject.AddComponent<Button>();
        }
    }
}
