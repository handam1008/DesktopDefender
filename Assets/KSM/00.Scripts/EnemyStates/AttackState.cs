using UnityEngine;

    public class AttackState : AbstractUnitState
    {
        //이번 공격이 실제로 들어갔는지 (넉백으로 발사 전에 끊기면 false)
        public bool Fired { get; private set; }

        public AttackState(StateMachine stateMachine, AbstractUnit abstractUnit, string hashName) : base(stateMachine, abstractUnit, hashName)
        {
        }

        public override void Enter()
        {
            Fired = false;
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
            Fired = true;
            _abstractUnit.Attack.Attacking(_abstractUnit);
            RYU.Script.Sound.GameSound.Play(_abstractUnit.UnitSo.attackSound);
            _abstractUnit.NotifyAttack();
        }
    }