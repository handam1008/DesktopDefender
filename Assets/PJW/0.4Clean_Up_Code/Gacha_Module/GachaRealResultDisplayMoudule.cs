using Assets.PJW._0._4Clean_Up_Code;
using Febucci.UI.Core;
using RYU.Script.Charcter;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class GachaRealResultDisplayMoudule : MonoBehaviour,IGachaEnterModule,IGachaMarkModule,IGachaExitModule
{
    [SerializeField] private GameObject resultUi;

    [SerializeField] private Image imageUI;

    [SerializeField] private TextMeshProUGUI textUI;

    [Header("연출: 흰 화면이 걷힌 뒤 순서대로 튀어나올 것들")]
    [Tooltip("비워두면 resultUi 자식 중 캐릭터 이미지를 뺀 것(글자 먼저, 버튼 나중) 자동")]
    [SerializeField] private GameObject[] lateRevealObjects;

    private readonly List<GameObject> _toReveal = new();
    private string _rankText;
    private CharcterRank _rank;
    private bool _revealed;

    public void Init()
    {
        //흰 화면 뒤에서 결과 화면(캐릭터 이미지)은 미리 켜두고, 글자들은 숨겨둔다
        resultUi.SetActive(true);
        _revealed = false;
        _rankText = null;
        HideLateRevealObjects();
    }

    public void Enter()
    {
        _ = RevealAsync();
    }

    private async Task RevealAsync()
    {
        GachaPresentationFx fx = GachaPresentationFx.Instance;

        //하얀 화면이 0.5초 동안 걷힘
        await fx.FadeWhiteOut();
        if (this == null || !Application.isPlaying) return;

        //흰 화면이 걷히는 순간 등급 소리, 글자들이 다 나온 뒤 NEW/LEVEL UP 소리
        RYU.Script.Sound.GameSound.Play(lib => _rank switch
        {
            CharcterRank.TRASH => lib.revealTrash,
            CharcterRank.RARE => lib.revealRare,
            CharcterRank.HIDDEN => lib.revealHidden,
            _ => lib.revealNormal,
        });

        //그다음 글자들이 하나씩 튀어나옴
        _revealed = true;
        float delay = 0f;
        foreach (GameObject item in _toReveal)
        {
            if (item == null) continue;
            item.SetActive(true);
            if (textUI != null && item == textUI.gameObject) ApplyRankText();
            fx.PlayPopIn(item.transform, delay);
            delay += fx.TextStagger;
        }

        await Awaitable.WaitForSecondsAsync(delay);
        if (this == null) return;
        bool isNew = Gacha_probability_Manger.instance.IsNew;
        RYU.Script.Sound.GameSound.Play(lib => isNew ? lib.gachaNew : lib.gachaDuplicate);
    }

    private void HideLateRevealObjects()
    {
        _toReveal.Clear();

        if (lateRevealObjects != null && lateRevealObjects.Length > 0)
        {
            foreach (GameObject item in lateRevealObjects)
            {
                if (item != null && item.activeSelf) _toReveal.Add(item);
            }
        }
        else
        {
            //글자 먼저, 버튼은 마지막
            var buttons = new List<GameObject>();
            foreach (Transform child in resultUi.transform)
            {
                GameObject item = child.gameObject;
                if (!item.activeSelf) continue;                                  //NEW/LEVEL UP 중 안 쓰는 쪽은 원래 꺼져 있음
                if (imageUI != null && item == imageUI.gameObject) continue;     //캐릭터 이미지는 흰 화면 뒤에서 바로 보임
                if (item.GetComponent<Button>() != null) buttons.Add(item);
                else _toReveal.Add(item);
            }
            _toReveal.AddRange(buttons);
        }

        foreach (GameObject item in _toReveal) item.SetActive(false);
    }

    public void Mark(CharacterDataSO characterDataSO)
    {
        Debug.Log($"{characterDataSO.Name}");
        imageUI.sprite = characterDataSO.sprite;
        _rank = characterDataSO.charcterRank;
        switch (characterDataSO.charcterRank)
        {
            case CharcterRank.TRASH:
                _rankText = "허-접";
                break;
            case CharcterRank.NORMAL:
                _rankText = "좋음";
                break;
            case CharcterRank.RARE:
                _rankText = "지렸다";
                break;
            case CharcterRank.HIDDEN:
                _rankText = "기가막힘!!";
                break;
        }

        //등급 글자가 이미 나왔거나 연출 대상이 아니면 바로 적용, 아니면 나올 때 적용
        if (_revealed || textUI == null || !_toReveal.Contains(textUI.gameObject))
            ApplyRankText();
    }

    private void ApplyRankText()
    {
        if (textUI == null || _rankText == null) return;

        //타자기 효과가 있으면 타자기로 보여줌
        TypewriterCore typewriter = textUI.GetComponent<TypewriterCore>();
        if (typewriter != null && typewriter.isActiveAndEnabled)
            typewriter.ShowText(_rankText);
        else
            textUI.text = _rankText;
    }

    public void ReturnToMain() => SceneManager.LoadScene("MainScene");

    public void Exit()
    {
        resultUi.SetActive(false);
    }
}
