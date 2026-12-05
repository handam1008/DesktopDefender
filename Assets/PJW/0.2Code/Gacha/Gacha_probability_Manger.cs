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

    private Dictionary<int, float> weighsDic = new();

    private float sumWeigh;
    
    public static Gacha_probability_Manger instance;

    public CharacterDataSO CharacterDataSO { get; private set; }


    private void Awake()
    {
        instance = this;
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
                    ApplyRankMaterial(CharacterDataSO.charcterRank);
                    CharacterData.currentCharacter = CharacterData.currentCharacter.Append(CharacterDataSO).Distinct().ToArray();
                    return fristCharacter;
                }
                CharacterDataSO = CharacterData.charcterDatas[pair.Key];
                ApplyRankMaterial(CharacterDataSO.charcterRank);

                if (CharacterData.currentCharacter.Contains(CharacterData.charcterDatas[pair.Key]))
                {   
                    PowerUpManger.instance.ChageNumberCharacter(pair.Key);
                    PowerUpManger.instance.LevelPowerUp();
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
        //압축 해제 창의 종이새는 작아서 효과가 걸리면 잘려 마우스 포인터처럼 보인다. 항상 효과 없이 둔다
        SetRankEffect(bridMaterail, 0f, 0f, 0f);
    }

    private static void SetRankEffect(Material mat, float hologram, float outline, float glitch)
    {
        mat.SetFloat("_HologramFade", hologram);
        mat.SetFloat("_OuterOutlineFade", outline);
        mat.SetFloat("_GlitchFade", glitch);
    }
}
