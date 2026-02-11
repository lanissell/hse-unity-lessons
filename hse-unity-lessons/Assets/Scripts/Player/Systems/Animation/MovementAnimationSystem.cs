using System;
using UnityEngine;

namespace Player.Systems.Animation
{
    [Serializable]
    public sealed class MovementAnimationSystem
    {
        private static readonly int MoveX = Animator.StringToHash("MoveX");
        private static readonly int MoveY = Animator.StringToHash("MoveY");
        private static readonly int Jump = Animator.StringToHash("Jump");
        private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");

        [SerializeField]
        private Animator animator;

        [SerializeField]
        private float lerpSpeed;

        private Vector3 currentDirection;

        public void AnimateMovement(Vector3 movementDirection, float deltaTime)
        {
            currentDirection = Vector3.Lerp(currentDirection, movementDirection, deltaTime * lerpSpeed);

            animator?.SetFloat(MoveX, currentDirection.x);
            animator?.SetFloat(MoveY, currentDirection.z);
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
