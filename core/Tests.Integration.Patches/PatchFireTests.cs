using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What starts a fire and what puts it out (X14): each starter on a dry, a damp and a soaked deck; one sailor with a bucket against a fire of 1, 4 and 16 patches on the ship's deck; the cooking fire left burning and the roll that spills it, against the ship's roll in each sea; a thunderstorm's strike on the main mast with sail set, in heavy rain and in none; pitch burns soaked and takes two buckets; rain puts out a burning patch; smoke and glow come before the flame.
public class PatchFireTests
{
    const float Side = 3f, Size = 0.25f, BucketEvery = 8f;

    static Patches.Skin Named(Patches set, string name) => set.Skins.First(s => s.name == name);

    static string S(float t) => float.IsPositiveInfinity(t) ? "never" : $"{t:0.#} s";

    static (Patches set, PatchFire fire, Patches.Skin deck) Deck(Wetness w)
    {
        var set = new Patches();
        int n = Mathf.RoundToInt(Side / Size);
        var deck = set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, n, n);
        set.Finish();
        for (int i = 0; i < set.Count; i++) set.Wet(i, w);
        return (set, new PatchFire(new PatchWeather(set)), deck);
    }

    static float FirstBurns(Wetness w, string starter)
    {
        var (set, fire, deck) = Deck(w);
        int mid = deck.At(6, 6);
        var at = set.PlaceOf(mid);
        if (starter == "a lantern dropped") fire.DropLantern(at);
        else if (starter == "the cooking fire spilt")
        {
            fire.LightCookingFire(at);
            fire.Roll(30f);
        }
        else if (starter == "a pitch pot spilt alight") fire.SpillPitch(at, true);
        else if (starter == "a lightning strike") fire.Strike(at);
        for (int s = 0; s < 4 * 600; s++)
        {
            if (starter == "a torch held to it") fire.HoldFlame(mid);
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
            if (set.CountOf(set.Caught) > 0) return (float)set.Seconds;
        }
        return float.PositiveInfinity;
    }

    static readonly string[] Starters = { "a torch held to it", "a lantern dropped", "the cooking fire spilt", "a pitch pot spilt alight", "a lightning strike" };

    [Test]
    public void EachStarterOnADryADampAndASoakedDeck()
    {
        TestContext.Out?.WriteLine($"X11's {Side:0} m deck of plank, each starter at its middle, no sun or wind, ten minutes at most: seconds until the first patch burns");
        TestContext.Out?.WriteLine("| the starter | dry | damp | soaked |");
        TestContext.Out?.WriteLine("|---|---|---|---|");
        var t = new Dictionary<(string, Wetness), float>();
        foreach (var st in Starters)
        {
            foreach (var w in new[] { Wetness.Dry, Wetness.Damp, Wetness.Soaked }) t[(st, w)] = FirstBurns(w, st);
            TestContext.Out?.WriteLine($"| {st} | {S(t[(st, Wetness.Dry)])} | {S(t[(st, Wetness.Damp)])} | {S(t[(st, Wetness.Soaked)])} |");
        }
        Assert.Greater(t[("a torch held to it", Wetness.Dry)], 2f, "a held flame, slowly");
        Assert.Greater(t[("a torch held to it", Wetness.Damp)], t[("a torch held to it", Wetness.Dry)] + PatchMaterial.Plank.dampHolds * 0.5f, "damp, after its damp is driven off");
        Assert.Less(t[("a lantern dropped", Wetness.Dry)], 1f, "a dropped lantern, at once");
        foreach (var st in Starters)
        {
            Assert.Less(t[(st, Wetness.Dry)], 600f, $"{st}: dry, it burns");
            if (st != "a pitch pot spilt alight") Assert.IsTrue(float.IsPositiveInfinity(t[(st, Wetness.Soaked)]), $"{st}: soaked, never");
        }
        Assert.Less(t[("a pitch pot spilt alight", Wetness.Soaked)], 1f, "pitch burns on a soaked deck");
    }

    [Test]
    public void PitchBurnsSoakedAndOneBucketDoesNotPutItOut()
    {
        var (set, fire, deck) = Deck(Wetness.Soaked);
        int mid = deck.At(6, 6);
        int coated = fire.SpillPitch(set.PlaceOf(mid), true);
        fire.Step(new PatchAir(0f, 0f, Vector3.zero));
        Assert.IsTrue(set.Burning(mid));
        fire.weather.Bucket(set.PlaceOf(mid));
        bool afterOne = set.Burning(mid);
        fire.weather.Bucket(set.PlaceOf(mid));
        TestContext.Out?.WriteLine($"a pitch pot spilt alight on a soaked deck: {coated} patches coated, burning; one bucket: {(afterOne ? "still burning" : "out")}; a second: {(set.Burning(mid) ? "still burning" : "out")}");
        Assert.IsTrue(afterOne, "one bucket does not put it out");
        Assert.IsFalse(set.Burning(mid), "two do");
        Assert.IsFalse(set.Pitched(mid), "its pitch is gone with the fire");
    }

    [Test]
    public void RainPutsOutABurningPatchOpenToTheSkyAndTheSignsComeBeforeTheFlame()
    {
        var (set, fire, deck) = Deck(Wetness.Dry);
        int mid = deck.At(6, 6), next = deck.At(7, 6);
        set.Light(mid);
        float smoke = float.NaN, glow = float.NaN, flame = float.NaN;
        for (int s = 0; s < 4 * 60 && float.IsNaN(flame); s++)
        {
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
            float t = (float)set.Seconds;
            var sign = fire.SignOf(next);
            if (float.IsNaN(smoke) && sign == PatchFire.Sign.Smoke) smoke = t;
            if (float.IsNaN(glow) && sign == PatchFire.Sign.Glow) glow = t;
            if (sign == PatchFire.Sign.Flame) flame = t;
        }
        TestContext.Out?.WriteLine($"a patch beside one lit, dry: smokes at {smoke:0.0} s, glows at {glow:0.0} s, flames at {flame:0.0} s");
        Assert.Less(smoke, glow);
        Assert.Less(glow, flame);
        var (rained, rf, rd) = Deck(Wetness.Dry);
        int p = rd.At(6, 6);
        rained.Light(p);
        float outAt = float.PositiveInfinity;
        for (int s = 0; s < 4 * 120; s++)
        {
            rf.Step(new PatchAir(1f, 0f, Vector3.right * 0f));
            if (!rained.Burning(p))
            {
                outAt = (float)rained.Seconds;
                break;
            }
        }
        TestContext.Out?.WriteLine($"a patch lit in full rain: out after {S(outAt)}; {rained.CountOf(rained.Caught)} caught in all, {rained.BurningCount} burning");
        Assert.AreEqual(rained.Rules[PatchRule.RainDouses], outAt, 0.5f);
    }

    static List<int> NearestOf(Patches set, Patches.Skin skin, Vector3 to, int n) =>
        Enumerable.Range(skin.first, skin.Count).OrderBy(i => (set.PlaceOf(i) - to).sqrMagnitude).ThenBy(i => i).Take(n).ToList();

    static (bool lost, float seconds, int caught, int buckets) Fight(int size)
    {
        var set = BoatPatches.Ship();
        var fire = new PatchFire(new PatchWeather(set));
        var main = Named(set, "main deck");
        var heart = new Vector3(0f, ShipPlan.MainDeck, ShipPlan.MainMast.z - 3f);
        foreach (int i in NearestOf(set, main, heart, size)) set.Light(i);
        int buckets = 0;
        int every = Mathf.RoundToInt(BucketEvery / set.StepSeconds);
        for (int s = 1; s <= 4 * 600; s++)
        {
            fire.Step(new PatchAir(0f, 0.5f, Vector3.right * 4f));
            if (set.BurningCount == 0) return (false, (float)set.Seconds, set.CountOf(set.Caught), buckets);
            if (set.BurningCount > 400) return (true, (float)set.Seconds, set.CountOf(set.Caught), buckets);
            if (s % every != 0) continue;
            int target = -1;
            float best = float.MaxValue;
            for (int i = 0; i < set.Count; i++)
            {
                if (!set.Burning(i)) continue;
                float d = (set.PlaceOf(i) - heart).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    target = i;
                }
            }
            fire.weather.Bucket(set.PlaceOf(target));
            buckets++;
        }
        return (true, (float)set.Seconds, set.CountOf(set.Caught), buckets);
    }

    [Test, Category("Long")]
    public void OneSailorWithABucketAgainstAFireOfOneFourAndSixteenPatches()
    {
        TestContext.Out?.WriteLine($"one sailor with a bucket on the ship's main deck, a bucket every {BucketEvery:0} s (dip, haul, throw) at the burning patch nearest the fire's heart, the first {BucketEvery:0} s after it is lit; lost when 400 patches burn at once:");
        TestContext.Out?.WriteLine("| the fire | put out or lost | after | buckets | patches caught |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|");
        var by = new Dictionary<int, (bool lost, float seconds, int caught, int buckets)>();
        foreach (int n in new[] { 1, 4, 16 })
        {
            by[n] = Fight(n);
            TestContext.Out?.WriteLine($"| {n} patch{(n > 1 ? "es" : "")} | {(by[n].lost ? "lost" : "put out")} | {by[n].seconds:0} s | {by[n].buckets} | {by[n].caught} |");
        }
        Assert.IsFalse(by[1].lost, "one patch: put out");
    }

    [Test, Category("Long")]
    public void TheCookingFireLeftBurningSpillsPastItsRollAndTheSeaThatRollsTheShipThere()
    {
        var set = BoatPatches.Ship();
        var fire = new PatchFire(new PatchWeather(set));
        var lower = Named(set, "lower deck");
        var hearth = fire.LightCookingFire(set.PlaceOf(lower.first + lower.Count / 2));
        float spill = set.Rules[PatchRule.SpillRoll];
        Assert.IsFalse(fire.Roll(spill - 1f), "safe under its roll");
        Assert.IsTrue(hearth.Lit);
        Assert.IsTrue(fire.Roll(spill + 1f), "spilt past it");
        Assert.IsTrue(hearth.Spilt);
        fire.Step(new PatchAir(0f, 0f, Vector3.zero));
        int smoking = set.CountOf(set.Smokes);
        float alight = float.NaN;
        for (int s = 0; s < Mathf.RoundToInt(set.Rules[PatchRule.CookBurns] / set.StepSeconds) && float.IsNaN(alight); s++)
        {
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
            if (set.CountOf(set.Caught) > 0) alight = (float)set.Seconds;
        }
        TestContext.Out?.WriteLine($"the cooking fire left burning on the lower deck spills past a roll of {spill:0} degrees: {smoking} patches smoking at once, the first alight at {alight:0} s");
        Assert.Greater(smoking, 0, "the spilt embers smoke at once");
        Assert.Less(alight, set.Rules[PatchRule.CookBurns], "and set the deck alight while they burn");
        TestContext.Out?.WriteLine("the ship beam-on to each sea for two minutes, no wind on her sails, her roll at most:");
        TestContext.Out?.WriteLine("| the sea | the wind it is made by | her roll at most | the cooking fire |");
        TestContext.Out?.WriteLine("|---|---|---|---|");
        float first = float.NaN;
        foreach (float strength in new[] { 1f, 2f, 3f, 4f, 5f, 6f })
        {
            var waves = new SeaWaves();
            var sw = new SeaWeather { windStrength = strength, windToward = new Vector2(1f, 0f) };
            waves.Build(7, sw);
            waves.Advance(0.0);
            var boat = new CoreBoat(BoatDesign.Ship, new OpenSea(waves), Vector3.zero);
            boat.LayOnSea();
            float most = 0f;
            for (int t = 0; t < Mathf.RoundToInt(120f / CoreBody.PhysicsStep); t++)
            {
                boat.Tick();
                most = Mathf.Max(most, boat.Heel);
            }
            if (float.IsNaN(first) && most > spill) first = strength;
            TestContext.Out?.WriteLine($"| {SeaWeather.Names[Mathf.RoundToInt(strength)]} | {sw.WindSpeed:0} m/s | {most:0.0} degrees | {(most > spill ? "spills" : "safe")} |");
        }
        TestContext.Out?.WriteLine(float.IsNaN(first) ? "no sea here rolls her past it" : $"first spilt in a {SeaWeather.Names[Mathf.RoundToInt(first)]} sea");
    }

    static Dictionary<string, (int burning, int burnt)> Strike(bool rain)
    {
        var set = BoatPatches.Ship();
        var fire = new PatchFire(new PatchWeather(set));
        if (rain)
            for (int s = 0; s < 4 * 900; s++) fire.Step(new PatchAir(1f, 0f, Vector3.right * 20f));
        var mast = Named(set, ShipPlan.MainMast.name);
        int top = Enumerable.Range(mast.first, mast.Count).OrderByDescending(i => set.PlaceOf(i).y).First();
        fire.Strike(set.PlaceOf(top));
        for (int s = 0; s < 4 * 300; s++) fire.Step(new PatchAir(rain ? 1f : 0f, 0f, Vector3.right * 20f));
        var by = new Dictionary<string, (int, int)>();
        foreach (var sk in set.Skins)
        {
            int b = set.CountOf(set.Burning, sk), t = set.CountOf(set.BurntThrough, sk);
            if (b + t > 0) by[sk.name] = (b, t);
        }
        return by;
    }

    [Test, Category("Long")]
    public void AThunderstormsStrikeOnTheMainMastWithSailSetInHeavyRainAndInNone()
    {
        foreach (bool rain in new[] { false, true })
        {
            var by = Strike(rain);
            TestContext.Out?.WriteLine($"a strike on the main mast's head, sail set, a gale (20 m/s), {(rain ? "in heavy rain falling a quarter of an hour before and after" : "in no rain")}: after five minutes");
            TestContext.Out?.WriteLine("| the part | burning | burnt through |");
            TestContext.Out?.WriteLine("|---|---|---|");
            foreach (var kv in by) TestContext.Out?.WriteLine($"| {kv.Key} | {kv.Value.burning} | {kv.Value.burnt} |");
            if (by.Count == 0) TestContext.Out?.WriteLine("| nothing | 0 | 0 |");
            if (rain) Assert.AreEqual(0, by.Count, "soaked, nothing burns");
            else Assert.Greater(by.Count, 0, "dry, the masthead burns");
        }
    }
}
