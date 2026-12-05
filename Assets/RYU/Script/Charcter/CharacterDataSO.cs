using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace RYU.Script.Charcter
{
    public enum CharcterRank
    {
        TRASH,
        NORMAL,
        RARE,
        HIDDEN
    }
    
    [CreateAssetMenu(fileName = "CharcterDataSo", menuName = "RYU/CharcterDataSo", order = 0)]
    public class CharacterDataSO : UnitSO
    {
        [Header("기본")]
        public CharcterRank charcterRank;
        public int number = 0;
        [Header("강한상대")]
       [field:SerializeField] public List<TypeDamage> WhatIsStrong { get; private set; }
        
        [Header("레벨")]
        [SerializeField, FormerlySerializedAs("level")] private int startingLevel = 1;
        [SerializeField] private bool isTower;
        [SerializeField, HideInInspector] private string progressionId;
        public bool IsTower => isTower;
        public string LevelSaveKey => "CharacterLevel_" + progressionId;

        public int level
        {
            get => Mathf.Clamp(Application.isPlaying && !string.IsNullOrEmpty(progressionId)
                ? PlayerPrefs.GetInt(LevelSaveKey, startingLevel) : startingLevel, 1, PowerUPCalc.MaxLevel);
            set
            {
                int next = Mathf.Clamp(value, 1, PowerUPCalc.MaxLevel);
                if (Application.isPlaying && !string.IsNullOrEmpty(progressionId))
                {
                    PlayerPrefs.SetInt(LevelSaveKey, next);
                    PlayerPrefs.Save();
                }
                else startingLevel = next;
            }
        }

        public override int maxHp
        {
            get => PowerUPCalc.GetHealth(this, level);
            set => base.maxHp = isTower
                ? value - (level - 1) * PowerUPCalc.TowerHpPerLevel
                : Mathf.RoundToInt(value / PowerUPCalc.Multiplier(level));
        }

        public float ExactAttackDamage => PowerUPCalc.GetDamage(this, level);
        public override int attackDmg
        {
            get => Mathf.RoundToInt(ExactAttackDamage);
            set => base.attackDmg = Mathf.RoundToInt(value / (isTower ? 1f : PowerUPCalc.Multiplier(level)));
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            string path = UnityEditor.AssetDatabase.GetAssetPath(this);
            if (!string.IsNullOrEmpty(path)) progressionId = UnityEditor.AssetDatabase.AssetPathToGUID(path);
        }
#endif
        
        
        [Header("저장공간")]
        public int spawnStorage;
        public int attackStorage;

        [field:SerializeField] public float Weight { get; private set; }
        public float spawnCoolTime;

        
    }
}
