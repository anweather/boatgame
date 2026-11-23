// A two-player test (-net-test-gust on both, net.mjs gust, B39; R03 moved it out of NetSession): begun wrecked, the host sails the raft at the dock from 150 m out until the gust breaks its mast, then ties it at the dock's head; the joiner fetches the village's new mast and steps it.
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class NetGustTest : MonoBehaviour
{
    int gustStep;
    float gustAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetGustTest>("-net-test-gust");

    void Update()
    {
        using var cost = Cost.Of("NetGustTest.Update");
        var net = NetworkManager.Singleton;
        var c = Castaway.Instance;
        var village = Village.Instance;
        if (net == null || c == null || village == null || Sailor.Mine == null) return;
        Boat raft = null;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
        if (raft == null) return;
        var inv = CultureInfo.InvariantCulture;
        var home = IslandPlan.Home(village.seed);
        var toSea = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        if (net.IsServer && net.ConnectedClientsIds.Count > 1 && c.CanSkip)
        {
            if (gustStep == 0) { gustStep = 1; gustAt = GameClock.Time; }
            else if (gustStep == 1 && GameClock.Time - gustAt > 6f)
            {
                gustStep = 2;
                var sky = Sky.Instance;
                var way = new Vector3(sky.breezeToward.x, 0f, sky.breezeToward.y).normalized;
                c.SkipToRaft();
                var at = village.DockHead - way * 150f;
                at.y = 0.2f;
                c.Place(at, Quaternion.LookRotation(way, Vector3.up));
                raft.Sail.set = 1f;
                Sailor.Mine.TestTake(Grip.Tiller, Vector2.zero);
                Debug.Log("NET GUST the raft laid 150 m off the dock's head, both aboard, the sail up, at clock " + GameClock.World.ToString("0.00", inv));
            }
            else if (gustStep == 2 && raft.MastBroken) { gustStep = 3; gustAt = GameClock.Time; }
            else if (gustStep == 3 && GameClock.Time - gustAt > 4f)
            {
                gustStep = 4;
                var side = new Vector3(toSea.z, 0f, -toSea.x);
                Bollard post = null;
                foreach (var p in Bollard.All) if (p.above > 1f && (post == null || Vector3.Dot(p.Top - village.DockHead, side) > 0f)) post = p;
                if (post == null) return;
                var at = post.Top + toSea * 2.2f - side * 0.6f;
                at.y = 0.2f;
                c.Place(at, Quaternion.LookRotation(-toSea, Vector3.up));
                raft.ShowTie(post, 3f);
                Debug.Log("NET GUST the host ties the raft at the dock's head at clock " + GameClock.World.ToString("0.00", inv));
            }
        }
        else if (!net.IsServer && net.IsConnectedClient && gustStep == 0 && raft.MastBroken && raft.TiedTo != null)
        {
            gustStep = 1;
            Debug.Log("NET GUST the joiner goes for the village's new mast at clock " + GameClock.World.ToString("0.00", inv));
            StartCoroutine(Probe.Fetch(Sailor.Mine, raft, said => Debug.Log("NET GUST the joiner: " + said), () => false));
        }
    }
}
