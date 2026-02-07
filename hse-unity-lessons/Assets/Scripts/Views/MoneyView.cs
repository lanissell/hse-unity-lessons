using TMPro;
using UnityEngine;
using Views.Base;

namespace Views
{
    public sealed class MoneyView : ViewBase
    {
        [SerializeField]
        private TMP_Text txt_MoneyAmount;

        public void SetMoneyAmount(int amount)
        {
            txt_MoneyAmount.text = amount.ToString();
        }
    }
}
