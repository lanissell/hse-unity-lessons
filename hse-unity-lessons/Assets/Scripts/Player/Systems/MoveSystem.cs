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
        private Transform transform;

        public void Initialize(Rigidbody rigidbody)
        {
            this.rigidbody = rigidbody;
            this.transform = rigidbody.transform;
        }

        public void Move(Vector3 moveDirection, float deltaTime)
        {
            if (rigidbody.isKinematic)
            {
                return;
            }

            var currentVelocity = rigidbody.linearVelocity;
            var newVelocity = moveDirection * maxSpeed;
            newVelocity.y = currentVelocity.y;

            rigidbody.linearVelocity = Vector3.Lerp(rigidbody.linearVelocity, newVelocity, acceleration * deltaTime);
        }
    }
}
