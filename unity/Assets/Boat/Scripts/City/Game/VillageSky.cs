using System.Collections.Generic;
using UnityEngine;

// A village's own weather through one day (-village-weather), read ahead from the seed and the clock where it stands, so every machine knows the same shower at the same second and nothing is sent: when the first drops fall, when it rains in earnest and when it is over, when the fog lies thick; in seconds of the village's day, as its people's stays are (LiveStay). A cloud ten kilometres off is not in it. How far the sun is behind the clock (SlowSun, in days) and by how much the hour was moved, which the weather's plans go by, are the caller's to say: the first day's wait is both.
public sealed class VillageSky
{
    const int Coarse = 4;
    public const float Step = 5f, DropsFrom = 0.06f, RainsFrom = 0.2f, FogFrom = 0.35f, Joins = 20f, LeastRain = 15f, LeastFog = 60f;

    public readonly struct Spell
    {
        public readonly float drops, from, to;

        public Spell(float drops, float from, float to)
        {
            this.drops = drops;
            this.from = from;
            this.to = to;
        }

        public bool Holds(float t) => t >= from && t < to;
    }

    public readonly List<Spell> rain = new(), fog = new();

    static bool Within(List<Spell> all, float t)
    {
        foreach (var s in all)
            if (s.Holds(t)) return true;
        return false;
    }

    public bool Wet(float t) => Within(rain, t);

    public bool Foggy(float t) => Within(fog, t);

    public static double Begins(Vector2 at, int day, TalkSettings s, double behind = 0.0) => (day - s.startHour / 24.0 - Warmth.DaysEast(at.x) - behind) * s.daySeconds;

    public static VillageSky Of(int seed, Vector2 at, int day, TalkSettings s, PaceSettings pace, double behind = 0.0, float hourShift = 0f)
    {
        double begins = Begins(at, day, s, behind);
        var systems = new WeatherCells.Systems();
        return Of(t =>
        {
            var now = TalkTowns.Here(seed, at, begins + t, WalkedTime.Sky((float)(t * 24.0 / s.daySeconds)), pace, systems, hourShift);
            return (now.rain, now.fog.look);
        }, (float)s.daySeconds);
    }

    public static VillageSky Of(System.Func<float, (float rain, float fog)> weather, float daySeconds)
    {
        int many = Mathf.CeilToInt(daySeconds / Step) + 1;
        var rain = new float[many];
        var fog = new float[many];
        for (int k = 0; k < many; k += Coarse) (rain[k], fog[k]) = weather(k * Step);
        for (int k = 0; k < many; k += Coarse)
        {
            int next = Mathf.Min(k + Coarse, many - 1);
            if (next % Coarse != 0) (rain[next], fog[next]) = weather(next * Step);
            bool even = rain[k] < DropsFrom && rain[next] < DropsFrom && fog[k] < FogFrom == fog[next] < FogFrom;
            for (int i = k + 1; i < next; i++) (rain[i], fog[i]) = even ? (rain[k], fog[k]) : weather(i * Step);
        }
        var sky = new VillageSky();
        Spells(sky.rain, rain, DropsFrom, RainsFrom, LeastRain);
        Spells(sky.fog, fog, FogFrom, FogFrom, LeastFog);
        return sky;
    }

    public static VillageSky Shower(params (float drops, float from, float to)[] spells)
    {
        var sky = new VillageSky();
        foreach (var (drops, from, to) in spells) sky.rain.Add(new Spell(drops, from, to));
        return sky;
    }

    public VillageSky WithFog(float from, float to)
    {
        fog.Add(new Spell(from, from, to));
        return this;
    }

    static void Spells(List<Spell> into, float[] much, float first, float least, float lasts)
    {
        for (int k = 0; k < much.Length; k++)
        {
            if (much[k] < least) continue;
            int before = k, end = k;
            while (before > 0 && much[before - 1] >= first) before--;
            while (end < much.Length && much[end] >= least) end++;
            var s = new Spell(before * Step, k * Step, end * Step);
            if (into.Count > 0 && s.from - into[^1].to < Joins) into[^1] = new Spell(into[^1].drops, into[^1].from, s.to);
            else into.Add(s);
            k = end;
        }
        into.RemoveAll(s => s.to - s.from < lasts);
    }
}
