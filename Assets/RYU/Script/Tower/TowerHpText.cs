using TMPro;
using UnityEngine;

namespace RYU.Script.Tower
{
    //기지 위에 체력을 숫자로 표시
    public class TowerHpText : MonoBehaviour
    {
        [SerializeField] private HealthSystem health;
        [SerializeField] private TextMeshPro text;

        private void LateUpdate()
        {
            text.SetText("{0}/{1}", Mathf.Max(0, health.Health), health._maxHealth);
        }
    }
}
