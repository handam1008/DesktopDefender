using RYU.Script.Stage;
using UnityEngine;
using System.Collections;

public class Tux : AbstractUnit
{
    [SerializeField] private GameObject barria;
    bool nowbarrialing = false; 
    [SerializeField] private StageSO stage;
    [SerializeField] private TestGameEndTrigger trigger;
    

    private void OnEnable()
    {
        barria.SetActive(true);
        HpCompo.CanTakedamage += BarrialOff;
    }

    private void HandleDamage()
    {
        foreach (var data in stage.stageDates)
        {
            if (data.percent <= 0 || Mathf.Approximately(data.percent, 100f) || data.isSpawn) continue;
            if (HpCompo.GetPercentage() > data.percent) continue;

            data.isSpawn = true;
            Instantiate(data.enemy.prefab, transform.position, Quaternion.identity);
        }
    }


    

    private void OnDisable()
    {
        HpCompo.Init(UnitSo.maxHp, UnitSo);
    }

    public bool BarrialOff(int dmg)
    {
        if(nowbarrialing) return nowbarrialing;
        
        if (dmg >= 300)
        {
            nowbarrialing = true;
            barria.SetActive(nowbarrialing);
            Debug.Log("가드브레이크");
        }
        else Debug.Log("텐카이");
            return nowbarrialing;
    }
    private void OnDestroy()
    {
        HpCompo.CanTakedamage -= BarrialOff;
    }
}





