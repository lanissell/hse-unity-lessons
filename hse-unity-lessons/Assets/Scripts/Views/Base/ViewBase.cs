using UnityEngine;

namespace Views.Base
{
    public class ViewBase : MonoBehaviour
    {
        [Header("Canvas")]
        [SerializeField]
        private GameObject root;

        public void Show()
        {
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }
    }
}
