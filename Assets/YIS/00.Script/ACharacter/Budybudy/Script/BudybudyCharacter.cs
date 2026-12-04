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

        if (FindNearTarget() == null) return;

        if (_supportUnit == null)
        {
            _supportUnit = FindNearTarget().transform;
            AbstractUnit support = _supportUnit.GetComponentInParent<AbstractUnit>();

            LinkSupport(support);
            
        }

    }

    private void FixedUpdate()
    {
        if (FindNearTarget() == null)
        {
            _lr.positionCount = 0;
            return;
        }

        if (_supportUnit == null)
        {
            _supportUnit = FindNearTarget().transform;
            AbstractUnit support = _supportUnit.GetComponentInParent<AbstractUnit>();

            LinkSupport(support);

        }
        _lr.positionCount = 2;
            _lr.SetPosition(0, transform.position);
            _lr.SetPosition(1, _supportUnit.transform.position);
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
            float dis = (target.transform.position - transform.position).magnitude;
            if (dis < nearestDistance && dis != 0)
            {
                nearestDistance = dis;
                realTarget = target;
            }
        }
        return realTarget;
    }
}
