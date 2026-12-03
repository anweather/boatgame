using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of two copies (B39, -net-test-gust, both begun wrecked): the host sails the raft at the dock from 150 m out until the gust breaks its mast, then ties it at the dock's head; the joiner fetches the village's new mast and steps it.
public class NetGustTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    NetworkManager Net => NetworkManager.Singleton;
    int gustStep;
    float gustAt;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register() => NetSession.RunWhenAsked("-net-test-gust", go => go.AddComponent<NetGustTest>());

    void Update()
    {
        using var cost = Cost.Of("NetGustTest.Update");
        if (Net != null) TestGust();
    }

    void TestGust()
    {
        var c = Castaway.Instance;
        var village = Village.Instance;
        if (c == null || village == null || Sailor.Mine == null) return;
        Boat raft = null;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
        if (raft == null) return;
        var inv = CultureInfo.InvariantCulture;
        var home = IslandPlan.Home(village.seed);
        var toSea = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        if (Net.IsServer && Net.ConnectedClientsIds.Count > 1 && c.CanSkip)
        {
            if (gustStep == 0) { gustStep = 1; gustAt = GameClock.Time; }
            else if (gustStep == 1 && GameClock.Time - gustAt > 6f)
            {
                gustStep = 2;
                var sky = theSky;
                var way = new Vector3(sky.BreezeToward.x, 0f, sky.BreezeToward.y).normalized;
                c.SkipToRaft();
                var at = village.DockHead - way * 150f;
                at.y = 0.2f;
                c.Place(at, Quaternion.LookRotation(way, Vector3.up));
                raft.Sail.set = 1f;
                Sailor.Mine.TestTake(Grip.Tiller, Vector2.zero);
                Debug.Log("NET GUST the raft laid 150 m off the dock's head, both aboard, the sail up, at clock " + GameClock.World.ToString("0.00", inv));
            }
            else if (gustStep == 2 && raft.Rig.MastBroken) { gustStep = 3; gustAt = GameClock.Time; }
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
                raft.Afloat.ShowTie(post, 3f);
                Debug.Log("NET GUST the host ties the raft at the dock's head at clock " + GameClock.World.ToString("0.00", inv));
            }
        }
        else if (!Net.IsServer && Net.IsConnectedClient && gustStep == 0 && raft.Rig.MastBroken && raft.Afloat.TiedTo != null)
        {
            gustStep = 1;
            Debug.Log("NET GUST the joiner goes for the village's new mast at clock " + GameClock.World.ToString("0.00", inv));
            StartCoroutine(Probe.Fetch(Sailor.Mine, raft, said => Debug.Log("NET GUST the joiner: " + said), () => false));
        }
    }
}
