using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// Where the game's sea breaks at many places at once (B309): Breakers.BreakingAt's sums (the drawn surface's rest point, then its Jacobian under the fold) compiled by Burst and spread over the worker threads, so a hull's gunwale is asked each physics step without costing the main thread.
public static class BreakersForJobs
{
    [BurstCompile]
    struct Job : IJobParallelFor
    {
        [ReadOnly] public NativeArray<float4> waves;
        [ReadOnly] public NativeArray<float2> at;
        [WriteOnly] public NativeArray<float> result;
        public int count;
        public float fold;

        public void Execute(int index)
        {
            float2 xz = at[index], x0 = xz;
            for (int n = 0; n < 3; n++)
            {
                float2 d = 0f;
                for (int i = 0; i < count; i++)
                {
                    float4 w = waves[i];
                    float2 dir = math.float2(w.x, w.y);
                    d += dir * (w.w * math.cos(w.z * math.dot(dir, x0) - phases[i]));
                }
                x0 = xz - d;
            }
            float jxx = 1f, jxz = 0f, jzz = 1f;
            for (int i = 0; i < count; i++)
            {
                float4 w = waves[i];
                float s = math.sin(w.z * (w.x * x0.x + w.y * x0.y) - phases[i]);
                float f = w.w * w.z * s;
                jxx -= f * w.x * w.x;
                jxz -= f * w.x * w.y;
                jzz -= f * w.y * w.y;
            }
            float j = jxx * jzz - jxz * jxz;
            result[index] = fold > 0f ? math.saturate((fold - j) / fold) : 0f;
        }

        [ReadOnly] public NativeArray<float> phases;
    }

    static NativeArray<float4> waves;
    static NativeArray<float> phases, result;
    static NativeArray<float2> at;

    static void Room(int n)
    {
        if (!waves.IsCreated)
        {
            waves = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
            phases = new NativeArray<float>(SeaWaves.MaxDrawn, Allocator.Persistent);
        }
        if (at.IsCreated && at.Length >= n) return;
        if (at.IsCreated) { at.Dispose(); result.Dispose(); }
        int size = Mathf.Max(64, Mathf.NextPowerOfTwo(n));
        at = new NativeArray<float2>(size, Allocator.Persistent);
        result = new NativeArray<float>(size, Allocator.Persistent);
    }

    public static void Many(SeaWaves sea, double originX, double originZ, float strength, Vector3[] places, int n, float[] into)
    {
        if (n <= 0) return;
        Room(n);
        Schedule(sea, originX, originZ, strength, places, n, waves, phases, at, result).Complete();
        for (int i = 0; i < n; i++) into[i] = result[i];
    }

    public static JobHandle Schedule(SeaWaves sea, double originX, double originZ, float strength, Vector3[] places, int n, NativeArray<float4> waves, NativeArray<float> phases, NativeArray<float2> at, NativeArray<float> result)
    {
        int count = Mathf.Min(sea.drawn, SeaWaves.MaxDrawn);
        float low = sea.ShelteredHere(new Vector2((float)(places[0].x - originX), (float)(places[0].z - originZ)));
        for (int i = 0; i < count; i++)
        {
            var w = sea.waves[i];
            waves[i] = new float4(w.dir.x, w.dir.y, w.k, w.q * (w.a * (w.tag < 0.5f ? low : 1f)));
            phases[i] = sea.phase[i];
        }
        for (int i = 0; i < n; i++) at[i] = new float2((float)(places[i].x - originX), (float)(places[i].z - originZ));
        return new Job { waves = waves, phases = phases, at = at, result = result, count = count, fold = Breakers.FoldAt(strength) }.Schedule(n, 16);
    }
}
