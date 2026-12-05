using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Pool;
using RYU.Script.Service.StorageService;
using UnityEngine;
using System.Collections.Generic;

namespace RYU.Script.Service.SpawnService
{
    public class CharacterSpawnService : MonoBehaviour, ISpawnService, IPoolable
    {
        [SerializeField] private Transform baseSpawnPoint;
        private Dictionary<CharacterDataSO, float> _nextSpawnTime = new();
        public event System.Action<CharacterDataSO, float> Spawned;

        public float GetRemainingCooldown(CharacterDataSO data)
        {
            return _nextSpawnTime.TryGetValue(data, out float next)
                ? Mathf.Max(0f, next - Time.time) : 0f;
        }

        private void Awake()
        {
            ServiceLocator.Register<ISpawnService>(this);
        }
        
        //쿨타임이 끝났고 확보된 공간 안에 생산 저장공간이 들어갈 때만 소환할 수 있다
        public bool CanSpawn(CharacterDataSO data)
        {
            IStorageService storage = ServiceLocator.Get<IStorageService>();
            return GetRemainingCooldown(data) <= 0f
                   && storage.CurrentStorage + data.spawnStorage <= storage.ReadyStorage;
        }

        public bool TrySpawn(CharacterDataSO data)
        {
            if (!CanSpawn(data)) return false;

            IStorageService storage = ServiceLocator.Get<IStorageService>();
            GameObject character = Instantiate(data.prefab, baseSpawnPoint.position, Quaternion.identity);
            int used = data.spawnStorage;
            storage.AddStorage(data.spawnStorage);
            character.GetComponent<AbstractUnit>().UnitAnimCompo.OnAttacked += () =>
            {
                used += data.attackStorage;
                storage.AddStorage(data.attackStorage);
            };
            character.GetComponent<HealthSystem>().OnDeath += () => storage.MinusStorage(used);
            _nextSpawnTime[data] = Time.time + data.spawnCoolTime;
            Spawned?.Invoke(data, _nextSpawnTime[data]);
            Sound.GameSound.Play(lib => lib.summon);
            return true;
        }

        public string ItemName => "CharacterSpawnService";
        public GameObject GetGameObject()
        {
            return gameObject;
        }

        public void ResetItem()
        {
            
        }
    }
}
