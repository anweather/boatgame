using UnityEngine;

// The palms and the forest's trees moving in the wind (B165), as numbers: from the wind's speed and the game clock alone (the same on every machine), how far the trees lean downwind, how much they rock about that, how far the fronds stream out and how fast and wide they flap; still in a calm, thrashing in a storm. Each vertex carries its share (Vertex): how much of the trunk's bend reaches it, how far out along its frond it is, its frond's own phase and length. Moved is what Sway.hlsl does to a point, for the tests; Islands sets the numbers each frame for the shaders.
public static class SwayPlan
{
    public const float StillBelow = 0.5f, Storm = 24f, LeanMost = 0.1f, LeanLight = 0.004f, RockShare = 0.25f, RockLight = 0.006f;
    public const float StreamMost = 0.3f, FlapLight = 0.02f, FlapMost = 0.1f, FlapFrom = 2f, ForestStiff = 0.45f, LeafFlap = 0.35f;
    public const float RockHzA = 0.31f, RockHzB = 0.53f, FlapHzSlow = 1.1f, FlapHzFast = 2.3f, Period = 1000f;

    public struct Now
    {
        public float lean, rock, stream, flapSlow, flapFast;
        public float rockA, rockB, slowPhase, fastPhase;

        public Vector4 Bend => new Vector4(lean, rock, stream, 0f);
        public Vector4 Flap => new Vector4(flapSlow, flapFast, 0f, 0f);
        public Vector4 Phases => new Vector4(rockA, rockB, slowPhase, fastPhase);
    }

    public static float Windy(float speed) => Mathf.Clamp01((speed - StillBelow) / (Storm - StillBelow));

    public static float Phase(double clock, float hz)
    {
        double p = clock * hz;
        p -= System.Math.Floor(p / Period) * Period;
        return (float)((p - System.Math.Floor(p)) * 2.0 * System.Math.PI);
    }

    public static Now At(double clock, float speed)
    {
        float s = Windy(speed), light = Mathf.Clamp01((speed - StillBelow) / FlapFrom);
        float lean = LeanMost * s * s + LeanLight * s;
        float fast = Mathf.SmoothStep(0f, 1f, s);
        float flap = FlapLight * light + FlapMost * s;
        return new Now
        {
            lean = lean,
            rock = RockShare * lean + RockLight * s,
            stream = StreamMost * Mathf.Pow(s, 1.5f),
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

    public static float FrondPhase(int frond, float way) => Mathf.Repeat(frond * 2.39996f + way * 3f, 2f * Mathf.PI);

    public static Vector4 Leaves(float up, float top, Vector3 heap) =>
        Vertex(up, top, 1f, Mathf.Repeat(heap.x * 0.7f + heap.z * 1.3f + heap.y * 0.4f, 2f * Mathf.PI), LeafFlap, ForestStiff);

    public static Vector3 Moved(Vector3 p, Vector4 sway, Vector3 downwind, Vector3 up, float gust, Now n, float treePhase)
    {
        float rocking = 0.6f * Mathf.Sin(n.rockA + treePhase) + 0.4f * Mathf.Sin(n.rockB + 1.7f * treePhase);
        float bend = sway.x * (n.lean + n.rock * rocking) * gust;
        float out2 = sway.y * sway.y * sway.w;
        float flap = out2 * (n.flapSlow * Mathf.Sin(n.slowPhase + sway.z + 3f * sway.y) + n.flapFast * Mathf.Sin(n.fastPhase + 1.3f * sway.z + 5f * sway.y)) * gust;
        float stream = out2 * n.stream * gust;
        return p + downwind * (bend + stream + 0.5f * flap) + up * (flap - 0.3f * stream);
    }
}
