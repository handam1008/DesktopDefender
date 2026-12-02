using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class DesktopIconSelection : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private Image _image;
        private Material _material;
        private TextMeshProUGUI _text;
        private readonly int _selectionAmount = Shader.PropertyToID("_SelectionAmount");
        private readonly int _color = Shader.PropertyToID("_SelectionColor");

        public UnityEvent onDoubleClick;

        private bool _glowing;
        private Color _baseColor;
        private static readonly Color GlowColor = new(1f, 0.95f, 0.55f);

        private void Awake()
        {
            _image = GetComponent<Image>();
            _material = new Material(_image.material);
            _image.material = _material;
            _text = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void Start()
        {
            _material.SetFloat(_selectionAmount, 0f);
            _text.color =  Color.white;
        }

        //튜토리얼 안내용: 켜져 있는 동안 아이콘이 노랗게 깜빡인다
        public void SetGlow(bool on)
        {
            if (_glowing == on) return;
            _glowing = on;
            if (on) _baseColor = _material.GetColor(_color);
            else
            {
                _material.SetColor(_color, _baseColor);
                _material.SetFloat(_selectionAmount, 0f);
            }
        }

        private void Update()
        {
            if (!_glowing) return;
            _material.SetColor(_color, GlowColor);
            _material.SetFloat(_selectionAmount, Mathf.PingPong(Time.unscaledTime * 1.2f, 0.6f));
        }

        private void OnDestroy()
        {
            if(_material != null)
                Destroy(_material);
        }


        public void OnPointerEnter(PointerEventData eventData)
        {
            _material.SetFloat(_selectionAmount, 0.5f);
            _text.color = _material.GetColor(_color);
            
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _material.SetFloat(_selectionAmount, 0f);
            _text.color =  Color.white;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.clickCount >= 2)
            {
                onDoubleClick?.Invoke();
            }
           
        }
    }
}
