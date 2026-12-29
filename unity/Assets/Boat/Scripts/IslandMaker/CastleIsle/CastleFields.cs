using System.Collections.Generic;
using UnityEngine;

// The rice terraces (#1823), as people lay them on a slope: every edge follows the ground's own contour, a level each Step metres, so no field is square; each level parted by low banks into fields of nine to nineteen metres; a wall of field stone or grassed earth down to the next; the water let in at the top from the channel and stepping down through a notch in every bank. In flower time they stand flooded, just before planting, with the seedlings in one bed. Over the land's own height smoothed (`lies`) and how far inside the fields' edge one is (`within`), on a grid of Cell metres.
public sealed class CastleFields
{
    public const float Step = 1.35f, Cell = 2f, Rim = 0.22f, Wet = 0.11f;
    const int X0 = -186, Y0 = -186, Many = 62, Deep = 106;
    readonly float[] lies = new float[Many * Deep], within = new float[Many * Deep], falls = new float[Many * Deep];
    readonly CastleIsleLand land;
    public readonly CastleShape banks = new(), water = new(), notches = new();
    public readonly List<Vector3> seedlings = new();
    public int bed = -1;

    public CastleFields(CastleIsleLand land)
    {
        this.land = land;
        for (int c = 0; c < lies.Length; c++)
        {
            var p = At(c);
            float sum = 0f, w = 0f;
            for (int j = -3; j <= 3; j++)
                for (int i = -3; i <= 3; i++)
                {
                    float share = 1f / (1f + (i * i + j * j) * 0.12f);
                    sum += CastleIsleLand.Read(land.before, p + new Vector2(i, j) * 2.4f) * share;
                    w += share;
                }
            lies[c] = sum / w + 0.35f * CastleIsleRock.Noise(p, 17f, 131);
        }
        for (int c = 0; c < lies.Length; c++)
        {
            float x = Lies(At(c) + new Vector2(2f, 0f)) - Lies(At(c) - new Vector2(2f, 0f)), y = Lies(At(c) + new Vector2(0f, 2f)) - Lies(At(c) - new Vector2(0f, 2f));
            falls[c] = Mathf.Max(0.045f, Mathf.Sqrt(x * x + y * y) / 4f);
        }
        for (int c = 0; c < within.Length; c++) within[c] = Inside(At(c), c);
        Lay();
        Under();
    }

    static Vector2 At(int c) => new(X0 + c % Many * Cell, Y0 + c / Many * Cell);

    float Lies(Vector2 p) => Read(lies, p);

    static float Read(float[] g, Vector2 p)
    {
        float x = Mathf.Clamp((p.x - X0) / Cell, 0f, Many - 1.001f), y = Mathf.Clamp((p.y - Y0) / Cell, 0f, Deep - 1.001f);
        int i = (int)x, j = (int)y, c = j * Many + i;
        x -= i;
        y -= j;
        return Mathf.Lerp(Mathf.Lerp(g[c], g[c + 1], x), Mathf.Lerp(g[c + Many], g[c + Many + 1], x), y);
    }

    float Inside(Vector2 p, int c)
    {
        var plan = land.plan;
        var low = plan.Way("the low way");
        float d = low.Off(p, out float s) - low.half - 4.6f;
        int k = Mathf.Clamp(Mathf.RoundToInt(s), 0, low.at.Length - 1);
        if (Vector2.Dot(p - low.at[k], low.Left(k)) < 0f) d = -d - 10f;
        d = Mathf.Min(d, plan.Way("the high way").Off(p, out _) - 5.5f);
        d = Mathf.Min(d, plan.Way("the channel path").Off(p, out float along) - 2.7f);
        d = Mathf.Min(d, (p - plan.Of("the temple").at).magnitude - 18f);
        d = Mathf.Min(d, CastleIsleLand.PondOff(p) - 9f);
        foreach (var st in land.worn.streams.all)
        {
            if (st.many < 50) continue;
            for (int q = 0; q < st.many; q += 2) d = Mathf.Min(d, (land.worn.Station(st, q) - p).magnitude - 3.4f);
        }
        d = Mathf.Min(d, (lies[c] - 3.6f) * 4f);
        d = Mathf.Min(d, (0.40f - falls[c]) * 30f);
        var path = plan.Way("the channel path");
        int n = Mathf.Clamp(Mathf.RoundToInt(along), 0, path.at.Length - 1);
        if (Vector2.Dot(p - path.at[n], path.Left(n)) > 0f && p.y > -40f) d = Mathf.Min(d, -2f);
        return Mathf.Min(d, 12f) + 0.5f * CastleIsleRock.Noise(p, 11f, 133);
    }

    public bool Holds(Vector2 p, float round) => p.x > X0 && p.y > Y0 && p.x < X0 + (Many - 1) * Cell && p.y < Y0 + (Deep - 1) * Cell && Read(within, p) > -round;

    public static float Level(int k) => 3f + k * Step;

    static int LevelOf(float h) => Mathf.FloorToInt((h - 3f) / Step);

    public float Feet(Vector2 p, float ground)
    {
        if (!Holds(p, 0f)) return ground;
        int k = LevelOf(Lies(p));
        return Level(k) + (Parts(p, k, Lies(p), Read(falls, p), Read(within, p)) > 0f ? Wet - 0.16f : Rim);
    }

    void Under()
    {
        for (int j = 0; j < CastleIsleLand.Wide; j++)
            for (int i = 0; i < CastleIsleLand.Wide; i++)
            {
                var p = CastleIsleLand.At(i, j);
                if (!Holds(p, 1f)) continue;
                int c = j * CastleIsleLand.Wide + i;
                float inside = Read(within, p), level = Level(LevelOf(Lies(p) - 0.5f * Read(falls, p)));
                land.high[c] = Mathf.Lerp(land.high[c], Mathf.Min(land.high[c], level - 0.55f), Mathf.Clamp01(inside + 0.7f));
            }
    }

    static float Parts(Vector2 p, int k, float h, float fall, float inside)
    {
        float wide = Mathf.Lerp(9f, 19f, Seeded.Unit(CastleIsleRock.Seed, k, 141)), u = (p.y * 0.86f - p.x * 0.28f + 1.6f * CastleIsleRock.Noise(p, 14f, 143)) / wide + Seeded.Unit(CastleIsleRock.Seed, k, 142);
        float bank = Mathf.Min(u - Mathf.Floor(u), 1f - (u - Mathf.Floor(u))) * wide - 0.34f, lower = (h - Level(k)) / fall - 0.62f, upper = (Level(k + 1) - h) / fall - 0.28f;
        return Mathf.Min(Mathf.Min(lower, upper), Mathf.Min(bank, inside - 0.6f));
    }

    readonly struct Spot
    {
        public readonly Vector2 p;
        public readonly float h, inside, wet, fall;
        public Spot(Vector2 p, float h, float inside, float wet, float fall) => (this.p, this.h, this.inside, this.wet, this.fall) = (p, h, inside, wet, fall);
        public static Spot Mix(Spot a, Spot b, float t) => new(Vector2.Lerp(a.p, b.p, t), Mathf.Lerp(a.h, b.h, t), Mathf.Lerp(a.inside, b.inside, t), Mathf.Lerp(a.wet, b.wet, t), Mathf.Lerp(a.fall, b.fall, t));
    }

    static List<Spot> Cut(List<Spot> all, System.Func<Spot, float> keeps)
    {
        var left = new List<Spot>();
        for (int k = 0; k < all.Count; k++)
        {
            Spot a = all[k], b = all[(k + 1) % all.Count];
            float x = keeps(a), y = keeps(b);
            if (x >= 0f) left.Add(a);
            if (x >= 0f != y >= 0f) left.Add(Spot.Mix(a, b, x / (x - y)));
        }
        return left;
    }

    void Lay()
    {
        for (int j = 0; j + 1 < Deep; j++)
            for (int i = 0; i + 1 < Many; i++)
            {
                int c = j * Many + i;
                if (Mathf.Max(Mathf.Max(within[c], within[c + 1]), Mathf.Max(within[c + Many], within[c + Many + 1])) <= 0f) continue;
                bool other = (i + j) % 2 == 0;
                Face(c, c + 1, other ? c + Many + 1 : c + Many);
                Face(other ? c : c + 1, c + Many + 1, c + Many);
            }
        Notches();
        Seedlings();
    }

    void Face(int a, int b, int c)
    {
        float low = Mathf.Min(lies[a], Mathf.Min(lies[b], lies[c])), high = Mathf.Max(lies[a], Mathf.Max(lies[b], lies[c]));
        for (int k = LevelOf(low); k <= LevelOf(high); k++)
        {
            Spot Of(int i) => new(At(i), lies[i], within[i], Parts(At(i), k, lies[i], falls[i], within[i]), falls[i]);
            float y = Level(k), top = Level(k + 1);
            var on = Cut(Cut(Cut(new List<Spot> { Of(a), Of(b), Of(c) }, s => s.h - y), s => top - s.h), s => s.inside);
            if (on.Count < 3) continue;
            Flat(water, Cut(on, s => s.wet + 0.08f), s => y + Wet, CastleStuff.Water, new Color(0.40f, 0.37f, 0.28f));
            var rim = Cut(on, s => -s.wet);
            Flat(banks, rim, s => y + Mathf.Lerp(Wet - 0.06f, Rim, Mathf.Clamp01(-s.wet / 0.3f)), CastleStuff.Moss, Green(on[0].p));
            for (int q = 0; q < on.Count; q++)
            {
                Spot s = on[q], t = on[(q + 1) % on.Count];
                if ((s.p - t.p).sqrMagnitude < 1e-5f) continue;
                bool edge = Mathf.Abs(s.h - y) < 0.002f && Mathf.Abs(t.h - y) < 0.002f, end = Mathf.Abs(s.inside) < 0.002f && Mathf.Abs(t.inside) < 0.002f;
                if (edge || end) Wall(s.p, t.p, y - (end ? 1.6f : Step + 0.35f), y + Rim, on, edge && CastleIsleRock.Noise(s.p, 21f, 151) > -0.15f);
            }
        }
    }

    static Color Green(Vector2 p) => Color.Lerp(new Color(0.36f, 0.40f, 0.20f), new Color(0.50f, 0.47f, 0.29f), 0.5f + 0.5f * CastleIsleRock.Noise(p, 9f, 153));

    static void Flat(CastleShape to, List<Spot> on, System.Func<Spot, float> high, CastleStuff stuff, Color c)
    {
        if (on.Count < 3) return;
        int first = to.at.Count;
        foreach (var s in on) to.Corner(new Vector3(s.p.x, high(s), s.p.y), Vector3.up, s.p, stuff, c);
        for (int k = 1; k + 1 < on.Count; k++) to.Tri(first, first + k, first + k + 1);
    }

    void Wall(Vector2 a, Vector2 b, float low, float high, List<Spot> on, bool stone)
    {
        var mid = Vector2.zero;
        foreach (var s in on) mid += s.p / on.Count;
        var n = new Vector2(b.y - a.y, a.x - b.x).normalized;
        if (Vector2.Dot(n, (a + b) * 0.5f - mid) < 0f) n = -n;
        float lean = (high - low) * (stone ? 0.12f : 0.28f);
        float u = Vector2.Dot(a, (b - a).normalized), v = u + (b - a).magnitude;
        int k = banks.at.Count;
        var up = new Vector3(n.x, stone ? 0.15f : 0.4f, n.y);
        var stuff = stone ? CastleStuff.Stone : CastleStuff.Moss;
        var c = stone ? CastleColours.Granite * 0.86f : Green(a) * 0.9f;
        banks.Corner(new Vector3(a.x + n.x * lean, low, a.y + n.y * lean), up, new Vector2(u, 0f) * 1.5f, stuff, c);
        banks.Corner(new Vector3(b.x + n.x * lean, low, b.y + n.y * lean), up, new Vector2(v, 0f) * 1.5f, stuff, c);
        banks.Corner(new Vector3(b.x, high, b.y), up, new Vector2(v, high - low) * 1.5f, stuff, c);
        banks.Corner(new Vector3(a.x, high, a.y), up, new Vector2(u, high - low) * 1.5f, stuff, c);
        banks.Tri(k, k + 1, k + 2);
        banks.Tri(k, k + 2, k + 3);
    }

    void Notches()
    {
        for (int k = 1; k < 26; k++)
            for (int turn = 0; turn < 2; turn++)
            {
                float want = Mathf.Lerp(0.2f, 0.8f, Seeded.Unit(CastleIsleRock.Seed, k * 2 + turn, 161));
                var found = new List<(Vector2 p, Vector2 down)>();
                for (int c = 0; c < lies.Length - Many - 1; c++)
                {
                    if (within[c] < 1.6f || c % Many > Many - 2) continue;
                    float a = lies[c] - Level(k), b = lies[c + 1] - Level(k);
                    if (a >= 0f == b >= 0f) continue;
                    var p = At(c) + new Vector2(Cell * a / (a - b), 0f);
                    var d = new Vector2(Lies(p - new Vector2(1.5f, 0f)) - Lies(p + new Vector2(1.5f, 0f)), Lies(p - new Vector2(0f, 1.5f)) - Lies(p + new Vector2(0f, 1.5f))).normalized;
                    if (Parts(p - d * 0.9f, k, Lies(p - d * 0.9f), Read(falls, p), Read(within, p)) > 0f) found.Add((p, d));
                }
                if (found.Count == 0) continue;
                var (at, down) = found[Mathf.Clamp((int)(want * found.Count), 0, found.Count - 1)];
                Vector3 l = new Vector3(-down.y, 0f, down.x) * 0.24f, d3 = new Vector3(down.x, 0f, down.y), o = new Vector3(at.x, 0f, at.y);
                float high = Level(k) + Wet + 0.02f, low = Level(k - 1) + Wet;
                notches.Quad(o - d3 * 0.85f - l + Vector3.up * high, o - d3 * 0.85f + l + Vector3.up * high, o + d3 * 0.12f + l + Vector3.up * (high + 0.13f), o + d3 * 0.12f - l + Vector3.up * (high + 0.13f), CastleStuff.Fall, Color.white, Vector3.up);
                notches.Quad(o + d3 * 0.12f - l + Vector3.up * (high + 0.13f), o + d3 * 0.12f + l + Vector3.up * (high + 0.13f), o + d3 * 0.5f + l + Vector3.up * low, o + d3 * 0.5f - l + Vector3.up * low, CastleStuff.Fall, Color.white, d3 + Vector3.up * 0.2f);
            }
    }

    void Seedlings()
    {
        var beside = land.plan.Way("the low way").at[70];
        float best = 1e9f;
        Vector2 found = beside;
        for (int c = 0; c < lies.Length; c++)
        {
            int k = LevelOf(lies[c]);
            if (Parts(At(c), k, lies[c], falls[c], within[c]) < 1.3f || (At(c) - beside).magnitude > best) continue;
            best = (At(c) - beside).magnitude;
            found = At(c);
        }
        bed = LevelOf(Lies(found));
        for (float y = -7f; y < 7f; y += 0.42f)
            for (float x = -7f; x < 7f; x += 0.42f)
            {
                var p = found + new Vector2(x, y);
                if (LevelOf(Lies(p)) == bed && Parts(p, bed, Lies(p), Read(falls, p), Read(within, p)) > 0.35f && Parts((p + found) * 0.5f, bed, Lies((p + found) * 0.5f), Read(falls, p), Read(within, p)) > 0f) seedlings.Add(new Vector3(p.x, Level(bed) + 0.02f, p.y));
            }
    }
}
