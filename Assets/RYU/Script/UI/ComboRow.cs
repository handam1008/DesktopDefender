using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RYU.Script.UI
{
    public class ComboRow : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI effectText;
        [SerializeField] private Image[] icons;

        public void Set(Effect combo, bool active)
        {
            gameObject.SetActive(true);
            Color color = active ? new Color32(33, 93, 198, 255) : Color.gray;
            nameText.text = combo.name;
            nameText.color = color;
            effectText.text = Describe(combo) + (active ? "  (발동 중)" : "");
            effectText.color = active ? Color.black : Color.gray;

            for (int i = 0; i < icons.Length; i++)
            {
                icons[i].gameObject.SetActive(i < combo.characters.Length);
                if (i >= combo.characters.Length) continue;
                icons[i].sprite = combo.characters[i].sprite;
                icons[i].color = active ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            }
        }

        private static string Describe(Effect combo) => combo.stype switch
        {
            SupportType.HpUp => "체력 +" + combo.correctionVal,
            SupportType.AttackUp => "공격력 +" + combo.correctionVal,
            _ => "이동 속도 +" + combo.correctionVal
        };
    }
}
