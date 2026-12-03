using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// A test of washing up with things in hand, two players (B57; tools/make/net.mjs <folder> 140 local washup), on both copies (-net-test-washup on the joiner, -net-test-washup-host on the host; NetSession adds it). Once the joiner is in, the host lays two bundles of flax on its raft's deck and a third aboard to stay; the joiner, put in the sea 900 m off by NetSession, takes the two in its hands and holds them until it washes up. Every 5 s of the shared clock each copy logs a NET THINGS line: how many bundles it has, and each one's state and place (on the deck, where on it).
public class NetWashUpTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-washup", AddOnce);
        NetSession.RunWhenAsked("-net-test-washup-host", AddOnce);
    }

    static void AddOnce(GameObject go)
    {
        if (go.GetComponent<NetWashUpTest>() == null) go.AddComponent<NetWashUpTest>();
    }

    public const int First = 900, Aboard = 902;

    double nextLog;
    float handsAt = -1f;
    bool laid, taken;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetWashUpTest.Update");
        var s = Sailor.Mine;
        var things = LooseThings.Instance;
        if (Net == null || !Net.IsListening || s == null || things == null) return;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now / 5.0 + 1.0) * 5.0;
            Log(things);
        }
        if (Net.IsServer)
        {
            if (laid || Net.ConnectedClientsIds.Count < 2 || GameClock.Time < 6f || s.boat == null) return;
            laid = true;
            var boat = s.boat;
            for (int i = 0; i < 3; i++)
            {
                var x = things.MakeBundle(First + i, boat.transform.position, boat.transform.rotation);
                things.PutAboard(x, boat, new Vector3(-0.4f + i * 0.4f, Sailor.Floor(boat.design) + Flax.BundleThick * 0.45f, -0.9f), Quaternion.identity);
            }
            Debug.Log("NET WASHUP the host lays bundles 900, 901 and 902 on the " + boat.design.name + "'s deck");
            return;
        }
        if (taken || !Net.IsConnectedClient || s.boat != null || !s.Swimming || GameClock.Time < 13f) return;
        if (handsAt < 0f)
        {
            handsAt = GameClock.Time;
            s.TestHands(true, true);
            return;
        }
        if (GameClock.Time - handsAt < 1f) return;
        var a = things.Find(First);
        var b = things.Find(First + 1);
        if (a == null || b == null) return;
        taken = true;
        things.TakeInHand(a, 0);
        things.TakeInHand(b, 1);
        Debug.Log("NET WASHUP the joiner takes bundles 900 and 901 in its hands, swimming");
    }

    static void Log(LooseThings things)
    {
        var inv = CultureInfo.InvariantCulture;
        var all = new List<Loose>();
        foreach (var x in things.All) if (x != null && x.Kind == LooseKind.Flax) all.Add(x);
        all.Sort((p, q) => p.Id.CompareTo(q.Id));
        var sb = new StringBuilder();
        sb.Append(string.Format(inv, "NET THINGS at clock {0:0.0}: bundles {1}", GameClock.Now, all.Count));
        foreach (var x in all)
        {
            var p = x.State == LooseState.Aboard ? x.transform.localPosition : x.transform.position;
            sb.Append(string.Format(inv, " | {0} {1} ({2:0.0}, {3:0.00}, {4:0.0})", x.Id, x.State, p.x, p.y, p.z));
        }
        Debug.Log(sb.ToString());
    }
}
