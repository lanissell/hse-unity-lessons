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

        [field: SerializeField]
        public MoneySystem MoneySystem { get; private set; }

        private MoneyUIController moneyUIController;

        private void Awake()
        {
            moneyUIController = new MoneyUIController(moneyView, MoneySystem);
        }

        private void OnDestroy()
        {
            moneyUIController.Dispose();
        }
    }
}
