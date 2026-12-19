using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A friend's own boat towing a timber log (#1378; tools/make/net.mjs <folder> 150 local towown, -net-test-tow-own; NetSession adds it): both begin aboard the raft; the host lays it off the forest island's landing, ties the first timber log astern of it as the keeper of the loose things, and flies off past PartBeyond so the raft's domain, and her running, go to the joiner aboard; the joiner then sails her on the autopilot. Each second each copy logs a NET TOWOWN line: whether it runs the raft, the tow line's pull it works out, the raft's pace and the log's distance from her stern.
public class NetTowOwnTest : MonoBehaviour
{
    public const float LaysAt = 14f, TiesAfter = 4f, LeavesAfter = 3f, HostOff = 3200f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-tow-own", go => go.AddComponent<NetTowOwnTest>());
    }

    int step;
    float stepAt;
    bool sailing;
    double nextLog;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Vector3 Flat(Vector3 d)
    {
        d.y = 0f;
        return d.normalized;
    }

    static void Lay(Boat raft, Vector3 at, Vector3 facing)
    {
        var sea = SeaInScene.Handed;
        at = raft.Afloat.Floating(sea, at);
        var turn = raft.Afloat.Level(sea, at, Quaternion.LookRotation(facing, Vector3.up));
        raft.Afloat.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        raft.Afloat.LayOnSeaAgain();
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET TOWOWN " + (Net.IsServer ? "host" : "joiner") + " " + what);
    }

    void Update()
    {
        using var cost = Cost.Of("NetTowOwnTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        var things = LooseThings.Instance;
        var village = Village.Instance;
        if (Net == null || !Net.IsListening || s == null || raft == null || things == null || village == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var log = things.Find(Haul.FirstTimber);
        if (log == null) return;
        var tow = log.GetComponent<Tow>();
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            float apart = tow != null && tow.Boat != null ? (tow.Stern - tow.Tied).magnitude : -1f;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET TOWOWN clock={0:0.0} {1} runs={2} towed={3} pull={4:0} pace={5:0.00} apart={6:0.0}", GameClock.Now, host ? "host" : "joiner", !raft.remote, log.State == LooseState.Towed, tow != null ? tow.Pull : 0f, raft.Body != null ? raft.Body.linearVelocity.magnitude : 0f, apart));
        }
        if (!host)
        {
            if (!sailing && !raft.remote && log.State == LooseState.Towed && tow != null)
            {
                sailing = true;
                raft.Sail.set = 1f;
                var pilot = raft.gameObject.AddComponent<Autopilot>();
                pilot.offWind = 120f;
                Debug.Log("NET TOWOWN joiner runs the raft with the log astern, and sails her");
            }
            if (sailing) raft.Sail.set = 1f;
            return;
        }
        if (GameClock.Time < stepAt) return;
        var plan = IslandPlan.Forest(village.seed);
        var t = plan.tall;
        switch (step)
        {
            case 0:
                if (GameClock.Time < LaysAt) return;
                {
                    var water = new Vector3(t.landingWater.x, 0f, t.landingWater.y);
                    var outTo = Flat(water - new Vector3(t.landing.x, 0f, t.landing.y));
                    Lay(raft, water + outTo * 60f, outTo);
                }
                Next(TiesAfter, "lays the raft off the forest island");
                break;
            case 1:
                if (log.State != LooseState.Free) return;
                things.TowBy(log, raft);
                if (log.TryGetComponent(out Tow tied)) tied.LayAstern();
                Next(LeavesAfter, "ties the log astern");
                break;
            case 2:
                {
                    var away = raft.transform.position + Flat(raft.transform.position - new Vector3(t.landing.x, 0f, t.landing.y)) * HostOff;
                    away.y = SeaInScene.Handed.Level + 20f;
                    s.Strand(away, 0f);
                    s.Fly(true);
                }
                Next(1f, "flies off, leaving the raft to the joiner");
                break;
        }
    }
}
