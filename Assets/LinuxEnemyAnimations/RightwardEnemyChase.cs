using KSM._00.Scripts;
using UnityEngine;

namespace LinuxUnitArt
{
    // These two unit visuals use the opposite lane to the project's other enemies.
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-1000)]
    public sealed class RightwardEnemyChase : MonoBehaviour
    {
        private AbstractUnit owner;

        private void OnEnable() => owner = GetComponentInParent<AbstractUnit>();

        private void FixedUpdate()
        {
            if (!owner || !owner.isActiveAndEnabled || !owner.HpCompo || owner.HpCompo.Dead ||
                owner.StateMachine?.CurrentState is not ChaseState || !owner.MoveCompo ||
                owner.MoveCompo.Dir >= 0f)
                return;
            owner.MoveCompo.InitMove(owner.UnitSo.moveSpeed, 1f);
        }
    }
}
