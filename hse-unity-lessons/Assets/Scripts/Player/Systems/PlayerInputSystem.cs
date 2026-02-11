using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Systems
{
    [Serializable]
    public sealed class PlayerInputSystem
    {
        private const float SpaceBetweenActions = 10.0f;

        [SerializeField]
        [Space(SpaceBetweenActions)]
        private InputAction mousePositionAction;

        public Vector2 MouseScreenPosition { get; private set; }

        [SerializeField]
        [Space(SpaceBetweenActions)]
        private InputAction moveAction;

        public Vector2 MoveAxis { get; private set; }

        [SerializeField]
        [Space(SpaceBetweenActions)]
        private InputAction jumpAction;

        public bool JumpPressed => jumpAction.WasPressedThisFrame();

        public void Enable()
        {
            moveAction.Enable();
            jumpAction.Enable();
            mousePositionAction.Enable();
        }

        public void ReadInput()
        {
            MoveAxis = moveAction.ReadValue<Vector2>();
            MouseScreenPosition = mousePositionAction.ReadValue<Vector2>();
        }

        public void Disable()
        {
            moveAction.Disable();
            jumpAction.Disable();
            mousePositionAction.Disable();
        }
    }
}
