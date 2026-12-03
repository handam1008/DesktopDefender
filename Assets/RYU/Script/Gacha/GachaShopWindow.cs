using System.Linq;
using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Service.GoldService;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RYU.Script.Gacha
{
    public class GachaShopWindow : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _balanceText;
        [SerializeField] private int _drawOncePrice = 1000;
        [SerializeField] private TextMeshProUGUI _drawOncePriceText;

        //첫 1회 뽑기는 무료
        private const string FirstDrawKey = "FirstGachaUsed";
        private static bool FirstDrawFree => PlayerPrefs.GetInt(FirstDrawKey, 0) == 0;

        private IGoldService _gold;

        

        private void Start()
        {
            _gold = ServiceLocator.Get<IGoldService>();
            if (_gold == null) return;

            _gold.OnChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_gold != null) _gold.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            _balanceText.SetText("보유 골드 " + _gold.Gold);
            if (_drawOncePriceText != null)
                _drawOncePriceText.SetText(FirstDrawFree ? "무료" : $"{_drawOncePrice:N0} G");
        }

        public void DrawOnce()
        {
            if (_gold == null) return;
            if (FirstDrawFree)
            {
                PlayerPrefs.SetInt(FirstDrawKey, 1);
                PlayerPrefs.Save();
            }
            else if (!_gold.RemoveGold(_drawOncePrice)) return;

            SceneManager.LoadScene("GachaScene");
        }
    }
}
