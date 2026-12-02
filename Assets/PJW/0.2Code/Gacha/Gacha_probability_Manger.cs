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
                    CharacterData.currentCharacter = CharacterData.currentCharacter.Append(CharacterDataSO).Distinct().ToArray();
                    return fristCharacter;
                }
                CharacterDataSO = CharacterData.charcterDatas[pair.Key];
                CharcterRank charcterRank = CharacterDataSO.charcterRank;
                if (charcterRank == CharcterRank.NORMAL)
                {
                    bridMaterail.SetFloat("_HologramFade", 0f);
                    bridMaterail.SetFloat("_OuterOutlineFade", 0f);
                    bridMaterail.SetFloat("_GlitchFade", 0f);
                    
                    filematerial.SetFloat("_HologramFade", 0f);
                    filematerial.SetFloat("_OuterOutlineFade", 0f);
                    filematerial.SetFloat("_GlitchFade", 0f);
                }
                else if (charcterRank == CharcterRank.RARE)
                {
                    bridMaterail.SetFloat("_HologramFade", 0f);
                    bridMaterail.SetFloat("_OuterOutlineFade", 0f);
                    bridMaterail.SetFloat("_GlitchFade", 1f);

                    filematerial.SetFloat("_HologramFade", 0f);
                    filematerial.SetFloat("_OuterOutlineFade", 0f);
                    filematerial.SetFloat("_GlitchFade", 1f);
                }
                else if (charcterRank == CharcterRank.HIDDEN)
                {
                    bridMaterail.SetFloat("_HologramFade", 0.86f);
                    bridMaterail.SetFloat("_OuterOutlineFade", 0.98f);
                    bridMaterail.SetFloat("_GlitchFade", 0f);

                    filematerial.SetFloat("_HologramFade", 0.86f);
                    filematerial.SetFloat("_OuterOutlineFade", 0.98f);
                    filematerial.SetFloat("_GlitchFade", 0f);
                }
                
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
}
