using System;
using System.Globalization;

// The hour's shifts the sky has had (brief 638): when a crew has slept, or the hour was moved by hand, the sky from then on has the afternoon storms, the showers, the fogs and the calms of its new hours, and what was before had those of the old ones. Whoever asks for a moment that is past, as the sea does for its memory of the wind, asks At and gets the shift the sky had then. The world's clock says when each move was, the host's own number goes to every friend and into the save, so all machines and a loaded world have the same sea to the bit. Only the last few moves are kept, and none older than the sea remembers. Numbers alone and no references, so the network can send it as it lies.
public struct HoursHad : IEquatable<HoursHad>
{
    public const int Most = 4;
    public const double Remembered = 600.0, Ahead = 10.0;

    double when0, when1, when2, when3;
    float was0, was1, was2, was3;
    int count;

    public int Count => count;

    public double When(int k) => k switch { 0 => when0, 1 => when1, 2 => when2, _ => when3 };

    public float Was(int k) => k switch { 0 => was0, 1 => was1, 2 => was2, _ => was3 };

    void Put(int k, double when, float was)
    {
        switch (k)
        {
            case 0: (when0, was0) = (when, was); break;
            case 1: (when1, was1) = (when, was); break;
            case 2: (when2, was2) = (when, was); break;
            default: (when3, was3) = (when, was); break;
        }
    }

    public float At(double world, float now)
    {
        for (int k = 0; k < count; k++)
            if (world < When(k)) return Was(k);
        return now;
    }

    public HoursHad Moved(double world, float was)
    {
        var kept = default(HoursHad);
        int from = 0, to = 0;
        while (from < count && When(from) < world - Remembered) from++;
        while (to < count && When(to) < world) to++;
        for (int k = Math.Max(from, to - (Most - 1)); k < to; k++) kept.Put(kept.count++, When(k), Was(k));
        kept.Put(kept.count++, world, to < count ? Was(to) : was);
        return kept;
    }

    public HoursHad Before(double world)
    {
        var kept = default(HoursHad);
        for (int k = 0; k < count && When(k) <= world + Ahead; k++) kept.Put(kept.count++, When(k), Was(k));
        return kept;
    }

    public string Text
    {
        get
        {
            string text = "";
            for (int k = 0; k < count; k++) text += (k > 0 ? "," : "") + When(k).ToString("R", CultureInfo.InvariantCulture) + ":" + Was(k).ToString("R", CultureInfo.InvariantCulture);
            return text;
        }
    }

    public static HoursHad Read(string text)
    {
        var read = default(HoursHad);
        foreach (string one in (text ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = one.Split(':');
            if (read.count == Most || parts.Length != 2 || !Number(parts[0], out double when) || !Number(parts[1], out double was) || read.count > 0 && when <= read.When(read.count - 1)) return default;
            read.Put(read.count++, when, (float)was);
        }
        return read;
    }

    static bool Number(string text, out double number) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number) && !double.IsNaN(number) && !double.IsInfinity(number);

    public bool Equals(HoursHad o)
    {
        if (count != o.count) return false;
        for (int k = 0; k < count; k++)
            if (When(k) != o.When(k) || Was(k) != o.Was(k)) return false;
        return true;
    }

    public override bool Equals(object o) => o is HoursHad other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(count, when0, was0, when1, was1);
}
