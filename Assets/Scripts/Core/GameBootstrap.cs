using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public static class GameBootstrap
{
    static bool registered;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void RegisterSceneLoadedHook()
    {
        if (registered)
        {
            return;
        }

        registered = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void CreateGame()
    {
        TryCreateGame(SceneManager.GetActiveScene());
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryCreateGame(scene);
    }

    static void TryCreateGame(Scene scene)
    {
        if (scene.name == "StartScene" || scene.name == "Story")
        {
            return;
        }

        if (Object.FindFirstObjectByType<GameManager>() != null)
        {
            return;
        }

        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        var root = new GameObject("BillionaireMvpGame");
        Debug.Log($"GameBootstrap created GameManager in scene: {scene.name}");
        root.AddComponent<GameManager>();
    }
}
