using DevLib.ServiceLocator;
using RYU.Script.Service.StorageService;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    //내 PC 창의 로컬 디스크 (C:) 칸: Windows 드라이브 표시처럼 사용량 막대와 남은 공간을 보여 준다
    public class MyPcDrive : MonoBehaviour
    {
        [SerializeField] private Image usedFill;
        //아직 확보되지 않은 공간 (막대 오른쪽 회색). 전투 중 디스크 정리가 진행되며 줄어든다
        [SerializeField] private Image lockedFill;
        [SerializeField] private TextMeshProUGUI freeText;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private Color normalColor = new Color32(0x26, 0xA0, 0xDA, 0xFF);
        [SerializeField] private Color fullColor = new Color32(0xDA, 0x26, 0x26, 0xFF);
        [SerializeField, Range(0f, 1f)] private float fullRatio = 0.9f;

        private IStorageService _storage;

        private void LateUpdate()
        {
            _storage ??= ServiceLocator.Get<IStorageService>();
            if (_storage == null || _storage.MaxStorage <= 0) return;

            int max = _storage.MaxStorage;
            int ready = Mathf.Min(_storage.ReadyStorage, max);
            int free = Mathf.Max(0, ready - _storage.CurrentStorage);
            float used = Mathf.Clamp01((float)_storage.CurrentStorage / max);

            usedFill.rectTransform.anchorMax = new Vector2(used, 1f);
            usedFill.color = used >= fullRatio ? fullColor : normalColor;
            lockedFill.rectTransform.anchorMin = new Vector2((float)ready / max, 0f);
            lockedFill.gameObject.SetActive(ready < max);
            freeText.SetText("{0}KB 중 {1}KB 사용 가능", max, free);
            if (ready < max)
                statusText.SetText("디스크 정리 중... {0} / {1} KB 확보", ready, max);
            else
                statusText.SetText("사용 가능: {0} KB    전체 크기: {1} KB", free, max);
        }
    }
}
