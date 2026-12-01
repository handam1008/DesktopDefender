using System.Linq;
using RYU.Script.Charcter;
using UnityEngine;

namespace RYU.Script.UI
{
    public class SetCharcterSlot : MonoBehaviour
    {
        [SerializeField] private CharacterDataSoList charcters;
        [SerializeField] private GameObject characterSlot;

        private void OnEnable()
        {
            SetCurrentCharacter();
        }

        public void SetHaveCharacter()
        {
            RemoveAllCharcters();
            foreach (var data in charcters.charcterDatas)
            {
                GameObject slot = Instantiate(characterSlot, transform);
                slot.GetComponent<CharacterSlot>().SetCharcterSlot(data, canSpawn: false);
            }
        }
        
        public CharacterDataSoList Characters => charcters;

        public void SetCurrentCharacter()
        {
            RemoveAllCharcters();
            bool inFolder = GetComponentInParent<Character>() != null;
            //캐릭터 창은 보유 목록, 전투 슬롯은 덱
            foreach (var data in inFolder ? charcters.currentCharacter : charcters.InDeckDatas)
            {
                GameObject slot = Instantiate(characterSlot, transform);
                slot.GetComponent<CharacterSlot>().SetCharcterSlot(data, canSpawn: !inFolder);
            }
        }

        public void AddCharcter(CharacterDataSO character)
        {
            charcters.charcterDatas = charcters.charcterDatas.Append(character).ToArray();
        }
        
        public void RemoveAllCharcters()
        {
            if (transform.childCount == 0) return;
            for (int i = 0; i < transform.childCount; i++)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }
    }
}
