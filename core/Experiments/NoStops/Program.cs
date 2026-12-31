// The weather asked as the game asks it along a walk in the Valley Island and one in the castle town (brief 627): the sky twice a second with its worker's gathering landed three tenths of a second later, the clouds on the two peaks, the sea's memory once a second, the still water each ten seconds, the animals ashore each five, home's star each two, over a game day and a half. Every asking on the frame's own thread that takes over a millisecond is told, with who asked: dotnet run -c Release --project core/Experiments/NoStops -- [valley|castle] [minutes] [hours the day was moved on] [before|now: every plan made where it is asked, or handed to a worker that has it a second later]
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class NoStopsProgram
{
    const int Seed = 1;
    static readonly Dictionary<string, List<double>> took = new();
    const string Timing = "asked";
    static double worst, spent;
    static string worstOf = "";
    static double now;
    static bool away;
    static readonly Queue<(double at, Action work)> handed = new();

    static void Asked(string who, Action ask)
    {
        PlansAway.Here = away;
        int missed = PlansAway.Missed;
        int plans = Fog.PlansFoundOnThisThread, calms = Calm.PlansMade;
        using (Cost.Of(Timing)) ask();
        double all = Cost.SpentSince(Array.Empty<long>(), name => name == Timing), ms = all - spent;
        spent = all;
        PlansAway.Here = false;
        if (PlansAway.Missed != missed) Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "  {0,7:0.0} s  {1,-22} {2} plans not there yet", now, who, PlansAway.Missed - missed));
        if (!took.TryGetValue(who, out var each)) took[who] = each = new List<double>();
        each.Add(ms);
        if (ms > 5.0) Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "  {0,7:0.0} s  {1,-22} {2,7:0.0} ms  {3} fog plans, {4} calms", now, who, ms, Fog.PlansFoundOnThisThread - plans, Calm.PlansMade - calms));
        if (ms > worst) (worst, worstOf) = (ms, who);
    }

    public static int Main(string[] args)
    {
        Cost.CountThisThread();
        if (args.Length > 0 && args[0] == "sleep") return Sleep();
        if (args.Length > 0 && args[0] == "leaps") return Leaps();
        if (args.Length > 0 && args[0] == "plants") return PlantsLaid.Say();
        if (args.Length > 0 && args[0] == "trade") return TradeStands.Say();
        double minutes = args.Length > 1 ? double.Parse(args[1], CultureInfo.InvariantCulture) : 30.0;
        float shift = args.Length > 2 ? float.Parse(args[2], CultureInfo.InvariantCulture) : 0f;
        away = args.Length <= 3 || args[3] == "now";
        PlansAway.Hands = work => handed.Enqueue((now + 1.0, work));
        foreach (string place in args.Length > 0 ? new[] { args[0] } : new[] { "valley", "castle" }) Walk(place, minutes, shift);
        return 0;
    }

    static int Leaps()
    {
        const int Many = 64;
        var pace = PaceSettings.Default;
        var found = new (float fog, float eased, float calm, float sinks)[Many];
        System.Threading.Tasks.Parallel.For(0, Many, k =>
        {
            float U(int n) => Seeded.Unit(638, k, n);
            var at = World.Wrap(new Vector2((U(1) - 0.5f) * 120000f, (U(2) - 0.5f) * 60000f));
            double world = 4000.0 + U(3) * 60000.0;
            var fog = Fog.At(Seed, at, pace.Weather(world), pace);
            float calm = Calm.Regional(Seed, at, pace.Weather(world), pace), least = 1f;
            foreach (float lag in SeaWaves.Lags) least = Mathf.Min(least, Calm.Regional(Seed, at, pace.Weather(Math.Max(0.0, world - lag)), pace) * Fog.Eased(Seed, at, pace.Weather(Math.Max(0.0, world - lag)), pace));
            found[k] = (Mathf.Max(fog.fog, fog.haze), fog.ease, calm, least);
        });
        Console.WriteLine($"of {Many} leaps to anywhere at any time: {found.Count(f => f.fog > 0.05f)} land in fog or haze, {found.Count(f => f.calm < 0.95f || f.eased > 0.05f)} where a calm or a fog stills the wind, {found.Count(f => f.sinks < 0.9f)} where the waves remember one");
        return 0;
    }

    static int Sleep()
    {
        var pace = PaceSettings.Default;
        var at = IslandPlan.ValleyCentre;
        var past = new WeatherCells.Systems();
        var waves = new SeaWaves();
        waves.Bank(Seed);
        float[] into = new float[SeaWaves.BankSize], scratch = new float[SeaWaves.BankSize];
        PlansAway.Hands = work => handed.Enqueue((now + 1.0, work));
        away = true;
        double plans = 0.0;
        int made = 0;
        for (now = 0.0; now < 30.0; now += 1.0 / 30.0)
        {
            double world = 9000.0 + now * PlansAway.RunsMost;
            PlansAway.WorldWent(PlansAway.RunsMost / 30.0, 1f / 30f);
            while (handed.Count > 0 && handed.Peek().at <= now)
            {
                var (_, work) = handed.Dequeue();
                double from = Cost.SpentSince(Array.Empty<long>(), name => name == "a plan");
                using (Cost.Of("a plan")) work();
                plans += Cost.SpentSince(Array.Empty<long>(), name => name == "a plan") - from;
                made++;
            }
            Asked("the sea remembers, two ticks a picture", () =>
            {
                for (int tick = 0; tick < 2; tick++) waves.Remembered(t => WeatherHere.Past(default, t, Seed, at, 1f, null, null, past, pace, default, 0f), world + tick, into, scratch);
            });
            Asked("fog here", () => { Fog.At(Seed, at, pace.Weather(world), pace); Fog.Coming(Seed, at, pace.Weather(world), pace, Fog.BankSeenFrom); });
        }
        foreach (var (who, all) in took) Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-40} mean {1:0.000} ms, most {2:0.0}", who, all.Average(), all.Max()));
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "30 s asleep, {0} minutes of the world: {1} plans and gates by the workers, {2:0} ms of one core in all", PlansAway.RunsMost / 2f, made, plans));
        return 0;
    }

    static void Walk(string place, double minutes, float shift)
    {
        took.Clear();
        worst = 0.0;
        var pace = PaceSettings.Default;
        pace.startHour = 8.5f;
        var middle = place == "valley" ? IslandPlan.ValleyCentre : new Vector2(-12000f, 12000f);
        var home = IslandPlan.Home(Seed);
        var forest = IslandPlan.Forest(Seed);
        WeatherCells.Systems sky = new(), land = new(), star = new(), past = new();
        var gathered = new WeatherGathered();
        now = -1.0;
        Asked("the wind belts laid", () => WindBelts.For(Seed, pace));
        Asked("the first storms looked for", () => WeatherCells.Now(Seed, 0.0, pace, middle, land, WeatherAhead.Near, shift));
        double nextSky = 0.0, lands = double.NaN, nextSea = 0.0, nextCalm = 0.0, nextLand = 0.0, nextStar = 0.0;
        var fog = new Fog.Ahead();
        Console.WriteLine($"{place}, {minutes:0} minutes, the day moved on by {shift} h");
        for (now = 0.0; now < minutes * 60.0; now += 0.1)
        {
            while (handed.Count > 0 && handed.Peek().at <= now) handed.Dequeue().work();
            float turn = (float)(now * 1.4 / 350.0);
            var at = middle + 350f * new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
            double weather = pace.Weather(now);
            if (now >= nextSky && !gathered.Begun)
            {
                Asked("begin the sky", () => gathered.Begin(Seed, weather, pace, at, shift, new[] { forest.centre, home.centre }));
                lands = now + 0.3;
            }
            if (gathered.Begun && now >= lands)
            {
                while (!gathered.Done) System.Threading.Thread.Sleep(1);
                nextSky = now + 0.2;
                Asked("the sky lands", () => gathered.Land(sky));
                Asked("wind here", () => WeatherCells.Wind(Seed, at, sky));
                Asked("clouds on the peaks", () => { WeatherCells.Wind(Seed, home.centre, sky); WeatherCells.Wind(Seed, forest.centre, sky); });
                while (!fog.Ready(Seed, at, gathered.Weather, pace, Fog.BankSeenFrom, shift)) System.Threading.Thread.Sleep(1);
                Asked("fog here", () => { Fog.At(Seed, at, sky.weatherTime, pace, shift); Fog.Coming(Seed, at, sky.weatherTime, pace, Fog.BankSeenFrom, shift); });
            }
            if (now >= nextSea)
            {
                nextSea = now + 1.0;
                Asked("the sea remembers", () => { foreach (float lag in SeaWaves.Lags) WeatherHere.Past(default, Math.Max(0.0, now + 1.0 - lag), Seed, at, 1f, null, null, past, pace, default, shift); });
            }
            if (now >= nextCalm && !double.IsNaN(sky.weatherTime) && sky.siteNi > 0)
            {
                nextCalm = now + 10.0;
                Asked("still water", () => { for (int k = 0; k < 64; k++) Calm.Regional(Seed, at, pace.Weather(now - 320.0 + k * 10.0), pace, shift); });
            }
            if (now >= nextLand)
            {
                nextLand = now + 5.0;
                Asked("animals ashore", () => WeatherAhead.LocalAt(Seed, middle, now + 150.0, pace, shift, land));
            }
            if (now >= nextStar)
            {
                nextStar = now + 2.0;
                Asked("home's star", () => { WeatherAhead.At(Seed, at, now, pace, 0f, 15f, star); WeatherAhead.LocalAt(Seed, World.Wrap(at * 0.7f), now, pace, 0f, star); });
            }
        }
        foreach (var (who, all) in took.OrderByDescending(t => t.Value.Max()))
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-24} asked {1,6} times, mean {2,7:0.000} ms, most {3,7:0.0} ms, over 5 ms {4}", who, all.Count, all.Average(), all.Max(), all.Count(ms => ms > 5.0)));
        Console.WriteLine($"the longest: {worst:0.0} ms, {worstOf}");
    }
}
