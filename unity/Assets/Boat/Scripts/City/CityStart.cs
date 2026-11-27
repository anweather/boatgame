using UnityEngine;
using UnityEngine.SceneManagement;

// Into the city's own scene and back (C38): a game started with -city goes to it once the first scene is loaded; the Debug page's row goes there alone (Go) and back to the world's scene (Back), a new start.
public static class CityStart
{
    public const string Flag = "-city";

    public static bool In => SceneManager.GetActiveScene().name == CityScene.SceneName;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Flag) < 0 || In) return;
        Go();
    }

    public static void Go()
    {
        Debug.Log("CITY to the city's own scene");
        SceneManager.LoadScene(CityScene.SceneName);
    }

    public static void Back()
    {
        Debug.Log("CITY back to the world");
        SceneManager.LoadScene(0);
    }
}
