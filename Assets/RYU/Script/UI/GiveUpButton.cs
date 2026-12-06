using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    //전투 중에 누르면 스테이지를 포기하고 패배 처리한다 (타워가 부서졌을 때와 같은 블루스크린)
    [RequireComponent(typeof(Button))]
    public class GiveUpButton : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(GiveUp);
        }

        private void Update()
        {
            _button.interactable = GameLoopManager.Instance != null && GameLoopManager.Instance.IsBattling;
        }

        private void GiveUp()
        {
            if (!GameLoopManager.Instance.IsBattling) return;
            GameLoopManager.Instance.ChangeState(CurrentGameType.Defeat);
        }
    }
}
