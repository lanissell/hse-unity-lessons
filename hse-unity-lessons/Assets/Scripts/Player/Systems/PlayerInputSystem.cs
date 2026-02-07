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
        }

        public void ReadInput(float deltaTime)
        {
            MoveAxis = Vector2.Lerp(moveAction.ReadValue<Vector2>().normalized, MoveAxis, deltaTime);
        }

        public void Disable()
        {
            moveAction.Disable();
            jumpAction.Disable();
        }
    }
}
