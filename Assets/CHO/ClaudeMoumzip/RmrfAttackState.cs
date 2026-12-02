using UnityEngine;

// rm -rf 전용 공격 상태 (자폭).
// 기본 AttackState는 공격 애니메이션이 끝나면(AnimEnd) Chase로 돌아가지만,
// rm -rf는 한 번 터지고 끝이라 AnimEnd에서 Dead 상태로 넘어간다.
// 폭발 데미지는 공격 애니메이션 중간의 Attack 이벤트 → Boom.Attacking()에서 들어간다.
public class RmrfAttackState : AttackState
{
    public RmrfAttackState(StateMachine stateMachine, AbstractUnit abstractUnit, string hashName)
        : base(stateMachine, abstractUnit, hashName)
    {
    }

    public override void HandleAttacked()
    {
        base.HandleAttacked(); // Boom: 폭발 데미지
        // 터진 순간 죽음 확정: 이 뒤에 넉백이 와도 살아서 다시 공격하지 않음
        if (_abstractUnit is rmrfUnit rmrf) rmrf.LockDeath();
    }

    public override void HandleAnimEnd()
    {
        // AttackState.HandleAnimEnd(Chase로 복귀)를 호출하지 않고 바로 사망 처리
        _stateMachine.ChangeState(State.Dead);
    }
}
