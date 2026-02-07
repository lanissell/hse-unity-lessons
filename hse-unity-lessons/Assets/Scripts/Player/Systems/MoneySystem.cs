using Player.Systems.Interfaces;
using System;

namespace Player.Systems
{
    [Serializable]
    public sealed class MoneySystem : IMoneySystem, IMoneyChangeNotificator
    {
        public event Action<int> MoneyChanged;

        private int money;

        private int Money
        {
            get => money;

            set
            {
                money = Math.Max(value, 0);
                MoneyChanged?.Invoke(money);
            }
        }

        public void AddMoney(int amount)
        {
            Money += amount;
        }

        public bool TryTakeMoney(int amount)
        {
            if (Money < amount)
            {
                return false;
            }

            Money -= amount;
            return true;
        }
    }
}
