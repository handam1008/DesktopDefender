using System;
using System.Collections;
using System.Collections.Generic;
using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using RYU.Script.Apps;
using RYU.Script.Stage;
using UnityEngine;

namespace RYU.Script.Sound
{
    //씬마다 하나 둔다. 효과음 재생 창구이자, 전투가 시작·끝날 때 배경음을 바꾼다
    public class GameSound : MonoBehaviour
    {
        [SerializeField] private SoundLibrary library;
        [Tooltip("바탕화면 배경음(미디어 플레이어 재생 목록). 전투 중에는 멈춘다")]
        [SerializeField] private BgmPlayer desktopBgm;
        [Tooltip("이 씬에 들어오면 바로 트는 배경음 (가챠 씬)")]
        [SerializeField] private SoundClipSO sceneBgm;
        [Tooltip("전투가 끝나고 바탕화면 배경음을 다시 틀 때까지 기다리는 시간 (승리 징글 길이)")]
        [SerializeField] private float resumeDelay = 4f;

        //같은 소리가 한 프레임에 여러 번 겹쳐 터지지 않게 막는 간격
        private const float MinInterval = 0.06f;
        private static readonly Dictionary<SoundClipSO, float> LastPlayed = new();

        //도메인 리로드를 끈 플레이 모드에서는 이전 플레이의 시간이 남아 소리가 막히므로 매번 비운다
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetLastPlayed() => LastPlayed.Clear();

        public static SoundLibrary Lib { get; private set; }

        private bool _battling;
        private bool _bossStage;
        private bool _pausedDesktop;

        private void Awake()
        {
            Lib = library;
            Tower.Tower.StageStarted += OnStageStarted;
        }

        private void OnDestroy()
        {
            Tower.Tower.StageStarted -= OnStageStarted;
            if (Lib == library) Lib = null;
        }

        private void Start()
        {
            //믹서 값은 Awake에서 넣으면 적용되지 않을 때가 있어 Start에서 넣는다
            SoundSettings.Init(library.mixer);
            if (sceneBgm != null) ServiceLocator.Get<IAudioService>()?.PlayBgm(sceneBgm);
        }

        public static void Play(Func<SoundLibrary, SoundClipSO> pick)
        {
            if (Lib != null) Play(pick(Lib));
        }

        public static void Play(SoundClipSO clip)
        {
            if (clip == null || clip.clip == null) return;
            float now = Time.unscaledTime;
            if (LastPlayed.TryGetValue(clip, out float last) && now - last < MinInterval) return;
            LastPlayed[clip] = now;
            ServiceLocator.Get<IAudioService>()?.PlaySfx(clip);
        }

        private void OnStageStarted(StageSO stage)
        {
            _bossStage = stage.stageDates.Exists(data => data.isBoss);
        }

        private void Update()
        {
            bool battling = GameLoopManager.Instance != null && GameLoopManager.Instance.IsBattling;
            if (battling == _battling) return;
            _battling = battling;

            if (battling) StartBattle();
            else StartCoroutine(EndBattle());
        }

        private void StartBattle()
        {
            if (desktopBgm != null && desktopBgm.IsPlaying)
            {
                desktopBgm.TogglePause();
                _pausedDesktop = true;
            }
            Play(library.battleStart);
            SoundClipSO bgm = _bossStage ? library.bossBgm : library.battleBgm;
            if (bgm != null) ServiceLocator.Get<IAudioService>()?.PlayBgm(bgm);
        }

        private IEnumerator EndBattle()
        {
            ServiceLocator.Get<IAudioService>()?.StopBgm();
            yield return new WaitForSeconds(resumeDelay);
            if (_battling || !_pausedDesktop) yield break;

            _pausedDesktop = false;
            if (desktopBgm != null && desktopBgm.IsPaused) desktopBgm.TogglePause();
        }
    }
}
