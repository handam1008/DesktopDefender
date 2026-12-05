using UnityEngine;

    public class AttackState : AbstractUnitState
    {
        
        public AttackState(StateMachine stateMachine, AbstractUnit abstractUnit, string hashName) : base(stateMachine, abstractUnit, hashName)
        {
        }

        public override void Enter()
        {
            _abstractUnit.PrepareAttack();
            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();
             _abstractUnit.lastAttackTime = Time.time;
             _abstractUnit.EndAttack();
             
        }

        public override void HandleAnimEnd()
        {
            base.HandleAnimEnd();
            _stateMachine.ChangeState(State.Chase);
        }

        public override void HandleAttacked()
        {
            base.HandleAttacked();
            _abstractUnit.Attack.Attacking(_abstractUnit);
            RYU.Script.Sound.GameSound.Play(_abstractUnit.UnitSo.attackSound);
            _abstractUnit.NotifyAttack();
        }
    }