using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A player over the side (net.mjs overboard, -net-test-overboard): 9 s in, the joiner leaps off its boat and hangs on the side for 2.5 s, then lets go.
public class NetOverboardTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-overboard", go => go.AddComponent<NetOverboardTest>());
    }

    bool on = true;
    float testAt;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetOverboardTest.Update");
        if (Net == null) return;
        if (on && Net.IsConnectedClient && GameClock.Time > 9f && Sailor.Mine != null)
        {
            if (testAt == 0f) { testAt = GameClock.Time; Sailor.Mine.TestLeap(false); }
            else if (GameClock.Time - testAt > 2.5f) { on = false; Sailor.Mine.TestHang(false); }
        }
    }
}
