using System.Globalization;
using UnityEngine;

// The host opens the menu alone, hosts from it and keeps it open while the joiner arrives (B450; -net-test-menu-host, the host's): its world held while it is alone, let go once it hosts, so the friend never arrives in a stopped world; it logs the hold, the session's count and the world's clock every few seconds, then shuts the menu.
public class NetMenuHostTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-menu-host", go => go.AddComponent<NetMenuHostTest>());
    }

    const float LogEvery = 3f, ShutAfter = 80f;

    PauseMenu menu;
    bool opened, shut;
    float nextLog;

    void Awake() => Open();

    void Open()
    {
        menu = FindAnyObjectByType<PauseMenu>();
        if (menu == null) return;
        menu.Show(true);
        opened = true;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MENUHOST the host opens the menu {0}: the world held {1}", PauseMenu.Alone ? "alone" : "in a session", GameClock.Held));
    }

    void Update()
    {
        using var cost = Cost.Of("NetMenuHostTest.Update");
        if (!opened) { Open(); return; }
        if (shut || GameClock.RealSeconds < nextLog) return;
        nextLog = GameClock.RealSeconds + LogEvery;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MENUHOST real={0:0.0} the menu {1}, the world held {2}, {3} in the session, the clock {4:0.00}", GameClock.RealSeconds, PauseMenu.Open ? "open" : "shut", GameClock.Held, Peers.Net.Count, GameClock.Now));
        if (GameClock.RealSeconds < ShutAfter) return;
        shut = true;
        menu.Show(false);
        Debug.Log("NET MENUHOST the host shuts the menu");
    }
}
