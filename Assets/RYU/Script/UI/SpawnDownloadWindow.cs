using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Service.PanelService;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class SpawnDownloadWindow : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI fileText;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI detailsText;
        [SerializeField] private Image icon;
        [SerializeField] private Image[] progressSegments;
        private CharacterDataSO _data;
        private float _endTime;
        private float _duration;

        public void Begin(CharacterDataSO data, float endTime)
        {
            _data = data;
            _endTime = endTime;
            _duration = endTime - Time.time;
            fileText.text = data.Name + ".exe";
            statusText.text = "다음 소환을 준비하고 있습니다...";
            icon.sprite = data.sprite;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            Refresh();
        }

        public void Refresh()
        {
            float remaining = _endTime - Time.time;
            if (remaining <= 0f)
            {
                Hide();
                return;
            }

            float progress = 1f - remaining / _duration;
            for (int i = 0; i < progressSegments.Length; i++)
                progressSegments[i].enabled = i < progress * progressSegments.Length;

            titleText.text = (int)(progress * 100f) + "% - " + _data.Name + " 다운로드";
            detailsText.text = "남은 시간: " + Mathf.CeilToInt(remaining) + "초\n다운로드: "
                + (int)(progress * _data.spawnStorage) + " / " + _data.spawnStorage
                + " KB\n저장 위치: C:\\Program Files\\" + _data.Name;
        }   

        public void Hide() => gameObject.SetActive(false);

        public void OpenSummonMenu()
        {
            ServiceLocator.Get<IPanelService>().WindowPanel.SetActive(true);
            Hide();
        }
    }
}
