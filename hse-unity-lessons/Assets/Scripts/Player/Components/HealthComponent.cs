using Controllers;
using Player.Systems;
using Player.Systems.Interfaces;
using UnityEngine;
using Views;

namespace Player.Components
{
    [RequireComponent(typeof(MoneyComponent))]
    public sealed class HealthComponent : MonoBehaviour, IHealthSystemProvider
    {
        [SerializeField]
        private MoneyComponent moneyComponent;

        [SerializeField]
        private HealthView healthView;

        [SerializeField]
        private HealView healView;

        [Header("Systems")]
        [SerializeField]
        private HealthSystem healthSystem;

        public IHealthSystem HealthSystem => healthSystem;

        private HealthUIController healthUIController;
        private HealUIController healUIController;

        private void Awake()
        {
            healthUIController = new HealthUIController(healthSystem.MaxHealth, healthSystem, healthView);
            healUIController = new HealUIController(healView, moneyComponent.MoneySystem, healthSystem);
        }

        private void OnDestroy()
        {
            healthUIController.Dispose();
            healUIController.Dispose();
        }
    }
}
