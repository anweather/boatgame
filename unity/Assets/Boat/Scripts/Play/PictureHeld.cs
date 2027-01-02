using System;
using System.Globalization;
using System.Runtime.InteropServices;

// What held a long picture, for the STOP line (StopsSaid): how long the game's own thread worked in it and how long all threads of the program did, how often the collector began, what was read and fetched from the disk or the system's memory, and how much memory the machine has free. A thread that worked as long as the picture took was computing or sweeping; one that did not was kept waiting. Windows alone tells it; elsewhere only the sweeps are said.
public sealed class PictureHeld
{
    public struct Counts
    {
        public double own, all;
        public long sweeps, read, fetched, free;

        public static Counts operator -(Counts to, Counts from) => new() { own = to.own - from.own, all = to.all - from.all, sweeps = to.sweeps - from.sweeps, read = to.read - from.read, fetched = to.fetched - from.fetched, free = to.free };
    }

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
    [StructLayout(LayoutKind.Sequential)]
    struct Io { public ulong readTimes, writeTimes, otherTimes, read, written, other; }

    [StructLayout(LayoutKind.Sequential)]
    struct Memory { public uint size, faults; public UIntPtr mostWorking, working, mostPaged, paged, mostKept, kept, file, mostFile; }

    [StructLayout(LayoutKind.Sequential)]
    struct Machine { public uint size, load; public ulong all, free, allFile, freeFile, allOwn, freeOwn, more; }

    [DllImport("kernel32")] static extern IntPtr GetCurrentThread();
    [DllImport("kernel32")] static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32")] static extern bool GetThreadTimes(IntPtr of, out long made, out long gone, out long system, out long own);
    [DllImport("kernel32")] static extern bool GetProcessTimes(IntPtr of, out long made, out long gone, out long system, out long own);
    [DllImport("kernel32")] static extern bool GetProcessIoCounters(IntPtr of, out Io io);
    [DllImport("kernel32")] static extern bool K32GetProcessMemoryInfo(IntPtr of, out Memory memory, uint size);
    [DllImport("kernel32")] static extern bool GlobalMemoryStatusEx(ref Machine machine);

    static Counts Now()
    {
        const double ms = 1e-4;
        var program = GetCurrentProcess();
        GetThreadTimes(GetCurrentThread(), out _, out _, out long system, out long own);
        GetProcessTimes(program, out _, out _, out long allSystem, out long allOwn);
        GetProcessIoCounters(program, out var io);
        K32GetProcessMemoryInfo(program, out var memory, (uint)Marshal.SizeOf<Memory>());
        var machine = new Machine { size = (uint)Marshal.SizeOf<Machine>() };
        GlobalMemoryStatusEx(ref machine);
        return new Counts { own = (system + own) * ms, all = (allSystem + allOwn) * ms, sweeps = GC.CollectionCount(0), read = (long)io.read, fetched = memory.faults, free = (long)machine.free };
    }
#else
    static Counts Now() => new() { sweeps = GC.CollectionCount(0), own = double.NaN };
#endif

    Counts was = Now();

    public Counts Picture()
    {
        var now = Now();
        var of = now - was;
        was = now;
        return of;
    }

    public static string Said(Counts c) => double.IsNaN(c.own)
        ? string.Format(CultureInfo.InvariantCulture, "; the collector began {0} times", c.sweeps)
        : string.Format(CultureInfo.InvariantCulture, "; the game's own thread worked {0:0} ms of it, all threads {1:0}, the collector began {2} times, {3:0.0} MB read, {4} pages fetched, {5:0.0} GB of memory free", c.own, c.all, c.sweeps, c.read / 1048576.0, c.fetched, c.free / 1073741824.0);
}
