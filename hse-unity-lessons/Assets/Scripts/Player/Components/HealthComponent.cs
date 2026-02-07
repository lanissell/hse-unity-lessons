using Controllers;
using GameMessages;
using GameMessages.Messages;
using Player.Systems;
using Player.Systems.Interfaces;
using System;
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
        private HealthSystem healthSystem = new HealthSystem();

        public IHealthSystem HealthSystem => healthSystem;

        private HealthUIController healthUIController;
        private HealUIController healUIController;

        private void Awake()
        {
            healthUIController = new HealthUIController(healthSystem, healthView);
            healUIController = new HealUIController(healView, moneyComponent.MoneySystem, healthSystem);

            healthSystem.HealthRemoved += OnHealthRemoved;
            Messenger.Instance.Subscribe<StartGameMessage>(OnGameStart);
        }

        private void OnDestroy()
        {
            healthUIController.Dispose();
            healUIController.Dispose();

            healthSystem.HealthRemoved -= OnHealthRemoved;
            Messenger.Instance.Unsubscribe<StartGameMessage>(OnGameStart);
        }

        private void OnHealthRemoved(int _)
        {
            if (healthSystem.CurrentHealth == 0)
            {
                Messenger.Instance.Send(new GameOverMessage());
            }
        }

        private void OnGameStart()
        {
            healthSystem.Heal(healthSystem.MaxHealth - healthSystem.CurrentHealth);
        }
    }
}
