using RYU.Script.Charcter;
using UnityEngine;

public class PowerUpManger : MonoBehaviour
{
    [SerializeField]private CharacterDataSoList CharacterDataSoList;

    public int CharacterNumber { get; private set; }

    public static PowerUpManger instance;

    private void Awake()
    {
        instance = this;
    }

    public void LevelPowerUp() => TryLevelPowerUp();

    public bool TryLevelPowerUp()
    {
        CharacterDataSO charater = CharacterDataSoList.charcterDatas[CharacterNumber];
        return PowerUPCalc.PowerUp(charater);
    }

    public void ChageNumberCharacter(int number)
    {
        CharacterNumber = number;
    }
}
