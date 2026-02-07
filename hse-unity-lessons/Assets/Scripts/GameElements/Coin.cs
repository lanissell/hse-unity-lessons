using Player.Systems.Interfaces;
using UnityEngine;

namespace GameElements
{
    public sealed class Coin : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out IMoneySystemProvider moneySystemProvider))
            {
                return;
            }

            gameObject.SetActive(false);
            moneySystemProvider.MoneySystem.AddMoney(1);
        }
    }
}
