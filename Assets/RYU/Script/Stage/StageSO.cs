using System;
using System.Collections.Generic;
using KSM._00.Scripts;
using UnityEngine;

namespace RYU.Script.Stage
{
    [Serializable]
    public class StageData
    {
        public EnemySO enemy;
        public float nextWaitTime;
        public int count;
        public float countInterval = 0.5f;
        public float percent;
        public bool once;
        public bool isSpawn;
        public bool isBoss;
        [Tooltip("0보다 크면 스테이지 시작 후 이 시간(초)에 소환한다")]
        public float spawnTime;
        [Tooltip("x~y초 무작위 간격으로 계속 소환한다. 0이면 반복하지 않는다")]
        public Vector2 repeatInterval;

        //시간으로 소환하는 적은 순서 소환·체력% 소환에서 빠진다
        public bool IsTimed => spawnTime > 0 || repeatInterval.y > 0;
    }
    
    [CreateAssetMenu(fileName = "StageSO", menuName = "RYU/StageSO", order = 0)]
    public class StageSO : ScriptableObject
    {
        public List<StageData> stageDates;
        public int getGold;
        public int towerHp = 1000;
        public int maxStorage = 1440;
        public float enemyHpRate = 1f;
        public float bossSpawnOffset;

     
    }
}