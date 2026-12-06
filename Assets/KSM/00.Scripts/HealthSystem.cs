using System;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour ,IDamageAble
{
    [field:SerializeField] public int Health { get; private set; }
    public int _maxHealth { get; private set; }
    public event Action OnKnockbacked;
    public event Action OnDamaged;
    public event Action OnDeath;
    public bool Dead => Health <= 0;
    private readonly List<float> _knockbacks = new();
    private int _count;
    public event Action OnReceive;
    private AbstractUnit _unit;
    public event Func<int, bool> CanTakedamage;

    private void Awake()
    {
        _unit = GetComponent<AbstractUnit>();
    }


    public void Init(int health,UnitSO unit)
    {
        _maxHealth = health;
        Health = _maxHealth;
        _count = 0;
        _knockbacks.Clear();
        _knockbacks.AddRange(unit.knockbackList);
        _knockbacks.Sort();
        _knockbacks.Reverse();
    }

    public void Receive()
    {
        Health = _maxHealth / 2;
        OnReceive?.Invoke();
        while (_knockbacks.Count > _count && Health <= _maxHealth * _knockbacks[_count])
            _count++;
    }


    public void Damage(int dmg, AbstractUnit unit)
    {
        if (Dead) return;

        //스테이지 배율을 받은 적은 공격력도 그만큼 세진다 (자기 자신을 공격자로 넘기는 경우는 제외)
        if (unit != null && unit != _unit) dmg = Mathf.RoundToInt(dmg * unit.DamageRate);

        if (CanTakedamage?.Invoke(dmg) == false) return;

        Health -= TypeDamageManager.instance.TypeChecking(_unit,unit,dmg);
        
        if (Dead)
        {
            Debug.Log(gameObject.name +" 사망");
            OnDeath?.Invoke();
            return;
        }
        OnDamaged?.Invoke();
        bool canHit = false;
        while (_knockbacks.Count >_count&& Health <= _maxHealth * _knockbacks[_count])
        {
            _count++;
            canHit = true;
        }
        if (canHit) OnKnockbacked?.Invoke();


    }

    public float GetPercentage()
    {
        return (float)Health / _maxHealth * 100f;
    }
   
}
