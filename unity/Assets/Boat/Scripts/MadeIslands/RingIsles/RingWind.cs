using UnityEngine;

// The wind inside the ring with one gap (brief 440), a plain sum of the open wind, the rim and the shared clock, no chance in it (D2), laid over the wind shadow the whole island casts (WindShadow): in the gap it dies within a boat's lengths of the bend, in the lagoon a tenth of it is left. In a gale gusts fall down the inner wall on the side the wind comes from, stronger the higher the rim stands there, strike the water at its foot and run out over the lagoon as dark claws until they are spent: the far side, under the low rim, they never reach. Each is seen before it is felt, first as it bends the grass on the slope, then as a dark front on the water that comes on at a pace one can judge. Metres from the island's middle, winds in metres a second.
public sealed class RingWind
{
    public const float Left = 0.1f, SlamsAt = 1.25f, FallsFrom = 11f, FallsWhole = 20f, FallsEvery = 24f, FallsRuns = 58f, RunsAt = 11f, Strongest = 1.55f, Spreads = 0.16f, HalfWide = 40f, Long = 90f, WarnsFor = 5f, OnTheSlope = 7f;
    public const float LowRim = 95f, HighRim = 210f, RunsLeast = 130f, RunsMost = 620f, Fans = 42f;
    public const int Claws = 3;

    readonly RingIsle isle;

    public RingWind(RingIsle isle) => this.isle = isle;

    static float Edge(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public bool Within(Vector2 at) => at.magnitude < isle.CrestAt(IslandShape.Bearing(at));

    public float InTheGap(Vector2 at, out float s)
    {
        (float off, float along) = isle.gap.Near(at);
        s = along;
        return 1f - Edge(isle.GapWide(along, 0f), isle.GapWide(along, 0f) + 14f, off);
    }

    public float Open(Vector2 at)
    {
        float gap = InTheGap(at, out float s);
        if (gap <= 0f) return Within(at) ? Left : 1f;
        float dies = Edge(RingIsle.MouthAt, 0.52f * isle.gap.Length, s);
        return Mathf.Lerp(Within(at) ? Left : 1f, Mathf.Lerp(1f, Left, dies), gap);
    }

    public Vector2 At(Vector2 at, Vector2 open, Vector2 shadowed, double now)
    {
        float gap = InTheGap(at, out float s);
        bool within = Within(at);
        if (!within && gap <= 0f) return shadowed;
        float left = Open(at);
        var here = open * left;
        if (!within || gap > 0.5f)
        {
            var slam = isle.gap.Along(s + 4f) - isle.gap.Along(s - 4f);
            float turns = Edge(0f, 0.5f, 1f - left) * gap;
            float way = Mathf.Sign(Vector2.Dot(open, slam));
            here = Vector2.Lerp(open, slam.normalized * (way * open.magnitude), turns) * (left * Mathf.Lerp(1f, SlamsAt, Edge(0f, 0.15f, 1f - left) * Edge(0.6f, 0.2f, 1f - left)));
        }
        var (gust, _, toward) = Fallen(at, open, now);
        return here + toward * (gust * Strongest * open.magnitude);
    }

    public float RunsTo(float bearing) => Mathf.Lerp(RunsLeast, RunsMost, Edge(LowRim, HighRim, isle.RimAt(bearing)));

    public float Falls(float bearing) => Edge(LowRim, HighRim, isle.RimAt(bearing));

    public struct Claw
    {
        public Vector2 from, toward;
        public float ran, spent, strength;
    }

    public Claw Of(int k, Vector2 open, double now)
    {
        float strong = Edge(FallsFrom, FallsWhole, open.magnitude);
        if (strong <= 0f) return default;
        double shifted = now + k * FallsEvery, every = Claws * (double)FallsEvery, slots = System.Math.Floor(shifted / every);
        int slot = (int)(((long)slots % 100003L + 100003L) % 100003L);
        float waits = Seeded.Unit(isle.seed, slot, k, 4411) * (Claws * FallsEvery - FallsRuns), t = (float)(shifted - slots * every) - waits;
        if (t <= 0f || t >= FallsRuns) return default;
        float bearing = IslandShape.Bearing(-open) + Fans * (2f * Seeded.Unit(isle.seed, slot, k, 4412) - 1f);
        var from = IslandShape.Compass(bearing) * isle.EdgeAt(bearing);
        float falls = Falls(bearing), runs = RunsTo(bearing), ran = (t - OnTheSlope) * RunsAt;
        if (falls <= 0f) return default;
        return new Claw { from = from, toward = (0.55f * -from.normalized + 0.45f * open.normalized).normalized, ran = ran, spent = 1f - Edge(0.55f * runs, runs, ran), strength = strong * falls };
    }

    public (float gust, float dark, Vector2 toward) Fallen(Vector2 at, Vector2 open, double now)
    {
        float gust = 0f, dark = 0f;
        var toward = Vector2.zero;
        for (int k = 0; k < Claws; k++)
        {
            var c = Of(k, open, now);
            if (c.strength <= 0f) continue;
            var off = at - c.from;
            float along = Vector2.Dot(off, c.toward), aside = Mathf.Abs(off.x * c.toward.y - off.y * c.toward.x), half = HalfWide + Spreads * Mathf.Max(0f, along);
            float across = 1f - Edge(0.55f * half, half, aside), behind = c.ran - along, strength = c.strength * c.spent * across;
            if (along < -40f || strength <= 0f) continue;
            float felt = strength * Edge(0f, 14f, behind) * (1f - Edge(0.5f * Long, Long + 0.25f * Mathf.Max(0f, along), behind)), seen = strength * Edge(-WarnsFor * RunsAt, -WarnsFor * RunsAt + 12f, behind) * (1f - Edge(0.5f * Long, Long + 0.25f * Mathf.Max(0f, along), behind));
            dark = Mathf.Max(dark, seen);
            if (felt <= gust) continue;
            (gust, toward) = (felt, c.toward);
        }
        return (gust, dark, toward);
    }

    public float GrassBends(float bearing, Vector2 open, double now)
    {
        float most = 0f;
        for (int k = 0; k < Claws; k++)
        {
            var c = Of(k, open, now);
            if (c.strength > 0f && c.ran < 0f) most = Mathf.Max(most, c.strength * (1f - Edge(4f, 9f, Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(c.from), bearing)))));
        }
        return most;
    }
}
