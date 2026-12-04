using System;
using RYU.Script.Charcter;
using UnityEngine;

namespace RYU.Script.Apps
{
    //해당 캐릭터를 뽑아 보유하고 있을 때만 바탕화면 앱 아이콘을 보여 준다
    public class DesktopAppUnlocker : MonoBehaviour
    {
        [Serializable]
        private struct Entry
        {
            public GameObject icon;
            public CharacterDataSO character;
        }

        [SerializeField] private CharacterDataSoList characters;
        [SerializeField] private Entry[] entries;

        private CharacterDataSO[] _checked;

        private void OnEnable()
        {
            _checked = null;
        }

        //뽑기는 보유 배열을 새로 만들어 바꿔 끼우므로, 배열이 바뀐 때만 다시 확인한다
        private void Update()
        {
            if (_checked == characters.currentCharacter) return;
            _checked = characters.currentCharacter;

            foreach (Entry entry in entries)
                entry.icon.SetActive(entry.character != null && Array.IndexOf(_checked, entry.character) >= 0);
        }
    }
}
