using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The sea, the rain and the bilge wet a boat's patches and sun and wind dry them (X13): the ship an hour in rain then an hour of sun and a fresh wind; the dugout beam-on in a strong sea for three minutes, its sides as a picture; a sailor's slide on a soaked deck heeled 15 degrees against a dry one; the bilge soaks the lower deck from the bottom up; a bucket and a crest soak where they land.
public class PatchWeatherTests
{
    const float SlipRaft = 0.34f, SlipHull = 0.5f;

    static Patches.Skin Named(Patches set, string name) => set.Skins.First(s => s.name == name);

    static string Shares(Patches set, IEnumerable<Patches.Skin> skins)
    {
        int dry = 0, damp = 0, soaked = 0;
        foreach (var s in skins)
            for (int i = s.first; i < s.End; i++)
            {
                var w = set.WetnessOf(i);
                if (w == Wetness.Dry) dry++;
                else if (w == Wetness.Damp) damp++;
                else soaked++;
            }
        float n = dry + damp + soaked;
        return $"{dry / n:P0} / {damp / n:P0} / {soaked / n:P0}";
    }

    static float MinutesToDry(Patches set, Patches.Skin skin, Vector3 blows)
    {
        for (int i = skin.first; i < skin.End; i++) set.Wet(i, Wetness.Soaked);
        var weather = new PatchWeather(set);
        var air = new PatchAir(0f, 0f, blows);
        int most = Mathf.RoundToInt(6f * 3600f / set.StepSeconds);
        for (int s = 0; s < most; s++)
        {
            if (s % 40 == 0 && set.CountOf(i => set.WetnessOf(i) != Wetness.Dry, skin) == 0) return s * set.StepSeconds / 60f;
            weather.Step(air);
        }
        return float.PositiveInfinity;
    }

    [Test]
    public void ADeckASailAndAHutsWallDryInAFreshWindMoreThanThreeTimesAsSoonAsInACalm([Values("deck", "sail", "wall")] string what)
    {
        (Patches, Patches.Skin) Cut()
        {
            var set = what == "wall" ? BuildingPatches.Hut(HutPlan.Of(1, Vector3.zero, 30f, 0)) : BoatPatches.Ship();
            return (set, what switch { "deck" => Named(set, "main deck"), "sail" => Named(set, ShipPlan.MainMast.name + ", the course"), _ => set.Skins.First(s => s.material.name == PatchMaterial.Wattle.name) });
        }
        var (calm, inCalm) = Cut();
        var (windy, inWind) = Cut();
        float still = MinutesToDry(calm, inCalm, Vector3.zero), blown = MinutesToDry(windy, inWind, new Vector3(6f, 0f, 8f));
        TestContext.Out?.WriteLine($"a soaked {what} at night dries in {still:0} min in a calm, {blown:0} min in a wind of 10 m/s");
        Assert.That(still / blown, Is.GreaterThan(3f));
    }

    [Test]
    public void EveryThingWithPatchesIsHandedTheWindAsItBlowsAndNeverAsANumberOfItsOwn()
    {
        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly;
        bool Holds(System.Type t) => t.GetFields(flags).Any(f => f.FieldType == typeof(PatchFire) || f.FieldType == typeof(PatchWeather)) || t == typeof(PatchFire) || t == typeof(PatchWeather);
        var things = new[] { typeof(PatchFire).Assembly, typeof(BoatFire).Assembly }.Distinct().SelectMany(a => a.GetTypes()).Where(Holds).ToList();
        Assert.That(things, Is.SupersetOf(new[] { typeof(PatchFire), typeof(PatchWeather), typeof(BoatFire) }));
        var bare = things.SelectMany(t => t.GetMethods(flags)).Where(m => m.GetParameters().Any(p => p.ParameterType == typeof(float) && p.Name == "wind")).Select(m => $"{m.DeclaringType.Name}.{m.Name}");
        Assert.That(bare, Is.Empty);
        Assert.That(typeof(PatchAir).GetConstructors().Single().GetParameters().Single(p => p.Name == "wind").ParameterType, Is.EqualTo(typeof(Vector3)));
        Assert.That(new PatchAir(0f, 0f, new Vector3(3f, 0f, 4f)).wind, Is.EqualTo(5f));
    }

    [Test, Category("Long")]
    public void TheShipAnHourInRainThenAnHourOfSunAndAFreshWind()
    {
        var set = BoatPatches.Ship();
        var weather = new PatchWeather(set);
        var open = new[] { Named(set, "main deck"), Named(set, "wheel deck"), Named(set, "fore deck") };
        var lower = new[] { Named(set, "lower deck") };
        int openPatches = open.Sum(s => s.Count), underSky = open.Sum(s => set.CountOf(weather.OpenToRain, s));
        TestContext.Out?.WriteLine($"the ship in full rain for an hour, then full sun and a fresh breeze (9 m/s) for an hour; the open decks (main, wheel, fore: {openPatches} patches, {underSky} under the sky, the rest under the castles and boats' decks above) and the lower deck:");
        TestContext.Out?.WriteLine("| minutes | the weather | open decks dry / damp / soaked | lower deck dry / damp / soaked |");
        TestContext.Out?.WriteLine("|---|---|---|---|");
        var rows = new List<(int min, string open, string lower)>();
        int soakedAt60 = -1;
        int stepsAMinute = Mathf.RoundToInt(60f / set.StepSeconds);
        for (int min = 0; min <= 120; min++)
        {
            if (min % 10 == 0)
            {
                rows.Add((min, Shares(set, open), Shares(set, lower)));
                TestContext.Out?.WriteLine($"| {min} | {(min < 60 ? "rain" : "sun, a fresh breeze")} | {rows[^1].open} | {rows[^1].lower} |");
            }
            if (min == 60) soakedAt60 = open.Sum(s => set.CountOf(i => set.WetnessOf(i) == Wetness.Soaked, s));
            if (min == 120) break;
            for (int s = 0; s < stepsAMinute; s++) weather.Step(new PatchAir(min < 60 ? 1f : 0f, min < 60 ? 0f : 1f, Vector3.right * 9f));
        }
        Assert.AreEqual(underSky, soakedAt60, "after the hour's rain, every patch under the sky soaked");
        Assert.AreEqual(0, lower.Sum(s => set.CountOf(i => set.WetnessOf(i) != Wetness.Dry, s)), "the lower deck dry again (rain reached it only through the hatch)");
        Assert.AreEqual(0, open.Sum(s => set.CountOf(i => set.WetnessOf(i) != Wetness.Dry, s)), "all dry after an hour of sun and wind");
    }

    [Test, Category("Long")]
    public void TheDugoutBeamOnInAStrongSeaForThreeMinutes()
    {
        var waves = new SeaWaves();
        waves.Build(7, new SeaWeather { windStrength = 3f, windToward = new Vector2(1f, 0f), swellHeight = 1f, swellLength = 50f, swellToward = new Vector2(1f, 0f) });
        waves.Advance(0.0);
        var boat = new CoreBoat(BoatDesign.Canoe, new OpenSea(waves), Vector3.zero);
        boat.LayOnSea();
        var set = BoatPatches.Dugout();
        var weather = new PatchWeather(set);
        int ticks = Mathf.RoundToInt(set.StepSeconds / CoreBody.PhysicsStep);
        float wind = new SeaWeather { windStrength = 3f }.WindSpeed, heel = 0f;
        float WaterAt(Vector3 p)
        {
            var w = boat.body.TransformPoint(p);
            return p.y - (w.y - waves.Sample(new Vector2(w.x, w.z)).height);
        }
        for (int s = 0; s < Mathf.RoundToInt(180f / set.StepSeconds); s++)
        {
            for (int t = 0; t < ticks; t++) boat.Tick();
            heel = Mathf.Max(heel, boat.Heel);
            weather.SoakUnder(WaterAt);
            weather.Step(new PatchAir(0f, 0.5f, Vector3.right * wind));
        }
        var port = Named(set, "the dugout, port side");
        var starboard = Named(set, "the dugout, starboard side");
        TestContext.Out?.WriteLine($"the dugout beam-on to a strong sea ({wind:0} m/s, the waves running from port to starboard, a 1 m swell with them) for three minutes, heeled at most {heel:0} degrees: each side's sheet, the gunwale at the top, the keel at the bottom, the bow on the right; # soaked, + damp, . dry");
        foreach (var side in new[] { port, starboard })
        {
            var pic = new StringBuilder();
            for (int r = side.rows - 1; r >= 0; r--)
            {
                var line = new StringBuilder("    ");
                for (int c = 0; c < side.cols; c++)
                {
                    int i = side.At(c, r);
                    line.Append(i < 0 ? ' ' : set.WetnessOf(i) == Wetness.Soaked ? '#' : set.WetnessOf(i) == Wetness.Damp ? '+' : '.');
                }
                pic.AppendLine(line.ToString().TrimEnd());
            }
            TestContext.Out?.WriteLine($"{side.name}: {set.CountOf(i => set.WetnessOf(i) == Wetness.Soaked, side)} soaked, {set.CountOf(i => set.WetnessOf(i) == Wetness.Damp, side)} damp of {side.Count}");
            TestContext.Out?.WriteLine(pic.ToString());
        }
        int wetPort = set.CountOf(i => set.WetnessOf(i) != Wetness.Dry, port), wetStarboard = set.CountOf(i => set.WetnessOf(i) != Wetness.Dry, starboard);
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(port.At(port.cols / 2, 0)), "under the waterline, soaked");
        Assert.Greater(wetPort, 0);
        Assert.Greater(wetStarboard, 0);
        Assert.Less(set.CountOf(i => set.WetnessOf(i) != Wetness.Dry), set.Count, "not all of her wet");
    }

    [Test]
    public void ASailorSlidesOnASoakedDeckHeeledFifteenDegreesAndNotOnADryOne()
    {
        var r = PatchRules.Default;
        TestContext.Out?.WriteLine($"a sailor with no hand on anything, the deck heeled 15 degrees and held there, three seconds (the walking the game has: slips past {SlipRaft} on a raft and {SlipHull} in a hull with sides, the sine of the tilt, at {PatchGrip.SlideGain} times the excess m/s; soaked grip {r[PatchRule.SoakedGrip]}):");
        TestContext.Out?.WriteLine("| the deck | dry | damp | soaked |");
        TestContext.Out?.WriteLine("|---|---|---|---|");
        foreach (var (name, slip) in new[] { ("the raft's", SlipRaft), ("a hull with sides (the dugout's, the canoe's)", SlipHull) })
        {
            float dry = PatchGrip.Slid(15f, slip, PatchGrip.Of(Wetness.Dry, r), 3f), damp = PatchGrip.Slid(15f, slip, PatchGrip.Of(Wetness.Damp, r), 3f), soaked = PatchGrip.Slid(15f, slip, PatchGrip.Of(Wetness.Soaked, r), 3f);
            TestContext.Out?.WriteLine($"| {name} | {dry:0.00} m | {damp:0.00} m | {soaked:0.00} m |");
            Assert.AreEqual(0f, dry, "dry, 15 degrees holds");
            Assert.Greater(soaked, 0.1f, "soaked, it slides");
        }
        var off = r.With(PatchRule.SoakedGrip, 1f);
        Assert.AreEqual(1f, PatchGrip.Of(Wetness.Soaked, off), "the grip off: soaked grips as dry");
        var set = BoatPatches.Raft();
        var deck = Named(set, "the raft, the deck");
        int mid = deck.first + deck.Count / 2;
        var feet = set.PlaceOf(mid) + Vector3.up * 0.05f;
        Assert.AreEqual(1f, PatchGrip.GripUnder(set, feet));
        new PatchWeather(set).Bucket(set.PlaceOf(mid));
        Assert.AreEqual(r[PatchRule.SoakedGrip], PatchGrip.GripUnder(set, feet), 1e-6f, "a bucket emptied there: soaked underfoot");
    }

    [Test]
    public void TheBilgeSoaksTheLowerDeckFromTheBottomUpAndABucketAndACrestSoakWhereTheyLand()
    {
        var set = BoatPatches.Ship();
        var weather = new PatchWeather(set);
        var lower = Named(set, "lower deck");
        float floor = set.PlaceOf(lower.first).y;
        var port = Named(set, "the ship, port side");
        TestContext.Out?.WriteLine($"the ship's bilge rising (the lower deck's floor at {floor:0.00} m in her frame):");
        TestContext.Out?.WriteLine("| the bilge's level | hull patches soaked | lower deck soaked |");
        TestContext.Out?.WriteLine("|---|---|---|");
        int lastHull = 0;
        foreach (float under in new[] { 1.5f, 0.5f, 0.1f, -0.05f })
        {
            weather.SoakUnderLevel(floor - under);
            int hull = set.CountOf(i => set.WetnessOf(i) == Wetness.Soaked, port), deck = set.CountOf(i => set.WetnessOf(i) == Wetness.Soaked, lower);
            TestContext.Out?.WriteLine($"| {(under > 0 ? $"{under:0.00} m under the floor" : $"{-under:0.00} m over it")} | {hull} | {deck} |");
            Assert.GreaterOrEqual(hull, lastHull);
            lastHull = hull;
            if (under > 0f) Assert.AreEqual(0, deck, "under the floor, the floor dry");
            else Assert.AreEqual(lower.Count, deck, "over it, all the floor soaked");
        }
        var main = Named(set, "main deck");
        int at = main.first + main.Count / 2;
        int bucket = weather.Bucket(set.PlaceOf(at)), crest = weather.Crest(set.PlaceOf(main.first), 1.5f);
        TestContext.Out?.WriteLine($"a bucket emptied on the main deck soaks {bucket} patches ({set.Rules[PatchRule.BucketReach]} m round); a crest aboard 1.5 m across soaks {crest}");
        Assert.Greater(bucket, 8);
        Assert.Greater(crest, bucket);
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(at));
        Assert.AreEqual(Wetness.Dry, set.WetnessOf(main.End - 1), "the far end of the deck dry");
    }

    [Test]
    public void ADeckBurntThroughNoLongerKeepsTheRainOffTheDeckUnderItAndAWholeOneDoesAgain()
    {
        var set = BoatPatches.Ship();
        var weather = new PatchWeather(set);
        var lower = Named(set, "lower deck");
        int under = set.CountOf(i => !weather.OpenToRain(i), lower);
        Assert.Greater(under, lower.Count / 2, "the decks above keep the rain off most of the lower deck");
        var burnt = new PatchState(0, Wetness.Soaked, false, true, true, 0, 0, 0, false);
        var saved = PatchPack.SaveText(set);
        for (int i = 0; i < set.Count; i++)
            if (set.SkinOf(i) != lower) set.Put(i, burnt);
        weather.Step(new PatchAir(1f, 0f, Vector3.zero));
        Assert.AreEqual(lower.Count, set.CountOf(weather.OpenToRain, lower), "with everything over it burnt through, the whole lower deck is open to the sky");
        Assert.IsNull(PatchPack.Load(set, saved));
        weather.Step(new PatchAir(1f, 0f, Vector3.zero));
        Assert.AreEqual(under, set.CountOf(i => !weather.OpenToRain(i), lower), "loaded whole again, the decks above keep the rain off it again");
        TestContext.Out?.WriteLine($"the ship: {weather.Roofs} of her {set.Count} patches keep the rain off another, {weather.Covers} pairs; {under} of the lower deck's {lower.Count} under them");
    }

    [Test]
    public void RainOnADeckDampsThenSoaksAndSunDriesAfterAndWettingAgainHoldsOffTheDrying()
    {
        var set = BoatPatches.Raft();
        var weather = new PatchWeather(set);
        var deck = Named(set, "the raft, the deck");
        int i = deck.first;
        Assert.IsTrue(weather.OpenToRain(i));
        float damp = float.NaN, soaked = float.NaN;
        for (int s = 0; s < 4 * 3600 && float.IsNaN(soaked); s++)
        {
            weather.Step(new PatchAir(1f, 0f, Vector3.zero));
            if (float.IsNaN(damp) && set.WetnessOf(i) == Wetness.Damp) damp = (float)set.Seconds;
            if (set.WetnessOf(i) == Wetness.Soaked) soaked = (float)set.Seconds;
        }
        TestContext.Out?.WriteLine($"the raft's deck in full rain: damp after {damp / 60f:0.0} min, soaked after {soaked / 60f:0.0} min");
        Assert.AreEqual(set.Rules[PatchRule.RainDamps], damp, 0.5f);
        Assert.AreEqual(set.Rules[PatchRule.RainDamps] + set.Rules[PatchRule.RainSoaks], soaked, 0.5f);
        for (int s = 0; s < 4 * 600; s++)
        {
            weather.Step(new PatchAir(0f, 1f, Vector3.right * 9f));
            if (s % 40 == 0) set.Wet(i, Wetness.Soaked);
        }
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(i), "wetted every ten seconds, it does not dry");
    }
}
