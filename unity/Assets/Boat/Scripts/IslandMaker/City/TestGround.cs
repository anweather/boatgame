using System.Collections.Generic;
using UnityEngine;

// The test ground (C143, the user 2026-12-08, "cities from the ground up"; made organic the same day, its gullies, col and crags reshaped 2026-12-09): a hand-shaped height map 400 m square, no seed, where one quarter is made right before a whole city. A flat stretch in the south that rolls gently, a hillside rising from it past a small break of slope at its foot to two summits with a col between, the ground falling past the crest; its broad hollows gather the rain, and gullies are cut where the water gathers, deeper and wider the more ground drains to them, so they branch, join and differ in size, the small ones soaking away before the foot (Erosion: the flow traced over the filled hill, its catchments counted); crags of hard rock stand on it as faces several metres high with bare slabs on their tops, a bench behind and talus below, where no gully starts; a knoll or two, and a river bend along the hill's foot whose width wanders, cut steep on the outside of its bend with a shingle bar on the inside; every number below is chosen by hand and every unevenness is a fixed hash of the place, never a seed. Metres, x east and z north from its south-west corner; past its edges the ground goes on in its own broad shape, its gullies folded back and forth from the edge and its river running on.
public enum TestSurface { Grass, Earth, Bed, Mud, Shingle, Rock }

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
    public readonly float bed, mud, shingle, earth, lush, seeding, rock, snow, sand;

    public TestLook(float bed, float mud, float shingle, float earth, float lush, float seeding = 0f, float rock = 0f, float snow = 0f, float sand = 0f)
    {
        this.seeding = seeding;
        this.bed = bed;
        this.mud = mud;
        this.shingle = shingle;
        this.earth = earth;
        this.lush = lush;
        this.rock = rock;
        this.snow = snow;
        this.sand = sand;
    }

    public float Grass => Mathf.Max(0f, 1f - bed - mud - shingle - earth - rock - snow - sand);

    public TestSurface Most
    {
        get
        {
            var most = TestSurface.Grass;
            float w = Grass;
            if (bed > w) { most = TestSurface.Bed; w = bed; }
            if (mud > w) { most = TestSurface.Mud; w = mud; }
            if (shingle > w) { most = TestSurface.Shingle; w = shingle; }
            if (earth > w) { most = TestSurface.Earth; w = earth; }
            if (rock > w) most = TestSurface.Rock;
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
    public const float EarthFrom = 0.8f, Walkable = 0.8f, StripWanted = 24f;

    public static readonly Vector2[] Foot =
    {
        new(0f, 248f), new(80f, 240f), new(150f, 228f), new(220f, 216f), new(270f, 212f), new(330f, 228f), new(400f, 246f),
    };

    public static readonly Vector2[] Top = { new(0f, 34f), new(90f, 37f), new(185f, 32f), new(290f, 38f), new(400f, 31f) };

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

    public static readonly (Vector2 at, float reach, float rise)[] Summits =
    {
        (new Vector2(78f, 342f), 44f, 13f),
        (new Vector2(300f, 335f), 42f, 13f),
    };


    public const float FallFrom = 410f, FallKnee = 25f, FallSlope = 0.18f, FallMost = 32f, RidgeAt = 398f, RidgeWide = 22f, RidgeRise = 6f;

    public static readonly (Vector2 at, float half, float high, float facing)[] Crags =
    {
        (new Vector2(118f, 296f), 26f, 9f, 175f),
        (new Vector2(292f, 306f), 34f, 11f, 190f),
        (new Vector2(212f, 318f), 15f, 6f, 165f),
        (new Vector2(70f, 352f), 14f, 7f, 200f),
        (new Vector2(318f, 352f), 12f, 7f, 170f),
    };

    public const float CragFace = 1.8f, CragBench = 11f, CragRim = 5f, CragLip = 2.5f, CragLedge = 2.2f, CragJoint = 3.4f;

    public static readonly (float wave, float rise, int salt)[] Hollows = { (70f, 4.2f, 81), (42f, 2.4f, 85), (22f, 1f, 91) };

    public const float ErodeFrom = 150f, ErodeCell = 1f, MostCut = 3f, FoldBand = 60f;
    public const int ErodeWide = 401, ErodeLong = 251;

    public static readonly (float wave, float rise)[] Rolls = { (70f, 0.32f), (29f, 0.16f), (12f, 0.07f), (4.5f, 0.03f) };

    public static readonly Vector2[][] Worn =
    {
        new Vector2[] { new(150f, 40f), new(176f, 96f), new(206f, 132f), new(226f, 150f) },
        new Vector2[] { new(196f, 198f), new(236f, 200f), new(262f, 218f), new(270f, 262f), new(258f, 310f), new(264f, 380f) },
    };

    public static readonly Vector2[] River =
    {
        new(-500f, 236f), new(-250f, 226f), new(-60f, 229f), new(0f, 228f), new(60f, 224f), new(115f, 210f), new(170f, 184f), new(215f, 168f),
        new(260f, 170f), new(302f, 187f), new(345f, 212f), new(400f, 226f), new(460f, 229f), new(650f, 238f), new(900f, 226f),
    };

    const int RiverSteps = 16, BendSmooth = 10;
    const float Cell = 16f, CellsFrom = -500f;
    const int Cells = 88;

    static readonly Vector2[] riverLine = Curve(River, RiverSteps);
    static readonly float[] riverAlong = AlongOf(riverLine);
    static readonly float[] riverBend = BendOf(riverLine);
    static readonly int[][] riverCells = CellsOf(riverLine);

    public static Vector2[] RiverLine => riverLine;

    public static float Height(float x, float z)
    {
        float land = Land(x, z);
        var r = RiverAt(Mathf.Clamp(x, CellsFrom + Cell, CellsFrom + (Cells - 1) * Cell), Mathf.Clamp(z, 0f, Size));
        return r.from >= RiverReach ? land : Carved(land, r);
    }

    public static float Land(float x, float z) => Shaped(x, z) + Gullied(x, z);

    public static float Shaped(float x, float z)
    {
        float up = Up(x, z);
        var p = new Vector2(x, z);
        float rise = Along(Top, x) + Bumps(Shoulders, p);
        return Flat + rise * up + Bumps(Summits, p) + Ridge(z) - Beyond(z) + Bumps(Knolls, p) + Crag(x, z) + Rolled(x, z, up) + Hollowed(x, z, up);
    }

    public static float Rock01(float x, float z)
    {
        float most = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (_, high, lip, back) = CragAt(c, x, z);
            if (high <= 0f) continue;
            float slabs = CragRim * Mathf.Clamp01(0.6f + 1.4f * Noise(x / 4f, z / 4f, 175) + 0.6f * Noise(x / 1.6f, z / 1.6f, 176));
            float bare = Ease(Mathf.Clamp01((lip + CragLedge * 1.4f + CragFace * 0.8f) / 0.6f)) * (1f - Ease(Mathf.Clamp01((lip - CragFace * 0.55f - slabs) / 0.5f)));
            most = Mathf.Max(most, Mathf.Clamp01(bare * Mathf.Clamp01(high / 2.5f)));
        }
        return most;
    }

    public static float Scree01(float x, float z)
    {
        float most = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (across, high, lip, _) = CragAt(c, x, z);
            if (high <= 0f || lip > 0f) continue;
            float reach = 1.2f * high * (0.7f + 0.5f * Mathf.Clamp01(0.5f + Noise(across / 6f, c, 177)));
            most = Mathf.Max(most, (1f - Ease(Mathf.Clamp01((-lip - CragFace * 0.5f) / reach))) * Mathf.Clamp01(high / 3f));
        }
        return most;
    }

    public static float GullyStrength(float x, float z) => 0.45f + 0.55f * Patch(x, z, 55f, 161);

    public static float Rainy(float x, float z) => 0.6f + 0.4f * Patch(x, z, 75f, 171);

    public static float Folded(float v)
    {
        if (v < 0f) return Mathf.PingPong(-v, FoldBand);
        if (v > Size) return Size - Mathf.PingPong(v - Size, FoldBand);
        return v;
    }

    public static float Gullied(float x, float z)
    {
        x = Folded(x);
        z = Folded(z);
        float gx = x / ErodeCell, gz = (z - ErodeFrom) / ErodeCell;
        if (gz <= 0f) return 0f;
        var cut = Erosion.Cut;
        int i = Mathf.Min(Mathf.FloorToInt(gx), ErodeWide - 2), j = Mathf.Min(Mathf.FloorToInt(gz), ErodeLong - 2);
        float fx = Mathf.Clamp01(gx - i), fz = Mathf.Clamp01(gz - j);
        int k = j * ErodeWide + i;
        return Mathf.Lerp(Mathf.Lerp(cut[k], cut[k + 1], fx), Mathf.Lerp(cut[k + ErodeWide], cut[k + ErodeWide + 1], fx), fz);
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
        float scar = Mathf.Clamp01(0.55f + 1.6f * Noise(x / 6f, z / 6f, 23) + 0.5f * Noise(x / 1.7f, z / 1.7f, 24));
        float steep = Ease(Mathf.Clamp01((slope - EarthFrom) / 0.25f)) * scar;
        float face = r.from < RiverReach && r.Outside > 0.25f ? Ease(Mathf.Clamp01((r.Outside - 0.25f) / 0.3f)) * (1f - Ease(Mathf.Clamp01((past - CutBank * 0.9f) / 0.8f))) : 0f;
        float earth = Mathf.Max(Mathf.Max(steep, wear), 0.9f * face);
        float rock = Mathf.Min(Rock01(x, z), 1f - bed);
        float scree = Scree01(x, z);
        shingle = Mathf.Max(shingle, 0.5f * scree);
        earth = Mathf.Max(earth * (1f - Mathf.Max(rock, scree)), 0.4f * scree);
        float rest = 1f - bed - rock;
        shingle = Mathf.Min(shingle, rest);
        mud = Mathf.Min(mud, rest - shingle);
        earth = Mathf.Min(earth, rest - shingle - mud);
        float byWater = r.from < RiverReach + 20f ? 1f - Mathf.Clamp01((past - 2f) / 30f) : 0f;
        float lush = 0.45f + hollow * (0.05f + 0.25f * Patch(x, z, 30f, 151)) + 0.45f * byWater - 0.002f * (height - Flat) + 0.18f * Noise(x / 9f, z / 9f, 31) + 0.04f * Noise(x / 1.6f, z / 1.6f, 41);
        lush += 0.3f * (Patch(x, z, 35f, 131) - 0.5f) + 0.2f * (Patch(x, z, 90f, 137) - 0.5f);
        float seeding = Patch(x, z, 48f, 141) * Mathf.Clamp01(1.2f - 1.5f * Mathf.Clamp01(lush)) * 0.9f;
        return new TestLook(bed, mud, shingle, earth, Mathf.Clamp01(lush), seeding, rock);
    }

    public static float Patch(float x, float z, float across, int salt)
    {
        float wx = x + 0.45f * across * Noise(x / (across * 0.8f), z / (across * 0.8f), salt + 1);
        float wz = z + 0.45f * across * Noise(x / (across * 0.8f), z / (across * 0.8f), salt + 2);
        float n = Noise(wx / across, wz / across, salt) + 0.35f * Noise(wx / (across * 0.3f), wz / (across * 0.3f), salt + 3);
        return Ease(Mathf.Clamp01((n + 0.05f) / 0.3f));
    }

    public static float Worn01(float x, float z)
    {
        var p = new Vector2(x + 2.5f * Noise(x / 17f, z / 17f, 53), z + 2.5f * Noise(x / 17f, z / 17f, 57));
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
        float wide = 0.3f + 0.6f * (0.5f + 0.5f * Noise(x / 26f, z / 26f, 52)) + 0.2f * Noise(x / 4f, z / 4f, 51);
        float broken = Ease(Mathf.Clamp01(0.75f + 0.8f * Noise(x / 7f, z / 7f, 61)));
        return (1f - Ease(Mathf.Clamp01((best - wide) / 0.8f))) * 0.85f * broken;
    }

    public static float[] Lines(float step, float beyond, float grow) => Lines(step, beyond, grow, Size);

    public static float[] Lines(float step, float beyond, float grow, float size)
    {
        var inner = new List<float>();
        int n = Mathf.RoundToInt(size / step);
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
        foreach (var o in outer) all.Add(size + o);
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

    static float Crag(float x, float z)
    {
        float sum = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (across, high, lip, back) = CragAt(c, x, z);
            var (_, half, most, _) = Crags[c];
            float behind = Mathf.Max(back, 0f);
            float narrows = half * (1f - 0.5f * Mathf.Clamp01(behind / (2.5f * CragBench)));
            float bench = most * (1f - Ease(Mathf.Clamp01((Mathf.Abs(across) / narrows - 0.4f) / 0.6f)));
            float lipped = Mathf.Exp(-behind / CragLip);
            float ledge = CragLedge * (0.6f + 0.8f * (0.5f + 0.5f * Noise(across / 5f, c, 191)));
            float tier = 0.35f + 0.3f * (0.5f + 0.5f * Noise(across / 11f, c, 192));
            float face = tier * Ease(Mathf.Clamp01((lip + ledge) / CragFace + 0.5f)) + (1f - tier) * Ease(Mathf.Clamp01(lip / CragFace + 0.5f));
            float top = high * lipped + bench * (Mathf.Exp(-behind / CragBench) - lipped);
            float talus = 0.22f * high * Mathf.Exp(-Mathf.Max(-back, 0f) / (0.9f * most));
            sum += face * Mathf.Max(top, 0f) + (1f - face) * talus;
        }
        return sum;
    }

    static (float across, float high, float lip, float back) CragAt(int c, float x, float z)
    {
        var (at, half, high, facing) = Crags[c];
        float a = facing * Mathf.Deg2Rad;
        var down = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        var side = new Vector2(down.y, -down.x);
        var rel = new Vector2(x, z) - at;
        float s = Vector2.Dot(rel, side), d = -Vector2.Dot(rel, down);
        if (Mathf.Abs(s) > half * 1.5f || d < -3f * high - 10f || d > CragBench * 6f) return (s, 0f, d, d);
        float ends = 1f - Ease(Mathf.Clamp01((Mathf.Abs(s) / half - 0.55f + 0.2f * Noise(s / 9f, c, 181)) / 0.45f));
        float tall = high * ends * (0.75f + 0.4f * (0.5f + 0.5f * Noise(s / 8f, c, 183)));
        float bow = 0.012f * s * s / half;
        float joint = Mathf.Floor(s / CragJoint + 0.6f * Noise(d / 6f, c, 188));
        float jag = 2.2f * Noise(s / 7f, c, 185) + 0.9f * Noise(s / 2.6f, c, 186) + 0.35f * Noise(s / 0.9f, d / 1.5f, 187) + 1.1f * Hash((int)joint, c, 189);
        return (s, Mathf.Max(0f, tall), d + bow + jag, d + bow);
    }

    static float RockNear(float x, float z)
    {
        float most = 0f;
        for (int c = 0; c < Crags.Length; c++)
        {
            var (across, _, _, back) = CragAt(c, x, z);
            var (_, half, high, _) = Crags[c];
            float reach = back < 0f ? -back / (3.5f * high) : back / (2.5f * CragBench);
            float along = 1f - Ease(Mathf.Clamp01((Mathf.Abs(across) / half - 0.9f) / 0.4f));
            most = Mathf.Max(most, (1f - Ease(Mathf.Clamp01(reach))) * along);
        }
        return most;
    }

    static float Ridge(float z) => RidgeRise * Mathf.Exp(-Sq((z - RidgeAt) / RidgeWide));

    static float Beyond(float z)
    {
        float u = z - FallFrom;
        if (u <= -FallKnee) return 0f;
        float fall = FallSlope * (u < FallKnee ? (u + FallKnee) * (u + FallKnee) / (4f * FallKnee) : u);
        return FallMost * (1f - Mathf.Exp(-fall / FallMost));
    }

    static float Sq(float v) => v * v;

    static float Hollowed(float x, float z, float up)
    {
        float on = Ease(Mathf.Clamp01((up - 0.06f) / 0.2f));
        if (on <= 0f) return 0f;
        float sum = 0f;
        foreach (var (wave, rise, salt) in Hollows)
        {
            float wx = x + 0.4f * wave * Noise(x / (wave * 1.7f), z / (wave * 1.7f), salt + 1);
            float wz = z + 0.4f * wave * Noise(x / (wave * 1.7f), z / (wave * 1.7f), salt + 2);
            sum += rise * Noise(wx / wave, wz / wave, salt);
        }
        return sum * on;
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

    static class Erosion
    {
        public static readonly float[] Cut = Rained();

        const int Passes = 5, Smoothing = 2;
        const float HeadArea = 60f, TrunkArea = 2500f, NarrowHalf = 1.2f, WideHalf = 5.5f, Rough = 2.6f, Shallowest = 0.12f;
        const int Straighten = 4;
        const float SoaksFrom = 0.06f, SoaksSmall = 0.4f, SoaksRun = 0.15f;

        static float[] Rained()
        {
            int w = ErodeWide, l = ErodeLong, n = w * l;
            var ground = new float[n];
            var rain = new float[n];
            var most = new float[n];
            var up = new float[n];
            var stop = new bool[n];
            for (int j = 0; j < l; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = i * ErodeCell, z = ErodeFrom + j * ErodeCell;
                    int k = j * w + i;
                    up[k] = Up(x, z);
                    ground[k] = Shaped(x, z) + Rough * (Noise(x / 38f, z / 38f, 313) + 0.6f * Noise(x / 15f, z / 15f, 311) + 0.15f * Noise(x / 4.5f, z / 4.5f, 312));
                    rain[k] = up[k] < 0.04f ? 0f : Rainy(x, z);
                    stop[k] = FromRiver(x, z) < RiverHalf + PlainBank;
                    most[k] = MostCut * GullyStrength(x, z) * Ease(Mathf.Clamp01((up[k] - 0.03f) / 0.25f)) * (1f - Mathf.Clamp01(Rock01(x, z) * 1.5f + RockNear(x, z))) * (1f - Ease(Mathf.Clamp01((z - FallFrom + 8f) / 10f)));
                }
            var cut = new float[n];
            var order = new int[n];
            var keys = new float[n];
            var area = new float[n];
            var to = new int[n];
            var from = new int[n];
            var filled = new float[n];
            for (int pass = 0; pass < Passes; pass++)
            {
                for (int k = 0; k < n; k++) filled[k] = ground[k] + cut[k];
                Fill(filled, stop, w, l);
                for (int k = 0; k < n; k++)
                {
                    order[k] = k;
                    keys[k] = -filled[k];
                    area[k] = rain[k];
                    from[k] = -1;
                }
                System.Array.Sort(keys, order);
                foreach (int k in order)
                {
                    to[k] = stop[k] ? -1 : Lowest(filled, w, l, k);
                    if (to[k] < 0) continue;
                    area[to[k]] += area[k];
                    if (from[to[k]] < 0 || area[k] > area[from[to[k]]]) from[to[k]] = k;
                }
                var next = new float[n];
                for (int k = 0; k < n; k++)
                {
                    if (area[k] < HeadArea || most[k] <= 0f) continue;
                    float grown = Mathf.Clamp01(Mathf.Log(area[k] / HeadArea) / Mathf.Log(TrunkArea / HeadArea));
                    float depth = most[k] * (Shallowest + (1f - Shallowest) * Mathf.Pow(grown, 1.3f)) * Ease(Mathf.Clamp01((up[k] - SoaksFrom - SoaksSmall * (1f - grown)) / SoaksRun));
                    float half = Mathf.Lerp(NarrowHalf, WideHalf, grown);
                    float sx = k % w, sz = k / w;
                    int count = 1, a = k, b = k;
                    for (int step = 0; step < Straighten; step++)
                    {
                        if (to[a] >= 0) { a = to[a]; sx += a % w; sz += a / w; count++; }
                        if (from[b] >= 0) { b = from[b]; sx += b % w; sz += b / w; count++; }
                    }
                    Splat(next, w, l, sx / count, sz / count, depth, half, 0.65f + 0.35f * (1f - grown));
                }
                cut = next;
            }
            Blur(cut, w, l, Smoothing);
            for (int k = 0; k < cut.Length; k++)
            {
                int j = k / w;
                cut[k] *= Mathf.Clamp01(j / 8f) * Mathf.Clamp01((l - 1 - j) / 4f);
            }
            return cut;
        }

        static int Lowest(float[] h, int w, int l, int k)
        {
            int i = k % w, j = k / w, best = -1;
            float here = h[k], steepest = 0f;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int ni = i + di, nj = j + dj;
                    if (ni < 0 || nj < 0 || ni >= w || nj >= l) continue;
                    int m = nj * w + ni;
                    float drop = (here - h[m]) / (di != 0 && dj != 0 ? 1.4142f : 1f);
                    if (drop > steepest) { steepest = drop; best = m; }
                }
            return best;
        }

        static void Splat(float[] into, int w, int l, float x, float z, float depth, float half, float walls)
        {
            int reach = Mathf.CeilToInt(half), i = Mathf.RoundToInt(x), j = Mathf.RoundToInt(z);
            for (int dj = -reach; dj <= reach; dj++)
                for (int di = -reach; di <= reach; di++)
                {
                    int ni = i + di, nj = j + dj;
                    if (ni < 0 || nj < 0 || ni >= w || nj >= l) continue;
                    float r = Mathf.Sqrt((ni - x) * (ni - x) + (nj - z) * (nj - z)) / half;
                    if (r >= 1f) continue;
                    float v = -depth * Ease(Mathf.Clamp01((1f - r) / walls));
                    int m = nj * w + ni;
                    if (v < into[m]) into[m] = v;
                }
        }

        static void Fill(float[] h, bool[] stop, int w, int l)
        {
            int n = w * l;
            var done = new bool[n];
            var heap = new Heap(n);
            for (int k = 0; k < n; k++)
            {
                int i = k % w, j = k / w;
                if (!stop[k] && i > 0 && j > 0 && i < w - 1 && j < l - 1) continue;
                done[k] = true;
                heap.Push(h[k], k);
            }
            while (heap.Count > 0)
            {
                int k = heap.Pop();
                int i = k % w, j = k / w;
                for (int dj = -1; dj <= 1; dj++)
                    for (int di = -1; di <= 1; di++)
                    {
                        int ni = i + di, nj = j + dj;
                        if (ni < 0 || nj < 0 || ni >= w || nj >= l) continue;
                        int m = nj * w + ni;
                        if (done[m]) continue;
                        done[m] = true;
                        h[m] = Mathf.Max(h[m], h[k] + 1e-3f);
                        heap.Push(h[m], m);
                    }
            }
        }

        sealed class Heap
        {
            readonly float[] keys;
            readonly int[] items;
            public int Count;

            public Heap(int size)
            {
                keys = new float[size];
                items = new int[size];
            }

            public void Push(float key, int item)
            {
                int c = Count++;
                while (c > 0)
                {
                    int p = (c - 1) / 2;
                    if (keys[p] <= key) break;
                    keys[c] = keys[p];
                    items[c] = items[p];
                    c = p;
                }
                keys[c] = key;
                items[c] = item;
            }

            public int Pop()
            {
                int top = items[0];
                float key = keys[--Count];
                int item = items[Count], c = 0;
                while (true)
                {
                    int a = 2 * c + 1;
                    if (a >= Count) break;
                    if (a + 1 < Count && keys[a + 1] < keys[a]) a++;
                    if (keys[a] >= key) break;
                    keys[c] = keys[a];
                    items[c] = items[a];
                    c = a;
                }
                keys[c] = key;
                items[c] = item;
                return top;
            }
        }

        static void Blur(float[] f, int w, int l, int passes)
        {
            var t = new float[f.Length];
            for (int p = 0; p < passes; p++)
            {
                for (int j = 0; j < l; j++)
                    for (int i = 0; i < w; i++)
                        t[j * w + i] = (f[j * w + Mathf.Max(0, i - 1)] + 2f * f[j * w + i] + f[j * w + Mathf.Min(w - 1, i + 1)]) * 0.25f;
                for (int j = 0; j < l; j++)
                    for (int i = 0; i < w; i++)
                        f[j * w + i] = (t[Mathf.Max(0, j - 1) * w + i] + 2f * t[j * w + i] + t[Mathf.Min(l - 1, j + 1) * w + i]) * 0.25f;
            }
        }
    }
}
