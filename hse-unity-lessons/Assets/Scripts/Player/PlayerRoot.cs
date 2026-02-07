using Controllers;
using Player.Systems;
using Player.Systems.Interfaces;
using UnityEngine;

namespace Player
{
    public sealed class PlayerRoot : MonoBehaviour, IHealthSystemProvider
    {
        private const float SpaceBetweenSystems = 5.0f;

        private const float GroundMovementScale = 1.0f;
        private const float FlyMovementScale = 0.5f;

        [Header("Components")]
        [SerializeField]
        private Rigidbody rigidbody;

        [Header("Systems")]
        [Header("Movement")]
        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private PlayerInputSystem playerInputSystem;

        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private MoveSystem moveSystem;

        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private JumpSystem jumpSystem;

        [Header("Health")]
        [SerializeField]
        [Space(SpaceBetweenSystems)]
        private HealthView healthView;

        [field: SerializeField]
        public HealthSystem HealthSystem { get; private set; }

        private HealthController healthController;

        private void Awake()
        {
            moveSystem.Initialize(rigidbody);
            jumpSystem.Initialize(rigidbody);

            healthController = new HealthController(HealthSystem.MaxHealth, HealthSystem, healthView);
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
            healthController.Dispose();
        }
    }
}
