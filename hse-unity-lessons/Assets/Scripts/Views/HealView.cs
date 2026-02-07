using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Views.Base;

namespace Views
{
    public sealed class HealView : ViewBase
    {
        [SerializeField]
        private Button btn_Heal;

        public UnityEvent BtnHealClicked => btn_Heal.onClick;
    }
}
