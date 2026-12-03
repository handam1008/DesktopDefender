using UnityEngine;

namespace KSM.Nero
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class NeroBullSummoner : MonoBehaviour
    {
        [SerializeField] private NeroBullCharge bullPrefab = null;
        private static readonly Vector2 TitanSpawnOffset = new Vector2(2.25f, 0.90625f);
        [Tooltip("Bull pivot in Nero's local space at the end of the summon clip.")]
        [SerializeField] private Vector2 spawnOffset = TitanSpawnOffset;

        private static readonly int AttackState = Animator.StringToHash("Base Layer.Attack");
        private static readonly int AttackFlag = Animator.StringToHash("Attack");
        private Animator animator;
        private SpriteRenderer source;
        private bool armed;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            source = GetComponent<SpriteRenderer>();
            // Unpacked visuals may still carry the original prefab's default offset.
            if (spawnOffset.x == 1.21875f && spawnOffset.y == 0.046875f)
                spawnOffset = TitanSpawnOffset;
        }

        private void OnDisable() => armed = false;

        // Frame zero arms this attack. An interrupted clip never reaches its release event.
        public void BeginBullSummon() => armed = true;

        public void SummonBull()
        {
            if (!armed || !isActiveAndEnabled)
                return;

            armed = false;
            AnimatorStateInfo state = animator.IsInTransition(0)
                ? animator.GetNextAnimatorStateInfo(0)
                : animator.GetCurrentAnimatorStateInfo(0);
            if (state.fullPathHash != AttackState || !animator.GetBool(AttackFlag) || !bullPrefab)
                return;

            Vector2 offset = spawnOffset;
            if (source.flipX) offset.x = -offset.x;
            if (source.flipY) offset.y = -offset.y;

            // Place it in Nero's sprite coordinates once, then release into the same scene.
            NeroBullCharge bull = Instantiate(bullPrefab, transform, false);
            bull.transform.localPosition = offset;
            bull.transform.SetParent(null, true);
            bull.InheritAppearance(source);
        }
    }
}
