using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.Apps
{
    //Windows Media Player 창: 배경음악 재생 목록에서 곡을 고르고 재생·일시정지·정지·이전·다음을 한다
    public class MediaPlayerApp : MonoBehaviour
    {
        [SerializeField] private BgmPlayer bgm;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI timeText;
        [SerializeField] private TextMeshProUGUI playLabel;
        [SerializeField] private Slider progress;
        [SerializeField] private Transform playlistContent;
        [SerializeField] private Button playlistItem;
        [SerializeField] private Color currentColor = new Color32(0x31, 0x6A, 0xC5, 0xFF);

        private Button[] _items;
        private bool _syncing;

        private void Awake()
        {
            playlistItem.gameObject.SetActive(false);
            _items = new Button[bgm.Count];
            for (int i = 0; i < bgm.Count; i++)
            {
                int index = i;
                Button item = Instantiate(playlistItem, playlistContent);
                item.gameObject.SetActive(true);
                item.GetComponentInChildren<TextMeshProUGUI>().SetText($"{i + 1}. {bgm.GetClip(i).name}");
                item.onClick.AddListener(() => bgm.Play(index));
                _items[i] = item;
            }

            progress.onValueChanged.AddListener(value =>
            {
                if (!_syncing && bgm.Current != null) bgm.Seek(value * bgm.Current.length);
            });
        }

        private void OnEnable()
        {
            bgm.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            bgm.OnChanged -= Refresh;
        }

        public void TogglePause() => bgm.TogglePause();
        public void Stop() => bgm.Stop();
        public void Next() => bgm.Next();
        public void Previous() => bgm.Previous();

        private void Refresh()
        {
            titleText.SetText(bgm.Current != null ? bgm.Current.name : "재생 목록이 비어 있습니다");
            playLabel.SetText(bgm.IsPlaying ? "Ⅱ" : "▶");
            for (int i = 0; i < _items.Length; i++)
                _items[i].GetComponentInChildren<TextMeshProUGUI>().color = i == bgm.Index ? currentColor : Color.black;
        }

        private void Update()
        {
            AudioClip clip = bgm.Current;
            float length = clip != null ? clip.length : 0f;
            float time = bgm.IsPlaying || bgm.IsPaused ? bgm.Time : 0f;

            _syncing = true;
            progress.value = length > 0f ? time / length : 0f;
            _syncing = false;
            timeText.SetText("{0:00}:{1:00} / {2:00}:{3:00}", (int)time / 60, (int)time % 60, (int)length / 60, (int)length % 60);
        }
    }
}
