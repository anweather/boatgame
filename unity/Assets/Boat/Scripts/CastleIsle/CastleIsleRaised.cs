using System.Threading.Tasks;
using UnityEngine;

// The castle island's ground as people left it (#1823), a height each metre: the worn land, then each place levelled, each way cut into its slope or carried on a bank, the pond dug, the tidal flat before the landing. Cut and fill run out at the slope earth keeps. CastleIsleFields lowers what lies under the terraces, CastleWaters cuts the streams; `feet` is the ground as feet find it, the terraces' levels in it.
public sealed class CastleIsleRaised
{
    public const int Wide = 897;
    public const float DeckClear = 0.14f;
    public readonly CastleIsleWorn worn;
    public readonly CastleIslePlan plan;
    public readonly CastleIsleFields fields;
    public readonly CastleWaters waters;
    public readonly float[] feet;
    public readonly float[] before = new float[Wide * Wide], high = new float[Wide * Wide], trodden = new float[Wide * Wide], walked = new float[Wide * Wide];

    public CastleIsleRaised()
    {
        worn = new CastleIsleWorn();
        plan = new CastleIslePlan(worn);
        Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++) before[j * Wide + i] = Broken(At(i, j), Flat(At(i, j), worn.Height(At(i, j))));
        });
        System.Array.Copy(before, high, high.Length);
        var by = new float[Wide * Wide];
        for (int c = 0; c < by.Length; c++) by[c] = 1e9f;
        foreach (var q in plan.places)
            if (q.radius > 0f) Level(by, q.at, q.radius + 26f, p => ((p - q.at).magnitude - q.radius, q.high));
        foreach (var q in plan.plots) Level(by, q.at, q.halfX + q.halfZ + 26f, p => (q.Off(p) - 1f, q.high));
        Vector2 mid = (CastleIslePlan.CourtMin + CastleIslePlan.CourtMax) * 0.5f, size = (CastleIslePlan.CourtMax - CastleIslePlan.CourtMin) * 0.5f;
        Level(by, mid, 62f, p =>
        {
            var d = new Vector2(Mathf.Abs(p.x - mid.x) - size.x, Mathf.Abs(p.y - mid.y) - size.y);
            float off = Mathf.Max(d.x, d.y) > 0f ? new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude : Mathf.Max(d.x, d.y);
            return (off, off > 0.4f && Mathf.Abs(p.y - 4f) > 7f ? Mathf.Min(CastleIslePlan.CourtHigh, Mathf.Max(Read(before, p), CastleIslePlan.CourtHigh - 9f)) : CastleIslePlan.CourtHigh);
        });
        foreach (var w in plan.ways)
            for (int k = 0; k < w.at.Length; k += 8)
            {
                int from = k, till = Mathf.Min(k + 8, w.at.Length - 1);
                Level(by, w.at[Mathf.Min(k + 4, till)], w.half + 24f, p => Near(w, p, from, till));
            }
        Pond();
        for (int c = 0; c < by.Length; c++) trodden[c] = by[c];
        fields = new CastleIsleFields(this);
        waters = new CastleWaters(this);
        waters.Cross();
        Tread();
        Decks();
        Gate();
        feet = new float[Wide * Wide];
        for (int c = 0; c < feet.Length; c++) feet[c] = fields.Feet(At(c % Wide, c / Wide), high[c]);
    }

    float Broken(Vector2 p, float h)
    {
        if (h < 4f) return h;
        float x = worn.Height(p + new Vector2(3f, 0f)) - worn.Height(p - new Vector2(3f, 0f)), y = worn.Height(p + new Vector2(0f, 3f)) - worn.Height(p - new Vector2(0f, 3f)), bare = CastleGranite.Bare(h, Mathf.Sqrt(x * x + y * y) / 6f, p);
        return bare > 0f ? h + bare * CastleGranite.Lifted(p) : h;
    }

    static (float, float) Near(CastleIsleWay w, Vector2 p, int from, int till)
    {
        float best = 1e9f, high = 0f;
        for (int k = from; k < till; k++)
        {
            Vector2 d = w.at[k + 1] - w.at[k], e = p - w.at[k];
            float t = Mathf.Clamp01(Vector2.Dot(e, d) / d.sqrMagnitude), off = (e - d * t).sqrMagnitude;
            if (off >= best) continue;
            best = off;
            high = Mathf.Lerp(w.high[k], w.high[k + 1], t);
        }
        return (Mathf.Sqrt(best) - w.half - 0.35f, high);
    }

    static float Flat(Vector2 p, float h)
    {
        float from = CastleIsleRock.OffLine(p, bay, out _, out _), much = CastleIsleRock.Smooth(134f, 58f, from + 30f * CastleIsleRock.Rough(p, 74f, 57)), ends = 326f + 24f * CastleIsleRock.Rough(p, 58f, 61);
        if (h > 0.4f || much <= 0f) return h;
        float shallow = Mathf.Max(h, -0.25f - 0.0115f * Mathf.Max(0f, -p.y - 226f) - Mathf.Pow(Mathf.Max(0f, -p.y - ends) / 26f, 2f) + 0.07f * CastleIsleRock.Noise(p, 13f, 51));
        return Mathf.Lerp(h, Mathf.Min(shallow, 0.4f), much);
    }

    static readonly Vector3[] bay = { new(-96f, -215f), new(-113f, -330f) };

    public static Vector2 At(int i, int j) => new(i - Wide / 2, j - Wide / 2);

    void Level(float[] by, Vector2 mid, float reach, System.Func<Vector2, (float off, float high)> of)
    {
        int i0 = Mathf.Max(0, (int)(mid.x - reach) + Wide / 2), i1 = Mathf.Min(Wide - 1, (int)(mid.x + reach) + Wide / 2 + 1), j0 = Mathf.Max(0, (int)(mid.y - reach) + Wide / 2), j1 = Mathf.Min(Wide - 1, (int)(mid.y + reach) + Wide / 2 + 1);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var (off, at) = of(At(i, j));
                int c = j * Wide + i;
                if (off > 24f || off > by[c] + 6f) continue;
                float gap = before[c] - at, run = Mathf.Max(0f, off), banked = at + Mathf.Clamp(gap, -run * 0.78f, run * 0.95f);
                banked = Mathf.Lerp(banked, before[c], CastleIsleRock.Smooth(9f, 22f, off));
                if (off < by[c])
                {
                    float share = by[c] > 1e8f || off <= 0f ? 1f : Mathf.Clamp01((by[c] - off) / (by[c] + 0.01f) * 1.5f);
                    high[c] = by[c] <= 0f ? high[c] : Mathf.Lerp(high[c], banked, share);
                    by[c] = off;
                }
            }
    }

    void Pond()
    {
        for (int j = 440; j < 510; j++)
            for (int i = 370; i < 445; i++)
            {
                float off = CastlePond.Off(At(i, j));
                if (off < 0.8f) high[j * Wide + i] = Mathf.Min(high[j * Wide + i], CastlePond.High - 1.9f * CastleIsleRock.Smooth(0.8f, -2.6f, off));
            }
    }

    void Tread()
    {
        var to = new float[Wide * Wide];
        for (int c = 0; c < walked.Length; c++) walked[c] = 9f;
        foreach (var w in plan.ways)
            for (int k = 0; k < w.at.Length; k++) Tread(w, k, to);
        for (int c = 0; c < to.Length; c++) if (walked[c] < 1.9f) high[c] = Mathf.Lerp(high[c], to[c], CastleIsleRock.Smooth(1.9f, 0.7f, walked[c]));
    }

    void Tread(CastleIsleWay w, int k, float[] to)
    {
        int r = Mathf.CeilToInt(w.half + 2.2f), wide = 2 * r + 1, i0 = Mathf.RoundToInt(w.at[k].x) + Wide / 2 - r, j0 = Mathf.RoundToInt(w.at[k].y) + Wide / 2 - r;
        for (int n = 0; n < wide * wide; n++)
        {
            int i = i0 + n % wide, j = j0 + n / wide, at = j * Wide + i;
            float off = w.Off(At(i, j), k, out float s) - w.half;
            if (off >= Mathf.Min(1.9f, walked[at]) || Bridged(At(i, j), w)) continue;
            walked[at] = off;
            to[at] = w.HighAt(s);
        }
    }

    void Decks()
    {
        foreach (var c in waters.crossings)
            for (int n = 0; n < 169; n++)
            {
                int x = Mathf.RoundToInt(c.at.x) + n % 13 - 6 + Wide / 2, y = Mathf.RoundToInt(c.at.y) + n / 13 - 6 + Wide / 2;
                var d = At(x, y) - c.at;
                float along = Vector2.Dot(d, c.along);
                if (Mathf.Abs(along) < CastleWaters.DeckHalf - 0.6f && Mathf.Abs(d.x * c.along.y - d.y * c.along.x) < c.way.half + 1f) high[y * Wide + x] = Mathf.Min(high[y * Wide + x], c.way.HighAt(c.station + along) - DeckClear);
            }
    }

    bool Bridged(Vector2 p, CastleIsleWay w)
    {
        foreach (var c in waters.crossings)
        {
            var d = p - c.at;
            if (d.sqrMagnitude < 2.1f * 2.1f || c.way == w && Mathf.Abs(Vector2.Dot(d, c.along)) < 1.9f && d.sqrMagnitude < 9f) return true;
        }
        return false;
    }

    void Gate()
    {
        float x0 = CastleKeep.Middle.x - CastleKeep.Court.x, z = CastleKeep.Middle.y + CastleKeep.GateZ;
        for (int j = -3; j <= 3; j++)
            for (int i = -1; i <= 13; i++)
            {
                int x = Mathf.RoundToInt(x0) + i + Wide / 2, y = Mathf.RoundToInt(z) + j + Wide / 2;
                if (i < 1 && Mathf.Abs(At(x, y).y - z) < 3.4f) high[y * Wide + x] = CastleIslePlan.CourtHigh + CastleKeep.GateDown - 0.25f;
                else if (Mathf.Abs(At(x, y).y - z) < 2.4f) high[y * Wide + x] = CastleIslePlan.CourtHigh + Mathf.Lerp(CastleKeep.GateDown, 0f, (i - 1.5f) / 12.5f) - 0.7f;
            }
    }

    public static float Read(float[] g, Vector2 p)
    {
        float x = Mathf.Clamp(p.x + Wide / 2, 0f, Wide - 1.001f), y = Mathf.Clamp(p.y + Wide / 2, 0f, Wide - 1.001f);
        int i = (int)x, j = (int)y, c = j * Wide + i;
        x -= i;
        y -= j;
        return Mathf.Lerp(Mathf.Lerp(g[c], g[c + 1], x), Mathf.Lerp(g[c + Wide], g[c + Wide + 1], x), y);
    }

    public float Height(Vector2 p) => Read(high, p);

    public Vector3 Up(Vector2 p) => new Vector3(Height(p - new Vector2(0.7f, 0f)) - Height(p + new Vector2(0.7f, 0f)), 1.4f, Height(p - new Vector2(0f, 0.7f)) - Height(p + new Vector2(0f, 0.7f))).normalized;
}
