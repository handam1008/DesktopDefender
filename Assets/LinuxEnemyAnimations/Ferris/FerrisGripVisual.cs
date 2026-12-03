using System.Collections.Generic;
using UnityEngine;

namespace LinuxUnitArt
{
    // The target's renderer follows the claw. Its physics root stays under combat control.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator), typeof(UnitAnimation))]
    [DefaultExecutionOrder(-1000)]
    public sealed class FerrisGripVisual : MonoBehaviour
    {
        [SerializeField] private Transform gripPoint = null;
        private const float ClipFrames = 96f;
        private const float CatchFrame = 16f;
        private const float ReleaseFrame = 76f;
        private static readonly int Attack = Animator.StringToHash("Attack");
        private static readonly int AttackState = Animator.StringToHash("Base Layer.Attack");
        private static readonly HashSet<Transform> HeldVisuals = new HashSet<Transform>();
        private UnitAnimation signals;
        private Animator animator;
        private AbstractUnit owner;
        private AbstractUnit heldUnit;
        private Transform heldVisual;
        private Vector3 baseline;
        private Vector3 written;
        private bool hasOffset;

        private void Awake()
        {
            signals = GetComponent<UnitAnimation>();
            animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            signals.OnAttacked += Catch;
            signals.OnAnimEnd += Release;
        }

        private void OnDisable()
        {
            signals.OnAttacked -= Catch;
            signals.OnAnimEnd -= Release;
            Release();
        }

        private void Catch()
        {
            if (heldVisual || !gripPoint) return;
            owner = GetComponentInParent<AbstractUnit>();
            if (!owner || !owner.target) return;
            var target = owner.target.GetComponentInParent<AbstractUnit>();
            if (!target || target == owner || !target.isActiveAndEnabled ||
                !target.HpCompo || target.HpCompo.Dead || !target.AnimCompo || !target.ColliderCompo)
                return;
            var visual = target.AnimCompo.transform;
            if (visual == target.transform || !visual.IsChildOf(target.transform)) return;
            Vector2 origin = owner.transform.position;
            var closest = target.ColliderCompo.ClosestPoint(origin);
            if ((closest-origin).sqrMagnitude > owner.UnitSo.attackRange * owner.UnitSo.attackRange) return;
            if (!HeldVisuals.Add(visual)) return;
            heldVisual = visual;
            heldUnit = target;
        }

        private void RestoreOffset()
        {
            // Leave any independent position written by an animation or knockback intact.
            if (hasOffset && heldVisual && (heldVisual.localPosition-written).sqrMagnitude < 0.00000001f)
                heldVisual.localPosition = baseline;
            hasOffset = false;
        }

        private void Update() => RestoreOffset();

        private void LateUpdate()
        {
            if (ReferenceEquals(heldVisual, null)) return;
            if (!heldVisual || !heldUnit || !heldVisual.gameObject.activeInHierarchy ||
                !heldUnit.isActiveAndEnabled || !heldUnit.HpCompo || heldUnit.HpCompo.Dead ||
                !heldUnit.ColliderCompo || !heldUnit.ColliderCompo.enabled || !owner ||
                !owner.isActiveAndEnabled || !owner.HpCompo || owner.HpCompo.Dead ||
                !gripPoint || !animator.isActiveAndEnabled || !animator.GetBool(Attack))
            {
                Release();
                return;
            }
            var state = animator.GetCurrentAnimatorStateInfo(0);
            float frame = state.normalizedTime * ClipFrames;
            if (state.fullPathHash != AttackState || frame < CatchFrame - 1f || frame >= ReleaseFrame)
            {
                Release();
                return;
            }
            var bounds = heldUnit.ColliderCompo.bounds;
            Vector3 edge = new Vector3(bounds.min.x, bounds.center.y, gripPoint.position.z);
            float weight = Mathf.Min(Mathf.Clamp01((frame-CatchFrame)/3f),
                                     Mathf.Clamp01((ReleaseFrame-frame)/4f));
            Vector3 delta = heldVisual.parent.InverseTransformVector(gripPoint.position - edge);
            baseline = heldVisual.localPosition;
            written = baseline + delta * weight;
            heldVisual.localPosition = written;
            hasOffset = true;
        }

        private void Release()
        {
            RestoreOffset();
            if (!ReferenceEquals(heldVisual, null)) HeldVisuals.Remove(heldVisual);
            heldVisual = null;
            heldUnit = null;
        }
    }
}
