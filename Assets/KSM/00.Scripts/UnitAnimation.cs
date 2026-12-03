using System;
using UnityEngine;

public class UnitAnimation : MonoBehaviour
{
    public event Action OnAnimEnd;
    public event Action OnAttacked;

    public int AttackFrame { get; private set; }

    public void Attack(AnimationEvent marker)
    {
        float fps = marker.animatorClipInfo.clip.frameRate;
        AttackFrame = Mathf.RoundToInt(marker.time * fps);

        OnAttacked?.Invoke();
    }
    

    public void AnimEnd()
    {
        OnAnimEnd?.Invoke();
    }
}