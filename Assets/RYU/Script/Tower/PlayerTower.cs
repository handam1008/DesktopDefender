using DevLib.ServiceLocator;
using RYU.Script.Service.StorageService;
using UnityEngine;

namespace RYU.Script.Tower
{
    public class PlayerTower : AbstractUnit
    {
        [SerializeField] private float overflowGrace = 5f;

        private IStorageService _storage;
        private bool _defeated;
        private float _overflowTime;

        protected override void Awake()
        {
            base.Awake();
            HpCompo.OnDeath += TowerDead;
        }

        //강화한 최대 체력을 다음 전투부터 반영
        private void OnEnable()
        {
            HpCompo.Init(UnitSo.maxHp, UnitSo);
        }

        private void TowerDead()
        {
            _defeated = true;
            GameLoopManager.Instance.ChangeState(CurrentGameType.Defeat);
        }

        protected override void Update()
        {
            if (_defeated || !GameLoopManager.Instance.IsBattling) return;
            
            _storage ??= ServiceLocator.Get<IStorageService>();
            
            float used = 1f - HpCompo.GetPercentage() / 100f + (float)_storage.CurrentStorage / _storage.MaxStorage;
            _overflowTime = used >= 1f ? _overflowTime + Time.deltaTime : 0f;
            if (_overflowTime >= overflowGrace) TowerDead();
        }

        private void OnDisable()
        {
            HpCompo.Init(UnitSo.maxHp, UnitSo);
            StateMachine.ChangeState(State.Chase);
            _defeated = false;
            _overflowTime = 0f;
            _storage?.MinusStorage(_storage.CurrentStorage);
        }
    }
}
