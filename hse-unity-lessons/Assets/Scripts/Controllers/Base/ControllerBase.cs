using Views.Base;

namespace Controllers.Base
{
    public class ControllerBase<T> where T : ViewBase
    {
        protected T View { get; }

        protected ControllerBase(T view)
        {
            View = view;
        }
    }
}
