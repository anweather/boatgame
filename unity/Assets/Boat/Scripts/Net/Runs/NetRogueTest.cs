using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a rogue wave cast playing together (X23, D19; tools/make/net.mjs <folder> 90 local rogue), on both copies (-net-test-rogue; it adds itself). Both aboard the raft. The joiner casts a rogue wave 60 m off the raft's bow (a crew member's cast goes to the host, which sends it to everyone, as Shared.Send.Charm), and the host drops a meteor onto its focus 30 s later, so its ring meets the rogue as it comes in. Each copy logs the rogue it raised, its heights at the focus, 100 m past and 50 m beyond at fixed ticks (whole-number sums of the cast), and the sea's added height (every source's sum, the meteor's ring with it) at three places and ticks where the two meet, so the two copies' NET ROGUE lines must be the same; and the raft's rise and fall as it passes.
public class NetRogueTest : MonoBehaviour
{
    const double Begin = 20.0;

    static readonly bool Late = CommandLine.Has("-net-test-rogue-late");

    int step, logged, heard;
    float lowest = float.MaxValue, highest = float.MinValue;
    Vector3 aim;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (!CommandLine.Has("-net-test-rogue")) return;
        var go = new GameObject("Net rogue test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetRogueTest>();
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetRogueTest.Update");
        var raft = Raft();
        if (Net == null || !Net.IsListening || raft == null) return;
        bool host = Net.IsServer;
        if (host && Net.ConnectedClientsIds.Count < 2 && step == 0 && !Late) return;
        Report();
        double t = GameClock.Now - Begin;
        if (t < 0) return;
        if (step == 0)
        {
            if (host == Late)
            {
                var p = raft.transform.position + raft.transform.forward * 60f;
                Meteors.Here.CastWave(raft.transform.position, new Vector3(p.x, 0f, p.z));
                Debug.Log($"NET ROGUE {(Late ? "the host, alone," : "the joiner")} casts a rogue wave 60 m off the raft's bow");
            }
            step = Late ? 4 : 1;
            return;
        }
        if (step >= 1 && step < 4)
        {
            float y = raft.transform.position.y;
            lowest = Mathf.Min(lowest, y);
            highest = Mathf.Max(highest, y);
        }
        if (step == 1 && t > 30.0)
        {
            var m = Meteors.Instance;
            if (host && m != null && m.Rogues.Count > 0)
            {
                var w = m.Rogues[0];
                Meteors.Here.Cast(raft.transform.position, new Vector3((float)w.X, 0f, (float)w.Z));
                Debug.Log("NET ROGUE the host drops a meteor onto the rogue's focus");
            }
            step = 2;
            return;
        }
        if (step == 2 && t > 45.0)
        {
            Sums();
            step = 3;
            return;
        }
        if (step == 3 && t > 75.0)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ROGUE the raft rose and fell {0:0.00} m here while it passed", highest - lowest));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ROGUE done: {0} casts heard, {1} rogues raised", Meteors.Instance != null ? Meteors.Instance.Heards : 0, logged));
            step = 4;
        }
    }

    void Sums()
    {
        var m = Meteors.Instance;
        if (m == null || m.Rogues.Count == 0 || m.Strikes.Count == 0)
        {
            Debug.Log("NET ROGUE sums: no rogue or no meteor here");
            return;
        }
        var w = m.Rogues[0];
        var s = m.Strikes[m.Strikes.Count - 1];
        foreach (long tick in new[] { s.LandsAt + 30, s.LandsAt + 48, (long)w.PeakTick })
        {
            double world = tick / (double)w.TicksPerSecond;
            var a = new Vector3((float)s.X + 20f, 0f, (float)s.Z);
            var b = new Vector3((float)s.X, 0f, (float)s.Z - 25f);
            var c = new Vector3((float)s.X - 12f, 0f, (float)s.Z + 9f);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ROGUE sum at tick {0}: {1:0.000000} {2:0.000000} {3:0.000000} m, the meteor's ring alone {4} {5} {6} um, breaking {7:0.000} {8:0.000} {9:0.000}", tick,
                SeaHeightSources.HeightAt(a, world), SeaHeightSources.HeightAt(b, world), SeaHeightSources.HeightAt(c, world),
                s.Wave != null ? s.Wave.HeightUmAt(a.x, a.z, tick) : 0, s.Wave != null ? s.Wave.HeightUmAt(b.x, b.z, tick) : 0, s.Wave != null ? s.Wave.HeightUmAt(c.x, c.z, tick) : 0,
                SeaHeightSources.BreakingAt(a, world), SeaHeightSources.BreakingAt(b, world), SeaHeightSources.BreakingAt(c, world)));
        }
    }

    void Report()
    {
        var m = Meteors.Instance;
        if (m == null) return;
        if (m.Heards != heard)
        {
            heard = m.Heards;
            Debug.Log($"NET ROGUE heard {heard}");
        }
        while (logged < m.Rogues.Count)
        {
            var w = m.Rogues[logged++];
            double wx = w.Focus.WayX, wz = w.Focus.WayZ;
            long start = w.StartTick, peak = (long)w.PeakTick;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ROGUE wave at ({0:0.000}, {1:0.000}) from tick {2}, way ({3:0.000000}, {4:0.000000}), heights {5} {6} {7} {8} um", w.X, w.Z, start, wx, wz,
                w.HeightUmAt(w.X + wx * 220, w.Z + wz * 220, start + 60), w.HeightUmAt(w.X, w.Z, peak), w.HeightUmAt(w.X - wx * 100, w.Z - wz * 100, peak + 110), w.HeightUmAt(w.X + wx * 50 + wz * 20, w.Z + wz * 50 - wx * 20, peak - 55)));
        }
    }
}
