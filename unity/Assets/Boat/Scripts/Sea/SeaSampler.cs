using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// The sea's height and motion at many places at once (a hull's corners, every physics step): the same
// sums as SeaWaves.Sample, compiled by Burst and spread over the worker threads, with the surf along a
// shore (Surf) and the whirlpools' water (B162, Whirlpools). So few places that waking a worker costs more
// than the sums (HereTo), and one place alone (Sea.Sample), are worked out by the same compiled job where
// it is asked.
public static class SeaSampler
{
    [BurstCompile]
    struct Job : IJobParallelFor
    {
        [ReadOnly] public NativeArray<float4> a;
        [ReadOnly] public NativeArray<float4> b;
        [ReadOnly] public NativeArray<float3> at;
        [WriteOnly] public NativeArray<float4> result;
        public SurfBed bed;
        public SurfSea surf;
        public float2 origin;
        public int count, iterations;

        public void Execute(int index) => result[index] = Point(a, b, count, iterations, at[index].xy, at[index].z, origin, bed, surf);
    }

    const float Moment = 0.05f;

    public static float4 Point(NativeArray<float4> a, NativeArray<float4> b, int count, int iterations, float2 xz, float rough, float2 origin, in SurfBed bed, in SurfSea surf)
    {
        bool shore = bed.present && surf.on;
        float open = Surf.Height0(surf.hs, rough);
        float2 x0 = xz;
        float scale = rough;
        for (int n = 0; n < iterations; n++)
        {
            if (shore) scale = rough * Surf.OpenSeaHere(bed, x0 + origin, surf.level, open, surf.toward);
            float2 d = 0f;
            for (int i = 0; i < count; i++)
            {
                float4 wa = a[i];
                float f = wa.z * math.dot(wa.xy, x0) - b[i].y;
                d += wa.xy * (b[i].x * wa.w * math.cos(f));
            }
            x0 = xz - d * scale;
        }
        if (shore) scale = rough * Surf.OpenSeaHere(bed, x0 + origin, surf.level, open, surf.toward);
        float height = 0f;
        float3 v = 0f;
        for (int i = 0; i < count; i++)
        {
            float4 wa = a[i], wb = b[i];
            float f = wa.z * math.dot(wa.xy, x0) - wb.y;
            math.sincos(f, out float s, out float c);
            height += wa.w * s;
            v.x += wa.w * wa.x * wb.z * s;
            v.z += wa.w * wa.y * wb.z * s;
            v.y -= wa.w * wb.z * c;
        }
        height *= scale;
        v *= scale;
        if (count > 0 && b[0].w > 0f) v.xz = Flow(a, b, count, xz, scale);
        if (!shore) return new float4(v, height);
        float2 world = xz + origin;
        float4 here = bed.At(world);
        float2 shoreward = bed.WayAt(world);
        float h0 = open * Surf.Lee(shoreward, surf.toward) * bed.ShelterAt(world);
        float roller = Surf.Roller(here, world, h0, surf, 0f);
        float sheet = Surf.Sheet(here, world, h0, surf, 0f);
        if (sheet > height + roller) return new float4(0f, (Surf.Sheet(here, world, h0, surf, Moment) - Surf.Sheet(here, world, h0, surf, -Moment)) / (2f * Moment), 0f, sheet);
        v.y += (Surf.Roller(here, world, h0, surf, Moment) - Surf.Roller(here, world, h0, surf, -Moment)) / (2f * Moment);
        if (roller != 0f)
        {
            float depth = math.max(surf.level - here.x, 0.3f);
            float speed = math.sqrt(Surf.Gravity * depth);
            float u = math.clamp(0.5f * roller * speed / depth, -0.3f * speed, 0.3f * speed);
            v.xz += shoreward * u;
        }
        return new float4(v, height + roller);
    }

    static float2 Flow(NativeArray<float4> a, NativeArray<float4> b, int count, float2 xz, float scale)
    {
        float2 flow = 0f;
        for (int i = 0; i < count; i++)
        {
            float4 wa = a[i], wb = b[i];
            float height = wa.w * scale;
            flow += wa.xy * (height * wb.z * (math.sin(wa.z * math.dot(wa.xy, xz) - wb.y) + SeaWaves.StokesShare * height * wa.z));
        }
        return flow;
    }

    static NativeArray<float4> a, b, result, none;
    static NativeArray<float4> noWays;
    static NativeArray<float3> at;

    static void Room(int n)
    {
        if (!a.IsCreated)
        {
            a = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
            b = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
            none = new NativeArray<float4>(4, Allocator.Persistent);
            noWays = new NativeArray<float4>(4, Allocator.Persistent);
        }
        if (!at.IsCreated || at.Length < n)
        {
            if (at.IsCreated) { at.Dispose(); result.Dispose(); }
            int room = Mathf.NextPowerOfTwo(Mathf.Max(n, 256));
            at = new NativeArray<float3>(room, Allocator.Persistent);
            result = new NativeArray<float4>(room, Allocator.Persistent);
        }
    }

    public static void Release()
    {
        if (a.IsCreated) { a.Dispose(); b.Dispose(); none.Dispose(); noWays.Dispose(); }
        if (at.IsCreated) { at.Dispose(); result.Dispose(); }
    }

    static SurfBed BedAt(Vector3 place)
    {
        var islands = SeaFaces.Islands;
        var bed = islands.Here ? islands.BedAt(new Vector2(place.x, place.z)) : default;
        if (!bed.present) bed = new SurfBed { cells = none, ways = noWays };
        return bed;
    }

    public static (float height, Vector3 velocity) One(Sea sea, Vector3 place)
    {
        if (CavesHere.Water(place, out float inside, out var carries)) return (inside, carries);
        Room(1);
        var waves = sea.Waves;
        waves.Pack(a, b, new Vector2(place.x, place.z));
        var (ox, oz) = sea.Origin;
        at[0] = new float3((float)(place.x - ox), (float)(place.z - oz), sea.Rough(place));
        var asked = new Job { a = a, b = b, at = at, result = result, count = waves.count, iterations = 4, bed = BedAt(place), surf = waves.SurfNow(sea.level), origin = new float2((float)ox, (float)oz) };
        if (Cost.OnTheMainThread) asked.Run(1);
        else asked.Execute(0);
        float4 r = result[0];
        double world = GameClock.World;
        sea.whirlpools.Around(sea.seed, new Vector2(place.x, place.z));
        sea.currents.Around(sea.seed, new Vector2(place.x, place.z));
        return (sea.level + r.w + sea.whirlpools.Dip(place, world) + SeaHeightSources.HeightAt(place, world), new Vector3(r.x, r.y, r.z) + sea.whirlpools.Flow(place, world) + sea.currents.Flow(place) + SeaHeightSources.FlowAt(place, world));
    }

    public static void Sample(Sea sea, Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (n <= 0) return;
        Room(n);
        if (n <= HereTo) Asked(sea, places, n, a, b, at, result).Run(n);
        else Schedule(sea, places, n, a, b, at, result).Complete();
        Finish(sea, places, n, result, height, velocity);
    }

    public const int HereTo = 32;
    public static JobHandle Schedule(Sea sea, Vector3[] places, int n, NativeArray<float4> a, NativeArray<float4> b, NativeArray<float3> at, NativeArray<float4> result) => Asked(sea, places, n, a, b, at, result).Schedule(n, 32);

    static Job Asked(Sea sea, Vector3[] places, int n, NativeArray<float4> a, NativeArray<float4> b, NativeArray<float3> at, NativeArray<float4> result)
    {
        Room(1);
        var waves = sea.Waves;
        waves.Pack(a, b, new Vector2(places[0].x, places[0].z));
        var (ox, oz) = sea.Origin;
        for (int i = 0; i < n; i++)
            at[i] = new float3((float)(places[i].x - ox), (float)(places[i].z - oz), sea.Rough(places[i]));
        return new Job
        {
            a = a, b = b, at = at, result = result, count = waves.count, iterations = 4,
            bed = BedAt(places[0]), surf = waves.SurfNow(sea.level), origin = new float2((float)ox, (float)oz),
        };
    }

    public static void Finish(Sea sea, Vector3[] places, int n, NativeArray<float4> result, float[] height, Vector3[] velocity)
    {
        float level = sea.level;
        double world = GameClock.World;
        var pools = sea.whirlpools;
        pools.Around(sea.seed, new Vector2(places[0].x, places[0].z));
        var currents = sea.currents;
        currents.Around(sea.seed, new Vector2(places[0].x, places[0].z));
        for (int i = 0; i < n; i++)
        {
            float4 r = result[i];
            height[i] = level + r.w + pools.Dip(places[i], world);
            velocity[i] = new Vector3(r.x, r.y, r.z) + pools.Flow(places[i], world);
        }
        currents.AddFlow(places, n, velocity);
        if (SeaHeightSources.Count > 0)
        {
            using var cost = Cost.Of("SeaHeightSources.Sampled");
            SeaHeightSources.AddTo(places, n, world, height, velocity);
        }
        CavesHere.Over(places, n, height, velocity);
    }
}
