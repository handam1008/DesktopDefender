using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    //누를 때마다 전투 배속을 바꾼다. 고른 배속은 다음 전투에도 이어지고, 전투가 아닐 때는 항상 1배속이다
    [RequireComponent(typeof(Button))]
    public class BattleSpeedButton : MonoBehaviour
    {
        [SerializeField] private float[] speeds = { 1f, 2f };
        [SerializeField] private TextMeshProUGUI label;

        private Button _button;
        private int _index;
        private bool _battling;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(Next);
            Apply();
        }

        private void Update()
        {
            bool battling = GameLoopManager.Instance != null && GameLoopManager.Instance.IsBattling;
            _button.interactable = battling;
            if (battling == _battling) return;
            _battling = battling;
            Apply();
        }

        private void Next()
        {
            _index = (_index + 1) % speeds.Length;
            Apply();
        }

        private void Apply()
        {
            Time.timeScale = _battling ? speeds[_index] : 1f;
            if (label != null) label.SetText("x" + speeds[_index]);
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
            _battling = false;
        }
    }
}
