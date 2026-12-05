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
        var stage = tower.Stage;

        enemylist.AddEnemy(stage);
        
    }
}
    