using Player;
using System;
using UnityEngine;

public sealed class Key : MonoBehaviour
{
    public event Action KeyTook;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerRoot _))
        {
            return;
        }

        KeyTook?.Invoke();
        gameObject.SetActive(false);
    }
}
