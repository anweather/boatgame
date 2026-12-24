using UnityEngine;

// How high the swell stands in and behind the gap of the ring (brief 440), as plain sums: whole in the mouth, less when it runs across it; spent on the bend's walls; and from the inner end fanned out over the lagoon, falling with the root of the distance, as a harbour's does behind its entrance. And the rock under the mouth's water: it breaks when a wave stands high enough over it, in the usual far swell at every seventh, for waves come in sets; in a calm it only shows dark. The game has no tide, so there is no low water to wait for. Metres from the island's middle.
public sealed class RingSwell
{
    public const float LeastIn = 0.3f, BendFrom = 0.3f, BendTo = 0.68f, BendLeft = 0.2f, WallsTake = 900f, BreaksAt = 0.78f, Set = 7f, SetsHighest = 1.35f;

    readonly RingIsle isle;

    public RingSwell(RingIsle isle) => this.isle = isle;

    static float Edge(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public float GoesIn(Vector2 toward)
    {
        if (toward.sqrMagnitude < 1e-8f) return LeastIn;
        var inward = (isle.gap.Along(RingIsle.MouthAt) - isle.mouth).normalized;
        return Mathf.Lerp(LeastIn, 1f, Mathf.Max(0f, Vector2.Dot(toward.normalized, inward)));
    }

    public float InTheGap(float s, Vector2 toward)
    {
        float l = isle.gap.Length, goes = Mathf.Lerp(1f, GoesIn(toward), Edge(0f, RingIsle.MouthAt, s));
        return goes * Mathf.Exp(-Mathf.Max(0f, s - RingIsle.MouthAt) / WallsTake) * Mathf.Lerp(1f, BendLeft, Edge(BendFrom * l, BendTo * l, s));
    }

    public float Share(Vector2 at, Vector2 toward)
    {
        var (off, s) = isle.gap.Near(at);
        float outer = isle.CrestAt(IslandShape.Bearing(at)), r = at.magnitude;
        if (s < isle.gap.Length - 1f && off < isle.GapWide(s, 0f) + 1f) return InTheGap(s, toward);
        if (r > outer) return 1f;
        if (r > isle.EdgeAt(IslandShape.Bearing(at))) return 0f;
        var from = isle.gap.Last - at;
        float d = from.magnitude, wide = 2f * RingIsle.GapHalf, faces = Mathf.Max(0f, Vector2.Dot(-from / Mathf.Max(d, 1f), (isle.gap.Last - isle.gap.Along(isle.gap.Length - 50f)).normalized));
        return InTheGap(isle.gap.Length, toward) * Mathf.Sqrt(wide / (Mathf.PI * Mathf.Max(d, wide / Mathf.PI))) * Mathf.Lerp(0.35f, 1f, faces);
    }

    public static float InItsSet(int seed, long wave) => (wave % 7 + 7) % 7 == 3 ? SetsHighest : Mathf.Lerp(0.55f, 0.95f, Seeded.Unit(seed, (int)(wave % 100003L), 0, 4421));

    public float OverTheReef => -isle.reef.y;

    public bool Breaks(float swellHigh, long wave) => swellHigh * InItsSet(isle.seed, wave) > BreaksAt * OverTheReef;
}
