using TMPro;
using UnityEngine;

// BlueFish 공격: Attack 애니메이션 이벤트 → 가장 가까운 아군을 < > 로 감싸고 터뜨림
[CreateAssetMenu(fileName = "BlueMarqueeAttack", menuName = "SO/BlueMarqueeAttack")]
public class BlueMarqueeAttackSO : AbstractAttackSO
{
    public TMP_FontAsset font;
    public Color color = new Color(0.25f, 0.45f, 1f);
    public ParticleSystem fragmentFx;
    public float wrapTime = 0.25f, squeezeTime = 0.12f, popTime = 0.2f;
    public float knockbackDistance = 1f;

    public override void Attacking(AbstractUnit unit)
    {
        Collider2D near = unit.NearTarget();
        if (near != null && near.TryGetComponent(out AbstractUnit target))
            MarqueeEffect.Create(this, unit, target);
    }
}
