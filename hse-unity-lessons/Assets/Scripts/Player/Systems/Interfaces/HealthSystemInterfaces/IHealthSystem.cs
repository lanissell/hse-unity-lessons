namespace Player.Systems.Interfaces
{
    public interface IHealthSystem
    {
        int MaxHealth { get; }

        int CurrentHealth { get; }

        void TakeDamage(int damage);

        void Heal(int heartsAmount);
    }
}
