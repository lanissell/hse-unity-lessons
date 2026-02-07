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
            View.PlayButtonClicked.AddListener(OnPlayButtonClicked);
            View.ExitButtonClicked.AddListener(OnExitButtonClicked);

            View.Show();

            Messenger.Instance.Subscribe<GameCompleteMessage>(OnGameComplete);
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

        private void OnGameComplete()
        {
            View.Show();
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

            Messenger.Instance.Unsubscribe<GameCompleteMessage>(OnGameComplete);
        }
    }
}
