using UnityEngine;

// The sea of cloud poured over a saddle (seen from above, brief 337): where the wind carries the overcast's floor against a ridge, it climbs as high as the wind's own push lifts it (its speed over how stiffly the air is layered, Layered), goes over the lowest place and falls down the lee side like water, thinning till it is gone. It is the peak's own cap (PeakCap.shader) laid over a saddle: Laid gives the numbers of that shader's block for a saddle (its material with SkyParts.Pour on, and _PeakCapGround holding the mountain's heights, which the fall follows down), Amount how much pours now, 0 for none, when nothing is to be drawn. Plain arithmetic for the core; whoever owns the mountain draws the box, as ForestBeacon does the island's.
public static class CloudPour
{
    public const float Layered = 0.012f, ClimbsEasily = 0.35f, Thick = 0.42f, ThickLeast = 60f, ThickMost = 190f, FloorTop = 520f, LeastSeen = 0.02f;

    public readonly struct Saddle
    {
        public readonly Vector3 at;
        public readonly Vector2 lee;
        public readonly float half, runs, falls;

        public Saddle(Vector3 at, Vector2 lee, float half, float runs, float falls)
        {
            this.at = at;
            this.lee = lee.normalized;
            this.half = half;
            this.runs = runs;
            this.falls = falls;
        }
    }

    public static float Lifts(float speed) => Mathf.Max(speed, 0f) / Layered;

    public static float Amount(Saddle s, float cloudBase, float overcast, Vector2 wind)
    {
        float across = Vector2.Dot(wind, s.lee), climbs = Mathf.Max(s.at.y - cloudBase - FloorTop, 0f), lifts = Lifts(across);
        if (lifts <= 0f) return 0f;
        float amount = Mathf.Clamp01(overcast) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ClimbsEasily, 1f, climbs / lifts)));
        return amount < LeastSeen ? 0f : amount;
    }

    public static ForestCap.Soft Laid(Saddle s, float amount, float drift)
    {
        float tall = Mathf.Clamp(s.half * Thick, ThickLeast, ThickMost);
        return new ForestCap.Soft(new Vector4(amount, drift * ForestCap.FlowsAt, 0f, 3f), new Vector4(s.at.x, s.at.y, s.at.z, s.runs), new Vector4(s.lee.x, s.lee.y, s.half, tall),
            new Vector4(s.half * ForestCap.SoftWider, tall * ForestCap.SoftFalls + s.falls, s.half, tall * ForestCap.SoftStands));
    }
}
