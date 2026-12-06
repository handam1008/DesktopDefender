using RYU.Script.Charcter;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public enum SupportType {HpUp, Speed, AttackUp }

[Serializable]
public class Effect
{
    [Header("콤보 명")]
    public string name; 
    [Header("지원관계")]
    public CharacterDataSO[] characters;

    [Header("보정치")]
    [SerializeField, Min(0)] public int correctionVal;
    
    [Header("지원 종류")]
    public SupportType stype;

    [NonSerialized] public string supportDiscription;
}


[CreateAssetMenu(fileName = "SupportEffect", menuName = " Support/SupportEffect")]
public class SupportEffect : ScriptableObject
{
    public List<Effect> effects = new List<Effect>();

    public CharacterDataSoList currentDeck;

   private readonly Dictionary<SupportType, ISupportAction> SupportDic = new Dictionary<SupportType, ISupportAction>()
    {
        {SupportType.HpUp, new HpSupport() },
        {SupportType.AttackUp, new DamageSupport()},
        {SupportType.Speed, new SpeedSupport()}
    };

    [NonSerialized] private bool _applied;
    //SO 원본을 직접 고치므로 더했다 빼는 방식은 레벨 배율 반올림 오차가 쌓인다(메모장 공격력이 음수가 됨). 적용 전 값을 저장했다가 그대로 되돌린다
    [NonSerialized] private readonly Dictionary<CharacterDataSO, (int hp, int dmg, float speed)> _original = new();

    public void SetApplied(bool applied)
    {
        if (_applied == applied) return;
        _applied = applied;
        if (applied)
        {
            _original.Clear();
            foreach (Effect effect in effects)
                foreach (CharacterDataSO charcter in effect.characters)
                    if (charcter != null) _original[charcter] = (charcter.BaseMaxHp, charcter.BaseAttackDmg, charcter.moveSpeed);
            TrySupport(1);
            return;
        }
        foreach (var pair in _original)
        {
            pair.Key.SetBaseStats(pair.Value.hp, pair.Value.dmg);
            pair.Key.moveSpeed = pair.Value.speed;
        }
        _original.Clear();
    }

    public void TrySupport(int sign = 1)
    {
        for(int i = 0; i < effects.Count; ++i)
        {
            CharacterDataSO[] intersetion = effects[i].characters.Intersect(currentDeck.InDeckDatas).ToArray();
            
            if (intersetion.Length != effects[i].characters.Length || effects[i].characters.Length == 0)
            {
                Debug.LogWarning("콤보 유닛이 없거나 부족함");
                continue;
            }
            GetSupport(i, intersetion, sign);
        }
         
    }

    
    public void GetSupport(int index, CharacterDataSO[] charcterList, int sign = 1)
    {
        
        Effect combo = effects[index];

        if(!SupportDic.TryGetValue(combo.stype, out ISupportAction doSuppoet))
        {
            Debug.LogWarning("타입이 없음 지정해줭");
            return;
        }
        Debug.Log("In");

        foreach(CharacterDataSO charcter in charcterList)
        {
            doSuppoet.ApplyCorrection(charcter, combo.correctionVal * sign);
            combo.supportDiscription = doSuppoet.SupportDiscription(combo.correctionVal);
        }
            Debug.Log(combo.supportDiscription);

        //todo: ↑  이렇게 하면 So를 직접적으로 건드는거라 추후에 Ondead그거 상태 만들면 ""반드시"" 리셋 메서드를
        //쓰던가 뭔가를 해야함
    }
}
