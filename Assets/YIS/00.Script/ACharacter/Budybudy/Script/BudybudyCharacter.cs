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
        SetupRetroLine();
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

    //레트로 점선: 어두운 테두리 + 연두색 몸통, 4칸 선 2칸 빈칸을 픽셀 그대로(Point) 반복
    private void SetupRetroLine()
    {
        const int W = 6, H = 4;
        Color clear = Color.clear;
        Color edge = new Color32(0x2B, 0x4A, 0x1A, 0xFF);
        Color body = new Color32(0xA6, 0xD9, 0x3B, 0xFF);
        Color light = new Color32(0xD8, 0xF2, 0x7A, 0xFF);
        Color[] rows = { edge, body, light, edge }; //아래 → 위

        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Repeat
        };
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
                tex.SetPixel(x, y, x < 4 ? rows[y] : clear);
        tex.Apply();

        //유닛 스프라이트와 같은 셰이더를 써서 같은 조명을 받게 한다
        _lr.material = new Material(RenderCompo.sharedMaterial) { mainTexture = tex };
        _lr.textureMode = LineTextureMode.Tile;
        _lr.textureScale = new Vector2((float)H / W, 1f); //텍셀을 정사각형으로
        _lr.widthCurve = AnimationCurve.Constant(0f, 1f, 1f);
        _lr.widthMultiplier = 0.12f; //텍셀 4줄 = 텍셀 0.03
        _lr.numCapVertices = 0;
        _lr.numCornerVertices = 0;
        _lr.startColor = _lr.endColor = Color.white;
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
