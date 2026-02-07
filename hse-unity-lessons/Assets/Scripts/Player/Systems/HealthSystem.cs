using Player.Systems.Interfaces;
using System;
using UnityEngine;

namespace Player.Systems
{
    [Serializable]
    public sealed class HealthSystem : IHealthSystem, IHealthChangeNotificator
    {
        public event Action<int> HealthAdded;
        public event Action<int> HealthRemoved;

        [SerializeField]
        [Min(1)]
        private int maxHealth;

        public int MaxHealth => maxHealth;

        private int health;

        public int CurrentHealth
        {
            get => health;
            private set => health = Mathf.Clamp(value, 0, maxHealth);
        }

        public void TakeDamage(int heartsAmount)
        {
            CurrentHealth -= heartsAmount;
            HealthRemoved?.Invoke(heartsAmount);
        }

        public void Heal(int heartsAmount)
        {
            CurrentHealth += heartsAmount;

            HealthAdded?.Invoke(heartsAmount);
        }
    }
}
