using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

// A stretch of frames measured (FrameMeter, BenchRun): how long each took by the clock and by Unity's timing of the main thread, the render thread and the graphics card, the garbage it made by three counts, and its long frames (FrameHitches).
public sealed class FrameTally
{
    public struct Times { public double frame, main, mainP95, mainWorst, render, gpu, worst, p99, overLongShare, garbageThread, garbageProfiler, garbageHeap, seconds; public int frames, collections; }

    struct Garbage
    {
        public long profiler, threadFrom, heapGrew, heapWas;
        public int heapFrames, collectionsFrom, collectionsWas;
    }

    readonly List<float> mains = new(4096);
    readonly FrameHitches hitches = new();
    readonly RenderCounts counts;
    List<float> frames;
    double sumMain, sumRender, sumGpu;
    int timed, overLong;
    float began;
    ProfilerRecorder allocated;
    Garbage garbage;
    bool begunThisFrame;

    public FrameTally(RenderCounts counts) => this.counts = counts;

    public bool Running => frames != null;

    public string Hitches => hitches.Said();

    public void Begin()
    {
        frames = new List<float>(4096);
        sumMain = sumRender = sumGpu = 0.0;
        timed = overLong = 0;
        mains.Clear();
        if (!allocated.Valid) allocated = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        garbage = new Garbage { heapWas = System.GC.GetTotalMemory(false), threadFrom = System.GC.GetAllocatedBytesForCurrentThread(), collectionsFrom = System.GC.CollectionCount(0) };
        begunThisFrame = true;
        counts.Begin();
        FramePhases.Now.Install();
        hitches.Begin();
        began = GameClock.RealSeconds;
        garbage.collectionsWas = System.GC.CollectionCount(0);
        Cost.DearestSinceLastLook(0, double.MaxValue, false);
    }

    public void Frame(float ms, int collections, bool got, in FrameTiming timing)
    {
        frames.Add(ms);
        counts.Frame();
        CountGarbage(collections);
        bool isLong = ms > FrameMeter.LongFrameMs;
        string dearest = Cost.DearestSinceLastLook(4, 1.0, isLong);
        if (isLong)
        {
            overLong++;
            hitches.Add(GameClock.RealSeconds - began, ms, collections > garbage.collectionsWas, dearest, got, timing);
        }
        hitches.Match();
        garbage.collectionsWas = collections;
        if (!got) return;
        mains.Add((float)timing.cpuMainThreadFrameTime);
        sumMain += timing.cpuMainThreadFrameTime;
        sumRender += timing.cpuRenderThreadFrameTime;
        sumGpu += timing.gpuFrameTime;
        timed++;
    }

    void CountGarbage(int collections)
    {
        if (allocated.Valid && !begunThisFrame) garbage.profiler += allocated.LastValue;
        begunThisFrame = false;
        long heap = System.GC.GetTotalMemory(false);
        if (collections == garbage.collectionsWas)
        {
            garbage.heapGrew += System.Math.Max(0L, heap - garbage.heapWas);
            garbage.heapFrames++;
        }
        garbage.heapWas = heap;
    }

    public Times Stop()
    {
        var t = new Times();
        var m = frames;
        frames = null;
        if (m == null || m.Count == 0) return t;
        double sum = 0.0;
        foreach (float ms in m) sum += ms;
        m.Sort();
        t.frames = m.Count;
        t.frame = sum / m.Count;
        t.worst = m[^1];
        t.overLongShare = 100.0 * overLong / m.Count;
        t.p99 = m[Mathf.Min(m.Count - 1, (int)(m.Count * 0.99f))];
        if (mains.Count > 0) { mains.Sort(); t.mainP95 = mains[Mathf.Min(mains.Count - 1, (int)(mains.Count * 0.95f))]; t.mainWorst = mains[^1]; }
        if (timed > 0) { t.main = sumMain / timed; t.render = sumRender / timed; t.gpu = sumGpu / timed; }
        t.garbageThread = (System.GC.GetAllocatedBytesForCurrentThread() - garbage.threadFrom) / (double)m.Count;
        t.garbageProfiler = allocated.Valid ? garbage.profiler / (double)m.Count : -1.0;
        t.collections = System.GC.CollectionCount(0) - garbage.collectionsFrom;
        t.garbageHeap = garbage.heapFrames > 0 ? garbage.heapGrew / (double)garbage.heapFrames : 0.0;
        t.seconds = GameClock.RealSeconds - began;
        return t;
    }
}
