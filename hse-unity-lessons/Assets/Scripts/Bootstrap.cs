using Controllers;
using GameMessages;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class Bootstrap : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private MainMenuView mainMenuView;

    private MainMenuController mainMenuController;

    private void Awake()
    {
        InitializeUI();
    }

    private void InitializeUI()
    {
        mainMenuController = new MainMenuController(mainMenuView);
    }

    private void OnDestroy()
    {
        Messenger.Instance.Dispose();
        mainMenuController.Dispose();
    }
}
