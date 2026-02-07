using Player.Systems;
using UnityEngine;

namespace Player
{
    public sealed class PlayerRoot : MonoBehaviour
    {
        private const float SpaceBetweenSystems = 15.0f;

        private const float GroundMovementScale = 1.0f;
        private const float FlyMovementScale = 0.35f;

        [Header("Components")]
        [SerializeField]
        private Rigidbody rigidbody;

        [Header("Systems")]
        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private PlayerInputSystem playerInputSystem;

        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private MoveSystem moveSystem;

        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private JumpSystem jumpSystem;

        private void Awake()
        {
            moveSystem.Initialize(rigidbody);
            jumpSystem.Initialize(rigidbody);
        }

        private void OnEnable()
        {
            playerInputSystem.Enable();
        }

        private void Update()
        {
            playerInputSystem.ReadInput(Time.deltaTime);

            if (playerInputSystem.JumpPressed)
            {
                jumpSystem.Jump();
            }
        }

        private void FixedUpdate()
        {
            jumpSystem.CheckGround();

            var axisScale = jumpSystem.IsGrounded ? GroundMovementScale : FlyMovementScale;
            moveSystem.Move(playerInputSystem.MoveAxis * axisScale, Time.fixedDeltaTime);
        }

        private void OnDisable()
        {
            playerInputSystem.Disable();
        }
    }
}
