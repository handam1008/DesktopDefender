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
            _shown.Remove(window);
            _shown.Add(window);
            window.Begin(data, endTime);
        }

        private void Update()
        {
            foreach (SpawnDownloadWindow window in _shown) window.Refresh();
            _shown.RemoveAll(window => !window.gameObject.activeSelf);

            Vector2 start = ((RectTransform)windowTemplate.transform).anchoredPosition;
            for (int i = 0; i < _shown.Count; i++)
                ((RectTransform)_shown[i].transform).anchoredPosition = start - new Vector2(i / 5 * 548f, i % 5 * 136f);
        }
    }
}
