using System;
using System.Collections;
using KSM._00.Scripts;
using UnityEngine;
public enum UnitType
{
    Enemy,
    Charcter,
}
public abstract class AbstractUnit : MonoBehaviour
{
    [field:SerializeField]public UnitSO UnitSo { get; private set; }
    [field:SerializeField]public AbstractAttackSO Attack { get; private set; }
    public Animator AnimCompo { get; private set; }
    public UnitAnimation UnitAnimCompo { get; private set; }
    public HealthSystem HpCompo { get; private set; }
    public MoveSystem MoveCompo { get; private set; }
    public SpriteRenderer RenderCompo { get; private set; }
    public float Dir => UnitSo.unitType == UnitType.Enemy ? -1f : 1f;
    public Transform target;
    public float lastAttackTime;
    public StateMachine StateMachine { get; private set; }
    public Collider2D ColliderCompo { get; private set; }

    public event Action<Transform> OnAttackStarted;

    //이 유닛이 주는 피해 배율 (Tower가 스테이지 배율로 설정, 기본 1)
    public float DamageRate { get; set; } = 1f;

    [Header("슬로우관련")]
    
    public float SpeedRate { get; private set; } = 1f;
    private Coroutine _slowRoutine;
    private AbstractUnit _note;
    
    public void NotifyAttack()
    {
        if (target == null) return;

        OnAttackStarted?.Invoke(target);
         
    }

    

    protected virtual void Awake()
    {
        AnimCompo = GetComponentInChildren<Animator>();
        AnimCompo.runtimeAnimatorController =  UnitSo.animatorController;
        UnitAnimCompo = GetComponentInChildren<UnitAnimation>();
        HpCompo = GetComponent<HealthSystem>();
        MoveCompo = GetComponent<MoveSystem>();
        RenderCompo = GetComponentInChildren<SpriteRenderer>();
        ColliderCompo = GetComponent<Collider2D>();
        StateMachine = new();
        StateMachine.Add(State.Attack,new AttackState(StateMachine,this,"Attack"));
        StateMachine.Add(State.Chase,new ChaseState(StateMachine,this,"Chase"));
        StateMachine.Add(State.Hit,new HitState(StateMachine,this,"Hit"));
        StateMachine.Add(State.Dead, new DieState(StateMachine,this,"Dead"));
        StateMachine.Add(State.WaitAttack, new WaitAttakState(StateMachine,this,"Wait"));
        StateMachine.Add(State.Corpse, new CorpseState(StateMachine,this,"Corpse"));
        StateMachine.Init(State.Chase);
        InitInfo();
       
       
    }

    private void Start()
    {
        HpCompo.OnDeath += () =>
        {
            StateMachine.ChangeState(State.Dead);
        };
        HpCompo.OnKnockbacked +=  () =>
        {
            //발사 전에 넉백으로 끊긴 공격은 쿨타임을 쓰지 않는다 (안 그러면 공격도 못 하고 쿨타임만 계속 돈다)
            bool canceled = StateMachine.CurrentState is AttackState attack && !attack.Fired;
            float lastAttack = lastAttackTime;
            StateMachine.ChangeState(State.Hit);
            if (canceled) lastAttackTime = lastAttack;
        };

        //타워 피격음은 따로 정한다 (적 타워: TowerBreakEffect, 우리 타워: 아직 없음)
        if (TryGetComponent(out RYU.Script.Tower.TowerBreakEffect _)) return;
        bool isEnemy = UnitSo.unitType == UnitType.Enemy;
        HpCompo.OnDamaged += () => RYU.Script.Sound.GameSound.Play(lib => isEnemy ? lib.enemyHit : lib.allyHit);
        HpCompo.OnKnockbacked += () => RYU.Script.Sound.GameSound.Play(lib => lib.knockback);
        if (isEnemy) HpCompo.OnDeath += () => RYU.Script.Sound.GameSound.Play(lib => lib.enemyDeath);
    }

    public virtual void EndAttack()
    {
        
    }

    protected virtual void Update()
    {
        StateMachine.CurrentState.UpdateState();
    }
    
    public void ApplySlow(float rate, float time, AbstractUnit notePrefab)
    {
        if (_slowRoutine != null) StopCoroutine(_slowRoutine);  
        _slowRoutine = StartCoroutine(SlowRoutine(rate, time, notePrefab));
    }

    private IEnumerator SlowRoutine(float rate, float time, AbstractUnit notePrefab)
    {
        SpeedRate = rate;
        MoveCompo.SpeedMultiplier = rate;
        AnimCompo.speed = rate;
        if (_note == null && notePrefab != null)
        {
            _note = notePrefab;
            _note.transform.position = transform.position;
           // _note.transform.localScale = new Vector2(notePrefab.transform.localScale.x/2, notePrefab.transform.localScale.y/2);
        }
            

        yield return new WaitForSeconds(time);

        SpeedRate = 1f;
        MoveCompo.SpeedMultiplier = 1f;
        AnimCompo.speed = 1f;
        if (_note != null) Destroy(_note.gameObject);
    }

    protected virtual void InitInfo()
    {
        HpCompo.Init(UnitSo.maxHp,UnitSo);
        MoveCompo.InitMove(UnitSo.moveSpeed,Dir);
    }

    public virtual void PrepareAttack()
    {
        
    }

 

    public Collider2D[] DetecPlayer()
    {
        return Physics2D.OverlapCircleAll(transform.position, UnitSo.attackRange,UnitSo.whatIsDetect);
    }

    public Collider2D NearTarget()
    {
        Collider2D[] targets = DetecPlayer();
        Collider2D nearTarget = null;
        float near = 500f;
        foreach (Collider2D c in targets)
        {
            float t = Mathf.Abs(c.transform.position.x - transform.position.x);
            if (t < near)
            {
                near = t;    
                nearTarget = c;
            }
            
        }
        return nearTarget;
    }
    public Collider2D FarTarget()
    {
        Collider2D[] targets = DetecPlayer();
        Collider2D farTarget = null;
        float far = 0f;
        foreach (Collider2D c in targets)
        {
            float t = Mathf.Abs(c.transform.position.x - transform.position.x);
            if (t > far)
            {
                far = t;    
                farTarget = c;
            }
            
        }
        return farTarget;
    }

    private void OnDrawGizmosSelected()
    {
        if(UnitSo == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, UnitSo.attackRange);
    }
}
