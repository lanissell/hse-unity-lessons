using Controllers;
using GameMessages;
using Player;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class Bootstrap : MonoBehaviour
{
    [SerializeField]
    private PlayerRoot player;

    [SerializeField]
    private Camera mainCamera;

    [Header("UI")]
    [SerializeField]
    private MainMenuView mainMenuView;

    private MainMenuController mainMenuController;

    private Coroutine gameLoopCoroutine;

    private void Awake()
    {
        mainMenuController = new MainMenuController(mainMenuView);

        var gameLoop = new GameLoop(player);
        gameLoopCoroutine = StartCoroutine(gameLoop.StartGameLoop());
    }

    private void OnDestroy()
    {
        Messenger.Instance.Dispose();
        mainMenuController.Dispose();

        StopCoroutine(gameLoopCoroutine);
    }
}
