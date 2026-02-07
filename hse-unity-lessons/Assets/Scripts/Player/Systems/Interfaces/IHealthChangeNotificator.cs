using System;

namespace Player.Systems.Interfaces
{
    public interface IHealthChangeNotificator
    {
        event Action<int> HealthAdded;

        event Action<int> HealthRemoved;
    }
}
