using System;
using System.Collections;
using UnityEngine;

public class Surge : MonoBehaviour
{
    public event Action<Surge> GetReadyToFire;

    private int _attackDamage;
    private int _random;
    



    public void Init(int attackdamage)
    {
        _attackDamage = attackdamage;
        _random = UnityEngine.Random.Range(attackdamage - 3, attackdamage);
    }

    private void Update()
    {
        GetReadyToFire?.Invoke(this);
        
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy")) return;
        if (other.TryGetComponent(out AbstractUnit healthSystem))
        {
            healthSystem.HpCompo.Damage(_random, healthSystem);
            Debug.Log($"{healthSystem.name}이 {_random}만큼의 데미지 입음");
            Destroy(gameObject);
        }
    }

    public void AfterShoot()
    {
        StartCoroutine(Wait());
    }

    IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }

}
