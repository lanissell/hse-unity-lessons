using System;
using UnityEngine;

namespace Player.Systems
{
    [Serializable]
    public class RotateSystem
    {
        [SerializeField]
        private LayerMask groundLayerMask;

        [SerializeField]
        private float lerpSpeed;

        public void RotateToMousePosition(Transform playerTransform, Vector2 mouseScreenPosition, Camera mainCamera)
        {
            var ray = mainCamera.ScreenPointToRay(mouseScreenPosition);

            if (Physics.Raycast(ray, out var hit, float.MaxValue, groundLayerMask))
            {
                var direction = hit.point - playerTransform.position;
                direction.y = 0;

                var targetRotation = Quaternion.LookRotation(direction);
                playerTransform.rotation = Quaternion.Lerp(playerTransform.rotation, targetRotation, Time.deltaTime * lerpSpeed);
            }
        }
    }
}
