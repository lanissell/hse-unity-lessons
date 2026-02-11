using Player.Systems;
using UnityEngine;

namespace Player.Components
{
    public sealed class InputComponent : MonoBehaviour
    {
        [SerializeField]
        private PlayerInputSystem playerInputSystem;

        public Vector2 MousePosition => playerInputSystem.MouseScreenPosition;

        public Vector2 MoveAxis => playerInputSystem.MoveAxis;

        public bool NeedJumpInThisFrame => playerInputSystem.JumpPressed;

        private void OnEnable()
        {
            playerInputSystem.Enable();
        }

        private void Update()
        {
            playerInputSystem.ReadInput();
        }

        private void OnDisable()
        {
            playerInputSystem.Disable();
        }
    }
}
