using System.Collections.Generic;
using UnityEngine;

public class ZimUnit : AbstractUnit
{
    [SerializeField] private ZimPancl[] _pen = new ZimPancl[4];
    [SerializeField] private float _dectRange;
    [SerializeField] private LayerMask _whatIsUnit;

    public IReadOnlyList<ZimPancl> Pens =>_pen;

    public bool IsAssined(AbstractUnit target)
    {
        foreach(ZimPancl pen in _pen)
        {
            if (pen != null && pen.Target == target)
            {
                return true;
            }
        }
         return false;
    }

    public AbstractUnit FindNearTarget()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(transform.position, _dectRange, _whatIsUnit);
        AbstractUnit realTarget = null;
        float nearestDistance = float.MaxValue;

        foreach (Collider2D col in targets)
        {
            AbstractUnit unit = col.GetComponentInParent<AbstractUnit>();

            if (unit == null || unit == this) continue;

            if (IsAssined(unit)) continue;

            float dis = Vector2.Distance(unit.transform.position, transform.position);

            if (dis < nearestDistance)
            {
                nearestDistance = dis;
                realTarget = unit;
            }
        }
        return realTarget;
    }
}