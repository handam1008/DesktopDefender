using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RYU.Script.Service.SpawnService
{
    //전투 중 숫자 키 1~5로 덱의 1~5번째 캐릭터를 소환한다 (작업 표시줄·소환 창 순서와 같다)
    public class SpawnHotkeys : MonoBehaviour
    {
        [SerializeField] private CharacterDataSoList characters;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || GameLoopManager.Instance == null || !GameLoopManager.Instance.IsBattling) return;

            CharacterDataSO[] deck = characters.InDeckDatas;
            for (int i = 0; i < deck.Length && i < 5; i++)
            {
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame || keyboard[Key.Numpad1 + i].wasPressedThisFrame)
                    ServiceLocator.Get<ISpawnService>().TrySpawn(deck[i]);
            }
        }
    }
}
