// A fresh scar on a cliff (#1661): the one place in ten or more along an island's cliffs where the rock came down lately, pale and sharp and with its stones still bare below it, and so the place where more will come. The map fixes it. Its hollow is cut by three sets of cracks into blocks that went whole, so its floor and its sides are steps; places are whole numbers of 1/256 m and only + - x / are used.
using System.Collections.Generic;
using UnityEngine;

public sealed class FreshScar
{
    public const int Unit = 256;
    public const float HeapWide = 0.62f, HeapSpare = 3f, Behind = 9f, BlocksTo = 31f, Around = 40f;
    const int Along = 790, Up = 610, Lean = 260, Tilt = 150, Salt = 16610;

    public readonly int key;
    public readonly Vector3 middle, foot, outward;
    public readonly float wide, tall, deep;
    internal int Rests { get; set; }
    public bool Smooth { get; internal set; }
    readonly int mx, my, mz, ox, oz, apart, high;

    public FreshScar(int key, Vector3 middle, Vector3 foot, Vector3 outward, float wide, float tall, float deep)
    {
        this.key = key;
        this.middle = middle;
        this.foot = foot;
        this.outward = outward;
        this.wide = wide;
        this.tall = tall;
        this.deep = deep;
        (mx, my, mz) = (Whole(middle.x * Unit), Whole(middle.y * Unit), Whole(middle.z * Unit));
        (ox, oz) = (Whole(outward.x * 1024f), Whole(outward.z * 1024f));
        float grain = Mathf.Clamp(tall / 17f, 0.75f, 1.7f);
        (apart, high) = (Whole(Along * grain), Whole(Up * grain));
    }

    static int Whole(float v) => Mathf.FloorToInt(v + 0.5f);

    static int Down(int v, int by) => v >= 0 ? v / by : -((by - 1 - v) / by);

    float Own(int i, int j, int what) => Seeded.Unit(key, i, j, Salt + what);

    int Cut(int v, int apart, int row, int what)
    {
        int i = Down(v, apart);
        return v - i * apart < (int)((0.12f + 0.76f * Own(i, row, what)) * apart) ? i - 1 : i;
    }

    void Laid(int x, int y, int z, out int along, out int up)
    {
        int a = (int)(((long)(x - mx) * -oz + (long)(z - mz) * ox) / 1024), u = y - my;
        along = a + u * Lean / 1024;
        up = u + a * Tilt / 1024;
    }

    public bool Near(int x, int y, int z)
    {
        int room = (int)((0.5f * Mathf.Max(wide, tall) + 7f) * Unit);
        return x - mx < room && mx - x < room && y - my < room && my - y < room && z - mz < room && mz - z < room;
    }

    public int Bite(int x, int y, int z, out int block)
    {
        block = 0;
        if (!Near(x, y, z)) return 0;
        if (Smooth) return Shell(x, y, z, out block);
        Laid(x, y, z, out int along, out int up);
        int i = Cut(along, apart, 0, 1), j = Cut(up + (int)(Own(i, 0, 2) * high), high, i, 3);
        float a = (i + 1f) * apart / (0.5f * wide * Unit), u = ((j + 1f) * high - Own(i, 0, 2) * high) / (0.5f * tall * Unit), off = a * a + u * u + 0.55f * (Own(i, j, 4) - 0.5f);
        if (off >= 1f) return 0;
        block = (i + 512) * 1024 + j + 512;
        float into = Mathf.Min(1f, 0.52f + 1.3f * (1f - off)) * (0.62f + 0.38f * Own(i, j, 5)) * (1f + 0.22f * Mathf.Clamp(u, -1f, 1f));
        return (int)(into * deep * Unit);
    }

    const float ShellWaves = 6.5f, ShellRagged = 0.34f, ShellDown = 0.95f, ShellSharp = 1.7f;

    int Shell(int x, int y, int z, out int block)
    {
        block = 0;
        float a = ((x - mx) / 1024f * -oz + (z - mz) / 1024f * ox) / Unit, u = (y - my) / (float)Unit, wave = BrokenCliffs.Noise(a / ShellWaves + (key & 63), u / ShellWaves, 42) + 0.4f * BrokenCliffs.Noise(a / (0.4f * ShellWaves), u / (0.4f * ShellWaves) + (key & 63), 43);
        float narrow = 0.5f * wide * (1f - 0.3f * Mathf.Clamp(u / (0.5f * tall), 0f, 1f)), high = (u > 0f ? 0.5f : ShellDown) * tall, off = a * a / (narrow * narrow) + u * u / (high * high) + ShellRagged * wave;
        if (off >= 1f) return 0;
        block = 1;
        float into = 1f - off;
        return (int)(into * (ShellSharp - (ShellSharp - 1f) * into) * deep * Unit);
    }

    const float MeltsBy = 3.5f;

    public int Melts(int bite)
    {
        float thin = 1f - Mathf.Clamp01(bite / (deep * Unit));
        return (int)(MeltsBy * thin * thin * Unit);
    }

    public Vector3 Between(int block, int other, Vector3 way)
    {
        var side = new Vector3(-outward.z, 0f, outward.x);
        Vector3 across = (side + Vector3.up * (Lean / 1024f)).normalized, over = (Vector3.up + side * (Tilt / 1024f)).normalized;
        float a = Vector3.Dot(way, across), u = Vector3.Dot(way, over), o = Vector3.Dot(way, outward);
        if (Mathf.Abs(o) > Mathf.Abs(a) && Mathf.Abs(o) > Mathf.Abs(u)) return o > 0f ? outward : -outward;
        bool level = block != 0 && other != 0 ? block / 1024 == other / 1024 : Mathf.Abs(u) > Mathf.Abs(a);
        return level ? u > 0f ? over : -over : a > 0f ? across : -across;
    }

    public void Below(float x, float z, out float along, out float outside)
    {
        float dx = x - foot.x, dz = z - foot.z;
        along = dz * outward.x - dx * outward.z;
        outside = dx * outward.x + dz * outward.z;
    }

    public bool Heaped(float x, float z, float ragged)
    {
        Below(x, z, out float along, out float outside);
        float half = HeapWide * wide + HeapSpare, a = along / half, b = outside / (outside < 0f ? Behind : HeapOut);
        return a * a + b * b + 0.35f * ragged < 1f;
    }

    public float HeapOut => 7f + 0.45f * wide;

    public float HeapTall => Mathf.Clamp(1.6f + 0.17f * wide, 2.5f, 7f) * (Smooth ? ChalkFan : 1f);

    const float ChalkFan = 1.5f;

    public bool Strewn(float x, float z, out float far)
    {
        Below(x, z, out float along, out float outside);
        far = outside / BlocksTo;
        return outside > -2f && outside < BlocksTo && Mathf.Abs(along) < 0.5f * wide + 0.3f * outside;
    }
}

public sealed class FreshScars
{
    public const int OneIn = 30;
    public const float Apart = 150f, Tallest = 14f, Highest = 34f, Largest = 29f, Stretch = 40f;
    const int Bin = 48;
    static readonly FreshScar[] None = new FreshScar[0];

    public readonly struct Place
    {
        public readonly int key;
        public readonly Vector3 foot, outward;
        public readonly float tall, cracked, undercut;
        public readonly bool may;

        public Place(int key, Vector3 foot, Vector3 outward, float tall, float cracked, float undercut, bool may) => (this.key, this.foot, this.outward, this.tall, this.cracked, this.undercut, this.may) = (key, foot, outward, tall, cracked, undercut, may);

        public float Loose(int seed) => cracked * (0.35f + 0.65f * undercut) * (0.45f + Seeded.Unit(seed, key, 16600));
    }

    public readonly List<FreshScar> all = new();
    public readonly int stretches;
    readonly Dictionary<(int, int), FreshScar[]> near = new();

    public FreshScars(int seed, IReadOnlyList<Place> places, System.Func<Place, float, Vector3> onTheFace, int oneIn = OneIn)
    {
        stretches = places.Count;
        var may = new List<Place>();
        foreach (var p in places)
            if (p.may && p.tall >= Tallest && p.cracked > 0.5f) may.Add(p);
        may.Sort((a, b) => a.Loose(seed) != b.Loose(seed) ? b.Loose(seed).CompareTo(a.Loose(seed)) : a.key.CompareTo(b.key));
        foreach (var p in may)
        {
            if ((all.Count + 1) * oneIn > stretches) break;
            bool clear = true;
            foreach (var s in all) clear &= (s.foot - p.foot).sqrMagnitude > Apart * Apart;
            if (!clear) continue;
            float U(int what) => Seeded.Unit(seed, p.key, 16601 + what);
            float tall = Mathf.Min(Mathf.Min(0.6f * p.tall, Largest), 10f + 9f * U(0) + 0.12f * p.tall), wide = tall * (0.75f + 0.55f * U(1)), up = Mathf.Max(0.5f * tall + 1.5f, Mathf.Min(Highest, p.tall * (0.36f + 0.2f * U(2))));
            Keep(new FreshScar(seed * 31 + p.key, onTheFace(p, up), p.foot, p.outward, wide, tall, Mathf.Clamp(0.26f * tall, 2.6f, 6.5f)));
        }
    }

    public FreshScars(IEnumerable<FreshScar> kept)
    {
        foreach (var s in kept) Keep(s);
    }

    void Keep(FreshScar s)
    {
        all.Add(s);
        for (int j = Mathf.FloorToInt((s.foot.z - FreshScar.Around) / Bin); j <= Mathf.FloorToInt((s.foot.z + FreshScar.Around) / Bin); j++)
            for (int i = Mathf.FloorToInt((s.foot.x - FreshScar.Around) / Bin); i <= Mathf.FloorToInt((s.foot.x + FreshScar.Around) / Bin); i++)
            {
                var had = near.TryGetValue((i, j), out var some) ? some : None;
                System.Array.Resize(ref had, had.Length + 1);
                had[^1] = s;
                near[(i, j)] = had;
            }
    }

    public FreshScar[] By(float x, float z) => near.TryGetValue((Mathf.FloorToInt(x / Bin), Mathf.FloorToInt(z / Bin)), out var some) ? some : None;

    public static (int, int) BinOf(int x, int z) => (x >= 0 ? x / (Bin * FreshScar.Unit) : -((Bin * FreshScar.Unit - 1 - x) / (Bin * FreshScar.Unit)), z >= 0 ? z / (Bin * FreshScar.Unit) : -((Bin * FreshScar.Unit - 1 - z) / (Bin * FreshScar.Unit)));

    public FreshScar[] In((int, int) bin) => near.TryGetValue(bin, out var some) ? some : None;

    public bool Heaped(float x, float z)
    {
        foreach (var s in By(x, z))
            if (s.Heaped(x, z, BrokenCliffs.Noise(x / 3.1f, z / 3.1f, 41))) return true;
        return false;
    }

    public bool Cut(Vector3 p)
    {
        int x = Mathf.FloorToInt(p.x * FreshScar.Unit), y = Mathf.FloorToInt(p.y * FreshScar.Unit), z = Mathf.FloorToInt(p.z * FreshScar.Unit);
        foreach (var s in By(p.x, p.z))
            if (s.Bite(x, y, z, out _) > 0) return true;
        return false;
    }

    public FreshScar StrewnBy(float x, float z, out float far)
    {
        far = 0f;
        foreach (var s in By(x, z))
            if (s.Strewn(x, z, out far)) return s;
        return null;
    }
}
