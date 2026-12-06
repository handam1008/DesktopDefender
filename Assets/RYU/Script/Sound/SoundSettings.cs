using UnityEngine;
using UnityEngine.Audio;

namespace RYU.Script.Sound
{
    //음량 설정을 저장하고 Main 믹서에 적용한다. 값은 0~1, 믹서에는 dB로 넣는다
    public static class SoundSettings
    {
        public const string Master = "MasterVolume";
        public const string Music = "MusicVolume";
        public const string Effects = "EffectsVolume";
        private const string MuteKey = "Muted";

        private static AudioMixer _mixer;

        public static void Init(AudioMixer mixer)
        {
            _mixer = mixer;
            Apply();
        }

        public static float Get(string key) => PlayerPrefs.GetFloat(key, 1f);

        public static void Set(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
            Apply();
        }

        public static bool Muted
        {
            get => PlayerPrefs.GetInt(MuteKey, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(MuteKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Apply();
            }
        }

        private static void Apply()
        {
            if (_mixer == null) return;
            _mixer.SetFloat(Master, ToDb(Muted ? 0f : Get(Master)));
            _mixer.SetFloat(Music, ToDb(Get(Music)));
            _mixer.SetFloat(Effects, ToDb(Get(Effects)));
        }

        private static float ToDb(float value) => value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f;
    }
}
