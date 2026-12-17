using System;
using System.Collections.Generic;

// The iceberg charm's berg (X25, docs/design/spells/iceberg.md; the user, 2026-11-30: "a floating iceberg in the water that you can collide with ... three times bigger than the ship"): it rises where the caster aims, up to the rules' reach along the line to it, over riseSeconds; its waterline about length by width with its top top over the sea and its keel keel under it, made of 5 to 7 lumps along its long axis, its heading, lumps and the side of its spur (a shelf spurDepth under the sea reaching spurReach out from its middle third) all from Seeded on the aim to the metre, so the outline a caster sees is the berg that rises (D2: no roll). It is refused where its waterline grown by clearOf meets a boat or a swimmer, or where any of it stands on land. It drifts down the wind at driftShare of the wind's speed in steps of DriftStepTicks, each step's wind the last leg blown at or before its start (Blow: the keeper's wind, to the millimetre a second, sent to every peer), so every peer has it in the same place to the millimetre (D19); where any of its waterline or its middle has less water under it than its keel it is aground and moves no more. From cracksFrom it cracks (the sign); at lastsSeconds it calves into its pieces, which sink over sinkSeconds; a berg past the most at once calves the oldest then (CalveAt). A boat striking it is holed as on rock (BrokenPatches: as many patches broken as the strike's leak over one patch's, rounded, none under half). Every number is strikes.json's iceberg block. Plain sums.
public readonly struct BergLump
{
    public readonly double Along, Across, HalfLength, HalfWidth, Top, Keel;
    public readonly int Piece, Seed;

    public BergLump(double along, double across, double halfLength, double halfWidth, double top, double keel, int piece, int seed)
    {
        Along = along;
        Across = across;
        HalfLength = halfLength;
        HalfWidth = halfWidth;
        Top = top;
        Keel = keel;
        Piece = piece;
        Seed = seed;
    }
}

public sealed class Iceberg
{
    public const long DriftStepTicks = 60;
    public const int OutlinePoints = 32;

    public readonly MeteorCast Cast;
    public readonly double X, Z, WayX, WayZ;
    public readonly bool Short;
    public readonly int Spur, TicksPerSecond;
    public readonly BergLump[] Lumps;
    public readonly long RisenAt;
    public long CracksAt { get; private set; }
    public long CalvesAt { get; private set; }
    public long GoneAt { get; private set; }
    long sinkTicks;
    public readonly double Length, Width, Top, Keel, SpurDepth, SpurReach, DriftShare, ClearOf;

    readonly List<(long tick, long xMm, long zMm)> legs = new();
    readonly List<(long x, long z)> steps = new();
    int groundedAt = -1;

    Iceberg(MeteorCast cast, StrikeRules r, int ticksPerSecond)
    {
        Cast = cast;
        TicksPerSecond = ticksPerSecond;
        (X, Z, Short) = Aim(cast, r);
        Length = r.IcebergLength;
        Width = r.IcebergWidth;
        Top = r.IcebergTop;
        Keel = r.IcebergKeel;
        SpurDepth = r.IcebergSpurDepth;
        SpurReach = r.IcebergSpurReach;
        DriftShare = r.IcebergDriftShare;
        ClearOf = r.IcebergClearOf;
        long place = PlaceKey(X, Z);
        double angle = Seeded.Berg(place, 0) * Math.PI;
        WayX = Math.Cos(angle);
        WayZ = Math.Sin(angle);
        Spur = Seeded.Berg(place, 1) < 0.5f ? -1 : 1;
        int n = 5 + Math.Min(2, (int)(Seeded.Berg(place, 2) * 3f));
        int peak = Math.Min(n - 1, 1 + (int)(Seeded.Berg(place, 3) * (n - 2)));
        int pieces = (int)r.IcebergPieces;
        Lumps = new BergLump[n];
        for (int i = 0; i < n; i++)
        {
            double share = (i + 0.5) / n;
            double along = Length * (share - 0.5) + (Seeded.Berg(place, 10 + i) - 0.5) * Length / n * 0.2;
            double envelope = Math.Sqrt(Math.Max(0.08, 1.0 - Math.Pow(along / (Length * 0.5), 2)));
            double halfLength = Length / (2.0 * n) * (1.2 + 0.15 * Seeded.Berg(place, 20 + i));
            double halfWidth = Width * 0.5 * envelope * (0.86 + 0.14 * Seeded.Berg(place, 30 + i));
            double across = (Seeded.Berg(place, 40 + i) - 0.5) * Width * 0.08;
            double top = i == peak ? Top : Top * (0.35 + 0.45 * Seeded.Berg(place, 50 + i)) * (0.6 + 0.4 * envelope);
            double keel = Keel * (0.55 + 0.45 * envelope);
            Lumps[i] = new BergLump(along, across, halfLength, halfWidth, top, keel, Math.Min(pieces - 1, i * pieces / n), (int)(place & 0x7FFFFFFF) ^ (i * 7919));
        }
        long tps = ticksPerSecond;
        RisenAt = cast.Tick + (long)Math.Round(r.IcebergRiseSeconds * tps);
        CracksAt = cast.Tick + (long)Math.Round(r.IcebergCracksFrom * tps);
        CalvesAt = cast.Tick + (long)Math.Round(r.IcebergLastsSeconds * tps);
        sinkTicks = (long)Math.Round(r.IcebergSinkSeconds * tps);
        GoneAt = CalvesAt + sinkTicks;
        steps.Add((Mm(X), Mm(Z)));
    }

    public static Iceberg Of(MeteorCast cast, StrikeRules rules, int ticksPerSecond) => new Iceberg(cast, rules, ticksPerSecond);

    public static (double x, double z, bool isShort) Aim(MeteorCast cast, StrikeRules rules)
    {
        double dx = cast.AimX - cast.FromX, dz = cast.AimZ - cast.FromZ;
        double far = Math.Sqrt(dx * dx + dz * dz);
        if (far <= rules.IcebergReach) return (cast.AimX, cast.AimZ, false);
        return (cast.FromX + dx * rules.IcebergReach / far, cast.FromZ + dz * rules.IcebergReach / far, true);
    }

    public static long PlaceKey(double x, double z)
    {
        unchecked { return (long)Math.Round(x) * 73856093L ^ (long)Math.Round(z) * 19349663L; }
    }

    static long Mm(double m) => (long)Math.Round(m * 1000.0);

    public (double x, double z) Local(double along, double across) => (along * WayX - across * WayZ, along * WayZ + across * WayX);

    public (double along, double across) Within(double x, double z, double atX, double atZ)
    {
        double dx = x - atX, dz = z - atZ;
        return (dx * WayX + dz * WayZ, -dx * WayZ + dz * WayX);
    }

    public IEnumerable<(double x, double z)> Outline(double atX, double atZ, double grow = 0.0, int points = OutlinePoints)
    {
        double a = Length * 0.5 + grow, b = Width * 0.5 + grow;
        for (int i = 0; i < points; i++)
        {
            double t = i * 2.0 * Math.PI / points;
            var (x, z) = Local(Math.Cos(t) * a, Math.Sin(t) * b);
            yield return (atX + x, atZ + z);
        }
    }

    public bool Covers(double x, double z, double atX, double atZ, double grow = 0.0)
    {
        var (along, across) = Within(x, z, atX, atZ);
        double a = Length * 0.5 + grow, b = Width * 0.5 + grow;
        return along * along / (a * a) + across * across / (b * b) <= 1.0;
    }

    public bool ClearOfAll(IReadOnlyList<(double x, double z)> others, double atX, double atZ)
    {
        for (int i = 0; i < others.Count; i++)
            if (Covers(others[i].x, others[i].z, atX, atZ, ClearOf)) return false;
        return true;
    }

    public bool OnLand(Func<double, double, bool> land)
    {
        if (land(X, Z)) return true;
        foreach (var (x, z) in Outline(X, Z))
            if (land(x, z)) return true;
        return false;
    }

    public int Legs => legs.Count;

    public string Afloat()
    {
        var c = System.Globalization.CultureInfo.InvariantCulture;
        var t = new System.Text.StringBuilder();
        t.Append(string.Format(c, "{0:R} {1:R} {2:R} {3:R} {4} {5} {6}", Cast.FromX, Cast.FromZ, Cast.AimX, Cast.AimZ, Cast.Tick, Cast.Charge, CalvesAt));
        foreach (var (tick, x, z) in legs) t.Append(string.Format(c, " {0} {1} {2}", tick, x, z));
        return t.ToString();
    }

    public static MeteorCast CastOf(string afloat)
    {
        var w = afloat.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var c = System.Globalization.CultureInfo.InvariantCulture;
        return new MeteorCast(double.Parse(w[0], c), double.Parse(w[1], c), double.Parse(w[2], c), double.Parse(w[3], c), long.Parse(w[4], c), int.Parse(w[5], c));
    }

    public int Take(string afloat)
    {
        var w = afloat.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var c = System.Globalization.CultureInfo.InvariantCulture;
        CalveAt(long.Parse(w[6], c));
        int blown = 0;
        for (int i = 7; i + 2 < w.Length; i += 3)
            if (Blow(long.Parse(w[i], c), long.Parse(w[i + 1], c) / 1000.0, long.Parse(w[i + 2], c) / 1000.0)) blown++;
        return blown;
    }

    public bool Blow(long tick, double windX, double windZ)
    {
        long x = Mm(windX), z = Mm(windZ);
        int at = legs.Count;
        while (at > 0 && legs[at - 1].tick > tick) at--;
        if (at > 0 && legs[at - 1].tick == tick)
        {
            if (legs[at - 1].xMm == x && legs[at - 1].zMm == z) return false;
            legs[at - 1] = (tick, x, z);
        }
        else legs.Insert(at, (tick, x, z));
        Forget(tick);
        return true;
    }

    void Forget(long tick)
    {
        long keep = Math.Max(0, (tick - Cast.Tick + DriftStepTicks - 1) / DriftStepTicks) + 1;
        if (steps.Count > keep) steps.RemoveRange((int)keep, steps.Count - (int)keep);
        if (groundedAt >= steps.Count - 1) groundedAt = -1;
    }

    (long x, long z) WindAt(long tick)
    {
        for (int i = legs.Count - 1; i >= 0; i--)
            if (legs[i].tick <= tick) return (legs[i].xMm, legs[i].zMm);
        return (0, 0);
    }

    public bool AgroundBy(long tick) => groundedAt >= 0 && Cast.Tick + (long)groundedAt * DriftStepTicks <= tick;

    bool Grounds(double x, double z, Func<double, double, double> depth)
    {
        if (depth == null) return false;
        if (depth(x, z) < Keel) return true;
        foreach (var (px, pz) in Outline(x, z, 0.0, 12))
            if (depth(px, pz) < Keel) return true;
        return false;
    }

    (long x, long z) Step(int k, Func<double, double, double> depth)
    {
        while (steps.Count <= k)
        {
            int j = steps.Count - 1;
            var from = steps[j];
            if (groundedAt >= 0 && groundedAt <= j)
            {
                steps.Add(from);
                continue;
            }
            var (wx, wz) = WindAt(Cast.Tick + j * DriftStepTicks);
            double seconds = DriftStepTicks / (double)TicksPerSecond;
            var to = (from.x + (long)Math.Round(wx * DriftShare * seconds), from.z + (long)Math.Round(wz * DriftShare * seconds));
            if (Grounds(to.Item1 / 1000.0, to.Item2 / 1000.0, depth))
            {
                groundedAt = j;
                steps.Add(from);
                continue;
            }
            steps.Add(to);
        }
        return steps[k];
    }

    public (double x, double z) At(double tick, Func<double, double, double> depth = null)
    {
        double since = Math.Max(0.0, tick - Cast.Tick) / DriftStepTicks;
        int k = (int)Math.Floor(since);
        var a = Step(k, depth);
        var b = Step(k + 1, depth);
        double f = since - k;
        return ((a.x + (b.x - a.x) * f) / 1000.0, (a.z + (b.z - a.z) * f) / 1000.0);
    }

    public (long x, long z) AtStepMm(int k, Func<double, double, double> depth = null) => Step(k, depth);

    public double RiseShare(double tick)
    {
        double t = (tick - Cast.Tick) / Math.Max(1.0, RisenAt - Cast.Tick);
        t = Math.Max(0.0, Math.Min(1.0, t));
        return t * t * (3.0 - 2.0 * t);
    }

    public bool CalveAt(long tick)
    {
        if (tick >= CalvesAt) return false;
        CalvesAt = Math.Max(tick, RisenAt);
        CracksAt = Math.Min(CracksAt, CalvesAt);
        GoneAt = CalvesAt + sinkTicks;
        return true;
    }

    public bool Risen(double tick) => tick >= RisenAt;

    public bool Cracking(double tick) => tick >= CracksAt && tick < CalvesAt;

    public bool Calved(double tick) => tick >= CalvesAt;

    public bool Gone(double tick) => tick >= GoneAt;

    public double GoneSeconds => GoneAt / (double)TicksPerSecond;

    public double DangerReach => Math.Max(Length, Width) * 0.5;

    public double SinkShare(double tick) => Math.Max(0.0, Math.Min(1.0, (tick - CalvesAt) / Math.Max(1.0, GoneAt - CalvesAt)));

    public double LifeSeconds(double tick) => (tick - Cast.Tick) / TicksPerSecond;

    public (double fromAlong, double toAlong, double across) SpurPlace()
    {
        double outer = 0.0;
        foreach (var l in Lumps)
            if (Math.Abs(l.Along) < Length / 6.0) outer = Math.Max(outer, Math.Abs(l.Across * Spur + l.HalfWidth));
        if (outer <= 0.0) outer = Width * 0.5;
        return (-Length / 6.0, Length / 6.0, Spur * (outer + SpurReach * 0.5));
    }

    public static int BrokenPatches(double litres, double onePatch) => onePatch <= 0.0 || litres < onePatch * 0.5 ? 0 : (int)Math.Round(litres / onePatch, MidpointRounding.AwayFromZero);

    public static bool ThrowsDown(double lost, StrikeRules rules) => lost >= rules.IcebergThrowsDownOver;
}
