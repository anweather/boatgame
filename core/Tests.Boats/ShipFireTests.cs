using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A fire nobody fights takes the ship in about ten minutes (X20, the user's ruling of 2026-11-26: "About ten minutes", like the storm): 24 starts (six places it starts, dry and damp wood, a calm and a fresh wind) and the six places again in rain, the minutes until a tenth, half and most of her patches above the sea have caught, the middle start between 8 and 12 minutes and none before 4; damp wood and rain slow it; smoke is seen a minute before a square metre burns where the start is wood; fought by one and by two with buckets from the sea, the largest fire each beats and how late each may start; the raft and the village canoe by the same numbers.
[Category("Long")]
public class ShipFireTests
{
    public const float TorchBurns = 60f, Sun = 0.5f, Fresh = 9f, MostShare = 0.75f, Longest = 1800f, BucketEvery = 8f, FoughtLongest = 1200f, LateStep = 15f, LatestTried = 600f;
    public const float LostFrom = 480f, LostBy = 720f, NoneBefore = 240f, SmokeAhead = 60f;

    public enum Place { Galley, TorchOnDeck, LanternBelow, Wall, Masthead, Sail, LanternOnDeck }
    public enum Weather { Calm, FreshWind, Rain }

    public static readonly Place[] ShipPlaces = { Place.Galley, Place.TorchOnDeck, Place.LanternBelow, Place.Wall, Place.Masthead, Place.Sail };
    public static readonly Place[] WoodPlaces = { Place.Galley, Place.TorchOnDeck, Place.LanternBelow, Place.Wall };
    public static readonly string[] Places = { "the galley fire spilt", "a torch dropped on deck", "a lantern dropped in the hold", "a torch to the stern room's wall", "lightning at the masthead", "a torch to a sail", "a lantern dropped amidships" };
    public static readonly string[] Weathers = { "a calm", "a fresh wind", "rain" };

    public readonly struct Start
    {
        public readonly Place place;
        public readonly bool damp;
        public readonly Weather weather;

        public Start(Place place, bool damp, Weather weather)
        {
            this.place = place;
            this.damp = damp;
            this.weather = weather;
        }

        public string Name => $"{Places[(int)place]}, {(damp ? "damp" : "dry")} wood, {Weathers[(int)weather]}";
    }

    public sealed class Craft
    {
        public string name;
        public System.Func<Patches> make;
        public BoatDesign design;
        public Vector3 deck;
        public string deckSkin;
        public float lostShare = 0.1f;

        public float Level => -BoatFireTests.WaterOf(design).Afloat(design.mass);
    }

    public static readonly Craft Ship = new() { name = "the ship", make = BoatPatches.Ship, design = BoatDesign.Ship, deck = new Vector3(1.5f, ShipPlan.MainDeck, -4f), deckSkin = "main deck" };
    public static readonly Craft Raft = new() { name = "the raft", make = BoatPatches.Raft, design = BoatDesign.Raft, deck = Vector3.zero, lostShare = 0.5f };
    public static readonly Craft Canoe = new() { name = "the village canoe", make = BoatPatches.VillageCanoe, design = BoatDesign.Canoe, deck = new Vector3(0f, HullPlan.BottomAt(BoatDesign.Canoe, 0f) + 0.05f, 0f), lostShare = 0.5f };

    public static Vector3 Galley => new Vector3(0f, ShipPlan.LowerDeck, 5f);
    public static Vector3 Below => new Vector3(-1f, ShipPlan.LowerDeck, -6f);

    public sealed class Fate
    {
        public string craft;
        public Start start;
        public int above, litAtOnce, fighters, caught, buckets;
        public float fightFrom, firstSmoke = float.NaN, firstFlame = float.NaN, squareMetre = float.NaN, tenth = float.NaN, half = float.NaN, most = float.NaN, putOut = float.NaN, ended;
        public bool PutOut => !float.IsNaN(putOut);
        public float SmokeAheadOfASquareMetre => float.IsNaN(squareMetre) ? float.PositiveInfinity : squareMetre - firstSmoke;
    }

    public static IEnumerable<Start> Starts()
    {
        foreach (var p in ShipPlaces)
            foreach (bool damp in new[] { false, true })
                foreach (var w in new[] { Weather.Calm, Weather.FreshWind })
                    yield return new Start(p, damp, w);
    }

    public static IEnumerable<Start> RainStarts() => ShipPlaces.Select(p => new Start(p, false, Weather.Rain));

    static int Nearest(Patches set, System.Func<int, bool> which, Vector3 to) =>
        Enumerable.Range(0, set.Count).Where(which).OrderBy(i => (set.PlaceOf(i) - to).sqrMagnitude).ThenBy(i => i).First();

    static Patches.Skin Named(Patches set, string name) => set.Skins.First(s => s.name == name);

    static bool On(Patches set, int i, string skin) => skin == null || set.SkinOf(i).name == skin;

    public static Fate Burn(Craft craft, Start start, int fighters = 0, float fightFrom = 0f, int litAtOnce = 0, PatchRules rules = null)
    {
        var set = craft.make();
        if (rules != null) set.Rules = rules;
        var harm = new BoatFire(craft.design, set, null, null);
        var sea = BoatFire.StillSea(craft.Level, 0f);
        harm.weather.SoakUnder(sea, 0f);
        var fate = new Fate { craft = craft.name, start = start, fighters = fighters, fightFrom = fightFrom, litAtOnce = litAtOnce };
        for (int i = 0; i < set.Count; i++)
        {
            if (!set.CouldCatch(i)) continue;
            fate.above++;
            if (start.damp) set.Wet(i, Wetness.Damp);
        }
        int held = -1;
        if (litAtOnce > 0)
            foreach (int i in Enumerable.Range(0, set.Count).Where(set.CouldCatch).OrderBy(i => (set.PlaceOf(i) - craft.deck).sqrMagnitude).ThenBy(i => i).Take(litAtOnce)) set.Light(i);
        else
            switch (start.place)
            {
                case Place.Galley:
                    harm.fire.LightCookingFire(Galley);
                    harm.fire.Roll(set.Rules[PatchRule.SpillRoll] + 5f);
                    break;
                case Place.TorchOnDeck:
                    held = Nearest(set, i => set.CouldCatch(i) && On(set, i, craft.deckSkin), craft.deck);
                    break;
                case Place.LanternBelow:
                    harm.fire.DropLantern(set.PlaceOf(Nearest(set, i => On(set, i, "lower deck"), Below)));
                    break;
                case Place.LanternOnDeck:
                    harm.fire.DropLantern(set.PlaceOf(Nearest(set, set.CouldCatch, craft.deck)));
                    break;
                case Place.Wall:
                    var wall = set.Skins.First(s => s.name.StartsWith("the stern room's wall"));
                    held = wall.At(wall.cols / 2, 0);
                    break;
                case Place.Masthead:
                    var mast = Named(set, ShipPlan.MainMast.name);
                    harm.fire.Strike(set.PlaceOf(Enumerable.Range(mast.first, mast.Count).OrderByDescending(i => set.PlaceOf(i).y).First()));
                    break;
                case Place.Sail:
                    var course = Named(set, ShipPlan.MainMast.name + ", the course");
                    held = course.At(course.cols / 2, 0);
                    break;
            }
        float rain = start.weather == Weather.Rain ? 1f : 0f, sun = start.weather == Weather.Rain ? 0f : Sun, wind = start.weather == Weather.Calm ? 0f : Fresh;
        int tenth = Mathf.CeilToInt(fate.above * 0.1f), half = Mathf.CeilToInt(fate.above * 0.5f), most = Mathf.CeilToInt(fate.above * MostShare);
        int heldSteps = Mathf.RoundToInt(TorchBurns / set.StepSeconds), steps = Mathf.RoundToInt((fighters > 0 ? FoughtLongest : Longest) / set.StepSeconds);
        int every = Mathf.RoundToInt(BucketEvery / set.StepSeconds), after = Mathf.RoundToInt(fightFrom / set.StepSeconds), from = int.MaxValue, lost = Mathf.CeilToInt(fate.above * craft.lostShare);
        for (int s = 0; s < steps; s++)
        {
            bool fighting = fighters > 0 && s >= from;
            if (held >= 0 && s < heldSteps && !fighting) harm.fire.HoldFlame(held);
            harm.Step(new PatchAir(rain, sun, Vector3.right * wind), 0f, sea, 0f);
            float t = harm.Seconds;
            if (float.IsNaN(fate.firstSmoke) && harm.FirstSmoke >= 0.0) fate.firstSmoke = (float)harm.FirstSmoke;
            if (set.BurningCount > 0 && float.IsNaN(fate.firstFlame))
            {
                fate.firstFlame = t;
                from = s + after;
            }
            if (float.IsNaN(fate.squareMetre) && set.BurningCount > 0 && BurningArea(set) > 1f) fate.squareMetre = t;
            if (fighting)
                for (int f = 0; f < fighters; f++)
                {
                    if ((s - from + 1 + f * every / fighters) % every != 0) continue;
                    int target = Worst(set);
                    if (target < 0) break;
                    harm.weather.Bucket(set.PlaceOf(target));
                    fate.buckets++;
                }
            bool quiet = set.BurningCount == 0 && harm.fire.Pools == 0 && (held < 0 || s >= heldSteps || fighting);
            if (s % 4 == 3 || quiet)
            {
                int caught = set.CountOf(set.Caught);
                if (float.IsNaN(fate.tenth) && caught >= tenth) fate.tenth = t;
                if (float.IsNaN(fate.half) && caught >= half) fate.half = t;
                if (float.IsNaN(fate.most) && caught >= most) fate.most = t;
                if (!float.IsNaN(fate.most) || fighters > 0 && caught >= lost) break;
            }
            if (quiet && !float.IsNaN(fate.firstFlame) && (fighters == 0 || fighting))
            {
                if (fighting) fate.putOut = t;
                break;
            }
        }
        fate.caught = set.CountOf(set.Caught);
        fate.ended = harm.Seconds;
        return fate;
    }

    static int Worst(Patches set)
    {
        var burning = new List<int>();
        for (int i = 0; i < set.Count; i++)
            if (set.Burning(i)) burning.Add(i);
        float reach2 = set.Rules[PatchRule.BucketReach] * set.Rules[PatchRule.BucketReach];
        int best = -1, most = 0;
        foreach (int i in burning)
        {
            int n = 0;
            var p = set.PlaceOf(i);
            foreach (int j in burning)
                if ((set.PlaceOf(j) - p).sqrMagnitude <= reach2) n++;
            if (n > most)
            {
                most = n;
                best = i;
            }
        }
        return best;
    }

    static float BurningArea(Patches set)
    {
        float a = 0f;
        for (int i = 0; i < set.Count; i++)
            if (set.Burning(i)) a += set.SizeOf(i) * set.SizeOf(i);
        return a;
    }

    static T[] InParallel<T>(int n, System.Func<int, T> run)
    {
        var all = new T[n];
        var options = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = System.Environment.ProcessorCount };
        System.Threading.Tasks.Parallel.For(0, n, options, i => all[i] = run(i));
        return all;
    }

    public static List<Fate> Table(Craft craft, IEnumerable<Start> which, PatchRules rules = null)
    {
        var starts = which.ToArray();
        return InParallel(starts.Length, i => Burn(craft, starts[i], rules: rules)).ToList();
    }

    public static string M(float s) => float.IsNaN(s) || float.IsInfinity(s) ? "never" : s < 60f ? $"{s:0} s" : $"{s / 60f:0.0} min";

    public static float Never(float s) => float.IsNaN(s) ? float.PositiveInfinity : s;

    public static float Middle(IEnumerable<float> times)
    {
        var t = times.Select(Never).OrderBy(x => x).ToList();
        int n = t.Count;
        return n % 2 == 1 ? t[n / 2] : (t[n / 2 - 1] + t[n / 2]) * 0.5f;
    }

    public static string Said(List<Fate> fates) =>
        $"{fates[0].craft}, nobody fighting, {fates.Count} starts: the middle start a tenth {M(Middle(fates.Select(f => f.tenth)))}, half {M(Middle(fates.Select(f => f.half)))}, most {M(Middle(fates.Select(f => f.most)))}; the first most at {M(fates.Min(f => Never(f.most)))}; most in {fates.Count(f => !float.IsNaN(f.most))} of {fates.Count}";

    public static void Print(List<Fate> fates)
    {
        TestContext.Out?.WriteLine($"{fates[0].craft}, nobody fighting, {Longest / 60f:0} minutes at most; {fates[0].above} of her patches above the sea; a torch burns {TorchBurns:0} s where it lies or is held; sun {Sun} (none in rain), a fresh wind {Fresh:0} m/s; most is {MostShare:P0}");
        TestContext.Out?.WriteLine("| the start | first smoke | first flame | a square metre burning | smoke ahead of it | a tenth caught | half | most | caught at the end |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var f in fates)
            TestContext.Out?.WriteLine($"| {f.start.Name} | {M(f.firstSmoke)} | {M(f.firstFlame)} | {M(f.squareMetre)} | {M(f.SmokeAheadOfASquareMetre)} | {M(f.tenth)} | {M(f.half)} | {M(f.most)} | {f.caught} by {M(f.ended)} |");
        TestContext.Out?.WriteLine(Said(fates));
    }

    static readonly Dictionary<string, List<Fate>> Ran = new();

    static List<Fate> Once(string key, System.Func<List<Fate>> run)
    {
        lock (Ran)
        {
            if (!Ran.TryGetValue(key, out var f)) Ran[key] = f = run();
            return f;
        }
    }

    public static List<Fate> Left => Once("left", () => Table(Ship, Starts()));
    public static List<Fate> Rained => Once("rain", () => Table(Ship, RainStarts()));

    static Fate Of(List<Fate> fates, Place p, bool damp, Weather w) => fates.First(f => f.start.place == p && f.start.damp == damp && f.start.weather == w);

    [Test]
    public void TheTableOfTwentyFourStartsAndTheSameInRain()
    {
        Print(Left);
        Print(Rained);
    }

    [Test]
    public void LeftAloneMostOfHerBurnsInAboutTenMinutesAndNeverInTheFirstFour()
    {
        var f = Left;
        string said = Said(f);
        Assert.AreEqual(24, f.Count);
        Assert.Greater(f.Count(x => !float.IsNaN(x.most)), f.Count / 2, said);
        Assert.That(Middle(f.Select(x => x.most)), Is.InRange(LostFrom, LostBy), said);
        Assert.IsFalse(f.Any(x => Never(x.most) < NoneBefore), said);
    }

    [Test]
    public void DampWoodAndRainSlowIt()
    {
        var f = Left;
        foreach (var p in ShipPlaces)
            foreach (var w in new[] { Weather.Calm, Weather.FreshWind })
            {
                Fate dry = Of(f, p, false, w), damp = Of(f, p, true, w);
                Assert.Greater(Never(damp.most), Never(dry.most), $"{damp.start.Name}: {M(damp.most)} against dry {M(dry.most)}");
                Assert.GreaterOrEqual(Never(damp.tenth), Never(dry.tenth), damp.start.Name);
            }
        foreach (var p in ShipPlaces)
        {
            Fate dry = Of(f, p, false, Weather.FreshWind), wet = Of(Rained, p, false, Weather.Rain);
            Assert.IsTrue(float.IsNaN(wet.half), $"{wet.start.Name}: half by {M(wet.half)}");
            Assert.GreaterOrEqual(Never(wet.tenth), Never(dry.tenth), wet.start.Name);
        }
    }

    [Test]
    public void WhereItStartsInWoodSmokeIsSeenAMinuteBeforeASquareMetreBurns()
    {
        foreach (var x in Left.Where(x => WoodPlaces.Contains(x.start.place)))
            Assert.GreaterOrEqual(x.SmokeAheadOfASquareMetre, SmokeAhead, $"{x.start.Name}: smoke at {M(x.firstSmoke)}, a square metre at {M(x.squareMetre)}");
        foreach (var x in Left.Where(x => !WoodPlaces.Contains(x.start.place)))
            TestContext.Out?.WriteLine($"{x.start.Name}: smoke at {M(x.firstSmoke)}, a square metre at {M(x.squareMetre)}");
    }

    public static readonly int[] Sizes = { 1, 2, 4, 8, 12, 16, 24, 32, 48, 64, 96, 128, 192, 256 };

    public static List<Fate> Largest(int fighters) => Once($"largest {fighters}", () =>
        InParallel(Sizes.Length, k => Burn(Ship, new Start(Place.TorchOnDeck, false, Weather.Calm), fighters, 0f, Sizes[k])).ToList());

    public static List<Fate> Late(Place p, int fighters) => Once($"late {p} {fighters}", () =>
    {
        int n = Mathf.RoundToInt(LatestTried / LateStep) + 1;
        return InParallel(n, k => Burn(Ship, new Start(p, false, Weather.Calm), fighters, BucketEvery + k * LateStep)).ToList();
    });

    public static int LargestBeaten(List<Fate> f) => f.TakeWhile(x => x.PutOut).Select(x => x.litAtOnce).DefaultIfEmpty(0).Last();

    public static float LatestStart(List<Fate> f) => f.TakeWhile(x => x.PutOut).Select(x => x.fightFrom).DefaultIfEmpty(float.NaN).Last();

    [Test]
    public void FoughtByOneAndByTwoWithBucketsFromTheSea()
    {
        TestContext.Out?.WriteLine($"the ship, dry wood, a calm; each crew a bucket from the sea every {BucketEvery:0} s (lowered over the side on its line, hauled 2.3 m, carried and thrown: X14's and X16's round trip), soaking {Ship.make().Rules[PatchRule.BucketReach]:0.0} m round where it lands (about 12 deck patches), thrown where it soaks the most burning patches; lost when a tenth of her has caught (half of a small boat) or after {FoughtLongest / 60f:0} minutes; the fight begins a round trip after the first flame, or later as the table says");
        TestContext.Out?.WriteLine("| crew | the fire lit at once on the main deck | put out or lost | after | buckets | patches caught |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|");
        foreach (int crew in new[] { 1, 2 })
            foreach (var x in Largest(crew))
                TestContext.Out?.WriteLine($"| {crew} | {x.litAtOnce} patches ({x.litAtOnce * 0.0625f:0.##} m2) | {(x.PutOut ? "put out" : "lost")} | {M(x.PutOut ? x.putOut : x.ended)} | {x.buckets} | {x.caught} |");
        TestContext.Out?.WriteLine("| crew | the start | the first flame | the fight begins after it | put out or lost | at | buckets | patches caught |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|---|---|");
        var latest = new Dictionary<(Place, int), float>();
        foreach (var p in WoodPlaces)
            foreach (int crew in new[] { 1, 2 })
            {
                var f = Late(p, crew);
                latest[(p, crew)] = LatestStart(f);
                foreach (var x in f.TakeWhile(x => x.PutOut).Concat(f.SkipWhile(x => x.PutOut).Take(1)))
                    TestContext.Out?.WriteLine($"| {crew} | {Places[(int)p]} | {M(x.firstFlame)} | {M(x.fightFrom)} | {(x.PutOut ? "put out" : "lost")} | {M(x.PutOut ? x.putOut : x.ended)} | {x.buckets} | {x.caught} |");
            }
        int one = LargestBeaten(Largest(1)), two = LargestBeaten(Largest(2));
        TestContext.Out?.WriteLine($"the largest fire beaten: one {one} patches, two {two}; the latest start that wins: {string.Join("; ", latest.Select(kv => $"{Places[(int)kv.Key.Item1]} {kv.Key.Item2}: {M(kv.Value)}"))}");
        Assert.GreaterOrEqual(one, 4, "one beats a fire just lit");
        Assert.Greater(two, one, "two beat a larger one than one does");
        foreach (var p in WoodPlaces)
        {
            Assert.GreaterOrEqual(latest[(p, 1)], 0f, $"{Places[(int)p]}: one beats it begun at once");
            Assert.Greater(latest[(p, 2)], latest[(p, 1)], $"{Places[(int)p]}: two may start later than one");
        }
    }

    [Test]
    public void TheRaftAndTheVillageCanoeByTheSameNumbers()
    {
        var starts = new[] { Place.TorchOnDeck, Place.LanternOnDeck }.SelectMany(p => new[] { false, true }.SelectMany(d => new[] { Weather.Calm, Weather.FreshWind }.Select(w => new Start(p, d, w)))).ToList();
        foreach (var craft in new[] { Raft, Canoe })
        {
            var f = Once($"small {craft.name}", () => Table(craft, starts));
            Print(f);
            var fought = Burn(craft, new Start(Place.LanternOnDeck, false, Weather.Calm), 1, 30f);
            TestContext.Out?.WriteLine($"{craft.name}, a lantern dropped amidships, dry, a calm, one with a bucket from 30 s after the first flame: {(fought.PutOut ? $"put out at {M(fought.putOut)}" : $"lost at {M(fought.ended)}")}, {fought.buckets} buckets, {fought.caught} of {fought.above} caught");
            Assert.IsFalse(f.Any(x => Never(x.most) < 60f), Said(f));
            Assert.IsTrue(fought.PutOut, $"{craft.name}: one with a bucket from 30 s after the first flame saves her");
        }
    }
}
