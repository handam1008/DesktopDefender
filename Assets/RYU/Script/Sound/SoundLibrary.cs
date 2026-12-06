using DevLib.SoundSystem.Runtime;
using UnityEngine;

namespace RYU.Script.Sound
{
    //게임 공통 효과음·배경음 묶음. 유닛별 공격음은 각 UnitSO.attackSound에 둔다
    [CreateAssetMenu(fileName = "SoundLibrary", menuName = "RYU/SoundLibrary", order = 0)]
    public class SoundLibrary : ScriptableObject
    {
        [Tooltip("음량 설정(SoundSettings)을 적용할 믹서")]
        public UnityEngine.Audio.AudioMixer mixer;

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
        //돈이 모자라거나 막힌 버튼을 눌렀을 때 (윈도우 에러음)
        public SoundClipSO error;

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
