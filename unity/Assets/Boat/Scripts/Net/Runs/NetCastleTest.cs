using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// A test of sandcastles seen by both players (B99; tools/make/net.mjs <folder> 70 local castles), on both copies (-net-test-castles; NetSession adds it). Both begin wrecked on the starting island. Once the joiner is in it is set on the sand above the waves' reach, holds its left hand on the sand ahead for 4 s (a mound), takes the mould that lies by the wreck, lets it go looking at the mound (a castle), then walks into the castle (knocked down) and stands. Once a second of the shared clock each copy logs a NET CASTLES line: every heap it has (its id, height, castle or mound) and where the mould is; the tool holds the two against each other.
public class NetCastleTest : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-castles", go => go.AddComponent<NetCastleTest>());
    }

    public const float Above = 0.9f, ScoopSeconds = 4f;

    float stepAt;
    double nextLog;
    int step;
    Vector3 mound;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetCastleTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        var castles = Sandcastles.Instance;
        var things = LooseThings.Instance;
        if (Net == null || !Net.IsListening || cast == null || s == null || castles == null || things == null || !cast.Begun || cast.Waiting) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now + 1.0);
            Log(castles, things, host);
        }
        if (host || !Net.IsConnectedClient || GameClock.Time < stepAt) return;
        switch (step)
        {
            case 0:
                if (GameClock.Time < 20f) return;
                if (!OnTheSand(s)) { Next(0f, "found no sand"); step = 9; return; }
                s.TestLook(() => mound);
                s.TestClose(true);
                Next(ScoopSeconds, "scoops a mound");
                break;
            case 1:
                var mould = things.Find(Moulds.FirstId + Moulds.ByTheWreck);
                if (mould == null || mould.State != LooseState.Free) { Next(0f, "found no mould"); step = 9; return; }
                if (mould.Solid != null) mould.Solid.enabled = false;
                things.TakeLocally(mould, 0);
                NetWorld.Instance.TakeRpc(mould.Id, 0);
                Next(1f, "takes the mould");
                break;
            case 2:
                s.TestLook(() => mound + Vector3.up * SandcastleBook.Tallest);
                s.TestClose(false);
                Next(3f, "lets it go on the mound");
                break;
            case 3:
                s.TestLook(() => mound + Vector3.up * 1.4f);
                s.TestMove(new Vector2(0f, 1f));
                Next(2.5f, "walks into the castle");
                break;
            case 4:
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
        Debug.Log("NET CASTLES the joiner " + what);
    }

    static float Ground(Vector3 p) => Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(p.x, p.z)) : -100f;

    bool OnTheSand(Sailor s)
    {
        var sea = theSea;
        if (!sea.Here) return false;
        var from = s.transform.position;
        for (float r = 2f; r <= 80f; r += 2f)
            for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f;
                var p = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
                if (Mathf.Abs(Ground(p) - sea.Level - Above) > 0.05f) continue;
                const float e = 0.5f;
                var up = new Vector3(Ground(p + Vector3.right * e) - Ground(p - Vector3.right * e), 0f, Ground(p + Vector3.forward * e) - Ground(p - Vector3.forward * e));
                if (up.magnitude > 0.25f || up.sqrMagnitude < 1e-6f) continue;
                var along = new Vector3(-up.z, 0f, up.x).normalized;
                p.y = Ground(p);
                mound = p + along * 1.4f;
                mound.y = Ground(mound);
                s.Strand(p, Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg);
                return true;
            }
        return false;
    }

    static void Log(Sandcastles castles, LooseThings things, bool host)
    {
        var inv = CultureInfo.InvariantCulture;
        var at = new StringBuilder();
        foreach (var h in castles.Book.heaps)
        {
            if (at.Length > 0) at.Append(';');
            at.Append(string.Format(inv, "{0},{1:0.00},{2},{3:0.00},{4:0.00}", h.id, h.height, h.castle ? "castle" : "mound", h.at.x, h.at.z));
        }
        var mould = things.Find(Moulds.FirstId + Moulds.ByTheWreck);
        string where = mould == null ? "none" : string.Format(inv, "{0} {1:0.00},{2:0.00},{3:0.00}", mould.State, mould.transform.position.x, mould.transform.position.y, mould.transform.position.z);
        Debug.Log(string.Format(inv, "NET CASTLES clock={0:0} {1} has {2} heaps: {3}; the mould {4}", System.Math.Round(GameClock.Now), host ? "host" : "joiner", castles.Book.heaps.Count, at.Length > 0 ? at.ToString() : "-", where));
    }
}
