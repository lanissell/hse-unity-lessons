using Player.Systems.Interfaces;
using UnityEngine;

public sealed class Obstacle : MonoBehaviour
{
    [SerializeField]
    private int damage;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out IHealthSystemProvider healthSystem))
        {
            return;
        }

        healthSystem.HealthSystem.TakeDamage(damage);
    }
}
