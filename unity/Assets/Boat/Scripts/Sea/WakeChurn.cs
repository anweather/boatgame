using UnityEngine;

// How white a hull churns the water she passes over (Wake, laid by Shaders/WakeLaid.hlsl): nothing while she lies still, a full band at a raft's three knots, whiter in a chop than on flat water.
public static class WakeChurn
{
    public const float From = 0.3f, FullOver = 1.5f, Raft = 0.75f, OnFlat = 0.75f, InChop = 1.3f, ChopWhole = 1.5f;
    const float FastFrom = 2.5f, FastOver = 5f, Fast = 0.9f;

    public static float Of(float speed, float significant)
    {
        float raft = Mathf.Clamp01((speed - From) / FullOver) * Raft * Mathf.Lerp(OnFlat, InChop, Mathf.Clamp01(significant / ChopWhole));
        return Mathf.Clamp01(Mathf.Max(raft, Mathf.Clamp01((speed - FastFrom) / FastOver) * Fast));
    }
}
