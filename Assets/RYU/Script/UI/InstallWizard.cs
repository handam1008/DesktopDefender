using System.Collections;
using RYU.Script.Apps;
using RYU.Script.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    //게임을 켜고 메인 화면에 처음 들어오면 Mac·Linux가 보낸 '공동 업데이트' 설치 창을 띄운다.
    //창은 닫을 수 없고, 설치를 누르면 게이지가 다 찬 뒤 창이 닫히며 바탕화면 배경음과 튜토리얼이 시작된다
    public class InstallWizard : MonoBehaviour
    {
        [SerializeField] private BgmPlayer desktopBgm;
        [SerializeField] private TutorialFlow tutorialFlow;
        [SerializeField] private TMP_FontAsset font;
        [SerializeField] private Sprite titleBar;
        [SerializeField] private Sprite captionBlue;
        [SerializeField] private Sprite captionClose;
        [SerializeField] private Sprite xpLogo;
        [SerializeField] private Sprite macIcon;
        [SerializeField] private Sprite tuxIcon;

        private const float W = 1000f;
        private const float H = 576f;
        private const float Left = 332f;   //오른쪽 내용이 시작하는 x
        private const float Right = 976f;  //오른쪽 내용이 끝나는 x

        private static readonly Color FrameBlue = new(0f, 0.247f, 0.71f);
        private static readonly Color Body = new(0.925f, 0.914f, 0.847f);
        private static readonly Color SideBlue = new(0.16f, 0.38f, 0.8f);
        private static readonly Color Line = new(0.78f, 0.77f, 0.72f);
        private static readonly Color Ink = new(0.1f, 0.1f, 0.1f);
        private static readonly Color Gray = new(0.35f, 0.35f, 0.35f);
        private static readonly Color SenderBlue = new(0.12f, 0.25f, 0.52f);
        private static readonly Color ButtonEdge = new(0f, 0.235f, 0.455f);
        private static readonly Color BlockGreen = new(0.2f, 0.72f, 0.24f);

        //게이지가 오르는 순서: (목표 %, 오르는 시간, 멈춰 있는 시간). 중간에 멈칫하는 실제 설치처럼 보이게 한다
        private static readonly Vector3[] Steps =
        {
            new(4, 0.4f, 0.5f), new(12, 0.6f, 0.4f), new(47, 1.2f, 0.7f),
            new(48, 0.3f, 0.8f), new(83, 1f, 0.4f), new(100, 0.6f, 0.6f),
        };

        //메인 씬을 다시 불러와도(가챠에서 돌아올 때 등) 게임을 켠 뒤 한 번만 띄운다
        private static bool _shown;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetShown() => _shown = false;

        private GameObject _canvas;
        private GameObject _question;
        private GameObject _progress;
        private TextMeshProUGUI _percent;
        private Image[] _blocks;
        private Button _install;
        private Image _installEdge;
        private TextMeshProUGUI _installLabel;

        //다른 컴포넌트의 Start보다 먼저 꺼야 배경음과 튜토리얼이 시작되지 않는다
        private void Awake()
        {
            if (_shown) return;
            _shown = true;
            desktopBgm.enabled = false;
            tutorialFlow.enabled = false;
            Build();
        }

        private void OnInstall()
        {
            _install.interactable = false;
            _installEdge.color = Line;
            _installLabel.text = "설치 중…";
            _question.SetActive(false);
            _progress.SetActive(true);
            GameSound.Play(l => l.gachaInstall);
            StartCoroutine(Installing());
        }

        private IEnumerator Installing()
        {
            float value = 0;
            foreach (Vector3 step in Steps)
            {
                float from = value;
                for (float t = 0; t < step.y; t += Time.unscaledDeltaTime)
                {
                    SetProgress(Mathf.Lerp(from, step.x, t / step.y));
                    yield return null;
                }
                value = step.x;
                SetProgress(value);
                yield return new WaitForSecondsRealtime(step.z);
            }

            Destroy(_canvas);
            desktopBgm.enabled = true;
            tutorialFlow.enabled = true;
        }

        private void SetProgress(float percent)
        {
            _percent.text = $"{(int)percent}%";
            int lit = Mathf.CeilToInt(_blocks.Length * percent / 100f);
            for (int i = 0; i < _blocks.Length; i++) _blocks[i].enabled = i < lit;
        }

        private static void Refuse() => GameSound.Play(l => l.error);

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

            //내 컴퓨터 창과 같은 XP 틀: 파란 테두리, 제목줄 스프라이트, 캡션 버튼
            RectTransform frame = Box(blocker, "Install Wizard", FrameBlue, 0, 0, W, H);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(0.5f, 0.5f);
            Box(frame, "Body", Body, 4, -41, W - 8, H - 45);
            Box(frame, "Title Bar", Color.white, 4, -4, W - 8, 37).GetComponent<Image>().sprite = titleBar;
            Icon(frame, "Title Icon", xpLogo, 12, -10, 28, 25);
            Label(frame, "공동 업데이트 설치 마법사", 48, -4, 700, 37, 21, Color.white, FontStyles.Bold);
            Caption(frame, "Minimize", captionBlue, "_", W - 105);
            Caption(frame, "Maximize", captionBlue, "□", W - 72);
            Caption(frame, "Close", captionClose, "×", W - 39);

            //왼쪽 파란 띠: XP 로고와 Windows XP 글자
            Box(frame, "Side", SideBlue, 4, -41, 280, H - 45);
            Icon(frame, "XP Logo", xpLogo, 62, -150, 170, 150);
            Label(frame, "Windows", 4, -340, 280, 44, 32, Color.white, FontStyles.Bold).alignment = TextAlignmentOptions.Center;
            Label(frame, "XP", 4, -384, 280, 28, 17, new Color(0.8f, 0.87f, 1f), FontStyles.Normal).alignment = TextAlignmentOptions.Center;
            foreach (Vector2 p in new Vector2[] { new(24, -80), new(250, -110), new(36, -430), new(240, -460) })
                Label(frame, "+", p.x, p.y, 24, 24, 20, new Color(0.75f, 0.85f, 1f, 0.7f), FontStyles.Normal);

            //오른쪽 내용
            Label(frame, "공동 업데이트", Left, -62, 600, 56, 42, Ink, FontStyles.Bold);
            Box(frame, "Line", Line, Left, -142, Right - Left, 2);

            RectTransform sender = Box(frame, "Sender", Line, Left, -168, Right - Left, 100);
            Box(sender, "Fill", new Color(0.98f, 0.98f, 0.97f), 2, -2, Right - Left - 4, 96);
            //두 스프라이트 모두 그림 둘레가 비어 있어서, 보이는 부분이 상자 가운데(-50 부근)에 오도록 칸을 잡는다
            Icon(sender, "Mac", macIcon, 8, 58, 90, 143);
            Icon(sender, "Linux", tuxIcon, 50, 13, 130, 130);
            Label(sender, "보낸 사람", 168, -14, 300, 30, 19, Gray, FontStyles.Normal);
            Label(sender, "Mac · Linux", 168, -44, 400, 44, 32, SenderBlue, FontStyles.Bold);

            Label(frame, "“XP, 우리가 준비한 선물이야.”", Left, -296, Right - Left, 56, 38, Ink, FontStyles.Bold);

            _question = new GameObject("Question", typeof(RectTransform));
            _question.transform.SetParent(frame, false);
            Label(_question.transform, "지금 업데이트를 설치할까요?", Left, -372, Right - Left, 40, 24, Gray, FontStyles.Normal);
            FixTopLeft((RectTransform)_question.transform);

            _progress = new GameObject("Progress", typeof(RectTransform));
            _progress.transform.SetParent(frame, false);
            FixTopLeft((RectTransform)_progress.transform);
            Label(_progress.transform, "파일을 복사하는 중…", Left, -366, 500, 36, 22, Ink, FontStyles.Normal);
            _percent = Label(_progress.transform, "0%", Right - 120, -366, 120, 36, 22, Ink, FontStyles.Normal);
            _percent.alignment = TextAlignmentOptions.MidlineRight;
            BuildBar(_progress.transform);
            _progress.SetActive(false);

            Box(frame, "Line", Line, Left, -474, Right - Left, 2);

            //XP 버튼: 진한 파란 테두리 안에 밝은 면
            RectTransform button = Box(frame, "Install Button", ButtonEdge, Right - 210, -500, 210, 50);
            _installEdge = button.GetComponent<Image>();
            Box(button, "Face", new Color(0.97f, 0.97f, 0.95f), 2, -2, 206, 46).GetComponent<Image>().raycastTarget = false;
            _installLabel = Label(button, "설치", 0, -1, 210, 50, 23, Ink, FontStyles.Normal);
            _installLabel.alignment = TextAlignmentOptions.Center;
            _install = button.gameObject.AddComponent<Button>();
            _install.transition = Selectable.Transition.None;
            _install.onClick.AddListener(OnInstall);
        }

        //흰 홈 안에 초록 블록이 왼쪽부터 켜지는 XP 진행 막대
        private void BuildBar(Transform parent)
        {
            const float barW = Right - Left, barH = 30, block = 11, gap = 3;
            RectTransform bar = Box(parent, "Bar", new Color(0.6f, 0.6f, 0.6f), Left, -410, barW, barH);
            Box(bar, "Trough", Color.white, 2, -2, barW - 4, barH - 4);
            _blocks = new Image[(int)((barW - 8 + gap) / (block + gap))];
            for (int i = 0; i < _blocks.Length; i++)
            {
                _blocks[i] = Box(bar, "Block", BlockGreen, 4 + i * (block + gap), -4, block, barH - 8).GetComponent<Image>();
                _blocks[i].raycastTarget = false;
                _blocks[i].enabled = false;
            }
        }

        //최소화·최대화·닫기 버튼. 이 창은 끌 수 없어서 누르면 에러음만 난다
        private void Caption(Transform parent, string name, Sprite sprite, string glyph, float x)
        {
            Image image = Box(parent, name, Color.white, x, -8, 29, 28).GetComponent<Image>();
            image.sprite = sprite;
            Label(image.transform, glyph, 0, 0, 29, 28, 21, Color.white, FontStyles.Bold).alignment = TextAlignmentOptions.Center;
            image.gameObject.AddComponent<Button>().onClick.AddListener(Refuse);
        }

        //묶음용 빈 오브젝트를 부모와 같은 크기·기준으로 맞춰 자식 좌표가 창 기준이 되게 한다
        private static void FixTopLeft(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;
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
    }
}
