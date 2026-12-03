using UnityEngine;

// VLC 전용 '공격' 상태: 공격하지 않고 곧바로 방어(Wait)로 돌아간다.
// 공용 WaitAttakState는 적을 만나면 공격(Attack)으로 넘어가는데, VLC 컨트롤러에는 공격 애니메이션이 없어서
// 그대로 두면 끝나지 않는 공격 상태에 갇히고, 맞아도 막기 반응(Blocked → GuardHit)이 나오지 않는다.
public class VLCGuardState : AbstractUnitState
{
    public VLCGuardState(StateMachine stateMachine, AbstractUnit abstractUnit, string hashName)
        : base(stateMachine, abstractUnit, hashName)
    {
    }

    public override void Enter()
    {
        // base.Enter()를 부르지 않음: Attack 파라미터를 켜지 않아 애니메이터는 방어 자세를 그대로 유지
        _abstractUnit.lastAttackTime = Time.time;     // 쿨타임 동안은 다시 들어오지 않게
        _stateMachine.ChangeState(State.WaitAttack);  // 같은 프레임에 바로 방어로 복귀
    }
}
