using Controllers.Base;
using Player.Systems.Interfaces;
using System;

namespace Controllers
{
    public sealed class HealthUIController : ControllerBase<HealthView>, IDisposable
    {
        private readonly IHealthChangeNotificator healthChangeNotificator;

        private bool disposed;

        public HealthUIController(int heartsAmount, IHealthChangeNotificator healthChangeNotificator, HealthView view) : base(view)
        {
            this.healthChangeNotificator = healthChangeNotificator;

            View.Initialize();
            View.AddHeart(heartsAmount);

            healthChangeNotificator.HealthAdded += OnHealthAdded;
            healthChangeNotificator.HealthRemoved += OnHealthRemoved;
        }

        private void OnHealthAdded(int heartsAmount)
        {
            View.AddHeart(heartsAmount);
        }

        private void OnHealthRemoved(int heartsAmount)
        {
            View.RemoveHeart(heartsAmount);
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            healthChangeNotificator.HealthAdded -= OnHealthAdded;
            healthChangeNotificator.HealthRemoved -= OnHealthRemoved;

            disposed = false;
        }
    }
}
