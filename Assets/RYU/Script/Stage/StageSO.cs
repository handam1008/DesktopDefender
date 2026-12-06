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
        //보스로 소환된 적이 살아 있는 동안 다른 적들은 타워 대신 보스 위치에서 소환된다
        public bool isBoss;
    }
    
    [CreateAssetMenu(fileName = "StageSO", menuName = "RYU/StageSO", order = 0)]
    public class StageSO : ScriptableObject
    {
        public List<StageData> stageDates;
        public int getGold;
        public int towerHp = 1000;
        public int maxStorage = 1440;
        //이 스테이지에서 소환되는 적의 체력 배율 (냥코대전쟁의 스테이지 배율처럼 1 = 원본)
        public float enemyHpRate = 1f;
        //보스가 타워보다 이만큼 뒤(오른쪽)에서 나와 걸어온다
        public float bossSpawnOffset;

     
    }
}