using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// The first breeze with two players (net.mjs breeze, -net-test-breeze): once both are in, the host makes the raft with both aboard off the wreck island, then 30 s later lays it 40 m off the home dock's head, logging NET BREEZE.
public class NetBreezeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-breeze", go => go.AddComponent<NetBreezeTest>());
    }

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    bool on = true;
    float testAt;
    int breezeStep;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetBreezeTest.Update");
        if (Net == null) return;
        if (on && Net.IsServer && Net.ConnectedClientsIds.Count > 1 && Castaway.Instance != null && Castaway.Instance.CanSkip)
        {
            var c = Castaway.Instance;
            if (breezeStep == 0) { breezeStep = 1; testAt = GameClock.Time; }
            else if (breezeStep == 1 && GameClock.Time - testAt > 6f)
            {
                breezeStep = 2;
                var wreck = IslandPlan.Wreck(theSea.Here ? theSea.Seed : 1);
                c.SkipToRaft();
                c.Place(c.Site + Vector3.up * 0.15f, Quaternion.LookRotation(new Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y), Vector3.up));
                Debug.Log("NET BREEZE the raft made, both aboard, at clock " + GameClock.World.ToString("0.00", CultureInfo.InvariantCulture));
            }
            else if (breezeStep == 2 && GameClock.Time - testAt > 36f)
            {
                breezeStep = 3;
                var home = IslandPlan.Home(theSea.Here ? theSea.Seed : 1);
                var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
                var head = new Vector3(home.DockHead.x, 0.2f, home.DockHead.y);
                c.Place(head + way * 40f, Quaternion.LookRotation(-way, Vector3.up));
                Debug.Log("NET BREEZE the raft laid 40 m off the dock's head at clock " + GameClock.World.ToString("0.00", CultureInfo.InvariantCulture));
            }
        }
    }
}
