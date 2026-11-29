using System.Collections;
using System.Linq;
using DG.Tweening;
using RYU.Script.Charcter;
using RYU.Script.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.Gacha
{
    public class GachaScreen : MonoBehaviour
    {
        [SerializeField] private CharacterDataSoList characters;
        [SerializeField] private SetTaskbarUISlot taskbar;
        [SerializeField] private Image background;
        [SerializeField] private Image flash;
        [SerializeField] private RectTransform installWindow;
        [SerializeField] private RectTransform progressFill;
        [SerializeField] private TextMeshProUGUI installText;
        [SerializeField] private RectTransform resultCard;
        [SerializeField] private Image resultIcon;
        [SerializeField] private TextMeshProUGUI rankText;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI infoText;
        [SerializeField] private Button confirmButton;

        private void Awake() => confirmButton.onClick.AddListener(() => gameObject.SetActive(false));

        private void OnDisable()
        {
            StopAllCoroutines();
            DOTween.Kill(rankText.transform);
        }

        public void Play()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            StartCoroutine(Run(Pick()));
        }

        private CharacterDataSO Pick()
        {
            float n = Random.Range(0f, characters.charcterDatas.Sum(c => c.Weight));
            foreach (CharacterDataSO data in characters.charcterDatas)
            {
                if (n < data.Weight) return data;
                n -= data.Weight;
            }
            return characters.charcterDatas[^1];
        }

        private IEnumerator Run(CharacterDataSO data)
        {
            bool isNew = !characters.currentCharacter.Contains(data);
            if (isNew) characters.currentCharacter = characters.currentCharacter.Append(data).ToArray();
            else PowerUPCalc.PowerUp(ref data.level, ref data.maxHp, ref data.attackDmg);
            taskbar.SetUI();

            background.color = new Color32(0, 78, 152, 255);
            flash.color = Color.clear;
            resultCard.gameObject.SetActive(false);
            confirmButton.gameObject.SetActive(false);
            installWindow.gameObject.SetActive(true);
            installWindow.localScale = Vector3.one * 0.6f;
            installWindow.DOScale(1f, 0.25f).SetEase(Ease.OutBack);

            for (float t = 0f; t < 1.8f; t += Time.deltaTime)
            {
                progressFill.anchorMax = new Vector2(t / 1.8f, 1f);
                installText.text = "압축 푸는 중: " + characters.charcterDatas[(int)(t * 12f) % characters.charcterDatas.Length].Name + ".exe";
                yield return null;
            }

            progressFill.anchorMax = Vector2.one;
            installText.text = "설치 완료 중...";
            yield return installWindow.DOShakeAnchorPos(0.5f, 25f, 30).WaitForCompletion();

            installWindow.gameObject.SetActive(false);
            flash.color = Color.white;
            flash.DOFade(0f, 0.7f);
            background.color = RankColor(data.charcterRank);

            resultCard.gameObject.SetActive(true);
            resultCard.localScale = Vector3.zero;
            resultCard.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
            resultIcon.sprite = data.sprite;
            rankText.text = data.charcterRank switch
            {
                CharcterRank.RARE => "★ 희귀 ★",
                CharcterRank.HIDDEN => "★★ 히든 ★★",
                _ => "일반"
            };
            rankText.transform.localScale = Vector3.one;
            rankText.transform.DOScale(1.15f, 0.4f).SetLoops(-1, LoopType.Yoyo);
            nameText.text = data.Name + ".exe 설치 완료!";
            infoText.text = isNew ? "새 캐릭터가 덱에 추가되었습니다!" : "이미 있는 캐릭터라서 Lv." + data.level + "로 강화되었습니다!";

            yield return new WaitForSeconds(0.6f);
            confirmButton.gameObject.SetActive(true);
        }

        private static Color RankColor(CharcterRank rank) => rank switch
        {
            CharcterRank.RARE => new Color32(214, 150, 20, 255),
            CharcterRank.HIDDEN => new Color32(120, 40, 170, 255),
            _ => new Color32(58, 110, 165, 255)
        };
    }
}
