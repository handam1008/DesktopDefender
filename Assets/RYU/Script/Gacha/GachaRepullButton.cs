using DevLib.ServiceLocator;
using RYU.Script.Service.GoldService;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RYU.Script.Gacha
{
    // 가차 결과 화면의 "다시 뽑기" 버튼. 골드를 내고 같은 뽑기 씬을 다시 불러온다 (첫 무료 뽑기는 적용하지 않음)
    public class GachaRepullButton : MonoBehaviour
    {
        [SerializeField] private int _price = 2000;
        [SerializeField] private string _sceneName = "GachaScene";

        public void Repull()
        {
            IGoldService gold = ServiceLocator.Get<IGoldService>();
            if (gold == null || !gold.RemoveGold(_price))
            {
                Sound.GameSound.Play(lib => lib.error);
                return;
            }

            SceneManager.LoadScene(_sceneName);
        }
    }
}
