// The sea's waves handed to the engine (D3, T08): the surf's sea now, and the waves boats float on packed for a job (SeaSampler): (dir.x, dir.z, k, height) and (q, phase, omega, 0). Apart from SeaWaves.cs because they are Unity's own types.
public sealed partial class SeaWaves
{
    public SurfSea SurfNow(float level) => new SurfSea
    {
        hs = significant, level = level, periodA = surfPeriodA, periodB = surfPeriodB, blend = surfBlend,
        phaseA = (float)surfPhaseA, phaseB = (float)surfPhaseB, washA = (float)surfWashA, washB = (float)surfWashB, on = drawn > 0, toward = new Unity.Mathematics.float2(meanToward.x, meanToward.y),
    };

    public void Pack(Unity.Collections.NativeArray<Unity.Mathematics.float4> a, Unity.Collections.NativeArray<Unity.Mathematics.float4> b, UnityEngine.Vector2 world)
    {
        for (int i = 0; i < count; i++)
        {
            ref var w = ref waves[i];
            a[i] = new Unity.Mathematics.float4(w.dir.x, w.dir.y, w.k, floatA[i] * Share(i, world));
            b[i] = new Unity.Mathematics.float4(w.q, phase[i], w.omega, 0f);
        }
    }
}
