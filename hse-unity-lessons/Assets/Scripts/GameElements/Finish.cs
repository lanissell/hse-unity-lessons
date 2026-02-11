using GameMessages;
using GameMessages.Messages;
using UnityEngine;

public sealed class Finish : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Messenger.Instance.Send(new FinishMessage());
    }
}
