using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Service.PanelService;
using RYU.Script.Service.SpawnService;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class CharacterSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
        IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI storageText;
        [SerializeField] private Image image;
        private CharacterDataSO _data;
        private Button _createBtn;
        private bool _canSpawn;
        private Character _folder;
        private ISpawnService _spawn;
        private RectTransform _ghost;


        private void Awake()
        {
            _createBtn = GetComponent<Button>();
        }

        private void Start()
        {
            if (_canSpawn)
                _spawn = ServiceLocator.Get<ISpawnService>();
        }

        private void Update()
        {
            if (_canSpawn && _createBtn != null && _spawn != null)
            {
                bool ready = GameLoopManager.Instance.IsBattling && _spawn.CanSpawn(_data);
                _createBtn.interactable = ready;
                //버튼 배경색만으로는 쿨타임이 잘 안 보이므로 아이콘·글자도 어둡게 한다
                image.color = ready ? Color.white : CooldownIcon;
                nameText.alpha = ready ? 1f : CooldownTextAlpha;
                if (storageText != null) storageText.alpha = ready ? 1f : CooldownTextAlpha;
            }
        }

        private static readonly Color CooldownIcon = new Color(0.3f, 0.3f, 0.3f, 1f);
        private const float CooldownTextAlpha = 0.35f;


        public void SetCharcterSlot(CharacterDataSO data, bool canSpawn)
        {
            _data = data;
            _canSpawn = canSpawn;
            _folder = canSpawn ? null : GetComponentInParent<Character>(true);
            nameText.text = data.Name;

            if (storageText != null)
            {
                storageText.gameObject.SetActive(canSpawn);
                if (canSpawn)
                    storageText.SetText("생산 저장공간 " + data.spawnStorage);
            }

            //애니메이터는 처음 묶일 때의 그림(프리팹의 폴더)을 기억해 두었다가 매 프레임 되돌린다.
            //컨트롤러를 비워 묶음을 풀고 그림을 넣은 뒤 새 컨트롤러를 붙여야 이 그림이 기본값이 된다 (그림판)
            Animator animator = null;
            bool hasAnimator = image.TryGetComponent(out animator) || TryGetComponent(out animator);
            if (hasAnimator)
            {
                animator.runtimeAnimatorController = null;
                animator.Rebind();
            }

            image.sprite = data.sprite;

            if (hasAnimator)
            {
                animator.runtimeAnimatorController = data.animatorController;
                foreach (var parameter in animator.parameters)
                    if (parameter.name == "Wait") animator.SetBool("Wait", true);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_folder != null)
                _folder.BeginItemHover(this, _data, eventData);
        }

        public void OnPointerExit(PointerEventData eventData) => EndHover();
        public void OnPointerDown(PointerEventData eventData) => EndHover();
        private void OnDisable()
        {
            EndHover();
            if (_ghost != null) Destroy(_ghost.gameObject);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_folder != null && !eventData.dragging && eventData.button == PointerEventData.InputButton.Right)
                _folder.ShowContextMenu(_data, GetComponentInParent<SetCharcterSlot>().Characters, eventData);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (!_canSpawn || _spawn == null || !GameLoopManager.Instance.IsBattling || !_spawn.CanSpawn(_data)) return;
            if (_ghost != null) Destroy(_ghost.gameObject);
            _ghost =(RectTransform)Instantiate(image, GetComponentInParent<Canvas>().rootCanvas.transform).transform;
            _ghost.GetComponent<Image>().raycastTarget = false;
            _ghost.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.7f);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (_ghost != null && RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    (RectTransform)_ghost.parent, eventData.position, eventData.pressEventCamera, out Vector3 point))
                _ghost.position = point;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || _ghost == null) return;
            Destroy(_ghost.gameObject);
            _ghost = null;
            if (!_canSpawn || !GameLoopManager.Instance.IsBattling) return;
            RectTransform window = (RectTransform)ServiceLocator.Get<IPanelService>().WindowPanel.transform;
            if (!RectTransformUtility.RectangleContainsScreenPoint(window, eventData.position, eventData.pressEventCamera))
                _spawn.TrySpawn(_data);
        }

        private void EndHover()
        {
            if (_folder != null)
                _folder.EndItemHover(this);
        }
    }
}
