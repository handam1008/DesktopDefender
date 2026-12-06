using System.Collections.Generic;
using KSM._00.Scripts;
using UnityEngine;
using UnityEngine.Serialization;


    [CreateAssetMenu(fileName = "SO", menuName = "Enemy", order = 0)]
    public class  UnitSO : ScriptableObject
    {
        [Header("Default Enemy Setting")]
        public string Name;
        [TextArea]public string Description;
        public Sprite sprite;
        public GameObject prefab;   
        public RuntimeAnimatorController animatorController;
        public float moveSpeed;
        [SerializeField, FormerlySerializedAs("maxHp")] private int baseMaxHp;
        public int BaseMaxHp => baseMaxHp;
        public virtual int maxHp { get => baseMaxHp; set => baseMaxHp = value; }
        public LayerMask whatIsDetect;
        public UnitType unitType;
        public List<float> knockbackList = new();
        
        [Header("Attack Setting")]
        
        public float attackRange;
        public float attackCoolTime;
        [SerializeField, FormerlySerializedAs("attackDmg")] private int baseAttackDmg;
        public int BaseAttackDmg => baseAttackDmg;
        public virtual int attackDmg { get => baseAttackDmg; set => baseAttackDmg = value; }

        public void SetBaseStats(int hp, int damage)
        {
            baseMaxHp = hp;
            baseAttackDmg = damage;
        }
        //공격이 들어가는 순간 재생 (비워두면 무음)
        public DevLib.SoundSystem.Runtime.SoundClipSO attackSound;
       
        


    }
