using System.Linq;
using RYU.Script.Charcter;
using UnityEngine;

namespace RYU.Script.UI
{
    //PJW 튜토리얼을 게임 흐름에 연결: 첫 실행 설명, 첫 보상 후 바탕화면 고정, 첫 패배 후 뽑기
    public class TutorialFlow : MonoBehaviour
    {
        [SerializeField] private TutorialManger tutorial;
        [SerializeField] private CharacterDataSoList characters;
        [SerializeField] private DesktopIconSelection characterIcon;
        [SerializeField] private DesktopIconSelection gachaIcon;
        [SerializeField] private GameObject gachaPanel;

        private const string BasicKey = "Tutorial_Basic";
        private const string PinKey = "Tutorial_Pin";
        private const string GachaKey = "Tutorial_Gacha";

        private CharacterDataSO _pinTarget;
        private bool _gachaGlow;

        private void Start()
        {
            if (FirstTime(BasicKey))
                tutorial.PlayBasicTutorial();
        }

        public void OnRewardGiven(CharacterDataSO reward)
        {
            if (!FirstTime(PinKey)) return;
            _pinTarget = reward;
            characterIcon.SetGlow(true);
            tutorial.PlayPinTutorial();
        }

        public void OnStageFailed()
        {
            if (!FirstTime(GachaKey)) return;
            _gachaGlow = true;
            gachaIcon.SetGlow(true);
            tutorial.PlayGachaTutorial();
        }

        //고정하면 캐릭터 폴더, 뽑기 창을 열면 뽑기 아이콘의 반짝임을 끈다
        private void Update()
        {
            if (_pinTarget != null && characters.InDeckDatas.Contains(_pinTarget))
            {
                characterIcon.SetGlow(false);
                _pinTarget = null;
            }

            if (_gachaGlow && gachaPanel.activeInHierarchy)
            {
                gachaIcon.SetGlow(false);
                _gachaGlow = false;
            }
        }

        private static bool FirstTime(string key)
        {
            if (PlayerPrefs.GetInt(key, 0) == 1) return false;
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
            return true;
        }
    }
}
