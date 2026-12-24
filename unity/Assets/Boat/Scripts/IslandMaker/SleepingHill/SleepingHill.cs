using System.Collections.Generic;
using UnityEngine;

// The sleeping hill (brief 407): a kind of island known from afar by its flat top and its pale walls: a huge table of old limestone in thick beds, two great steps all round with scree and wood between, gorges cut in from the rim, one corner fallen, and on top valleys that end in holes and a tarn. Rain takes the lime away in the cracks, so it is full of caves and has no brook above its foot: what sinks on top comes out below. Plain arithmetic from a seed and a size, in metres from the island's middle, east and north; of the greatest the south cape is shaped by hand for what lies under it (HillCape).
public enum HillSize { Small, Middle, Great }

public readonly struct HillSink
{
    public readonly Vector2 at;
    public readonly float reach, deep;
    public readonly bool swallows;

    public HillSink(Vector2 at, float reach, float deep, bool swallows)
    {
        this.at = at;
        this.reach = reach;
        this.deep = deep;
        this.swallows = swallows;
    }
}

public sealed class HillValley
{
    public Vector2[] line;
    public float deep, half;
    public int sink;
}

public readonly struct HillSpring
{
    public readonly Vector2 at, toSea;
    public readonly int sink;

    public HillSpring(Vector2 at, Vector2 toSea, int sink)
    {
        this.at = at;
        this.toSea = toSea;
        this.sink = sink;
    }
}

public sealed partial class SleepingHill
{
    public const float Bed = 34f, BeachHigh = 0.35f, BeachRise = 0.05f, SeaBed = -34f, Bucket = 160f, LakeRim = 46f;

    public const float WallFrom = 158f, FootHigh = 46f, FirstFall = 0.29f, SecondFall = 0.5f, CutAt = -0.4f, ProwAt = 0.84f, TowerAt = 0.95f, TowerFoot = 175f;
    static readonly float[] FromShore = { 0f, 40f, WallFrom, 200f, 340f, 376f, 470f, 512f, 640f, 800f, 4000f };
    static readonly float[] Heights = { 0f, 0.012f, 0.05f, 0.35f, 0.43f, 0.65f, 0.7f, 0.965f, 0.985f, 1f, 1f };
    static readonly float[] Sheer = { 0f, 0.012f, 0.05f, 0.56f, 0.6f, 0.63f, 0.66f, 0.965f, 0.985f, 1f, 1f };

    public readonly int seed;
    public readonly HillSize size;
    public readonly HillCape cape;
    public readonly float halfLong, halfWide, peak, turn, reach;
    public readonly Vector2 middle;
    public readonly Vector2 lake;
    public readonly float lakeLong, lakeWide, lakeTurn, lakeLevel;
    public readonly List<HillSink> sinks = new();
    public readonly List<HillValley> valleys = new();
    public readonly List<HillSpring> springs = new();
    public readonly List<(Vector3 from, Vector3 to)> falls = new();
    readonly Dictionary<long, List<int>> near = new(), nearValleys = new();
    readonly float cos, sin, head, drawn;
    readonly Vector2 fell;
    public readonly Vector2 tower;
    public readonly float towerHigh;

    public SleepingHill(int seed, HillSize size)
    {
        this.seed = seed;
        this.size = size;
        bool great = size == HillSize.Great;
        float share = U(1);
        (halfLong, halfWide, peak) = size switch
        {
            HillSize.Great => (2480f, 1640f, 1050f),
            HillSize.Middle => (Mathf.Lerp(1560f, 1850f, share), Mathf.Lerp(1110f, 1240f, U(2)), Mathf.Lerp(520f, 600f, U(3))),
            _ => (Mathf.Lerp(1020f, 1220f, share), Mathf.Lerp(850f, 930f, U(2)), Mathf.Lerp(350f, 420f, U(3))),
        };
        drawn = great ? 1f : size == HillSize.Middle ? 0.8f : 0.6f;
        turn = great ? 0.06f : (U(4) - 0.5f) * Mathf.PI;
        head = U(5) < 0.5f ? -1f : 1f;
        tower = new Vector2(head * TowerAt * halfLong, 0f);
        towerHigh = 0.47f * peak;
        fell = new Vector2(-head * 0.8f, U(11) < 0.5f && !great ? -0.6f : 0.6f);
        cos = Mathf.Cos(turn);
        sin = Mathf.Sin(turn);
        cape = great ? new HillCape() : null;
        middle = great ? new Vector2(0f, 330f) : Vector2.zero;
        reach = great ? 2920f : halfLong * 1.14f + 130f;
        float along = (U(6) - 0.5f) * 0.5f * halfLong, across = (U(7) - 0.5f) * 0.2f * halfWide;
        lake = middle + Turned(new Vector2(along, across));
        lakeLong = halfLong * Mathf.Lerp(0.085f, 0.12f, U(8));
        lakeWide = lakeLong * Mathf.Lerp(0.45f, 0.7f, U(9));
        lakeTurn = turn + (U(10) - 0.5f) * 0.9f;
        lakeLevel = Mathf.Round((Plain(lake, out _) - 11f) * 4f) * 0.25f;
        Sinks();
        Valleys();
        sinks.RemoveAll(s => !s.swallows && valleys.Exists(v => Off(v.line, s.at, out _) < v.half + s.reach * 1.7f));
        for (int k = 0; k < sinks.Count; k++) Into(near, k, sinks[k].at, sinks[k].reach * 1.4f);
        Springs();
        Falls();
    }

    float U(int k) => Seeded.Unit(seed, 407, k);

    Vector2 Turned(Vector2 q) => new(q.x * cos - q.y * sin, q.x * sin + q.y * cos);

    Vector2 Straight(Vector2 p) => new((p.x - middle.x) * cos + (p.y - middle.y) * sin, (p.y - middle.y) * cos - (p.x - middle.x) * sin);

    public static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static readonly Vector2[] Ways = AllWays();

    static Vector2[] AllWays()
    {
        var ways = new Vector2[64];
        for (int k = 0; k < ways.Length; k++) ways[k] = new Vector2(Mathf.Cos(k * Mathf.PI / 32f + 0.05f), Mathf.Sin(k * Mathf.PI / 32f + 0.05f));
        return ways;
    }

    public float Grain(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), s = seed * 31 + salt * 7919;
        float u = x - i, v = y - j;
        float At(int a, int b)
        {
            var way = Ways[Mathf.Min(63, (int)(Seeded.Grain(s, i + a, j + b) * 64f))];
            return way.x * (u - a) + way.y * (v - b);
        }
        float su = u * u * u * (u * (u * 6f - 15f) + 10f), sv = v * v * v * (v * (v * 6f - 15f) + 10f);
        return Mathf.Clamp(1.6f * Mathf.Lerp(Mathf.Lerp(At(0, 0), At(1, 0), su), Mathf.Lerp(At(0, 1), At(1, 1), su), sv), -1f, 1f);
    }

    public float Grain(Vector2 p, float across, int salt) => Grain(p.x / across + salt * 0.37f, p.y / across + salt * 0.71f, salt);

    public float Rough(Vector2 p, float across, int turns, int salt)
    {
        float sum = 0f, share = 1f, whole = 0f;
        for (int k = 0; k < turns; k++)
        {
            sum += share * Grain(p, across, salt + k);
            whole += share;
            share *= 0.5f;
            across *= 0.47f;
        }
        return sum / whole;
    }

    float Round(Vector2 q) => Mathf.Pow(Mathf.Pow(Mathf.Abs(q.x) / halfLong, 2.3f) + Mathf.Pow(Mathf.Abs(q.y) / halfWide, 2.3f), 1f / 2.3f);

    float OwnInland(Vector2 p)
    {
        var q = Straight(p);
        float a = Mathf.Abs(q.x) / halfLong, b = Mathf.Abs(q.y) / halfWide, round = Round(q), off = q.magnitude;
        if (round < 0.05f) return halfWide * (1f - round);
        float edge = off / round, toShore = edge - off, slant = Mathf.Lerp(1f, halfWide / halfLong, Eased(0.5f, 1f, a * a / Mathf.Max(a * a + b * b, 1e-4f)) * 0.25f);
        var way = q / off;
        float bends = 0.1f * Grain(way.x * 1.6f, way.y * 1.6f, 11) + 0.055f * Grain(way.x * 4.3f, way.y * 4.3f, 12);
        float bays = 62f * Grain(p, 420f, 13) + 24f * Grain(p, 130f, 14) + 8f * Grain(p, 41f, 15);
        float land = toShore * slant + edge * bends + bays * (1f - Eased(120f, 700f, Mathf.Abs(toShore)));
        return Mathf.Max(land, TowerFoot * drawn - (q - tower).magnitude + 0.3f * bays);
    }

    public float Inland(Vector2 p)
    {
        float own = OwnInland(p);
        return cape == null || !cape.Near(p) ? own : cape.Joined(p, own, this);
    }

    public float CliffShare(Vector2 p)
    {
        var q = Straight(p);
        float off = Mathf.Max(q.magnitude, 1f);
        float share = Eased(-0.3f, 0.34f, Grain(q.x / off * 2.6f, q.y / off * 2.6f, 21) + 0.35f * Grain(q.x / off * 8f, q.y / off * 8f, 22) + 0.05f);
        return cape == null ? share : cape.Cliffs(p, share);
    }

    static float Profile(float off, float[] heights)
    {
        int k = 1;
        while (k < FromShore.Length - 1 && off > FromShore[k]) k++;
        float from = FromShore[k - 1], to = FromShore[k], t = Mathf.Clamp01((off - from) / (to - from));
        float Slope(int i) => i <= 0 ? heights[1] / FromShore[1] : i >= FromShore.Length - 1 ? 0f : Lesser((heights[i] - heights[i - 1]) / (FromShore[i] - FromShore[i - 1]), (heights[i + 1] - heights[i]) / (FromShore[i + 1] - FromShore[i]));
        float a = Slope(k - 1) * (to - from), b = Slope(k) * (to - from), t2 = t * t, t3 = t2 * t;
        return heights[k - 1] * (2f * t3 - 3f * t2 + 1f) + a * (t3 - 2f * t2 + t) + heights[k] * (3f * t2 - 2f * t3) + b * (t3 - t2);
    }

    static float Lesser(float a, float b) => a + b <= 0f ? 0f : 2f * a * b / (a + b);

    float Plain(Vector2 p, out float inland)
    {
        inland = Inland(p);
        if (inland <= 0f) return inland;
        var q = Straight(p);
        float own = cape == null || !cape.Near(p) ? inland : Mathf.Max(0f, Mathf.Min(inland, OwnInland(p)));
        float off = own + (40f * Grain(p, 620f, 31) + 16f * Grain(p, 170f, 37)) * Eased(60f, 260f, own);
        off = Mathf.Min(off, Mathf.Max(WallFrom + (ProwAt * halfLong - q.x * head) * 0.87f - Mathf.Abs(q.y) * 0.5f, 118f));
        bool walled = off > 90f && off < 720f;
        float great = walled ? Broken(p, 150f * drawn, 47) : 0f, less = walled ? Broken(p, 52f * drawn, 48) : 0f;
        off += (30f * great + 13f * less) * drawn * Eased(110f, 170f, off) * (1f - Eased(520f, 700f, off));
        off = Mathf.Min(off, WallFrom) + Mathf.Max(0f, off - WallFrom) / drawn;
        float foot = Eased(40f, 220f, off), top = Eased(512f, 800f, off);
        var round = q / Mathf.Max(Round(q), 0.3f);
        float cut = Mathf.Max(0f, off - Gorge(q, own, off)), sheer = Eased(-0.3f, 0.35f, Grain(round, 1250f, 45)), fans = Eased(0.12f, 0.5f, Grain(round, 520f, 46));
        float walls = Mathf.Lerp(Profile(cut, Heights), Profile(cut, Sheer), sheer), rubble = Mathf.Lerp(0.05f, 1f, Eased(120f, 800f, off)) + 0.02f * Grain(p, 60f, 40) + 0.03f * Grain(p, 150f, 41);
        float h = peak * Mathf.Lerp(walls, Mathf.Min(walls + 0.06f, rubble), Eased(0.8f, 0.97f, Vector2.Dot(q.normalized, fell)) * Eased(140f, 260f, off) * (1f - Eased(560f, 780f, off)));
        h = Mathf.Min(h, peak * (Lies(q, p) - 0.028f * (0.5f + 0.5f * less) * Eased(400f, 470f, off) * (1f - Eased(540f, 640f, off))));
        h = Mathf.Max(h, FootHigh * Mathf.Clamp01(off / WallFrom));
        h = Mathf.Max(h, fans * Mathf.Min(0.2f * peak, 0.78f * Mathf.Max(0f, off - 40f)));
        if (off > 90f && off < 260f) h += 7f * Mathf.Max(0f, Broken(p, 21f, 49)) * Eased(90f, 130f, off) * (1f - Eased(190f, 260f, off));
        h = Mathf.Max(h, Tower(q, p));
        h += 6f * Grain(p, 260f, 35) * top + 5f * Grain(p, 88f, 36) * foot;
        return h;
    }

    public float Lies(Vector2 q, Vector2 p)
    {
        float along = q.x * head / halfLong + 0.012f * Grain(p, 210f, 50);
        return 1f - 0.11f * Eased(FirstFall, FirstFall + 0.018f, along) - 0.12f * Eased(SecondFall, SecondFall + 0.018f, along) - Mathf.Max(0.17f * CutDeep(q, p), 0.12f * EndCutDeep(q, p));
    }

    float CutDeep(Vector2 q, Vector2 p) => 1f - Eased(0.012f, 0.085f, Mathf.Abs(q.x * head / halfLong - CutAt - 0.05f * Grain(p, 900f, 53)));

    float EndCutDeep(Vector2 q, Vector2 p) => 1f - Eased(0.015f, 0.1f, Mathf.Abs(q.y / halfWide - 0.42f - 0.06f * Grain(p, 900f, 55)));

    float Tower(Vector2 q, Vector2 p)
    {
        float off = (q - tower).magnitude / drawn;
        if (off > TowerFoot) return 0f;
        off += 9f * Broken(p, 44f * drawn, 54) * Eased(20f, 45f, off);
        float share = off < 72f ? Mathf.Lerp(1f, 0.6f, Eased(46f, 62f, off)) : Mathf.Lerp(0.57f, 0.13f, Eased(74f, 98f, off));
        return towerHigh * share * (1f - Eased(100f, TowerFoot, off));
    }

    float Broken(Vector2 p, float across, int salt)
    {
        float x = p.x / across, y = p.y / across, least = float.MaxValue, own = 0f;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), s = seed * 31 + salt * 7919;
        for (int b = j - 1; b <= j + 1; b++)
            for (int a = i - 1; a <= i + 1; a++)
            {
                float dx = a + 0.15f + 0.7f * Seeded.Grain(s, a, b) - x, dy = b + 0.15f + 0.7f * Seeded.Grain(s + 1, a, b) - y, off = dx * dx + dy * dy;
                if (off < least) (least, own) = (off, Seeded.Grain(s + 2, a, b) * 2f - 1f);
            }
        return own;
    }

    float Gorge(Vector2 q, float own, float off)
    {
        var way = q / Mathf.Max(Round(q), 0.3f);
        float ribs = Mathf.Abs(Grain(way.x / 900f + own / 2600f, way.y / 900f - own / 3100f, 33));
        return 330f * (1f - Eased(0.01f, 0.085f, ribs)) * Eased(-0.25f, 0.15f, Grain(way.x / 1500f, way.y / 1500f, 39)) * Eased(150f, 330f, off) * (1f - Eased(620f, 960f, off));
    }

    public float Stepped(Vector2 p, float h, float inland)
    {
        float grows = Eased(26f, 60f, h) * (1f - Eased(0.86f, 0.98f, h / peak));
        if (grows <= 0f) return h;
        float drift = 9f * Grain(p, 700f, 41) + 3f * Grain(p, 120f, 42), at = (h + drift) / Bed, bed = Mathf.Floor(at), t = at - bed;
        float hard = 0.35f + 0.65f * Seeded.Grain(seed * 31 + 43, (int)bed, 5), broken = Mathf.Clamp01(0.55f + 1.1f * Grain(p, 210f, 44));
        float face = Mathf.Lerp(0.72f, 0.88f, hard), lifted = t < face ? t * 0.52f : Mathf.Lerp(face * 0.52f, 1f, Eased(face, 1f, t));
        return Mathf.Lerp(h, (bed + lifted) * Bed - drift, grows * hard * broken * 0.72f);
    }

    public float LakeOff(Vector2 p)
    {
        float c = Mathf.Cos(lakeTurn), s = Mathf.Sin(lakeTurn), dx = p.x - lake.x, dy = p.y - lake.y;
        float a = (dx * c + dy * s) / lakeLong, b = (dy * c - dx * s) / lakeWide, round = Mathf.Sqrt(a * a + b * b);
        return (round - 1f) * lakeWide + 14f * Grain(p, 90f, 51) + 5f * Grain(p, 31f, 52);
    }

    public bool InLake(Vector2 p) => LakeOff(p) < 0f;

    float Whole(Vector2 p, out float inland)
    {
        float h = Plain(p, out inland);
        if (inland <= 0f) return h;
        if (cape != null && cape.Near(p)) h = cape.Raised(p, h, inland, this);
        return Stepped(p, h, inland);
    }

    public float Height(Vector2 p) => Height(p, out _);

    public float Height(Vector2 p, out float inland)
    {
        float h = Whole(p, out inland);
        if (inland <= 0f) return Under(p, inland);
        float cliff = CliffShare(p);
        h -= Worn(p);
        float off = LakeOff(p);
        if (off < LakeRim * 2f) h = Mathf.Max(lakeLevel + 0.4f - Mathf.Max(0f, off - LakeRim), Mathf.Lerp(Mathf.Min(h, lakeLevel + 0.4f + 0.07f * Mathf.Max(0f, off)), h, Eased(0f, LakeRim, off)));
        if (off < 0f) h = lakeLevel;
        if (inland < 150f)
        {
            float beach = BeachHigh + BeachRise * inland + 0.32f * Mathf.Max(0f, inland - 30f);
            float wall = (17f + 26f * (0.5f + 0.5f * Grain(p, 240f, 61))) * Eased(0f, 9f, inland + 2.4f * Grain(p, 17f, 62));
            if (cape != null && cape.Near(p)) wall = Mathf.Min(wall, cape.RimMost(p, this));
            float soft = Mathf.Min(h, beach), hard = Mathf.Max(h, wall * (1f - Eased(40f, 150f, inland)));
            h = Mathf.Lerp(soft, hard, cliff);
        }
        h = Mathf.Max(h, 0.25f);
        return cape == null ? h : cape.Pinned(p, h, inland);
    }

    float Under(Vector2 p, float inland)
    {
        float cliff = CliffShare(p), out_ = -inland, soft = 0.2f + 0.045f * out_ + 0.07f * Mathf.Max(0f, out_ - 90f), hard = 5f + 0.32f * out_;
        float h = -Mathf.Min(-SeaBed, Mathf.Lerp(soft, hard * Eased(0f, 7f, out_), cliff));
        return cape == null ? h : cape.Pinned(p, h, inland);
    }

    public float Slope(Vector2 p, float across = 8f)
    {
        float x = Height(p + new Vector2(across, 0f)) - Height(p - new Vector2(across, 0f)), y = Height(p + new Vector2(0f, across)) - Height(p - new Vector2(0f, across));
        return Mathf.Sqrt(x * x + y * y) / (2f * across);
    }
}
