using System.Collections.Generic;
using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Service.SpawnService;
using UnityEngine;

namespace RYU.Script.UI
{
    public class SpawnDownloadUI : MonoBehaviour
    {
        [SerializeField] private SpawnDownloadWindow windowTemplate;
        private readonly Dictionary<CharacterDataSO, SpawnDownloadWindow> _windows = new();
        private readonly List<SpawnDownloadWindow> _shown = new();
        private readonly Dictionary<SpawnDownloadWindow, int> _slots = new();
        private ISpawnService _spawn;

        private void Start()
        {
            _spawn = ServiceLocator.Get<ISpawnService>();
            _spawn.Spawned += ShowDownload;
        }

        private void OnDestroy()
        {
            if (_spawn != null) _spawn.Spawned -= ShowDownload;
        }

        private void ShowDownload(CharacterDataSO data, float endTime)
        {
            if (!_windows.TryGetValue(data, out SpawnDownloadWindow window))
            {
                window = Instantiate(windowTemplate, windowTemplate.transform.parent);
                _windows.Add(data, window);
            }
            //새로 뜨는 창만 빈 칸에 한 번 놓는다. 이후 위치는 플레이어가 끌어서 옮길 수 있다
            if (!_shown.Contains(window))
            {
                int slot = 0;
                while (_shown.Exists(shown => _slots[shown] == slot)) slot++;
                _slots[window] = slot;
                _shown.Add(window);
                Vector2 start = ((RectTransform)windowTemplate.transform).anchoredPosition;
                ((RectTransform)window.transform).anchoredPosition = start - new Vector2(slot / 5 * 548f, slot % 5 * 136f);
            }
            window.Begin(data, endTime);
        }

        private void Update()
        {
            foreach (SpawnDownloadWindow window in _shown) window.Refresh();
            _shown.RemoveAll(window => !window.gameObject.activeSelf);
        }
    }
}
