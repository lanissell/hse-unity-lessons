using GameMessages;
using GameMessages.Messages;
using Player;
using System;
using UnityEngine;

public class Finish : MonoBehaviour
{
    [SerializeField]
    private int keysToPass;

    private int keysCount;

    private void OnEnable()
    {
        Messenger.Instance.Subscribe<KeyMessage>(OnKeyTook);
    }

    private void OnDisable()
    {
        Messenger.Instance.Unsubscribe<KeyMessage>(OnKeyTook);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerRoot _) && keysCount >= keysToPass)
        {
            Messenger.Instance.Send(new FinishMessage());
            Debug.Log("Finish Message");
        }
    }

    private void OnKeyTook()
    {
        keysCount++;
    }
}
