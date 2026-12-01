using DG.Tweening;
using RYU.Script.Tower;
using TMPro;
using UnityEngine;

// < > 가 날아와 대상을 감쌈 → 조임 → 터짐(데미지·넉백, "<marquee>" 글자, 파편 파티클)
public class MarqueeEffect : MonoBehaviour
{
    private BlueMarqueeAttackSO _cfg;
    private AbstractUnit _attacker, _target;
    private int _damage, _layer, _order;
    private Vector3 _offset;
    private bool _popped;

    public static void Create(BlueMarqueeAttackSO cfg, AbstractUnit attacker, AbstractUnit target)
    {
        var fx = new GameObject("MarqueeEffect").AddComponent<MarqueeEffect>();
        fx._cfg = cfg;
        fx._attacker = attacker;
        fx._target = target;
        fx._damage = attacker.UnitSo.attackDmg;
        fx.Play();
    }

    private void Play()
    {
        Bounds body = _target.ColliderCompo.bounds;
        transform.position = body.center;
        _offset = body.center - _target.transform.position;
        _layer = _target.RenderCompo.sortingLayerID;
        _order = _target.RenderCompo.sortingOrder + 10;

        float half = body.extents.x + 0.15f;
        float pop = _cfg.wrapTime + _cfg.squeezeTime;
        Destroy(gameObject, pop + _cfg.popTime + 0.5f);

        Sequence seq = DOTween.Sequence().SetLink(gameObject);
        foreach (int side in new[] { -1, 1 })
        {
            TextMeshPro t = CreateText(side < 0 ? "<" : ">", 8f);
            t.transform.localPosition = new Vector3(side * (half + 1.2f), 0f);
            t.alpha = 0f;
            seq.Insert(0f, t.transform.DOLocalMoveX(side * half, _cfg.wrapTime).SetEase(Ease.OutBack));
            seq.Insert(0f, Fade(t, 1f, _cfg.wrapTime / 2f));
            seq.Insert(_cfg.wrapTime, t.transform.DOLocalMoveX(side * half * 0.75f, _cfg.squeezeTime).SetEase(Ease.InQuad));
            seq.Insert(pop, t.transform.DOScale(1.6f, _cfg.popTime));
            seq.Insert(pop, Fade(t, 0f, _cfg.popTime));
        }
        seq.InsertCallback(pop, Pop);
    }

    private void LateUpdate()
    {
        if (!_popped && _target != null) transform.position = _target.transform.position + _offset;
    }

    private void Pop()
    {
        _popped = true;

        TextMeshPro word = CreateText("<marquee>", 4f);
        word.transform.DOLocalMoveY(0.6f, 0.45f).SetLink(gameObject);
        Fade(word, 0f, 0.45f).SetEase(Ease.InQuad).SetLink(gameObject);

        if (_cfg.fragmentFx != null)
        {
            var fx = Instantiate(_cfg.fragmentFx, transform.position, Quaternion.identity).GetComponent<ParticleSystemRenderer>();
            fx.sortingLayerID = _layer;
            fx.sortingOrder = _order;
        }

        // 예외 처리: 데미지는 다른 팀원 코드(HealthSystem·TypeDamageManager)를 거침.
        // 거기서 예외가 나도 연출은 끝까지 정리되게 하고, 원인은 콘솔에 남긴다.
        try
        {
            Hit();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[BlueFish] {(_target != null ? _target.name : "대상")}에게 데미지 실패: {e.Message}");
        }
    }

    private void Hit()
    {
        if (_target == null || _target.HpCompo.Dead) return;
        _target.HpCompo.Damage(_damage, _attacker);
        if (_target.HpCompo.Dead || _target is PlayerTower) return;

        float x = _target.transform.position.x - _target.Dir * _cfg.knockbackDistance;
        _target.transform.DOMoveX(x, 0.2f).SetEase(Ease.OutQuad).SetLink(_target.gameObject);
    }

    private TextMeshPro CreateText(string text, float size)
    {
        var t = new GameObject(text).AddComponent<TextMeshPro>();
        t.transform.SetParent(transform, false);
        if (_cfg.font != null) t.font = _cfg.font;
        t.richText = false; // "<marquee>"가 태그로 먹히지 않게
        t.text = text;
        t.fontSize = size;
        t.color = _cfg.color;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.sortingLayerID = _layer;
        t.sortingOrder = _order;
        return t;
    }

    private static Tween Fade(TextMeshPro t, float to, float time) =>
        DOTween.To(() => t.alpha, a => t.alpha = a, to, time);
}
