using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The last voyage's plan (LastVoyage) in forty worlds, in each world's own wind and storms and at the ship's own measured speeds, on days of its own: lamp to lamp under two hours for the players in nine of ten; always in the lane west of the arch before the dawn it is planned for; its parts in order with no gap; the hour under the slow sun unmoved where it is switched on and off, at midnight; the table of the forty is printed. And on made-up winds: a foul one is rowed, a fair one eased and never waited out, and a storm at the dock waited for.
public class LastVoyageTests
{
    const int Players = 2;
    const float MetresAKnot = 0.5144f, Cell = 2000f;
    const double Every = 240.0;

    static readonly Func<float, float, float> ship = Ship();

    static Func<float, float, float> Ship()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "docs", "research"))) d = d.Parent;
        float F(string s) => float.Parse(s, CultureInfo.InvariantCulture) * MetresAKnot;
        var lines = File.ReadAllLines(Path.Combine(d.FullName, "docs", "research", "ship-to-the-door", "ship-speeds.txt"));
        var offs = lines[0].Split(':')[1].Trim().Split(' ').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        var sails = lines.Where(l => l.StartsWith("the ship|")).Select(l => l.Split('|')[2].Split(' ').Select(F).ToArray()).ToArray();
        var oars = lines.First(l => l.StartsWith("rowed")).Split('|')[2].Split(' ').Select(F).ToArray();
        float At(float[] of, float off)
        {
            if (off <= offs[0]) return of[0] * off / offs[0] * 0.5f;
            int k = 1;
            while (k < offs.Length - 1 && offs[k] < off) k++;
            return Mathf.Lerp(of[k - 1], of[k], Mathf.InverseLerp(offs[k - 1], offs[k], off));
        }
        float Best(int level, float off)
        {
            float best = 0f;
            for (int h = 0; h <= 180; h += 5)
                if (Mathf.Abs(h - off) < 90f) best = Mathf.Max(best, At(sails[level], h) * Mathf.Cos((h - off) * Mathf.Deg2Rad));
            return best;
        }
        return (level, off) =>
        {
            float l = Mathf.Clamp(level, 0f, 3f);
            float sailed = l <= 1f ? l * Best(0, off) : Mathf.Lerp(Best((int)Mathf.Min(l, 2.999f) - 1, off), Best(Mathf.Min(2, (int)Mathf.Min(l, 2.999f)), off), l - Mathf.Floor(Mathf.Min(l, 2.999f)));
            int o = (int)Mathf.Min(l, 2.999f);
            return Mathf.Max(sailed, Mathf.Lerp(oars[o], oars[o + 1], l - o));
        };
    }

    static Func<Vector2, double, VoyageWeather> Weather(int seed)
    {
        var systems = new WeatherCells.Systems();
        var kept = new Dictionary<(int, int), VoyageWeather>();
        return (at, world) =>
        {
            var key = (Mathf.RoundToInt(at.x / Cell), (int)(world / Every));
            if (kept.TryGetValue(key, out var w)) return w;
            var place = new Vector2(key.Item1 * Cell, at.y);
            var m = WeatherAhead.At(seed, place, key.Item2 * Every, PaceSettings.Default, 0f, Sky.DefaultLatitude, systems);
            bool over = m.storm >= WeatherAhead.StormOverhead;
            return kept[key] = new VoyageWeather { toward = m.wind.sqrMagnitude > 1e-6f ? m.wind.normalized : Vector2.right, level = m.strength, storm = over ? WeatherAhead.SizeAt(seed, place, key.Item2 * Every, PaceSettings.Default) : 0f };
        };
    }

    static Func<Vector2, double, VoyageWeather> Steady(Vector2 toward, float level) => (_, _) => new VoyageWeather { toward = toward, level = level };

    static LastVoyage Plan(int seed, double ready) => LastVoyage.Of(ready, Players, PaceSettings.Default, ship, Weather(seed));

    [Test]
    public void LampToLampIsOneEvening() => InWorlds(3);

    [Test]
    [Category("Long")]
    public void LampToLampIsOneEveningInFortyWorlds() => InWorlds(40);

    static void InWorlds(int Worlds)
    {
        var all = Enumerable.Range(1, Worlds).AsParallel().AsOrdered().Select(seed => (seed, plan: Plan(seed, (20 + seed * 7 % 23) * 1200.0 + seed * 131.0))).ToList();
        foreach (var (seed, v) in all) TestContext.Out?.WriteLine($"world {seed}: {v.Said()}; storms {(v.storms.Count == 0 ? "none" : string.Join(", ", v.storms.Select(s => $"{s.size:0.0} after {(s.at - v.sails) / 1200.0:0.0} days")))}");
        var minutes = all.Select(x => x.plan.Minutes).OrderBy(x => x).ToList();
        TestContext.Out?.WriteLine($"lamp to lamp {minutes[Worlds / 2]:0} minutes, a tenth to nine tenths {minutes[Worlds / 10]:0} to {minutes[Worlds * 9 / 10]:0}; in with the evening of that dawn {all.Count(x => x.plan.sameEvening)} of {Worlds}; nights {all.Min(x => x.plan.nights)} to {all.Max(x => x.plan.nights)}; a storm of a third or more on the way {all.Count(x => x.plan.storms.Any(s => s.size >= 1f / 3f))}");
        Assert.LessOrEqual(all.Count(x => x.plan.Minutes >= 120.0), Worlds / 10);
        foreach (var (seed, v) in all) Holds(v, $"world {seed}");
    }

    static void Holds(LastVoyage v, string who)
    {
        var pace = PaceSettings.Default;
        double was = v.begins;
        foreach (var l in v.legs)
        {
            Assert.GreaterOrEqual(l.to, l.from - 1e-6, $"{who}: {l.part}");
            if (l.part != VoyagePart.LastDawn) Assert.AreEqual(was, l.from, 1.0, $"{who}: {l.part}");
            was = l.to;
        }
        Assert.AreEqual(LastVoyageSettings.Default.duskHour, pace.HourAt(v.sails, 0f), 0.02f, who);
        float east = Warmth.HoursEast(EveningDoorPlace.Centre.x - EveningDoorPlace.FairwayFrom);
        Assert.AreEqual(0f, Mathf.DeltaAngle(0f, (pace.HourAt(v.slowFrom, 0f) + east) * 15f) / 15f, 0.05f, $"{who}: the slow sun comes on at midnight there, and no hour leaps");
        var slow = new SlowSun(LastVoyageSettings.Default.slowSun);
        float Hour(double world) => slow.SkyHour((float)((world - v.slowFrom) / pace.DaySeconds * 24.0 % 24.0));
        Assert.AreEqual(LastVoyageSettings.Default.dawnFrom, Hour(v.dawn), 0.02f, $"{who}: in the lane before the sun is up");
        Assert.That(Hour(v.lamp), Is.InRange(17.9f, LastVoyageSettings.Default.lampBy + 0.05f), $"{who}: the lamp is lit in the evening");
        Assert.That(v.eased, Is.InRange(0.3f, 1f), who);
    }

    [Test]
    public void AFairWindIsEasedAndNeverWaitedOutAndAFoulOneIsRowed()
    {
        var fair = LastVoyage.Of(50000.0, Players, PaceSettings.Default, ship, Steady(new Vector2(1f, 1f).normalized, 2f));
        var foul = LastVoyage.Of(50000.0, Players, PaceSettings.Default, ship, Steady(Vector2.left, 1f));
        TestContext.Out?.WriteLine("fair: " + fair.Said());
        TestContext.Out?.WriteLine("foul: " + foul.Said());
        Holds(fair, "fair");
        Holds(foul, "foul");
        Assert.Less(fair.eased, 1f);
        Assert.Greater(foul.nights, fair.nights);
        Assert.AreEqual(0, fair.waited);
    }

    [Test]
    public void AStormAtTheDockIsWaitedForAndMorePlayersLoadSooner()
    {
        double stormTo = 50000.0 + 3000.0;
        VoyageWeather Sky_(Vector2 at, double world) => new() { toward = Vector2.right, level = 2f, storm = world < stormTo ? 0.6f : 0f };
        var v = LastVoyage.Of(50000.0, Players, PaceSettings.Default, ship, Sky_);
        Assert.Greater(v.waited, 0);
        Assert.IsEmpty(v.storms);
        double Loading(int players) => LastVoyage.Of(60000.0, players, PaceSettings.Default, ship, Sky_).MinutesOf(VoyagePart.Loading);
        Assert.Greater(Loading(1), Loading(2));
        Assert.Greater(Loading(2), Loading(4));
    }
}
