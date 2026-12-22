// Land's litter (#1127, behind -land-litter): the fronds, coconuts, branches and leaves one treed island lets go from its downwind shore at seeded times, each carried by the wind belts' wind (its leeway) and the sea's currents along a path, spread by a seeded offset that grows with its age, and sunk after a seeded life; ported from the trial in core/Experiments/E1127. Where a piece is at a time hangs on the island, the seed and the clock alone; the paths already worked out are kept only to save working them out again.
using System.Collections.Generic;
using UnityEngine;

public sealed class LandLitter
{
    public const string Flag = "-land-litter";

    public const float Step = 300f, Spreading = 5f, FarthestOut = 14000f, ShoreOff = 30f, CurrentsFrom = 15000f, LeastPalms = 0.2f;
    public const float SwayA = 6f, SwayB = 4f, SwaySlow = 5400f, SwayQuick = 2400f;
    const int Salt = 1127;
    const float ShoreRay = 1500f, ShoreStep = 4f, ShoreTurn = 2.5f;

    public sealed class Shed
    {
        public AdriftKind kind;
        public float perHour, lifeHours, leewayLow, leewayHigh, lengthLow, lengthHigh, width;

        public float LongestHours => lifeHours * 3f;
    }

    public static readonly Shed[] Sheds =
    {
        new() { kind = AdriftKind.Frond, perHour = 60f, lifeHours = 6f, leewayLow = 0.03f, leewayHigh = 0.05f, lengthLow = 1f, lengthHigh = 3f, width = 0.5f },
        new() { kind = AdriftKind.Coconut, perHour = 30f, lifeHours = 20f, leewayLow = 0.02f, leewayHigh = 0.035f, lengthLow = 0.25f, lengthHigh = 0.3f, width = 0.25f },
        new() { kind = AdriftKind.Branch, perHour = 15f, lifeHours = 10f, leewayLow = 0.03f, leewayHigh = 0.06f, lengthLow = 2f, lengthHigh = 5f, width = 1.2f },
        new() { kind = AdriftKind.Leaves, perHour = 120f, lifeHours = 2f, leewayLow = 0.02f, leewayHigh = 0.03f, lengthLow = 0.3f, lengthHigh = 0.6f, width = 0.3f },
    };

    public sealed class Path
    {
        public AdriftPiece piece;
        public double born, sinks;
        public Vector2[] places;
        public int count;

        public bool At(double clock, out AdriftPiece there)
        {
            there = piece;
            if (clock < born || clock >= sinks) return false;
            double steps = (clock - born) / Step;
            int k = (int)steps;
            if (k + 1 >= count) return false;
            there.at = Vector2.Lerp(places[k], places[k + 1], (float)(steps - k));
            return true;
        }

        public bool Passes(Vector2 eye, float within, double from, double to)
        {
            if (to < born || from >= sinks) return false;
            int first = Mathf.Max(0, (int)((from - born) / Step)), last = Mathf.Min(count - 1, (int)((to - born) / Step) + 1);
            for (int k = first; k <= last; k++)
                if (World.Distance(eye, places[k]) <= within) return true;
            return false;
        }
    }

    public readonly int seed;
    public readonly IslandPlan island;
    public readonly WindBelts belts;
    public readonly SeaCurrents currents;
    public readonly float source;
    readonly List<Vector2> shore = new(), outward = new();
    readonly List<float> weights = new();
    readonly float weighed;
    readonly Dictionary<(int shed, int index), Path> kept = new();
    readonly List<(int shed, int index)> sunk = new();

    public LandLitter(IslandPlan island, WindBelts belts, SeaCurrents currents)
    {
        seed = island.seed;
        this.island = island;
        this.belts = belts;
        this.currents = currents;
        source = SourceOf(island);
        if (source <= 0f) return;
        FindShore();
        var downwind = belts.Wind(island.centre).normalized;
        foreach (var way in outward)
        {
            float w = Mathf.Max(0f, Vector2.Dot(way, downwind) + 0.15f);
            weights.Add(w);
            weighed += w;
        }
    }

    public static SeaCurrents CurrentsRound(int worldSeed, IslandPlan island, WindBelts belts)
    {
        var near = new List<IslandPlan>();
        IslandPlan.NearInWorld(worldSeed, island.centre, CurrentsFrom, near);
        var isles = new List<(Vector2, float)>();
        foreach (var p in near) isles.Add((p.centre, p.radius * Mathf.Sqrt(Mathf.Max(1f, p.stretch))));
        return new SeaCurrents(belts, isles);
    }

    public static float SourceOf(IslandPlan p)
    {
        if (p.kind == IslandKind.Tall) return 1f;
        if (p.palms < LeastPalms) return 0f;
        float shoreLength = p.kind == IslandKind.Atoll ? p.reefAt * 2f * Mathf.PI * 0.3f : p.radius * Mathf.Sqrt(p.stretch) * 2f * Mathf.PI;
        float forestShore = 2f * Mathf.PI * Mathf.Sqrt(0.5f * (450f * 450f + 250f * 250f));
        return Mathf.Clamp(p.palms * shoreLength / forestShore, 0f, 1.5f);
    }

    void FindShore()
    {
        float from = Mathf.Floor(Mathf.Min(ShoreRay - 1f, island.half * 1.5f) / ShoreStep) * ShoreStep;
        for (float bearing = 0f; bearing < 360f; bearing += ShoreTurn)
        {
            var way = IslandPlan.Compass(bearing);
            float r = from;
            while (r >= 0f && island.Height(island.centre + way * r) <= 0f) r -= ShoreStep;
            if (r < 0f) continue;
            shore.Add(island.centre + way * r);
            outward.Add(way);
        }
    }

    float Sway(double clock)
    {
        float a = 2f * Mathf.PI * Seeded.Unit(seed, Salt, 1, 0), b = 2f * Mathf.PI * Seeded.Unit(seed, Salt, 2, 0);
        return SwayA * Mathf.Sin((float)(2.0 * System.Math.PI * clock / SwaySlow) + a) + SwayB * Mathf.Sin((float)(2.0 * System.Math.PI * clock / SwayQuick) + b);
    }

    public Vector2 Drift(Vector2 at, float leeway, float sway)
    {
        var w = belts.Wind(at) * leeway;
        float c = Mathf.Cos(sway * Mathf.Deg2Rad), s = Mathf.Sin(sway * Mathf.Deg2Rad);
        return new Vector2(w.x * c - w.y * s, w.x * s + w.y * c) + currents.At(at);
    }

    public void Afloat(double from, double to, List<Path> into)
    {
        if (shore.Count == 0) return;
        sunk.Clear();
        foreach (var pair in kept)
            if (pair.Value.sinks < from || pair.Value.born > to) sunk.Add(pair.Key);
        foreach (var key in sunk) kept.Remove(key);
        for (int s = 0; s < Sheds.Length; s++)
        {
            var shed = Sheds[s];
            double every = 3600.0 / (shed.perHour * source);
            long first = (long)System.Math.Floor((from - shed.LongestHours * 3600.0) / every), last = (long)System.Math.Ceiling(to / every);
            for (long n = first; n <= last; n++)
            {
                int i = (int)n, salt = Salt + s;
                double born = (n + Seeded.Unit(seed, salt, i, 0)) * every;
                double sinks = born + Mathf.Min(-Mathf.Log(Mathf.Max(Seeded.Unit(seed, salt, i, 1), 1e-4f)) * shed.lifeHours, shed.LongestHours) * 3600f;
                if (sinks < from || born > to) continue;
                if (!kept.TryGetValue((s, i), out var path)) kept[(s, i)] = path = Follow(shed, salt, i, born, sinks);
                into.Add(path);
            }
        }
    }

    Path Follow(Shed shed, int salt, int i, double born, double sinks)
    {
        float U(int k) => Seeded.Unit(seed, salt, i, k);
        float pick = U(4) * weighed;
        int from = 0;
        while (from < weights.Count - 1 && pick > weights[from]) pick -= weights[from++];
        float leeway = Mathf.Lerp(shed.leewayLow, shed.leewayHigh, U(5)), sway = Sway(born);
        float sideways = Normal(U(6), U(7)), along = Normal(U(8), U(9)) * 0.5f;
        int steps = Mathf.CeilToInt((float)(sinks - born) / Step) + 1;
        var path = new Path
        {
            piece = new AdriftPiece { kind = shed.kind, length = Mathf.Lerp(shed.lengthLow, shed.lengthHigh, U(2)), width = shed.width, turn = U(3) * 180f },
            born = born,
            sinks = sinks,
            places = new Vector2[steps + 1],
        };
        var at = shore[from] + outward[from] * ShoreOff;
        for (int k = 0; k <= steps; k++)
        {
            var drift = Drift(at, leeway, sway);
            float spread = Mathf.Sqrt(2f * Spreading * k * Step);
            var way = drift.sqrMagnitude > 1e-6f ? drift.normalized : Vector2.right;
            path.places[path.count++] = at + new Vector2(-way.y, way.x) * (sideways * spread) + way * (along * spread);
            if ((at - island.centre).magnitude > FarthestOut) break;
            at += drift * Step;
        }
        return path;
    }

    static float Normal(float u1, float u2) => Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(u1, 1e-6f))) * Mathf.Cos(2f * Mathf.PI * u2);
}
