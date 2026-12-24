// One question timed as the game asks it: warmed, then the middle of nine rounds in microseconds a call, with the bytes it makes a call; and what that comes to a frame.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public sealed class Timed
{
    public const double RoundMs = 25.0;
    public static float Kept;

    readonly List<(string what, double micros, double bytes, double times)> rows = new();

    const string Asked = "asked";
    double spent;

    double Ms(Action<int> ask, int times, ref int turn)
    {
        using (Cost.Of(Asked))
            for (int i = 0; i < times; i++) ask(turn++);
        double all = Cost.SpentSince(Array.Empty<long>(), name => name == Asked), now = all - spent;
        spent = all;
        return now;
    }

    public (double micros, double bytes) Row(string what, double timesAFrame, Action<int> ask)
    {
        int turn = 0, times = 1;
        while (Ms(ask, times, ref turn) < RoundMs) times *= 2;
        for (int i = 0; i < 4; i++) Ms(ask, times, ref turn);
        var rounds = new double[9];
        for (int i = 0; i < rounds.Length; i++) rounds[i] = Ms(ask, times, ref turn);
        Array.Sort(rounds);
        long made = GC.GetAllocatedBytesForCurrentThread();
        Ms(ask, times, ref turn);
        double bytes = (GC.GetAllocatedBytesForCurrentThread() - made) / (double)times, micros = rounds[4] * 1000.0 / times;
        rows.Add((what, micros, bytes, timesAFrame));
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-62} {1,10:0.000} us {2,9:0} B {3,7:0.#} a frame", what, micros, bytes, timesAFrame));
        return (micros, bytes);
    }

    public void Dearest()
    {
        Console.WriteLine("\ndearest first, a frame:");
        foreach (var r in rows.OrderByDescending(r => r.micros * r.times)) Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,10:0.0} us {1,10:0} B  {2}", r.micros * r.times, r.bytes * r.times, r.what));
    }
}
