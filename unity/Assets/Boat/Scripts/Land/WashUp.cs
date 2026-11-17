using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Washing up (GLOSSARY: lost, wash up; B11): this machine's player, swimming with no boat near and no shallows near, is lost after LostAfter seconds of it; the view darkens at its edges and the strokes slow from SignFrom; then the screen goes dark, the player goes under, and comes to on the nearest island's beach with nothing, some hours later. The boat stays where it was.
public class WashUp : MonoBehaviour
{
    public const float LostAfter = 90f, SignFrom = 45f, BoatWithin = 60f, ShallowWithin = 150f, ShallowDepth = 1.5f;
    public const float DarkFor = 2f, LightFor = 2f, HoursOn = 3f, AboveSea = 1f, Slowest = 0.5f, ShoreReach = 12000f;

    public static WashUp Instance { get; private set; }

    public float Adrift { get; private set; }
    public bool Washing { get; private set; }
    public float Dark { get; private set; }
    public int Times { get; private set; }
    public Vector3 LostAt { get; private set; }
    public Vector3 CameTo { get; private set; }
    public float LostAtTime { get; private set; } = -1f;
    public float CameToTime { get; private set; } = -1f;
    public bool HourMoved { get; private set; }
    public IslandPlan CameOn { get; private set; }
    public float CameFrom { get; private set; }
    public float Sign => Mathf.InverseLerp(SignFrom, LostAfter, Adrift);

    bool farFromAll;
    float nextLook;
    Texture2D edges;
    static readonly List<IslandPlan> near = new();

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static bool InOpenWater(bool swimming, bool hangingOn, bool aboard) => swimming && !hangingOn && !aboard;

    public static float Tick(float adrift, bool inOpenWater, bool farFromAll, float step) => inOpenWater && farFromAll ? adrift + step : 0f;

    public static bool FarFromAll(float nearestBoat, bool shallowsNear) => nearestBoat > BoatWithin && !shallowsNear;

    public static bool IsLost(float adrift) => adrift >= LostAfter;

    public static float Weariness(float adrift) => Mathf.InverseLerp(SignFrom, LostAfter, adrift);

    public static int Seed => Islands.Instance != null ? Islands.Instance.seed : 1;

    public static float NearestBoat(Vector3 at)
    {
        float best = float.MaxValue;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
        {
            if (b.Stowed || !b.isActiveAndEnabled) continue;
            var d = b.transform.position - at;
            d.y = 0f;
            best = Mathf.Min(best, d.magnitude);
        }
        return best;
    }

    public static bool ShallowsNear(int seed, Vector2 xz, float within = ShallowWithin, float depth = ShallowDepth)
    {
        IslandPlan.Near(seed, xz, within, near);
        foreach (var plan in near)
        {
            if (plan.Height(xz) > -depth) return true;
            for (float r = 25f; r <= within + 0.01f; r += 25f)
            {
                int round = Mathf.Max(8, Mathf.CeilToInt(2f * Mathf.PI * r / 25f));
                for (int k = 0; k < round; k++)
                {
                    float a = k * 2f * Mathf.PI / round;
                    if (plan.Height(xz + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r) > -depth) return true;
                }
            }
        }
        return false;
    }

    public struct Shore
    {
        public Vector3 at;
        public float facing, away;
        public IslandPlan plan;
    }

    public static List<Shore> Shores(int seed, Vector2 from, int bearings = 360)
    {
        var all = new List<IslandPlan>();
        IslandPlan.Near(seed, from, ShoreReach, all);
        all.Sort((a, b) => ((a.centre - from).magnitude - a.half).CompareTo((b.centre - from).magnitude - b.half));
        var found = new List<Shore>();
        float best = float.MaxValue;
        foreach (var plan in all)
        {
            if ((plan.centre - from).magnitude - plan.half * 1.42f > best) continue;
            for (int k = 0; k < bearings; k++)
            {
                float a = k * 2f * Mathf.PI / bearings;
                var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                if (!BeachOn(plan, way, out var at)) continue;
                float away = (at - from).magnitude;
                best = Mathf.Min(best, away);
                found.Add(new Shore { at = new Vector3(at.x, plan.Height(at), at.y), facing = Mathf.Atan2(-way.x, -way.y) * Mathf.Rad2Deg, away = away, plan = plan });
            }
        }
        found.Sort((a, b) => a.away.CompareTo(b.away));
        return found;
    }

    static bool BeachOn(IslandPlan plan, Vector2 way, out Vector2 at)
    {
        at = default;
        float r = plan.half * 1.42f;
        bool Land(float d) => plan.Height(plan.centre + way * d) >= AboveSea;
        while (r > 0f && !(Land(r) && Land(r - 6f) && Land(r - 12f))) r -= 4f;
        if (r <= 0f) return false;
        float sea = r + 4f;
        for (int i = 0; i < 10; i++)
        {
            float mid = (r + sea) * 0.5f;
            if (Land(mid)) r = mid; else sea = mid;
        }
        at = plan.centre + way * r;
        return true;
    }

    void Update()
    {
        using var cost = Cost.Of("WashUp.Update");
        var s = Sailor.Mine;
        if (s == null || Washing) return;
        bool open = InOpenWater(s.Swimming, s.HangingOn != null, s.Aboard);
        if (!open)
        {
            Adrift = 0f;
            farFromAll = false;
            s.Weary = 0f;
            return;
        }
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(1f);
            var p = s.transform.position;
            farFromAll = FarFromAll(NearestBoat(p), ShallowsNear(Seed, new Vector2(p.x, p.z)));
        }
        Adrift = Tick(Adrift, open, farFromAll, GameClock.Step);
        s.Weary = Weariness(Adrift);
        if (IsLost(Adrift)) StartCoroutine(Wash(s));
    }

    IEnumerator Wash(Sailor s)
    {
        Washing = true;
        LostAt = s.transform.position;
        LostAtTime = GameClock.Time;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        Debug.Log(string.Format(inv, "WASHUP lost at ({0:0.0}, {1:0.0}) after {2:0.0} s adrift, at {3:0.0} s of game time", LostAt.x, LostAt.z, Adrift, LostAtTime));
        s.Sinking = true;
        int seed = Seed;
        var from = new Vector2(LostAt.x, LostAt.z);
        var finding = System.Threading.Tasks.Task.Run(() => Shores(seed, from));
        for (float t = 0f; t < DarkFor; t += GameClock.Step)
        {
            Dark = Mathf.Clamp01(t / DarkFor);
            yield return null;
        }
        Dark = 1f;
        finding.Wait();
        var shores = finding.Result;
        s.Sinking = false;
        s.Weary = 0f;
        s.Rested();
        Shore came = default;
        bool any = false;
        foreach (var shore in shores)
        {
            float waited = 0f;
            do
            {
                s.Strand(shore.at + Vector3.up * 0.05f, shore.facing);
                waited += GameClock.Step;
                yield return null;
            }
            while (waited < 30f && !Physics.Raycast(shore.at + Vector3.up * 5f, Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore));
            if (Clear(shore.at)) { came = shore; any = true; break; }
        }
        if (!any && shores.Count > 0) came = shores[0];
        if (shores.Count > 0) s.Strand(came.at + Vector3.up * 0.05f, came.facing);
        CameTo = s.transform.position;
        CameOn = came.plan;
        CameFrom = came.away;
        CameToTime = GameClock.Time;
        HourMoved = MovesTheHour();
        if (HourMoved && Sky.Instance != null) Sky.Instance.ShiftHour(HoursOn);
        Times++;
        Debug.Log(string.Format(inv, "WASHUP came to at ({0:0.0}, {1:0.0}, {2:0.00}) facing {3:0} degrees, {4:0} m from where lost{5}; the hour {6}",
            CameTo.x, CameTo.z, CameTo.y, came.facing, came.away, any ? "" : " (nowhere clear: the nearest)", HourMoved ? "moved on " + HoursOn + " h" : "not moved"));
        Adrift = 0f;
        farFromAll = false;
        for (float t = 0f; t < LightFor; t += GameClock.Step)
        {
            Dark = 1f - Mathf.Clamp01(t / LightFor);
            yield return null;
        }
        Dark = 0f;
        Washing = false;
    }

    static bool Clear(Vector3 feet) => !Physics.CheckCapsule(feet + Vector3.up * 0.45f, feet + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore);

    static bool MovesTheHour()
    {
        var world = NetWorld.Instance;
        if (world == null || !world.IsSpawned) return true;
        if (!world.IsServer) return false;
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner && o.OnBoat != null) return false;
        return true;
    }

    public void Draw()
    {
        float sign = Washing ? (CameToTime >= LostAtTime ? Dark : 1f) : Sign;
        if (sign <= 0f && Dark <= 0f) return;
        edges ??= Edges(64);
        if (sign > 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, sign);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), edges);
        }
        if (Dark > 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, Dark);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
    }

    static Texture2D Edges(int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.25f, Mathf.Sqrt(dx * dx + dy * dy)));
                px[y * size + x] = new Color32(0, 0, 0, (byte)(a * 255f));
            }
        t.SetPixels32(px);
        t.Apply();
        return t;
    }
}
