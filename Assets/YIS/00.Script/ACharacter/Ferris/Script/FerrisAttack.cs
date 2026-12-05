using UnityEngine;

[CreateAssetMenu(fileName = "FerrisAttack", menuName = "SO/FerrisAttack")]
public class FerrisAttack : AbstractAttackSO
{
    [SerializeField] private GameObject appWindow;
    

    public override void Attacking(AbstractUnit unit)
    {
        if (unit is not FerrisUnit ferris) return;


        if(ferris.nowholding)
        {
            Instantiate(appWindow, new Vector2(Random.Range(0, ferris.windowSpawnRange.transform.position.x /2), ferris.windowSpawnRange.transform.position.y / 2), Quaternion.identity);
        }
        else
        {
             ferris.nowholding = true;
        }
    }
}
