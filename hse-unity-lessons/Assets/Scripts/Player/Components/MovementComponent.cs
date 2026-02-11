using Player.Systems;
using Player.Systems.Animation;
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

        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private MovementAnimationSystem movementAnimationSystem = new MovementAnimationSystem();

        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private RotateSystem rotateSystem = new RotateSystem();

        private void Awake()
        {
            moveSystem.Initialize(rigidbody);
            jumpSystem.Initialize(rigidbody);
        }

        private void Update()
        {
            Jump();
            Rotate();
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
                movementAnimationSystem.AnimateJump();
            }

            jumpSystem.CheckGround();
            movementAnimationSystem.SetIsGrounded(jumpSystem.IsGrounded);
        }

        private void Move()
        {
            float deltaTime = Time.fixedDeltaTime;

            var axisScale = jumpSystem.IsGrounded ? GroundMovementScale : FlyMovementScale;
            var moveAxis = inputComponent.MoveAxis * axisScale;

            var moveDirection = new Vector3(moveAxis.x, 0.0f, moveAxis.y);
            moveSystem.Move(moveDirection.normalized, deltaTime);

            var animationDirection = transform.GetChild(0).InverseTransformDirection(moveDirection);
            movementAnimationSystem.AnimateMovement(animationDirection, deltaTime);
        }

        private void Rotate()
        {
            var playerTransform = rigidbody.transform;
            var mousePosition = inputComponent.MousePosition;
            var camera = Camera.main;

            rotateSystem.RotateToMousePosition(playerTransform, mousePosition, camera);
        }
    }
}
