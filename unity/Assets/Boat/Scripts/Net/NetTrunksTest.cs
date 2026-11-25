using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of solid trunks with two players (L15; tools/make/net.mjs <folder> 60 local trunks), on both copies (-net-test-trunks; it adds itself). Both begin wrecked on the starting island; once the islands are raised each machine finds the same two palms nearest the raft's site, and the joiner walks at the nearest from 3.5 m off it and the host at the next, each looking at its own palm's trunk for 8 s. Once a second of the shared clock each copy logs a NET TRUNKS line: how far each player stands from its palm's middle as that machine has it.
public class NetTrunksTest : MonoBehaviour
{
    public const float Off = 3.5f, Walks = 8f, Begins = 20f;

    readonly List<SolidTrunks.Round> palms = new List<SolidTrunks.Round>();
    double nextLog;
    int step;
    float stepAt;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-trunks") < 0) return;
        var go = new GameObject("Net trunks test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetTrunksTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetTrunksTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || cast == null || s == null || !cast.Begun || cast.Waiting || Islands.Instance == null || !Islands.Instance.Ready) return;
        if (palms.Count < 2 && !Find(cast.Site)) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            Log(host);
        }
        if (GameClock.Time < stepAt || (!host && !Net.IsConnectedClient)) return;
        switch (step)
        {
            case 0:
                if (GameClock.Time < Begins) return;
                Walk(s, palms[host ? 1 : 0], host);
                step++;
                stepAt = GameClock.Time + Walks;
                break;
            case 1:
                s.TestMove(Vector2.zero);
                s.TestLook(() => null);
                Debug.Log("NET TRUNKS the " + (host ? "host" : "joiner") + " stands still");
                step++;
                break;
        }
    }

    bool Find(Vector3 site)
    {
        var all = SolidTrunks.Feet("Palm", 100000);
        if (all.Count < 2) return false;
        all.Sort((a, b) => Vector2.Distance(a.at, new Vector2(site.x, site.z)).CompareTo(Vector2.Distance(b.at, new Vector2(site.x, site.z))));
        palms.Clear();
        palms.Add(all[0]);
        palms.Add(all[1]);
        return true;
    }

    static void Walk(Sailor s, SolidTrunks.Round palm, bool host)
    {
        var site = Castaway.Instance.Site;
        var way = palm.at - new Vector2(site.x, site.z);
        way = way.sqrMagnitude > 1e-4f ? way.normalized : Vector2.up;
        var from = palm.at - way * Off;
        s.Strand(new Vector3(from.x, Islands.Instance.HeightAt(from) + 0.05f, from.y), Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg);
        var aim = new Vector3(palm.at.x, palm.bottom + 1.5f, palm.at.y);
        s.TestLook(() => aim);
        s.TestMove(new Vector2(0f, 1f));
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET TRUNKS the {0} walks at the palm at {1:0.0},{2:0.0} (its round {3:0.00} m) from {4:0.0} m off", host ? "host" : "joiner", palm.at.x, palm.at.y, palm.radius, Off));
    }

    void Log(bool host)
    {
        Vector3? joiner = null, hoster = null;
        var mine = Sailor.Mine.transform.position;
        if (host) hoster = mine; else joiner = mine;
        foreach (var other in NetSailor.All)
        {
            if (other == null || other.IsOwner) continue;
            if (host) joiner = other.transform.position; else hoster = other.transform.position;
        }
        string Off(Vector3? p, SolidTrunks.Round r) => p.HasValue ? Vector2.Distance(new Vector2(p.Value.x, p.Value.z), r.at).ToString("0.00", CultureInfo.InvariantCulture) : "-";
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET TRUNKS clock={0:0} {1} has the joiner {2} m from its palm's middle (round {3:0.00}) and the host {4} m from its (round {5:0.00})", System.Math.Round(GameClock.Now), host ? "host" : "joiner", Off(joiner, palms[0]), palms[0].radius, Off(hoster, palms[1]), palms[1].radius));
    }
}
