using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// Raw Therapee: 등장할 때 R·G·B 룰렛을 돌리고, 멈춘 색에 따라 다른 스탯이 강화된다.
// 빨강 = 공격력, 초록 = 체력, 파랑 = 공격 속도 (배율은 프리팹 인스펙터에서 조절)
public class RawUnit : AbstractUnit
{
    [Serializable]
    public class ColorBuff
    {
        public string name;
        public Color color;
        public float damageRate = 1f;      // 공격력 배율
        public float attackSpeedRate = 1f; // 공격 속도 배율 (2면 쿨타임 절반)
        public float hpRate = 1f;          // 최대 체력 배율
    }

    [SerializeField] private List<ColorBuff> buffs = new()
    {
        new ColorBuff { name = "Red 공격력", color = Color.red, damageRate = 1.5f },
        new ColorBuff { name = "Green 체력", color = Color.green, hpRate = 1.5f },
        new ColorBuff { name = "Blue 공격속도", color = Color.blue, attackSpeedRate = 1.5f },
    };
    
    [Header("연출 모음집")]
    [SerializeField] private int rouletteRounds = 3;            // 몇 바퀴 돌고 멈출지
    [SerializeField] private float rouletteInterval = 0.05f;    // 처음 색 바뀌는 간격
    [SerializeField] private float rouletteSlowdown = 1.15f;    // 한 칸마다 느려지는 비율
    [SerializeField, Range(0f, 1f)] private float tint = 0.6f;  // 스프라이트에 색을 얼마나 입힐지

    public ColorBuff Buff { get; private set; }
    public float DamageRate => Buff.damageRate; // TypeChangeAttack에서 사용

    protected override void Awake()
    {
        Buff = buffs[UnityEngine.Random.Range(0, buffs.Count)]; // base.Awake → InitInfo에서 체력에 쓰므로 먼저 뽑음
        base.Awake();
        StartCoroutine(Roulette());//태어나자마자 룰렛
    }

    protected override void InitInfo()
    {
        base.InitInfo();
        HpCompo.Init(Mathf.RoundToInt(UnitSo.maxHp * Buff.hpRate), UnitSo);
    }

    public override void EndAttack()
    {
        base.EndAttack();
        // AttackState.Exit가 lastAttackTime을 지금으로 찍은 직후 → 쿨타임을 배율만큼 앞당김
        lastAttackTime -= UnitSo.attackCoolTime * (1f - 1f / Buff.attackSpeedRate);
    }

    private IEnumerator Roulette()//룰렛 연출 + 실제 선택(적용)
    {
        int steps = rouletteRounds * buffs.Count + buffs.IndexOf(Buff); // 마지막 칸이 뽑힌 색이 되도록
        float wait = rouletteInterval;
        for (int i = 0; i <= steps; i++)
        {
            RenderCompo.color = Color.Lerp(Color.white, buffs[i % buffs.Count].color, tint);
            yield return new WaitForSeconds(wait);
            wait *= rouletteSlowdown;
        }
        RenderCompo.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6).SetLink(gameObject); // 멈춘 색 강조
    }
}
