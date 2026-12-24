// The sea's waves handed to the engine (D3, T08): the surf's sea now, and the waves boats float on packed for a job (SeaSampler): (dir.x, dir.z, k, height) and (q, phase, omega, 1 when the water drifts, else 0). Apart from SeaWaves.cs because they are Unity's own types.
public sealed partial class SeaWaves
{
    public SurfSea SurfNow(float level) => new SurfSea
    {
        hs = significant, level = level, periodA = surfPeriodA, periodB = surfPeriodB, blend = surfBlend,
        phaseA = (float)surfPhaseA, phaseB = (float)surfPhaseB, washA = (float)surfWashA, washB = (float)surfWashB, on = drawn > 0, toward = new Unity.Mathematics.float2(meanToward.x, meanToward.y),
    };

    public void Pack(Unity.Collections.NativeArray<Unity.Mathematics.float4> a, Unity.Collections.NativeArray<Unity.Mathematics.float4> b, UnityEngine.Vector2 world)
    {
        float other = SeamShare(world.x), low = Sheltered(world);
        for (int i = 0; i < count; i++)
        {
            ref var w = ref drawnWaves[i];
            float height = floatA[i] * (i < drawn && w.tag < 0.5f ? low : Share(i, world)), at = other >= 1f ? phaseAcross[i] : phaseHere[i];
            if (other > 0f && other < 1f)
            {
                var turn = SeamTurn(i);
                float c = 1f - other + other * turn.x, s = other * turn.y;
                height *= UnityEngine.Mathf.Sqrt(c * c + s * s);
                at -= UnityEngine.Mathf.Atan2(s, c);
            }
            a[i] = new Unity.Mathematics.float4(w.dir.x, w.dir.y, w.k, height);
            b[i] = new Unity.Mathematics.float4(w.q, at, w.omega, drifts ? 1f : 0f);
        }
    }
}
