using Player.Systems.Interfaces;
using UnityEngine;

public sealed class Obstacle : MonoBehaviour
{
    [SerializeField]
    private int damage;

    [SerializeField]
    private float pushForce;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IHealthSystemProvider healthSystem))
        {
            healthSystem.HealthSystem.TakeDamage(damage);
        }

        if (other.TryGetComponent(out Rigidbody rigidbody))
        {
            rigidbody.AddExplosionForce(pushForce, transform.position, pushForce);
        }
    }

}
