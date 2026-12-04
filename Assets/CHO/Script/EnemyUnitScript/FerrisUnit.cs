using System;
using UnityEngine;

public class FerrisUnit : AbstractUnit
{
    [NonSerialized] public bool nowholding;
    public GameObject windowSpawnRange;
    private float timer;

    private void FixedUpdate()
    {
        if (target == null) nowholding = false;


        if(nowholding && target != null)
        {
            timer += 0.2f;
            target.transform.position = new Vector2(transform.position.x, transform.position.y + 4);
            if(timer >= 0.8f)
            {
                UnitSo.moveSpeed *= 1;
            }
        }
    }

    private void OnDisable()
    {
        UnitSo.moveSpeed = Mathf.Abs(UnitSo.moveSpeed);
    }
}


