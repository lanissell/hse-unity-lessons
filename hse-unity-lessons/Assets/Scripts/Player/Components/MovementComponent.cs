using Player.Systems;
using UnityEngine;

namespace Player.Components
{
    [RequireComponent(typeof(InputComponent))]
    public sealed class MovementComponent : MonoBehaviour
    {
        private const float SpaceBetweenSystems = 5.0f;

        private const float GroundMovementScale = 1.0f;
        private const float FlyMovementScale = 0.75f;

        [SerializeField]
        private Rigidbody rigidbody;

        public Rigidbody Rigidbody => rigidbody;

        [SerializeField]
        private InputComponent inputComponent;

        [Header("Systems")]
        [Header("Movement")]
        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private MoveSystem moveSystem = new MoveSystem();

        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private JumpSystem jumpSystem = new JumpSystem();

        private void Awake()
        {
            moveSystem.Initialize(rigidbody);
            jumpSystem.Initialize(rigidbody);
        }

        private void Update()
        {
            Jump();
        }

        private void FixedUpdate()
        {
            Move();
        }

        private void Jump()
        {
            if (inputComponent.NeedJumpInThisFrame)
            {
                jumpSystem.Jump();
            }

            jumpSystem.CheckGround();
        }

        private void Move()
        {
            var axisScale = jumpSystem.IsGrounded ? GroundMovementScale : FlyMovementScale;
            moveSystem.Move(inputComponent.MoveAxis * axisScale, Time.fixedDeltaTime);
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawRay(transform.position, -transform.up * 0.51f);
        }
    }
}
