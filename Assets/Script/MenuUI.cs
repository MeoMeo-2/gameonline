using Fusion;
using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public NetworkRunner runnerPrefab;
    public GameManager gameManager;

    void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
    }

    public async void StartHost()
    {
        var runner = Instantiate(runnerPrefab);
        runner.ProvideInput = true;

        if (gameManager != null)
            runner.AddCallbacks(gameManager);

        await runner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.Host,
            SessionName = "Room1",
            Scene = SceneRef.FromIndex(1), // scene Map của bạn
            SceneManager = runner.gameObject.AddComponent<NetworkSceneManagerDefault>()
        });
    }

    public async void StartClient()
    {
        var runner = Instantiate(runnerPrefab);
        runner.ProvideInput = true;

        if (gameManager != null)
            runner.AddCallbacks(gameManager);

        await runner.StartGame(new StartGameArgs()
        {
            GameMode = GameMode.Client,
            SessionName = "Room1",
            SceneManager = runner.gameObject.AddComponent<NetworkSceneManagerDefault>()
        });
    }
}
