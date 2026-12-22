using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A player at a boat's edge (net.mjs edge, -net-test-edge): 12 s in, this player stands at its boat's starboard edge, logging NET EDGE.
public class NetEdgeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-edge", go => go.AddComponent<NetEdgeTest>());
    }

    bool on = true;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetEdgeTest.Update");
        if (Net == null) return;
        if (on && Net.IsConnectedClient && GameClock.Time > 12f && Sailor.Mine != null && Sailor.Mine.boat != null)
        {
            on = false;
            var b = Sailor.Mine.boat;
            Sailor.Mine.Board(b, b.transform.TransformPoint(new Vector3(HullShape.HalfWidth(b.design, 0f) * 0.85f, 0f, 0f)));
            Sailor.Mine.TestLook(() => null);
            Debug.Log("NET EDGE this player stands at the " + b.design.name + "'s starboard edge");
        }
    }
}
