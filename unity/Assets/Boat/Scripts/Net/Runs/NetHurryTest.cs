using System.Globalization;
using UnityEngine;

// A test of hurrying a passage with two players (B131; tools/make/net.mjs <folder> 90 local hurry), on both copies (-net-test-hurry; NetSession adds it). Both begin aboard the raft; the host lays it Out off the village's dock on the open sea (C72: no land within Hurry.OpenFrom, so its top is eight times), facing away from the land, and comes aboard. Both stand still in the middle and sit; the whole game eases up to its top on both, long enough (SitFor of game time, C72) for a dawn or dusk and a change of wind to be told on both; then the host stands and it drops back. Twice a second of the shared clock each copy logs a NET HURRY line: the game's multiplier and where it has the raft.
public class NetHurryTest : NetRun
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-hurry", go => go.AddComponent<NetHurryTest>());

    public const float Out = 9000f, SitFor = 600f;

    double nextLog;
    float sitAt = -1f;
    int step;

    void Update()
    {
        using var cost = Cost.Of("NetHurryTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (!InSession || s == null || raft == null || HostAlone) return;
        bool host = Net.IsServer;
        if (GameClock.Time > 8f && Due(ref nextLog, EachHalfSecond))
        {
            var p = raft.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HURRY clock={0:0.0} {1} times={2:0.00} raft=({3:0.00},{4:0.00},{5:0.00}) {6} lift={7:0.000} stretch={8:0.00} top={9:0.00}", ToHalfSecond, Named(host), GameClock.Multiplier, p.x, p.y, p.z, s.Pose.ToString().ToLowerInvariant(), Voices.Lift, Hurry.Stretch(GameClock.Multiplier), Hurrying.Instance != null ? Hurrying.Instance.Top : 0f));
        }
        if (step == 0 && host && GameClock.Time > 12f && Village.Instance != null)
        {
            Lay(raft);
            s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, 0.6f)));
            step = 1;
            sitAt = GameClock.Time + 8f;
            return;
        }
        if (step == 0 && !host && GameClock.Time > 16f)
        {
            s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, -0.6f)));
            step = 1;
            sitAt = GameClock.Time + 6f;
            return;
        }
        if (step == 1 && GameClock.Time > sitAt)
        {
            s.TestMove(Vector2.zero);
            s.TestRest();
            step = 2;
            sitAt = GameClock.Time + SitFor;
            Debug.Log("NET HURRY the " + Named(host) + " sits: " + s.Pose);
            return;
        }
        if (step == 2 && host && GameClock.Time > sitAt)
        {
            s.TestJump();
            step = 3;
            Debug.Log("NET HURRY the host stands");
        }
    }

    static void Lay(Boat raft)
    {
        var way = RunPlaces.Seaward(Village.Instance.seed);
        var at = Village.Instance.DockHead + way * Out;
        at.y = RunPlaces.Afloat;
        RunBoats.LayRiding(raft, at, Quaternion.LookRotation(way, Vector3.up));
        Debug.Log("NET HURRY the host lays the raft " + Out.ToString("0", CultureInfo.InvariantCulture) + " m off the village's dock, facing away, and comes aboard");
    }
}
