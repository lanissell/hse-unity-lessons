using Controllers;
using Player.Systems;
using Player.Systems.Interfaces;
using UnityEngine;
using Views;

namespace Player.Components
{
    public sealed class MoneyComponent : MonoBehaviour, IMoneySystemProvider
    {
        [SerializeField]
        private MoneyView moneyView;

        private readonly MoneySystem moneySystem = new MoneySystem();

        public IMoneySystem MoneySystem => moneySystem;

        private MoneyUIController moneyUIController;

        private void Awake()
        {
            moneyUIController = new MoneyUIController(moneyView, moneySystem);
        }

        private void OnDestroy()
        {
            moneyUIController.Dispose();
        }
    }
}
