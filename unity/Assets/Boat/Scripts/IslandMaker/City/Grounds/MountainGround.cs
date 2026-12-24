using UnityEngine;

// The mountain test ground (C143's biome grounds, the user 2026-12-08): an alpine valley 640 m square, no seed, made as a glacier left it and as rock, rain and a stream have worked it since. A cirque in the south holds a tarn under its north-facing headwall, whose crest is a sharp arete with a horn at its west end; a rock step (the riegel) of ice-smoothed knobs drops north from the tarn's lip to a flat meadow bench, the floor of a lake the terminal moraine dammed and the stream has since cut down through; lateral moraines run along both sides. The walls are first given buttresses and couloirs, then rained on (droplets started by a fixed hash), then shed rock that rolls down and comes to rest at its angle of repose as talus cones and aprons; the steep rock then steadied over its neighbours (Steadied), so the rain's pits and spikes on a face do not stand as teeth; last the stream is cut from the tarn's outlet down the riegel and across the bench. Metres, x east and z north from its south-west corner; every unevenness is a fixed hash of the place, never a seed.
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
    internal static readonly MountainLine stream = new(StreamKnots(), 10, 30f, -200f, 900f, 16f);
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
        MountainWeathered g = Built.grid;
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
        h += MountainMoraines.Ribs(m, u) + MountainMoraines.Floored(x, z, m, u) + MountainMoraines.Moraine(m) + MountainMoraines.Knobbed(m) - OldChannel(x, z);
        return Basin(x, z, h);
    }

    public static float Profile(float u) => 0.5f * (1f - Mathf.Pow(1f - u, 1.5f)) + 0.5f * Mathf.Pow(u, 3f);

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
        float crestStones = MountainMoraines.MoraineCrest(m) * Ease(Mathf.Clamp01(0.3f + 1.5f * TestGround.Noise(x / 5f, z / 5f, 258)));
        float shingle = Mathf.Max(gravel, Mathf.Max(shore, 0.7f * crestStones));

        float bank = r.from < r.half + r.plain + 6f && r.from > r.half + r.plain - 0.5f ? Ease(Mathf.Clamp01((slope - 0.35f) / 0.2f)) : 0f;
        float raw = MountainMoraines.Moraine(m) > 1.5f ? Ease(Mathf.Clamp01((slope - 0.5f) / 0.15f)) * Ease(Mathf.Clamp01(0.3f + 1.4f * TestGround.Noise(x / 7f, z / 7f, 259))) : 0f;
        float gully = cut < -0.8f && u > 0.05f ? Ease(Mathf.Clamp01((-cut - 0.8f) / 1.5f)) * 0.8f : 0f;
        bank *= Ease(Mathf.Clamp01(0.2f + 1.5f * TestGround.Noise(x / 5f, z / 5f, 265))) * (r.inside > 0.02f ? 0f : Mathf.Clamp01(r.outside * 2.5f));
        float earth = Mathf.Max(bank, Mathf.Max(raw, gully)) * 0.9f;

        float nearWater = r.from < 40f ? 1f - Mathf.Clamp01((r.from - r.half - r.plain) / 18f) : 0f;
        float toe = talus > 0.05f && talus < 1.2f && slope < 0.25f ? 0.6f : 0f;
        float bench = m.s > 176f && m.s < 352f && u < 0.02f && MountainMoraines.Moraine(m) < 0.6f ? 0.3f + 2f * OldChannel(x, z) : 0f;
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

    static float Bump(float x, float z, Vector2 at, float reach)
    {
        float dx = x - at.x, dz = z - at.y;
        return Mathf.Exp(-(dx * dx + dz * dz) / (reach * reach));
    }

    static float Along((float s, float floor)[] table, float s)
    {
        if (s <= table[0].s) return table[0].floor;
        for (int i = 1; i < table.Length; i++)
            if (s <= table[i].s)
                return Mathf.Lerp(table[i - 1].floor, table[i].floor, Ease((s - table[i - 1].s) / (table[i].s - table[i - 1].s)));
        return table[table.Length - 1].floor;
    }

    static Vector2[] StreamKnots() => Knots(StreamCourse);

    static Vector2[] Knots((float s, float o)[] course)
    {
        var k = new Vector2[course.Length];
        for (int i = 0; i < k.Length; i++) k[i] = OnValley(course[i].s, course[i].o);
        return k;
    }

    internal static float Sample(float[] f, float x, float z)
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
        public static readonly MountainWeathered grid = MountainWeathered.Make();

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
}
