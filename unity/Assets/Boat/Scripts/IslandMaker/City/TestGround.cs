using System.Collections.Generic;
using UnityEngine;

// The test ground (C143, the user 2026-12-08, "cities from the ground up"; made organic the same day): a hand-shaped height map 400 m square, no seed, where one quarter is made right before a whole city. A flat stretch in the south that rolls gently, a hillside rising from it past a small break of slope at its foot, cut by shallow gullies and runnels and with a knoll or two, and a river bend along the hill's foot whose width wanders, cut steep on the outside of its bend with a shingle bar on the inside; every number below is chosen by hand and every unevenness is a fixed hash of the place, never a seed. Metres, x east and z north from its south-west corner; past its edges the ground goes on as at the nearest edge.
public enum TestSurface { Grass, Earth, Bed, Mud, Shingle }

public readonly struct TestRiverPoint
{
    public readonly float from, side, along, bend, half;

    public TestRiverPoint(float from, float side, float along, float bend, float half)
    {
        this.from = from;
        this.side = side;
        this.along = along;
        this.bend = bend;
        this.half = half;
    }

    public float Outside => -side * bend;
    public float PastEdge => from - half;
}

public readonly struct TestLook
{
    public readonly float bed, mud, shingle, earth, lush;

    public TestLook(float bed, float mud, float shingle, float earth, float lush)
    {
        this.bed = bed;
        this.mud = mud;
        this.shingle = shingle;
        this.earth = earth;
        this.lush = lush;
    }

    public float Grass => Mathf.Max(0f, 1f - bed - mud - shingle - earth);

    public TestSurface Most
    {
        get
        {
            var most = TestSurface.Grass;
            float w = Grass;
            if (bed > w) { most = TestSurface.Bed; w = bed; }
            if (mud > w) { most = TestSurface.Mud; w = mud; }
            if (shingle > w) { most = TestSurface.Shingle; w = shingle; }
            if (earth > w) most = TestSurface.Earth;
            return most;
        }
    }
}

public static class TestGround
{
    public const float Size = 400f, Flat = 2.5f, Water = 1f;
    public const float RiverHalf = 9f, NarrowestHalf = 7f, WidestHalf = 11f, RiverDepth = 2.5f, Thalweg = 0.45f, Ragged = 0.6f;
    public const float PlainBank = 4.5f, CutBank = 2f, InnerBank = 6f, BarWide = 8f, BarOver = 0.3f, RiverReach = 30f;
    public const float Toe = 0.04f, ToeRun = 0.1f, ToeFrom = 0.14f;
    public const float EarthFrom = 0.58f, Walkable = 0.8f, StripWanted = 24f;

    public static readonly Vector2[] Foot =
    {
        new(0f, 248f), new(80f, 240f), new(150f, 228f), new(220f, 216f), new(270f, 212f), new(330f, 228f), new(400f, 246f),
    };

    public static readonly Vector2[] Top = { new(0f, 34f), new(100f, 40f), new(200f, 44f), new(300f, 38f), new(400f, 30f) };

    public static readonly Vector2[] Run = { new(0f, 150f), new(150f, 130f), new(250f, 110f), new(400f, 140f) };

    public static readonly (Vector2 at, float reach, float rise)[] Shoulders =
    {
        (new Vector2(120f, 322f), 45f, 5f),
        (new Vector2(282f, 300f), 28f, -6f),
    };

    public static readonly (Vector2 at, float reach, float rise)[] Knolls =
    {
        (new Vector2(88f, 292f), 15f, 2.8f),
        (new Vector2(322f, 340f), 12f, 2.2f),
        (new Vector2(58f, 120f), 22f, 0.7f),
    };

    public static readonly (float x, float wander, float wide, float deep)[] Gullies =
    {
        (62f, 6f, 10f, 1.4f), (176f, 8f, 11f, 1.6f), (256f, 5f, 9f, 1.2f), (348f, 7f, 10f, 1.4f),
        (24f, 3f, 3f, 0.4f), (112f, 4f, 3.5f, 0.5f), (142f, 3f, 3f, 0.35f), (210f, 3f, 3f, 0.45f), (302f, 4f, 3f, 0.45f), (378f, 3f, 3f, 0.35f),
    };

    public static readonly (float wave, float rise)[] Rolls = { (70f, 0.32f), (29f, 0.16f), (12f, 0.07f), (4.5f, 0.03f) };

    public static readonly Vector2[][] Worn =
    {
        new Vector2[] { new(150f, 40f), new(176f, 96f), new(206f, 132f), new(226f, 150f) },
        new Vector2[] { new(196f, 198f), new(236f, 200f), new(262f, 218f), new(270f, 262f), new(258f, 310f), new(264f, 380f) },
    };

    public static readonly Vector2[] River =
    {
        new(-60f, 229f), new(0f, 228f), new(60f, 224f), new(115f, 210f), new(170f, 184f), new(215f, 168f),
        new(260f, 170f), new(302f, 187f), new(345f, 212f), new(400f, 226f), new(460f, 229f),
    };

    const int RiverSteps = 16, BendSmooth = 10;
    const float Cell = 16f, CellsFrom = -100f;
    const int Cells = 38;

    static readonly Vector2[] riverLine = Curve(River, RiverSteps);
    static readonly float[] riverAlong = AlongOf(riverLine);
    static readonly float[] riverBend = BendOf(riverLine);
    static readonly int[][] riverCells = CellsOf(riverLine);

    public static Vector2[] RiverLine => riverLine;

    public static float Height(float x, float z)
    {
        x = Mathf.Clamp(x, 0f, Size);
        z = Mathf.Clamp(z, 0f, Size);
        float land = Land(x, z);
        var r = RiverAt(x, z);
        return r.from >= RiverReach ? land : Carved(land, r);
    }

    public static float Land(float x, float z)
    {
        float up = Up(x, z);
        var p = new Vector2(x, z);
        float rise = Along(Top, x) + Bumps(Shoulders, p);
        return Flat + rise * up + Bumps(Knolls, p) - Cut(x, z, up) + Rolled(x, z, up);
    }

    public static float Up(float x, float z)
    {
        float t = (z - Along(Foot, x)) / Along(Run, x);
        return Toe * Ease(Mathf.Clamp01(t / ToeRun)) + (1f - Toe) * Ease(Mathf.Clamp01((t - ToeFrom) / (1f - ToeFrom)));
    }

    public static float FromRiver(float x, float z) => RiverAt(x, z).from;

    public static TestRiverPoint RiverAt(float x, float z)
    {
        var p = new Vector2(x, z);
        int ci = Mathf.FloorToInt((x - CellsFrom) / Cell), cj = Mathf.FloorToInt((z - CellsFrom) / Cell);
        if (ci < 0 || cj < 0 || ci >= Cells || cj >= Cells) return new TestRiverPoint(float.MaxValue, 1f, 0f, 0f, RiverHalf);
        var near = riverCells[cj * Cells + ci];
        if (near.Length == 0) return new TestRiverPoint(float.MaxValue, 1f, 0f, 0f, RiverHalf);
        float best = float.MaxValue, side = 1f, along = 0f, bend = 0f;
        foreach (int i in near)
        {
            var a = riverLine[i];
            var ab = riverLine[i + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            var foot = a + ab * t;
            float d = Vector2.Distance(p, foot);
            if (d >= best) continue;
            best = d;
            side = ab.x * (p.y - a.y) - ab.y * (p.x - a.x) >= 0f ? 1f : -1f;
            along = Mathf.Lerp(riverAlong[i], riverAlong[i + 1], t);
            bend = Mathf.Lerp(riverBend[i], riverBend[i + 1], t);
        }
        float half = HalfAt(along) + Ragged * Noise(x / 3.5f, z / 3.5f, 11);
        return new TestRiverPoint(best, side, along, bend, half);
    }

    public static float HalfAt(float along) =>
        Mathf.Clamp(RiverHalf + 1.6f * Mathf.Sin(along / 47f + 0.6f) + 0.8f * Mathf.Sin(along / 19f + 2.1f), NarrowestHalf, WidestHalf);

    public static float Slope(float x, float z)
    {
        const float h = 1f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static float Hollow(float x, float z)
    {
        const float h = 6f;
        float around = (Height(x + h, z) + Height(x - h, z) + Height(x, z + h) + Height(x, z - h)) * 0.25f;
        return around - Height(x, z);
    }

    public static TestSurface Surface(float x, float z) => Look(x, z, Height(x, z), Slope(x, z), Hollow(x, z)).Most;

    public static TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float bed = 1f - Ease(Mathf.Clamp01((height - (Water - 0.25f)) / 0.3f));
        var r = RiverAt(Mathf.Clamp(x, 0f, Size), Mathf.Clamp(z, 0f, Size));
        float past = r.PastEdge;
        float inside = Mathf.Max(0f, -r.Outside);
        float barEnd = BarWide * inside + 0.8f;
        float shingle = r.from < RiverReach && inside > 0.2f ? (1f - Ease(Mathf.Clamp01((past - barEnd) / 1.5f))) * Ease(Mathf.Clamp01((inside - 0.2f) / 0.3f)) : 0f;
        float band = 1.3f + 0.7f * Noise(x / 5f, z / 5f, 21);
        float mud = r.from < RiverReach ? 1f - Ease(Mathf.Clamp01((past - band) / 1.4f)) : 0f;
        mud = Mathf.Max(0f, mud - shingle);
        float wear = Worn01(x, z);
        float steep = Ease(Mathf.Clamp01((slope - EarthFrom) / 0.2f));
        float earth = Mathf.Max(steep, wear);
        float rest = 1f - bed;
        shingle = Mathf.Min(shingle, rest);
        mud = Mathf.Min(mud, rest - shingle);
        earth = Mathf.Min(earth, rest - shingle - mud);
        float byWater = r.from < RiverReach + 20f ? 1f - Mathf.Clamp01((past - 2f) / 30f) : 0f;
        float lush = 0.45f + 1.6f * hollow + 0.45f * byWater - 0.002f * (height - Flat) + 0.18f * Noise(x / 9f, z / 9f, 31) + 0.12f * Noise(x / 1.6f, z / 1.6f, 41);
        return new TestLook(bed, mud, shingle, earth, Mathf.Clamp01(lush));
    }

    public static float Worn01(float x, float z)
    {
        var p = new Vector2(x, z);
        float best = float.MaxValue;
        foreach (var line in Worn)
            for (int i = 1; i < line.Length; i++)
            {
                var a = line[i - 1];
                var ab = line[i] - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
            }
        if (best > 3f) return 0f;
        float wide = 0.55f + 0.25f * Noise(x / 4f, z / 4f, 51);
        float broken = Ease(Mathf.Clamp01(0.75f + 0.8f * Noise(x / 7f, z / 7f, 61)));
        return (1f - Ease(Mathf.Clamp01((best - wide) / 0.8f))) * 0.85f * broken;
    }

    public static float[] Lines(float step, float beyond, float grow)
    {
        var inner = new List<float>();
        int n = Mathf.RoundToInt(Size / step);
        for (int i = 0; i <= n; i++) inner.Add(i * step);
        var outer = new List<float>();
        float gap = step, at = 0f;
        while (at < beyond)
        {
            gap *= grow;
            at += gap;
            outer.Add(Mathf.Min(at, beyond));
        }
        var all = new List<float>();
        for (int i = outer.Count - 1; i >= 0; i--) all.Add(-outer[i]);
        all.AddRange(inner);
        foreach (var o in outer) all.Add(Size + o);
        return all.ToArray();
    }

    public static float Noise(float x, float y, int salt)
    {
        int ix = Mathf.FloorToInt(x), iy = Mathf.FloorToInt(y);
        float fx = x - ix, fy = y - iy;
        float u = fx * fx * (3f - 2f * fx), v = fy * fy * (3f - 2f * fy);
        float a = Hash(ix, iy, salt), b = Hash(ix + 1, iy, salt), c = Hash(ix, iy + 1, salt), d = Hash(ix + 1, iy + 1, salt);
        return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }

    public static float Hash(int x, int y, int salt)
    {
        uint h = (uint)x * 0x8DA6B343u ^ (uint)y * 0xD8163841u ^ (uint)salt * 0xCB1AB31Fu;
        h ^= h >> 13;
        h *= 0x5BD1E995u;
        h ^= h >> 15;
        return (h & 0xFFFFFF) / 16777215f * 2f - 1f;
    }

    static float Carved(float land, TestRiverPoint r)
    {
        if (r.from <= r.half)
        {
            float v = r.side * r.from / r.half;
            float deepest = -Thalweg * r.bend;
            float t = v > deepest ? (v - deepest) / (1f - deepest) : (deepest - v) / (1f + deepest);
            float depth = RiverDepth * (1f + 0.2f * Mathf.Abs(r.bend));
            return Water - depth * (1f - t * t);
        }
        float past = r.PastEdge, outside = r.Outside;
        if (outside >= 0f)
        {
            float wide = Mathf.Lerp(PlainBank, CutBank, outside);
            if (past >= wide) return land;
            float cut = 1f - Mathf.Pow(1f - past / wide, 1f + 2f * outside);
            return Water + (land - Water) * Mathf.Lerp(Ease(past / wide), cut, outside);
        }
        float inside = -outside;
        float bar = BarWide * inside, bank = Mathf.Lerp(PlainBank, InnerBank, inside), barTop = Water + BarOver * inside;
        if (past < bar) return Water + (barTop - Water) * (past / bar) + 0.05f * inside * Noise(past * 0.8f, r.along / 3f, 71);
        float t2 = (past - bar) / bank;
        return t2 >= 1f ? land : barTop + (land - barTop) * Ease(t2);
    }

    static float Bumps((Vector2 at, float reach, float rise)[] bumps, Vector2 p)
    {
        float sum = 0f;
        foreach (var (at, reach, by) in bumps)
        {
            float r = Vector2.Distance(p, at) / reach;
            sum += by * Mathf.Exp(-r * r);
        }
        return sum;
    }

    static float Cut(float x, float z, float up)
    {
        float along = Ease(Mathf.Clamp01((up - 0.08f) / 0.15f)) * (1f - Ease(Mathf.Clamp01((up - 0.85f) / 0.15f)));
        if (along <= 0f) return 0f;
        float cut = 0f;
        foreach (var (gx, wander, wide, deep) in Gullies)
        {
            float centre = gx + wander * Mathf.Sin(z / 41f + gx * 0.1f) + 0.4f * wander * Mathf.Sin(z / 13f + gx);
            float q = (x - centre) / wide;
            if (q * q >= 1f) continue;
            float s = 1f - q * q;
            cut = Mathf.Max(cut, deep * s * s);
        }
        return cut * along;
    }

    static float Rolled(float x, float z, float up)
    {
        float sum = 0f;
        for (int k = 0; k < Rolls.Length; k++)
        {
            float a = 0.6f + 1.1f * k, c = Mathf.Cos(a), s = Mathf.Sin(a);
            float rx = (c * x - s * z) / Rolls[k].wave, rz = (s * x + c * z) / Rolls[k].wave;
            sum += Rolls[k].rise * Noise(rx, rz, 100 + k);
        }
        return sum * (1f + 1.2f * up);
    }

    static float Ease(float t) => t * t * (3f - 2f * t);

    static float Along(Vector2[] points, float x)
    {
        if (x <= points[0].x) return points[0].y;
        for (int i = 1; i < points.Length; i++)
            if (x <= points[i].x)
                return Mathf.Lerp(points[i - 1].y, points[i].y, Ease((x - points[i - 1].x) / (points[i].x - points[i - 1].x)));
        return points[points.Length - 1].y;
    }

    static Vector2[] Curve(Vector2[] points, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < points.Length - 1; i++)
        {
            var p0 = points[Mathf.Max(0, i - 1)];
            var p1 = points[i];
            var p2 = points[i + 1];
            var p3 = points[Mathf.Min(points.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(points[points.Length - 1]);
        return line.ToArray();
    }

    static float[] AlongOf(Vector2[] line)
    {
        var along = new float[line.Length];
        for (int i = 1; i < line.Length; i++) along[i] = along[i - 1] + Vector2.Distance(line[i - 1], line[i]);
        return along;
    }

    static float[] BendOf(Vector2[] line)
    {
        int n = line.Length;
        var turn = new float[n];
        for (int i = 1; i < n - 1; i++)
        {
            var a = line[i] - line[i - 1];
            var b = line[i + 1] - line[i];
            float cross = a.x * b.y - a.y * b.x;
            turn[i] = Mathf.Atan2(cross, Vector2.Dot(a, b)) / (0.5f * (a.magnitude + b.magnitude));
        }
        var bend = new float[n];
        float most = 1e-6f;
        for (int i = 0; i < n; i++)
        {
            float sum = 0f;
            int count = 0;
            for (int k = Mathf.Max(0, i - BendSmooth); k <= Mathf.Min(n - 1, i + BendSmooth); k++) { sum += turn[k]; count++; }
            bend[i] = sum / count;
            most = Mathf.Max(most, Mathf.Abs(bend[i]));
        }
        for (int i = 0; i < n; i++) bend[i] /= most;
        return bend;
    }

    static int[][] CellsOf(Vector2[] line)
    {
        var cells = new int[Cells * Cells][];
        float pad = RiverReach + Cell * 0.75f;
        for (int j = 0; j < Cells; j++)
            for (int i = 0; i < Cells; i++)
            {
                var middle = new Vector2(CellsFrom + (i + 0.5f) * Cell, CellsFrom + (j + 0.5f) * Cell);
                var near = new List<int>();
                for (int s = 0; s < line.Length - 1; s++)
                {
                    var ab = line[s + 1] - line[s];
                    float t = Mathf.Clamp01(Vector2.Dot(middle - line[s], ab) / ab.sqrMagnitude);
                    if (Vector2.Distance(middle, line[s] + ab * t) <= pad) near.Add(s);
                }
                cells[j * Cells + i] = near.ToArray();
            }
        return cells;
    }
}
