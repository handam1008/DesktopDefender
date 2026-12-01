using UnityEngine;

public class TuxAnimation : UnitAnimation
{
    public void Land()
    {
        GetComponentInParent<MoveSystem>().RbCompo.position +=
            Vector2.left * (24f / GetComponent<SpriteRenderer>().sprite.pixelsPerUnit);
    }
}
