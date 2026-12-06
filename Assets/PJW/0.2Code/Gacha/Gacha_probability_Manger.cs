using Febucci.UI.Core;
using RYU.Script.Charcter;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class Gacha_probability_Manger : MonoBehaviour
{
    [SerializeField] private CharacterDataSoList CharacterData;

    [SerializeField] private CharacterDataSO fristCharacter;

    [SerializeField] private Material bridMaterail;

    [SerializeField] private Material filematerial;

    [SerializeField] private TextMeshProUGUI levelUpText;
    [SerializeField] private TextMeshProUGUI newText;

    //씬에 적어둔 원래 레벨업 글자(한국어 무지개색으로 통통 튀는 "레벨업!!")를 시작할 때 기억해 두고 레벨업마다 다시 씀
    private string levelUpOriginalText;

    private Dictionary<int, float> weighsDic = new();

    private float sumWeigh;
    
    public static Gacha_probability_Manger instance;

    public CharacterDataSO CharacterDataSO { get; private set; }
    //이번 뽑기가 처음 얻은 캐릭터인지 (아니면 레벨 업)
    public bool IsNew { get; private set; }


    private void Awake()
    {
        instance = this;
        levelUpOriginalText = GetOriginalText(levelUpText);
    }

    //Text Animator가 먼저 태그를 풀었으면 TMP에는 태그 빠진 글자만 남으므로 Text Animator가 가진 원문을 먼저 씀
    public static string GetOriginalText(TMP_Text text)
    {
        if (text == null) return string.Empty;
        TAnimCore animator = text.GetComponent<TAnimCore>();
        if (animator != null && !string.IsNullOrEmpty(animator.textFull)) return animator.textFull;
        return text.text;
    }

    public void Init()
    {
        weighsDic.Clear();
        levelUpText.gameObject.SetActive(false);
        newText.gameObject.SetActive(false);
        sumWeigh = 0;

        for (int i = 0; i < CharacterData.charcterDatas.Length;i++)
        {
            sumWeigh += CharacterData.charcterDatas[i].Weight;
        }

        for(int i = 0; i < CharacterData.charcterDatas.Length;i++)
        {
            weighsDic.Add(i,CharacterData.charcterDatas[i].Weight);
        }
    }

    public CharacterDataSO SelectCharacter()
    {
        if (sumWeigh <= 0) return null;

        float n = Random.Range(0, sumWeigh);

        foreach (var pair in weighsDic)
        {
            if(n<pair.Value)
            {
                if(!CharacterData.currentCharacter.Contains(fristCharacter))
                {
                    CharacterDataSO = fristCharacter;
                    IsNew = true;
                    ApplyRankMaterial(CharacterDataSO.charcterRank);
                    CharacterData.currentCharacter = CharacterData.currentCharacter.Append(CharacterDataSO).Distinct().ToArray();
                    newText.gameObject.SetActive(true);
                    return fristCharacter;
                }
                CharacterDataSO = CharacterData.charcterDatas[pair.Key];
                IsNew = !CharacterData.currentCharacter.Contains(CharacterDataSO);
                ApplyRankMaterial(CharacterDataSO.charcterRank);

                if (CharacterData.currentCharacter.Contains(CharacterData.charcterDatas[pair.Key]))
                {   
                    PowerUpManger.instance.ChageNumberCharacter(pair.Key);
                    bool upgraded = PowerUpManger.instance.TryLevelPowerUp();
                    levelUpText.text = upgraded ? levelUpOriginalText : "MAX LEVEL";
                    levelUpText.gameObject.SetActive(true);
                }
                else
                {
                    newText.gameObject.SetActive(true);
                }
                CharacterData.currentCharacter = CharacterData.currentCharacter.Append(CharacterDataSO).Distinct().ToArray();
                return CharacterData.charcterDatas[pair.Key];
            }
            n -= pair.Value;
        }

        return null;
    }

    // 등급마다 세 값을 모두 정해서 이전 뽑기 효과가 남지 않게 한다 (TRASH·NORMAL은 효과 없음)
    private void ApplyRankMaterial(CharcterRank rank)
    {
        float hologram = rank == CharcterRank.HIDDEN ? 0.86f : 0f;
        float outline = rank == CharcterRank.HIDDEN ? 0.98f : 0f;
        float glitch = rank == CharcterRank.RARE ? 1f : 0f;

        SetRankEffect(filematerial, hologram, outline, glitch);
        SetRankEffect(bridMaterail, hologram, outline, glitch);
    }

    private static void SetRankEffect(Material mat, float hologram, float outline, float glitch)
    {
        mat.SetFloat("_HologramFade", hologram);
        mat.SetFloat("_OuterOutlineFade", outline);
        mat.SetFloat("_GlitchFade", glitch);
    }
}
