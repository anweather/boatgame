using UnityEngine;

// What one hears on the way into the ring with one gap (brief 440), as plain sums: outside the sea's roar on the walls; in the gap the walls close between the ear and the open sea, and a raft that drifts in at a walk hears it go within ten seconds at the bend; within, only drops, one bird now and then, and far away, low, like a lorry on a road, the sea; over it whatever gust falls near by. No music and no chime. How loud and how dull is each part's, 0 to 1; which of the game's own clips plays it is said in Clips.
public sealed class RingHeard
{
    public const float FarLeft = 0.07f, ClosesOver = 17f, BirdEvery = 41f, Lorry = 160f, OpenTop = 12000f;

    public static readonly (string part, string clip)[] Clips = { ("roar", "SoundParts/Sea/storm"), ("far", "SoundParts/Sea/below"), ("drops", "SoundParts/Places/drips"), ("rain", "SoundParts/Places/rain-still"), ("gust", "SoundParts/Sea/breeze") };

    readonly RingIsle isle;
    readonly RingWind wind;
    readonly float closesAt;

    public struct Ear
    {
        public float roar, far, drops, gust, top;
    }

    public RingHeard(RingIsle isle)
    {
        this.isle = isle;
        wind = new RingWind(isle);
        closesAt = 0.42f * isle.gap.Length;
    }

    static float Edge(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public float Shut(Vector2 at)
    {
        var (off, s) = isle.gap.Near(at);
        if (off < isle.GapWide(s, 0f) + 2f) return Edge(closesAt, closesAt + ClosesOver, s);
        return wind.Within(at) ? 1f : 0f;
    }

    public Ear At(Vector2 at, Vector2 open, double now)
    {
        float shut = Shut(at), blows = Mathf.Clamp01(open.magnitude / 20f), sea = 0.25f + 0.75f * blows;
        var (off, s) = isle.gap.Near(at);
        float drops = shut * (0.35f + 0.65f * (1f - Edge(20f, 140f, off)) * Edge(0f, 1f, s / isle.gap.Length));
        return new Ear { roar = sea * (1f - shut), far = sea * FarLeft * shut, drops = 0.12f * drops, gust = wind.Fallen(at, open, now).gust, top = Mathf.Exp(Mathf.Lerp(Mathf.Log(OpenTop), Mathf.Log(Lorry), shut)) };
    }

    public bool BirdCalls(double from, double to)
    {
        double slot = System.Math.Floor(to / BirdEvery);
        double at = (slot + 0.15 + 0.7 * Seeded.Unit(isle.seed, (int)((long)slot % 100003L), 0, 4431)) * BirdEvery;
        return at > from && at <= to;
    }
}
