using DevLib.SoundSystem.Runtime;
using UnityEngine;

namespace RYU.Script.Sound
{
    //게임 공통 효과음·배경음 묶음. 유닛별 공격음은 각 UnitSO.attackSound에 둔다
    [CreateAssetMenu(fileName = "SoundLibrary", menuName = "RYU/SoundLibrary", order = 0)]
    public class SoundLibrary : ScriptableObject
    {
        [Header("BGM")]
        public SoundClipSO battleBgm;
        public SoundClipSO bossBgm;
        public SoundClipSO victory;

        [Header("UI")]
        public SoundClipSO stageEnter;
        public SoundClipSO battleStart;
        public SoundClipSO gold;
        public SoundClipSO newCharacterReward;
        public SoundClipSO levelUp;
        public SoundClipSO windowClose;
        public SoundClipSO windowPin;

        [Header("Battle")]
        public SoundClipSO summon;
        public SoundClipSO allyHit;
        public SoundClipSO enemyHit;
        public SoundClipSO enemyDeath;
        public SoundClipSO knockback;
        public SoundClipSO enemyTowerHit;

        [Header("Gacha")]
        public SoundClipSO gachaStart;
        public SoundClipSO gachaInstall;
        public SoundClipSO revealTrash;
        public SoundClipSO revealNormal;
        public SoundClipSO revealRare;
        public SoundClipSO revealHidden;
        public SoundClipSO gachaNew;
        public SoundClipSO gachaDuplicate;
    }
}
