using System.Collections.Generic;
using UnityEngine;

namespace RYU.Script.Charcter.Photoshop
{
    [CreateAssetMenu(fileName = "PhotoshopAttackSO", menuName = "SO/Attack/Photoshop")]
    public class PhotoshopAttackSO : AbstractAttackSO
    {
        public override void Attacking(AbstractUnit unit)
        {
            Vector2 center = (Vector2)unit.transform.position + new Vector2(2.2125f * unit.Dir, .0375f);
            var hit = new HashSet<HealthSystem>();
            foreach (var target in Physics2D.OverlapBoxAll(center, new Vector2(1.5f, 1.6f), 0f, unit.UnitSo.whatIsDetect))
            {
                var health = target.GetComponentInParent<HealthSystem>();
                if (health != null && hit.Add(health)) health.Damage(unit.UnitSo.attackDmg, unit);
            }
        }
    }
}
