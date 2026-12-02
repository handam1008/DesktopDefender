using RYU.Script.Feedback;
using UnityEngine;

public class VLCGuardFeedback : MonoBehaviour
{
    private HealthSystem _health;
    private Animator _animator;

    private void Awake()
    {
        _health = GetComponent<HealthSystem>();
        _animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        _health.OnDamaged += Block;
    }

    private void OnDisable()
    {
        _health.OnDamaged -= Block;
    }

    private void Block()
    {
        if (!_animator.GetBool("Wait")) return;
        GetComponent<HitGlitch>().CancelMaterial();
        _animator.SetTrigger("Blocked");
    }
}
