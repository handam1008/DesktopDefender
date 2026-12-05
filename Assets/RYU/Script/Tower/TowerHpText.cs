using TMPro;
using UnityEngine;

namespace RYU.Script.Tower
{
    //아군·적 타워 모두 체력만 보여 준다. 아군 저장공간은 내 PC 창의 드라이브 칸에 표시한다
    public class TowerHpText : MonoBehaviour
    {
        [SerializeField] private HealthSystem health;
        [SerializeField] private TextMeshPro text;

        //보스 스테이지에서는 타워 대신 보스의 체력을 보여 준다
        public void SetHealth(HealthSystem target)
        {
            health = target;
        }

        private void LateUpdate()
        {
            int max = health._maxHealth;
            text.SetText("{0}/{1}", Mathf.Clamp(health.Health, 0, max), max);
        }
    }
}
