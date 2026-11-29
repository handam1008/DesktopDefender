using UnityEngine;

[CreateAssetMenu(fileName = "Boom", menuName = "SO/Boom")]
public class Boom : AbstractAttackSO
{
    [SerializeField] private float boomRange = 3;

    // 공격 애니메이션의 Attack 이벤트에서 호출됨 → 폭발 범위 안 아군 전부에게 데미지.
    // 자폭(사망)은 여기서 하지 않고, 공격 애니메이션이 끝날 때(AnimEnd) RmrfAttackState가 Dead로 바꾼다.
    public override void Attacking(AbstractUnit unit)
    {
        foreach (Collider2D c in DetectedBoomRange(unit))
        {
            if (c.TryGetComponent(out HealthSystem hp))
                hp.Damage(unit.UnitSo.attackDmg, unit);
        }
    }

    private Collider2D[] DetectedBoomRange(AbstractUnit unit)
    {
        return Physics2D.OverlapCircleAll(unit.transform.position, boomRange, unit.UnitSo.whatIsDetect);
    }
}
