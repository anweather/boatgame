using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;

// The measure before afternoon thunderstorms (W25, D57; the study docs/design/studies/temperature-and-ice.md, section 6): every island of seed 1 by its distance from the ice wall, how hot its afternoon is over its sea, how high it stands, and how much of the time a storm of the schedule we have stands over it, all of it and in the local afternoon (14 to 17 h), so where heat would raise towers can be set against where storms already come.
[NonParallelizable]
public class AfternoonStormsMeasureTests
{
    const int Seed = 1;
    const double Step = 30.0;
    public static double Periods = 2.0;
    const float BandKm = 10f;

    public struct Isle
    {
        public IslandPlan plan;
        public float fromWall, afternoon, overSea, peak, fromHome, storm, stormAfternoon, seas, home;
        public bool builds;
    }

    static bool OwnedIsle(int seed, Vector2 at)
    {
        long j = (long)System.Math.Round(at.y / (Storms.Spacing * 0.8660254f)), i = (long)System.Math.Round(at.x / Storms.Spacing - j * 0.5);
        var isle = AfternoonStorms.Owned(seed, Storms.Column(i, j), j);
        return isle.any && (isle.at - at).sqrMagnitude < 1f;
    }

    public static List<Isle> Islands(int seed)
    {
        var all = new List<Isle>();
        int i0 = Mathf.FloorToInt(World.West / World.Square), j0 = Mathf.FloorToInt(World.South / World.Square);
        for (int j = j0; j < j0 + World.SquaresNorthSouth; j++)
            for (int i = i0; i < i0 + World.SquaresAround; i++)
            {
                var p = IslandPlan.For(seed, i, j);
                if (p == null) continue;
                float air = Warmth.Air(p.centre, 14f - Warmth.HoursEast(p.centre.x), Warmth.Ground.Island);
                all.Add(new Isle
                {
                    plan = p,
                    fromWall = Warmth.FromWall(p.centre.y),
                    afternoon = air,
                    overSea = air - Warmth.Sea(p.centre.y),
                    peak = p.peak,
                    builds = OwnedIsle(seed, p.centre),
                    fromHome = new Vector2(World.Toward(World.HomeCentre.x, p.centre.x), p.centre.y - World.HomeCentre.y).magnitude / 1000f,
                });
            }
        return all;
    }

    public static void Overhead(int seed, List<Isle> isles, PaceSettings pace)
    {
        var s = new WeatherCells.Systems();
        var seasAt = Storms.SeasMiddle(seed, pace);
        var home = IslandPlan.Home(seed).centre;
        double from = Storms.QuietSeconds(pace), span = Periods * Storms.Period(pace);
        for (int n = 0; n < isles.Count; n++)
        {
            var isle = isles[n];
            int samples = 0, over = 0, afternoons = 0, overAfternoon = 0;
            for (double t = from; t < from + span; t += Step)
            {
                Storms.Gather(seed, pace.Weather(t), pace, isle.plan.centre, 3f * Storms.Spacing, s);
                bool stormy = Storms.StormAt(isle.plan.centre, s) > 0.5f;
                float hour = pace.HourAt(t, 0f, isle.plan.centre);
                bool afternoon = hour >= 14f && hour < 17f;
                samples++;
                if (stormy) over++;
                if (afternoon) { afternoons++; if (stormy) overAfternoon++; }
            }
            isle.storm = (float)over / samples;
            isle.stormAfternoon = afternoons > 0 ? (float)overAfternoon / afternoons : 0f;
            isle.seas = Storms.Seas(isle.plan.centre, seasAt, pace);
            isle.home = Storms.Home(isle.plan.centre, home, pace);
            isles[n] = isle;
        }
    }

    static string F(string format, params object[] args) => string.Format(CultureInfo.InvariantCulture, format, args);

    [Test, Category("Long")]
    public void WhereHeatWouldRaiseTowersAgainstTheStormsWeHave()
    {
        var pace = PaceSettings.Default;
        var off = pace;
        off[AfternoonStorms.Share] = 0f;
        Periods = 10.0;
        var isles = Islands(Seed);
        Overhead(Seed, isles, pace);
        var seasAt = Storms.SeasMiddle(Seed, pace);
        TestContext.Out?.WriteLine(F("seed {0}: {1} islands; the stormy seas' middle {2:0.0} km from the wall, {3:0.0} km east of home; home {4:0.0} km from the wall", Seed, isles.Count, Warmth.FromWall(seasAt.y), World.Toward(World.HomeCentre.x, seasAt.x) / 1000f, Warmth.HomeFromWall));
        TestContext.Out?.WriteLine("band km | islands | high | peak mean | air 14h on the island | over the sea | storm overhead | in the afternoon | in the stormy seas | in the home waters");
        for (float b = 0f; b < Warmth.CoastFromWall + BandKm; b += BandKm)
        {
            var band = isles.FindAll(x => x.fromWall >= b && x.fromWall < b + BandKm);
            if (band.Count == 0) continue;
            int high = 0, seas = 0, home = 0;
            float peak = 0f, air = 0f, sea = 0f, storm = 0f, aft = 0f;
            foreach (var x in band)
            {
                if (x.plan.kind == IslandKind.High || x.plan.kind == IslandKind.Tall) high++;
                if (x.seas > 0f) seas++;
                if (x.home > 0f) home++;
                peak += x.peak; air += x.afternoon; sea += x.overSea; storm += x.storm; aft += x.stormAfternoon;
            }
            int c = band.Count;
            TestContext.Out?.WriteLine(F("{0,3:0}-{1,3:0} | {2,3} | {3,3} | {4,5:0} m | {5,5:0.0} | {6,5:0.0} | {7,5:0.0}% | {8,5:0.0}% | {9,3} | {10,3}", b, b + BandKm, c, high, peak / c, air / c, sea / c, 100f * storm / c, 100f * aft / c, seas, home));
        }
        var hot = isles.FindAll(x => x.builds);
        TestContext.Out?.WriteLine(F("the islands that build afternoon towers (the hottest high island a storm site owns, away from home's sight and the stormy seas): {0}", hot.Count));
        for (float b = 0f; b < Warmth.CoastFromWall + BandKm; b += BandKm)
        {
            var band = hot.FindAll(x => x.fromWall >= b && x.fromWall < b + BandKm);
            if (band.Count == 0) continue;
            float storm = 0f, aft = 0f, heat = 0f;
            foreach (var x in band) { storm += x.storm; aft += x.stormAfternoon; heat += AfternoonStorms.Heat(x.plan.centre); }
            TestContext.Out?.WriteLine(F("towers {0,3:0}-{1,3:0} km: {2,3} islands, heat {3:0.00}, storm overhead {4,5:0.0}%, in the afternoon {5,5:0.0}%", b, b + BandKm, band.Count, heat / band.Count, 100f * storm / band.Count, 100f * aft / band.Count));
        }
        foreach (var (name, p) in new[] { ("before", off), ("after", pace) })
        {
            var hours = new int[24];
            var stormy = new int[24];
            var s = new WeatherCells.Systems();
            double from = Storms.QuietSeconds(p), span = Periods * Storms.Period(p);
            foreach (var x in hot)
                for (double t = from; t < from + span; t += Step)
                {
                    Storms.Gather(Seed, p.Weather(t), p, x.plan.centre, 3f * Storms.Spacing, s);
                    int h = Mathf.Min(23, (int)p.HourAt(t, 0f, x.plan.centre));
                    hours[h]++;
                    if (Storms.StormAt(x.plan.centre, s) > 0.5f) stormy[h]++;
                }
            var line = new System.Text.StringBuilder("hourly " + name);
            for (int h = 0; h < 24; h++) line.Append(F(" {0:0.000}", hours[h] > 0 ? (float)stormy[h] / hours[h] : 0f));
            TestContext.Out?.WriteLine(line.ToString());
        }
        foreach (var x in isles)
            TestContext.Out?.WriteLine(F("isle x {0:0} z {1:0} kind {2} builds {12} wall {3:0.0} home {4:0.0} peak {5:0} air {6:0.0} over {7:0.0} storm {8:0.000} aft {9:0.000} seas {10:0.00} homewaters {11:0.00}", x.plan.centre.x, x.plan.centre.y, x.plan.kind, x.fromWall, x.fromHome, x.peak, x.afternoon, x.overSea, x.storm, x.stormAfternoon, x.seas, x.home, x.builds));
        Assert.Greater(isles.Count, 100);
    }
}
