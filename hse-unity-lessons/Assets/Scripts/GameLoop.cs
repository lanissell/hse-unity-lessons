using GameMessages;
using GameMessages.Messages;
using Player;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLoop
{
    private readonly string[] Levels =
    {
        "Level_1",
        "Level_2"
    };

    private readonly PlayerRoot player;

    private bool levelFinished;
    private bool gameStarted;
    private bool gameOver;

    public GameLoop(PlayerRoot player)
    {
        this.player = player;
    }

    public IEnumerator StartGameLoop()
    {
        var messenger = Messenger.Instance;
        var inputComponent = player.InputComponent;
        var playerRigidbody = player.MovementComponent.Rigidbody;

        try
        {
            messenger.Subscribe<FinishMessage>(OnLevelFinished);
            messenger.Subscribe<StartGameMessage>(OnGameStarted);
            messenger.Subscribe<GameOverMessage>(OnGameOver);

            inputComponent.enabled = false;
            playerRigidbody.isKinematic = true;

            while (true)
            {
                yield return new WaitUntil(() => gameStarted);

                foreach (var level in Levels)
                {
                    levelFinished = false;
                    gameOver = false;

                    yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);

                    player.transform.position = Vector3.zero;
                    inputComponent.enabled = true;
                    playerRigidbody.isKinematic = false;

                    yield return new WaitUntil(() => levelFinished || gameOver);

                    inputComponent.enabled = false;
                    playerRigidbody.isKinematic = true;
                    yield return SceneManager.UnloadSceneAsync(level);

                    if (gameOver)
                    {
                        break;
                    }
                }

                messenger.Send(new GameCompleteMessage());

                gameStarted = false;
            }
        }
        finally
        {
            messenger.Unsubscribe<FinishMessage>(OnLevelFinished);
            messenger.Unsubscribe<StartGameMessage>(OnGameStarted);
            messenger.Unsubscribe<GameOverMessage>(OnGameOver);
        }
    }

    private void OnGameStarted()
    {
        gameStarted = true;
    }

    private void OnLevelFinished()
    {
        levelFinished = true;
    }

    private void OnGameOver()
    {
        gameOver = true;
    }
}