using System.Globalization;
using UnityEngine;

// A quit by the menu's Quit in a build (T95; -quit-by-menu <seconds>, it adds itself): that many seconds after the start, alone, as a host or as a guest, the game quits as a player quitting from the pause menu does (PauseMenu.QuitNow: a save first, alone or the host), so a tool can count the exits that crashed.
public class QuitByMenuTest : MonoBehaviour
{
    float after;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-quit-by-menu");
        if (i < 0) return;
        var go = new GameObject("Quit by the menu");
        DontDestroyOnLoad(go);
        var t = go.AddComponent<QuitByMenuTest>();
        t.after = i + 1 < args.Length && float.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out var s) ? s : 30f;
    }

    void Update()
    {
        using var cost = Cost.Of("QuitByMenuTest.Update");
        if (GameClock.Time < after) return;
        enabled = false;
        var net = NetSession.Instance;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "QUIT BY MENU at {0:0.0} s, {1}", GameClock.Time, net != null && net.Together ? (Unity.Netcode.NetworkManager.Singleton.IsServer ? "the host, " + Unity.Netcode.NetworkManager.Singleton.ConnectedClientsIds.Count + " in the session" : "a guest") : "alone"));
        var menu = FindAnyObjectByType<PauseMenu>();
        if (menu != null) menu.QuitNow();
        else Application.Quit();
    }
}
