using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using RYU.Script.Charcter;
using System;

public class DictionaryUIImages : MonoBehaviour
{
    [SerializeField] private List<Image> images;
    [SerializeField] private CharacterDataSoList characters;


    private void OnEnable()
    {
        ResetDic();
    }

    private void ResetDic()
    {
        var allCharacter = characters.charcterDatas;
        var curCharacters = characters.currentCharacter;

        for(int i = 0; i < allCharacter.Length; ++i)
        {
            try
            {
                images[i].sprite = allCharacter[i].sprite;
            }
            catch(ArgumentOutOfRangeException)
            {
                Debug.LogError("이미지 장수가 모자르잖아!!!!!!!!!!!!!!! ㅗㅗㅗㅗㅗ");
                break;
            }

            bool Isowned = Array.IndexOf(curCharacters, allCharacter[i]) >= 0;

            images[i].color = Isowned ? Color.white : Color.black;

            if(Isowned)
            {
                images[i].TryGetComponent<ToolTipTriiger>(out ToolTipTriiger trigger);
                trigger.TitleText = allCharacter[i].Name;
                trigger.DiscriptionText = allCharacter[i].Description;
            }
        }

    }
}
