using UnityEngine;
using System.Collections.Generic;
using RYU.Script.Charcter;

public class SpiderUnit : AbstractUnit
{
    private const int LaunchFrame = 32; 
    private const int FirstHitFrame = 36;  
    private const int TurnFrame = 59;     
    private const int ReturnFrame = 90;  
    private const int LastHitFrame = 91;  
    private const int ClipFrameCount = 110;
    private readonly Dictionary<HealthSystem, float> _damageTotals = new();

    public override void PrepareAttack()
    {
        base.PrepareAttack();
        _damageTotals.Clear();
    }

    private const float NearX = (79f - 43.5f) / 32f;
    private const float FarX = NearX + 56f / 32f;

    [SerializeField] private float hitHeight = -0.45f;
    [SerializeField] private Vector2 fullSize = new Vector2(1.5f, 1.5f);
    [SerializeField, Range(0.1f, 1f)] private float returnEndScale = 0.75f;
    [SerializeField, Range(FirstHitFrame, LastHitFrame)]
    private int previewFrame = TurnFrame;

    protected override void Awake()
    {
        base.Awake();
        UnitAnimCompo.OnAttacked += DetectTarget;
    }

    private void OnDestroy()
    {
        if (UnitAnimCompo)
            UnitAnimCompo.OnAttacked -= DetectTarget;
    }
    private Rect HitRect(int frame)
    {
        float outbound = Mathf.InverseLerp(LaunchFrame, TurnFrame, frame);
        float returning = Mathf.InverseLerp(TurnFrame, ReturnFrame, frame);

        float distance = frame <= TurnFrame
            ? Mathf.SmoothStep(NearX, FarX, outbound)
            : Mathf.SmoothStep(FarX, NearX, returning);

        float sizeScale = Mathf.SmoothStep(1f, returnEndScale, returning);
        Vector2 size = fullSize * sizeScale;
        Vector2 center = new Vector2(distance * Dir, hitHeight);

        return new Rect(center - size * 0.5f, size);
    }

    public void DetectTarget()
    {
        int frame = UnitAnimCompo.AttackFrame;

        if (!(StateMachine.CurrentState is AttackState) ||
            frame < FirstHitFrame || frame > LastHitFrame)
            return;

        Rect box = HitRect(frame);
        Transform visual = AnimCompo.transform;

        Vector2 center = visual.TransformPoint(box.center);
        Vector2 size = Vector2.Scale(box.size, new Vector2(
            Mathf.Abs(visual.lossyScale.x),
            Mathf.Abs(visual.lossyScale.y)));

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            center, size, visual.eulerAngles.z, UnitSo.whatIsDetect);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out AbstractUnit targetUnit))
            {
                int damage = UnitSo.attackDmg;
                if (UnitSo is CharacterDataSO ally)
                {
                    _damageTotals.TryGetValue(targetUnit.HpCompo, out float previous);
                    float total = previous + ally.ExactAttackDamage;
                    damage = Mathf.RoundToInt(total) - Mathf.RoundToInt(previous);
                    _damageTotals[targetUnit.HpCompo] = total;
                }
                if (damage > 0) targetUnit.HpCompo.Damage(damage, this);
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (!UnitSo) return;

        Animator visual = AnimCompo ? AnimCompo : GetComponentInChildren<Animator>();
        if (!visual) return;

        int frame = previewFrame;

        if (Application.isPlaying)
        {
            if (!(StateMachine?.CurrentState is AttackState)) return;

            AnimatorStateInfo state = visual.GetCurrentAnimatorStateInfo(0);
            if (!state.IsName("Base Layer.Attack")) return;

            frame = Mathf.FloorToInt(state.normalizedTime * ClipFrameCount);
            if (frame < FirstHitFrame || frame > LastHitFrame) return;
        }

        Rect box = HitRect(frame);

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Color oldColor = Gizmos.color;

        Gizmos.matrix = visual.transform.localToWorldMatrix;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(box.center, box.size);

        Gizmos.matrix = oldMatrix;
        Gizmos.color = oldColor;
    }
}
