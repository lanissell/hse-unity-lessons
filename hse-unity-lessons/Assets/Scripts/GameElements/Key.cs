using GameMessages;
using GameMessages.Messages;
using Player;
using UnityEngine;

public class Key : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerRoot _))
        {
            return;
        }

        Messenger.Instance.Send(new KeyMessage());
        gameObject.SetActive(false);
    }
}
