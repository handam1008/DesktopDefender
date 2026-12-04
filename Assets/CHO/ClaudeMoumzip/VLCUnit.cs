// VLC(탱커): 적과 붙으면 공격하지 않고 계속 방어(Wait) 상태로 버틴다. 기획: "적 만나면 멈추고 탱킹만 함"
// 방어 중에 맞으면 VLCGuardFeedback이 Blocked 트리거로 막기 반응(GuardHit)을 보여준다.
public class VLCUnit : AbstractUnit
{
    protected override void Awake()
    {
        base.Awake();
        // 공격 상태를 '바로 방어로 복귀'하는 상태로 교체
        StateMachine.Dict[State.Attack] = new VLCGuardState(StateMachine, this, "Attack");
    }
}
