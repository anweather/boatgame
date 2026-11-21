using UnityEngine;

// The palms and the forest's trees moving in the wind (B165, B177), as numbers: from the wind's speed and the game clock alone (the same on every machine), a ladder by the wind's level (SeaWeather.Speeds: calm, light, fresh, strong, gale, storm, hurricane) of how far the trunks lean downwind and swing about that, how far round to leeward the fronds are swept (they gather on the lee side of the crown and stream there, flattening) and how wide they flutter on top of it; still in a calm, a little leaf movement in a light breeze, the trunks bent well over and every frond streaming to leeward in a gale. Each vertex carries its share (Vertex): how much of the trunk's bend reaches it, how far out along its frond it is, its frond's own phase and length; a frond's vertex also carries its crown (Crown), the point it is swept round, and the way it grew, so the whole frond turns as one. Moved is what Sway.hlsl does to a point, for the tests; Islands sets the numbers each frame for the shaders.
public static class SwayPlan
{
    public const float ForestStiff = 0.45f, LeafFlap = 0.35f, FlattenShare = 0.6f, DroopShare = 0.12f, WayMark = 10f;
    public const float RockHzA = 0.31f, RockHzB = 0.53f, FlapHzSlow = 1.1f, FlapHzFast = 2.3f, Period = 1000f;

    public static readonly string[] Levels = SeaWeather.Names;
    public static readonly float[] TrunkLean = { 0f, 0.003f, 0.012f, 0.03f, 0.065f, 0.1f, 0.13f };
    public static readonly float[] TrunkSwing = { 0f, 0.003f, 0.008f, 0.016f, 0.03f, 0.045f, 0.055f };
    public static readonly float[] FrondSweep = { 0f, 0.04f, 0.15f, 0.42f, 0.78f, 0.9f, 0.95f };
    public static readonly float[] FrondFlutter = { 0f, 0.025f, 0.04f, 0.055f, 0.075f, 0.095f, 0.11f };
    public static readonly float[] FastShare = { 0f, 0.1f, 0.3f, 0.55f, 0.8f, 1f, 1f };

    public struct Now
    {
        public float lean, rock, sweep, flapSlow, flapFast;
        public float rockA, rockB, slowPhase, fastPhase;

        public Vector4 Bend => new Vector4(lean, rock, sweep, 0f);
        public Vector4 Flap => new Vector4(flapSlow, flapFast, 0f, 0f);
        public Vector4 Phases => new Vector4(rockA, rockB, slowPhase, fastPhase);
    }

    public static float Level(float speed)
    {
        var s = SeaWeather.Speeds;
        if (speed <= s[0]) return 0f;
        for (int i = 1; i < s.Length; i++)
            if (speed <= s[i]) return i - 1 + (speed - s[i - 1]) / (s[i] - s[i - 1]);
        return s.Length - 1;
    }

    public static float Along(float[] ladder, float level)
    {
        int i = Mathf.Clamp(Mathf.FloorToInt(level), 0, ladder.Length - 1);
        if (i >= ladder.Length - 1) return ladder[ladder.Length - 1];
        return Mathf.Lerp(ladder[i], ladder[i + 1], level - i);
    }

    public static float Phase(double clock, float hz)
    {
        double p = clock * hz;
        p -= System.Math.Floor(p / Period) * Period;
        return (float)((p - System.Math.Floor(p)) * 2.0 * System.Math.PI);
    }

    public static Now At(double clock, float speed)
    {
        float level = Level(speed), flap = Along(FrondFlutter, level), fast = Along(FastShare, level);
        return new Now
        {
            lean = Along(TrunkLean, level),
            rock = Along(TrunkSwing, level),
            sweep = Along(FrondSweep, level),
            flapSlow = flap * (1f - 0.6f * fast),
            flapFast = flap * fast,
            rockA = Phase(clock, RockHzA),
            rockB = Phase(clock, RockHzB),
            slowPhase = Phase(clock, FlapHzSlow),
            fastPhase = Phase(clock, FlapHzFast),
        };
    }

    public static Vector4 Vertex(float up, float top, float along, float phase, float length, float stiff = 1f)
    {
        float share = top > 0f ? Mathf.Clamp01(up / top) : 0f;
        return new Vector4(stiff * top * share * share, Mathf.Clamp01(along), phase, length);
    }

    public static Vector4 Crown(Vector3 top, float way) => new Vector4(top.x, top.y, top.z, WayMark + way);

    public static readonly Vector4 NoCrown = Vector4.zero;

    public static float FrondPhase(int frond, float way) => Mathf.Repeat(frond * 2.39996f + way * 3f, 2f * Mathf.PI);

    public static Vector4 Leaves(float up, float top, Vector3 heap) =>
        Vertex(up, top, 1f, Mathf.Repeat(heap.x * 0.7f + heap.z * 1.3f + heap.y * 0.4f, 2f * Mathf.PI), LeafFlap, ForestStiff);

    public static Vector3 Swept(Vector3 fromCrown, float way, Vector3 downwind, Vector3 up, float sweep)
    {
        var side = Vector3.Cross(up, downwind);
        var grown = new Vector3(Mathf.Cos(way), 0f, Mathf.Sin(way));
        float turn = -Mathf.Atan2(Vector3.Dot(grown, side), Vector3.Dot(grown, downwind)) * sweep;
        float h = Vector3.Dot(fromCrown, up);
        float x = Vector3.Dot(fromCrown, downwind), y = Vector3.Dot(fromCrown, side);
        float r = Mathf.Sqrt(x * x + y * y), c = Mathf.Cos(turn), sn = Mathf.Sin(turn);
        float h2 = h * (1f - FlattenShare * sweep) - DroopShare * sweep * r;
        return downwind * (x * c - y * sn - x) + side * (x * sn + y * c - y) + up * (h2 - h);
    }

    public static Vector3 Moved(Vector3 p, Vector4 sway, Vector4 crown, Vector3 downwind, Vector3 up, float gust, Now n, float treePhase)
    {
        float rocking = 0.6f * Mathf.Sin(n.rockA + treePhase) + 0.4f * Mathf.Sin(n.rockB + 1.7f * treePhase);
        float bend = sway.x * (n.lean + n.rock * rocking) * gust;
        float out2 = sway.y * sway.y * sway.w;
        float flap = out2 * (n.flapSlow * Mathf.Sin(n.slowPhase + sway.z + 3f * sway.y) + n.flapFast * Mathf.Sin(n.fastPhase + 1.3f * sway.z + 5f * sway.y)) * gust;
        var swept = crown.w > WayMark * 0.5f ? Swept(p - new Vector3(crown.x, crown.y, crown.z), crown.w - WayMark, downwind, up, Mathf.Min(1f, n.sweep * gust)) : Vector3.zero;
        return p + swept + downwind * (bend + 0.5f * flap) + up * flap;
    }
}
