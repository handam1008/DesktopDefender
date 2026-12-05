using System.Collections.Generic;
using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis.FlowAnalysis;

namespace KSM._00.Scripts.Enemy
{
    public class MailEnemy : AbstractUnit
    {
        [SerializeField] private int count;

        //x: 자기 위치부터 앞으로 닿는 거리, y: 높이 (프리팹마다 조절)
        [SerializeField]private Vector2 SlamSize = new Vector2(3f, 10f);

        private Vector2 SlamCenter =>
            (Vector2)transform.position + Vector2.right * (Dir * SlamSize.x * 0.5f);

        protected override void Awake()
        {
            base.Awake();
            UnitAnimCompo.OnAttacked += HandleAttacked;
        }

        public override void EndAttack()
        {
            base.EndAttack();
            count = 0;
        }

        private void HandleAttacked()
        {
            count++;

            if (count == 4)
            {
                StrongSlam();
                return;
            }

            if (count > 3) return;

          Slam();
        }

        private void StrongSlam()
        {
            Collider2D[] hits = Physics2D.OverlapBoxAll(
                SlamCenter, SlamSize, 0f, UnitSo.whatIsDetect);

            foreach (Collider2D hit in hits)
            {
                if (hit.TryGetComponent(out AbstractUnit v))
                    v.HpCompo.Damage(UnitSo.attackDmg * 2, this);
            }
        }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                
        private void Slam()
        {
            Collider2D[] hits = Physics2D.OverlapBoxAll(
                SlamCenter, SlamSize, 0f, UnitSo.whatIsDetect);

            foreach (Collider2D hit in hits)
            {
                if (hit.TryGetComponent(out AbstractUnit v))
                    v.HpCompo.Damage(UnitSo.attackDmg, this);
            }
        }

        private void OnDestroy()
        {
                UnitAnimCompo.OnAttacked -= HandleAttacked;
                EndAttack();
            
        }

        private void OnDrawGizmos()
        {
            if (UnitSo == null) return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(SlamCenter, SlamSize);
        }
    }
}