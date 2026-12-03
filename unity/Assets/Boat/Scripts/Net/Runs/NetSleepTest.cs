using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of passing the night with two players (L16; tools/make/net.mjs <folder> 120 local sleep), on both copies (-net-test-sleep; it adds itself). The host moves the hour to 20:00; each player is set in the village before a hut's bed and takes it by looking at it and closing a hand (the joiner its hut's first bed, the host the next hut's). The joiner lies first while the host stands by its bed; the host lies 20 s later; once the world has run StandAfter (150 s, three of the night's hours) past where it began to pass, the host stands. Each copy logs its world clock, hour and the host's passing every half second (NET SLEEP), so the tool can say the time ran as usual with one standing, ran on with both lying, and stopped within a second at the same hour on both.
public class NetSleepTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    double nextLog;
    float at = -1f;
    int step, closing;
    double passingFrom = double.NaN;
    const double StandAfter = 150.0;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-sleep") < 0) return;
        var go = new GameObject("Net sleep test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetSleepTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetSleepTest.Update");
        var s = Sailor.Mine;
        var sky = theSky;
        if (Net == null || !Net.IsListening || s == null || !sky.Here || Village.Instance == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            var h = Hurrying.Instance;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SLEEP clock={0:0.0} world={1:0.0} hour={2:0.000} pose={3} passing={4} pace={5:0.00} stopped={6}",
                System.Math.Round(GameClock.Now * 2.0) / 2.0, GameClock.World, sky.Hour, s.Pose, h != null && h.passing.Passing, h != null ? h.passing.Pace : 0f, h != null ? h.passing.Stopped.ToString() : "-"));
        }
        if (closing > 0)
        {
            closing--;
            if (closing == 0) s.TestClose(false);
            return;
        }
        if (step == 0 && host && GameClock.Time > 12f)
        {
            sky.ShiftHour(Mathf.Repeat(20f - sky.Hour, 24f));
            Debug.Log("NET SLEEP the host sets the hour to 20:00");
            step = 1;
            at = GameClock.Time + 4f;
            return;
        }
        if (step == 0 && !host && GameClock.Time > 16f)
        {
            step = 1;
            at = GameClock.Time + 2f;
            return;
        }
        if (step == 1 && GameClock.Time > at)
        {
            StandBefore(s, host ? 1 : 0);
            step = 2;
            at = GameClock.Time + (host ? 22f : 2f);
            return;
        }
        if (step == 2 && GameClock.Time > at)
        {
            s.TestClose(true);
            closing = 3;
            step = 3;
            at = GameClock.Time + 2f;
            return;
        }
        if (step == 3 && GameClock.Time > at)
        {
            Debug.Log("NET SLEEP the " + (host ? "host" : "joiner") + " lies down: " + s.Pose + (s.RestingAt >= 0 ? " in a bed" : " not in a bed"));
            step = 4;
            at = GameClock.Time;
            return;
        }
        if (step == 4 && host && Hurrying.Instance != null && Hurrying.Instance.passing.Passing && double.IsNaN(passingFrom)) passingFrom = GameClock.World;
        if (step == 4 && host && !double.IsNaN(passingFrom) && GameClock.World - passingFrom > StandAfter)
        {
            s.TestMove(new Vector2(0f, 1f));
            step = 5;
            at = GameClock.Time + 0.5f;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SLEEP the host stands at {0:0.000} h, world={1:0.0}", sky.Hour, GameClock.World));
            return;
        }
        if (step == 5 && GameClock.Time > at)
        {
            s.TestMove(Vector2.zero);
            step = 6;
        }
    }

    static void StandBefore(Sailor s, int hut)
    {
        var places = Sailor.VillagePlaces;
        for (int i = 0; i < places.Count; i++)
        {
            var p = places[i];
            if (p.kind != RestingPlaces.Kind.Bed || p.hut != hut) continue;
            var spot = p.Spot(0);
            var h = Village.Instance.Huts[hut];
            var stand = spot + p.Way * 0.9f;
            stand.y = h.middle.y + HutPlan.FloorUp + 0.07f;
            var d = spot - stand;
            s.Strand(stand, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            s.TestMove(Vector2.zero);
            s.TestLook(() => spot);
            return;
        }
    }
}
