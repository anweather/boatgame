using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a meteor cast playing together (D41, D19; tools/make/net.mjs <folder> 60 local meteor), on both copies (-net-test-meteor; it adds itself). Both aboard the raft. The joiner casts one into the sea 30 m off the raft's bow (a crew member's cast goes to the keeper, who sends it to everyone), then the host lowers the raft's sail and casts one onto her. Each copy logs each cast it hears and each strike it shows, with its ring's heights at three fixed places and ticks (whole-number sums of where and when it landed and on what), so the two copies' NET METEOR ring lines must be the same; and the raft's height when the sea ring passes her.
public class NetMeteorTest : MonoBehaviour
{
    const double Begin = 20.0;

    int step, shown, heard;
    Vector3 was;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-meteor") < 0) return;
        var go = new GameObject("Net meteor test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetMeteorTest>();
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetMeteorTest.Update");
        var raft = Raft();
        if (Net == null || !Net.IsListening || raft == null) return;
        bool host = Net.IsServer;
        if (host && Net.ConnectedClientsIds.Count < 2 && step == 0) return;
        Report(raft);
        double t = GameClock.Now - Begin;
        if (t < 0) return;
        if (step == 0)
        {
            if (!host)
            {
                var p = raft.transform.position + raft.transform.forward * 30f;
                Meteors.Here.Cast(raft.transform.position, new Vector3(p.x, 0f, p.z));
                Debug.Log("NET METEOR the joiner casts into the sea off the raft's bow");
            }
            step = 1;
            return;
        }
        if (step == 1 && t > 6.0)
        {
            if (host) raft.Sail.set = 0f;
            step = 10;
            return;
        }
        if (step == 10 && t > 14.0)
        {
            was = raft.transform.position;
            step = 2;
            return;
        }
        if (step == 2 && t > 15.0)
        {
            if (host)
            {
                var p = raft.transform.position + (raft.transform.position - was) * 1.833f;
                Meteors.Here.Cast(raft.transform.position, new Vector3(p.x, 0f, p.z));
                Debug.Log("NET METEOR the host casts onto the raft");
            }
            step = 3;
            return;
        }
        if (step == 3 && t > 25.0)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR done: {0} casts heard, {1} strikes shown", Meteors.Instance != null ? Meteors.Instance.Heards : 0, shown));
            step = 4;
        }
    }

    void Report(Boat raft)
    {
        var m = Meteors.Instance;
        if (m == null) return;
        if (m.Heards != heard)
        {
            heard = m.Heards;
            Debug.Log($"NET METEOR heard {heard}");
        }
        while (shown < m.Strikes.Count)
        {
            var s = m.Strikes[shown++];
            string ring = s.Wave == null ? "none" : string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", s.Wave.HeightUmAt(s.X + 20, s.Z, s.LandsAt + 36), s.Wave.HeightUmAt(s.X, s.Z - 25, s.LandsAt + 54.5), s.Wave.HeightUmAt(s.X - 12, s.Z + 9, s.LandsAt + 30));
            var local = raft.transform.InverseTransformPoint(new Vector3((float)s.X, raft.transform.position.y, (float)s.Z));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR the raft's middle {0:0.00} m across and {1:0.00} m along from it here", local.x, local.z));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR ring on {0} at ({1:0.000}, {2:0.000}) tick {3}, heights {4} um", s.On, s.X, s.Z, s.LandsAt, ring));
        }
    }
}
