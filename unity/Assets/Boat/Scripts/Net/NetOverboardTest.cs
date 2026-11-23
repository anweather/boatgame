// A two-player test (-net-test-overboard, net.mjs pull; R03 moved it out of NetSession): once joined, this machine's player goes over the side and takes hold of the boat's side with one hand, for the other machine to pull aboard (NetPullTest).
using Unity.Netcode;
using UnityEngine;

public class NetOverboardTest : MonoBehaviour
{
    float testAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetOverboardTest>("-net-test-overboard");

    void Update()
    {
        using var cost = Cost.Of("NetOverboardTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsConnectedClient || GameClock.Time <= 9f || Sailor.Mine == null) return;
        if (testAt == 0f) { testAt = GameClock.Time; Sailor.Mine.TestLeap(false); }
        else if (GameClock.Time - testAt > 2.5f) { enabled = false; Sailor.Mine.TestHang(false); }
    }
}
