using System;
using UnityEngine;

namespace Player.Systems.Animation
{
    [Serializable]
    public sealed class MovementAnimationSystem
    {
        private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
        private static readonly int Jump = Animator.StringToHash("Jump");
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");

        [SerializeField]
        private Animator animator;

        [SerializeField]
        private float lerpSpeed;

        private float currentSpeed;

        public void AnimateMovement(float moveSpeed, float deltaTime)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, moveSpeed, lerpSpeed * deltaTime);

            animator?.SetFloat(MoveSpeed, currentSpeed);
        }

        public void SetIsGrounded(bool isGrounded)
        {
            animator?.SetBool(IsGrounded, isGrounded);
        }

        public void AnimateJump()
        {
            animator?.SetTrigger(Jump);
        }
    }
}
