using Controllers.Base;
using Player.Systems.Interfaces;
using System;
using Views;

namespace Controllers
{
    public sealed class HealUIController : ControllerBase<HealView>, IDisposable
    {
        private const int HealAmount = 1;
        private const int HealCost = 1;

        private readonly IHealthSystem healthSystem;
        private readonly IMoneySystem moneySystem;

        private bool disposed;

        public HealUIController(HealView view, IMoneySystem moneySystem, IHealthSystem healthSystem) : base(view)
        {
            this.healthSystem = healthSystem;
            this.moneySystem = moneySystem;

            View.BtnHealClicked.AddListener(OnBtnHealClicked);
        }

        private void OnBtnHealClicked()
        {
            if (healthSystem.MaxHealth != healthSystem.CurrentHealth &&
                moneySystem.TryTakeMoney(HealCost))
            {
                healthSystem.Heal(HealAmount);
            }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            View.BtnHealClicked.RemoveListener(OnBtnHealClicked);
        }
    }
}
