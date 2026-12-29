using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What fire does to a boat (X16): nothing burning harms nothing; no harm sooner than harmAfter after its patch first smoked; a hull's burnt-through patch is a hole through Bilge.HoledBy only while the sea is over it; a mast burnt through all round splits as the lightning's does; and the tables: a fire left alone at the foot of the ship's main mast in a calm and in a sea that rolls her, the same fought by two with buckets from the second minute (and from the tenth second), the raft and the village canoe with a lantern dropped amidships: the minutes to the first smoke, the sail losing a tenth and a half of its pull, the mast down, the first leak and her end (awash, not removed).
public class BoatFireTests
{
    public const float Sun = 0.5f, Wind = 4f, Rolling = 10f, RollPeriod = 12f, BucketEvery = 8f, FightFrom = 60f, MostSeconds = 4f * 3600f;

    public sealed class Run
    {
        public string boat, how, sea;
        public float firstSmoke = float.NaN, firstFlame = float.NaN, sailTenthAndHalf = float.NaN, mastDown = float.NaN, firstLeak = float.NaN, awash = float.NaN, fireOut = float.NaN, ended;
        public float sailLost, water, hold;
        public int caught, hullBurnt, holes, mostLeaks, buckets, patches;
        public bool mastFell, swamped;
    }

    public static HullWater WaterOf(BoatDesign d)
    {
        var (verts, tris) = HullPlan.Shell(d);
        float min = float.MaxValue, max = float.MinValue;
        foreach (var v in verts)
        {
            min = Mathf.Min(min, v.z);
            max = Mathf.Max(max, v.z);
        }
        var w = new HullWater { waterlineLength = d.WaterlineLength, dragMass = d.mass };
        w.Load(verts.ToArray(), tris.ToArray(), max - min);
        return w;
    }

    public static float Heel(float t, float each) => each * Mathf.Sin(2f * Mathf.PI * t / RollPeriod);

    public sealed class Afloat
    {
        public readonly BoatDesign design;
        public readonly HullWater hull;
        public readonly PlainBody body;
        public readonly BoatStep step;
        public readonly BoatFire harm;
        public Bilge Bilge => step.Bilge;
        float level, levelAt = -1f;

        public Afloat(BoatDesign d, Patches set)
        {
            design = d;
            hull = WaterOf(d);
            body = new PlainBody { mass = d.mass };
            step = new BoatStep(d, d.sailArea, hull, new List<ICrew>(), body, p => 0f, xz => -1000f, p => Vector3.zero);
            harm = new BoatFire(d, set, step.Bilge, step.Sails);
        }

        public float Level
        {
            get
            {
                if (levelAt < 0f || Mathf.Abs(Bilge.Water - levelAt) >= Mathf.Max(0.005f, Bilge.Hold / 400f))
                {
                    levelAt = Bilge.Water;
                    level = -hull.Afloat(design.mass + Bilge.Mass);
                }
                return level;
            }
        }
    }

    public static Run Burn(string boat, Patches set, BoatDesign d, Vector3 lantern, int mast, int fighters, float rollEach, float fightFrom = FightFrom, float most = MostSeconds)
    {
        var a = new Afloat(d, set);
        var harm = a.harm;
        var bilge = a.Bilge;
        float spray = rollEach > 0f ? -1f : 0f;
        var run = new Run
        {
            boat = boat,
            sea = rollEach > 0f ? $"rolling {rollEach:0} degrees" : "a calm",
            how = fighters == 0 ? "left alone" : $"two with buckets from {(fightFrom >= 60f ? $"{fightFrom / 60f:0} min" : $"{fightFrom:0} s")}",
            hold = bilge.Hold,
            patches = set.Count,
        };
        harm.fire.DropLantern(lantern);
        float t = 0f;
        int every = Mathf.RoundToInt(BucketEvery / set.StepSeconds), k = 0;
        while (t < most)
        {
            float heel = Heel(t, rollEach);
            var sea = BoatFire.StillSea(a.Level, heel);
            bool quiet = !float.IsNaN(run.fireOut) && t - run.fireOut > harm.HarmAfter;
            if (quiet) harm.Harm(sea);
            else harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), heel, sea, spray);
            bilge.Step(a.body, a.hull, set.StepSeconds);
            t += set.StepSeconds;
            k++;
            if (!quiet)
            {
                if (set.BurningCount == 0 && harm.fire.Pools == 0) run.fireOut = float.IsNaN(run.fireOut) ? t : run.fireOut;
                else run.fireOut = float.NaN;
                if (fighters > 0 && t >= fightFrom && set.BurningCount > 0)
                    for (int f = 0; f < fighters; f++)
                    {
                        if ((k + f * every / fighters) % every != 0) continue;
                        int target = Nearest(set, lantern);
                        if (target < 0) break;
                        harm.weather.Bucket(set.PlaceOf(target));
                        run.buckets++;
                    }
            }
            if (float.IsNaN(run.firstSmoke) && harm.FirstSmoke >= 0.0) run.firstSmoke = (float)harm.FirstSmoke;
            if (float.IsNaN(run.firstFlame) && set.CountOf(set.Caught) > 0) run.firstFlame = t;
            if (float.IsNaN(run.sailTenthAndHalf) && harm.SailLost(mast) >= 0.15f) run.sailTenthAndHalf = t;
            if (float.IsNaN(run.mastDown) && harm.MastDown(mast)) run.mastDown = t;
            if (float.IsNaN(run.firstLeak) && harm.Leaks > 0) run.firstLeak = t;
            run.mostLeaks = Mathf.Max(run.mostLeaks, harm.Leaks);
            if (bilge.Swamped)
            {
                run.awash = t;
                break;
            }
            if (quiet && (harm.Holes == 0 || bilge.Hold <= 0f || rollEach <= 0f && harm.Leaks == 0)) break;
        }
        run.ended = t;
        run.sailLost = harm.SailLost(mast);
        run.mastFell = harm.MastDown(mast);
        run.water = bilge.Water;
        run.swamped = bilge.Swamped;
        run.caught = set.CountOf(set.Caught);
        run.hullBurnt = harm.HullBurnt;
        run.holes = harm.Holes;
        return run;
    }

    static int Nearest(Patches set, Vector3 to)
    {
        int best = -1;
        float most = float.MaxValue;
        for (int i = 0; i < set.Count; i++)
        {
            if (!set.Burning(i)) continue;
            float d = (set.PlaceOf(i) - to).sqrMagnitude;
            if (d < most)
            {
                most = d;
                best = i;
            }
        }
        return best;
    }

    public static Vector3 MainMastFoot => new Vector3(0f, ShipPlan.MainDeck, ShipPlan.MainMast.z + ShipPlan.MainMast.diameter * 0.5f + 0.15f);

    static string M(float s) => float.IsNaN(s) ? "never" : s < 60f ? $"{s:0} s" : $"{s / 60f:0.0} min";

    static void Line(Run r) =>
        TestContext.Out?.WriteLine($"| {r.boat} | {r.sea} | {r.how} | {M(r.firstSmoke)} | {M(r.firstFlame)} | {M(r.sailTenthAndHalf)} | {M(r.mastDown)} | {M(r.firstLeak)} | {(r.swamped ? M(r.awash) : r.hold <= 0f ? "holds no water" : $"afloat at {M(r.ended)}")} | {r.sailLost:P0} | {r.caught} of {r.patches} | {r.hullBurnt} ({r.mostLeaks} under at most) | {r.water:0.0} of {r.hold:0.0} m3 | {r.buckets} |");

    static void Head()
    {
        TestContext.Out?.WriteLine($"a lantern dropped; no one bailing; sun {Sun}, a {Wind} m/s breeze; a calm (no spray), or a sea rolling her {Rolling} degrees each way every {RollPeriod} s (its spray the file's); a harm no sooner than {PatchRules.Default[PatchRule.HarmAfter]:0} s after its patch first smoked; a hull's hole under the sea lets in {Bilge.HoledBy(BoatFire.HoleIsABlowOf):0.0} L/s (Bilge.HoledBy of a {BoatFire.HoleIsABlowOf:0} m/s blow); each fighter a bucket every {BucketEvery:0} s at the burning patch nearest where it began; {MostSeconds / 3600f:0} hours at most");
        TestContext.Out?.WriteLine("| the boat | the sea | the fire | first smoke | first flame | the sail a tenth and a half gone | the mast down | the first leak | her end | the sail lost | patches caught | hull patches burnt through | water in her | buckets |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
    }

    [Test]
    public void NothingBurningHarmsNothing()
    {
        var a = new Afloat(BoatDesign.Ship, BoatPatches.Ship());
        var areas = a.step.Sails.Select(s => s.area).ToArray();
        for (int s = 0; s < 4 * 60; s++)
        {
            a.harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), Heel(s * 0.25f, Rolling), BoatFire.StillSea(a.Level, Heel(s * 0.25f, Rolling)));
            a.Bilge.Step(a.body, a.hull, 0.25f);
        }
        Assert.AreEqual(-1.0, a.harm.FirstSmoke, "no smoke");
        Assert.AreEqual(0f, a.Bilge.holed, "no hole");
        Assert.AreEqual(0f, a.Bilge.Water, "no water");
        for (int m = 0; m < areas.Length; m++)
        {
            Assert.AreEqual(areas[m], a.step.Sails[m].area, "the sail whole");
            Assert.IsFalse(a.harm.MastDown(m), "the mast stands");
            Assert.IsFalse(a.step.Sails[m].Split);
        }
    }

    static Patches.Skin Skin(Patches set, BoatPatches.Part part) => set.Skins.First(s => BoatPatches.RoleOf(s).part == part);

    [Test]
    public void NoHarmComesSoonerThanHarmAfterSinceItsPatchFirstSmoked()
    {
        foreach (float after in new[] { 60f, 150f })
        {
            var set = BoatPatches.Raft();
            set.Rules = set.Rules.With(PatchRule.HarmAfter, after);
            var a = new Afloat(BoatDesign.Raft, set);
            var sail = Skin(set, BoatPatches.Part.Sail);
            float whole = a.step.Sail.area, lost = float.NaN, burnt = float.NaN;
            for (int i = sail.first; i < sail.End; i++) set.Light(i);
            for (int s = 0; s < 4 * 300 && float.IsNaN(lost); s++)
            {
                a.harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), 0f, BoatFire.StillSea(a.Level, 0f), 0f);
                if (float.IsNaN(burnt) && set.CountOf(set.BurntThrough, sail) == sail.Count) burnt = a.harm.Seconds;
                if (a.step.Sail.area < whole) lost = a.harm.Seconds;
            }
            TestContext.Out?.WriteLine($"harmAfter {after:0} s: the raft's sail lit all over at 0 s, burnt through at {burnt:0.##} s, its pull lost at {lost:0.##} s");
            Assert.Less(burnt, after, "canvas burns through well before");
            Assert.GreaterOrEqual(lost, after, "no sooner than harmAfter");
            Assert.Less(lost, after + 1f);
            Assert.AreEqual(0f, a.step.Sail.area, "the sail burnt through pulls nothing");
            Assert.AreEqual(1f, a.harm.SailLost(0));
        }
    }

    [Test]
    public void AHullPatchBurntThroughLeaksByHoledByOnlyWhileTheSeaIsOverIt()
    {
        var set = BoatPatches.Dugout();
        var d = BoatDesign.Canoe;
        var a = new Afloat(d, set);
        a.Bilge.holed = 2f;
        var side = Skin(set, BoatPatches.Part.Hull);
        int top = Enumerable.Range(side.first, side.Count).Where(i => Mathf.Abs(set.PlaceOf(i).z) < 0.3f).OrderByDescending(i => set.PlaceOf(i).y).First();
        for (int i = 0; i < set.Count; i++)
            if (i != top) set.Wet(i, Wetness.Soaked);
        set.Light(top);
        var calm = BoatFire.StillSea(a.Level, 0f);
        for (int s = 0; s < 4 * 120; s++) a.harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), 0f, calm, 0f);
        var p = set.PlaceOf(top);
        TestContext.Out?.WriteLine($"the dugout's top strake amidships at {p}, the calm sea at {a.Level:0.00}: burnt through {set.BurntThrough(top)}, {a.harm.Holes} holes, {a.harm.Leaks} under, holed {a.Bilge.holed:0.0} L/s");
        Assert.IsTrue(a.harm.Harms(top), "burnt through and past harmAfter");
        Assert.AreEqual(1, a.harm.Holes, "the one lit, its neighbours soaked");
        Assert.AreEqual(0, a.harm.Leaks, "above the sea: no leak");
        Assert.AreEqual(2f, a.Bilge.holed, 1e-5f, "the reef's hole as it was");
        float under = Mathf.Atan2(p.y - a.Level + 0.05f, Mathf.Abs(p.x)) * Mathf.Rad2Deg * Mathf.Sign(p.x);
        a.harm.Harm(BoatFire.StillSea(a.Level, under));
        TestContext.Out?.WriteLine($"heeled {under:0.0} degrees: {a.harm.Leaks} under, holed {a.Bilge.holed:0.0} L/s");
        Assert.AreEqual(1, a.harm.Leaks);
        float share = BoatFire.UnderShare(p, set.SizeOf(top), BoatFire.StillSea(a.Level, under));
        Assert.AreEqual(0.7f, share, 0.02f, "0.05 m over its middle: seven tenths of it under");
        Assert.AreEqual(2f + share * Bilge.HoledBy(BoatFire.HoleIsABlowOf), a.Bilge.holed, 1e-4f, "a hole under the sea as a blow's by its share under, beside the reef's");
        a.harm.Harm(calm);
        Assert.AreEqual(2f, a.Bilge.holed, 1e-4f, "up out of the sea it lets in nothing again");
    }

    [Test]
    public void ABurntHoleUnderTheSeaLeaksAgainAfterHerBilgeIsEmptiedAsALoadEmptiesIt()
    {
        var set = BoatPatches.Dugout();
        var a = new Afloat(BoatDesign.Canoe, set);
        var side = Skin(set, BoatPatches.Part.Hull);
        int top = Enumerable.Range(side.first, side.Count).Where(i => Mathf.Abs(set.PlaceOf(i).z) < 0.3f).OrderByDescending(i => set.PlaceOf(i).y).First();
        for (int i = 0; i < set.Count; i++)
            if (i != top) set.Wet(i, Wetness.Soaked);
        set.Light(top);
        var calm = BoatFire.StillSea(a.Level, 0f);
        for (int s = 0; s < 4 * 120; s++) a.harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), 0f, calm, 0f);
        var p = set.PlaceOf(top);
        float under = Mathf.Atan2(p.y - a.Level + 0.05f, Mathf.Abs(p.x)) * Mathf.Rad2Deg * Mathf.Sign(p.x);
        var heeled = BoatFire.StillSea(a.Level, under);
        a.harm.Harm(heeled);
        float leak = a.Bilge.holed;
        Assert.That(leak, Is.GreaterThan(0f), "burnt through under the sea, she leaks");
        a.Bilge.Empty();
        a.harm.Harm(heeled);
        TestContext.Out?.WriteLine($"holed {leak:0.00} L/s, emptied as a load empties her, then {a.Bilge.holed:0.00} L/s");
        Assert.AreEqual(leak, a.Bilge.holed, 1e-4f, "the hole is still there after her bilge is emptied, so it still lets the sea in");
    }

    [Test]
    public void AMastBurntThroughAllRoundFailsAsTheLightningsSplitMastDoes()
    {
        var set = BoatPatches.Raft();
        var a = new Afloat(BoatDesign.Raft, set);
        var mast = Skin(set, BoatPatches.Part.Mast);
        int foot = mast.At(0, 0);
        set.Light(foot);
        float down = float.NaN, burnt = float.NaN;
        for (int s = 0; s < 4 * 1500 && float.IsNaN(down); s++)
        {
            a.harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), 0f, BoatFire.StillSea(a.Level, 0f), 0f);
            if (float.IsNaN(burnt) && set.BurntThrough(foot)) burnt = a.harm.Seconds;
            if (a.harm.MastDown(0)) down = a.harm.Seconds;
        }
        TestContext.Out?.WriteLine($"the raft's mast lit at its foot: burnt through at {burnt:0.##} s, down at {down:0.##} s; the sail split {a.step.Sail.Split}, its area {a.step.Sail.area}");
        Assert.IsFalse(float.IsNaN(down), "it falls");
        Assert.IsTrue(a.step.Sail.Split, "as the lightning's split mast");
        Assert.AreEqual(0f, a.step.Sail.area);
    }

    [Test]
    public void AGuestsCopyWatchingAndRiggingAloneSeesTheMastFallAsTheKeepersDoesAndLeaksNothing()
    {
        var set = BoatPatches.Raft();
        var a = new Afloat(BoatDesign.Raft, set);
        var guest = new FireHarm(set, null, 1);
        var mast = Skin(set, BoatPatches.Part.Mast);
        set.Light(mast.At(0, 0));
        float keeperDown = float.NaN, guestDown = float.NaN;
        for (int s = 0; s < 4 * 1500 && (float.IsNaN(keeperDown) || float.IsNaN(guestDown)); s++)
        {
            a.harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), 0f, BoatFire.StillSea(a.Level, 0f), 0f);
            guest.Watch();
            guest.Rig();
            if (float.IsNaN(keeperDown) && a.harm.MastDown(0)) keeperDown = a.harm.Seconds;
            if (float.IsNaN(guestDown) && guest.MastDown(0)) guestDown = guest.Seconds;
        }
        Assert.IsFalse(float.IsNaN(guestDown), "the guest's mast falls");
        Assert.AreEqual(keeperDown, guestDown, "when the keeper's does");
        Assert.AreEqual(guestDown, (float)guest.MastFellAt(0), 1e-3f);
        Assert.AreEqual(0, guest.Holes);
        Assert.AreEqual(0f, guest.HoleLitres, "rigging alone puts no water in a bilge");
    }

    [Test]
    public void ABurntThroughDeckOpensOntoTheDeckBelowOrHerHoldNeverTheSea()
    {
        var set = BoatPatches.Ship();
        var harm = new BoatFire(BoatDesign.Ship, set, null, null);
        var at = new Vector3(1.5f, ShipPlan.MainDeck, -4f);
        var main = set.Skins.First(s => s.name == "main deck");
        var lit = Enumerable.Range(main.first, main.Count).OrderBy(i => (set.PlaceOf(i) - at).sqrMagnitude).Take(12).ToList();
        for (int i = 0; i < set.Count; i++)
            if (!lit.Contains(i)) set.Wet(i, Wetness.Soaked);
        foreach (int i in lit) set.Light(i);
        var sea = BoatFire.StillSea(-3f, 0f);
        for (int s = 0; s < 4 * 600 && !lit.All(harm.Harms); s++) harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), 0f, sea, 0f);
        int middle = lit[0], below = harm.Beneath(middle);
        TestContext.Out?.WriteLine($"a disc of {lit.Count} main deck patches burnt through by {harm.Seconds:0} s: under its middle {(below < 0 ? "nothing" : set.SkinOf(below).name)}; a thing 0.3 m across drops {harm.Drops(set.PlaceOf(middle), 0.3f)}, 1.5 m across {harm.Drops(set.PlaceOf(middle), 1.5f)}");
        Assert.IsTrue(lit.All(harm.Harms), "burnt through and past harmAfter");
        Assert.AreEqual("lower deck", set.SkinOf(below).name, "the deck below");
        Assert.IsTrue(harm.Drops(set.PlaceOf(middle), 0.3f), "a small thing drops through");
        Assert.IsFalse(harm.Drops(set.PlaceOf(middle), 1.5f), "a thing wider than the hole stays");
        Assert.IsFalse(harm.Drops(set.PlaceOf(main.first + main.Count / 2), 0.3f), "where the deck is whole");
        foreach (var skin in set.Skins.Where(s => harm.IsFloor(s.first)))
            for (int i = skin.first; i < skin.End; i += 7)
            {
                int j = harm.Beneath(i);
                Assert.GreaterOrEqual(j, 0, $"{skin.name} at {set.PlaceOf(i)}: something under it, never the sea");
                if (skin.name == "lower deck") Assert.AreEqual(BoatPatches.Part.Hull, BoatPatches.RoleOf(set.SkinOf(j)).part, "under the lower deck her hold's bottom");
            }
    }

    static (Afloat a, Patches set, Patches.Skin mast) StruckShip(Wetness mastIs)
    {
        var set = BoatPatches.Ship();
        var a = new Afloat(BoatDesign.Ship, set);
        var mast = MastLightning.MastSkin(set, 0);
        if (mastIs != Wetness.Dry)
            for (int i = mast.first; i < mast.End; i++) set.Wet(i, mastIs);
        return (a, set, mast);
    }

    static void StepFor(Afloat a, float seconds)
    {
        var calm = BoatFire.StillSea(a.Level, 0f);
        for (int s = 0; s < Mathf.RoundToInt(seconds * 4f); s++) a.harm.Step(new PatchAir(0f, Sun, Vector3.right * Wind), 0f, calm, 0f);
    }

    static int AboveTheDeck(Patches set, Patches.Skin mast) => Enumerable.Range(0, mast.rows).Count(r => set.PlaceOf(mast.At(0, r)).y >= ShipPlan.MainDeck);

    static IEnumerable<int> TopRows(Patches.Skin mast, int rows) => Enumerable.Range(0, mast.cols).SelectMany(c => Enumerable.Range(mast.rows - rows, rows).Select(r => mast.At(c, r))).Where(i => i >= 0);

    [Test]
    public void ADryMastStruckBurnsAtItsHead()
    {
        var (a, set, mast) = StruckShip(Wetness.Dry);
        var mark = MastLightning.Hit(a.harm.fire, BoatDesign.Ship, 0, Vector3.right);
        StepFor(a, 1f);
        int burning = set.CountOf(set.Burning, mast), head = TopRows(mast, 2).Count(set.Burning);
        TestContext.Out?.WriteLine($"the main mast dry, {mast.cols} patches round and {mast.rows} up: {mark.warmed} warmed on the path, {mark.heated} heated at the head, {mark.broken} burst; after 1 s {burning} burning, {head} of them in her top two rows");
        Assert.AreEqual(0, mark.broken, "dry wood does not burst");
        Assert.AreEqual(3 * AboveTheDeck(set, mast), mark.warmed, "its path three patches wide from the head to the deck, warmed");
        Assert.Greater(head, 0, "flame at the head at once");
        Assert.AreEqual(burning, head, "and only there: the path below is warmed, not caught");
        StepFor(a, 29f);
        TestContext.Out?.WriteLine($"after 30 s: {set.CountOf(set.Burning, mast)} burning, {set.CountOf(set.Smokes, mast)} smoking on the mast; {set.CountOf(set.Caught)} caught on the ship");
        Assert.IsFalse(a.harm.MastDown(0), "not yet down: a mast burns 8 minutes a patch");
    }

    [Test]
    public void ADampMastStruckSmokesThenBurstsAlongItsPathAndBurns()
    {
        var (a, set, mast) = StruckShip(Wetness.Damp);
        var mark = MastLightning.Hit(a.harm.fire, BoatDesign.Ship, 0, Vector3.right);
        TestContext.Out?.WriteLine($"the main mast damp: {mark.broken} patches burst on the path, {mark.topBroken} of the head all round, {mark.heated} heated at the head");
        Assert.AreEqual(3 * AboveTheDeck(set, mast), mark.broken, "every damp patch on its path to the deck bursts");
        Assert.AreEqual(0, mark.topBroken, "damp: the head stays on");
        Assert.IsFalse(mark.soaked);
        StepFor(a, 5f);
        int smoking = set.CountOf(set.Smokes, mast), burning = set.CountOf(set.Burning, mast);
        TestContext.Out?.WriteLine($"after 5 s {smoking} smoking, {burning} burning");
        Assert.AreEqual(0, burning, "held smoking while the heat drives the damp off");
        Assert.Greater(smoking, 0);
        float caught = float.NaN;
        for (int s = 0; s < 4 * 30 && float.IsNaN(caught); s++)
        {
            StepFor(a, 0.25f);
            if (set.CountOf(set.Burning, mast) > 0) caught = 5f + (s + 1) * 0.25f;
        }
        TestContext.Out?.WriteLine($"the head caught at {caught:0.00} s (mast timber's dampHolds {set.Rules.Of(PatchMaterial.MastTimber).dampHolds} s)");
        Assert.That(caught, Is.InRange(8f, 14f), "about mast timber's dampHolds after the strike");
        Assert.IsTrue(TopRows(mast, 2).Any(set.Burning), "at the head");
        Assert.IsFalse(Enumerable.Range(mast.first, mast.Count).Any(i => set.Broken(i) && set.Burning(i)), "a burst patch never burns");
    }

    [Test]
    public void ASoakedMastStruckBurstsWithNoFlameAndLosesItsTop()
    {
        var (a, set, mast) = StruckShip(Wetness.Soaked);
        var mark = MastLightning.Hit(a.harm.fire, BoatDesign.Ship, 0, Vector3.right);
        var top = TopRows(mast, 4).ToList();
        TestContext.Out?.WriteLine($"the main mast soaked: {mark.broken} patches burst, {mark.topBroken} of them in its top metre all round beside the path's");
        Assert.IsTrue(mark.soaked);
        Assert.IsTrue(top.All(set.Broken), "the top metre burst all round: the masthead blown off");
        Assert.AreEqual(4 * mast.cols, top.Count, "a metre of 25 cm rows");
        Assert.AreEqual(3 * AboveTheDeck(set, mast) + 4 * (mast.cols - 3), mark.broken, "the path to the deck, and the head all round");
        StepFor(a, 0.25f);
        TestContext.Out?.WriteLine($"a step on: the mast down {a.harm.MastDown(0)}, her main sail split {a.step.Sails[0].Split}");
        Assert.IsTrue(a.harm.MastDown(0), "a row broken all round fails it at once, as one burnt through");
        Assert.IsTrue(a.step.Sails[0].Split);
        StepFor(a, 120f);
        Assert.AreEqual(0, set.CountOf(set.Burning), "no flame: soaked wood never catches, it bursts");
        Assert.AreEqual(0, set.CountOf(set.BurntThrough));
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void AFireAtTheFootOfTheShipsMainMastLeftAloneAndFoughtByTwo()
    {
        Head();
        var fires = new[] { 0f, Rolling }.SelectMany(roll => new[] { (roll, fighters: 0, from: FightFrom), (roll, fighters: 2, from: FightFrom), (roll, fighters: 2, from: 10f) });
        foreach (var r in SideBySide.Each(fires, x => Burn("the ship", BoatPatches.Ship(), BoatDesign.Ship, MainMastFoot, 0, x.fighters, x.roll, x.from))) Line(r);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void TheRaftAndTheVillageCanoeWithALanternDroppedAmidships()
    {
        Head();
        var raft = BoatDesign.Raft;
        var canoe = BoatDesign.Canoe;
        var fires = new[] { 0f, Rolling }.SelectMany(roll => new System.Func<Run>[]
        {
            () => Burn("the raft", BoatPatches.Raft(), raft, Vector3.zero, 0, 0, roll),
            () => Burn("the village canoe (in her bottom)", BoatPatches.VillageCanoe(), canoe, new Vector3(0f, HullPlan.BottomAt(canoe, 0f) + 0.05f, 0f), 0, 0, roll),
            () => Burn("the village canoe (on her gunwale)", BoatPatches.VillageCanoe(), canoe, new Vector3(HullPlan.HalfWidth(canoe, 0f), 0f, 0f), 0, 0, roll),
        });
        foreach (var r in SideBySide.Runs(fires.ToArray())) Line(r);
    }
}
