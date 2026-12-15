// Land's litter adrift (E1127): fronds, coconuts, branches and leaf mats let go from a treed island's downwind shore at seeded times, each carried by the core's wind (as leeway) and current along a path, spread by a seeded offset that grows with its age, and sunk after a seeded life; where every piece is at a time is a pure function of the seed, its index and the clock.
using System.Collections.Generic;
using UnityEngine;

public sealed class LitterKind
{
    public string name;
    public int id;
    public float perHour, lifeHours, leewayLow, leewayHigh, lengthLow, lengthHigh, width, top, contrast;
    public float r, g, b;

    public static readonly LitterKind[] All =
    {
        new LitterKind { id = 0, name = "frond", perHour = 60f, lifeHours = 6f, leewayLow = 0.03f, leewayHigh = 0.05f, lengthLow = 1f, lengthHigh = 3f, width = 0.5f, top = 0.08f, contrast = 0.5f, r = 0.62f, g = 0.55f, b = 0.34f },
        new LitterKind { id = 1, name = "coconut", perHour = 30f, lifeHours = 20f, leewayLow = 0.02f, leewayHigh = 0.035f, lengthLow = 0.25f, lengthHigh = 0.3f, width = 0.25f, top = 0.12f, contrast = 0.5f, r = 0.28f, g = 0.2f, b = 0.1f },
        new LitterKind { id = 2, name = "branch", perHour = 15f, lifeHours = 10f, leewayLow = 0.03f, leewayHigh = 0.06f, lengthLow = 2f, lengthHigh = 5f, width = 1.2f, top = 0.4f, contrast = 0.5f, r = 0.3f, g = 0.27f, b = 0.18f },
        new LitterKind { id = 3, name = "leaf mat", perHour = 120f, lifeHours = 2f, leewayLow = 0.02f, leewayHigh = 0.03f, lengthLow = 0.3f, lengthHigh = 0.6f, width = 0.3f, top = 0.02f, contrast = 0.4f, r = 0.22f, g = 0.36f, b = 0.14f },
    };

    public float MostLife => lifeHours * 3f;
}

public sealed class LitterPiece
{
    public LitterKind kind;
    public int index;
    public double born;
    public float life, length, turn;
    public Vector2[] path;
    public int alive;

    public double Dies => born + life;
}

public sealed class LitterPlume
{
    public const float Step = 300f, Diffusion = 5f, ReachKept = 14000f, ShoreOff = 30f, LeewayMean = 0.035f;
    public const float WobbleA = 6f, WobbleB = 4f, WobbleSlow = 5400f, WobbleQuick = 2400f;

    public readonly int seed;
    public readonly IslandPlan island;
    public readonly WindBelts belts;
    public readonly SeaCurrents currents;
    public readonly float source;
    public readonly List<Vector2> shore = new();
    public readonly List<Vector2> shoreOut = new();
    public readonly List<LitterPiece> pieces = new();
    public float currentScale = 1f;
    public Vector2 extraCurrent;

    public LitterPlume(int seed, IslandPlan island, WindBelts belts, SeaCurrents currents)
    {
        this.seed = seed;
        this.island = island;
        this.belts = belts;
        this.currents = currents;
        source = SourceOf(island);
        FindShore();
    }

    public static float SourceOf(IslandPlan p)
    {
        if (p.kind == IslandKind.Tall) return 1f;
        if (p.palms < 0.2f) return 0f;
        float shoreLength = p.kind == IslandKind.Atoll ? p.reefAt * 2f * Mathf.PI * 0.3f : p.radius * Mathf.Sqrt(p.stretch) * 2f * Mathf.PI;
        float forestShore = 2f * Mathf.PI * Mathf.Sqrt(0.5f * (450f * 450f + 250f * 250f));
        return Mathf.Clamp(p.palms * shoreLength / forestShore, 0f, 1.5f);
    }

    void FindShore()
    {
        for (int k = 0; k < 144; k++)
        {
            float a = k * 2.5f;
            var way = IslandPlan.Compass(a);
            float last = -1f;
            for (float r = 0f; r < 1500f; r += 4f)
                if (island.Height(island.centre + way * r) > 0f) last = r;
            if (last < 0f) continue;
            shore.Add(island.centre + way * last);
            shoreOut.Add(way);
        }
    }

    public Vector2 Wind(Vector2 at) => belts.Wind(at);

    public Vector2 Current(Vector2 at) => currents.At(at) * currentScale + extraCurrent;

    public float Wobble(double t)
    {
        float a = 2f * Mathf.PI * Seeded.Unit(seed, 1127, 1, 0), b = 2f * Mathf.PI * Seeded.Unit(seed, 1127, 2, 0);
        return WobbleA * Mathf.Sin((float)(2.0 * System.Math.PI * t / WobbleSlow) + a) + WobbleB * Mathf.Sin((float)(2.0 * System.Math.PI * t / WobbleQuick) + b);
    }

    public Vector2 Drift(Vector2 at, float leeway, float wobble)
    {
        var w = Wind(at) * leeway;
        float c = Mathf.Cos(wobble * Mathf.Deg2Rad), s = Mathf.Sin(wobble * Mathf.Deg2Rad);
        return new Vector2(w.x * c - w.y * s, w.x * s + w.y * c) + Current(at);
    }

    public void Release(double from, double to)
    {
        pieces.Clear();
        var weights = new List<float>();
        float total = 0f;
        var mean = Wind(island.centre).normalized;
        for (int i = 0; i < shore.Count; i++)
        {
            float w = Mathf.Max(0f, Vector2.Dot(shoreOut[i], mean) + 0.15f);
            weights.Add(w);
            total += w;
        }
        foreach (var kind in LitterKind.All)
        {
            double every = 3600.0 / (kind.perHour * source);
            if (source <= 0f) continue;
            long first = (long)System.Math.Floor((from - kind.MostLife * 3600.0) / every), last = (long)System.Math.Ceiling(to / every);
            for (long n = first; n <= last; n++)
            {
                int i = (int)n;
                float U(int k) => Seeded.Unit(seed, 1127 + kind.id, i, k);
                var p = new LitterPiece
                {
                    kind = kind,
                    index = i,
                    born = (n + U(0)) * every,
                    life = Mathf.Min(-Mathf.Log(Mathf.Max(U(1), 1e-4f)) * kind.lifeHours, kind.MostLife) * 3600f,
                    length = Mathf.Lerp(kind.lengthLow, kind.lengthHigh, U(2)),
                    turn = U(3) * 180f,
                };
                if (p.Dies < from || p.born > to) continue;
                float pick = U(4) * total;
                int s = 0;
                while (s < weights.Count - 1 && pick > weights[s]) { pick -= weights[s]; s++; }
                float leeway = Mathf.Lerp(kind.leewayLow, kind.leewayHigh, U(5));
                float wob = Wobble(p.born);
                float g1 = Normal(U(6), U(7)), g2 = Normal(U(8), U(9));
                var start = shore[s] + shoreOut[s] * ShoreOff;
                int steps = Mathf.CeilToInt(p.life / Step) + 1;
                p.path = new Vector2[steps + 1];
                var at = start;
                p.alive = steps;
                for (int k = 0; k <= steps; k++)
                {
                    var d = Drift(at, leeway, wob);
                    float age = k * Step;
                    float spread = Mathf.Sqrt(2f * Diffusion * age);
                    var along = d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.right;
                    var across = new Vector2(-along.y, along.x);
                    p.path[k] = at + across * (g1 * spread) + along * (g2 * spread * 0.5f);
                    if ((at - island.centre).magnitude > ReachKept) { p.alive = k; break; }
                    at += d * Step;
                }
                pieces.Add(p);
            }
        }
    }

    static float Normal(float u1, float u2) => Mathf.Sqrt(-2f * Mathf.Log(Mathf.Max(u1, 1e-6f))) * Mathf.Cos(2f * Mathf.PI * u2);

    public bool At(LitterPiece p, double t, out Vector2 where)
    {
        where = default;
        if (t < p.born || t >= p.Dies) return false;
        double age = (t - p.born) / Step;
        int k = (int)age;
        if (k + 1 > p.alive) return false;
        where = Vector2.Lerp(p.path[k], p.path[k + 1], (float)(age - k));
        return true;
    }

    public List<Vector2> Axis(float upTo)
    {
        var line = new List<Vector2>();
        var at = island.centre;
        line.Add(at);
        float wob = 0f;
        while ((at - island.centre).magnitude < upTo && line.Count < 4000)
        {
            at += Drift(at, LeewayMean, wob) * 60f;
            line.Add(at);
        }
        return line;
    }

    public static Vector2 AxisPoint(List<Vector2> axis, Vector2 centre, float away, out Vector2 along)
    {
        for (int i = 1; i < axis.Count; i++)
            if ((axis[i] - centre).magnitude >= away)
            {
                along = (axis[i] - axis[i - 1]).normalized;
                return axis[i];
            }
        along = (axis[axis.Count - 1] - axis[axis.Count - 2]).normalized;
        return axis[axis.Count - 1];
    }
}
