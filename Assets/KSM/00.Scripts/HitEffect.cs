using System;
using UnityEngine;

namespace KSM._00.Scripts
{
    public class HitEffect : MonoBehaviour
    {
      [SerializeField]private  ParticleSystem _hitEffect;
      private HealthSystem _healthSystem;
      public Transform hitPos;

      private void Awake()
      {
          _healthSystem = GetComponent<HealthSystem>();
      }

      private void Start()
      {
          _healthSystem.OnDamaged += HandleHit;
      }

      private void OnDestroy()
      {
          _healthSystem.OnDamaged -= HandleHit;
      }

      public void HandleHit()
      {
          Instantiate(_hitEffect, hitPos.position, Quaternion.identity);
      }
    }
}