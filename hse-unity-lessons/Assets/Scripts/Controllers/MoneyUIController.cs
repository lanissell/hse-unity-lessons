using Controllers.Base;
using Player.Systems.Interfaces;
using System;
using Views;

namespace Controllers
{
    public sealed class MoneyUIController : ControllerBase<MoneyView>, IDisposable
    {
        private readonly IMoneyChangeNotificator moneyChangeNotificator;

        private bool disposed;

        public MoneyUIController(MoneyView view, IMoneyChangeNotificator moneyChangeNotificator) : base(view)
        {
            this.moneyChangeNotificator = moneyChangeNotificator;

            View.SetMoneyAmount(0);

            moneyChangeNotificator.MoneyChanged += OnMoneyChanged;
        }

        private void OnMoneyChanged(int amount)
        {
            View.SetMoneyAmount(amount);
        }


        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            moneyChangeNotificator.MoneyChanged -= OnMoneyChanged;
            disposed = true;
        }
    }
}
