using System.Collections;
using System.Linq;
using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Service.PanelService;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class Character : MonoBehaviour
    {
        [SerializeField] private Button exitButton;
        [SerializeField] private TextMeshProUGUI itemTooltipText;

        private RectTransform _itemTooltip;
        private CharacterSlot _hoveredSlot;
        private Coroutine _hoverDelay;

        private void Awake()
        {
            if (itemTooltipText != null)
                _itemTooltip = (RectTransform)itemTooltipText.transform.parent;
        }

        private void Start()
        {
            exitButton.onClick.AddListener(() => ServiceLocator.Get<IPanelService>().SetCharacterPanelActive(false));
        }

        private void OnDisable()
        {
            HideTooltip();
            HideContextMenu();
        }

        public void BeginItemHover(CharacterSlot slot, CharacterDataSO data, PointerEventData pointer)
        {
            if (!isActiveAndEnabled || _itemTooltip == null)
                return;

            HideTooltip();
            _hoveredSlot = slot;
            _hoverDelay = StartCoroutine(ShowTooltipAfterDelay(data, pointer));
        }

        public void EndItemHover(CharacterSlot slot)
        {
            if (_hoveredSlot == slot)
                HideTooltip();
        }

        private IEnumerator ShowTooltipAfterDelay(CharacterDataSO data, PointerEventData pointer)
        {
            yield return new WaitForSecondsRealtime(0.55f);
            _hoverDelay = null;

            var window = (RectTransform)_itemTooltip.parent;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    window, pointer.position, pointer.enterEventCamera, out var position))
                yield break;

            itemTooltipText.text = $"{data.Name}\n종류: 캐릭터\n크기: {data.spawnStorage} KB";
            Vector2 size = itemTooltipText.GetPreferredValues();
            _itemTooltip.sizeDelta = new Vector2(Mathf.Ceil(size.x) + 12f, Mathf.Ceil(size.y) + 8f);

            Rect bounds = window.rect;
            if (position.x + 12f + _itemTooltip.rect.width > bounds.xMax)
                position.x -= 24f + _itemTooltip.rect.width;
            if (position.y - 18f - _itemTooltip.rect.height < bounds.yMin)
                position.y += 30f + _itemTooltip.rect.height;

            _itemTooltip.localPosition = position + new Vector2(12f, -18f);
            _itemTooltip.gameObject.SetActive(true);
        }

        private const int MaxDeck = 5;
        private GameObject _menuBlocker;
        private RectTransform _menu;
        private Button _powerUpItem;
        private Button _pinItem;
        private GameObject _pinCheck;

        //우클릭 메뉴: 강화, 바탕화면에 고정(덱 추가)
        public void ShowContextMenu(CharacterDataSO data, CharacterDataSoList list, PointerEventData pointer)
        {
            HideTooltip();
            if (_menu == null) BuildContextMenu();

            _powerUpItem.onClick.RemoveAllListeners();
            _powerUpItem.onClick.AddListener(() =>
            {
                HideContextMenu();
                GetComponentInChildren<PowerUpPanel>(true).Select(data, data == list.tower);
            });

            //타워는 덱에 못 넣는다
            _pinItem.gameObject.SetActive(data != list.tower);

            //고정된 캐릭터는 체크 표시, 다시 누르면 덱에서 뺀다 (마지막 한 명은 못 뺌)
            bool inDeck = list.InDeckDatas.Contains(data);
            _pinCheck.SetActive(inDeck);
            _pinItem.interactable = inDeck ? list.InDeckDatas.Length > 1 : list.InDeckDatas.Length < MaxDeck;
            foreach (var text in _pinItem.GetComponentsInChildren<TextMeshProUGUI>(true))
                text.color = _pinItem.interactable ? Color.black : Color.gray;
            _pinItem.onClick.RemoveAllListeners();
            _pinItem.onClick.AddListener(() =>
            {
                HideContextMenu();
                list.InDeckDatas = inDeck
                    ? list.InDeckDatas.Where(d => d != data).ToArray()
                    : list.InDeckDatas.Append(data).ToArray();
                foreach (var taskbar in FindObjectsByType<SetTaskbarUISlot>(FindObjectsSortMode.None)) taskbar.SetUI();
                foreach (var slots in FindObjectsByType<SetCharcterSlot>(FindObjectsSortMode.None))
                    if (slots.GetComponentInParent<Character>() == null) slots.SetCurrentCharacter();
            });

            var area = (RectTransform)_menu.parent;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, pointer.position, pointer.pressEventCamera, out var position);
            _menuBlocker.SetActive(true);
            _menuBlocker.transform.SetAsLastSibling();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_menu);
            Rect bounds = area.rect;
            if (position.x + _menu.rect.width > bounds.xMax) position.x -= _menu.rect.width;
            if (position.y - _menu.rect.height < bounds.yMin) position.y += _menu.rect.height;
            _menu.localPosition = position;
        }

        private void HideContextMenu()
        {
            if (_menuBlocker != null) _menuBlocker.SetActive(false);
        }

        private void BuildContextMenu()
        {
            var area = _itemTooltip != null ? (RectTransform)_itemTooltip.parent : (RectTransform)transform;

            //메뉴 밖을 누르면 닫는 투명 판
            _menuBlocker = new GameObject("Context Menu", typeof(RectTransform), typeof(Image), typeof(Button));
            var blocker = (RectTransform)_menuBlocker.transform;
            blocker.SetParent(area, false);
            blocker.anchorMin = Vector2.zero;
            blocker.anchorMax = Vector2.one;
            blocker.offsetMin = blocker.offsetMax = Vector2.zero;
            _menuBlocker.GetComponent<Image>().color = Color.clear;
            _menuBlocker.GetComponent<Button>().onClick.AddListener(HideContextMenu);

            //회색 테두리 + 흰 바탕
            var menuGo = new GameObject("Menu", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            _menu = (RectTransform)menuGo.transform;
            _menu.SetParent(blocker, false);
            _menu.anchorMin = _menu.anchorMax = new Vector2(0.5f, 0.5f);
            _menu.pivot = new Vector2(0f, 1f);
            menuGo.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f);
            var layout = menuGo.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(2, 2, 2, 2);
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            var fitter = menuGo.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            _powerUpItem = CreateMenuItem("강화");
            _pinItem = CreateMenuItem("바탕화면에 고정");

            //왼쪽 여백에 체크 표시
            var check = Instantiate(_pinItem.GetComponentInChildren<TextMeshProUGUI>(), _pinItem.transform);
            check.name = "Check";
            check.text = "√";
            check.alignment = TextAlignmentOptions.Left;
            check.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var checkRect = check.rectTransform;
            checkRect.anchorMin = new Vector2(0f, 0f);
            checkRect.anchorMax = new Vector2(0f, 1f);
            checkRect.pivot = new Vector2(0f, 0.5f);
            checkRect.sizeDelta = new Vector2(28f, 0f);
            checkRect.anchoredPosition = new Vector2(6f, 0f);
            _pinCheck = check.gameObject;
            _menuBlocker.SetActive(false);
        }

        private Button CreateMenuItem(string label)
        {
            var item = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(HorizontalLayoutGroup));
            item.transform.SetParent(_menu, false);
            item.GetComponent<Image>().color = Color.white;
            var itemLayout = item.GetComponent<HorizontalLayoutGroup>();
            itemLayout.padding = new RectOffset(28, 36, 6, 6);
            itemLayout.childControlWidth = itemLayout.childControlHeight = true;

            var button = item.GetComponent<Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(0.75f, 0.84f, 1f);
            colors.pressedColor = new Color(0.6f, 0.73f, 0.95f);
            colors.disabledColor = Color.white;
            button.colors = colors;

            var text = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            text.transform.SetParent(item.transform, false);
            if (itemTooltipText != null) text.font = itemTooltipText.font;
            text.fontSize = 20; //창 툴바 글씨와 같은 크기
            text.color = Color.black;
            text.raycastTarget = false;
            text.text = label;
            button.targetGraphic = item.GetComponent<Image>();
            return button;
        }

        private void HideTooltip()
        {
            if (_hoverDelay != null)
                StopCoroutine(_hoverDelay);
            _hoverDelay = null;
            _hoveredSlot = null;

            if (_itemTooltip != null)
                _itemTooltip.gameObject.SetActive(false);
        }
    }
}
