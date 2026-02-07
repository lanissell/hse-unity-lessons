namespace Player.Systems.Interfaces
{
    public interface IHealthSystem
    {
        void TakeDamage(int damage);

        void Heal(int heartsAmount);
    }
}
