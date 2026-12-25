using System.Collections.Generic;
using UnityEngine;

// A person's day (K31): what they do from midnight to midnight of one game day as parts end to end, each a stay at one place (asleep, at home, at work, at the market, at the well, at the great building, out at dusk, keeping watch, sheltering, holding still at the giant's hour) or a walk by the town's streets between two, each with the reason they would give; where they are at any hour is read from it, never stepped. The sky they see that day (the weather's sign each hour, and their city's creature's sign) is what changes it.
public enum Doing
{
    Asleep,
    Home,
    Walk,
    Work,
    Market,
    Well,
    Great,
    Gather,
    Rest,
    Watch,
    Shelter,
    Play,
    Errand,
    Hold,
    Visit,
    Linger,
}

public sealed class DaySky
{
    public readonly TalkSign[] signs = new TalkSign[24];
    public readonly bool[] creature = new bool[24];

    public static DaySky Fair()
    {
        var s = new DaySky();
        for (int h = 0; h < 24; h++) s.signs[h] = TalkSign.Fair;
        return s;
    }

    public TalkSign At(float hour) => signs[Mathf.Clamp((int)Mathf.Floor(hour), 0, 23)];

    public bool CreatureAt(float hour) => creature[Mathf.Clamp((int)Mathf.Floor(hour), 0, 23)];

    public static bool Danger(TalkSign s) => s == TalkSign.Storm || s == TalkSign.WindRising;

    public float FirstDanger()
    {
        for (int h = 0; h < 24; h++)
            if (Danger(signs[h])) return h;
        return float.PositiveInfinity;
    }

    public string Key
    {
        get
        {
            var c = new char[48];
            for (int h = 0; h < 24; h++)
            {
                c[h] = (char)('a' + (int)signs[h]);
                c[24 + h] = creature[h] ? '1' : '0';
            }
            return new string(c);
        }
    }
}

public sealed class DayPart
{
    public float from, to;
    public Doing doing, toward;
    public string why, good, name;
    public Vector2 at, end;
    public TalkSpot spot;
    public List<Vector2> path;
    public float[] along;
    public bool reacts, outside;

    public float Hours => to - from;

    public bool Walking => doing == Doing.Walk;

    public float Metres => along != null && along.Length > 0 ? along[along.Length - 1] : 0f;

    public Vector2 At(float hour)
    {
        if (!Walking || path == null || path.Count < 2) return at;
        float begun = WalkedTime.Clock(from), t = to > from ? Mathf.Clamp01((WalkedTime.Clock(hour) - begun) / (WalkedTime.Clock(to) - begun)) : 1f;
        float m = t * Metres;
        int lo = 0, hi = along.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (along[mid] <= m) lo = mid;
            else hi = mid;
        }
        float seg = along[hi] - along[lo];
        return seg <= 1e-6f ? path[lo] : Vector2.Lerp(path[lo], path[hi], (m - along[lo]) / seg);
    }
}

public sealed class PersonDay
{
    public Person who;
    public int day, thrift;
    public readonly List<DayPart> parts = new();
    public readonly List<Need> needs = new();

    public DayPart PartAt(float hour)
    {
        if (parts.Count == 0) return null;
        hour = Mathf.Clamp(hour, 0f, 24f);
        int lo = 0, hi = parts.Count - 1;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (parts[mid].from <= hour) lo = mid;
            else hi = mid - 1;
        }
        return parts[lo];
    }

    public Vector2 At(float hour) => PartAt(hour)?.At(hour) ?? Vector2.zero;

    public Doing DoingAt(float hour) => PartAt(hour)?.doing ?? Doing.Home;

    public float Hours(Doing d)
    {
        float h = 0f;
        foreach (var p in parts)
            if (p.doing == d) h += p.Hours;
        return h;
    }

    public float WalkHours => Hours(Doing.Walk);

    public float WalkMetres
    {
        get
        {
            float m = 0f;
            foreach (var p in parts)
                if (p.Walking) m += p.Metres;
            return m;
        }
    }
}
