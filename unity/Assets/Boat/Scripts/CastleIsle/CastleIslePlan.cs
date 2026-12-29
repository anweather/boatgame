using System.Collections.Generic;
using UnityEngine;

// Where people settled on the castle island and why (#1823), laid on the worn land: the places, each level at its own height, and the ways between them. Every place says why it lies there; a way joins two places, so nothing ends nowhere. Metres, x east, y north.
public sealed class CastleIslePlan
{
    public sealed class Place
    {
        public string name, why;
        public Vector2 at;
        public float radius, high;
    }

    public sealed class Plot
    {
        public Vector2 at;
        public float degrees, halfX, halfZ, high;
        public int seed;
        public bool retainer;

        public float Off(Vector2 p)
        {
            float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad), x = p.x - at.x, y = p.y - at.y;
            var d = new Vector2(Mathf.Abs(x * c + y * s) - halfX, Mathf.Abs(y * c - x * s) - halfZ);
            return Mathf.Max(d.x, d.y) > 0f ? new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude : Mathf.Max(d.x, d.y);
        }
    }

    public const float Low = -1.9f, CourtHigh = 42f;
    public static readonly Vector2 SeaGate = new(-113f, -314f), Keep = new(66f, -36f);
    public static readonly Vector2 CourtMin = new(31f, -70f), CourtMax = new(97f, -2f);

    public readonly List<Place> places = new();
    public readonly List<CastleIsleWay> ways = new();
    public readonly List<Plot> plots = new();

    readonly CastleIsleWorn worn;

    public CastleIslePlan(CastleIsleWorn worn)
    {
        this.worn = worn;
        Put("the landing", -76, -226, 7, 1.7f, "the one sheltered beach, and boats lie in the lee of both headlands");
        Put("the square", -62, -198, 9, 4.0f, "the landing, the village and both ways up meet here");
        Put("the shrine", -204, 62, 13, worn.Height(new Vector2(-204, 62)) - 1.5f, "the mountain's shrine, on the ridge's shoulder where the sea gate, the bay and the summit lie in one line");
        Put("the temple", -168, -34, 13, worn.Height(new Vector2(-168, -34)) + 2.6f, "at the forest's edge, over the fields that feed it");
        Put("the pond", -41, 22, 21, CastlePond.High, "the village's old warming pond: the spring's cold water stands in the sun here before it goes to the rice");
        Put("the gate court", 21, -30, 8, CourtHigh - 3.2f, "before the castle's gatehouse");
        Put("the court", 64, -36, 0, CourtHigh, "the spur's end: steep on three sides, near the village, over the bay");
        Put("the back gate", 103, -14, 5, CourtHigh, "the castle's way out to the mountain");
        Put("the lookout", -30, 172, 7, worn.Height(new Vector2(-30, 172)) - 1f, "the ridge's top, where the whole island is seen");
        Put("the tea room", -79, 37, 8, CastlePond.High + 1.2f, "over the pond's quiet end, toward the castle and its reflection");

        Lay("the landing way", "the landing", "the square", 2.2f, 0.12f, "from the boats up to the square");
        Lay("the low way", "the square", "the pond", 1.5f, 0.17f, "the old way to the spring, along the water and the rice", -77, -182, -90, -160, -91, -128, -82, -96, -80, -62, -68, -30, -62, -4, -60, 14);
        Lay("the high way", "the square", "the shrine", 1.5f, 0.3f, "the pilgrims' steep way, a gate given for every wish granted", -112, -190, -160, -181, -190, -146, -189, -76, -203, -18);
        Lay("the village street", "the square", "the gate court", 2f, 0.2f, "from the boats to the lord's gate, the craftsmen below and his men above", -36, -182, -10, -158, 0, -126);
        Lay("the pond's shore", "the pond", "the gate court", 1.6f, 0.29f, "from the pond's bridges to the castle", -19, 16);
        Lay("the cherry way", "the pond", "the shrine", 1.5f, 0.27f, "the pilgrims' way: each gave the mountain a cherry tree", -36, 45, -66, 60);
        Lay("the tea path", "the pond", "the tea room", 1f, 0.2f, "to the tea room", -62, 30);
        Lay("the tea path up", "the tea room", "the cherry way", 1f, 0.3f, "from the tea room on to the shrine", -58, 50);
        Lay("the temple way", "the high way", "the temple", 1.3f, 0.3f, "from the gates to the temple");
        Lay("the channel path", "the temple", "the pond", 1.2f, 0.16f, "beside the channel that waters the top field; whoever opens the notches walks it", -61, 20);
        Lay("the ridge way", "the shrine", "the lookout", 1.1f, 0.34f, "the monks' round of the ridge");
        Lay("the mountain way", "the lookout", "the back gate", 1.1f, 0.4f, "and down again to the castle's back gate");
        Plots();
    }

    void Plots()
    {
        var street = Way("the village street");
        for (int k = 14; k < street.at.Length - 12; k++)
        {
            if (k is 98 or 99) continue;
            bool retainer = k >= 100;
            foreach (int side in new[] { 1, -1 })
            {
                var p = Beside(street, k, side, retainer);
                if (Free(p, street)) plots.Add(p);
            }
        }
    }

    Plot Beside(CastleIsleWay street, int k, int side, bool retainer)
    {
        var left = street.Left(k) * side;
        float a = retainer ? 7.6f : 3.2f + 0.9f * Seeded.Unit(CastleIsleRock.Seed, k, 221), b = retainer ? 7.4f : 3.4f;
        return new Plot { at = street.at[k] + left * (street.half + Gap(retainer) + b), degrees = Mathf.Atan2(left.y, left.x) * Mathf.Rad2Deg - 90f, halfX = a, halfZ = b, high = street.high[k] + 0.05f, seed = 2 * k + (side + 1) / 2, retainer = retainer };
    }

    static float Gap(bool retainer) => retainer ? 1.3f : 1.75f;

    bool Free(Plot p, CastleIsleWay street)
    {
        float c = Mathf.Cos(p.degrees * Mathf.Deg2Rad), s = Mathf.Sin(p.degrees * Mathf.Deg2Rad);
        for (int k = 0; k < 25; k++)
        {
            float x = (k % 5 - 2) * p.halfX * 0.5f, y = (k / 5 - 2) * p.halfZ * 0.5f;
            var q = p.at + new Vector2(x * c - y * s, x * s + y * c);
            if (Mathf.Abs(worn.Height(q) - p.high) > (p.retainer ? 6.5f : 4.5f) || worn.Height(q) < 1.2f || !Open(q, p, street)) return false;
        }
        return true;
    }

    bool Open(Vector2 q, Plot p, CastleIsleWay street)
    {
        if (q.x > CourtMin.x - 12f && q.y > CourtMin.y - 12f) return false;
        foreach (var w in ways) if (w.Off(q, out _) < w.half + (w == street ? Gap(p.retainer) - 0.6f : 1.2f)) return false;
        foreach (var o in plots) if (o.Off(q) < 1f) return false;
        foreach (var o in places) if ((o.at - q).magnitude < o.radius + 0.5f) return false;
        return worn.FromStreams(q, 40) >= 3f;
    }

    void Put(string name, float x, float y, float radius, float high, string why) => places.Add(new Place { name = name, at = new Vector2(x, y), radius = radius, high = high, why = why });

    void Lay(string name, string from, string to, float half, float steepest, string why, params float[] xy)
    {
        var through = new List<Vector2>();
        for (int k = 0; k < xy.Length; k += 2) through.Add(new Vector2(xy[k], xy[k + 1]));
        bool drawn = xy.Length > 12, shore = from == "the pond";
        if (!shore) through.Insert(0, Start(from, through.Count > 0 ? through[0] : (Of(to) ?? Of(from)).at));
        if (to != "the pond") through.Add(Start(to, through[^1]));
        if (!drawn)
        {
            var whole = new List<Vector2>();
            for (int k = 1; k < through.Count; k++)
            {
                var part = CastleIsleRoute.Find(worn, through[k - 1], through[k], Level(through[k - 1], name, true), Level(through[k], name, true), steepest, p => Dear(p, through[0], through[^1]));
                if (k > 1) part.RemoveAt(0);
                whole.AddRange(part);
            }
            through = CastleIsleRoute.Eased(whole);
        }
        var w = new CastleIsleWay(name, from, to, half, steepest, why, through.ToArray());
        w.Climb(worn.Height, Met(from, w.at[0], name), Met(to, w.at[^1], name), 1.6f, Pad(from), Pad(to));
        ways.Add(w);
    }

    float Met(string name, Vector2 p, string own)
    {
        if (Way(name) is not { } w) return Level(p, own, false);
        w.Off(p, out float s);
        return w.HighAt(s);
    }

    float Pad(string name) => name != "the pond" && Of(name) is { } q ? Mathf.Min(q.radius - 1f, 4f) : 0f;

    Vector2 Start(string name, Vector2 other)
    {
        var w = Way(name);
        if (w == null) return Of(name).at;
        int best = 0;
        for (int k = 0; k < w.at.Length; k++) if (Far(k) < Far(best)) best = k;
        return w.at[best];
        float Far(int k) => (w.at[k] - other).magnitude + 2f * Mathf.Abs(w.high[k] - worn.Height(other)) * (name == "the cherry way" ? 0f : 1f);
    }

    float Dear(Vector2 p, Vector2 from, Vector2 to)
    {
        if (Mathf.Min((p - from).magnitude, (p - to).magnitude) < 6f) return 1f;
        if (p.x > CourtMin.x - 9f && p.x < CourtMax.x + 9f && p.y > CourtMin.y - 9f && p.y < CourtMax.y + 5f) return 60f;
        if ((p - CastlePond.At).magnitude < 24f) return 60f;
        return worn.Height(p) < 1.4f ? 5f : 1f;
    }

    public Place Of(string name) => places.Find(p => p.name == name);

    public CastleIsleWay Way(string name) => ways.Find(w => w.name == name);

    float Level(Vector2 p, string own, bool rough)
    {
        foreach (var q in places)
            if (q.radius > 0f && (p - q.at).magnitude < q.radius + (q.name == "the pond" ? 6f : 2f)) return q.high;
        foreach (var w in ways)
            if (w.Off(p, out float s) < w.half) return w.HighAt(s);
        if (rough) return worn.Height(p);
        throw new System.InvalidOperationException($"{own} ends nowhere at {p}");
    }
}
