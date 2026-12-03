using UnityEngine;

namespace KSM.Nero
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class NeroBullCharge : MonoBehaviour
    {
        [Tooltip("World units per second during the charge.")]
        [SerializeField, Min(0.01f)] private float moveSpeed = 3f;
        [Tooltip("World units to travel before the embers disperse.")]
        [SerializeField, Min(0f)] private float travelDistance = 4f;

        private const int FramesPerSecond = 24;
        private const int ThreatFrames = 24;
        private const int StrideFrames = 16;
        private const int FadeFrames = 14;
        private const double ThreatSeconds = (double)ThreatFrames / FramesPerSecond;
        private const double StrideSeconds = (double)StrideFrames / FramesPerSecond;
        private const double FadeSeconds = (double)FadeFrames / FramesPerSecond;
        private static readonly int ThreatState = Animator.StringToHash("Base Layer.Threat");
        private static readonly int ChargeState = Animator.StringToHash("Base Layer.Charge");
        private static readonly int FadeState = Animator.StringToHash("Base Layer.Fade");

        private Animator animator;
        private SpriteRenderer visual;
        private Vector3 start;
        private Vector3 end;
        private double chargeSeconds;
        private int strideCount;
        private double age;
        private int birthFrame;
        private int sampledState;
        private int sampledFrame = -1;
        private bool finished;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            visual = GetComponent<SpriteRenderer>();
            birthFrame = Time.frameCount;
            animator.speed = 0f;
        }

        internal void InheritAppearance(SpriteRenderer source)
        {
            gameObject.layer = source.gameObject.layer;
            visual.sharedMaterial = source.sharedMaterial;
            visual.sortingLayerID = source.sortingLayerID;
            // It has just stepped out in front of Nero's painted gate.
            visual.sortingOrder = Mathf.Min(source.sortingOrder + 1, short.MaxValue);
            visual.renderingLayerMask = source.renderingLayerMask;
            visual.flipX = source.flipX;
            visual.flipY = source.flipY;
            visual.color = source.color;
        }

        private void Start()
        {
            start = transform.position;
            Vector3 direction = transform.TransformVector(visual.flipX ? Vector3.left : Vector3.right).normalized;
            float distance = Mathf.Max(0f, travelDistance);
            end = start + direction * distance;
            chargeSeconds = distance / (double)Mathf.Max(0.01f, moveSpeed);
            strideCount = Mathf.Max(1, Mathf.RoundToInt((float)(chargeSeconds / StrideSeconds)));
            ShowFrame(ThreatState, 0, ThreatFrames);
        }

        private void ShowFrame(int state, int frame, int frameCount)
        {
            if (state == sampledState && frame == sampledFrame)
                return;
            sampledState = state;
            sampledFrame = frame;
            // Sample inside the sprite's exposure, including for exact 1/24 s boundaries.
            animator.Play(state, 0, (frame + 0.25f) / frameCount);
        }

        private void Update()
        {
            if (finished || Time.frameCount == birthFrame || Time.deltaTime <= 0f)
                return;
            age += Time.deltaTime;
            if (age < ThreatSeconds)
            {
                ShowFrame(ThreatState, (int)(age * FramesPerSecond), ThreatFrames);
                return;
            }
            double travelAge = age - ThreatSeconds;
            if (travelAge < chargeSeconds)
            {
                double progress = travelAge / chargeSeconds;
                transform.position = Vector3.Lerp(start, end, (float)progress);
                int frame = (int)(progress * strideCount * StrideFrames) % StrideFrames;
                ShowFrame(ChargeState, frame, StrideFrames);
                return;
            }
            transform.position = end;
            double fadeAge = travelAge - chargeSeconds;
            if (fadeAge < FadeSeconds)
            {
                ShowFrame(FadeState, (int)(fadeAge * FramesPerSecond), FadeFrames);
                return;
            }
            finished = true;
            Destroy(gameObject, 0f);
        }
    }
}
