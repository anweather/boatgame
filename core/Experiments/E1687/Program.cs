using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1687: would something that floats, thrown to a mate in the water, keep them from being lost? The thousand places of #1662, raft and ship, three winds, thrown (or turned back) after 2, 5, 10 and 20 seconds, the boat sent back by oars or by sail or left to lie. Run with a folder: ability.txt and paths.txt, the boats' own sailing, are kept in it and made again (half an hour) when gone; measure.txt is written each time.
public static class Program
{
    static readonly float[] Winds = Paths.Winds, Afters = Paths.Afters;
    static readonly string[] WindNames = { "fresh", "strong", "gale" };
    static readonly By[] Backs = { By.Sail, By.Oars, By.Lying };
    const float Light = 1.5f, Swims = 1.2f, Hard = 1.2f * 1.35f, Rope = 30f;

    static Dictionary<(bool ship, float wind), Ability> able;
    static Dictionary<Run, Vector2[]> paths;
    static List<Parting> places;

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args[0];
        Directory.CreateDirectory(folder);
        able = Ability.Measured(Path.Combine(folder, "ability.txt"), Winds);
        paths = Paths.Sailed(Path.Combine(folder, "paths.txt"), able);
        using var file = new StreamWriter(Path.Combine(folder, "measure.txt")) { NewLine = "\n" };
        void Say(string s) { Console.WriteLine(s); file.WriteLine(s); }

        IslandWorld.Current.GrowHome(true);
        places = Places(100);
        Say($"{places.Count} places, ten worlds; the course at the fall 60 to 180 degrees off the wind, by the place. In a hundred falls: lost / aboard within 5 min / middle seconds till aboard (of those who are)");

        Say("");
        Say("How far a thing goes, thrown its hardest from the raft (hand 1.8 m up) and the ship's side; metres");
        float raftHand = 1.8f, shipHand = Searching.Eye(AskBoat.Ship);
        Say($"the ship's hand {shipHand:0.0} m over the water");
        foreach (float kg in new[] { 0.3f, 0.6f, 1f, 1.2f, 1.5f, 2f, 3f, 5f, 8f, 10f, 15f, 18f, 240f })
            Say($"  {kg,5:0.0} kg  raft {Far(raftHand, kg),5:0.0}  ship {Far(shipHand, kg),5:0.0}");

        Say($"What is seen from the raft by day, metres: a head in the water {Searching.Seen(0.25f, false, false):0}, a float 0.4 m wide {Searching.Seen(0.4f, false, false):0}; by night {Searching.Seen(0.25f, true, false):0} and {Searching.Seen(0.4f, true, false):0}");

        Case Of(bool ship, float wind, float after, By back, Thrown thrown, float kg = Light, float swims = Swims, float line = Rope) => new()
        {
            ship = ship, wind = wind, after = after, back = back, thrown = thrown, swims = swims, line = line, grips = Fall.HeldBelow, leavesFor = 45f, quietBelow = 1f,
            reaches = Mathf.Min(Far(ship ? shipHand : raftHand, kg), thrown == Thrown.Line ? line : 1000f),
        };

        foreach (bool ship in new[] { false, true })
            for (int w = 0; w < Winds.Length; w++)
            {
                Say("");
                Say($"{(ship ? "ship" : "raft")}, {WindNames[w]}: thrown / turned after 2, 5, 10, 20 s (by sail, 5 only)");
                foreach (var thrown in new[] { Thrown.Nothing, Thrown.Float, Thrown.Line })
                    foreach (var back in Backs)
                    {
                        if (thrown == Thrown.Line && back == By.Sail) continue;
                        Say($"  {Name(thrown),-8} {back,-6} {string.Join("   ", (back == By.Sail ? new[] { 5f } : Afters).Select(after => Said(All(Of(ship, Winds[w], after, back, thrown)))))}");
                    }
            }

        foreach (float swims in new[] { Swims, Hard })
        {
            Say("");
            Say($"Swimming {swims:0.00} m/s, the three winds and four delays together: lost, aboard in 5 min, still in the water at 5 min, seconds till aboard (middle, nine in ten); minutes till together again, the lost by #1662's search, one still in the water counted as 5 (middle, nine in ten)");
            foreach (bool ship in new[] { false, true })
                foreach (var (thrown, back) in new[] { (Thrown.Nothing, By.Oars), (Thrown.Float, By.Oars), (Thrown.Line, By.Oars), (Thrown.Nothing, By.Lying), (Thrown.Float, By.Lying), (Thrown.Line, By.Lying) })
                {
                    var all = (from wind in Winds from after in Afters select All(Of(ship, wind, after, back, thrown, Light, swims))).SelectMany(x => x).ToArray();
                    var again = Again(all, ship);
                    Say($"  {(ship ? "ship" : "raft")} {Name(thrown),-8} {back,-6} {Whole(all)}   {Middle(again, 0.5f),5:0.0} {Middle(again, 0.9f),5:0.0}");
                }
        }

        Say("");
        Say("Of the falls that end on a beach with nothing thrown, how many in a hundred the throw within 10 s has back aboard within 5 min (the issue's half), and how many it only keeps from being lost; the boat rowed back");
        foreach (bool ship in new[] { false, true })
            foreach (var thrown in new[] { Thrown.Float, Thrown.Line })
                foreach (float wind in Winds.Append(0f))
                {
                    var over = wind == 0f ? Winds : new[] { wind };
                    var was = (from w in over from after in Afters.Take(3) select All(Of(ship, w, after, By.Oars, Thrown.Nothing))).SelectMany(x => x).ToArray();
                    var now = (from w in over from after in Afters.Take(3) select All(Of(ship, w, after, By.Oars, thrown))).SelectMany(x => x).ToArray();
                    int lost = was.Count(o => o.lost), back = 0, keeps = 0;
                    for (int i = 0; i < was.Length; i++)
                        if (was[i].lost) { if (now[i].aboard) back++; else if (!now[i].lost) keeps++; }
                    Say($"  {(ship ? "ship" : "raft")} {Name(thrown),-6} {(wind == 0f ? "all" : WindNames[Array.IndexOf(Winds, wind)]),-7} lost {lost,5} of {was.Length,5}: aboard {(lost == 0 ? 0f : 100f * back / lost),3:0}, still holding {(lost == 0 ? 0f : 100f * keeps / lost),3:0}");
                }

        Say("");
        Say("When the one holding lets go to swim for the boat (within so many metres, she going under so many m/s), thrown within 10 s, rowed back: fresh, strong, gale; swimming 1.20, then 1.62");
        foreach (bool ship in new[] { false, true })
            foreach (var (within, under) in new[] { (12f, 0f), (30f, 1.5f), (45f, 1f), (45f, 2.5f), (55f, 1.5f), (55f, 9f) })
                Say($"  {(ship ? "ship" : "raft")} {within,3:0} m {under:0.0}: " + string.Join("   ", from swims in new[] { Swims, Hard } from wind in Winds select Said(Afters.Take(3).SelectMany(after => All(Lets(Of(ship, wind, after, By.Oars, Thrown.Float, Light, swims), within, under))).ToArray())));

        Say("");
        Say("The float thrown within 10 s, the boat rowed back: in a hundred, how many she comes back within 25 m of (a second throw) in 5 min, the middle second she does; and how far off she is at 5 min from one still in the water (middle)");
        foreach (bool ship in new[] { false, true })
            for (int w = 0; w < Winds.Length; w++)
            {
                var all = Afters.Take(3).SelectMany(after => All(Of(ship, Winds[w], after, By.Oars, Thrown.Float))).ToArray();
                Say($"  {(ship ? "ship" : "raft")} {WindNames[w],-7} {Share(all, o => o.passed >= 0f || o.aboard),3:0}  {Middle(all.Where(o => o.passed >= 0f).Select(o => o.passed).ToArray(), 0.5f),4:0} s   {Middle(all.Where(o => !o.aboard && !o.lost).Select(o => o.apart).ToArray(), 0.5f),4:0} m");
            }

        Say("");
        Say("The line by its length, made fast, the boat rowed back, thrown within 10 s: fresh, strong, gale");
        foreach (bool ship in new[] { false, true })
            foreach (float rope in new[] { 10f, 20f, 30f, 45f })
                Say($"  {(ship ? "ship" : "raft")} {rope,3:0} m: " + string.Join("   ", Winds.Select(wind => Said(Afters.Take(3).SelectMany(after => All(Of(ship, wind, after, By.Oars, Thrown.Line, Light, Swims, rope))).ToArray()))));

        Say("");
        Say("The same line of 30 m held by a hand that never slips: fresh, strong, gale");
        foreach (bool ship in new[] { false, true })
            Say($"  {(ship ? "ship" : "raft")}      : " + string.Join("   ", Winds.Select(wind => Said(Afters.Take(3).SelectMany(after => All(Never(Of(ship, wind, after, By.Oars, Thrown.Line)))).ToArray()))));

        Say("");
        Say("The float by its weight, the boat rowed back, thrown within 10 s: fresh, strong, gale");
        foreach (bool ship in new[] { false, true })
            foreach (float kg in new[] { 1f, 1.5f, 3.5f, 5f, 8f })
                Say($"  {(ship ? "ship" : "raft")} {kg:0.0} kg: " + string.Join("   ", Winds.Select(wind => Said(Afters.Take(3).SelectMany(after => All(Of(ship, wind, after, By.Oars, Thrown.Float, kg))).ToArray()))));
    }

    static Case Lets(Case c, float within, float under)
    {
        c.leavesFor = within;
        c.quietBelow = under;
        return c;
    }

    static Case Never(Case c)
    {
        c.grips = 100f;
        return c;
    }

    static string Name(Thrown t) => t == Thrown.Nothing ? "nothing" : t == Thrown.Float ? "float" : "line";

    static float Far(float hand, float kg)
    {
        float best = 0f;
        for (float up = 0f; up <= 60f; up += 1f)
        {
            var look = new Vector3(0f, Mathf.Sin(up * Mathf.Deg2Rad), Mathf.Cos(up * Mathf.Deg2Rad));
            if (Throwing.Lands(Throwing.From(new Vector3(0f, hand, 0f), 1f, kg, look), 0f, out var landed)) best = Mathf.Max(best, landed.at.z);
        }
        return best;
    }

    static float Course(Parting p) => 60f + 120f * p.Unit(1687);

    static Told[] All(Case c)
    {
        var found = new Told[places.Count];
        Parallel.For(0, found.Length, i =>
        {
            var k = c;
            k.off = Course(places[i]);
            found[i] = new Fall(k, Way(k)).Play();
        });
        return found;
    }

    static Vector2[] Way(Case c)
    {
        var from = c.back == By.Oars ? Paths.Courses : new[] { 90f, 130f, 170f };
        float off = from.OrderBy(o => Mathf.Abs(o - c.off)).First();
        return paths[new Run(c.ship, c.wind, c.back, c.back == By.Oars ? c.after : 5f, off)];
    }

    static float[] Again(Told[] all, bool ship)
    {
        var minutes = new float[all.Length];
        Parallel.For(0, all.Length, i =>
        {
            var o = all[i];
            minutes[i] = o.aboard ? o.seconds / 60f : o.lost ? o.seconds / 60f + Apart[(i % places.Count, ship)].Value : Paths.For / 60f;
        });
        return minutes;
    }

    static readonly Asked Apart = new();

    sealed class Asked
    {
        readonly ConcurrentDictionary<(int, bool), Lazy<float>> kept = new();
        public Lazy<float> this[(int i, bool ship) k] => kept.GetOrAdd(k, _ => new Lazy<float>(() => Searching.Play(places[k.i], k.ship ? AskBoat.Ship : AskBoat.Raft, Light0, new Way { name = "as it is" }).minutes));
        const global::Light Light0 = global::Light.Day;
    }

    static float Share(Told[] all, Func<Told, bool> which) => 100f * all.Count(which) / all.Length;

    static float Middle(float[] of, float share) => of.Length == 0 ? float.NaN : of.OrderBy(x => x).ElementAt(Mathf.RoundToInt(share * (of.Length - 1)));

    static float[] Till(Told[] all) => all.Where(o => o.aboard).Select(o => o.seconds).ToArray();

    static string Said(Told[] all) => $"{Share(all, o => o.lost),3:0}/{Share(all, o => o.aboard && o.seconds <= 300f),3:0}/{Middle(Till(all), 0.5f),3:0}";

    static string Whole(Told[] all) => $"{Share(all, o => o.lost),5:0.0} {Share(all, o => o.aboard && o.seconds <= 300f),5:0.0} {Share(all, o => !o.aboard && !o.lost),5:0.0} {Middle(Till(all), 0.5f),5:0} {Middle(Till(all), 0.9f),5:0}";

    static List<Parting> Places(int each)
    {
        var all = new List<Parting>();
        for (int seed = 1; seed <= 10; seed++)
        {
            int world = seed;
            var kept = new ConcurrentDictionary<Vector2, Lazy<Coast>>();
            Vector2 At(int n) => World.HomeCentre + Searching.Compass(Seeded.Unit(world, 1662, n, 101) * 360f) * (Mathf.Sqrt(Seeded.Unit(world, 1662, n, 100)) * 37000f);
            var open = Enumerable.Range(0, each * 2).Where(n => !WashUpPlan.ShallowsNear(world, At(n))).ToArray();
            var tries = new Parting[open.Length];
            Parallel.For(0, tries.Length, i =>
            {
                var at = At(open[i]);
                var plans = new List<IslandPlan>();
                IslandPlan.Near(world, at, 9000f, plans);
                var coasts = plans.Select(plan => kept.GetOrAdd(plan.centre, _ => new Lazy<Coast>(() => new Coast(plan))).Value).Where(c => c.any).ToList();
                if (coasts.Count == 0) return;
                var p = new Parting { seed = world, n = open[i], lostAt = at, coasts = coasts };
                p.sailedOn = at + Searching.Compass(p.Unit(9) * 360f) * 100f;
                (p.on, p.at) = Searching.NearestBeach(coasts, at);
                tries[i] = p;
            });
            all.AddRange(tries.Where(p => p != null).Take(each));
        }
        return all;
    }
}
