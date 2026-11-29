using UnityEngine;

public class rmrfUnit : AbstractUnit
{
    protected override void Awake()
    {
        base.Awake();
        // 기본 공격 상태를 자폭용으로 교체: 공격 애니메이션 끝(AnimEnd) → Dead
        StateMachine.Dict[State.Attack] = new RmrfAttackState(StateMachine, this, "Attack");
    }
    
    protected override void Update()
    {
        base.Update();
    }
}
