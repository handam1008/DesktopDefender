using UnityEngine;

[CreateAssetMenu(fileName = "ZimAttackSO", menuName = "Scriptable Objects/ZimAttackSO")]
public class ZimAttackSO : AbstractAttackSO
{

    public override void Attacking(AbstractUnit unit)
    {
        if (unit is not ZimUnit zim) return;


        foreach(ZimPancl pen in zim.Pens)
        {
            if (pen == null) continue;

            AbstractUnit target = zim.FindNearTarget();

            if(pen.Target == null)
            {
                if (target != null)
                {
                    pen.Launch(target);
                }
            }

            if(pen.IsConnected)
            {
                pen.Target.HpCompo.Damage(10, pen.Target);
                Debug.Log("아이고난 ㅈㄴ 아프다ㅏㅏㅏㅏㅏㅏㅏㅏㅏㅏ");
            }
        }
    }
}
