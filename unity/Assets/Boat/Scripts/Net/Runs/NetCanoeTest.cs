using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the village's canoe seen by two players (B153; tools/make/net.mjs <folder> 120 local canoe), on both copies (-net-test-canoe; NetSession adds it). Both begin aboard the raft off the village. The host lets two timber logs go by the canoe yard, then moves the world's clock on through the hollowing and the shaping, lets five lumps of resin go there, and moves it on through the sealing to the launch. Twice a second of the shared clock each copy logs a NET CANOE line: the step it shows, how far through, what the village has taken, and whether the canoe is afloat and where.
public class NetCanoeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-canoe", go => go.AddComponent<NetCanoeTest>());
    }

    double nextLog;
    float stepAt;
    int step;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetCanoeTest.Update");
        var yard = CanoeYard.Instance;
        var things = LooseThings.Instance;
        if (Net == null || !Net.IsListening || yard == null || things == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Boat canoe = null;
            foreach (var b in Every<Boat>.All) if (b.name == CanoeYard.CanoeName) canoe = b;
            var c = canoe != null ? canoe.transform.position : Vector3.zero;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CANOE clock={0:0.0} {1} step={2} share={3:0.00} timber={4} resin={5} canoe={6} at=({7:0.0},{8:0.0})", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", yard.Step, yard.Share, yard.LogsIn, yard.LumpsIn, canoe == null ? "none" : canoe.Stowed ? "stowed" : "afloat", c.x, c.z));
        }
        if (!host || GameClock.Time < stepAt || GameClock.Time < 14f) return;
        var at = yard.transform.position - yard.Way * 2f;
        var hour = Pace.Settings.DaySeconds / 24.0;
        switch (step)
        {
            case 0:
                for (int i = 0; i < 2; i++)
                {
                    var x = things.Find(Haul.FirstTimber + i);
                    if (x != null) things.DropAt(x, at + yard.transform.forward * (i == 0 ? 3f : -3f) + Vector3.up * 0.4f, Quaternion.LookRotation(yard.transform.forward, Vector3.up), Vector3.zero);
                }
                Next(8f, "lets two timber logs go by the yard");
                break;
            case 1:
                GameClock.MoveAhead(3.0 * hour);
                Next(8f, "moves the clock on 3 hours");
                break;
            case 2:
                GameClock.MoveAhead(5.0 * hour);
                Next(8f, "moves the clock on 5 hours");
                break;
            case 3:
                GameClock.MoveAhead(6.0 * hour);
                Next(8f, "moves the clock on 6 hours");
                break;
            case 4:
                for (int i = 0; i < CanoeBuild.Lumps; i++)
                {
                    var x = things.MakeResin(950 + i, at + yard.transform.forward * (i - 2f) * 0.5f + Vector3.up * 0.3f, Quaternion.identity);
                    things.DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
                }
                Next(8f, "lets five lumps of resin go by the yard");
                break;
            case 5:
                GameClock.MoveAhead(1.0 * hour);
                Next(8f, "moves the clock on 1 hour");
                break;
            case 6:
                GameClock.MoveAhead(1.5 * hour);
                Next(8f, "moves the clock on 1.5 hours");
                break;
            case 7:
                Next(1f, "done: watching");
                break;
        }
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET CANOE host " + what);
    }
}
