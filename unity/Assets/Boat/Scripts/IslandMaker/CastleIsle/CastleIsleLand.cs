using System.Threading.Tasks;
using UnityEngine;

// The castle island's ground as people left it (#1823), a height each metre: the worn land, then each place levelled, each way cut into its slope or carried on a bank, the pond dug, the tidal flat before the landing. Cut and fill run out at the slope earth keeps. CastleFields lowers what lies under the terraces, CastleWaters cuts the streams; `feet` is the ground as feet find it, the terraces' levels in it.
public sealed class CastleIsleLand
{
    public const int Wide = 897;
    public readonly CastleIsleWorn worn;
    public readonly CastleIslePlan plan;
    public readonly CastleFields fields;
    public readonly CastleWaters waters;
    public readonly float[] feet;
    public readonly float[] before = new float[Wide * Wide], high = new float[Wide * Wide], trodden = new float[Wide * Wide];

    public CastleIsleLand()
    {
        worn = new CastleIsleWorn();
        plan = new CastleIslePlan(worn);
        Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++) before[j * Wide + i] = Flat(At(i, j), worn.Height(At(i, j)));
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
        fields = new CastleFields(this);
        waters = new CastleWaters(this);
        waters.Cross();
        feet = new float[Wide * Wide];
        for (int c = 0; c < feet.Length; c++) feet[c] = fields.Feet(At(c % Wide, c / Wide), high[c]);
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
        float from = CastleIsleRock.OffLine(p, bay, out _, out _), much = CastleIsleRock.Smooth(118f, 62f, from);
        if (h > 0.4f || much <= 0f) return h;
        float shallow = Mathf.Max(h, -0.25f - 0.0115f * Mathf.Max(0f, -p.y - 226f) - Mathf.Pow(Mathf.Max(0f, -p.y - 322f) / 26f, 2f) + 0.07f * CastleIsleRock.Noise(p, 13f, 51));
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

    public static float PondOff(Vector2 p)
    {
        var d = p - CastleIslePlan.PondAt;
        float a = Mathf.Atan2(d.y, d.x), r = 17.5f * (1f + 0.07f * Mathf.Sin(3f * a + 0.6f) + 0.05f * Mathf.Sin(5f * a + 2f)), wide = new Vector2(d.x / 1.12f, d.y / 0.9f).magnitude;
        return Mathf.Max(wide - r, 5.2f + 0.5f * Mathf.Sin(3f * a) - (p - CastleIslePlan.Islet).magnitude);
    }

    void Pond()
    {
        for (int j = 440; j < 510; j++)
            for (int i = 370; i < 445; i++)
            {
                float off = PondOff(At(i, j));
                if (off < 0.8f) high[j * Wide + i] = Mathf.Min(high[j * Wide + i], CastleIslePlan.PondHigh - 1.9f * CastleIsleRock.Smooth(0.8f, -2.6f, off));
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
