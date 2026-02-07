using System;

namespace Player.Systems.Interfaces
{
    public interface IMoneyChangeNotificator
    {
        event Action<int> MoneyChanged;
    }
}
