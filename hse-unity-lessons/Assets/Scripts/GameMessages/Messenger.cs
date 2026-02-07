using GameMessages.Base;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameMessages
{
    public sealed class Messenger : IDisposable
    {
        private readonly Dictionary<Type, HashSet<Action>> messageHandles = new();

        private bool disposed;

        private static Messenger instance;

        public static Messenger Instance => instance ??= new Messenger();

        public void Subscribe<T>(Action handler) where T : IMessage
        {
            if (disposed)
            {
                return;
            }

            var messageType = typeof(T);

            if (!messageHandles.ContainsKey(messageType))
            {
                messageHandles[messageType] = new HashSet<Action>();
            }

            messageHandles[messageType].Add(handler);
        }

        public void Unsubscribe<T>(Action handler) where T : IMessage
        {
            if (disposed)
            {
                return;
            }

            var messageType = typeof(T);

            if (!messageHandles.TryGetValue(messageType, out HashSet<Action> handle))
            {
                return;
            }

            handle.Remove(handler);

            if (messageHandles[messageType].Count == 0)
            {
                messageHandles.Remove(messageType);
            }
        }

        public void Send(IMessage message)
        {
            if (disposed)
            {
                return;
            }

            var messageType = message.GetType();

            if (!messageHandles.TryGetValue(messageType, out HashSet<Action> handlers))
            {
                Debug.LogWarning($"Message of type {messageType.Name} sent but no handlers found.");
                return;
            }

            Debug.Log($"Message of type {messageType.Name} sent with {handlers.Count} handlers.");

            foreach (var handler in handlers)
            {
                handler?.Invoke();
            }
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            messageHandles.Clear();
        }
    }
}
