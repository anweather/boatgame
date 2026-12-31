// A pass through broken ledges (699): a cleft some 40 m long between two masses of one tilted bed after another, with hanging lips and dark under them, blocks fallen in, a pillar left standing, and steps of what lies there; it turns once, so that nobody sees its end, and comes out on a bare high place over the sea with a worn seat and what somebody left. All in the pass's own frame: x to the right of its mouth, z into it, y up from the mouth's ground. Where it stands on an island is LedgesSpot's; here is only its shape, fixed by the seed.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct LedgesGrown
{
    public Vector3 at, up;
    public float size, turn;
    public int kind;
}

public sealed class LedgesPass
{
    public const float Mouth = 8f, Clear = 0.85f, HeadRoom = 2.15f, HalfWide = 0.72f, Every = 0.5f, GridStep = 0.25f, Seaward = 0.52f, Dips = 0.3f, DipsTo = 2.7f;
    public static readonly Vector2 GridLow = new(-34f, -16f);
    public const int GridWide = 312, GridLong = 296, Small = 50;
    const float Finely = 0.15f;

    static readonly Vector2[] Asked = { new(0.6f, -8f), new(0.1f, -3f), new(0f, 2f), new(-0.7f, 7f), new(-0.7f, 12f), new(0.5f, 16.5f), new(3.6f, 20.6f), new(8.2f, 23.8f), new(13.4f, 26.6f), new(18.6f, 29.8f), new(23.4f, 33.2f), new(27.2f, 36f) };
    static readonly Vector2[] Climb = { new(-8f, -0.7f), new(0f, 0f), new(2.6f, 0.14f), new(10.4f, 3.3f), new(13.4f, 3.62f), new(16.6f, 4.75f), new(21.8f, 5.15f), new(28.6f, 8.05f), new(33.4f, 8.5f), new(37f, 9.7f), new(42f, 10.1f), new(60f, 10.4f) };
    static readonly Vector2[] Tops = { new(-8f, 7.2f), new(0f, 7.7f), new(9f, 9.3f), new(20f, 10.7f), new(28f, 12.4f), new(34f, 12.3f), new(38f, 10.9f), new(43f, 10.2f), new(60f, 10.2f) };

    public readonly int seed;
    public readonly LedgesRock rock, small;
    public readonly WornPath path;
    public readonly List<LedgeBlock> fallen = new();
    public readonly List<Vector3> round = new();
    public StepsLaid Steps { get; private set; }
    public Vector3 Seat { get; private set; }
    public Vector3 Left { get; private set; }
    public Vector2 Out { get; private set; }
    readonly List<Vector2> middle;
    readonly List<float> gone = new();
    readonly float[] bare = new float[GridWide * GridLong];
    readonly float[] cut = new float[GridWide * GridLong];

    LedgesPass(int seed, bool _)
    {
        this.seed = seed;
        round.Add(new Vector3(1.35f, 7.4f, 0.95f));
        round.Add(new Vector3(-0.35f, 14.6f, 0.95f));
        middle = StepsWay.Round(Curved(Asked), round, HalfWide + 0.12f);
        float whole = -Mouth;
        for (int i = 0; i < middle.Count; i++)
        {
            if (i > 0) whole += (middle[i] - middle[i - 1]).magnitude;
            gone.Add(whole);
        }
        Out = (middle[middle.Count - 1] - middle[middle.Count - 9]).normalized;
        path = WornPath.Along(middle, HalfWide, 1f, PathGround.ForestFloor, seed);
        for (int i = 0; i < path.halfWide.Count; i++) path.halfWide[i] = HalfWide * Mathf.Lerp(0.88f, 1.3f, Seeded.Unit(seed, i / 6, 77));
    }

    public LedgesPass(LedgesKept kept) : this(kept.seed, true) => (bare, Seat, Left) = (kept.bare, kept.seat, kept.left);

    public LedgesPass(int seed) : this(seed, true)
    {
        for (int k = 0; k < GridLong; k++)
            for (int i = 0; i < GridWide; i++) bare[k * GridWide + i] = Shaped(new Vector2(GridLow.x + i * GridStep, GridLow.y + k * GridStep));
        Array.Copy(bare, cut, bare.Length);
        rock = new LedgesRock(seed, Dips, DipsTo);
        small = new LedgesRock(seed + 1, 0.04f, DipsTo);
        rock.Bedded(-9f, 24f);
        rock.Parted(new Vector3(-27f, -1.2f, -3f), new Vector3(33f, 13.6f, 41f), Stands);
        Apart();
        Filled();
        Stepped(StepStuff.Squared, 0.6f, 0.7f);
    }

    public void Stepped(StepStuff stuff, float age, float used)
    {
        Steps = new StepsLaid(path, Bare, stuff, age, used);
        for (int k = 0; k < GridLong; k++)
            for (int i = 0; i < GridWide; i++)
            {
                int n = k * GridWide + i;
                cut[n] = bare[n] - Steps.Under(new Vector2(GridLow.x + i * GridStep, GridLow.y + k * GridStep));
            }
    }

    static List<Vector2> Curved(Vector2[] by)
    {
        var to = new List<Vector2>();
        for (int i = 0; i + 1 < by.Length; i++)
        {
            Vector2 a = by[Mathf.Max(i - 1, 0)], b = by[i], c = by[i + 1], d = by[Mathf.Min(i + 2, by.Length - 1)];
            for (int n = 0; n < 8; n++)
            {
                float t = n / 8f, t2 = t * t, t3 = t2 * t;
                to.Add((b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * t2 + (b * 3f - a - c * 3f + d) * t3) * 0.5f);
            }
        }
        to.Add(by[by.Length - 1]);
        return to;
    }

    static float Told(Vector2[] by, float s)
    {
        if (s <= by[0].x) return by[0].y;
        for (int i = 1; i < by.Length; i++)
            if (s < by[i].x)
            {
                float t = (s - by[i - 1].x) / (by[i].x - by[i - 1].x), eased = t * t * (3f - 2f * t);
                return Mathf.Lerp(by[i - 1].y, by[i].y, Mathf.Lerp(t, eased, 0.35f));
            }
        return by[by.Length - 1].y;
    }

    public static float Floor(float s) => Told(Climb, s);

    public float Beside(Vector2 at, out float along)
    {
        float best = 1e9f, side = 1f;
        along = 0f;
        for (int i = 0; i + 1 < middle.Count; i++)
        {
            var way = middle[i + 1] - middle[i];
            float t = Vector2.Dot(at - middle[i], way) / way.sqrMagnitude;
            t = i == 0 ? Mathf.Min(t, 1f) : i + 2 == middle.Count ? Mathf.Max(t, 0f) : Mathf.Clamp01(t);
            var off = at - (middle[i] + way * t);
            float far = off.sqrMagnitude;
            if (far >= best) continue;
            best = far;
            side = way.x * off.y - way.y * off.x >= 0f ? 1f : -1f;
            along = gone[i] + way.magnitude * t;
        }
        return Mathf.Sqrt(best) * side;
    }

    public float AlongAt(Vector2 at)
    {
        Beside(at, out float along);
        return along;
    }

    public float Off(Vector2 at)
    {
        float best = 1e9f;
        foreach (var m in middle) best = Mathf.Min(best, (m - at).sqrMagnitude);
        return Mathf.Sqrt(best);
    }

    public Vector2 On(float along)
    {
        for (int i = 1; i < middle.Count; i++)
            if (gone[i] >= along) return Vector2.Lerp(middle[i - 1], middle[i], Mathf.Clamp01((along - gone[i - 1]) / Mathf.Max(gone[i] - gone[i - 1], 1e-4f)));
        return middle[middle.Count - 1];
    }

    public float In(Vector3 at) => Mathf.Min(rock.In(at), small.In(at));

    static float Bump(float at, float from, float to, float soft) => RiverNoise.Ease(from - soft, from, at) * (1f - RiverNoise.Ease(to, to + soft, at));

    float Gap(float across, float s)
    {
        float own = across < 0f ? 1.55f + 2.5f * Bump(s, 5.6f, 9.6f, 3f) + 1.1f * Bump(s, 17f, 21f, 3f) : 1.6f + 1.2f * Bump(s, 8f, 11f, 2.5f) + 1.5f * Bump(s, 14.5f, 17f, 2f);
        own += 0.3f * RiverNoise.Along(seed + (across < 0f ? 3 : 4), s / 3.1f) + 1.6f * RiverNoise.Ease(3.5f, -1f, s);
        return own + 1.5f * Mathf.Max(s - 35.5f, 0f);
    }

    float Front(Vector2 at) => at.y - (0.013f * at.x * at.x + 0.8f * RiverNoise.Along(seed + 5, at.x / 5f) - 0.4f);

    static float Hill(Vector2 at) => at.y < 0f ? 0.085f * at.y - 0.0009f * at.y * at.y : 0.34f * at.y - 0.0016f * at.y * at.y;

    float Mass(Vector2 at, float across, float s) => Mathf.Min(Front(at), Mathf.Abs(across) - Gap(across, s));

    float Top(Vector2 at, float across, float s) => Told(Tops, s) + 0.03f * Mathf.Min(Mathf.Abs(across), 16f) + 0.5f * RiverNoise.At(seed + 6, at.x / 7f, at.y / 7f);

    public float Falls(Vector2 at)
    {
        float over = Vector2.Dot(at - new Vector2(27.5f, 36.2f), new Vector2(0.86f, 0.51f));
        over += 1.4f * RiverNoise.Along(seed + 7, (at.x - at.y) / 9f);
        return over <= 0f ? 0f : -Mathf.Min(0.055f * over * over, Seaward * over + 0.4f);
    }

    float Shaped(Vector2 at)
    {
        float across = Beside(at, out float s), far = Mathf.Abs(across), floor = Floor(s), mass = Mass(at, across, s);
        float bank = 0.34f * Mathf.Max(far - 0.95f, 0f) + 0.09f * RiverNoise.At(seed + 8, at.x / 1.3f, at.y / 1.3f) * RiverNoise.Ease(0.5f, 1.4f, far);
        float low = Mathf.Lerp(floor + Mathf.Min(bank, 0.75f), Hill(at), RiverNoise.Ease(4.5f, 11f, far) * RiverNoise.Ease(6f, 0f, s));
        float top = Top(at, across, s) - 1.05f * (1f - RiverNoise.Ease(3.2f, 6.5f, mass)), up = RiverNoise.Ease(2f, 3.3f, mass);
        float ground = Mathf.Lerp(low, Mathf.Max(top, low), up);
        return ground + Falls(at) + 0.05f * RiverNoise.At(seed + 9, at.x / 0.8f, at.y / 0.8f) * RiverNoise.Ease(0.8f, 1.6f, far);
    }

    static float Read(float[] from, Vector2 at)
    {
        float x = Mathf.Clamp((at.x - GridLow.x) / GridStep, 0f, GridWide - 1.001f), z = Mathf.Clamp((at.y - GridLow.y) / GridStep, 0f, GridLong - 1.001f);
        int i = Mathf.FloorToInt(x), k = Mathf.FloorToInt(z), n = k * GridWide + i;
        float u = x - i, v = z - k;
        return Mathf.Lerp(Mathf.Lerp(from[n], from[n + 1], u), Mathf.Lerp(from[n + GridWide], from[n + GridWide + 1], u), v);
    }

    static bool Inside(Vector2 at) => at.x >= GridLow.x && at.y >= GridLow.y && at.x <= GridLow.x + (GridWide - 1) * GridStep && at.y <= GridLow.y + (GridLong - 1) * GridStep;

    public float Bare(Vector2 at) => Inside(at) ? Read(bare, at) : Shaped(at);

    public float Ground(Vector2 at) => Inside(at) ? Read(cut, at) : Shaped(at);

    public float Stood(Vector2 at) => Mathf.Max(Steps.Height(at), Bare(at) - 0.6f);

    float V(int a, int b) => Seeded.Unit(seed + 50, a, b);

    bool Stands(LedgeBlock b)
    {
        var at = new Vector2(b.at.x, b.at.z);
        float across = Beside(at, out float s), wide = 0.72f * (Mathf.Abs(b.x.x) * 0f + 0.5f * (b.half.x + b.half.z)), high = b.at.y - Floor(s), far = Mathf.Abs(across);
        if (s > 41f) return false;
        float jag = (V(b.bed, across < 0f ? 1 : 2) - 0.5f) * 1.25f, under = 0.95f * Bump(high, 0.9f, 2.3f, 0.8f), lip = 1.05f * RiverNoise.Ease(2.7f, 3.9f, high);
        float inCleft = far - wide - (Gap(across, s) + jag + under - lip), front = Front(at) - 0.8f * wide - 0.7f * jag - 0.5f * under + 0.5f * lip;
        float mass = Mathf.Min(inCleft, front);
        if (mass < -0.35f || mass > 6.5f) return false;
        float top = b.at.y + b.half.y * 0.9f, most = Top(at, across, s) + Falls(at);
        if (top > most + 0.15f + 0.85f * b.tone) return false;
        if (top < Bare(at) - 1.6f && mass > 3.8f) return false;
        return !Bars(b);
    }

    public bool Bars(LedgeBlock b)
    {
        float reach = b.reach + Clear;
        for (int i = 0; i + 1 < middle.Count; i++)
        {
            if ((middle[i] - new Vector2(b.at.x, b.at.z)).sqrMagnitude > reach * reach) continue;
            var ahead = (middle[i + 1] - middle[i]).normalized;
            if (Meets(b, middle[i], new Vector2(-ahead.y, ahead.x), Floor(gone[i]))) return true;
        }
        return false;
    }

    static bool Meets(LedgeBlock b, Vector2 at, Vector2 side, float floor)
    {
        for (int n = 0; n < 65; n++)
        {
            int x = n % 5 - 2, y = n / 5;
            if (y > 4 && (x == 2 || x == -2)) continue;
            var p = at + side * (x * 0.5f * Clear);
            if (LedgesRock.Off(b, new Vector3(p.x, floor + 0.22f + y * (HeadRoom - 0.22f) / 4f, p.y)) < 0.1f) return true;
        }
        return false;
    }

    void Lies(Vector2 at, float above, Vector3 half, float turned, float tips, float rolls, int own, float round_)
    {
        var turn = Quaternion.Euler(tips, turned, rolls);
        var b = rock.Block(new Vector3(at.x, Bare(at) + above, at.y), half, turn * Vector3.right, turn * Vector3.up, 900 + own, 77000 + own);
        b.at = new Vector3(at.x, Bare(at) + above, at.y);
        b.round = Mathf.Min(round_, 0.7f * Mathf.Min(half.x, Mathf.Min(half.y, half.z)));
        fallen.Add(b);
        (own >= Small ? small : rock).Stands(b);
    }

    void Apart()
    {
        float up = -0.2f;
        for (int k = 0; k < 4; k++)
        {
            float high = k == 0 ? 0.55f : Mathf.Lerp(0.3f, 0.52f, V(k, 5));
            up += high;
            Lies(new Vector2(1.5f + (V(k, 6) - 0.5f) * 0.3f, 7.5f + (V(k, 7) - 0.5f) * 0.3f), up, new Vector3(0.68f - 0.05f * k, high, 0.72f - 0.04f * k), -12f + 16f * V(k, 8), 3f, -4f + 3f * V(k, 9), k, 0.2f);
            up += high - 0.02f;
        }
        Lies(new Vector2(-2.35f, 10.2f), 0.75f, new Vector3(0.42f, 1.15f, 0.8f), 24f, -7f, 17f, 10, 0.2f);
        Lies(new Vector2(-2.3f, 4.2f), 0.2f, new Vector3(0.7f, 0.45f, 0.5f), 40f, 8f, -12f, 11, 0.22f);
        Lies(new Vector2(-1.75f, 5.7f), 0.02f, new Vector3(0.36f, 0.24f, 0.3f), 10f, -6f, 9f, 12, 0.14f);
        Lies(new Vector2(-0.5f, 14.4f), 0.35f, new Vector3(0.72f, 0.62f, 0.86f), 33f, 9f, 13f, 13, 0.24f);
        Lies(new Vector2(-1.5f, 15.6f), 0.15f, new Vector3(0.55f, 0.34f, 0.4f), -20f, -9f, 6f, 14, 0.18f);
        Lies(new Vector2(3.4f, 9.6f), 0.1f, new Vector3(0.5f, 0.38f, 0.65f), 62f, 12f, -8f, 15, 0.2f);
        Lies(new Vector2(-3.4f, -1.6f), 0.35f, new Vector3(1.15f, 0.8f, 0.85f), 28f, -10f, 8f, 16, 0.3f);
        Lies(new Vector2(4.6f, -2.4f), 0.2f, new Vector3(0.8f, 0.55f, 1.05f), -24f, 9f, 11f, 17, 0.28f);
        Lies(new Vector2(6.3f, -3.4f), 0f, new Vector3(0.5f, 0.32f, 0.45f), 12f, 5f, -13f, 18, 0.18f);
        var wedged = On(19.8f);
        Lies(wedged + new Vector2(-0.2f, 0.3f), Floor(19.8f) - Bare(wedged) + 3.6f, new Vector3(2.7f, 0.5f, 0.85f), 41f, 7f, 8f, 19, 0.24f);
        var end = middle[middle.Count - 1];
        var side = new Vector2(-Out.y, Out.x);
        for (int k = 0; k < 9; k++)
        {
            var at = end + Out * Mathf.Lerp(-5.5f, 1.8f, V(k, 21)) + side * Mathf.Lerp(-5.5f, 5.5f, (k + V(k, 22)) / 9f);
            Lies(at, -0.19f + 0.06f * V(k, 23), new Vector3(Mathf.Lerp(1.2f, 2.6f, V(k, 24)), 0.24f, Mathf.Lerp(1f, 1.9f, V(k, 25))), 360f * V(k, 26), 2f - 4f * V(k, 27), 3f - 6f * V(k, 28), 30 + k, 0.13f);
        }
        var sits = end - Out * 0.7f + side * 1.9f;
        float turned = Mathf.Atan2(Out.x, Out.y) * Mathf.Rad2Deg;
        var left = end + Out * 0.9f - side * 1.7f;
        float under = Bare(sits), beneath = Bare(left);
        float Of(Vector2 at, float level) => level - Bare(at);
        Lies(sits - side * 0.6f, Of(sits - side * 0.6f, under) + 0.1f, new Vector3(0.17f, 0.27f, 0.2f), turned + 4f, 0f, 3f, 50, 0.07f);
        Lies(sits + side * 0.62f, Of(sits + side * 0.62f, under) + 0.09f, new Vector3(0.2f, 0.27f, 0.18f), turned - 9f, 2f, -3f, 51, 0.07f);
        Lies(sits, 0.41f, new Vector3(0.98f, 0.075f, 0.25f), turned + 1.5f, 1.5f, 1f, 52, 0.05f);
        Seat = new Vector3(sits.x, under + 0.485f, sits.y);
        Lies(left, 0f, new Vector3(0.46f, 0.14f, 0.36f), turned, 0f, 0f, 60, 0.06f);
        Lies(left + side * 0.33f, Of(left + side * 0.33f, beneath) + 0.27f, new Vector3(0.07f, 0.24f, 0.22f), turned + 5f, 0f, 2f, 61, 0.035f);
        Lies(left - side * 0.32f, Of(left - side * 0.32f, beneath) + 0.26f, new Vector3(0.08f, 0.23f, 0.2f), turned - 4f, 0f, -3f, 62, 0.035f);
        Lies(left - Out * 0.02f, 0.54f, new Vector3(0.5f, 0.05f, 0.29f), turned + 3f, 2f, -2f, 63, 0.04f);
        float lies = beneath + 0.4f;
        while (lies > beneath && small.In(new Vector3(left.x, lies, left.y)) > 0f) lies -= 0.004f;
        Left = new Vector3(left.x, lies, left.y);
    }

    public bool Free(Vector2 at) => at.y < -9f || at.x > 32f && at.y < 50f && Falls(at) < -2f;

    public LedgesWalk Walk(float shifted) => new(In, Bare, new Vector2(-30f + shifted, -14f + shifted), new Vector2(40f, 54f), 15f, Finely);

    static readonly float[] Asks = { 0f, 0.075f, 0.02f, 0.11f, 0.045f };

    void Filled()
    {
        int own = 100;
        foreach (float shifted in Asks)
        {
            var walk = Walk(shifted);
            for (int round = 0; round < 12 && Fills(walk, ref own); round++) { }
        }
    }

    bool Fills(LedgesWalk walk, ref int own)
    {
        var done = new List<Vector3>();
        foreach (var at in walk.Held(Free))
            if (!done.Exists(d => (d - at).sqrMagnitude < 0.25f)) done.Add(at);
        foreach (var at in done) Fills(at, own++);
        foreach (var at in done) walk.Again(new Vector2(at.x, at.z), 1.3f);
        return done.Count > 0;
    }

    void Fills(Vector3 at, int own)
    {
        var b = rock.Block(at + Vector3.down * 0.05f, new Vector3(0.62f, 0.5f, 0.55f), rock.first, rock.bedUp, 900, 78000 + own);
        b.at = at + Vector3.down * 0.05f;
        b.rough = 0.35f;
        if (!Bars(b)) rock.Stands(b);
    }

    public List<LedgesGrown> Trees()
    {
        var to = new List<LedgesGrown>();
        for (int k = 0; k < 900 && to.Count < 190; k++)
        {
            float a = V(k, 31), b = V(k, 32);
            var at = new Vector2(Mathf.Lerp(-62f, 66f, a), Mathf.Lerp(-62f, 82f, b));
            float across = Beside(at, out float s), far = Mathf.Abs(across), over = Vector2.Dot(at - new Vector2(27.5f, 36.2f), new Vector2(0.86f, 0.51f));
            bool cleft = s > -1f && s < 42f;
            if (far < (cleft ? Gap(across, s) + 1.3f : 2.2f + 0.05f * Mathf.Abs(Mathf.Min(s, 0f)))) continue;
            if (over > -7f && far < 22f || over > 2f) continue;
            if (Mathf.Abs(Front(at)) < 1.8f && Mathf.Abs(at.x) < 22f) continue;
            bool clear = true;
            foreach (var t in to) clear &= (new Vector2(t.at.x, t.at.z) - at).sqrMagnitude > (V(k, 33) < 0.2f ? 2.5f : 14f);
            if (!clear) continue;
            to.Add(new LedgesGrown { at = new Vector3(at.x, Bare(at) - 0.1f, at.y), up = Vector3.up, size = Mathf.Lerp(0.6f, 1.25f, V(k, 34)), turn = V(k, 35) * 360f, kind = V(k, 36) < 0.6f ? 0 : 1 });
        }
        return to;
    }

    public List<LedgesGrown> Ferns(LedgesSkin skin)
    {
        var to = new List<LedgesGrown>();
        for (int i = 0; i < skin.verts.Count; i++)
        {
            var at = skin.verts[i];
            var t = skin.told[i];
            if (Seeded.Unit(seed + 60, i, 1) > 0.02f || t.b > 0.62f || t.a < 0.16f || skin.normals[i].y < 0.1f) continue;
            float far = Mathf.Abs(Beside(new Vector2(at.x, at.z), out float s));
            if (far < 1.25f || far > 6f || s < -3f || s > 38f || skin.beds[i].y < 0.3f) continue;
            if (Crowded(to, at, 0.75f)) continue;
            to.Add(new LedgesGrown { at = at, up = (skin.normals[i] + Vector3.up * 0.7f).normalized, size = Mathf.Lerp(0.22f, 0.5f, Seeded.Unit(seed + 60, i, 2)), turn = 360f * Seeded.Unit(seed + 60, i, 3), kind = 1 });
        }
        for (int k = 0; k < 1500; k++)
        {
            float s = Mathf.Lerp(-7f, 38f, V(k, 41)), out_ = Mathf.Lerp(1.3f, 6f, V(k, 42) * V(k, 42)) * (V(k, 43) < 0.5f ? -1f : 1f);
            var on = On(s);
            var ahead = (On(s + 0.4f) - On(s - 0.4f)).normalized;
            var at = on + new Vector2(-ahead.y, ahead.x) * out_;
            float g = Bare(at);
            if (RiverNoise.At(seed + 61, at.x / 1.9f, at.y / 1.9f) < 0.18f || rock.In(new Vector3(at.x, g + 0.1f, at.y)) < 0.12f || Steps.Beneath(at, out var st, out float t, out float ac) && Steps.Blend(st, t, ac) > 0.1f) continue;
            var p = new Vector3(at.x, g, at.y);
            if (!Crowded(to, p, 0.55f)) to.Add(new LedgesGrown { at = p, up = Vector3.up, size = Mathf.Lerp(0.35f, 0.8f, V(k, 44)), turn = 360f * V(k, 45), kind = 0 });
        }
        return to;
    }

    static bool Crowded(List<LedgesGrown> to, Vector3 at, float by)
    {
        foreach (var g in to)
            if ((g.at - at).sqrMagnitude < by * by) return true;
        return false;
    }
}
