using System;
using DevLib.ServiceLocator;
using UnityEngine;

namespace RYU.Script.Service.StorageService
{
    public class StorageService : MonoBehaviour, IStorageService
    {
        [SerializeField] private int maxStorage = 1440;
        //전투 시작 때 확보된 공간 비율과, 최대치까지 다 확보되는 데 걸리는 시간(초). 디스크 정리처럼 전투 중에만 늘어난다
        [SerializeField, Range(0f, 1f)] private float startReadyRatio = 0.2f;
        [SerializeField] private float fillSeconds = 45f;

        private float _ready;

        public int CurrentStorage { get; private set; }
        public int MaxStorage => maxStorage;
        public int ReadyStorage => Mathf.FloorToInt(_ready);
        public event Action OnChanged;

        private void Awake()
        {
            ServiceLocator.Register<IStorageService>(this);
            _ready = maxStorage;
        }

        private void OnDestroy()
        {
            ServiceLocator.UnRegister<IStorageService>();
        }

        private void Update()
        {
            if (_ready >= maxStorage || !GameLoopManager.Instance.IsBattling) return;

            float perSecond = maxStorage * (1f - startReadyRatio) / Mathf.Max(0.01f, fillSeconds);
            _ready = Mathf.Min(maxStorage, _ready + perSecond * Time.deltaTime);
        }

        public bool AddStorage(int kb)
        {
            CurrentStorage += kb;
            OnChanged?.Invoke();
            return true;
        }

        public void MinusStorage(int kb)
        {
            CurrentStorage = Mathf.Max(0, CurrentStorage - kb);
            OnChanged?.Invoke();
        }

        //스테이지가 시작될 때 불린다. 확보된 공간을 처음 비율로 되돌린다
        public void SetMaxStorage(int kb)
        {
            maxStorage = kb;
            _ready = kb * startReadyRatio;
            OnChanged?.Invoke();
        }
    }
}
