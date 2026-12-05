using System.Collections.Generic;
using UnityEngine;
using UnityPipeline.Microsoft.CodeAnalysis.FlowAnalysis;

namespace KSM._00.Scripts.Enemy
{
    public class MailEnemy : AbstractUnit
    {
        [SerializeField] private int count;

        //내려찍기 범위: 자기 위치부터 사거리 끝까지 (긴 준비 동작 동안 다가온 적도 맞는다)
        private Vector2 SlamSize => new Vector2(UnitSo.attackRange, 3f);

        private Vector2 SlamCenter =>
            (Vector2)transform.position + Vector2.right * (Dir * UnitSo.attackRange * 0.5f);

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