using System.Collections.Generic;
using KSM._00.Scripts;
using UnityEngine;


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
        public int maxHp;
        public LayerMask whatIsDetect;
        public UnitType unitType;
        public List<float> knockbackList = new();
        
        [Header("Attack Setting")]
        
        public float attackRange;
        public float attackCoolTime;
        public int attackDmg;
        //공격이 들어가는 순간 재생 (비워두면 무음)
        public DevLib.SoundSystem.Runtime.SoundClipSO attackSound;
       
        


    }