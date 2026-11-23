// A two-player test (-net-test-edge, net.mjs edge, B27; R03 moved it out of NetSession): once joined and aboard, this machine's player stands at its boat's starboard edge with open hands (the host's boat should heel to it).
using Unity.Netcode;
using UnityEngine;

public class NetEdgeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetEdgeTest>("-net-test-edge");

    void Update()
    {
        using var cost = Cost.Of("NetEdgeTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsConnectedClient || GameClock.Time <= 12f || Sailor.Mine == null || Sailor.Mine.boat == null) return;
        enabled = false;
        var b = Sailor.Mine.boat;
        Sailor.Mine.Board(b, b.transform.TransformPoint(new Vector3(HullShape.HalfWidth(b.design, 0f) * 0.85f, 0f, 0f)));
        Sailor.Mine.TestLook(() => null);
        Debug.Log("NET EDGE this player stands at the " + b.design.name + "'s starboard edge");
    }
}
