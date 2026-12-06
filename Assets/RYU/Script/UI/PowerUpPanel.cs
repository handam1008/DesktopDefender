using DevLib.ServiceLocator;
using RYU.Script.Charcter;
using RYU.Script.Service.GoldService;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class PowerUpPanel : MonoBehaviour
    {

        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI statText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private Button powerUpButton;

        private CharacterDataSO _data;
        private bool _isTower;

        private void Awake() => powerUpButton.onClick.AddListener(PowerUp);

        private void OnEnable() => Refresh();

        public void Select(CharacterDataSO data, bool isTower = false)
        {
            _data = data;
            _isTower = isTower;
            Refresh();
        }

        private int Cost => PowerUPCalc.GetCost(_data);

        private void PowerUp()
        {
            if (_data == null || _data.level >= PowerUPCalc.MaxLevel) return;
            if (!ServiceLocator.Get<IGoldService>().RemoveGold(Cost))
            {
                Sound.GameSound.Play(lib => lib.error);
                return;
            }
            PowerUPCalc.PowerUp(_data);
            Sound.GameSound.Play(lib => lib.levelUp);
            Refresh();
        }

        private void Refresh()
        {
            icon.enabled = _data != null;
            powerUpButton.interactable = _data != null && _data.level < PowerUPCalc.MaxLevel;
            if (_data == null)
            {
                nameText.text = "캐릭터를 선택하세요";
                statText.text = "";
                costText.text = "";
                return;
            }

            icon.sprite = _data.sprite;
            nameText.text = _data.Name + "  Lv." + _data.level;
            bool max = _data.level >= PowerUPCalc.MaxLevel;
            statText.text = "체력 " + _data.maxHp
                + (max ? "" : "  →  " + PowerUPCalc.GetHealth(_data, _data.level + 1));
            if (!_isTower)
                statText.text += "\n공격력 " + _data.ExactAttackDamage.ToString("0.##")
                    + (max ? "" : "  →  " + PowerUPCalc.GetDamage(_data, _data.level + 1).ToString("0.##"));
            costText.text = max ? "최대 레벨" : "비용 " + Cost + " 골드  (보유 " + ServiceLocator.Get<IGoldService>().Gold + ")";
        }
    }
}
