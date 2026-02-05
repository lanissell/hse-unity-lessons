using Controllers.Base;
using GameMessages;
using GameMessages.Messages;
using System;
using UnityEngine;

namespace Controllers
{
    public sealed class MainMenuController : ControllerBase<MainMenuView>, IDisposable
    {
        private readonly Messenger messenger;

        private bool disposed;

        public MainMenuController(MainMenuView mainMenuView, Messenger messenger) : base(mainMenuView)
        {
            this.messenger = messenger;

            Initialize();
        }

        private void Initialize()
        {
            View.PlayButtonClicked.AddListener(OnPlayButtonClicked);
            View.ExitButtonClicked.AddListener(OnExitButtonClicked);
        }

        private void OnPlayButtonClicked()
        {
            messenger.Send(new StartGameMessage());
            View.Hide();
        }

        private void OnExitButtonClicked()
        {
            Application.Quit();
        }

        public void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;

            View.PlayButtonClicked.RemoveListener(OnPlayButtonClicked);
            View.ExitButtonClicked.RemoveListener(OnExitButtonClicked);
        }
    }
}
