using System.Linq;
using UnityEngine;

namespace RYU.Script.UI
{
    public class ComboPanel : MonoBehaviour
    {
        [SerializeField] private SupportEffect support;
        [SerializeField] private ComboRow rowTemplate;

        private void OnEnable()
        {
            foreach (Transform child in rowTemplate.transform.parent)
                if (child != rowTemplate.transform) Destroy(child.gameObject);

            foreach (Effect combo in support.effects)
            {
                bool active = combo.characters.All(support.currentDeck.currentCharacter.Contains);
                Instantiate(rowTemplate, rowTemplate.transform.parent).Set(combo, active);
            }
        }
    }
}
