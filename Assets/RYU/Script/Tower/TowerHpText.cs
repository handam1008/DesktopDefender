using DevLib.ServiceLocator;
using RYU.Script.Service.StorageService;
using TMPro;
using UnityEngine;

namespace RYU.Script.Tower
{
    public class TowerHpText : MonoBehaviour
    {
        [SerializeField] private HealthSystem health;
        [SerializeField] private TextMeshPro text;

        private bool _isPlayer;
        private IStorageService _storage;

        private void Awake()
        {
            _isPlayer = health.GetComponent<PlayerTower>() != null;
        }

        private void LateUpdate()
        {
            int max = health._maxHealth;
            float remain = health.Health;

            if (_isPlayer)
            {
                _storage ??= ServiceLocator.Get<IStorageService>();
                if (_storage != null && _storage.MaxStorage > 0)
                    remain -= max * (float)_storage.CurrentStorage / _storage.MaxStorage;
            }

            text.SetText("{0}/{1}", Mathf.Max(0, Mathf.FloorToInt(remain)), max);
        }
    }
}
