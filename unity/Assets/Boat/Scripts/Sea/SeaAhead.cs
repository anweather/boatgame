using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// One hull's sea asked ahead (T85): its corners' heights and its gunwale's breaking scheduled on the worker threads with every other hull's, waited on once a physics step, and handed out when the hull asks for the same places on the same sea; any other ask goes to the sea as before.
public sealed class SeaAhead : ISeaSurface, IBreakingSea, System.IDisposable
{
    Sea sea;
    NativeArray<float4> a, b, result, waves;
    NativeArray<float3> at;
    NativeArray<float> phases, broke;
    NativeArray<float2> edgeAt;
    Vector3[] places = new Vector3[0], edges = new Vector3[0];
    int count, edgeCount;
    bool sampled, breaking;
    double now, originX, originZ;
    float level;

    public JobHandle Ask(Sea sea, Vector3[] corners, int n, Vector3[] gunwale, int gunwaleCount)
    {
        this.sea = sea;
        sampled = breaking = false;
        if (n <= 0) return default;
        Room(n, gunwaleCount);
        System.Array.Copy(corners, places, n);
        count = n;
        now = GameClock.Now;
        (originX, originZ) = sea.Origin;
        level = sea.level;
        var handle = SeaSampler.Schedule(sea, places, n, a, b, at, result);
        sampled = true;
        if (gunwaleCount > 0 && sea.Breaks)
        {
            System.Array.Copy(gunwale, edges, gunwaleCount);
            edgeCount = gunwaleCount;
            handle = JobHandle.CombineDependencies(handle, sea.BreakingAhead(edges, gunwaleCount, waves, phases, edgeAt, broke));
            breaking = true;
        }
        return handle;
    }

    void Room(int n, int gunwaleCount)
    {
        if (!a.IsCreated)
        {
            a = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
            b = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
            waves = new NativeArray<float4>(SeaWaves.MaxDrawn, Allocator.Persistent);
            phases = new NativeArray<float>(SeaWaves.MaxDrawn, Allocator.Persistent);
        }
        if (!at.IsCreated || at.Length < n)
        {
            if (at.IsCreated) { at.Dispose(); result.Dispose(); }
            at = new NativeArray<float3>(n, Allocator.Persistent);
            result = new NativeArray<float4>(n, Allocator.Persistent);
            places = new Vector3[n];
        }
        if (gunwaleCount > 0 && (!edgeAt.IsCreated || edgeAt.Length < gunwaleCount))
        {
            if (edgeAt.IsCreated) { edgeAt.Dispose(); broke.Dispose(); }
            edgeAt = new NativeArray<float2>(gunwaleCount, Allocator.Persistent);
            broke = new NativeArray<float>(gunwaleCount, Allocator.Persistent);
            edges = new Vector3[gunwaleCount];
        }
    }

    bool Still(Sea asked)
    {
        if (asked != sea || asked == null || GameClock.Now != now || asked.level != level) return false;
        var (x, z) = asked.Origin;
        return x == originX && z == originZ;
    }

    static bool Same(Vector3[] asked, int n, Vector3[] kept, int keptCount)
    {
        if (n != keptCount) return false;
        for (int i = 0; i < n; i++)
            if (asked[i].x != kept[i].x || asked[i].y != kept[i].y || asked[i].z != kept[i].z) return false;
        return true;
    }

    public int Answered { get; private set; }
    public int Missed { get; private set; }

    public void SampleMany(Vector3[] asked, int n, float[] height, Vector3[] velocity)
    {
        if (sampled && Still(sea) && Same(asked, n, places, count))
        {
            sampled = false;
            Answered++;
            SeaSampler.Finish(sea, asked, n, result, height, velocity);
            return;
        }
        sampled = false;
        Missed++;
        Sea.Instance.SampleMany(asked, n, height, velocity);
    }

    public void BreakingMany(Vector3[] asked, int n, float[] into)
    {
        if (breaking && Still(sea) && Same(asked, n, edges, edgeCount))
        {
            breaking = false;
            for (int i = 0; i < n; i++) into[i] = broke[i];
            if (!SeaHeightSources.CanBreak) return;
            double world = GameClock.World;
            for (int i = 0; i < n; i++) into[i] = Mathf.Max(into[i], SeaHeightSources.BreakingAt(asked[i], world));
            return;
        }
        breaking = false;
        Sea.Instance.BreakingMany(asked, n, into);
    }

    public bool Breaks => Sea.Instance.Breaks;
    public float Reach => ((IBreakingSea)Sea.Instance).Reach;
    public float Inflow => ((IBreakingSea)Sea.Instance).Inflow;
    public float Surge => ((IBreakingSea)Sea.Instance).Surge;
    public float Square => ((IBreakingSea)Sea.Instance).Square;
    public float BreakingAt(Vector3 place) => Sea.Instance.BreakingAt(place);
    public Vector3 CrestVelocity => Sea.Instance.CrestVelocity;

    public void Dispose()
    {
        if (a.IsCreated) { a.Dispose(); b.Dispose(); waves.Dispose(); phases.Dispose(); }
        if (at.IsCreated) { at.Dispose(); result.Dispose(); }
        if (edgeAt.IsCreated) { edgeAt.Dispose(); broke.Dispose(); }
        sampled = breaking = false;
    }
}
