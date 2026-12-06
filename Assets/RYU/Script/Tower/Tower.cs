using DevLib.ServiceLocator;
using RYU.Script.Service.StorageService;
using RYU.Script.Sound;
using RYU.Script.Stage;
using UnityEngine;
using System.Collections;

namespace RYU.Script.Tower
{
    public class Tower : AbstractUnit
    {
        [SerializeField] private StageSO stage;
        [SerializeField] private TestGameEndTrigger trigger;
        private int _count= 0;
        private bool _canCreate = true;
        private HealthSystem _boss;
        private StageData _bossData;
        public StageSO Stage => stage;
        protected override void Awake()
        {
            base.Awake();
            HpCompo.OnDeath += TowerDead;
        }

        //스테이지(적 타워)가 켜질 때 알린다. Mac 독이 이 스테이지의 적 아이콘으로 바뀐다
        public static event System.Action<StageSO> StageStarted;

        private void OnEnable()
        {
            StageStarted?.Invoke(stage);
            HpCompo.Init(stage.towerHp, UnitSo);
            ServiceLocator.Get<IStorageService>()?.SetMaxStorage(stage.maxStorage);
            _canCreate = true;
            _count = 0;
            _boss = null;
            _bossData = null;
            foreach (var data in stage.stageDates)
            {
                data.isSpawn = false;
                if (data.isBoss) _bossData = data;
                if (data.IsTimed) StartCoroutine(TimedSpawn(data));
            }
            SetTowerVisible(_bossData == null);
        }

        //보스 스테이지에서는 보스가 움직이는 타워 역할을 하므로 타워는 보이지도 맞지도 않는다. 소환은 계속 타워가 맡는다
        private void SetTowerVisible(bool visible)
        {
            GetComponentInChildren<SpriteRenderer>(true).gameObject.SetActive(visible);
            GetComponentInChildren<TowerHpText>(true).gameObject.SetActive(visible);
            ColliderCompo.enabled = visible;
        }
                
        

        private void TowerDead()
        {
            //부서지는 연출이 끝난 뒤 승리 처리
            if (TryGetComponent(out TowerBreakEffect effect))
                effect.PlayBreak(Win);
            else
                Win();
        }

        private void Win()
        {
            GameSound.Play(lib => lib.victory);
            GameLoopManager.Instance.ChangeState(CurrentGameType.Victory);
            trigger.End(stage.getGold);
        }

        public void Start()
        {
            base.Update();
            foreach (var data in stage.stageDates)
            {
                data.isSpawn = false;
            }
            HpCompo.OnDamaged += HandleDamage;
        }

        private void HandleDamage()
        {
            HealthSystem hp = _boss != null ? _boss : HpCompo;
            foreach (var data in stage.stageDates)
            {
                if (data.IsTimed || data.percent <= 0 || Mathf.Approximately(data.percent, 100f) || data.isSpawn) continue;
                if (hp.GetPercentage() > data.percent) continue;

                data.isSpawn = true;
                StartCoroutine(SpawnGroup(data));
            }
        }


        protected override void Update()
        {
            if (_bossData != null && !_bossData.isSpawn) SpawnBoss();
            if (!_canCreate) return;
            for (int i = 0; i < stage.stageDates.Count; i++)
            {
                if (_count >= stage.stageDates.Count)
                    _count = 0;

                StageData data = stage.stageDates[_count++];

                if (data.IsTimed || !Mathf.Approximately(data.percent, 100f) || data.isSpawn)
                    continue;

                StartCoroutine(CreateEnemy(data));
                break;
            }

        }


        private IEnumerator CreateEnemy(StageData data)
        {
            _canCreate = false;
            data.isSpawn = data.once;
            yield return SpawnGroup(data);
            yield return new WaitForSeconds(data.nextWaitTime);
            _canCreate = true;
        }

        //spawnTime에 처음 소환하고, repeatInterval이 있으면 그 간격으로 계속 소환한다 (spawnTime이 0이면 첫 소환도 간격만큼 기다린다)
        private IEnumerator TimedSpawn(StageData data)
        {
            float wait = data.spawnTime > 0 ? data.spawnTime : Random.Range(data.repeatInterval.x, data.repeatInterval.y);
            while (true)
            {
                yield return new WaitForSeconds(wait);
                yield return SpawnGroup(data);
                if (data.repeatInterval.y <= 0) yield break;
                wait = Random.Range(data.repeatInterval.x, data.repeatInterval.y);
            }
        }

        private IEnumerator SpawnGroup(StageData data)
        {
            for (int i = 0; i < Mathf.Max(1, data.count); i++)
            {
                if (i > 0) yield return new WaitForSeconds(data.countInterval);
                bool bossAlive = _boss != null && !_boss.Dead;
                Vector3 spawnPos = bossAlive ? _boss.transform.position : transform.position;
                GameObject enemy = Instantiate(data.enemy.prefab, spawnPos, Quaternion.identity);
                if (enemy.TryGetComponent(out AbstractUnit unit))
                {
                    unit.HpCompo.Init(Mathf.RoundToInt(unit.UnitSo.maxHp * stage.enemyHpRate), unit.UnitSo);
                    unit.DamageRate = stage.enemyHpRate;
                }
                Debug.Log(enemy.name + "소환!");
            }
        }

        //보스는 스테이지 시작과 함께 타워 체력을 이어받아 소환되고, 보스가 죽으면 승리한다
        private void SpawnBoss()
        {
            _bossData.isSpawn = true;
            Vector3 spawnPos = transform.position + Vector3.right * stage.bossSpawnOffset;
            GameObject boss = Instantiate(_bossData.enemy.prefab, spawnPos, Quaternion.identity);
            _boss = boss.GetComponent<HealthSystem>();
            _boss.Init(stage.towerHp, _bossData.enemy);
            _boss.OnDamaged += HandleDamage;
            _boss.OnDeath += Win;

            //체력 텍스트는 보스 머리 위에만 띄운다
            TowerHpText hpText = Instantiate(GetComponentInChildren<TowerHpText>(true), boss.transform);
            hpText.SetHealth(_boss);
            float top = boss.GetComponentInChildren<SpriteRenderer>().bounds.max.y;
            hpText.transform.position = new Vector3(boss.transform.position.x, top + 0.2f, 0f);
            hpText.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            HpCompo.Init(stage.towerHp, UnitSo);
        }

    }
}
