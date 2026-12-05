using System;
using UnityEngine;

namespace RYU.Script.Apps
{
    //배경음악 재생 목록. 곡이 끝나면 다음 곡으로 넘어가고, 마지막 곡 다음은 처음으로 돌아간다
    [RequireComponent(typeof(AudioSource))]
    public class BgmPlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip[] playlist;
        [SerializeField] private bool playOnStart = true;

        private AudioSource _source;
        private bool _paused;
        private bool _wasPlaying;

        public int Count => playlist.Length;
        public int Index { get; private set; }
        public bool IsPlaying => _source.isPlaying;
        public bool IsPaused => _paused;
        public AudioClip Current => Count > 0 ? playlist[Index] : null;
        public float Time => _source.time;
        public event Action OnChanged;

        public AudioClip GetClip(int index) => playlist[index];

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = false;
        }

        private void Start()
        {
            if (playOnStart && Count > 0) Play(0);
        }

        private void Update()
        {
            //재생 중이던 곡이 끝났을 때만 넘긴다 (정지·일시정지는 그대로 둔다)
            if (_wasPlaying && !_source.isPlaying && !_paused)
                Play(Index + 1);
            _wasPlaying = _source.isPlaying;
        }

        public void Play(int index)
        {
            if (Count == 0) return;
            Index = (index % Count + Count) % Count;
            _source.clip = playlist[Index];
            _source.Play();
            _paused = false;
            OnChanged?.Invoke();
        }

        public void TogglePause()
        {
            if (Count == 0) return;
            if (_source.isPlaying)
            {
                _source.Pause();
                _paused = true;
            }
            else if (_paused)
            {
                _source.UnPause();
                _paused = false;
            }
            else Play(Index);
            OnChanged?.Invoke();
        }

        public void Stop()
        {
            _source.Stop();
            _paused = false;
            _wasPlaying = false;
            OnChanged?.Invoke();
        }

        public void Next() => Play(Index + 1);
        public void Previous() => Play(Index - 1);

        public void Seek(float seconds)
        {
            if (_source.clip == null) return;
            _source.time = Mathf.Clamp(seconds, 0f, _source.clip.length - 0.05f);
        }
    }
}
