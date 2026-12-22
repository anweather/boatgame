using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a quay post named over the network by its number and its place (B452; tools/make/net.mjs <folder> 90 local quaytie), on both copies (-net-test-quaytie; NetSession adds it): the host lays the raft 70 m off the village's dock; the joiner lays two numbered posts by her bow, as a great city laid on its machine alone would. First the host has a post of the first number 30 km off, as another city's; the joiner makes the raft fast to its post and holds 25 s. Then it casts off and makes fast to the second post, which the host has nowhere, and holds 25 s. The host holds her still until she is tied, so her line takes up gently. Each copy says every second what she is tied to and where she lies.
public class NetQuayTieTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-quaytie", go => go.AddComponent<NetQuayTieTest>());
    }

    public const int First = Bollard.FirstNumbered + 3, Second = Bollard.FirstNumbered + 4;
    public const float Stand = 18f, TieFirst = 24f, TieSecond = 52f, Far = 30000f;

    bool laid, stood, posted, first, second;
    Bollard mineFirst, mineSecond;
    double nextLog;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Bollard Post(int number, Vector3 at)
    {
        var go = new GameObject("Test quay post " + number);
        go.SetActive(false);
        go.transform.position = at;
        var post = go.AddComponent<Bollard>();
        post.numbered = number;
        post.above = 0.85f;
        go.SetActive(true);
        return post;
    }

    static Vector3 BesideTheBow(Boat raft, float across)
    {
        var bow = raft.transform.TransformPoint(raft.Gear.PainterCleat);
        var at = bow + raft.transform.forward * 2.5f + raft.transform.right * across;
        at.y = bow.y - 0.6f;
        return at;
    }

    void Update()
    {
        using var cost = Cost.Of("NetQuayTieTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        float t = GameClock.Time;
        if (GameClock.Now >= nextLog && t > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            var tie = raft.Afloat.TiedTo;
            var p = raft.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET QUAYTIE {0} at {1:0.0} s: the raft at ({2:0.00}, {3:0.00}), tied to {4}", host ? "host" : "joiner", t, p.x, p.z,
                tie == null ? "nothing" : string.Format(CultureInfo.InvariantCulture, "post {0} ({1}) at ({2:0.00}, {3:0.00}), {4:0.0} m from her bow", tie.Index, tie.standIn ? "kept by its place" : "laid", tie.Top.x, tie.Top.z,
                    (tie.Top - raft.transform.TransformPoint(raft.Gear.PainterCleat)).magnitude)));
        }
        if (host && !laid && t > 12f && Village.Instance != null)
        {
            laid = true;
            Lay(raft);
        }
        if (!laid && host || t < Stand) return;
        if (!stood)
        {
            stood = true;
            s.Board(raft, raft.transform.TransformPoint(new Vector3(host ? -0.6f : 0.6f, 0f, 0f)));
        }
        if (!posted)
        {
            posted = true;
            if (host)
            {
                var far = Post(First, raft.transform.position + new Vector3(Far, 0f, 0f));
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET QUAYTIE the host lays post {0} of another city at ({1:0}, {2:0}), {3:0} m off", First, far.Top.x, far.Top.z, Far));
            }
            else
            {
                var a = mineFirst = Post(First, BesideTheBow(raft, -1f));
                var b = mineSecond = Post(Second, BesideTheBow(raft, 1f));
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET QUAYTIE the joiner's city: post {0} at ({1:0.00}, {2:0.00}) and post {3} at ({4:0.00}, {5:0.00}), by her bow", First, a.Top.x, a.Top.z, Second, b.Top.x, b.Top.z));
            }
        }
        if (host)
        {
            if (raft.Afloat.TiedTo == null) raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
            return;
        }
        if (!first && t >= TieFirst)
        {
            first = true;
            raft.Afloat.MakeFast(mineFirst, 4f);
            Debug.Log($"NET QUAYTIE the joiner makes her fast to post {First}, which the host has at another city");
        }
        if (!second && t >= TieSecond)
        {
            second = true;
            raft.Afloat.MakeFast(null, 0f);
            raft.Afloat.MakeFast(mineSecond, 4f);
            Debug.Log($"NET QUAYTIE the joiner casts off and makes her fast to post {Second}, which the host has nowhere");
        }
    }

    static void Lay(Boat raft)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var at = Village.Instance.DockHead + way * 70f;
        at.y = 0.2f;
        var turn = Quaternion.LookRotation(new Vector3(way.z, 0f, -way.x), Vector3.up);
        raft.Afloat.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Sail.set = 0f;
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
    }
}
