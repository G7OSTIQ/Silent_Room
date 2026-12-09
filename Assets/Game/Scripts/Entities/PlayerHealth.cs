using System;
using Game.Scripts.Content;
using Game.Scripts.Managers;
using UnityEngine;

namespace Game.Scripts.Entities
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private int maxHealth = 4;

        public int CurrentHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public bool zeroHealth => CurrentHealth == 0;
        public event Action<int, int> HealthChanged;
        public event Action Died;
        [SerializeField] private int HealAmount = 1;

        private void Awake()
        {
            CurrentHealth = maxHealth;// set player hp 100
        }

        private void Start()
        {
            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public void TakeDamage(int damage)
        {
            if (zeroHealth || damage <= 0)
                return;
            
            CurrentHealth = Mathf.Max(CurrentHealth - damage, 0);
            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
            Debug.Log("Ouch! HP: " + CurrentHealth); // TEST: delete later
            
            if (CurrentHealth == 0)
            {
                Debug.Log("Player died"); // TEST: delete later
                Died?.Invoke();
            }
        }
        
        public bool TryHeal(int amount)
        {
            if (zeroHealth || amount <= 0 || CurrentHealth == maxHealth)
                return false;
            
            CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            Debug.Log("Healed! HP: " + CurrentHealth); // TEST: delete later
            return true;
        }
        
        public bool TryUseSurvivalKit()
        {
            if (zeroHealth || CurrentHealth == maxHealth)
                return false;
            
            if (!GameManager.Instance.Inventory.TryRemove(ItemType.SurivivalKit, 1))
                return false;
            
            return TryHeal(HealAmount);
        }

    }
}