namespace Player.Systems.Interfaces
{
    public interface IMoneySystem
    {
        void AddMoney(int amount);

        bool TryTakeMoney(int amount);
    }
}
