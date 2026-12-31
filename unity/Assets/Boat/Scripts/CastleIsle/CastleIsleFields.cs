using System.Collections.Generic;
using UnityEngine;

// The rice terraces (#1823), as people lay them on a slope: every edge follows the ground's own contour, a level each Step metres, so no field is square; each level parted by low mud banks, unevenly as families did, into fields from a step across to eighteen metres; a wall of field stone (here and there of grassed earth) down to the next; the water let in at the top from the channel and led down by a bamboo spout from every level. In flower time they stand flooded, a hand below the rim, some planted and some still bare, with the seedlings in one bed. Over the land's own height smoothed (`lies`) and how far inside the fields' edge one is (`within`), on a grid of Cell metres. CastleFieldEdges says what grows and lies on the walls.
public sealed class CastleIsleFields
{
    public const float Step = 1.05f, Cell = 1.6f, Rim = 0.21f, Wet = 0.10f, From = 3f;
    const int X0 = -186, Y0 = -186, Many = 77, Deep = 132;
    readonly float[] lies = new float[Many * Deep], within = new float[Many * Deep], falls = new float[Many * Deep];
    readonly CastleIsleRaised land;
    public const int Rows = 4;
    public readonly CastleShape[] banks = Shapes(), far = Shapes();
    public readonly CastleShape water = new(), notches = new(), spouts = new();
    public readonly List<(Vector3 a, Vector3 b, Vector2 down, bool stone)> lips = new();
    public readonly List<(Vector3 at, float turn)> planted = new();
    public readonly List<Vector3> seedlings = new();
    public int bed = -1;

    public CastleIsleFields(CastleIsleRaised land)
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
                    sum += CastleIsleRaised.Read(land.before, p + new Vector2(i, j) * 2.4f) * share;
                    w += share;
                }
            lies[c] = sum / w + 0.35f * CastleIsleRock.Noise(p, 17f, 131) + 0.14f * CastleIsleRock.Noise(p, 7.5f, 132);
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

    static CastleShape[] Shapes()
    {
        var all = new CastleShape[Rows];
        for (int k = 0; k < Rows; k++) all[k] = new CastleShape();
        return all;
    }

    static int RowOf(Vector2 p) => Mathf.Clamp((int)((p.y - Y0) / ((Deep - 1) * Cell) * Rows), 0, Rows - 1);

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
        d = Mathf.Min(d, CastlePond.Off(p) - 9f);
        d = Mathf.Min(d, land.worn.FromStreams(p, 49) - 3.4f);
        d = Mathf.Min(d, (lies[c] - 3.6f) * 4f);
        d = Mathf.Min(d, (0.58f - falls[c]) * 30f);
        var path = plan.Way("the channel path");
        d = Mathf.Min(d, (path.HighAt(along) - 0.5f - lies[c]) * 4f);
        int n = Mathf.Clamp(Mathf.RoundToInt(along), 0, path.at.Length - 1);
        if (Vector2.Dot(p - path.at[n], path.Left(n)) > 0f && p.y > -40f) d = Mathf.Min(d, -2f);
        return Mathf.Min(d, 12f) + 0.5f * CastleIsleRock.Noise(p, 11f, 133);
    }

    public bool Holds(Vector2 p, float round) => p.x > X0 && p.y > Y0 && p.x < X0 + (Many - 1) * Cell && p.y < Y0 + (Deep - 1) * Cell && Read(within, p) > -round;

    public static float Level(int k) => From + k * Step;

    static int LevelOf(float h) => Mathf.FloorToInt((h - From) / Step);

    public float Feet(Vector2 p, float ground)
    {
        if (!Holds(p, 0f)) return ground;
        int k = LevelOf(Lies(p));
        return Level(k) + (Parts(p, k, Lies(p), Read(falls, p), Read(within, p)) > 0f ? Wet - 0.16f : Rim);
    }

    void Under()
    {
        for (int j = 0; j < CastleIsleRaised.Wide; j++)
            for (int i = 0; i < CastleIsleRaised.Wide; i++)
            {
                var p = CastleIsleRaised.At(i, j);
                if (!Holds(p, 0f)) continue;
                int c = j * CastleIsleRaised.Wide + i;
                float inside = Read(within, p), level = Level(LevelOf(Lies(p) - 0.5f * Read(falls, p)));
                land.high[c] = Mathf.Lerp(land.high[c], Mathf.Min(land.high[c], level - 0.5f), Mathf.Clamp01(inside * 0.9f));
            }
    }

    const float Half = 0.27f;

    static float Wide(int k) => Mathf.Lerp(7.5f, 12f, Seeded.Unit(CastleIsleRock.Seed, k, 141));

    static float Mark(int k, int n) => (n + 0.41f * (2f * Seeded.Unit(CastleIsleRock.Seed, k * 97 + n + 4000, 144) - 1f)) * Wide(k);

    static float Mark(int k, float along, out int field)
    {
        int n = Mathf.RoundToInt(along / Wide(k)), best = n;
        for (int i = n - 1; i <= n + 1; i++) if (Mathf.Abs(along - Mark(k, i)) < Mathf.Abs(along - Mark(k, best))) best = i;
        field = along > Mark(k, best) ? best : best - 1;
        return Mark(k, best);
    }

    static float Along(Vector2 p, int k) => p.y * 0.86f - p.x * 0.28f + 1.9f * CastleIsleRock.Noise(p, 9f, 143) + Seeded.Unit(CastleIsleRock.Seed, k, 142) * Wide(k);

    static float Edge(int which, int k, float h, float fall, float inside) => which == 0 ? (h - Level(k)) / fall - 0.46f : which == 1 ? (Level(k + 1) - h) / fall - 0.22f : inside - 0.6f;

    static float Edges(int k, float h, float fall, float inside) => Mathf.Min(Mathf.Min(Edge(0, k, h, fall, inside), Edge(1, k, h, fall, inside)), Edge(2, k, h, fall, inside));

    static float Parts(Vector2 p, int k, float h, float fall, float inside)
    {
        float along = Along(p, k);
        return Mathf.Min(Edges(k, h, fall, inside), Mathf.Abs(along - Mark(k, along, out _)) - Half);
    }

    readonly struct Spot
    {
        public readonly Vector2 p;
        public readonly float h, inside, fall;
        public Spot(Vector2 p, float h, float inside, float fall) => (this.p, this.h, this.inside, this.fall) = (p, h, inside, fall);
        public static Spot Mix(Spot a, Spot b, float t) => new(Vector2.Lerp(a.p, b.p, t), Mathf.Lerp(a.h, b.h, t), Mathf.Lerp(a.inside, b.inside, t), Mathf.Lerp(a.fall, b.fall, t));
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
        for (int step = 1; step <= 2; step++)
            for (int j = 0; j + step < Deep; j += step)
                for (int i = 0; i + step < Many; i += step) Square(j * Many + i, step, (i + j) / step % 2 == 0);
        Notches();
        Plant();
        Seedlings();
    }

    void Square(int c, int step, bool other)
    {
        int d = c + step * Many;
        if (Mathf.Max(Mathf.Max(within[c], within[c + step]), Mathf.Max(within[d], within[d + step])) <= 0f) return;
        Face(c, c + step, other ? d + step : d, step == 1);
        Face(other ? c : c + step, d + step, d, step == 1);
    }

    void Face(int a, int b, int c, bool near)
    {
        Spot Of(int i) => new(At(i), lies[i], within[i], falls[i]);
        Spot[] all = { Of(a), Of(b), Of(c) };
        float low = Mathf.Min(lies[a], Mathf.Min(lies[b], lies[c])), high = Mathf.Max(lies[a], Mathf.Max(lies[b], lies[c]));
        for (int k = LevelOf(low); k <= LevelOf(high); k++) Laid(all, k, near);
    }

    void Laid(Spot[] all, int k, bool near)
    {
        float y = Level(k), top = Level(k + 1);
        var on = Cut(Cut(Cut(new List<Spot>(all), s => s.h - y), s => top - s.h), s => s.inside);
        if (on.Count < 3) return;
        var to = (near ? banks : far)[RowOf(all[0].p)];
        if (near) Wetted(to, all, on, k);
        else Flat(to, on, s => Eased(s.p, s.inside, y + Wet - 0.09f), CastleIsleStuff.Bank, s => Green(s.p));
        for (int q = 0; q < on.Count; q++)
        {
            Spot s = on[q], t = on[(q + 1) % on.Count];
            if ((s.p - t.p).sqrMagnitude < 1e-5f) continue;
            if (Mathf.Abs(s.h - y) < 0.002f && Mathf.Abs(t.h - y) < 0.002f) Wall(to, s.p, t.p, y - Step - 0.3f, y + Rim, CastleIsleRock.Noise((s.p + t.p) * 0.5f, 21f, 151) > -0.5f, near);
        }
    }

    void Wetted(CastleShape to, Spot[] all, List<Spot> on, int k)
    {
        float y = Level(k), a = Along(all[0].p, k), b = Along(all[1].p, k), c = Along(all[2].p, k), middle = (a + b + c) / 3f, line = Mark(k, middle, out int field);
        bool over = middle >= line;
        Vector2 o = all[0].p, u = all[1].p - o, v = all[2].p - o;
        float across = u.x * v.y - u.y * v.x;
        float Off(Spot s)
        {
            Vector2 d = s.p - o;
            return a - line + (b - a) * (d.x * v.y - d.y * v.x) / across + (c - a) * (u.x * d.y - u.y * d.x) / across;
        }
        List<Spot> wet = on, dry = on;
        float Up(Spot s) => Mathf.Clamp01(-Edges(k, s.h, s.fall, s.inside) / 0.2f);
        for (int e = 0; e < 3; e++)
        {
            int which = e;
            Flat(to, Cut(dry, s => -Edge(which, k, s.h, s.fall, s.inside)), s => Eased(s.p, s.inside, y + Mathf.Lerp(Wet - 0.06f, Rim, Up(s))), CastleIsleStuff.Bank, s => Turf(s.p, Up(s)));
            dry = Cut(dry, s => Edge(which, k, s.h, s.fall, s.inside));
            wet = Cut(wet, s => Edge(which, k, s.h, s.fall, s.inside) + 0.08f);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            float Ridge(Spot s) => Mathf.Clamp01((Half - side * Off(s)) / 0.2f);
            Flat(water, Cut(wet, s => side * Off(s) - Half + 0.08f), s => y + Wet, CastleIsleStuff.Water, _ => side > 0f == over && Grows(k, field) ? Growing : Bare);
            Flat(to, Cut(Cut(dry, s => side * Off(s)), s => Half - side * Off(s)), s => Eased(s.p, s.inside, y + Mathf.Lerp(Wet - 0.06f, Rim - 0.04f, Ridge(s))), CastleIsleStuff.Bank, s => Turf(s.p, Ridge(s) * 0.8f));
        }
    }

    static readonly Color Bare = new(0.25f, 0.22f, 0.165f), Growing = new(0.20f, 0.24f, 0.13f);

    static bool Grows(int level, int field) => Seeded.Unit(CastleIsleRock.Seed, level * 97 + field + 4000, 145) >= 0.42f;

    static Color Turf(Vector2 p, float up) => Color.Lerp(new Color(0.27f, 0.205f, 0.14f), Green(p), up);

    static Color Green(Vector2 p) => Color.Lerp(new Color(0.27f, 0.31f, 0.15f), new Color(0.37f, 0.36f, 0.21f), 0.5f + 0.5f * CastleIsleRock.Noise(p, 5f, 153));

    static void Flat(CastleShape to, List<Spot> on, System.Func<Spot, float> high, CastleIsleStuff stuff, System.Func<Spot, Color> c)
    {
        if (on.Count < 3) return;
        int first = to.at.Count;
        foreach (var s in on) to.Corner(new Vector3(s.p.x, high(s), s.p.y), Vector3.up, s.p, stuff, c(s));
        for (int k = 1; k + 1 < on.Count; k++) to.Tri(first, first + k, first + k + 1);
    }

    float Eased(Vector2 p, float inside, float high) => Mathf.Lerp(CastleIsleRaised.Read(land.high, p) - 0.04f, high, CastleIsleRock.Smooth(0f, 1.1f, inside));

    static Vector2 Down(float[] g, Vector2 p)
    {
        var d = new Vector2(Read(g, p - new Vector2(1.2f, 0f)) - Read(g, p + new Vector2(1.2f, 0f)), Read(g, p - new Vector2(0f, 1.2f)) - Read(g, p + new Vector2(0f, 1.2f)));
        return d.sqrMagnitude > 1e-8f ? d.normalized : new Vector2(0f, -1f);
    }

    void Wall(CastleShape to, Vector2 a, Vector2 b, float low, float high, bool stone, bool near)
    {
        Vector2 n = Down(lies, a), m = Down(lies, b);
        var along = Mathf.Abs(b.x - a.x) > Mathf.Abs(b.y - a.y) ? new Vector2(1f, 0.35f) : new Vector2(0.35f, 1f);
        float lean = (high - low) * (stone ? 0.16f : 0.34f), u = Vector2.Dot(a, along), v = Vector2.Dot(b, along);
        Vector3 up = new(n.x, stone ? 0.16f : 0.4f, n.y), other = new(m.x, up.y, m.y);
        var stuff = stone ? CastleIsleStuff.Field : CastleIsleStuff.Bank;
        Color c = stone ? CastleColours.Granite * 0.80f : Green(a) * 0.85f, d = stone ? c : Green(b) * 0.85f;
        float foot = stone ? 0.62f : 0.8f;
        Vector3 topA = new(a.x, Eased(a, Read(within, a), high), a.y), topB = new(b.x, Eased(b, Read(within, b), high), b.y);
        int k = to.at.Count;
        to.Corner(new Vector3(a.x + n.x * lean, low, a.y + n.y * lean), up, new Vector2(u, 0f), stuff, Dim(c, foot));
        to.Corner(new Vector3(b.x + m.x * lean, low, b.y + m.y * lean), other, new Vector2(v, 0f), stuff, Dim(d, foot));
        to.Corner(topB, other, new Vector2(v, high - low), stuff, d);
        to.Corner(topA, up, new Vector2(u, high - low), stuff, c);
        to.Tri(k, k + 1, k + 2);
        to.Tri(k, k + 2, k + 3);
        if (near && Read(within, a) > 0.6f && Read(within, b) > 0.6f) lips.Add((topA, topB, n, stone));
    }

    static Color Dim(Color c, float much) => new(c.r * much, c.g * much, c.b * much, 1f);

    static readonly Color broken = new(0.8f, 0.8f, 0.8f);

    void Notches()
    {
        for (int n = 2; n < 52; n++)
        {
            int k = n / 2;
            var found = Lips(k);
            if (found.Count == 0) continue;
            float want = Mathf.Lerp(0.2f, 0.8f, Seeded.Unit(CastleIsleRock.Seed, n, 161));
            var (at, down) = found[Mathf.Clamp((int)(want * found.Count), 0, found.Count - 1)];
            Notch(k, at, down);
        }
    }

    List<(Vector2 p, Vector2 down)> Lips(int k)
    {
        var found = new List<(Vector2 p, Vector2 down)>();
        for (int c = 0; c < lies.Length - Many - 1; c++)
        {
            float a = lies[c] - Level(k), b = lies[c + 1] - Level(k);
            if (within[c] < 1.6f || c % Many > Many - 2 || a >= 0f == b >= 0f) continue;
            var p = At(c) + new Vector2(Cell * a / (a - b), 0f);
            var d = Down(lies, p);
            if (Parts(p - d * 0.9f, k, Lies(p - d * 0.9f), Read(falls, p), Read(within, p)) > 0f) found.Add((p, d));
        }
        return found;
    }

    void Notch(int k, Vector2 at, Vector2 down)
    {
        Vector3 d = new(down.x, 0f, down.y), side = new(-down.y, 0f, down.x), o = new(at.x, Level(k) + Wet + 0.03f, at.y);
        Vector3 lip = o + d * 0.62f - Vector3.up * 0.05f, low = new(lip.x + d.x * 0.22f, Level(k - 1) + Wet, lip.z + d.z * 0.22f);
        spouts.Tube(new[] { o - d * 0.7f, lip }, new[] { 0.055f, 0.055f }, 6, CastleIsleStuff.Earth, new Color(0.52f, 0.50f, 0.27f), true);
        spouts.Tube(new[] { o - d * 0.52f - side * 0.1f - Vector3.up * 0.3f, o - d * 0.52f - side * 0.1f + Vector3.up * 0.2f }, new[] { 0.025f, 0.02f }, 5, CastleIsleStuff.Earth, new Color(0.36f, 0.28f, 0.19f), true);
        var bend = Vector3.Lerp(lip, low, 0.3f) + d * 0.1f;
        foreach (var w in new[] { side, d })
        {
            notches.Quad(lip - w * 0.04f, lip + w * 0.04f, bend + w * 0.035f, bend - w * 0.035f, CastleIsleStuff.Fall, broken, Vector3.Cross(w, Vector3.up));
            notches.Quad(bend - w * 0.035f, bend + w * 0.035f, low + w * 0.05f, low - w * 0.05f, CastleIsleStuff.Fall, broken, Vector3.Cross(w, Vector3.up));
        }
        notches.Quad(low - side * 0.3f - d * 0.3f + Vector3.up * 0.006f, low + side * 0.3f - d * 0.3f + Vector3.up * 0.006f, low + side * 0.3f + d * 0.3f + Vector3.up * 0.006f, low - side * 0.3f + d * 0.3f + Vector3.up * 0.006f, CastleIsleStuff.Fall, Color.white, Vector3.up);
    }

    void Plant()
    {
        const float Apart = 1.15f;
        for (float y = Y0; y < Y0 + (Deep - 1) * Cell; y += Apart)
            for (float x = X0; x < X0 + (Many - 1) * Cell; x += Apart)
            {
                var p = new Vector2(x, y);
                if (Read(within, p) < 1f) continue;
                int k = LevelOf(Lies(p));
                float along = Along(p, k);
                Mark(k, along, out int field);
                if (!Grows(k, field) || Parts(p, k, Lies(p), Read(falls, p), Read(within, p)) < 0.62f) continue;
                planted.Add((new Vector3(x, Level(k) + Wet - 0.03f, y), 0f));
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
                if (LevelOf(Lies(p)) == bed && Parts(p, bed, Lies(p), Read(falls, p), Read(within, p)) > 0.35f && Parts((p + found) * 0.5f, bed, Lies((p + found) * 0.5f), Read(falls, p), Read(within, p)) > 0f) seedlings.Add(new Vector3(p.x, Level(bed) + 0.03f, p.y));
            }
    }
}
