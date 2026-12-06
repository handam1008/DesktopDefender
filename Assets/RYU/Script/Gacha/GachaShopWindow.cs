using System.Linq;
using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Service.GoldService;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RYU.Script.Gacha
{
    public class GachaShopWindow : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _balanceText;
        [SerializeField] private int _drawOncePrice = 2000;
        [SerializeField] private TextMeshProUGUI _drawOncePriceText;
        [SerializeField] private int _drawTenPrice = 10000;
        [SerializeField] private TextMeshProUGUI _drawTenPriceText;
        [SerializeField] private Button[] _drawButtons;
        [SerializeField] private TextMeshProUGUI _statusText;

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
            if (_drawTenPriceText != null)
                _drawTenPriceText.SetText($"{_drawTenPrice:N0} G");
        }

        //전투 중에는 뽑기 버튼을 막는다
        private void Update()
        {
            bool canDraw = !GameLoopManager.Instance.IsBattling;
            foreach (Button button in _drawButtons) button.interactable = canDraw;
            if (_statusText != null) _statusText.SetText(canDraw ? "완료" : "전투 중에는 뽑기를 할 수 없습니다");
        }

        public void DrawOnce()
        {
            if (_gold == null || GameLoopManager.Instance.IsBattling) return;
            if (FirstDrawFree)
            {
                PlayerPrefs.SetInt(FirstDrawKey, 1);
                PlayerPrefs.Save();
            }
            else if (!_gold.RemoveGold(_drawOncePrice))
            {
                Sound.GameSound.Play(lib => lib.error);
                return;
            }

            SceneManager.LoadScene("GachaScene");
        }

        //10회 뽑기 (첫 무료는 1회 뽑기에만 적용)
        public void DrawTen()
        {
            if (_gold == null || GameLoopManager.Instance.IsBattling) return;
            if (!_gold.RemoveGold(_drawTenPrice))
            {
                Sound.GameSound.Play(lib => lib.error);
                return;
            }

            SceneManager.LoadScene("Gacha10Scene");
        }
    }
}
