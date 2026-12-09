using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The mountain test ground (C143's biome grounds, the user 2026-12-08): an alpine valley 640 m square, no seed, made as a glacier left it and as rock, rain and a stream have worked it since. A cirque in the south holds a tarn under its north-facing headwall, whose crest is a sharp arete with a horn at its west end; a rock step (the riegel) of ice-smoothed knobs drops north from the tarn's lip to a flat meadow bench, the floor of a lake the terminal moraine dammed and the stream has since cut down through; lateral moraines run along both sides. The walls are first given buttresses and couloirs, then rained on (droplets started by a fixed hash), then shed rock that rolls down and comes to rest at its angle of repose as talus cones and aprons; the steep rock then steadied over its neighbours (Steadied), so the rain's pits and spikes on a face do not stand as teeth; last the stream is cut from the tarn's outlet down the riegel and across the bench. Metres, x east and z north from its south-west corner; every unevenness is a fixed hash of the place, never a seed.
public enum MountainCover { Grass, Moss, Earth, Rock, Scree, Shingle, Snow, Mud, Water }

public readonly struct MountainPlace
{
    public readonly float s, d, side, q;

    public MountainPlace(float s, float d, float side, float q)
    {
        this.s = s;
        this.d = d;
        this.side = side;
        this.q = q;
    }

    public float Across => side * d;
}

public readonly struct MountainLook
{
    public readonly float rock, scree, shingle, earth, moss, mud, snow, water, lush;

    public MountainLook(float rock, float scree, float shingle, float earth, float moss, float mud, float snow, float water, float lush)
    {
        this.rock = rock;
        this.scree = scree;
        this.shingle = shingle;
        this.earth = earth;
        this.moss = moss;
        this.mud = mud;
        this.snow = snow;
        this.water = water;
        this.lush = lush;
    }

    public float Grass => Mathf.Max(0f, 1f - rock - scree - shingle - earth - moss - mud - snow - water);

    public MountainCover Most
    {
        get
        {
            var most = MountainCover.Grass;
            float w = Grass;
            if (moss > w) { most = MountainCover.Moss; w = moss; }
            if (earth > w) { most = MountainCover.Earth; w = earth; }
            if (rock > w) { most = MountainCover.Rock; w = rock; }
            if (scree > w) { most = MountainCover.Scree; w = scree; }
            if (shingle > w) { most = MountainCover.Shingle; w = shingle; }
            if (snow > w) { most = MountainCover.Snow; w = snow; }
            if (mud > w) { most = MountainCover.Mud; w = mud; }
            if (water > w) most = MountainCover.Water;
            return most;
        }
    }
}

public readonly struct MountainStream
{
    public readonly float from, along, half, plain, surface, bed, inside, outside;

    public MountainStream(float from, float along, float half, float plain, float surface, float bed, float inside, float outside)
    {
        this.outside = outside;
        this.from = from;
        this.along = along;
        this.half = half;
        this.plain = plain;
        this.surface = surface;
        this.bed = bed;
        this.inside = inside;
    }
}

public sealed class MountainLine
{
    public readonly Vector2[] points;
    public readonly float[] along;
    readonly int[][] cells;
    readonly float from, cell;
    readonly int count;

    public MountainLine(Vector2[] knots, int steps, float reach, float from, float to, float cell)
    {
        points = Curve(knots, steps);
        along = new float[points.Length];
        for (int i = 1; i < points.Length; i++) along[i] = along[i - 1] + Vector2.Distance(points[i - 1], points[i]);
        this.from = from;
        this.cell = cell;
        count = Mathf.CeilToInt((to - from) / cell);
        cells = new int[count * count][];
        float pad = reach + cell * 0.75f;
        for (int j = 0; j < count; j++)
            for (int i = 0; i < count; i++)
            {
                var middle = new Vector2(from + (i + 0.5f) * cell, from + (j + 0.5f) * cell);
                var near = new List<int>();
                for (int k = 0; k < points.Length - 1; k++)
                    if (Foot(middle, k, out _) <= pad) near.Add(k);
                cells[j * count + i] = near.ToArray();
            }
    }

    public float Length => along[along.Length - 1];

    public Vector2 At(float s)
    {
        int k = Segment(s);
        float t = Mathf.Clamp01((s - along[k]) / Mathf.Max(1e-4f, along[k + 1] - along[k]));
        return Vector2.Lerp(points[k], points[k + 1], t);
    }

    public Vector2 Direction(float s)
    {
        int k = Segment(s);
        return (points[k + 1] - points[k]).normalized;
    }

    public bool Nearest(Vector2 p, out float distance, out float at, out float side)
    {
        distance = float.MaxValue;
        at = 0f;
        side = 1f;
        int ci = Mathf.FloorToInt((p.x - from) / cell), cj = Mathf.FloorToInt((p.y - from) / cell);
        if (ci < 0 || cj < 0 || ci >= count || cj >= count) return false;
        var near = cells[cj * count + ci];
        foreach (int k in near)
        {
            float d = Foot(p, k, out float t);
            if (d >= distance) continue;
            distance = d;
            at = Mathf.Lerp(along[k], along[k + 1], t);
            var ab = points[k + 1] - points[k];
            side = ab.x * (p.y - points[k].y) - ab.y * (p.x - points[k].x) >= 0f ? 1f : -1f;
        }
        return near.Length > 0;
    }

    int Segment(float s)
    {
        int lo = 0, hi = along.Length - 2;
        if (s <= 0f) return 0;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (along[mid] <= s) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }

    float Foot(Vector2 p, int k, out float t)
    {
        var a = points[k];
        var ab = points[k + 1] - a;
        t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }

    static Vector2[] Curve(Vector2[] k, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < k.Length - 1; i++)
        {
            var p0 = k[Mathf.Max(0, i - 1)];
            var p1 = k[i];
            var p2 = k[i + 1];
            var p3 = k[Mathf.Min(k.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(k[k.Length - 1]);
        return line.ToArray();
    }
}

public static class MountainGround
{
    public const float Size = 640f, Cell = 1f, TarnLevel = 100f, Repose = 0.7f;
    public const float SnowFrom = 232f, TreesFullTo = 80f, TreesTo = 98f, TreesFrom = 50f;
    public const float CrestRadius = 155f, BackFall = 1.25f;
    public const float StreamDepth = 0.35f, BenchCut = 1.7f, RiegelCut = 0.7f;
    public const int Wide = 641;

    public static readonly Vector2 Cirque = new(320f, 245f);
    public static readonly Vector2 Horn = new(196f, 56f);
    public static readonly Vector2 Shoulder = new(468f, 74f);
    public static readonly Vector2 Tarn = new(316f, 258f);
    public const float TarnLong = 62f, TarnShort = 47f, TarnTurn = 0.26f, TarnBed = 90.5f;
    public static readonly Vector2 Site = new(313f, 554f);

    public static readonly Vector2[] Axis =
    {
        new(320f, 245f), new(314f, 320f), new(302f, 410f), new(294f, 500f), new(300f, 580f), new(312f, 660f), new(318f, 800f), new(320f, 1100f),
    };

    public static readonly (float s, float floor)[] Floors =
    {
        (-600f, 103f), (0f, 103f), (66f, 102f), (96f, 92.5f), (114f, 90f), (150f, 65f), (176f, 62.2f), (356f, 57.2f), (430f, 47f), (540f, 33f), (1000f, 0f),
    };

    public static readonly (float s, float o)[] StreamCourse =
    {
        (30f, 3f), (56f, 5f), (72f, 9f), (88f, 4f), (104f, -5f), (122f, -2f), (142f, 7f), (166f, 11f), (190f, 1f), (212f, -14f), (236f, -17f),
        (258f, -4f), (280f, 13f), (303f, 19f), (326f, 6f), (346f, -9f), (364f, -6f), (386f, 4f), (420f, 2f), (520f, -6f), (760f, 0f),
    };

    static readonly MountainLine axis = new(Axis, 6, 2000f, -1200f, 1840f, 760f);
    static readonly (float s, float o, float high, float wide, float stoss, float lee)[] knobs = Knobs();
    static readonly MountainLine stream = new(StreamKnots(), 10, 30f, -200f, 900f, 16f);
    public static readonly (float s, float o)[][] OldCourses =
    {
        new (float, float)[] { (196f, 4f), (214f, 18f), (236f, 30f), (262f, 34f), (282f, 22f), (300f, 34f), (322f, 42f), (340f, 30f) },
        new (float, float)[] { (250f, -12f), (270f, -34f), (290f, -46f), (312f, -49f), (330f, -45f), (352f, -32f) },
    };

    static readonly MountainLine[] oldCourses = { new(Knots(OldCourses[0]), 10, 12f, -200f, 900f, 16f), new(Knots(OldCourses[1]), 10, 12f, -200f, 900f, 16f) };

    public static float OldChannel(float x, float z)
    {
        float most = 0f;
        foreach (var line in oldCourses)
        {
            if (!line.Nearest(new Vector2(x, z), out float d, out float at, out _)) continue;
            float half = 2.2f + 0.8f * TestGround.Noise(at / 15f, 0.5f, 233);
            float fade = Ease(Mathf.Clamp01(at / 12f)) * Ease(Mathf.Clamp01((line.Length - at) / 12f));
            float depth = (0.45f + 0.15f * TestGround.Noise(at / 20f, 1.5f, 234)) * fade;
            if (d < half + 2f) most = Mathf.Max(most, depth * (1f - Ease(Mathf.Clamp01((d - half * 0.5f) / (half * 0.5f + 2f)))));
        }
        return most;
    }

    public static MountainLine StreamLine => Built.stream;

    public static float Height(float x, float z)
    {
        var g = Built.grid;
        if (x >= 0f && z >= 0f && x <= Size && z <= Size) return Sample(g.height, x, z);
        float cx = Mathf.Clamp(x, 0f, Size), cz = Mathf.Clamp(z, 0f, Size);
        float past = Mathf.Max(Mathf.Abs(x - cx), Mathf.Abs(z - cz));
        float fade = 1f - Ease(Mathf.Clamp01(past / 40f));
        return Base(x, z) + (Sample(g.height, cx, cz) - Base(cx, cz)) * fade;
    }

    public static float Talus(float x, float z) => Sample(Built.grid.talus, Mathf.Clamp(x, 0f, Size), Mathf.Clamp(z, 0f, Size));

    public static float Cut(float x, float z) => Sample(Built.grid.cut, Mathf.Clamp(x, 0f, Size), Mathf.Clamp(z, 0f, Size));

    public static float Fallen(float x, float z) => Sample(Built.grid.traffic, Mathf.Clamp(x, 0f, Size), Mathf.Clamp(z, 0f, Size));

    public static bool InTarn(float x, float z)
    {
        int i = Mathf.RoundToInt(x), j = Mathf.RoundToInt(z);
        if (i < 0 || j < 0 || i >= Wide || j >= Wide) return false;
        return Built.grid.tarn[j * Wide + i];
    }

    public static float WaterAt(float x, float z)
    {
        if (InTarn(x, z)) return TarnLevel;
        var r = StreamAt(x, z);
        return r.from < r.half + r.plain + 1f ? r.surface : float.NegativeInfinity;
    }

    public static bool Wet(float x, float z) => Height(x, z) < WaterAt(x, z);

    public static MountainStream StreamAt(float x, float z) => Built.StreamAt(x, z);

    public static float Slope(float x, float z)
    {
        const float h = 1f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static float Northness(float x, float z)
    {
        const float h = 2f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        float len = Mathf.Sqrt(dx * dx + dz * dz);
        return len < 1e-4f ? 0f : -dz / len * Mathf.Clamp01(len / 0.4f);
    }

    public static float Hollow(float x, float z)
    {
        const float h = 6f;
        float around = (Height(x + h, z) + Height(x - h, z) + Height(x, z + h) + Height(x, z - h)) * 0.25f;
        return around - Height(x, z);
    }

    public static MountainPlace Place(float x, float z)
    {
        var p = new Vector2(x, z);
        axis.Nearest(p, out float d, out float s, out float side);
        float quarter = CrestRadius * Mathf.PI * 0.5f;
        if (s <= 0.01f)
        {
            var a = axis.points[0];
            var dir = axis.Direction(0f);
            var v = p - a;
            float forward = Vector2.Dot(v, dir);
            if (forward < 0f)
            {
                float r = v.magnitude;
                float past = Mathf.Acos(Mathf.Clamp(forward / Mathf.Max(r, 1e-4f), -1f, 1f)) - Mathf.PI * 0.5f;
                return new MountainPlace(forward, r, side, side * (quarter - past * CrestRadius));
            }
        }
        return new MountainPlace(s, d, side, side * (quarter + s));
    }

    public static float FloorAt(float s) => Along(Floors, s);

    public static float FloorHalf(float s) => s <= 0f ? 80f : Mathf.Lerp(80f, 64f, Ease(Mathf.Clamp01(s / 170f)));

    public static float WallRun(float s) => s <= 0f ? 150f : Mathf.Lerp(150f, 188f, Ease(Mathf.Clamp01(s / 170f)));

    public static float Lobed(MountainPlace m) => WallRun(m.s) * (1f + 0.2f * TestGround.Noise(m.q / 115f, 0.3f, 207) + 0.08f * TestGround.Noise(m.q / 46f, 0.7f, 208));

    public static float Up(MountainPlace m) => (m.d - FloorHalf(m.s)) / Lobed(m);

    public static float CrestAt(float x, float z, float s, float q)
    {
        float c = s <= 0f ? 300f : s < 160f ? Mathf.Lerp(300f, 252f, Ease(s / 160f)) : s < 420f ? Mathf.Lerp(252f, 222f, Ease((s - 160f) / 260f)) : Mathf.Lerp(222f, 190f, Ease(Mathf.Clamp01((s - 420f) / 400f)));
        c += 26f * TestGround.Noise(x / 105f, z / 105f, 211) + 9f * TestGround.Noise(x / 34f, z / 34f, 212);
        c -= 34f * Ease(Mathf.Clamp01(TestGround.Noise(q / 52f, 1.3f, 213) * 2.2f - 0.5f)) + 12f * Ease(Mathf.Clamp01(TestGround.Noise(q / 17f, 2.3f, 214) * 2f - 0.4f));
        c += 78f * Bump(x, z, Horn, 62f) + 34f * Bump(x, z, Shoulder, 55f);
        return c;
    }

    public static float Base(float x, float z)
    {
        var m = Place(x, z);
        float f = FloorHalf(m.s), g = Lobed(m), floor = FloorAt(m.s), crest = CrestAt(x, z, m.s, m.q);
        float rise = m.s <= 60f ? 3f : Mathf.Lerp(3f, 0.6f, Ease(Mathf.Clamp01((m.s - 60f) / 120f)));
        float u = (m.d - f) / g;
        float h;
        if (u <= 0f) h = floor + rise * (m.d / f) * (m.d / f);
        else if (u < 1f) h = floor + rise + (crest - floor - rise) * Profile(u);
        else h = crest - (m.d - f - g) * BackFall;
        h += Ribs(m, u) + Floored(x, z, m, u) + Moraine(m) + Knobbed(m) - OldChannel(x, z);
        return Basin(x, z, h);
    }

    public static float Profile(float u) => 0.5f * (1f - Mathf.Pow(1f - u, 1.5f)) + 0.5f * Mathf.Pow(u, 3f);

    public static float Ribs(MountainPlace m, float u)
    {
        float wall = Ease(Mathf.Clamp01(u / 0.3f)) * (u < 1f ? 1f : 1f - 0.5f * Ease(Mathf.Clamp01((u - 1f) / 0.6f)));
        if (wall <= 0f) return 0f;
        float q = m.q + 24f * TestGround.Noise(m.q / 70f, m.d / 60f, 201) + 6f * TestGround.Noise(m.q / 20f, m.d / 25f, 206);
        float n = TestGround.Noise(q / 36f, m.d / 95f, 202) + 0.55f * TestGround.Noise(q / 14f, m.d / 40f, 203) + 0.25f * TestGround.Noise(q / 5f, m.d / 14f, 204);
        float band = 0.6f + 0.4f * TestGround.Noise(q / 140f, 0.5f, 205);
        return 22f * wall * band * n;
    }

    public static float Moraine(MountainPlace m)
    {
        float o = m.Across, s = m.s;
        float best = 0f;
        if (s > 18f && s < 380f)
        {
            float on = Ease(Mathf.Clamp01((s - 18f) / 45f));
            float side = Mathf.Sign(o == 0f ? 1f : o);
            float crestO = side * (FloorHalf(s) - 17f + 7f * TestGround.Noise(s / 60f, side * 3f, 221) + 3f * TestGround.Noise(s / 19f, side * 4f, 230));
            float breached = Ease(Mathf.Clamp01(1.7f + 3f * TestGround.Noise(s / 26f, side * 9f, 232)));
            float high = on * breached * (11f + 4f * TestGround.Noise(s / 55f, side * 5f, 222) + 1.5f * TestGround.Noise(s / 17f, side * 7f, 223));
            float off = (o - crestO) * side;
            float wide = off < 0f ? high / 0.5f : high / 0.6f;
            if (high > 0f) best = Mathf.Max(best, Ridge(off, wide, high));
        }
        float half = FloorHalf(s) + 14f;
        if (Mathf.Abs(o) < half + 20f)
        {
            float across = Mathf.Clamp01(Mathf.Abs(o) / half);
            float crestS = 358f + 14f * (1f - across * across) + 3f * TestGround.Noise(o / 20f, 1.5f, 224);
            float high = 9.5f + 3f * TestGround.Noise(o / 30f, 2.5f, 225) + 1.2f * TestGround.Noise(o / 9f, 3.5f, 226);
            float off = s - crestS;
            float wide = off < 0f ? high / 0.6f : high / 0.38f;
            best = Mathf.Max(best, Ridge(off, wide, high) * (1f - Ease(Mathf.Clamp01((Mathf.Abs(o) - half) / 20f))));
            float recS = 252f + 8f * (1f - across * across) + 2f * TestGround.Noise(o / 15f, 4.5f, 227);
            float broken = Ease(Mathf.Clamp01(0.5f + 2.2f * TestGround.Noise(o / 22f, 5.5f, 228)));
            float recHigh = (2.2f + 0.8f * TestGround.Noise(o / 8f, 6.5f, 229)) * broken;
            best = Mathf.Max(best, Ridge(s - recS, recHigh / 0.4f, recHigh));
        }
        return best;
    }

    public static float Knobbed(MountainPlace m)
    {
        if (m.s < 40f || m.s > 175f || m.d > FloorHalf(m.s) + 30f) return 0f;
        float best = 0f, o = m.Across;
        foreach (var k in knobs)
        {
            float ds = m.s - k.s, dO = o - k.o;
            if (Mathf.Abs(dO) > k.wide || ds < -k.stoss || ds > k.lee) continue;
            float a = ds < 0f ? ds / k.stoss : ds / k.lee, c = dO / k.wide;
            float r = Mathf.Sqrt(a * a + c * c);
            if (r >= 1f) continue;
            float shape = ds < 0f ? 1f - r * r : Mathf.Sqrt(1f - r * r);
            best = Mathf.Max(best, k.high * shape);
        }
        float rough = Mathf.Clamp01((m.s - 60f) / 15f) * Mathf.Clamp01((170f - m.s) / 15f);
        return best + rough * 1.4f * TestGround.Noise(m.s / 9f, o / 9f, 231);
    }

    public static float Basin(float x, float z, float h)
    {
        float c = Mathf.Cos(TarnTurn), sn = Mathf.Sin(TarnTurn);
        float dx = x - Tarn.x, dz = z - Tarn.y;
        float a = (c * dx + sn * dz) / TarnLong, b = (-sn * dx + c * dz) / TarnShort;
        float e = a * a + b * b;
        e += 0.18f * TestGround.Noise(x / 22f, z / 22f, 241) + 0.06f * TestGround.Noise(x / 7f, z / 7f, 242);
        if (e > 1.6f) return h;
        float bed = TarnBed + 11.2f * Mathf.Pow(Mathf.Max(0f, e), 0.85f);
        return Mathf.Min(h, bed);
    }

    public static MountainLook Look(float x, float z)
    {
        float h = Height(x, z);
        return Look(x, z, h, Slope(x, z), Hollow(x, z));
    }

    public static MountainCover Cover(float x, float z) => Look(x, z).Most;

    public static MountainLook Look(float x, float z, float h, float slope, float hollow)
    {
        float ws = WaterAt(x, z);
        if (h < ws - 0.02f) return new MountainLook(0f, 0f, 0f, 0f, 0f, 0f, 0f, 1f, 0f);
        var m = Place(x, z);
        var r = StreamAt(x, z);
        float talus = Talus(x, z), fallen = Fallen(x, z), cut = Cut(x, z), north = Northness(x, z);
        float u = Up(m);

        float high = Ease(Mathf.Clamp01((h - SnowFrom + 18f * north + 10f * TestGround.Noise(x / 30f, z / 30f, 251)) / 22f));
        float snow = high * (1f - Ease(Mathf.Clamp01((slope - 0.95f) / 0.35f)));
        float fed = Mathf.Max(Ease(Mathf.Clamp01((hollow - 0.2f) / 0.5f)), Ease(Mathf.Clamp01((fallen - 6f) / 20f)));
        float bed = talus > 0.6f && north > 0.35f && h > 104f && h < 175f ? fed * Patch(x, z, 11f, 252) * Ease(Mathf.Clamp01((north - 0.35f) / 0.3f)) * Ease(Mathf.Clamp01((talus - 0.6f) / 2f)) : 0f;
        snow = Mathf.Max(snow, bed * 0.95f);

        float crag = Ease(Mathf.Clamp01((slope - 0.88f - 0.3f * (1f - Ease(Mathf.Clamp01((h - 70f) / 70f))) + 0.12f * TestGround.Noise(x / 6f, z / 6f, 253)) / 0.3f)) * (1f - Ease(Mathf.Clamp01((talus - 0.3f) / 0.6f)));
        float riegel = m.s > 62f && m.s < 160f && u < 0.15f ? Ease(Mathf.Clamp01((slope - 0.18f) / 0.25f)) * Ease(Mathf.Clamp01(0.4f + 1.6f * TestGround.Noise(x / 11f, z / 11f, 254))) * (1f - Ease(Mathf.Clamp01(talus / 0.5f))) : 0f;
        float bare = h > 175f ? Ease(Mathf.Clamp01((slope - 0.55f) / 0.3f)) : 0f;
        float rock = Mathf.Max(crag, Mathf.Max(riegel, bare));

        float loose = Ease(Mathf.Clamp01((talus - 0.35f) / 0.9f));
        float live = Mathf.Clamp01(0.35f + fallen / 25f + (h - TreesTo) / 60f + 0.3f * TestGround.Noise(x / 13f, z / 13f, 255));
        float scree = loose * live * Ease(Mathf.Clamp01((slope - 0.2f) / 0.2f));

        float gravel = 0f;
        if (r.from < r.half + r.plain + 0.5f && r.from > r.half - 0.4f)
            gravel = Ease(Mathf.Clamp01((r.surface + 0.45f - h) / 0.3f)) * Mathf.Clamp01(0.45f + 0.9f * r.inside + 0.4f * TestGround.Noise(x / 4f, z / 4f, 256));
        float shore = InTarnReach(x, z) && h < TarnLevel + 0.6f && north < 0.2f ? Ease(Mathf.Clamp01((TarnLevel + 0.6f - h) / 0.4f)) * Patch(x, z, 18f, 257) : 0f;
        float crestStones = MoraineCrest(m) * Ease(Mathf.Clamp01(0.3f + 1.5f * TestGround.Noise(x / 5f, z / 5f, 258)));
        float shingle = Mathf.Max(gravel, Mathf.Max(shore, 0.7f * crestStones));

        float bank = r.from < r.half + r.plain + 6f && r.from > r.half + r.plain - 0.5f ? Ease(Mathf.Clamp01((slope - 0.35f) / 0.2f)) : 0f;
        float raw = Moraine(m) > 1.5f ? Ease(Mathf.Clamp01((slope - 0.5f) / 0.15f)) * Ease(Mathf.Clamp01(0.3f + 1.4f * TestGround.Noise(x / 7f, z / 7f, 259))) : 0f;
        float gully = cut < -0.8f && u > 0.05f ? Ease(Mathf.Clamp01((-cut - 0.8f) / 1.5f)) * 0.8f : 0f;
        bank *= Ease(Mathf.Clamp01(0.2f + 1.5f * TestGround.Noise(x / 5f, z / 5f, 265))) * (r.inside > 0.02f ? 0f : Mathf.Clamp01(r.outside * 2.5f));
        float earth = Mathf.Max(bank, Mathf.Max(raw, gully)) * 0.9f;

        float nearWater = r.from < 40f ? 1f - Mathf.Clamp01((r.from - r.half - r.plain) / 18f) : 0f;
        float toe = talus > 0.05f && talus < 1.2f && slope < 0.25f ? 0.6f : 0f;
        float bench = m.s > 176f && m.s < 352f && u < 0.02f && Moraine(m) < 0.6f ? 0.3f + 2f * OldChannel(x, z) : 0f;
        float wet = Mathf.Clamp01(Mathf.Max(nearWater * 0.8f, Mathf.Max(toe, bench)) + 1.2f * hollow + 0.25f * TestGround.Noise(x / 16f, z / 16f, 261));
        float flat = 1f - Ease(Mathf.Clamp01((slope - 0.08f) / 0.15f));
        float moss = Ease(Mathf.Clamp01((wet - 0.55f) / 0.3f)) * flat * Patch(x, z, 14f, 262);
        moss = Mathf.Max(moss, snow > 0.05f ? 0f : bed > 0f ? 0f : Ease(Mathf.Clamp01((north - 0.5f) / 0.3f)) * Ease(Mathf.Clamp01((h - 104f) / 20f)) * 0.5f);
        float mud = Ease(Mathf.Clamp01((wet - 0.85f) / 0.2f)) * flat * Patch(x, z, 9f, 263) * 0.8f;
        float tarnMud = InTarnReach(x, z) && h < TarnLevel + 0.3f ? Ease(Mathf.Clamp01((TarnLevel + 0.3f - h) / 0.25f)) * (1f - shore) * 0.9f : 0f;
        mud = Mathf.Max(mud, tarnMud);

        float lush = Mathf.Clamp01(0.4f + 0.5f * wet - 0.004f * (h - 60f) + 0.6f * hollow + 0.15f * TestGround.Noise(x / 9f, z / 9f, 264));

        float rest = 1f;
        snow = Mathf.Min(snow, rest);
        rest -= snow;
        rock = Mathf.Min(rock, rest);
        rest -= rock;
        scree = Mathf.Min(scree, rest);
        rest -= scree;
        shingle = Mathf.Min(shingle, rest);
        rest -= shingle;
        mud = Mathf.Min(mud, rest);
        rest -= mud;
        earth = Mathf.Min(earth, rest);
        rest -= earth;
        moss = Mathf.Min(moss, rest);
        return new MountainLook(rock, scree, shingle, earth, moss, mud, snow, 0f, lush);
    }

    public static float MoraineCrest(MountainPlace m)
    {
        float here = Moraine(m);
        if (here < 2f) return 0f;
        return Ease(Mathf.Clamp01((here - 2f) / 4f)) * 0.6f;
    }

    public static bool InTarnReach(float x, float z)
    {
        float c = Mathf.Cos(TarnTurn), sn = Mathf.Sin(TarnTurn);
        float dx = x - Tarn.x, dz = z - Tarn.y;
        float a = (c * dx + sn * dz) / TarnLong, b = (-sn * dx + c * dz) / TarnShort;
        return a * a + b * b < 1.8f;
    }

    public static float Patch(float x, float z, float across, int salt)
    {
        float wx = x + 0.45f * across * TestGround.Noise(x / (across * 0.8f), z / (across * 0.8f), salt + 1);
        float wz = z + 0.45f * across * TestGround.Noise(x / (across * 0.8f), z / (across * 0.8f), salt + 2);
        float n = TestGround.Noise(wx / across, wz / across, salt) + 0.35f * TestGround.Noise(wx / (across * 0.3f), wz / (across * 0.3f), salt + 3);
        return Ease(Mathf.Clamp01((n + 0.05f) / 0.3f));
    }

    public static Vector2 OnValley(float s, float o)
    {
        var at = axis.At(s);
        var dir = axis.Direction(s);
        return at + new Vector2(-dir.y, dir.x) * o;
    }

    public static float Ease(float t) => t * t * (3f - 2f * t);

    static float Ridge(float off, float wide, float high)
    {
        if (wide <= 0f) return 0f;
        float t = 1f - Mathf.Abs(off) / wide;
        return t <= 0f ? 0f : high * Mathf.Pow(t, 1.35f) * (1f - 0.25f * (1f - t) * (1f - t));
    }

    static float Bump(float x, float z, Vector2 at, float reach)
    {
        float dx = x - at.x, dz = z - at.y;
        return Mathf.Exp(-(dx * dx + dz * dz) / (reach * reach));
    }

    static float Floored(float x, float z, MountainPlace m, float u)
    {
        float on = 1f - Ease(Mathf.Clamp01((u - 0.05f) / 0.25f));
        if (on <= 0f) return 0f;
        float cirque = 1f - Ease(Mathf.Clamp01((m.s - 40f) / 30f));
        float hummocks = 1.1f * TestGround.Noise(x / 15f, z / 15f, 271) + 0.4f * TestGround.Noise(x / 6f, z / 6f, 272);
        float lake = 0.16f * TestGround.Noise(x / 40f, z / 40f, 273) + 0.025f * TestGround.Noise(x / 9f, z / 9f, 274);
        float benchOn = Ease(Mathf.Clamp01((m.s - 165f) / 20f)) * (1f - Ease(Mathf.Clamp01((m.s - 350f) / 20f)));
        return on * (cirque * hummocks + benchOn * lake);
    }

    static float Along((float s, float floor)[] table, float s)
    {
        if (s <= table[0].s) return table[0].floor;
        for (int i = 1; i < table.Length; i++)
            if (s <= table[i].s)
                return Mathf.Lerp(table[i - 1].floor, table[i].floor, Ease((s - table[i - 1].s) / (table[i].s - table[i - 1].s)));
        return table[table.Length - 1].floor;
    }

    static (float, float, float, float, float, float)[] Knobs()
    {
        var all = new List<(float, float, float, float, float, float)>();
        for (int k = 0; all.Count < 16 && k < 200; k++)
        {
            float s = 64f + 98f * (TestGround.Hash(k, 1, 281) * 0.5f + 0.5f);
            float o = 58f * TestGround.Hash(k, 2, 281);
            bool near = false;
            foreach (var other in all)
                if (Mathf.Abs(other.Item1 - s) < 12f && Mathf.Abs(other.Item2 - o) < 14f) near = true;
            if (near) continue;
            float u = TestGround.Hash(k, 3, 281) * 0.5f + 0.5f;
            all.Add((s, o, 1.8f + 4.5f * u * u, 8f + 9f * (TestGround.Hash(k, 4, 281) * 0.5f + 0.5f), 13f + 12f * u, 3.5f + 3f * (TestGround.Hash(k, 5, 281) * 0.5f + 0.5f)));
        }
        return all.ToArray();
    }

    static Vector2[] StreamKnots() => Knots(StreamCourse);

    static Vector2[] Knots((float s, float o)[] course)
    {
        var k = new Vector2[course.Length];
        for (int i = 0; i < k.Length; i++) k[i] = OnValley(course[i].s, course[i].o);
        return k;
    }

    static float Sample(float[] f, float x, float z)
    {
        int i = Mathf.Min((int)x, Wide - 2), j = Mathf.Min((int)z, Wide - 2);
        float fx = x - i, fz = z - j;
        int k = j * Wide + i;
        return Mathf.Lerp(Mathf.Lerp(f[k], f[k + 1], fx), Mathf.Lerp(f[k + Wide], f[k + Wide + 1], fx), fz);
    }

    public static float StreamHalf(float at, float x, float z)
    {
        float s = Mathf.Lerp(1.4f, 2.1f, Ease(Mathf.Clamp01((at - 120f) / 60f)));
        return s + 0.35f * TestGround.Noise(x / 4f, z / 4f, 291) + 0.3f * Mathf.Sin(at / 23f);
    }

    public static float StreamPlain(float at) => at < 140f ? 0.4f : Mathf.Lerp(0.4f, 12f, Ease(Mathf.Clamp01((at - 140f) / 50f)));

    static class Built
    {
        public static readonly MountainLine stream = MountainGround.stream;
        public static readonly Grid grid = Grid.Make();

        public static MountainStream StreamAt(float x, float z)
        {
            if (!stream.Nearest(new Vector2(x, z), out float d, out float at, out float side)) return new MountainStream(float.MaxValue, 0f, 1f, 0f, float.NegativeInfinity, float.NegativeInfinity, 0f, 0f);
            int k = Mathf.Clamp(Mathf.RoundToInt(at), 0, grid.bed.Length - 1);
            float half = StreamHalf(at, x, z), bend = grid.bend[k];
            float inside = Mathf.Max(0f, side * bend);
            float plain = StreamPlain(at) * (0.25f + 0.75f * Mathf.Clamp01(inside * 1.6f)) + (inside > 0f ? 0f : 0.6f);
            return new MountainStream(d, at, half, plain, grid.bed[k] + StreamDepth, grid.bed[k], inside, Mathf.Max(0f, -side * bend));
        }
    }

    sealed class Grid
    {
        public float[] height, talus, cut, traffic, bed, bend;
        public bool[] tarn;

        public static Grid Make()
        {
            var g = new Grid();
            int n = Wide * Wide;
            var h = new float[n];
            Parallel.For(0, Wide, j =>
            {
                for (int i = 0; i < Wide; i++) h[j * Wide + i] = Base(i, j);
            });
            var start = (float[])h.Clone();
            Rain(h);
            g.cut = new float[n];
            for (int k = 0; k < n; k++) g.cut[k] = h[k] - start[k];
            var before = (float[])h.Clone();
            g.traffic = new float[n];
            Fall(h, g.traffic);
            g.talus = new float[n];
            for (int k = 0; k < n; k++) g.talus[k] = h[k] - before[k];
            Smooth(g.talus, h, 3);
            Steadied(h);
            g.height = h;
            g.CutStream();
            g.tarn = Fill(h);
            return g;
        }

        void CutStream()
        {
            var line = MountainGround.stream;
            int steps = Mathf.CeilToInt(line.Length);
            bed = new float[steps + 1];
            bend = new float[steps + 1];
            float last = TarnLevel - StreamDepth - 0.05f;
            for (int t = 0; t <= steps; t++)
            {
                var p = line.At(t);
                float ground = p.x >= 0f && p.y >= 0f && p.x <= Size && p.y <= Size ? Sample(height, p.x, p.y) : Base(p.x, p.y);
                float cutBy = t < 140 ? RiegelCut : Mathf.Lerp(RiegelCut, BenchCut, Ease(Mathf.Clamp01((t - 140f) / 50f)));
                float want = ground - cutBy - StreamDepth;
                if (InTarnReach(p.x, p.y) && t < 70) want = TarnLevel - StreamDepth - 0.05f;
                last = Mathf.Min(last - 0.0015f, want);
                bed[t] = last;
            }
            var turn = new float[steps + 1];
            for (int t = 4; t <= steps - 4; t++)
            {
                var a = line.Direction(t - 4);
                var b = line.Direction(t + 4);
                turn[t] = (a.x * b.y - a.y * b.x) / 8f;
            }
            float most = 1e-5f;
            for (int t = 0; t <= steps; t++)
            {
                float sum = 0f;
                int count = 0;
                for (int k = Mathf.Max(0, t - 12); k <= Mathf.Min(steps, t + 12); k++) { sum += turn[k]; count++; }
                bend[t] = sum / count;
                most = Mathf.Max(most, Mathf.Abs(bend[t]));
            }
            for (int t = 0; t <= steps; t++) bend[t] /= most;
            var bedNow = bed;
            var bendNow = bend;
            var h = height;
            var carved = new float[h.Length];
            Parallel.For(0, Wide, j =>
            {
                for (int i = 0; i < Wide; i++)
                {
                    int k = j * Wide + i;
                    carved[k] = h[k];
                    if (!line.Nearest(new Vector2(i, j), out float d, out float at, out float side)) continue;
                    int a = Mathf.Clamp(Mathf.RoundToInt(at), 0, bedNow.Length - 1);
                    float half = StreamHalf(at, i, j);
                    float inside = Mathf.Max(0f, side * bendNow[a]);
                    float plain = StreamPlain(at) * (0.25f + 0.75f * Mathf.Clamp01(inside * 1.6f)) + (inside > 0f ? 0f : 0.6f);
                    float water = bedNow[a] + StreamDepth;
                    float target;
                    if (d < half) target = bedNow[a] + (StreamDepth + 0.12f) * (d / half) * (d / half);
                    else
                    {
                        float floodplain = water + 0.22f + 0.12f * TestGround.Noise(i / 3f, j / 3f, 292) + 0.15f * Mathf.Clamp01((d - half) / 6f);
                        if (d < half + plain) target = floodplain;
                        else
                        {
                            float steep = at < 140f ? 1.4f : 0.75f + 0.25f * TestGround.Noise(i / 8f, j / 8f, 293);
                            target = floodplain + (d - half - plain) * steep;
                        }
                    }
                    if (target < h[k]) carved[k] = target;
                }
            });
            height = carved;
        }

        static bool[] Fill(float[] h)
        {
            var wet = new bool[h.Length];
            var todo = new Stack<int>();
            int start = Mathf.RoundToInt(Tarn.y) * Wide + Mathf.RoundToInt(Tarn.x);
            if (h[start] >= TarnLevel) return wet;
            todo.Push(start);
            wet[start] = true;
            while (todo.Count > 0)
            {
                int k = todo.Pop();
                int i = k % Wide, j = k / Wide;
                for (int n = 0; n < 4; n++)
                {
                    int ni = i + (n == 0 ? 1 : n == 1 ? -1 : 0), nj = j + (n == 2 ? 1 : n == 3 ? -1 : 0);
                    if (ni < 0 || nj < 0 || ni >= Wide || nj >= Wide) continue;
                    int nk = nj * Wide + ni;
                    if (wet[nk] || h[nk] >= TarnLevel || !InTarnReach(ni, nj)) continue;
                    wet[nk] = true;
                    todo.Push(nk);
                }
            }
            return wet;
        }

        const int SteadyPasses = 3;
        const float SteadyFrom = 0.7f, SteadyOver = 0.5f, SteadyMost = 0.8f;

        static void Steadied(float[] h)
        {
            int w = Wide;
            for (int pass = 0; pass < SteadyPasses; pass++)
            {
                var was = (float[])h.Clone();
                Parallel.For(1, w - 1, j =>
                {
                    for (int i = 1; i < w - 1; i++)
                    {
                        int k = j * w + i;
                        float dx = (was[k + 1] - was[k - 1]) * 0.5f, dz = (was[k + w] - was[k - w]) * 0.5f;
                        float steep = Mathf.Clamp01((Mathf.Sqrt(dx * dx + dz * dz) - SteadyFrom) / SteadyOver);
                        if (steep <= 0f) continue;
                        float sum = 0f;
                        for (int b = -1; b <= 1; b++)
                            for (int a = -1; a <= 1; a++) sum += was[k + b * w + a];
                        h[k] = Mathf.Lerp(was[k], sum / 9f, steep * SteadyMost);
                    }
                });
            }
        }

        const int Rains = 40000, RainSteps = 220, Brush = 5;
        const float Inertia = 0.25f, Capacity = 2.5f, LeastCapacity = 0.01f, Deposit = 0.25f, Erode = 0.12f, Evaporate = 0.006f, Gravity = 4f;
        const float MostCut = 7f, MostLaid = 1f;

        static void Rain(float[] h)
        {
            int w = Wide;
            var start = (float[])h.Clone();
            var most = new float[h.Length];
            Parallel.For(0, w, j =>
            {
                for (int i = 0; i < w; i++)
                {
                    var m = Place(i, j);
                    float u = Up(m);
                    most[j * w + i] = MostCut * Ease(Mathf.Clamp01((u - 0.08f) / 0.3f)) * (1f - Ease(Mathf.Clamp01((u - 0.98f) / 0.1f)));
                }
            });
            var brush = new List<(int di, int dj, float weight)>();
            float total = 0f;
            for (int dj = -Brush; dj <= Brush; dj++)
                for (int di = -Brush; di <= Brush; di++)
                {
                    float d = Mathf.Sqrt(di * di + dj * dj);
                    if (d > Brush) continue;
                    brush.Add((di, dj, Brush - d));
                    total += Brush - d;
                }
            for (int b = 0; b < brush.Count; b++) brush[b] = (brush[b].di, brush[b].dj, brush[b].weight / total);

            for (int r = 0; r < Rains; r++)
            {
                float px = (TestGround.Hash(r, 1, 301) * 0.5f + 0.5f) * (w - 2), pz = (TestGround.Hash(r, 2, 301) * 0.5f + 0.5f) * (w - 2);
                if (most[(int)pz * w + (int)px] <= 0f) continue;
                float dx = 0f, dz = 0f, speed = 1f, water = 1f, sediment = 0f;
                for (int s = 0; s < RainSteps; s++)
                {
                    int ci = (int)px, cj = (int)pz;
                    float ox = px - ci, oz = pz - cj;
                    var (old, gx, gz) = SampleGrad(h, w, ci, cj, ox, oz);
                    dx = dx * Inertia - gx * (1f - Inertia);
                    dz = dz * Inertia - gz * (1f - Inertia);
                    float len = Mathf.Sqrt(dx * dx + dz * dz);
                    if (len < 1e-6f) break;
                    px += dx / len;
                    pz += dz / len;
                    if (px < 0f || pz < 0f || px >= w - 1 || pz >= w - 1) break;
                    float now = SampleGrad(h, w, (int)px, (int)pz, px - (int)px, pz - (int)pz).height;
                    float drop = now - old;
                    float can = Mathf.Max(-drop * speed * water * Capacity, LeastCapacity);
                    if (sediment > can || drop > 0f)
                    {
                        float laid = drop > 0f ? Mathf.Min(drop, sediment) : (sediment - can) * Deposit;
                        sediment -= laid;
                        Lay(h, w, ci, cj, ox, oz, laid);
                    }
                    else
                    {
                        float taken = Mathf.Min((can - sediment) * Erode, -drop);
                        foreach (var (di, dj, weight) in brush)
                        {
                            int bi = ci + di, bj = cj + dj;
                            if (bi < 0 || bj < 0 || bi >= w || bj >= w) continue;
                            int k = bj * w + bi;
                            float bit = Mathf.Min(h[k] - start[k] + most[k], taken * weight);
                            if (bit <= 0f) continue;
                            h[k] -= bit;
                            sediment += bit;
                        }
                    }
                    speed = Mathf.Sqrt(Mathf.Max(0f, speed * speed - drop * Gravity));
                    water *= 1f - Evaporate;
                }
            }
            var fans = new float[h.Length];
            for (int k = 0; k < h.Length; k++)
            {
                fans[k] = Mathf.Clamp(h[k] - start[k], 0f, MostLaid);
                h[k] = Mathf.Min(h[k], start[k]);
            }
            Smooth(fans, new float[h.Length], 6);
            for (int k = 0; k < h.Length; k++) h[k] += fans[k];
        }

        const int Rocks = 1100000;
        const float Grain = 0.45f, CliffFrom = 0.95f;

        static void Fall(float[] h, float[] traffic)
        {
            int w = Wide;
            int[] di = { 1, -1, 0, 0, 1, 1, -1, -1 }, dj = { 0, 0, 1, -1, 1, -1, 1, -1 };
            float[] dl = { 1f, 1f, 1f, 1f, 1.4142f, 1.4142f, 1.4142f, 1.4142f };
            var pull = new float[8];
            for (int r = 0; r < Rocks; r++)
            {
                int i = 1 + (int)((TestGround.Hash(r, 1, 311) * 0.5f + 0.5f) * (w - 3));
                int j = 1 + (int)((TestGround.Hash(r, 2, 311) * 0.5f + 0.5f) * (w - 3));
                float steep = Steepest(h, w, i, j, di, dj, dl);
                float wants = (steep - CliffFrom) / 0.8f;
                if (wants <= 0f || TestGround.Hash(r, 3, 311) * 0.5f + 0.5f > wants) continue;
                float load = Grain;
                for (int step = 0; step < 900; step++)
                {
                    int k = j * w + i;
                    traffic[k] += 1f;
                    float total = 0f, best = 0f;
                    for (int n = 0; n < 8; n++)
                    {
                        int ni = i + di[n], nj = j + dj[n];
                        float g = (h[k] - h[nj * w + ni]) / dl[n];
                        best = Mathf.Max(best, g);
                        pull[n] = g > 0f ? g * g * g : 0f;
                        total += pull[n];
                    }
                    if (best < Repose)
                    {
                        float room = Grain;
                        for (int n = 0; n < 8; n++) room = Mathf.Min(room, Repose * dl[n] - (h[k] - h[(j + dj[n]) * w + i + di[n]]));
                        float put = best <= 0f ? load : Mathf.Clamp(room, 0f, load);
                        h[k] += put;
                        load -= put;
                        if (load < 0.02f) break;
                        int low = 0;
                        float lowest = float.MaxValue;
                        for (int n = 0; n < 8; n++)
                        {
                            float nh = h[(j + dj[n]) * w + i + di[n]];
                            if (nh < lowest) { lowest = nh; low = n; }
                        }
                        i += di[low];
                        j += dj[low];
                        if (i < 1 || j < 1 || i >= w - 1 || j >= w - 1) break;
                        continue;
                    }
                    float pick = (TestGround.Hash(r, step + 10, 313) * 0.5f + 0.5f) * total;
                    int to = 0;
                    for (int n = 0; n < 8; n++)
                    {
                        pick -= pull[n];
                        if (pick <= 0f) { to = n; break; }
                    }
                    i += di[to];
                    j += dj[to];
                    if (i < 1 || j < 1 || i >= w - 1 || j >= w - 1) break;
                }
            }
        }

        static float Steepest(float[] h, int w, int i, int j, int[] di, int[] dj, float[] dl)
        {
            float best = 0f;
            for (int n = 0; n < 8; n++) best = Mathf.Max(best, (h[j * w + i] - h[(j + dj[n]) * w + i + di[n]]) / dl[n]);
            return best;
        }

        static void Smooth(float[] layer, float[] h, int passes)
        {
            int w = Wide;
            for (int p = 0; p < passes; p++)
            {
                var t = (float[])layer.Clone();
                for (int j = 1; j < w - 1; j++)
                    for (int i = 1; i < w - 1; i++)
                    {
                        int k = j * w + i;
                        float mean = (t[k] * 4f + t[k - 1] + t[k + 1] + t[k - w] + t[k + w]) / 8f;
                        h[k] += mean - t[k];
                        layer[k] = mean;
                    }
            }
        }

        static (float height, float gx, float gz) SampleGrad(float[] h, int w, int i, int j, float ox, float oz)
        {
            int k = j * w + i;
            float a = h[k], b = h[k + 1], c = h[k + w], d = h[k + w + 1];
            return (a * (1 - ox) * (1 - oz) + b * ox * (1 - oz) + c * (1 - ox) * oz + d * ox * oz, (b - a) * (1 - oz) + (d - c) * oz, (c - a) * (1 - ox) + (d - b) * ox);
        }

        static void Lay(float[] h, int w, int i, int j, float ox, float oz, float amount)
        {
            int k = j * w + i;
            h[k] += amount * (1 - ox) * (1 - oz);
            h[k + 1] += amount * ox * (1 - oz);
            h[k + w] += amount * (1 - ox) * oz;
            h[k + w + 1] += amount * ox * oz;
        }
    }
}
