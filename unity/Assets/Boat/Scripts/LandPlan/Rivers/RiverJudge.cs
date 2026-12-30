// What a river's land may not do (#1756), judged before it is laid: heap a bank over lower ground, let a bank stand under its own water, or cut deep into a ridge. A course with such a place begins below it, where enough is left to be a river, and else is none. Plain sums, the same on every machine.
using UnityEngine;

public static class RiverJudge
{
    public const float HeapedMost = 2.6f, CutMost = 13f, LeaksMost = 0.012f, SideEvery = 4f, BankLooks = 7f;
    public const int Every = 6, Sides = 4, Ends = 8, ByAFall = 14;

    public static bool Heaped(RiverLand land, in RiverStep s, out bool cut)
    {
        cut = false;
        for (int n = -Sides; n <= Sides; n++)
        {
            var p = s.at + new Vector2(-s.way.y, s.way.x) * (n * SideEvery);
            float by = land.At(p).ground - land.before(p);
            if (by > HeapedMost) return true;
            cut |= by < -CutMost;
        }
        return false;
    }

    public static int Leaking(RiverLand land, RiverCourse course, int k)
    {
        var s = course.steps[k];
        if (k < Ends || k >= course.steps.Length - Ends || s.sand > 0.2f || s.level < 0.4f || course.falls.Exists(f => Mathf.Abs(k - f.lip) < ByAFall)) return 0;
        int leaks = 0;
        for (int side = -1; side <= 1; side += 2)
        {
            float most = float.MinValue;
            for (float off = 0.4f; off < BankLooks; off += 0.6f) most = Mathf.Max(most, land.At(s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + off))).ground - s.level);
            if (most <= 0f) leaks++;
        }
        return leaks;
    }

    public static int Sound(RiverLand land, RiverCourse course)
    {
        int from = 0, last = course.steps.Length - 1, may = (int)(LeaksMost * 2f * course.steps.Length / Every), leaks = 0;
        for (int k = last - last % Every; k >= 0; k -= Every)
        {
            leaks += Leaking(land, course, k);
            if (Heaped(land, course.steps[k], out bool cut) || cut || leaks > may) return k + Every;
        }
        return from;
    }
}
