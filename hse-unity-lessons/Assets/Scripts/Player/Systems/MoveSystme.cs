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

        private float currentSpeed;

        private Rigidbody rigidbody;

        public void Initialize(Rigidbody rigidbody)
        {
            this.rigidbody = rigidbody;
        }

        public void Move(Vector2 moveAxis, float deltaTime)
        {
            if (rigidbody.isKinematic)
            {
                return;
            }

            var currentVelocity = rigidbody.linearVelocity;

            var newVelocity = new Vector3(moveAxis.x, 0.0f, moveAxis.y) * maxSpeed;
            newVelocity.y = currentVelocity.y;

            rigidbody.linearVelocity = Vector3.Lerp(rigidbody.linearVelocity, newVelocity, acceleration * deltaTime);
        }
    }
}
