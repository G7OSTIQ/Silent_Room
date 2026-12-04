using UnityEngine;

namespace Game.Scripts
{
    /// <summary>
    /// Attach to a component so it damages an IDamageable.
    /// </summary>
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