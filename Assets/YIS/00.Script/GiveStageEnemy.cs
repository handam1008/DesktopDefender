using RYU.Script.Tower;
using UnityEngine;

public class GiveStageEnemy : MonoBehaviour
{
    [SerializeField] private EnemySOList enemylist;
    private Tower tower;

    private void Awake()
    {
        tower = GetComponentInChildren<Tower>();        
    }

    private void OnEnable()
    {
        //enemylist.AddEnemy(tower.stage);
    }
}
    