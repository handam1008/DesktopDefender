using RYU.Script.Charcter;
using UnityEngine;

namespace KSM._00.Scripts
{
    public class HitState : AbstractUnitState
    {
        public HitState(StateMachine stateMachine, AbstractUnit abstractUnit, string hashName) : base(stateMachine, abstractUnit, hashName)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _abstractUnit.MoveCompo.InitMove(2f,-_abstractUnit.Dir);
        }

        public override void Exit()
        {
            base.Exit();
            _abstractUnit.MoveCompo.InitMove(_abstractUnit.UnitSo.moveSpeed,_abstractUnit.Dir); 
        }

        public override void HandleAnimEnd()
        {
            base.HandleAnimEnd();
            _stateMachine.ChangeState(State.Chase);
        }
    }
}