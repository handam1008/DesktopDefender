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
            float value = health.Health;

            //아군 타워는 저장공간 사용량(KB): 바이러스 피해(같은 비율의 KB로 환산) + 유닛 KB가 0에서 최대치로 차오른다
            if (_isPlayer)
            {
                value = max - health.Health;
                _storage ??= ServiceLocator.Get<IStorageService>();
                if (_storage != null && _storage.MaxStorage > 0)
                {
                    value = value / max * _storage.MaxStorage + _storage.CurrentStorage;
                    max = _storage.MaxStorage;
                }
            }

            text.SetText("{0}/{1}", Mathf.Clamp(Mathf.FloorToInt(value), 0, max), max);
        }
    }
}
