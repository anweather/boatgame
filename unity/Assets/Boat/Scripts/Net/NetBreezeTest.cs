// A two-player test, the host's (-net-test-breeze, net.mjs breeze, B35; R03 moved it out of NetSession): begun wrecked, once a crew member has joined: the raft made with both aboard at the building site while the first breeze blows, then laid 40 m off the village's dock's head, where it is let go.
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class NetBreezeTest : MonoBehaviour
{
    float testAt;
    int breezeStep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetBreezeTest>("-net-test-breeze");

    void Update()
    {
        using var cost = Cost.Of("NetBreezeTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer || net.ConnectedClientsIds.Count <= 1 || Castaway.Instance == null || !Castaway.Instance.CanSkip) return;
        var c = Castaway.Instance;
        if (breezeStep == 0) { breezeStep = 1; testAt = GameClock.Time; }
        else if (breezeStep == 1 && GameClock.Time - testAt > 6f)
        {
            breezeStep = 2;
            var wreck = IslandPlan.Wreck(Sea.Instance != null ? Sea.Instance.seed : 1);
            c.SkipToRaft();
            c.Place(c.Site + Vector3.up * 0.15f, Quaternion.LookRotation(new Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y), Vector3.up));
            Debug.Log("NET BREEZE the raft made, both aboard, at clock " + GameClock.World.ToString("0.00", CultureInfo.InvariantCulture));
        }
        else if (breezeStep == 2 && GameClock.Time - testAt > 36f)
        {
            breezeStep = 3;
            var home = IslandPlan.Home(Sea.Instance != null ? Sea.Instance.seed : 1);
            var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
            var head = new Vector3(home.DockHead.x, 0.2f, home.DockHead.y);
            c.Place(head + way * 40f, Quaternion.LookRotation(-way, Vector3.up));
            Debug.Log("NET BREEZE the raft laid 40 m off the dock's head at clock " + GameClock.World.ToString("0.00", CultureInfo.InvariantCulture));
        }
    }
}
