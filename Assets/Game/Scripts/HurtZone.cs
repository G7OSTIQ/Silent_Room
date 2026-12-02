using UnityEngine;

namespace Game.Scripts
{
    public class HurtZone: MonoBehaviour
    {
        [SerializeField] private int damage = 1;

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(damage);
            }
        }
    }
}