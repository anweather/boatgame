using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// The sea's height and motion at many places at once (a hull's corners, every physics step): the same
// sums as SeaWaves.Sample, compiled by Burst and spread over the worker threads. A hull asks about a
// few hundred places a step, each a sum of every wave four times over: done one at a time on the main
// thread it was two thirds of all the game's own time there.
public static class SeaSampler
{
    [BurstCompile]
    struct Job : IJobParallelFor
    {
        [ReadOnly] public NativeArray<float4> a; // dir.x, dir.z, k, height for floating (SeaWaves.floatA)
        [ReadOnly] public NativeArray<float4> b; // q, phase, omega, 0
        [ReadOnly] public NativeArray<float3> at; // x, z from the sea's origin, and how rough the sea is there (Sea.Rough)
        [WriteOnly] public NativeArray<float4> result; // the water's velocity, and its height above the sea's level
        public int count, iterations;

        public void Execute(int index)
        {
            float2 xz = at[index].xy, x0 = xz;
            float rough = at[index].z;
            // The resting point whose moved place is this one (as SeaWaves.Sample).
            for (int n = 0; n < iterations; n++)
            {
                float2 d = 0f;
                for (int i = 0; i < count; i++)
                {
                    float4 wa = a[i];
                    float f = wa.z * math.dot(wa.xy, x0) - b[i].y;
                    d += wa.xy * (b[i].x * wa.w * math.cos(f));
                }
                x0 = xz - d * rough;
            }
            float height = 0f;
            float3 v = 0f;
            for (int i = 0; i < count; i++)
            {
                float4 wa = a[i], wb = b[i];
                float f = wa.z * math.dot(wa.xy, x0) - wb.y;
                math.sincos(f, out float s, out float c);
                height += wa.w * s;
                v.x += wb.x * wa.w * wa.x * wb.z * s;
                v.z += wb.x * wa.w * wa.y * wb.z * s;
                v.y -= wa.w * wb.z * c;
            }
            result[index] = new float4(v * rough, height * rough);
        }
    }

    static NativeArray<float4> a, b, result;
    static NativeArray<float3> at;

    static void Room(int n)
    {
        if (!a.IsCreated)
        {
            a = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
            b = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
        }
        if (!at.IsCreated || at.Length < n)
        {
            if (at.IsCreated) { at.Dispose(); result.Dispose(); }
            int room = Mathf.NextPowerOfTwo(Mathf.Max(n, 256));
            at = new NativeArray<float3>(room, Allocator.Persistent);
            result = new NativeArray<float4>(room, Allocator.Persistent);
        }
    }

    /// <summary>Lets go of the memory (when the sea is switched off).</summary>
    public static void Release()
    {
        if (a.IsCreated) { a.Dispose(); b.Dispose(); }
        if (at.IsCreated) { at.Dispose(); result.Dispose(); }
    }

    /// <summary>The surface's height (world y) and the water's velocity at each of the first n places.</summary>
    public static void Sample(Sea sea, Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (n <= 0) return;
        Room(n);
        var waves = sea.Waves;
        waves.Pack(a, b);
        var (ox, oz) = sea.Origin;
        for (int i = 0; i < n; i++)
            at[i] = new float3((float)(places[i].x - ox), (float)(places[i].z - oz), sea.Rough(places[i]));
        new Job { a = a, b = b, at = at, result = result, count = waves.count, iterations = 4 }.Schedule(n, 32).Complete();
        float level = sea.level;
        for (int i = 0; i < n; i++)
        {
            float4 r = result[i];
            height[i] = level + r.w;
            velocity[i] = new Vector3(r.x, r.y, r.z);
        }
    }
}
