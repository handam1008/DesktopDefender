using KSM._00.Scripts;
using RYU.Script.Stage;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemySOList", menuName = "SO/EnemySOList")]
public class EnemySOList : ScriptableObject
{
    public EnemySO[] allenemis;

    public EnemySO[] foundEnenmies;

    public void AddEnemy(StageSO stageEnemy)
    {
        EnemySO[] enemy = stageEnemy.stageDates
            .Select(x => x.enemy)
            .Distinct()
            .ToArray();
        
        foundEnenmies = foundEnenmies.Concat(enemy).Distinct().ToArray();
    }

}
