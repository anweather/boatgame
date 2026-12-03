// The game started in a module's own small scene (R06, D22): with "-scene <name>" on the command line (SeaSky, Island: ModuleScenes) the first scene's things are put out before they wake and the named scene is loaded in its place; without it the game starts as ever. It says in the log which scene it started in and what is in it.
using UnityEngine;
using UnityEngine.SceneManagement;

public static class StartScene
{
    public static string Asked(string[] args)
    {
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-scene") return args[i + 1];
        return null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Pick()
    {
        string name = Asked(System.Environment.GetCommandLineArgs());
        if (string.IsNullOrEmpty(name)) return;
        var first = SceneManager.GetActiveScene();
        if (first.name == name) return;
        if (!Application.CanStreamedLevelBeLoaded(name))
        {
            Debug.LogError($"START SCENE no scene named {name} in the build");
            return;
        }
        foreach (var root in first.GetRootGameObjects()) root.SetActive(false);
        wanted = name;
        SceneManager.sceneLoaded += Said;
        Debug.Log($"START SCENE {name} in place of {first.name} ({first.rootCount} things put out)");
        SceneManager.LoadScene(name, LoadSceneMode.Single);
    }

    static string wanted;

    static void Said(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != wanted) return;
        SceneManager.sceneLoaded -= Said;
        var names = new System.Collections.Generic.List<string>();
        foreach (var root in scene.GetRootGameObjects()) names.Add(root.name);
        Debug.Log($"START SCENE {scene.name}: {string.Join(", ", names)}");
    }
}
