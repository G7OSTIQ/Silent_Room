using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.Entities;
using UnityEngine;

namespace Game.Scripts.Monsters
{
   [RequireComponent(typeof(Rigidbody))]
    public abstract class Creature : MonoBehaviour
    {
        [SerializeField] protected CreatureSettings settings;
        public CreatureSettings Settings => settings;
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
        
        protected IEnumerator MoveAlong(List<Vector3> route)
        {
            for (int i = 0; i < route.Count; i++)
            {
                Vector3 target = route[i];
                
                if (target != transform.position) 
                    transform.rotation = Quaternion.LookRotation(target - transform.position);

                while (Vector3.Distance(transform.position, target) > 0.05f)
                {
                    transform.position = Vector3.MoveTowards(transform.position, target, settings.Speed * Time.deltaTime);
                    yield return null;
                }
            }
        }
        
        protected void StartNewRush()
        {
            hasHitThisRush = false;
        }
        
        protected void Finish() //removes the mob when finish
        {
            Finished?.Invoke();
            Destroy(gameObject);
        }
        
        protected bool TryDamage(Collider other, int damage)
        {
            if (!other.TryGetComponent(out IDamageable target))
                return false;

            // is the  player is hiding
            if (other.TryGetComponent(out PlayerHiding hiding) && hiding.IsHiding)
            {
                Debug.Log(settings.CreatureName + " passed by... the player was hiding"); // TEST
                return false;
            }

            target.TakeDamage(damage);
            return true;
        }
        protected int HitDamage => settings.InstantKill ? int.MaxValue : settings.Damage;
        
        protected virtual void OnTriggerEnter(Collider other) //Children can see it and they can replace it from override
        {
            if (hasHitThisRush)
                return;
            
            if (TryDamage(other, HitDamage))
                hasHitThisRush = true;
            
            /*
            if (!other.TryGetComponent(out IDamageable target))
                return;
            
            if (other.TryGetComponent(out PlayerHiding hiding) && hiding.IsHiding)
            {
                return;
            }

            hasHitThisRush = true;
            int damage = settings.InstantKill ? int.MaxValue : settings.Damage;
            target.TakeDamage(damage);
            */
        }
    }
}