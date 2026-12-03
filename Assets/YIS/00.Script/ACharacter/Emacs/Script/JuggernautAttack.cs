using UnityEngine;

[CreateAssetMenu(fileName = "JuggernautAttack", menuName = "SO/JuggernautAttack")]
public class JuggernautAttack : AbstractAttackSO
{
    public Vector2 boxSize;

    

    public override void Attacking(AbstractUnit unit)
    {
        var col = Physics2D.OverlapBoxAll(unit.transform.position + new Vector3(-1, 0, 0), boxSize, 0f, unit.UnitSo.whatIsDetect);
        if (col.Length > 0)
        {
            foreach (Collider2D coll in col)
            {
                if (coll.TryGetComponent(out HealthSystem healthSystem))
                {
                    healthSystem.Damage(unit.UnitSo.attackDmg, unit);
                    CountKillUnits(healthSystem, unit);
                }
            }
        }

    }

    private void CountKillUnits(HealthSystem healthSystem, AbstractUnit unit)
    {
        if (!healthSystem.Dead) return;

        Emcas emcas = unit as Emcas;

        ++emcas.killcount;
        Debug.Log($"{emcas.killcount} 카운트 ㄱㄱ");

        if (emcas.killcount >= 10)
        {
            Debug.Log("각성!!!!!!");

            unit.UnitSo.attackCoolTime = 0;
            unit.UnitSo.attackDmg *= 30;
            unit.UnitSo.moveSpeed *= 4;
        }



    }
}
