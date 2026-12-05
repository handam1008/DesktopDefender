using System.Collections;
using System.Linq;
using RYU.Script.Charcter;
using TMPro;
using UnityEngine;

namespace RYU.Script.UI
{
    public class NetworkStageWindow : MonoBehaviour
    {
        [SerializeField] private TaskbarWindow window;
        [SerializeField] private NetworkStageItem[] items;
        [SerializeField] private TextMeshProUGUI clearCountText;
        [SerializeField] private CharacterDataSoList characters;
        [SerializeField] private TutorialFlow tutorial;

        [Header("Dialogs")]
        [SerializeField] private GameObject errorDialog;
        [SerializeField] private TextMeshProUGUI errorText;
        [SerializeField] private GameObject connectDialog;
        [SerializeField] private TextMeshProUGUI connectText;
        [SerializeField] private RectTransform connectFill;
        [SerializeField] private float connectTime = 1f;

        private const string ClearKey = "StageCleared";
        private NetworkStageItem _current;

        private void Awake()
        {
            //저장된 진행도 복원 (앞 스테이지부터 순서대로 깬 수)
            int cleared = PlayerPrefs.GetInt(ClearKey, 0);
            for (int i = 0; i < cleared && i < items.Length; i++)
            {
                items[i].SetCleared();
                GiveReward(items[i]);
                if (i + 1 < items.Length) items[i + 1].Unlock();
            }
        }

        private void OnEnable()
        {
            errorDialog.SetActive(false);
            connectDialog.SetActive(false);
            RefreshClearCount();
        }

        public void Select(NetworkStageItem item)
        {
            if (connectDialog.activeSelf) return;

            if (_current != null)
                ShowError($"이미 \\\\{_current.ComputerName}에 연결되어 있습니다.");
            else if (!item.Unlocked)
                ShowError($"\\\\{item.ComputerName}에 액세스할 수 없습니다.\n이전 컴퓨터를 먼저 정리하세요.");
            else if (item.Stage == null)
                ShowError($"\\\\{item.ComputerName}을(를) 찾을 수 없습니다.\n아직 준비 중인 컴퓨터입니다.");
            else
                StartCoroutine(Connect(item));
        }

        private IEnumerator Connect(NetworkStageItem item)
        {
            connectText.SetText($"\\\\{item.ComputerName}에 연결하는 중...");
            connectDialog.SetActive(true);
            Sound.GameSound.Play(lib => lib.stageEnter);
            for (float t = 0f; t < connectTime; t += Time.deltaTime)
            {
                connectFill.anchorMax = new Vector2(t / connectTime, 1f);
                yield return null;
            }

            _current = item;
            item.Stage.SetActive(true);
            GameLoopManager.Instance.ChangeState(CurrentGameType.Bettling);
            gameObject.SetActive(false);
        }

        public void OnStageCleared()
        {
            if (_current != null)
            {
                _current.SetCleared();
                if (GiveReward(_current))
                {
                    Sound.GameSound.Play(lib => lib.newCharacterReward);
                    tutorial.OnRewardGiven(_current.ClearReward);
                }
                int next = System.Array.IndexOf(items, _current) + 1;
                if (next < items.Length)
                    items[next].Unlock();
                PlayerPrefs.SetInt(ClearKey, Mathf.Max(PlayerPrefs.GetInt(ClearKey, 0), next));
                PlayerPrefs.Save();
                _current = null;
            }

            window.Show();
        }

        //스테이지 보상 캐릭터를 보유 목록에 넣는다 (덱 고정은 플레이어가 직접). 새로 줬으면 true
        private bool GiveReward(NetworkStageItem item)
        {
            var reward = item.ClearReward;
            if (reward == null || characters.currentCharacter.Contains(reward)) return false;

            characters.currentCharacter = characters.currentCharacter.Append(reward).ToArray();
            return true;
        }

        public void OnStageFailed()
        {
            _current = null;
            window.Show();
            tutorial.OnStageFailed();
        }

        public void ShowError(string message)
        {
            errorText.SetText(message);
            errorDialog.SetActive(true);
        }

        public void CloseError()
        {
            errorDialog.SetActive(false);
        }

        private void RefreshClearCount()
        {
            int cleared = 0;
            foreach (var item in items)
                if (item.Cleared) cleared++;
            clearCountText.SetText($"정리 완료: {cleared} / {items.Length}");
        }
    }
}
