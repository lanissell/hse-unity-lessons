using UnityEngine;

namespace Views.Base
{
    public class ViewBase : MonoBehaviour
    {
        [Header("Canvas")]
        [SerializeField]
        private Canvas cnv_Canvas;

        public void Show()
        {
            cnv_Canvas.enabled = true;
        }

        public void Hide()
        {
            cnv_Canvas.enabled = false;
        }
    }
}
