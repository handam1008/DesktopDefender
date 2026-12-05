using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using RYU.Script.Charcter;
using System;


public enum ListType {Ally, Enemy }
public class DictionaryUIImages : MonoBehaviour
{
    [Header("Common")]
    [SerializeField] private List<Image> images;
    [SerializeField] private ListType type;

    [Header("AllyOnly")]
    [SerializeField] private CharacterDataSoList characters;

    [Header("EnemyOnly")]
    [SerializeField] private EnemySOList enemies;

    private void OnEnable()
    {
        switch (type)
        { 
            case ListType.Ally:
            ResetAllyDic();
                break;
            case ListType.Enemy: 
                ResetEnemyDic();
                break;
        }

    }

    private void ResetAllyDic()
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

    private void ResetEnemyDic()
    {
        var allEnemies = enemies.allenemis;
        var foundenemy = enemies.foundEnenmies;

        for(int i = 0; i < allEnemies.Length; ++i)
        {
            try
            {
                images[i].sprite = allEnemies[i].sprite;
            }
            catch(ArgumentOutOfRangeException)
            {
                Debug.Log("이미지 장수가 부족하잖아!!!! ㅗㅗㅗㅗㅗㅗㅗ");
            }

            bool HasFound = Array.IndexOf(foundenemy, allEnemies[i]) >= 0;

            images[i].color = HasFound ? Color.white : Color.black;   

            if(HasFound)
            {
                images[i].TryGetComponent<ToolTipTriiger>(out ToolTipTriiger trigger);
                trigger.TitleText = allEnemies[i].Name;
                trigger.DiscriptionText = allEnemies[i].Description;

            }


        }
    }
}
