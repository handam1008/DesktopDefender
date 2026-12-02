using KSM._00.Scripts;

// rm -rf 전용 사망 상태: 자폭이든 체력 0이든 Dead에 들어오는 순간 죽음을 잠근다.
// 삭제(Destroy)는 기존 DieState와 같이 Dead 애니메이션의 AnimEnd에서 하고,
// 이벤트가 안 와도 rmrfUnit.LockDeath()의 타이머가 무조건 삭제한다.
public class RmrfDieState : DieState
{
    public RmrfDieState(StateMachine stateMachine, AbstractUnit abstractUnit, string hashName)
        : base(stateMachine, abstractUnit, hashName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if (_abstractUnit is rmrfUnit rmrf) rmrf.LockDeath();
    }
}
