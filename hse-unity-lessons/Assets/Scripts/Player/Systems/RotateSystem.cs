using System;
using UnityEngine;

namespace Player.Systems
{
    [Serializable]
    public class RotateSystem
    {
        [SerializeField]
        private float lerpSpeed;

        public void RotateToMousePosition(Transform playerTransform, Vector3 moveDirection)
        {
            if (moveDirection == Vector3.zero)
            {
                return;
            }

            var targetRotation = Quaternion.LookRotation(moveDirection);
            playerTransform.rotation = Quaternion.Lerp(playerTransform.rotation, targetRotation, lerpSpeed * Time.deltaTime);
        }
    }
}
