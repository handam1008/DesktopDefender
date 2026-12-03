using RYU.Script.Charcter;

namespace RYU.Script.Service.SpawnService
{
    public interface ISpawnService
    {
        event System.Action<CharacterDataSO, float> Spawned;
        bool TrySpawn(CharacterDataSO data);
        float GetRemainingCooldown(CharacterDataSO data);
        bool CanSpawn(CharacterDataSO data);
    }
}
