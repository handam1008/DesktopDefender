using UnityEngine;
using RYU.Script.Charcter;

public static class PowerUPCalc
{
    public const int MaxLevel = 20;
    public const int TowerHpPerLevel = 100;

    public static float Multiplier(int level) => 1f + .15f * (Mathf.Clamp(level, 1, MaxLevel) - 1);

    public static int GetHealth(CharacterDataSO data, int level) => data.IsTower
        ? data.BaseMaxHp + (Mathf.Clamp(level, 1, MaxLevel) - 1) * TowerHpPerLevel
        : Mathf.RoundToInt(data.BaseMaxHp * Multiplier(level));

    public static float GetDamage(CharacterDataSO data, int level) =>
        data.BaseAttackDmg * (data.IsTower ? 1f : Multiplier(level));

    public static int GetCost(CharacterDataSO data)
    {
        if (data.level >= MaxLevel) return 0;
        int price = data.IsTower ? 500 : data.charcterRank switch
        {
            CharcterRank.TRASH => 200,
            CharcterRank.NORMAL => 300,
            CharcterRank.RARE => 450,
            CharcterRank.HIDDEN => 600,
            _ => 300
        };
        return data.level * price;
    }

    public static bool PowerUp(CharacterDataSO data)
    {
        if (data == null || data.level >= MaxLevel) return false;
        data.level++;
        return true;
    }
}
