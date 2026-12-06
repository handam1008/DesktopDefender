using System;
using UnityEngine;

public class PierceShpere : MonoBehaviour
{
    [SerializeField] private float speed = 20;
    [SerializeField] private float lifeTime = 2f; //관통하므로 맞혀도 안 사라진다. 일정 시간 뒤 지운다
    public event Action<PierceShpere> GetReadyToFire;

    private int _attackDamage;
    private int _random;
    private LayerMask _target;
    private Rigidbody2D _rigidbody2D;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }



    public void Init(int attackdamage, LayerMask target)
    {
        _attackDamage = attackdamage;
        _target = target;
        _random = UnityEngine.Random.Range(attackdamage - 3, attackdamage);
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        GetReadyToFire?.Invoke(this);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        //태그는 유닛마다 달라서(VLC는 Untagged, 아군 기지는 Enemy) 공격자의 감지 레이어로 거른다
        if ((_target.value & (1 << other.gameObject.layer)) == 0) return;
        if (other.TryGetComponent(out AbstractUnit healthSystem))
        {
            healthSystem.HpCompo.Damage(_random, healthSystem);
        }
    }

    public void Shoot()
    {
        Vector2 launchDir = new Vector2(-1, 0);

        _rigidbody2D.linearVelocityX = launchDir.x * speed;

    }

}
