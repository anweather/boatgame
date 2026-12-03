using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// A test of footprints seen by both players (B94; tools/make/net.mjs <folder> 80 local prints), on both copies (-net-test-prints; NetSession adds it). Both begin wrecked on the starting island. Once the joiner is in it is set on the sand above the waves' reach and walks along the beach for 14 s, then down into the wash and along it for 8 s, then stands still. Once a second of the shared clock each copy logs a NET PRINTS line: how many of the joiner's prints it has, how many the sea has taken, and their places; the tool holds the two against each other.
public class NetPrintsTest : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-prints", go => go.AddComponent<NetPrintsTest>());
    }

    public const float High = 0.9f, Low = 0.1f, HighSeconds = 14f, LowSeconds = 8f;

    float stepAt;
    double nextLog;
    int step;
    float keep;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetPrintsTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        var prints = Footprints.Instance;
        if (Net == null || !Net.IsListening || cast == null || s == null || prints == null || !cast.Begun || cast.Waiting) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            Log(prints, host);
        }
        if (host || !Net.IsConnectedClient || GameClock.Time < stepAt) return;
        switch (step)
        {
            case 0:
                if (GameClock.Time < 20f) return;
                Next(Along(s, High) ? HighSeconds : 0f, "walks along the beach above the waves");
                break;
            case 1:
                Next(Along(s, Low) ? LowSeconds : 0f, "walks along the wash");
                break;
            case 2:
                s.TestMove(Vector2.zero);
                s.TestLook(() => null);
                Next(1f, "stands still");
                break;
        }
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET PRINTS the joiner " + what);
    }

    static float Ground(Vector3 p) => Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(p.x, p.z)) : -100f;

    static Vector3 Uphill(Vector3 p)
    {
        const float e = 0.5f;
        return new Vector3(Ground(p + Vector3.right * e) - Ground(p - Vector3.right * e), 0f, Ground(p + Vector3.forward * e) - Ground(p - Vector3.forward * e)).normalized;
    }

    bool Along(Sailor s, float above)
    {
        var sea = theSea;
        if (!sea.Here) return false;
        var from = s.transform.position;
        Vector3 best = from;
        float nearest = float.MaxValue;
        for (float r = 2f; r <= 80f; r += 2f)
            for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f;
                var p = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
                if (Mathf.Abs(Ground(p) - sea.Level - above) > 0.05f || Uphill(p).sqrMagnitude < 0.5f) continue;
                if (r < nearest) { nearest = r; best = p; }
            }
        if (nearest == float.MaxValue) return false;
        best.y = Ground(best);
        var up = Uphill(best);
        var along = new Vector3(-up.z, 0f, up.x);
        keep = sea.Level + above;
        s.Strand(best, Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg);
        s.TestLook(() =>
        {
            var p = s.transform.position;
            var u = Uphill(p);
            var t = new Vector3(-u.z, 0f, u.x);
            if (Vector3.Dot(t, s.transform.forward) < 0f) t = -t;
            float tooLow = Mathf.Clamp(2f * (keep - Ground(p)), -1f, 1f);
            return p + (t + u * tooLow * 0.5f).normalized * 8f + Vector3.up * 1.5f;
        });
        s.TestMove(new Vector2(0f, 1f));
        return true;
    }

    static void Log(Footprints prints, bool host)
    {
        int joiner = Footprints.Mine;
        if (host)
        {
            joiner = int.MinValue;
            foreach (var other in NetSailor.All) if (other != null && !other.IsOwner) joiner = (int)other.OwnerClientId;
            if (joiner == int.MinValue) return;
        }
        var inv = CultureInfo.InvariantCulture;
        var at = new StringBuilder();
        int kept = 0, taken = 0;
        foreach (var p in prints.Book.prints)
        {
            if (p.walker != joiner) continue;
            if (!float.IsNaN(p.taken)) { taken++; continue; }
            kept++;
            if (at.Length > 0) at.Append(';');
            at.Append(string.Format(inv, "{0:0.00},{1:0.00},{2:0.00},{3}", p.at.x, p.at.y, p.at.z, p.left ? "L" : "R"));
        }
        Debug.Log(string.Format(inv, "NET PRINTS clock={0:0} {1} has {2} of the joiner's prints, {3} being taken; laid here {4}, taken here {5}; at {6}", System.Math.Round(GameClock.Now), host ? "host" : "joiner", kept, taken, prints.Laid, prints.Taken, at.Length > 0 ? at.ToString() : "-"));
    }
}
