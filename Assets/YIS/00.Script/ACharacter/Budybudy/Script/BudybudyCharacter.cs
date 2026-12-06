using UnityEngine;

public class BudybudyCharacter : AbstractUnit
{
    public Transform _supportUnit;
    private LineRenderer _lr;
    private AbstractUnit _linkedSupport;
    private float _nextSupportAttackTime;
    [SerializeField] private LayerMask _whatIsUnit;

    protected override void Awake()
    {
        base.Awake();
    }
    
    private void Start()
    {
        HpCompo.OnDeath += () =>
        {
            StateMachine.ChangeState(State.Dead);
        };

        HpCompo.OnKnockbacked += () =>
        {
            StateMachine.ChangeState(State.Hit);
        };

        _lr = GetComponent<LineRenderer>();
        _lr.useWorldSpace = true;
    }

    private void FixedUpdate()
    {
        //연결한 아군이 죽거나 사라지면 가장 가까운 다른 아군으로 다시 연결
        if (_linkedSupport == null || _linkedSupport.HpCompo.Dead)
        {
            Collider2D near = FindNearTarget();
            if (near == null)
            {
                _supportUnit = null;
                _lr.positionCount = 0;
                return;
            }
            _supportUnit = near.transform;
            LinkSupport(near.GetComponentInParent<AbstractUnit>());
        }

        _lr.positionCount = 2;
        _lr.SetPosition(0, transform.position);
        _lr.SetPosition(1, _supportUnit.position);
    }

    private void LinkSupport(AbstractUnit support)
    {
        if (_linkedSupport != null)
            _linkedSupport.OnAttackStarted -= HandleSupportAttack;
        _linkedSupport = support;
        _linkedSupport.OnAttackStarted += HandleSupportAttack;
    }

    private void HandleSupportAttack(Transform attackTarget)
    {
        if (attackTarget == null || HpCompo.Dead || Time.time < _nextSupportAttackTime
            || StateMachine.CurrentState is AttackState
            || StateMachine.CurrentState is KSM._00.Scripts.HitState)
            return;

        _nextSupportAttackTime = Time.time + UnitSo.attackCoolTime;
        target = attackTarget;
        StateMachine.ChangeState(State.Attack);
    }

    private void OnDestroy()
    {
        if (_linkedSupport != null)
            _linkedSupport.OnAttackStarted -= HandleSupportAttack;
    }

    public Collider2D FindNearTarget()
    {
        Collider2D[] targets = Physics2D.OverlapCircleAll(transform.position, 10, _whatIsUnit);
        Collider2D realTarget = null;
        float nearestDistance = float.MaxValue;


        foreach (Collider2D target in targets)
        {
            //PC(우리 타워), 자기 자신, 죽은 유닛은 연결하지 않는다
            AbstractUnit unit = target.GetComponentInParent<AbstractUnit>();
            if (unit == null || unit == this || unit is RYU.Script.Tower.PlayerTower || unit.HpCompo.Dead)
                continue;

            float dis = (target.transform.position - transform.position).magnitude;
            if (dis < nearestDistance)
            {
                nearestDistance = dis;
                realTarget = target;
            }
        }
        return realTarget;
    }
}
