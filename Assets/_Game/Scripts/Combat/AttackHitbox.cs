using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rulebreaker.Combat
{
    [RequireComponent(typeof(Collider2D))]
    public class AttackHitbox : MonoBehaviour
    {
        [SerializeField] private LayerMask _targetLayer;
        [SerializeField] private HitstopController _hitstopController;
        [SerializeField] private float _hitstopDuration = 0.04f;

        private Collider2D _collider;
        private readonly HashSet<Collider2D> _hitThisSwing = new HashSet<Collider2D>();
        private int _damage;

        public event Action<Collider2D> OnTargetHit;

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _collider.isTrigger = true;
            _collider.enabled = false;

            if (_hitstopController == null)
            {
                _hitstopController = FindAnyObjectByType<HitstopController>();
            }
        }

        public void BeginSwing(int damage, float hitstopDuration)
        {
            _damage = Mathf.Max(0, damage);
            if (hitstopDuration > 0f)
            {
                _hitstopDuration = hitstopDuration;
            }

            _hitThisSwing.Clear();
            _collider.enabled = true;
        }

        public void EndSwing()
        {
            _collider.enabled = false;
            _hitThisSwing.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (((1 << other.gameObject.layer) & _targetLayer) == 0) return;
            if (!_hitThisSwing.Add(other)) return;

            if (other.TryGetComponent<TrainingDummy>(out var dummy))
            {
                dummy.TakeHit(_damage);
            }

            _hitstopController?.TriggerHitstop(_hitstopDuration);
            OnTargetHit?.Invoke(other);
        }
    }
}
