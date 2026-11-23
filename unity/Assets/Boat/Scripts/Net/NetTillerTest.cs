// A two-player test (-net-test-tiller, net.mjs's plain run; R03 moved it out of NetSession): once joined, this machine's player takes the tiller and puts it hard over.
using Unity.Netcode;
using UnityEngine;

public class NetTillerTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetTillerTest>("-net-test-tiller");

    void Update()
    {
        using var cost = Cost.Of("NetTillerTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsConnectedClient || GameClock.Time <= 8f || Sailor.Mine == null) return;
        Sailor.Mine.TestTake(Grip.Tiller, new Vector2(1f, 0f));
        enabled = false;
    }
}
