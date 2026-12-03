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

        //강화한 최대 체력을 다음 전투부터 반영
        private void OnEnable()
        {
            HpCompo.Init(UnitSo.maxHp, UnitSo);
        }

        private void TowerDead()
        {
            _defeated = true;
            //부서지는 연출이 끝난 뒤 패배 처리
            if (TryGetComponent(out TowerBreakEffect effect))
                effect.PlayBreak(Lose);
            else
                Lose();
        }

        private void Lose()
        {
            GameLoopManager.Instance.ChangeState(CurrentGameType.Defeat);
        }

        //패배는 체력으로만 정한다. 저장공간은 소환만 막는다 (CharacterSpawnService.CanSpawn)
        protected override void Update()
        {
            _storage ??= ServiceLocator.Get<IStorageService>();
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
