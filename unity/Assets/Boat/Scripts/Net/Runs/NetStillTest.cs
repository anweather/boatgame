using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A player standing still (-net-test-still, with other runs): this player looks nowhere in particular, its view not moved by the test after.
public class NetStillTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-still", go => go.AddComponent<NetStillTest>());
    }

    bool on = true;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetStillTest.Update");
        if (Net == null) return;
        if (on && Sailor.Mine != null)
        {
            on = false;
            Sailor.Mine.TestLook(() => null);
        }
    }
}
