using Controllers;
using Player.Systems;
using Player.Systems.Interfaces;
using UnityEngine;

namespace Player.Components
{
    public sealed class HealthComponent : MonoBehaviour, IHealthSystemProvider
    {
        [SerializeField]
        private HealthView healthView;

        [field: SerializeField]
        public HealthSystem HealthSystem { get; private set; }

        private HealthUIController healthUIController;

        private void Awake()
        {
            healthUIController = new HealthUIController(HealthSystem.MaxHealth, HealthSystem, healthView);
        }

        private void OnDestroy()
        {
            healthUIController.Dispose();
        }
    }
}
