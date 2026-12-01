using UnityEngine;

// Raw Therapee 기본 공격: 가장 가까운 아군에게 데미지.
// 색 룰렛·스탯 강화는 RawUnit이 담당하고, 여기서는 공격력 배율만 적용한다.
[CreateAssetMenu(fileName = "TypeChangeAttack(RawTherapee)", menuName = "SO/TypeChangeAttack(RawTherapee)")]
public class TypeChangeAttack : AbstractAttackSO
{
    public override void Attacking(AbstractUnit unit)
    {
        Collider2D target = unit.NearTarget();
        if (target == null || !target.TryGetComponent(out HealthSystem hp)) return;

        float rate = unit is RawUnit raw ? raw.DamageRate : 1f;
        hp.Damage(Mathf.RoundToInt(unit.UnitSo.attackDmg * rate), unit);
    }
}
