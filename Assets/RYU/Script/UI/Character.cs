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

            //크기는 씬의 레이아웃 그룹 + ContentSizeFitter가 글자에 맞춘다
            itemTooltipText.text = $"{data.Name}\n종류: 캐릭터\n크기: {data.spawnStorage} KB";
            LayoutRebuilder.ForceRebuildLayoutImmediate(_itemTooltip);

            Rect bounds = window.rect;
            if (position.x + 12f + _itemTooltip.rect.width > bounds.xMax)
                position.x -= 24f + _itemTooltip.rect.width;
            if (position.y - 18f - _itemTooltip.rect.height < bounds.yMin)
                position.y += 30f + _itemTooltip.rect.height;

            _itemTooltip.localPosition = position + new Vector2(12f, -18f);
            _itemTooltip.gameObject.SetActive(true);
        }

        private const int MaxDeck = 5;

        //우클릭 메뉴는 씬에 만들어 둔 오브젝트를 쓴다 (Context Menu > Menu > 강화 / 바탕화면에 고정)
        [SerializeField] private GameObject _menuBlocker;
        [SerializeField] private RectTransform _menu;
        [SerializeField] private Button _powerUpItem;
        [SerializeField] private Button _pinItem;
        [SerializeField] private GameObject _pinCheck;

        //우클릭 메뉴: 강화, 바탕화면에 고정(덱 추가)
        public void ShowContextMenu(CharacterDataSO data, CharacterDataSoList list, PointerEventData pointer)
        {
            HideTooltip();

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
                Sound.GameSound.Play(lib => lib.windowPin);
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

        public void HideContextMenu()
        {
            if (_menuBlocker != null) _menuBlocker.SetActive(false);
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
