using UnityEngine;

public class rmrfUnit : AbstractUnit
{
    [Tooltip("죽음이 확정된 뒤 애니메이션 이벤트(AnimEnd)가 안 와도 이 시간 뒤엔 무조건 삭제")]
    [SerializeField] private float deathTimeout = 1.5f;

    private bool _deathLocked;

    protected override void Awake()
    {
        base.Awake();
        // 기본 공격 상태를 자폭용으로 교체: 공격 애니메이션 끝(AnimEnd) → Dead
        StateMachine.Dict[State.Attack] = new RmrfAttackState(StateMachine, this, "Attack");
        // 사망 상태도 교체: 어디서든 Dead에 들어오면 죽음을 잠금
        StateMachine.Dict[State.Dead] = new RmrfDieState(StateMachine, this, "Dead");
    }

    protected override void Update()
    {
        base.Update();
    }

    // 자폭이 터졌거나 죽음이 시작되면 호출. 이후에는 무엇이 와도 죽음만 실행된다.
    public void LockDeath()
    {
        if (_deathLocked) return;
        _deathLocked = true;

        // 넉백(Hit)·추적(Chase) 등 어떤 상태로 바꾸려 해도 전부 Dead로 가게 함
        AbstractUnitState dead = StateMachine.Dict[State.Dead];
        foreach (State s in System.Enum.GetValues(typeof(State)))
            if (s != State.Dead) StateMachine.Dict[s] = dead;

        ColliderCompo.enabled = false;                                     // 더 이상 공격·감지 대상이 아님
        MoveCompo.RbCompo.constraints = RigidbodyConstraints2D.FreezeAll;  // 콜라이더가 꺼져도 바닥으로 떨어지지 않게
        Destroy(gameObject, deathTimeout);                                 // 안전장치: 무조건 삭제
    }
}
