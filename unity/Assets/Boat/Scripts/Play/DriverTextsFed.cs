using System;
using System.Globalization;
using System.IO;
using System.Threading;
using UnityEngine;

// The shaders' texts given to the Mac's driver before Unity asks for them (WarmAhead): on threads of its own from before the first scene, as many as the machine has while nothing is played and Gently few after. The driver keeps what it compiled by the text, so Unity's own asking, one at a time and with the frame held, is then answered at once. A text no longer in the build is compiled for nothing and hurts nobody. unity/docs/first-met.md.
public sealed class DriverTextsFed
{
    const int GentleThreads = 2, WaitsAtTheEnd = 3;

    public static readonly DriverTextsFed Now = new();

    DriverTexts all;
    IntPtr device, settings;
    int next, working, refused, most;
    int[] left;
    long began;
    volatile bool gentle, stopped;

    DriverTextsFed() { }

    public bool Feeding => all != null;

    public bool Ready(string chapter)
    {
        if (all == null) return true;
        int at = all.chapters.IndexOf(chapter);
        for (int i = 0; i <= at; i++)
            if (Volatile.Read(ref left[i]) > 0) return false;
        return true;
    }

    public void Begin(string folder)
    {
        string file = Path.Combine(folder, DriverTexts.FileName);
        if (!MetalCalls.Here || !File.Exists(file)) return;
        began = GameClock.Ticks;
        try { all = DriverTexts.Load(file); }
        catch (Exception e) when (e is IOException or InvalidDataException or ArgumentException)
        {
            Debug.Log("WARM AHEAD the driver's texts are not read: " + e.Message);
            return;
        }
        left = all.LeftByChapter();
        device = MetalCalls.Device();
        MetalCalls.ManyAtOnce(device);
        settings = MetalCalls.Settings(all);
        most = Math.Max(1, SystemInfo.processorCount);
        working = most;
        Application.quitting += Stop;
        for (int i = 0; i < most; i++)
        {
            int mine = i;
            new Thread(() => Work(mine)) { IsBackground = true, Name = "The driver's texts" }.Start();
        }
    }

    public void Gently() => gentle = true;

    void Work(int mine)
    {
        MetalCalls.OwnThread.Value = true;
        while (!stopped && (!gentle || mine < GentleThreads))
        {
            int i = Interlocked.Increment(ref next) - 1;
            if (i >= all.texts.Count) break;
            using (MetalCalls.Pool()) Give(all.texts[i]);
            Interlocked.Decrement(ref left[all.texts[i].chapter]);
        }
        if (Interlocked.Decrement(ref working) == 0 && !stopped) Debug.Log(string.Format(CultureInfo.InvariantCulture, "WARM AHEAD the driver's texts: {0} compiled by {1} threads in {2:0.0} s, {3} refused", all.texts.Count, most, (GameClock.Ticks - began) / (double)GameClock.TicksASecond, refused));
    }

    void Give(DriverText t)
    {
        var library = MetalCalls.Compiled(device, t.text, settings);
        bool whole = library != IntPtr.Zero;
        for (int k = 0; whole && k < t.functions.Count; k++) whole = MetalCalls.Function(library, t.functions[k]);
        if (library != IntPtr.Zero) MetalCalls.Release(library);
        if (!whole) Interlocked.Increment(ref refused);
        t.text = null;
    }

    void Stop()
    {
        stopped = true;
        long until = GameClock.Ticks + WaitsAtTheEnd * GameClock.TicksASecond;
        while (Volatile.Read(ref working) > 0 && GameClock.Ticks < until) Thread.Sleep(5);
    }
}
