using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Washing up (GLOSSARY: lost, wash up; B11): this machine's player, swimming with no boat near and no shallows near, is lost after LostAfter seconds of it; the view darkens at its edges and the strokes slow from SignFrom; then the screen goes dark, the player goes under, and comes to on the nearest island's beach, some hours later, with half of what they held strewn along it (Strewn) and empty hands. The boat stays where it was. Knocked down in the water with no boat near (a lightning charm's charge, X24, Lose), they wash up at once.
public class WashUp : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float LostAfter = WashUpPlan.LostAfter, SignFrom = WashUpPlan.SignFrom, BoatWithin = WashUpPlan.BoatWithin, ShallowWithin = WashUpPlan.ShallowWithin, ShallowDepth = WashUpPlan.ShallowDepth;
    public const float DarkFor = WashUpPlan.DarkFor, LightFor = WashUpPlan.LightFor, HoursOn = WashUpPlan.HoursOn, AboveSea = WashUpPlan.AboveSea, Slowest = WashUpPlan.Slowest, ShoreReach = WashUpPlan.ShoreReach;

    public static WashUp Instance { get; private set; }

    public float Adrift { get; private set; }
    public bool Washing { get; private set; }
    public float Dark { get; private set; }
    public int Times { get; private set; }
    public Vector3 LostAt { get; private set; }
    const float EdgesFirst = 1.6f;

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

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static bool InOpenWater(bool swimming, bool hangingOn, bool aboard) => WashUpPlan.InOpenWater(swimming, hangingOn, aboard);

    public static float Tick(float adrift, bool inOpenWater, bool farFromAll, float step) => WashUpPlan.Tick(adrift, inOpenWater, farFromAll, step);

    public static bool FarFromAll(float nearestBoat, bool shallowsNear) => WashUpPlan.FarFromAll(nearestBoat, shallowsNear);

    public static bool IsLost(float adrift) => WashUpPlan.IsLost(adrift);

    public static float Weariness(float adrift) => WashUpPlan.Weariness(adrift);

    public static int Seed => Islands.Instance != null ? Islands.Instance.seed : 1;

    public static float NearestBoat(Vector3 at)
    {
        float best = float.MaxValue;
        foreach (var b in LandFaces.BoatsHere)
        {
            if (b.Stowed || !b.isActiveAndEnabled) continue;
            var d = b.transform.position - at;
            d.y = 0f;
            best = Mathf.Min(best, d.magnitude);
        }
        return best;
    }

    public static bool ShallowsNear(int seed, Vector2 xz, float within = ShallowWithin, float depth = ShallowDepth) => WashUpPlan.ShallowsNear(seed, xz, within, depth);

    public static float Reach { get => WashUpPlan.Reach; set => WashUpPlan.Reach = value; }

    public static List<WashUpPlan.Shore> ShoresOrHome(int seed, Vector2 from, out bool home) => WashUpPlan.ShoresOrHome(seed, from, out home);

    public static List<WashUpPlan.Shore> OrHome(int seed, List<WashUpPlan.Shore> found, out bool home) => WashUpPlan.OrHome(seed, found, out home);

    public static List<WashUpPlan.Shore> Shores(int seed, Vector2 from, int bearings = 360, float reach = ShoreReach) => WashUpPlan.Shores(seed, from, bearings, reach);

    void Update()
    {
        using var cost = Cost.Of("WashUp.Update");
        var s = LandCrew.Mine;
        if (s == null || Washing) return;
        bool open = InOpenWater(s.Swimming, s.Hanging, s.Aboard);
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

    public bool Lose((Vector3 at, float facing)? to = null)
    {
        var s = LandCrew.Mine;
        if (s == null || Washing) return false;
        StartCoroutine(Wash(s, to));
        return true;
    }

    public void BreaksOff()
    {
        if (!Washing) return;
        StopAllCoroutines();
        if (LandCrew.Mine is { } s) (s.Sinking, s.Weary) = (false, 0f);
        (Adrift, Dark, farFromAll, Washing) = (0f, 0f, false, false);
    }

    IEnumerator Wash(ILandCrew s, (Vector3 at, float facing)? to = null)
    {
        Washing = true;
        LostAt = s.transform.position;
        LostAtTime = GameClock.Time;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        Debug.Log(string.Format(inv, "WASHUP lost at ({0:0.0}, {1:0.0}) after {2:0.0} s adrift, at {3:0.0} s of game time", LostAt.x, LostAt.z, Adrift, LostAtTime));
        s.Sinking = true;
        int seed = Seed;
        var from = new Vector2(LostAt.x, LostAt.z);
        bool home = false;
        var finding = System.Threading.Tasks.Task.Run(() => ShoresOrHome(seed, from, out home));
        for (float t = 0f; t < DarkFor; t += GameClock.Step)
        {
            Dark = Mathf.Clamp01(t / DarkFor);
            yield return null;
        }
        Dark = 1f;
        finding.Wait();
        var shores = finding.Result;
        if (to is { } chosen) shores = new List<WashUpPlan.Shore> { new() { at = chosen.at, facing = chosen.facing, plan = shores.Count > 0 ? shores[0].plan : null, away = Vector3.Distance(chosen.at, LostAt) } };
        s.Sinking = false;
        s.Weary = 0f;
        s.Rested();
        WashUpPlan.Shore came = default;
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
        Ashore(CameTo);
        HourMoved = to == null && MovesTheHour();
        if (HourMoved && theSky.Here) theSky.ShiftHour(HoursOn);
        Times++;
        Debug.Log(string.Format(inv, "WASHUP came to at ({0:0.0}, {1:0.0}, {2:0.00}) facing {3:0} degrees, {4:0} m from where lost{5}; the hour {6}",
            CameTo.x, CameTo.z, CameTo.y, came.facing, came.away, (any ? "" : " (nowhere clear: the nearest)") + (home ? " (no shore within reach: the home island's beach)" : ""), HourMoved ? "moved on " + HoursOn + " h" : "not moved"));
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

    static void Ashore(Vector3 cameTo)
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        if (LooseThings.Keeper)
        {
            things.WashAshore(LooseThings.Me, cameTo);
            return;
        }
        things.LetGoOfAll();
        if (VillageMast.Instance != null) VillageMast.Instance.Release();
        Shared.Send.WashedUp(cameTo);
    }

    static bool Clear(Vector3 feet) => !Physics.CheckCapsule(feet + Vector3.up * 0.45f, feet + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore);

    static bool MovesTheHour()
    {
        if (!Shared.Joined) return true;
        if (!Shared.Send.Host) return false;
        foreach (var o in Crews.Shared)
            if (Crews.Alive(o) && !o.IsOwner && o.Deck != null) return false;
        return true;
    }

    public void Draw(float eyesShut, float asleep, Color lids)
    {
        Lids(asleep, lids);
        float sign = Mathf.Max(Washing ? (CameToTime >= LostAtTime ? Dark : 1f) : Sign, Mathf.Clamp01(eyesShut * EdgesFirst)), dark = Mathf.Max(Dark, eyesShut);
        if (sign <= 0f && dark <= 0f) return;
        edges ??= Edges(64);
        if (sign > 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, sign);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), edges);
        }
        if (dark > 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, dark);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
    }

    void Lids(float shut, Color colour)
    {
        if (shut <= 0f) return;
        edges ??= Edges(64);
        var whole = new Rect(0, 0, Screen.width, Screen.height);
        GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(shut * EdgesFirst) * (1f - shut));
        GUI.DrawTexture(whole, edges);
        GUI.color = new Color(colour.r, colour.g, colour.b, shut);
        GUI.DrawTexture(whole, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    static Texture2D Edges(int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var px = WashUpPlan.Edges(size);
        t.SetPixels32(px);
        t.Apply();
        return t;
    }
}
