using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// A test of the loom and the woven sail shared by two players (B10; tools/make/net.mjs <folder> 90 local sail), on both copies (-net-test-sail; NetSession adds it). Both begin wrecked; once the joiner is in, the host jumps to the village, hangs twelve bundles on the rack by script, moves the world's clock on six hours and six more, and puts the woven sail the loom made aboard the raft. The joiner then takes it up off the deck and lets it go at the mast. Twice a second each copy logs a NET SAIL line: the rack, the loom, the raft's sail and every rolled sail.
public class NetSailTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-sail", go => go.AddComponent<NetSailTest>());
    }

    float stepAt, nextLog;
    int step;
    string doing = "waiting for the other";

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Loose Sail(LooseThings things, LooseState state)
    {
        foreach (var x in things.All)
            if (x != null && x.Kind == LooseKind.WovenSail && x.State == state) return x;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetSailTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        var things = LooseThings.Instance;
        if (Net == null || !Net.IsListening || cast == null || s == null || things == null || Loom.Instance == null || !cast.Begun || cast.Waiting) return;
        bool host = Net.IsServer;
        if (GameClock.Time >= nextLog && step > 0)
        {
            nextLog = GameClock.Time + 0.5f;
            Log(host, things);
        }
        if (GameClock.Time < stepAt) return;
        var raft = Raft();
        switch (step)
        {
            case 0:
                if (host ? Net.ConnectedClientsIds.Count < 2 || !cast.CanSkip : !Net.IsConnectedClient) return;
                Next(6f, "both in");
                break;
            case 1:
                if (host)
                {
                    cast.SkipToVillage();
                    s.TestLook(() => null);
                }
                Next(8f, "at the village");
                break;
            case 2:
                if (host && FlaxRack.Instance != null)
                    for (int k = 0; k < Loom.BundlesASail; k++) things.Hang(things.MakeThing(LooseKind.Flax, 3000 + k, FlaxRack.Instance.Middle, Quaternion.identity));
                Next(3f, "twelve hung");
                break;
            case 3:
                if (host) GameClock.MoveAhead(6.0 * Loom.SecondsABundle);
                Next(4f, "six hours on");
                break;
            case 4:
                if (host) GameClock.MoveAhead(6.0 * Loom.SecondsABundle);
                Next(4f, "twelve hours on");
                break;
            case 5:
                if (host)
                {
                    var made = Sail(things, LooseState.Free);
                    if (made == null || raft == null) return;
                    things.PutAboard(made, raft, new Vector3(-0.5f, Sailor.Floor(raft.design) + LooseThings.RolledSailThick * 0.45f, -0.6f), Quaternion.identity);
                }
                Next(3f, "the sail put aboard");
                break;
            case 6:
                if (host) { Next(1f, "watching"); break; }
                {
                    var aboard = Sail(things, LooseState.Aboard);
                    if (aboard == null || raft == null) return;
                    s.Board(raft, raft.transform.TransformPoint(new Vector3(-0.3f, 0f, -1.3f)));
                    s.TestLook(() => aboard.transform.position);
                    s.TestClose(false);
                }
                Next(1.5f, "looks at the sail");
                break;
            case 7:
                if (!host) s.TestClose(true);
                Next(2f, "takes it up");
                break;
            case 8:
                if (!host)
                {
                    if (things.InHand(0) == null) return;
                    s.TestLook(() => raft.Rig.MastFoot);
                }
                Next(1.5f, "at the mast");
                break;
            case 9:
                if (!host) s.TestClose(false);
                Next(3f, "lets it go at the mast");
                break;
            case 10:
                s.TestLook(() => null);
                Next(1f, "done: watching");
                break;
        }
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        doing = what;
        Debug.Log("NET SAIL " + (Net.IsServer ? "host" : "joiner") + " " + what);
    }

    void Log(bool host, LooseThings things)
    {
        var inv = CultureInfo.InvariantCulture;
        var raft = Raft();
        var loom = Loom.Instance;
        var sb = new StringBuilder();
        sb.Append(string.Format(inv, "NET SAIL clock={0:0.00} {1} doing={2} | rack={3} woven={4} | raft={5} area={6:0.0} | sails", GameClock.Now, host ? "host" : "joiner", doing.Replace(' ', '_'),
            Loom.Racked(), loom.Woven, raft != null ? raft.Rig.Cloth.ToString() : "-", raft != null ? raft.Sail.area : -1f));
        foreach (var x in things.All)
        {
            if (x == null || !x.IsSail) continue;
            var p = x.State == LooseState.Aboard ? x.transform.localPosition : x.transform.position;
            sb.Append(string.Format(inv, " {0}:{1}:{2}:{3}@{4:0.00},{5:0.00},{6:0.00}", x.Id, x.Kind, x.State, x.State == LooseState.Held ? x.Who : -1, p.x, p.y, p.z));
        }
        Debug.Log(sb.ToString());
    }
}
