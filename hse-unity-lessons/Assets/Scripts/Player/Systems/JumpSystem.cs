using System;
using UnityEngine;

namespace Player.Systems
{
    [Serializable]
    public sealed class JumpSystem
    {
        [Header("Forces")]
        [SerializeField]
        private float jumpForce;

        [Header("Ground Check")]
        [SerializeField]
        private float groundCheckDistance;

        [SerializeField]
        private LayerMask groundMask;

        private Rigidbody rigidbody;

        public bool IsGrounded { get; private set; }

        public void Initialize(Rigidbody rigidbody)
        {
            this.rigidbody = rigidbody;
        }

        public void Jump()
        {
            if (!IsGrounded)
            {
                return;
            }

            IsGrounded = false;

            var zeroYVelocity = rigidbody.linearVelocity;
            zeroYVelocity.y = 0.0f;
            rigidbody.linearVelocity = zeroYVelocity;

            var jumpDirection = Vector3.up;
            rigidbody.AddForce(jumpDirection * jumpForce, ForceMode.Impulse);
        }

        public void CheckGround()
        {
            IsGrounded = Physics.Raycast(rigidbody.position, Vector3.down, groundCheckDistance, groundMask);
        }
    }
}
