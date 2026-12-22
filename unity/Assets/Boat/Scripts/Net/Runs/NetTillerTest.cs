using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// The joiner taking the tiller (net.mjs, the plain run, -net-test-tiller): 8 s in, the joiner takes the raft's tiller and puts it hard over.
public class NetTillerTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-tiller", go => go.AddComponent<NetTillerTest>());
    }

    bool on = true;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetTillerTest.Update");
        if (Net == null) return;
        if (on && Net.IsConnectedClient && GameClock.Time > 8f && Sailor.Mine != null)
        {
            on = false;
            Sailor.Mine.TestTake(Grip.Tiller, new Vector2(1f, 0f));
        }
    }
}
