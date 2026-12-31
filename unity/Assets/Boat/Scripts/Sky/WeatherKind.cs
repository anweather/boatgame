using System.Collections.Generic;
using UnityEngine;

// A kind of weather (W01, GLOSSARY): its settings declared once (read from pace.json and the command line, on the debug panel, sent by the host and kept in a save, all from the declarations), how much of it is at a place at a moment, when it next comes and goes, and its warning signs in order with their lead times; and the list of every kind, found in the game's own code. A pure function of the seed, the clock, the place and the settings (D2), the same in the .NET build (core/).
public abstract class WeatherKind
{
    public delegate void SignLevels(double world, float[] into);

    public abstract string Name { get; }

    public abstract int Order { get; }

    public abstract WeatherSetting[] Settings { get; }

    public virtual float Over => 0.5f;

    public virtual WeatherSign[] Signs => System.Array.Empty<WeatherSign>();

    public virtual float Lead(PaceSettings pace) => 0f;

    public virtual bool Given(PaceSettings pace)
    {
        foreach (var s in Settings)
            if (pace[s] != 0f) return true;
        return false;
    }

    public virtual string Say(PaceSettings pace) => null;

    public abstract float Here(int seed, Vector2 place, double world, PaceSettings pace, float hourShift, WeatherCells.Systems s);

    public virtual SignLevels ReadSigns(int seed, Vector2 place, double arrives, PaceSettings pace, WeatherCells.Systems s) => null;
}

public sealed class WeatherSetting
{
    public readonly string name, what, shown;
    public readonly float byDefault, least, most, step, bare;
    public readonly float[] steps;
    public readonly bool hour;
    internal int slot = -1;

    public WeatherSetting(string name, float byDefault, float least, float most, string what, string shown = null, float step = 0f, float[] steps = null, float bare = float.NaN)
    {
        this.name = name;
        this.byDefault = byDefault;
        this.least = least;
        this.most = most;
        this.what = what;
        this.shown = shown;
        this.step = step;
        this.steps = steps;
        this.bare = bare;
    }

    WeatherSetting(string name, float byDefault, string what) : this(name, byDefault, 0f, 24f, what) => hour = true;

    public static WeatherSetting Hour(string name, float byDefault, string what) => new(name, byDefault, what);

    public int Slot
    {
        get
        {
            if (slot < 0) WeatherKinds.Arranged();
            return slot >= 0 ? slot : throw new System.InvalidOperationException("the setting " + name + " belongs to no kind of weather in the list");
        }
    }

    public string Flag => Dashed(name);

    public float Fit(float v) => hour ? Mathf.Repeat(v, 24f) : Mathf.Clamp(v, least, most);

    public float Down(float v) => steps != null ? Along(v, -1) : Mathf.Max(least, v - step);

    public float Up(float v) => steps != null ? Along(v, 1) : Mathf.Min(most, v + step);

    float Along(float now, int by)
    {
        int i = 0;
        for (int k = 0; k < steps.Length; k++) if (Mathf.Abs(steps[k] - now) < Mathf.Abs(steps[i] - now)) i = k;
        if (steps[i] == now || (by > 0) == (steps[i] < now)) i += by;
        return steps[Mathf.Clamp(i, 0, steps.Length - 1)];
    }

    public static string Dashed(string name)
    {
        var r = new System.Text.StringBuilder();
        foreach (char c in name)
        {
            if (char.IsUpper(c)) r.Append('-').Append(char.ToLowerInvariant(c));
            else r.Append(c);
        }
        return "-" + r;
    }
}

public readonly struct WeatherSign
{
    public readonly string name;
    public readonly float lead, at;
    public readonly bool needed, ordered;

    public WeatherSign(string name, float lead, float at, bool needed, bool ordered)
    {
        this.name = name;
        this.lead = lead;
        this.at = at;
        this.needed = needed;
        this.ordered = ordered;
    }
}

public static class WeatherKinds
{
    static readonly object Gate = new();
    static WeatherKind[] all;
    static WeatherSetting[] settings;

    public static IReadOnlyList<WeatherKind> All => Arranged().kinds;

    public static IReadOnlyList<WeatherSetting> Settings => Arranged().settings;

    internal static (WeatherKind[] kinds, WeatherSetting[] settings) Arranged()
    {
        var kinds = all;
        if (kinds != null) return (kinds, settings);
        lock (Gate)
        {
            if (all == null) Arrange(Found());
            return (all, settings);
        }
    }

    static List<WeatherKind> Found()
    {
        var found = new List<WeatherKind>();
        System.Type[] types;
        try { types = typeof(WeatherKind).Assembly.GetTypes(); }
        catch (System.Reflection.ReflectionTypeLoadException e) { types = e.Types; }
        foreach (var t in types)
            if (t != null && !t.IsAbstract && typeof(WeatherKind).IsAssignableFrom(t) && t.GetConstructor(System.Type.EmptyTypes) != null)
                found.Add((WeatherKind)System.Activator.CreateInstance(t));
        return found;
    }

    static void Arrange(List<WeatherKind> kinds)
    {
        kinds.Sort((a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order) : string.CompareOrdinal(a.Name, b.Name));
        var list = new List<WeatherSetting>();
        var names = new HashSet<string> { "dayMinutes", "startHour", "weatherPace", "weatherStart" };
        var kindNames = new HashSet<string>();
        foreach (var k in kinds)
        {
            if (!kindNames.Add(k.Name)) throw new System.InvalidOperationException("two kinds of weather called " + k.Name);
            foreach (var s in k.Settings)
            {
                if (!names.Add(s.name)) throw new System.InvalidOperationException("two settings called " + s.name);
                list.Add(s);
            }
        }
        if (list.Count > WeatherDials.Count) throw new System.InvalidOperationException("more settings than the pace holds: " + list.Count);
        for (int i = 0; i < list.Count; i++) list[i].slot = i;
        settings = list.ToArray();
        all = kinds.ToArray();
    }

    public static void Add(WeatherKind kind)
    {
        lock (Gate)
        {
            var kinds = new List<WeatherKind>(Arranged().kinds);
            if (kinds.Exists(k => k.GetType() == kind.GetType())) return;
            kinds.Add(kind);
            Arrange(kinds);
        }
    }

    public static void Remove(WeatherKind kind)
    {
        lock (Gate)
        {
            var kinds = new List<WeatherKind>(Arranged().kinds);
            if (kinds.RemoveAll(k => k.GetType() == kind.GetType()) == 0) return;
            foreach (var s in kind.Settings) s.slot = -1;
            Arrange(kinds);
        }
    }

    public static WeatherKind Named(string name)
    {
        foreach (var k in All)
            if (k.Name == name) return k;
        return null;
    }

    public static WeatherSetting ByFlag(string flag)
    {
        foreach (var s in Settings)
            if (s.Flag == flag) return s;
        return null;
    }

    public static WeatherSetting ByName(string name)
    {
        foreach (var s in Settings)
            if (s.name == name) return s;
        return null;
    }

    public struct Spell
    {
        public double comes, goes;
        public float most;
    }

    public static List<Spell> Spells(WeatherKind kind, int seed, Vector2 place, double fromWorld, double seconds, PaceSettings pace, float hourShift = 0f, double step = 5.0)
    {
        using var exact = PlansAway.AtOnce();
        var s = new WeatherCells.Systems();
        var found = new List<Spell>();
        float over = kind.Over;
        double before = fromWorld;
        float was = kind.Here(seed, place, fromWorld, pace, hourShift, s);
        bool on = was >= over;
        var spell = new Spell { comes = on ? fromWorld : double.NaN, goes = double.NaN, most = was };
        for (double t = fromWorld + step; t <= fromWorld + seconds; t += step)
        {
            float now = kind.Here(seed, place, t, pace, hourShift, s);
            if (!on && now >= over)
            {
                spell = new Spell { comes = Edge(kind, seed, place, before, t, pace, hourShift, s), goes = double.NaN, most = now };
                on = true;
            }
            else if (on && now < over)
            {
                spell.goes = Edge(kind, seed, place, before, t, pace, hourShift, s);
                found.Add(spell);
                on = false;
            }
            else if (on) spell.most = Mathf.Max(spell.most, now);
            before = t;
        }
        if (on) found.Add(spell);
        return found;
    }

    static double Edge(WeatherKind kind, int seed, Vector2 place, double lo, double hi, PaceSettings pace, float hourShift, WeatherCells.Systems s)
    {
        float over = kind.Over;
        bool onAtLo = kind.Here(seed, place, lo, pace, hourShift, s) >= over;
        for (int k = 0; k < 24; k++)
        {
            double mid = 0.5 * (lo + hi);
            if (kind.Here(seed, place, mid, pace, hourShift, s) >= over == onAtLo) lo = mid;
            else hi = mid;
        }
        return hi;
    }

    public static double Next(WeatherKind kind, int seed, Vector2 place, double fromWorld, float calmBefore, PaceSettings pace, double lookSeconds, double step = 5.0, float hourShift = 0f)
    {
        using var exact = PlansAway.AtOnce();
        var s = new WeatherCells.Systems();
        float over = kind.Over;
        double calmSince = fromWorld, before = fromWorld;
        float was = kind.Here(seed, place, fromWorld, pace, hourShift, s);
        if (was >= over) calmSince = double.NaN;
        for (double t = fromWorld + step; t <= fromWorld + lookSeconds; t += step)
        {
            float now = kind.Here(seed, place, t, pace, hourShift, s);
            if (now >= over && was < over)
            {
                double lo = before, hi = t;
                for (int k = 0; k < 24; k++)
                {
                    double mid = 0.5 * (lo + hi);
                    if (kind.Here(seed, place, mid, pace, hourShift, s) >= over) hi = mid;
                    else lo = mid;
                }
                if (!double.IsNaN(calmSince) && hi - calmSince >= calmBefore) return hi;
            }
            if (now < over && was >= over) calmSince = t;
            was = now;
            before = t;
        }
        return double.NaN;
    }

    public static double[] SignsBefore(WeatherKind kind, int seed, Vector2 place, double arrives, PaceSettings pace, double lookBack = 1800.0, double step = 2.0)
    {
        using var exact = PlansAway.AtOnce();
        var signs = kind.Signs;
        var onsets = new double[signs.Length];
        for (int k = 0; k < onsets.Length; k++) onsets[k] = double.NaN;
        var s = new WeatherCells.Systems();
        var read = kind.ReadSigns(seed, place, arrives, pace, s);
        if (read == null) return onsets;
        double from = System.Math.Max(arrives - lookBack, pace.WorldAt(pace.weatherStart));
        var on = new bool[signs.Length];
        var levels = new float[signs.Length];
        for (double at = from; at <= arrives; at += step)
        {
            read(at, levels);
            for (int k = 0; k < signs.Length; k++)
            {
                if (levels[k] >= signs[k].at)
                {
                    if (!on[k]) onsets[k] = at;
                    on[k] = true;
                }
                else
                {
                    on[k] = false;
                    onsets[k] = double.NaN;
                }
            }
        }
        return onsets;
    }

    public static bool Bare(WeatherKind kind, double[] onsets)
    {
        var signs = kind.Signs;
        for (int k = 0; k < signs.Length; k++)
            if (signs[k].needed && double.IsNaN(onsets[k])) return true;
        return false;
    }

    public static bool InOrder(WeatherKind kind, double[] onsets)
    {
        var signs = kind.Signs;
        double last = double.NegativeInfinity;
        for (int k = 0; k < signs.Length; k++)
        {
            if (!signs[k].ordered) continue;
            if (double.IsNaN(onsets[k]) || onsets[k] < last) return false;
            last = onsets[k];
        }
        return true;
    }

    public static double First(double[] onsets)
    {
        double first = double.NaN;
        foreach (double v in onsets) first = double.IsNaN(first) ? v : double.IsNaN(v) ? first : System.Math.Min(first, v);
        return first;
    }
}
