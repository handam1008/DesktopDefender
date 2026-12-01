using RYU.Script.Charcter;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Gacha_probability_Manger : MonoBehaviour
{
    [SerializeField] private CharacterDataSoList CharacterData;

    [SerializeField] private CharacterDataSO fristCharacter;

    [SerializeField] private Material material;

    private Dictionary<int, float> weighsDic = new();

    private float sumWeigh;
    
    public static Gacha_probability_Manger instance;

    public CharacterDataSO CharacterDataSO { get; private set; }

    public bool IsFrist { get; private set; }

    private void Awake()
    {
        instance = this;
    }

    public void Init()
    {
        weighsDic.Clear();
        sumWeigh = 0;
        IsFrist = false;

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
                    material.SetFloat("_HologramFade", 0f);
                    material.SetFloat("_OuterOutlineFade", 0f);
                    material.SetFloat("_GlitchFade", 0f);
                }
                else if (charcterRank == CharcterRank.RARE)
                {
                    material.SetFloat("_HologramFade", 0f);
                    material.SetFloat("_OuterOutlineFade", 0f);
                    material.SetFloat("_GlitchFade", 1f);
                }
                else if (charcterRank == CharcterRank.HIDDEN)
                {
                    material.SetFloat("_HologramFade", 0.86f);
                    material.SetFloat("_OuterOutlineFade", 0.98f);
                    material.SetFloat("_GlitchFade", 0f);
                }
                
                if (CharacterData.currentCharacter.Contains(CharacterData.charcterDatas[pair.Key]))
                {
                    IsFrist = true;
                    PowerUpManger.instance.ChageNumberCharacter(pair.Key);
                    PowerUpManger.instance.LevelPowerUp();
                }
                CharacterData.currentCharacter = CharacterData.currentCharacter.Append(CharacterDataSO).Distinct().ToArray();
                return CharacterData.charcterDatas[pair.Key];
            }
            n -= pair.Value;
        }

        return null;
    }
}
