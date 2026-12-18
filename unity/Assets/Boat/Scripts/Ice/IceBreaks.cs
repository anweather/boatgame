using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The ice broken by players and by the wall's own calving (W07, unity/docs/sky-and-light.md "Bites in the wall"): a meteor striking the ice wall's face blasts a bite out of it, a bay as wide and deep as the burst makes it, its slab breaking off into bergy bits and growlers that drift on with the rest; a natural calving (IceCalving) takes a bite of its slab's thickness at its fall; every bite fills back in as the ice behind flows south at FlowADay (the fastest real glacier's, temperature-and-ice.md section 4), and however many bites a crew piles up the face never stands more than Deepest behind its line (the ice behind runs on north to the world's edge, rising to the ice sheet, so there is never a way through); a meteor striking a piece of drifting ice shatters it into smaller pieces that drift on in its frame, a small one gone in the splash. The players' bites and shatters are the world's state, kept in the save (Text, Read) and made alike on every peer from the same strike; the natural bites are the seed's and the clock's.
public static class IceBreaks
{
    public const float FlowADay = 40f, Deepest = 240f, WidePerBurst = 6f, LeastWide = 18f, MostWide = 70f, DeepPerBurst = 3f, LeastDeep = 8f, MostDeep = 30f;
    public const float StruckBefore = 14f, StruckBehind = 60f, ShatterReach = 4f, GoneBelow = 2.5f, LeastFragment = 1f, ChunkArea = 90f;
    public const int Most = 256, MostChunks = 12, LeastChunks = 3, Version = 1;
    const int Salt = 7700;

    public struct Bite
    {
        public float x, width, depth;
        public double at;
        public int id;
    }

    public struct Shatter
    {
        public IceDrift.Piece piece;
        public double at;
        public int id;
    }

    public sealed class Seen
    {
        public double world;
        public Bite[] active = System.Array.Empty<Bite>();
        public Bite[] kept = System.Array.Empty<Bite>();
        public Shatter[] shattered = System.Array.Empty<Shatter>();

        public float Dent(float x) => IceBreaks.Dent(x, world, active);
    }

    static readonly List<Bite> bites = new();
    static readonly List<Shatter> shatters = new();
    static readonly List<IceCalving.Calving> calvings = new();

    public static IReadOnlyList<Bite> Bites => bites;

    public static IReadOnlyList<Shatter> Shatters => shatters;

    public static int Changes { get; private set; }

    public static float FlowPerSecond => (float)(FlowADay / GameDay.Seconds);

    public static float FillsIn(float depth) => depth / FlowPerSecond;

    public static float DepthAt(in Bite b, double world)
    {
        double since = world - b.at;
        if (since < 0.0) return 0f;
        return Mathf.Max(0f, b.depth - FlowPerSecond * (float)since);
    }

    public static float Fresh(in Bite b, double world) => b.depth > 0f ? DepthAt(b, world) / b.depth : 0f;

    public const float WallFrom = 0.55f, WallSpread = 0.12f, WallFall = 0.3f, BackBow = 0.08f;

    public static float Profile(float dx, float width, float jag)
    {
        float t = Mathf.Abs(dx) / (0.5f * width);
        float wall = WallFrom + WallSpread * jag;
        if (t < wall) return 1f - BackBow * (t / wall) * (t / wall);
        float fall = Mathf.Clamp01((t - wall) / WallFall);
        return (1f - BackBow) * (1f - fall * fall * (3f - 2f * fall));
    }

    public static float JagAt(in Bite b, float x)
    {
        float u = x / (3f * IceWall.FineStep);
        int i = Mathf.FloorToInt(u);
        float f = u - i;
        f = f * f * (3f - 2f * f);
        return Mathf.Lerp(Seeded.Unit(b.id, i, Salt + 9), Seeded.Unit(b.id, i + 1, Salt + 9), f);
    }

    public static float Dent(float x, double world, IReadOnlyList<Bite> active)
    {
        if (active == null || active.Count == 0) return 0f;
        float sum = 0f;
        for (int i = 0; i < active.Count; i++)
        {
            var b = active[i];
            float p = Profile(World.Toward(b.x, x), b.width, JagAt(b, x));
            if (p > 0f) sum += p * DepthAt(b, world);
        }
        return sum <= 0f ? 0f : Deepest * (1f - Mathf.Exp(-sum / Deepest));
    }

    public static float Face(int seed, float x, double world, IReadOnlyList<Bite> active) => IceWall.FaceZ(seed, x) + Dent(x, world, active);

    public static Bite OfCalving(int seed, in IceCalving.Calving c) => new Bite { x = c.x, width = c.width, depth = c.thick, at = c.at, id = -1 - (int)((((long)c.stretch * 1000003L) ^ c.k) & 0x3fffffff) };

    public static void Active(int seed, float x, float reach, double world, List<Bite> into)
    {
        into.Clear();
        for (int i = 0; i < bites.Count; i++)
        {
            var b = bites[i];
            if (DepthAt(b, world) <= 0f) continue;
            b.x = World.Near(b.x, x);
            if (Mathf.Abs(b.x - x) > reach + b.width) continue;
            into.Add(b);
        }
        double back = FillsIn(IceCalving.MostThick);
        IceCalving.Near(seed, x, reach, world - back + IceCalving.Lasts, world + IceCalving.CracksFor, calvings);
        for (int i = 0; i < calvings.Count; i++)
        {
            var b = OfCalving(seed, calvings[i]);
            if (DepthAt(b, world) <= 0f) continue;
            into.Add(b);
        }
    }

    public static Seen SeenNow(int seed, float x, float reach, double world)
    {
        var active = new List<Bite>();
        Active(seed, x, reach, world, active);
        return new Seen { world = world, active = active.ToArray(), kept = bites.ToArray(), shattered = shatters.ToArray() };
    }

    public static float WidthOf(float burst) => Mathf.Clamp(WidePerBurst * burst, LeastWide, MostWide);

    public static float DepthOf(float burst) => Mathf.Clamp(DeepPerBurst * burst, LeastDeep, MostDeep);

    public static int IdOf(float x, float z, double world) => (int)(((long)Mathf.RoundToInt(x * 4f) * 73856093L ^ (long)Mathf.RoundToInt(z * 4f) * 19349663L ^ (long)System.Math.Round(world * 60.0) * 83492791L) & 0x3fffffff);

    public static bool BitesWall(int seed, float x, float z, float burst, double world, IReadOnlyList<Bite> active, out Bite bite)
    {
        bite = default;
        float off = Face(seed, x, world, active) - z;
        if (off > StruckBefore + burst || off < -StruckBehind) return false;
        bite = new Bite { x = x, width = WidthOf(burst), depth = DepthOf(burst), at = world, id = IdOf(x, z, world) };
        return true;
    }

    public static bool ShattersPiece(float x, float z, float burst, double world, IReadOnlyList<IceDrift.Piece> near, out Shatter shatter)
    {
        shatter = default;
        float best = float.MaxValue;
        bool found = false;
        for (int i = 0; i < near.Count; i++)
        {
            var p = near[i];
            if (p.kind == IceDrift.Kind.Brash || !IceDrift.Solid(p) || !Afloat(p)) continue;
            float px = IceDrift.XAt(p.u, world);
            float d = World.Distance(new Vector2(x, z), new Vector2(px, p.z)) - 0.5f * p.size;
            if (d > burst + ShatterReach || d >= best) continue;
            best = d;
            shatter = new Shatter { piece = p, at = world, id = IdOf(x, z, world) };
            found = true;
        }
        return found;
    }

    public static bool Afloat(in IceDrift.Piece p) => IceDrift.Shown(p.clear) >= 0.5f;

    public static void Add(in Bite b)
    {
        bites.Add(b);
        if (bites.Count > Most) bites.RemoveAt(0);
        Changes++;
    }

    public static void Add(in Shatter s)
    {
        shatters.Add(s);
        if (shatters.Count > Most) shatters.RemoveAt(0);
        Changes++;
    }

    public static void Clear()
    {
        bites.Clear();
        shatters.Clear();
        Changes++;
    }

    public static long KeyOf(in IceDrift.Piece p) => ((long)p.column << 20) | (long)(p.row & 0xfffff) | ((long)p.layer << 40);

    static IceDrift.Piece Made(int seed, int id, int j, IceDrift.Kind kind, float size, float u, float z, double born)
    {
        float b = Seeded.Unit(seed, id, j, Salt + 1), c = Seeded.Unit(seed, id, j, Salt + 2);
        float top = kind switch
        {
            IceDrift.Kind.BergyBit => size * (0.3f + 0.25f * b),
            IceDrift.Kind.Floe => 0.35f + 0.35f * b,
            _ => 0.25f + size * (0.22f + 0.15f * b),
        };
        return new IceDrift.Piece
        {
            kind = kind,
            layer = kind == IceDrift.Kind.BergyBit ? IceDrift.Layer.Big : IceDrift.Layer.Fine,
            column = -1 - (id & 0xfffff),
            row = j,
            look = (int)(c * 3f),
            u = u,
            z = z,
            size = size,
            top = top,
            sunk = kind == IceDrift.Kind.Floe ? 0.6f + 0.9f * c : size * (0.3f + 0.2f * c),
            turn = Seeded.Unit(seed, id, j, Salt + 3) * Mathf.PI * 2f,
            shade = Seeded.Unit(seed, id, j, Salt + 4),
            born = born,
        };
    }

    static float UOf(float x, double world)
    {
        double u = x - World.West + IceDrift.Shift(world);
        u -= System.Math.Floor(u / World.Around) * World.Around;
        return (float)u;
    }

    public static int ChunkCount(in Bite b) => Mathf.Clamp(Mathf.RoundToInt(b.width * b.depth / ChunkArea), LeastChunks, MostChunks);

    public static void Chunks(int seed, in Bite b, float face, List<IceDrift.Piece> into)
    {
        int n = ChunkCount(b);
        for (int j = 0; j < n; j++)
        {
            float a = Seeded.Unit(seed, b.id, j, Salt + 5), s = Seeded.Unit(seed, b.id, j, Salt + 6), o = Seeded.Unit(seed, b.id, j, Salt + 7);
            bool big = j < (n + 2) / 3;
            var kind = big ? IceDrift.Kind.BergyBit : IceDrift.Kind.Growler;
            float size = big ? 5f + 5f * s : 1f + 3f * s * s;
            float x = b.x + (a - 0.5f) * 0.9f * b.width;
            float z = face - (0.5f * size + 4f + o * (b.depth + 25f));
            into.Add(Made(seed, b.id, j, kind, size, UOf(x, b.at), z, b.at));
        }
    }

    public static void Fragments(int seed, in Shatter s, List<IceDrift.Piece> into)
    {
        var p = s.piece;
        if (p.size < GoneBelow) return;
        int n = p.kind switch
        {
            IceDrift.Kind.Berg => 6,
            IceDrift.Kind.BergyBit => 4,
            IceDrift.Kind.Floe => 4,
            _ => 2,
        };
        for (int j = 0; j < n; j++)
        {
            float a = Seeded.Unit(seed, s.id, j, Salt + 8), r = Seeded.Unit(seed, s.id, j, Salt + 9), k = Seeded.Unit(seed, s.id, j, Salt + 10);
            float size = p.size * (0.3f + 0.25f * k);
            if (size < LeastFragment) continue;
            var kind = p.kind == IceDrift.Kind.Floe ? IceDrift.Kind.Floe : size >= 5f ? IceDrift.Kind.BergyBit : IceDrift.Kind.Growler;
            float angle = (j + 0.6f * a) * Mathf.PI * 2f / n, out1 = (0.35f + 0.45f * r) * p.size;
            float u = p.u + Mathf.Cos(angle) * out1;
            float z = p.z + Mathf.Sin(angle) * out1;
            into.Add(Made(seed, s.id, j, kind, size, u, z, s.at));
        }
    }

    public static void Into(int seed, Vector2 at, float reach, IReadOnlyList<Vector3> land, Seen seen, List<IceDrift.Piece> pieces)
    {
        if (seen == null || (seen.kept.Length == 0 && seen.shattered.Length == 0)) return;
        var gone = new HashSet<long>();
        foreach (var s in seen.shattered)
            if (s.at <= seen.world) gone.Add(KeyOf(s.piece));
        if (gone.Count > 0) pieces.RemoveAll(p => gone.Contains(KeyOf(p)));
        var made = new List<IceDrift.Piece>();
        foreach (var b in seen.kept)
        {
            if (b.at > seen.world) continue;
            Chunks(seed, b, IceWall.FaceZ(seed, b.x) + Dent(b.x, b.at - 0.001, seen.kept), made);
        }
        foreach (var s in seen.shattered)
            if (s.at <= seen.world) Fragments(seed, s, made);
        foreach (var p0 in made)
        {
            var p = p0;
            if (gone.Contains(KeyOf(p))) continue;
            p.x = IceDrift.XAt(p.u, seen.world);
            if (World.Distance(at, new Vector2(p.x, p.z)) > Mathf.Min(reach, IceDrift.Reach(p))) continue;
            p.clear = IceDrift.ClearanceOf(seed, p, p.x, seen.world, land, seen.Dent(p.x));
            pieces.Add(p);
        }
    }

    static string N(double v) => v.ToString("R", CultureInfo.InvariantCulture);

    static string N(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    public static string Text()
    {
        if (bites.Count == 0 && shatters.Count == 0) return "";
        var t = new StringBuilder();
        t.Append(Version);
        foreach (var b in bites) t.Append(";b,").Append(N(b.x)).Append(',').Append(N(b.width)).Append(',').Append(N(b.depth)).Append(',').Append(N(b.at)).Append(',').Append(b.id);
        foreach (var s in shatters)
        {
            var p = s.piece;
            t.Append(";s,").Append((int)p.kind).Append(',').Append(p.column).Append(',').Append(p.row).Append(',').Append((int)p.layer).Append(',').Append(p.look)
                .Append(',').Append(N(p.u)).Append(',').Append(N(p.z)).Append(',').Append(N(p.size)).Append(',').Append(N(p.top)).Append(',').Append(N(p.sunk))
                .Append(',').Append(N(p.turn)).Append(',').Append(N(p.shade)).Append(',').Append(N(s.at)).Append(',').Append(s.id);
        }
        return t.ToString();
    }

    public static bool Read(string text)
    {
        bites.Clear();
        shatters.Clear();
        Changes++;
        return Parse(text, bites, shatters);
    }

    public static int Merge(string text)
    {
        var heardBites = new List<Bite>();
        var heardShatters = new List<Shatter>();
        if (!Parse(text, heardBites, heardShatters)) return -1;
        int added = 0;
        foreach (var b in heardBites)
        {
            if (bites.Exists(h => h.id == b.id)) continue;
            Add(b);
            added++;
        }
        foreach (var s in heardShatters)
        {
            if (shatters.Exists(h => h.id == s.id)) continue;
            Add(s);
            added++;
        }
        return added;
    }

    static bool Parse(string text, List<Bite> bites, List<Shatter> shatters)
    {
        if (string.IsNullOrEmpty(text)) return true;
        var parts = text.Split(';');
        if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int version) || version > Version) return false;
        var inv = CultureInfo.InvariantCulture;
        for (int i = 1; i < parts.Length; i++)
        {
            var f = parts[i].Split(',');
            if (f[0] == "b" && f.Length == 6)
                bites.Add(new Bite { x = float.Parse(f[1], inv), width = float.Parse(f[2], inv), depth = float.Parse(f[3], inv), at = double.Parse(f[4], inv), id = int.Parse(f[5], inv) });
            else if (f[0] == "s" && f.Length == 15)
                shatters.Add(new Shatter
                {
                    piece = new IceDrift.Piece
                    {
                        kind = (IceDrift.Kind)int.Parse(f[1], inv),
                        column = int.Parse(f[2], inv),
                        row = int.Parse(f[3], inv),
                        layer = (IceDrift.Layer)int.Parse(f[4], inv),
                        look = int.Parse(f[5], inv),
                        u = float.Parse(f[6], inv),
                        z = float.Parse(f[7], inv),
                        size = float.Parse(f[8], inv),
                        top = float.Parse(f[9], inv),
                        sunk = float.Parse(f[10], inv),
                        turn = float.Parse(f[11], inv),
                        shade = float.Parse(f[12], inv),
                    },
                    at = double.Parse(f[13], inv),
                    id = int.Parse(f[14], inv),
                });
        }
        return true;
    }
}
