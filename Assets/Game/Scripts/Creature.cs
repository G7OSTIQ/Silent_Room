using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts
{
   [RequireComponent(typeof(Rigidbody))]
    public abstract class Creature : MonoBehaviour
    {
        [SerializeField] protected CreatureSettings settings;
        public event Action Finished; 

        private bool hasHitThisRush;   // only hits the player once

        private void Awake()
        {
            Rigidbody body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }
        
        public void Begin(List<Vector3> path)
        {
            StartCoroutine(AttackRoutine(path));
        }
        
        protected abstract IEnumerator AttackRoutine(List<Vector3> path);
        
        protected void StartNewRush()
        {
            hasHitThisRush = false;
        }
        
        protected void Finish()
        {
            Finished?.Invoke();
            Destroy(gameObject);
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (hasHitThisRush)
                return;
            
            if (!other.TryGetComponent(out IDamageable target))
                return;
            
            if (other.TryGetComponent(out PlayerHiding hiding) && hiding.IsHiding)
            {
                Debug.Log(settings.CreatureName + " passed by... the player was hiding"); // TEST
                return;
            }

            hasHitThisRush = true;
            int damage = settings.InstantKill ? int.MaxValue : settings.Damage;
            target.TakeDamage(damage);
        }
    }
}