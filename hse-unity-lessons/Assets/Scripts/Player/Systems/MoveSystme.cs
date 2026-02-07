using System;
using UnityEngine;

namespace Player.Systems
{
    [Serializable]
    public sealed class MoveSystem
    {
        [SerializeField]
        [Min(0.0f)]
        private float acceleration;

        [SerializeField]
        [Min(0.0f)]
        private float maxSpeed;

        private Rigidbody rigidbody;

        public void Initialize(Rigidbody rigidbody)
        {
            this.rigidbody = rigidbody;
        }

        public void Move(Vector2 moveAxis, float deltaTime)
        {
            var moveDirection = new Vector3(moveAxis.x, 0f, moveAxis.y);

            var currentVelocity = rigidbody.linearVelocity;
            var currentHorizontalVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);

            var velocityDelta = moveDirection * maxSpeed - currentHorizontalVelocity;

            float maxDeltaSpeed = acceleration * deltaTime;

            if (velocityDelta.magnitude > maxDeltaSpeed)
            {
                velocityDelta = velocityDelta.normalized * maxDeltaSpeed;
            }

            rigidbody.AddForce(velocityDelta / deltaTime, ForceMode.Acceleration);
        }
    }
}
