using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace RYU.Script.Apps
{
    //Windows XP 돋보기: 화면 위쪽에 붙은 창에 마우스 주변을 배율만큼 확대해 보여 준다.
    //이 오브젝트(위쪽 띠)는 앱이 켜져 있는 동안 켜 두고, '돋보기 표시'는 안쪽 화면만 끈다
    public class Magnifier : MonoBehaviour
    {
        private const int MinLevel = 1;
        private const int MaxLevel = 9;

        [SerializeField] private RawImage view;
        [SerializeField] private GameObject frame;
        [SerializeField] private GameObject settingsWindow;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Toggle followMouse;
        [SerializeField] private Toggle invertColors;
        [SerializeField] private Toggle showMagnifier;
        [SerializeField] private Material invertMaterial;
        [SerializeField, Range(MinLevel, MaxLevel)] private int level = 2;

        private RenderTexture _screen;
        private Vector2 _focus = new(0.5f, 0.5f);

        private void Awake()
        {
            invertColors.onValueChanged.AddListener(on => view.material = on ? invertMaterial : null);
            showMagnifier.onValueChanged.AddListener(frame.SetActive);
        }

        private void OnEnable()
        {
            levelText.SetText("{0}", level);
            StartCoroutine(CaptureLoop());
        }

        private void OnDisable()
        {
            if (_screen != null) _screen.Release();
            _screen = null;
        }

        //바탕화면 아이콘: 돋보기와 설정 창을 함께 연다 (XP와 같은 동작)
        public void Open()
        {
            gameObject.SetActive(true);
            settingsWindow.SetActive(true);
        }

        public void Exit()
        {
            settingsWindow.SetActive(false);
            gameObject.SetActive(false);
        }

        public void LevelUp() => SetLevel(level + 1);
        public void LevelDown() => SetLevel(level - 1);

        private void SetLevel(int value)
        {
            level = Mathf.Clamp(value, MinLevel, MaxLevel);
            levelText.SetText("{0}", level);
        }

        //화면 전체(오버레이 UI 포함)를 프레임마다 복사해 확대할 부분만 보여 준다
        private IEnumerator CaptureLoop()
        {
            var endOfFrame = new WaitForEndOfFrame();
            while (true)
            {
                yield return endOfFrame;
                if (!frame.activeSelf) continue;

                if (_screen == null || _screen.width != Screen.width || _screen.height != Screen.height)
                {
                    if (_screen != null) _screen.Release();
                    _screen = new RenderTexture(Screen.width, Screen.height, 0);
                    view.texture = _screen;
                }

                ScreenCapture.CaptureScreenshotIntoRenderTexture(_screen);
                UpdateArea();
            }
        }

        private void UpdateArea()
        {
            if (followMouse.isOn && Mouse.current != null)
            {
                Vector2 mouse = Mouse.current.position.ReadValue();
                _focus = new Vector2(mouse.x / Screen.width, mouse.y / Screen.height);
            }

            //띠가 화면에서 차지하는 픽셀 크기를 배율로 나누면 확대해 보여 줄 범위가 된다
            Vector3[] corners = new Vector3[4];
            view.rectTransform.GetWorldCorners(corners);
            Camera cam = view.canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : view.canvas.worldCamera;
            Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, corners[0]);
            Vector2 max = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);
            Vector2 size = new((max.x - min.x) / level / Screen.width, (max.y - min.y) / level / Screen.height);

            float x = Mathf.Clamp(_focus.x - size.x * 0.5f, 0f, 1f - size.x);
            float y = Mathf.Clamp(_focus.y - size.y * 0.5f, 0f, 1f - size.y);

            //Direct3D 계열은 화면 복사본이 위아래로 뒤집혀 있다
            view.uvRect = SystemInfo.graphicsUVStartsAtTop
                ? new Rect(x, 1f - y, size.x, -size.y)
                : new Rect(x, y, size.x, size.y);
        }
    }
}
