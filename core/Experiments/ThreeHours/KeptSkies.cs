// The weather over home's village by the day, worked out once and kept in a folder: it takes some five seconds a day and nothing the crew does changes it.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class KeptSkies
{
    public static string folder;

    static Vector2 MiddleOf(int seed) => World.Of(HomeVillageLaid.PlanOf(IslandPlan.Home(seed)).site.middle);

    public static DaySky Of(int seed, Vector2 middle, int day, PaceSettings pace)
    {
        string file = Path.Combine(folder, $"sky-{seed}-{day}.txt");
        if (File.Exists(file)) return Read(File.ReadAllText(file));
        var sky = TalkTowns.SkyOf(seed, middle, day, TalkSettings.Default, pace);
        File.WriteAllText(file, string.Join(" ", sky.signs.Select(s => (int)s)));
        return sky;
    }

    static string N(float x) => x.ToString("R", System.Globalization.CultureInfo.InvariantCulture);

    public static VillageSky Showers(int seed, Vector2 middle, int day, PaceSettings pace)
    {
        string file = Path.Combine(folder, $"showers-{seed}-{day}.txt");
        if (!File.Exists(file))
        {
            var made = VillageSky.Of(seed, middle, day, TalkSettings.Default, pace);
            File.WriteAllLines(file, made.rain.Select(s => $"rain {N(s.drops)} {N(s.from)} {N(s.to)}").Concat(made.fog.Select(s => $"fog {N(s.drops)} {N(s.from)} {N(s.to)}")));
        }
        var sky = new VillageSky();
        foreach (var w in File.ReadLines(file).Select(l => l.Split(' ')))
        {
            float F(int k) => float.Parse(w[k], System.Globalization.CultureInfo.InvariantCulture);
            (w[0] == "rain" ? sky.rain : sky.fog).Add(new VillageSky.Spell(F(1), F(2), F(3)));
        }
        return sky;
    }

    static DaySky Read(string text)
    {
        var sky = new DaySky();
        var signs = text.Split(' ');
        for (int h = 0; h < 24; h++) sky.signs[h] = (TalkSign)int.Parse(signs[h]);
        return sky;
    }

    public static void Make(int seed, int from, int to, PaceSettings pace)
    {
        var middle = MiddleOf(seed);
        for (int day = from; day < to; day++)
        {
            Of(seed, middle, day, pace);
            Showers(seed, middle, day, pace);
        }
    }
}
