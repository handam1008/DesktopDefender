using DevLib.ServiceLocator;
using RYU.Script.Service.StorageService;
using UnityEngine;

namespace RYU.Script.Tower
{
    public class PlayerTower : AbstractUnit
    {
        private IStorageService _storage;
        private bool _defeated;

        protected override void Awake()
        {
            base.Awake();
            HpCompo.OnDeath += TowerDead;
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
            if (used >= 1f) TowerDead();
        }

        private void OnDisable()
        {
            HpCompo.Init(UnitSo.maxHp, UnitSo);
            StateMachine.ChangeState(State.Chase);
            _defeated = false;
            _storage?.MinusStorage(_storage.CurrentStorage);
        }
    }
}
