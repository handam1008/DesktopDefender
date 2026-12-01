using UnityEngine;

namespace RYU.Script.Charcter
{
    [CreateAssetMenu(fileName = "SO", menuName = "RYU/CharacterList", order = 0)]
    public class CharacterDataSoList : ScriptableObject
    {
        public CharacterDataSO[] charcterDatas;

        public CharacterDataSO[] currentCharacter; 
        
        public CharacterDataSO[]  InDeckDatas;

        public CharacterDataSO tower; //캐릭터 창에서 강화만 가능 (덱에는 못 넣음)
    }
}