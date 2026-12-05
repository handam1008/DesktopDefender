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
        private const int MaxLevel = 20;

        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI statText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private Button powerUpButton;
        private const int TowerHpPerLevel = 100;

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

        private int Cost => _data.level * 500;

        private void PowerUp()
        {
            if (_data == null || _data.level >= MaxLevel || !ServiceLocator.Get<IGoldService>().RemoveGold(Cost)) return;
            if (_isTower)
            {
                //타워는 체력만 오른다
                _data.level++;
                _data.maxHp += TowerHpPerLevel;
            }
            else
                PowerUPCalc.PowerUp(ref _data.level, ref _data.maxHp, ref _data.attackDmg);
            Sound.GameSound.Play(lib => lib.levelUp);
            Refresh();
        }

        private void Refresh()
        {
            icon.enabled = _data != null;
            powerUpButton.interactable = _data != null && _data.level < MaxLevel;
            if (_data == null)
            {
                nameText.text = "캐릭터를 선택하세요";
                statText.text = "";
                costText.text = "";
                return;
            }

            icon.sprite = _data.sprite;
            nameText.text = _data.Name + "  Lv." + _data.level;
            statText.text = _isTower
                ? "체력 " + _data.maxHp + "  →  " + (_data.maxHp + TowerHpPerLevel)
                : "체력 " + _data.maxHp + "  →  " + (_data.maxHp + 10)
                  + "\n공격력 " + _data.attackDmg + "  →  " + (_data.attackDmg + 10);
            costText.text = _data.level >= MaxLevel ? "최대 레벨" : "비용 " + Cost + " 골드  (보유 " + ServiceLocator.Get<IGoldService>().Gold + ")";
        }
    }
}
