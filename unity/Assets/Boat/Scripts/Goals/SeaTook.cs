using System;
using System.Collections.Generic;

// What the sea has taken and the people under it know of (D67): a flat hand on the bell's rim asks, and one of them points. To the crew's own sunk ship first, else to the nearest wreck they have not shown yet; the same one again until somebody has been there. One lamp stands over it by night. The strongbox of the crew's own ship they bring themselves: it hangs on the bell's rope the next morning, tied with a bow. Nothing goes on the chart and nothing is drawn by chance.
public sealed class ShownWreck
{
    public long key;
    public float x, z;
    public bool own, reached;
    public double day;
}

public struct LostThere
{
    public long key;
    public float x, z;
    public bool own;
    public double day;
}

public static class SeaTook
{
    public const float Reached = 40f, LampSeenTo = 2500f, KnowsTo = 30000f;
    public const double BringsAfterDays = 1.0;

    static float Off(float ax, float az, float bx, float bz) => (float)Math.Sqrt((double)(ax - bx) * (ax - bx) + (double)(az - bz) * (az - bz));

    public static bool Knows(CityBook book) => book.Enough(FarTown.Deep, Brought.Flame);

    public static ShownWreck Asked(CityBook book, IReadOnlyList<LostThere> lost, float x, float z, double day)
    {
        if (!Knows(book)) return null;
        if (book.shown is { reached: false } still && Holds(lost, still.key)) return still;
        LostThere? best = null;
        foreach (var l in lost)
        {
            float off = Off(l.x, l.z, x, z);
            if (!l.own && off > KnowsTo || book.Of(FarTown.Deep).deeds.Contains(Seen(l.key))) continue;
            if (best is not { } b || Before(l, off, b, Off(b.x, b.z, x, z))) best = l;
        }
        if (best is not { } to) return null;
        var shown = new ShownWreck { key = to.key, x = to.x, z = to.z, own = to.own, day = day };
        book.Points(shown);
        return shown;
    }

    static bool Holds(IReadOnlyList<LostThere> lost, long key)
    {
        foreach (var l in lost)
            if (l.key == key) return true;
        return false;
    }

    static bool Before(LostThere a, float offA, LostThere b, float offB)
    {
        if (a.own != b.own) return a.own;
        if (a.own && a.day != b.day) return a.day > b.day;
        return offA != offB ? offA < offB : a.key < b.key;
    }

    static string Seen(long key) => "wreck" + key.ToString(System.Globalization.CultureInfo.InvariantCulture);

    public static bool Comes(CityBook book, float x, float z)
    {
        if (book.shown is not { reached: false } s || Off(s.x, s.z, x, z) > Reached) return false;
        s.reached = true;
        book.Did(FarTown.Deep, Seen(s.key));
        return true;
    }

    public static bool LampOver(CityBook book, float x, float z, bool night, float seaLevel) => night && seaLevel < 3f && book.shown is { reached: false } s && Off(s.x, s.z, x, z) <= LampSeenTo;

    public static float Bearing(ShownWreck s, float x, float z) => (float)((Math.Atan2(s.x - x, s.z - z) * 180.0 / Math.PI + 360.0) % 360.0);

    static string Down(int box) => "lost" + box.ToString(System.Globalization.CultureInfo.InvariantCulture) + "on";

    public static void WentDown(CityBook book, int box, double day) => book.Did(FarTown.Deep, Down(box) + ((int)Math.Ceiling(day)).ToString(System.Globalization.CultureInfo.InvariantCulture));

    public static double DayOf(CityBook book, int box)
    {
        foreach (string deed in book.Of(FarTown.Deep).deeds)
            if (deed.StartsWith(Down(box), StringComparison.Ordinal) && int.TryParse(deed.Substring(Down(box).Length), out int day)) return day;
        return 0.0;
    }

    public static bool Brings(CityBook book, LostThere chest, double day, float hour) => Knows(book) && chest.own && day - chest.day >= BringsAfterDays && hour >= 5f && hour < 9f;
}
