using System.Globalization;
using UnityEngine;

// A test of hands in the sand seen by both players (B216; tools/make/net.mjs <folder> 90 local sandhands), on both copies (-net-test-sand-hands; NetSession adds it). Both begin wrecked on the starting island. The joiner is set on the dry sand 1.2 m above the sea, sits looking down at it (down at the sand) and digs three handfuls with its left hand, pouring each into a wall to its left; the host stands 3 m off watching it and, with -net-film, pictures it three times. Every second each copy logs a NET SAND line: whether the joiner is down at the sand as this copy sees it, the soft sand's total volume in its own live square, and its deepest and highest sand, read back from the GPU.
public class NetSandHandsTest : NetSteps
{
    protected override string Says => "NET SAND the joiner ";

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-sand-hands", go => go.AddComponent<NetSandHandsTest>());

    public const float Above = 1.2f, From = 20f;

    double nextLog;
    Vector3 spot;
    double startVolume = double.NaN;
    float watchedAt;
    int pictures;

    void Update()
    {
        using var cost = Cost.Of("NetSandHandsTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        if (!InSession || cast == null || s == null || !cast.Begun || cast.Waiting) return;
        bool host = Net.IsServer;
        if (GameClock.Time > From && Due(ref nextLog, EachSecond))
        {
            Log(host);
        }
        if (host)
        {
            WatchTheJoiner(s);
            return;
        }
        if (!Net.IsConnectedClient || GameClock.Time < stepAt) return;
        Dig(s);
    }

    void Dig(Sailor s)
    {
        int cycle = (step - 3) / 6, part = (step - 3) % 6;
        switch (step)
        {
            case 0:
                if (GameClock.Time < From) return;
                if (!FindSand(s, out spot)) { Next(0f, "found no sand"); step = 99; return; }
                var feet = spot + RunPlaces.Uphill(spot) * 0.55f;
                feet.y = RunPlaces.Ground(feet);
                var to = spot - feet;
                s.Strand(feet, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
                s.TestLook(() => spot);
                Next(1f, "is set on the sand looking down at it");
                break;
            case 1:
                s.TestRest();
                Next(2f, "sits");
                break;
            case 2:
                s.TestLook(() => null);
                Next(1f, s.Digging ? "is down at the sand" : "is NOT down at the sand");
                break;
            default:
                if (cycle >= 3)
                {
                    if (step == 3 + 18)
                    {
                        s.TestMove(Vector2.zero);
                        s.TestHands(false, false);
                        Next(0f, "is done digging");
                    }
                    return;
                }
                switch (part)
                {
                    case 0: s.TestHands(true, false); Next(0.4f, "closes its left hand on a handful"); break;
                    case 1: s.TestMove(new Vector2(-1f, 0.2f * (cycle - 1))); Next(0.45f, "carries it left"); break;
                    case 2: s.TestMove(Vector2.zero); Next(0.1f, "stops"); break;
                    case 3: s.TestHands(false, false); Next(1f, "opens it: pours"); break;
                    case 4: s.TestMove(new Vector2(1f, -0.2f * (cycle - 1))); Next(0.45f, "goes back"); break;
                    case 5: s.TestMove(Vector2.zero); Next(0.5f, "rests"); break;
                }
                break;
        }
    }

    void WatchTheJoiner(Sailor s)
    {
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner && step == 0 && GameClock.Time > From + 3f && o.Digging)
            {
                var away = o.Feet + Quaternion.Euler(0f, 60f, 0f) * (s.transform.position - o.Feet).normalized * 3f;
                away.y = RunPlaces.Ground(away);
                var look = o.Feet;
                s.Strand(away, Mathf.Atan2(look.x - away.x, look.z - away.z) * Mathf.Rad2Deg);
                s.TestLook(() => look);
                step = 1;
                watchedAt = GameClock.Time;
                Debug.Log("NET SAND the host stands 3 m off the joiner, watching");
            }
        if (step == 1 && pictures < 3 && GameClock.Time >= watchedAt + 4f + pictures * 4f)
        {
            pictures++;
            RunFilm.Take("host-sees-the-joiner-dig-" + pictures + ".png");
            Debug.Log("NET SAND a picture " + pictures + RunFilm.NoFolder);
        }
    }

    static bool FindSand(Sailor s, out Vector3 at)
    {
        at = Vector3.zero;
        var sea = SeaInScene.Handed;
        var isles = Islands.Instance;
        if (!sea.Here || isles == null) return false;
        var from = s.transform.position;
        for (float r = 2f; r <= 80f; r += 1f)
            for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f;
                var p = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
                p.y = RunPlaces.Ground(p);
                if (Mathf.Abs(p.y - sea.Level - Above) > 0.05f) continue;
                var part = isles.GroundPartAt(new Vector2(p.x, p.z));
                if (part == null || LandLook.SandOn(isles.PlanAt(new Vector2(p.x, p.z)), new Vector2(p.x - part.transform.position.x, p.z - part.transform.position.z), p.y, 0.95f) < 0.6f) continue;
                at = p;
                return true;
            }
        return false;
    }

    void Log(bool host)
    {
        bool digging = false;
        if (host)
        {
            foreach (var o in NetSailor.All)
                if (o != null && !o.IsOwner) digging |= o.Digging;
        }
        else digging = Sailor.Mine != null && Sailor.Mine.Digging;
        var rt = Shader.GetGlobalTexture("_SandPatchTex") as RenderTexture;
        var rect = Shader.GetGlobalVector("_SandPatchRect");
        if (rt == null || rect.w < 0.5f)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SAND clock={0:0} {1}: the joiner {2}, no soft sand here", GameClock.Now, Named(host), digging ? "digging" : "not digging"));
            return;
        }
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGFloat, false, true);
        var was = RenderTexture.active;
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        RenderTexture.active = was;
        var px = tex.GetPixelData<Vector2>(0);
        double sum = 0.0;
        float low = 0f, high = 0f;
        for (int k = 0; k < px.Length; k++)
        {
            sum += px[k].x;
            low = Mathf.Min(low, px[k].x);
            high = Mathf.Max(high, px[k].x);
        }
        Destroy(tex);
        double volume = sum * SandPatchPlan.Texel * SandPatchPlan.Texel;
        if (double.IsNaN(startVolume)) startVolume = volume;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SAND clock={0:0} {1}: the joiner {2}, the sand moved {3:0.0} cm3 deepest {4:0.000} highest {5:0.000}", GameClock.Now, Named(host), digging ? "digging" : "not digging", (volume - startVolume) * 1e6, low, high));
    }
}
