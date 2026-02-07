using Player.Components;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(InputComponent), typeof(MovementComponent))]
    public sealed class PlayerRoot : MonoBehaviour
    {
        [field: SerializeField]
        public InputComponent InputComponent { get; private set; }

        [field: SerializeField]
        public MovementComponent MovementComponent { get; private set; }
    }
}
