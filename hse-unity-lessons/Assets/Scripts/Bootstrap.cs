using Controllers;
using GameMessages;
using System;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class Bootstrap : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private MainMenuView mainMenuView;

    private Messenger messenger;

    private MainMenuController mainMenuController;

    private void Awake()
    {
        messenger = new Messenger();

        InitializeUI();
    }

    private void InitializeUI()
    {
        mainMenuController = new MainMenuController(mainMenuView, messenger);
    }

    private void OnDestroy()
    {
        messenger.Dispose();
        mainMenuController.Dispose();
    }
}
