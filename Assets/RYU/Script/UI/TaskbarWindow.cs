using UnityEngine;

namespace RYU.Script.UI
{
    public class TaskbarWindow : MonoBehaviour
    {
        [SerializeField] private GameObject taskButton;
        [SerializeField] private Transform taskbar;

        private bool _minimized;

        private void OnEnable()
        {
            _minimized = false;
            if (taskButton != null)
                taskButton.SetActive(true);
            BringToFront();
        }

        private void OnDisable()
        {
            if (!_minimized && taskButton != null)
                taskButton.SetActive(false);
        }

        public void Minimize()
        {
            _minimized = true;
            gameObject.SetActive(false);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            BringToFront();
        }

        //작업 표시줄 버튼: 맨 앞에 떠 있으면 최소화, 아니면 띄운다 (Windows와 같은 동작)
        public void Toggle()
        {
            if (gameObject.activeSelf && IsFront())
                Minimize();
            else
                Show();
        }

        private bool IsFront()
        {
            if (taskbar == null || transform.parent != taskbar.parent)
                return true;
            return transform.GetSiblingIndex() == taskbar.GetSiblingIndex() - 1;
        }

        private void BringToFront()
        {
            if (taskbar == null || transform.parent != taskbar.parent)
                return;

            int taskbarIndex = taskbar.GetSiblingIndex();
            int targetIndex = transform.GetSiblingIndex() < taskbarIndex ? taskbarIndex - 1 : taskbarIndex;
            transform.SetSiblingIndex(targetIndex);
        }
    }
}
