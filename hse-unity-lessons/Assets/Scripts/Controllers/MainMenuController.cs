using Controllers.Base;
using GameMessages;
using GameMessages.Messages;
using System;
using UnityEngine;

namespace Controllers
{
    public sealed class MainMenuController : ControllerBase<MainMenuView>, IDisposable
    {
        private bool disposed;

        public MainMenuController(MainMenuView mainMenuView) : base(mainMenuView)
        {
            Initialize();
        }

        private void Initialize()
        {
            View.PlayButtonClicked.AddListener(OnPlayButtonClicked);
            View.ExitButtonClicked.AddListener(OnExitButtonClicked);
        }

        private void OnPlayButtonClicked()
        {
            Messenger.Instance.Send(new StartGameMessage());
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
