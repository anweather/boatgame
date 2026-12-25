using NUnit.Framework;
using UnityEngine;

// Lightning on the mast (D23, B290): over many glows near 1 in 6 a minute of glow at a charge of 1 with her sails set, a half of that furled, more the higher and the stormier; no strike without the glow first, none away from a storm with lightning; in a great storm the glow comes and goes; struck, the tallest mast's sail is down and the ship sails on the others.
public class MastLightningTests
{
    const int Seed = 1;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static Sail[] SailsOf(BoatDesign d)
    {
        var sails = new Sail[Mathf.Max(1, d.masts)];
        for (int m = 0; m < sails.Length; m++) sails[m] = new Sail(d);
        return sails;
    }

    [Test]
    public void NearOneInSixAMinuteOfGlow()
    {
        Assert.AreEqual(1f, MastLightning.Charge(MastLightning.FlashFull, MastLightning.Top(BoatDesign.Ship, 0)), 1e-5f, "a charge of 1 at the ship's main mast");
        Assert.AreEqual(1f / 6f, RateOfGlow(1f), 0.02f, "near 1 in 6 a minute of glow");
    }

    [Test]
    public void TakingSailInLowersTheOdds()
    {
        float set = RateOfGlow(1f), half = RateOfGlow(0.5f), furled = RateOfGlow(0f);
        Assert.AreEqual(1f / 6f * MastLightning.FurledOdds, furled, 0.015f, "furled: the furled share of 1 in 6");
        Assert.Less(furled, half);
        Assert.Less(half, set);
    }

    [Test]
    public void ABigClockJumpNeverStrikesUnseen()
    {
        var ship = BoatDesign.Ship;
        int struck = 0, begunStale = 0;
        for (long place = 0; place < 2000; place++)
        {
            var sails = SailsOf(ship);
            var book = new ChanceBook(Seed);
            var mast = new MastLightning(place);
            double now = 1000.0 + place * 13.0;
            mast.Step(book, now, MastLightning.FlashFull, ship, sails);
            if (book.IsWaiting) continue;
            now += 3600.0;
            var end = mast.Step(book, now, MastLightning.FlashFull, ship, sails);
            if (end == ChanceEnd.Happened) struck++;
            if (book.IsWaiting && book.Waiting.began + ChanceBook.Seen <= now) begunStale++;
        }
        Assert.AreEqual(0, struck, "an hour's jump of the clock strikes no mast the crew never saw glow");
        Assert.AreEqual(0, begunStale, "a glow begun on the jump is one the crew can still see");
    }

    static float RateOfGlow(float set)
    {
        var ship = BoatDesign.Ship;
        float flash = MastLightning.FlashFull;
        int runs = 4000, strikes = 0;
        double glowing = 0;
        for (long place = 0; place < runs; place++)
        {
            var sails = SailsOf(ship);
            foreach (var sl in sails) sl.set = set;
            var book = new ChanceBook(Seed);
            var mast = new MastLightning(place);
            double now = 1000.0 + place * 13.0;
            bool began = false;
            for (int i = 0; i < 4000; i++)
            {
                now += 0.25;
                var end = mast.Step(book, now, flash, ship, sails);
                if (mast.Waiting(book)) began = true;
                if (mast.Glow > 0f) glowing += 0.25;
                if (end == ChanceEnd.Happened) strikes++;
                if (began && end is ChanceEnd.Happened or ChanceEnd.Passed) break;
            }
        }
        float rate = (float)(strikes / (glowing / 60.0));
        TestContext.Out?.WriteLine($"{runs} glows at the ship's main mast at a charge of 1, her sails set {set:0.0}: {glowing / 60.0:0} minutes of glow, {strikes} strikes, {rate:0.000} a minute of glow (1 in {1f / rate:0.0})");
        return rate;
    }

    [Test]
    public void MoreTheHigherAndTheStormier()
    {
        var raft = BoatDesign.Raft;
        var canoe = BoatDesign.Canoe;
        var ship = BoatDesign.Ship;
        float raftTop = MastLightning.Top(raft, 0), canoeTop = MastLightning.Top(canoe, 0);
        TestContext.Out?.WriteLine($"mast tops: the canoe {canoeTop:0.0} m, the raft {raftTop:0.0} m, the ship's {MastLightning.Top(ship, 0):0.0}, {MastLightning.Top(ship, 1):0.0}, {MastLightning.Top(ship, 2):0.0} m; charge in a great storm's heart (flash 1): {MastLightning.Charge(1f, canoeTop):0.00}, {MastLightning.Charge(1f, raftTop):0.00}, {MastLightning.Charge(1f, MastLightning.ShipTop):0.00}; at a middling one's (0.25): {MastLightning.Charge(0.25f, raftTop):0.00}, {MastLightning.Charge(0.25f, MastLightning.ShipTop):0.00}");
        Assert.Less(canoeTop, MastLightning.Top(ship, 2));
        Assert.Less(MastLightning.Charge(1f, canoeTop), MastLightning.Charge(1f, MastLightning.ShipTop));
        Assert.Less(MastLightning.Charge(0.25f, MastLightning.ShipTop), MastLightning.Charge(1f, MastLightning.ShipTop));
        Assert.Less(ChanceRule.Lightning.Odds(MastLightning.Charge(0.5f, raftTop)), ChanceRule.Lightning.Odds(MastLightning.Charge(0.5f, MastLightning.ShipTop)));
    }

    static int GreatStorm(PaceSettings pace, WeatherCells.Systems s, out double at, out Vector2 where)
    {
        var seas = Storms.SeasMiddle(Seed, pace);
        for (double t = Storms.QuietSeconds(pace); ; t += 30.0)
        {
            Storms.Gather(Seed, pace.Weather(t), pace, seas, 20000f, s);
            for (int i = 0; i < Storms.Count(s); i++)
                if (s.sites[i].size >= 0.75f && s.sites[i].storm > 0.05f && s.sites[i].storm < 0.2f)
                {
                    at = t;
                    where = s.sites[i].at;
                    return s.sites[i].key;
                }
        }
    }

    [Test]
    public void InAGreatStormTheGlowComesAndGoesAndNeverAStrikeWithoutIt()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        int key = GreatStorm(pace, s, out double t0, out var heart);
        var ship = BoatDesign.Ship;
        int glows = 0, strikes = 0, unseen = 0, stormy = 0;
        double glowing = 0, charged = 0;
        for (long run = 0; run < 40; run++)
        {
            var sails = SailsOf(ship);
            var book = new ChanceBook(Seed);
            var mast = new MastLightning(run);
            double now = t0 + run * 7.0;
            float flash = 0f, lastGlow = 0f;
            var at = heart;
            for (int i = 0; i < 3600 * 2; i++)
            {
                now += 0.5;
                if (i % 10 == 0)
                {
                    Storms.Gather(Seed, pace.Weather(now), pace, at, 3000f, s);
                    for (int n = 0; n < Storms.Count(s); n++)
                        if (s.sites[n].key == key) at = s.sites[n].at + new Vector2(600f, 0f);
                    flash = MastLightning.FlashNear(s, at);
                    if (MastLightning.Charge(flash, MastLightning.ShipTop) >= MastLightning.GlowFrom) stormy++;
                }
                var end = mast.Step(book, now, flash, ship, sails);
                if (mast.Glow > 0f && lastGlow <= 0f) glows++;
                if (mast.Glow > 0f) glowing += 0.5;
                if (mast.Glow > 0f) charged += mast.Glow * 0.5;
                if (end == ChanceEnd.Happened)
                {
                    strikes++;
                    if (lastGlow <= 0f) unseen++;
                    Assert.IsTrue(sails[mast.Struck].Split);
                }
                lastGlow = mast.Glow;
            }
        }
        TestContext.Out?.WriteLine($"40 ships an hour 600 m off a great storm's heart, from as it comes: {stormy * 5.0 / 60.0 / 40.0:0.0} minutes each charged enough to glow; the glow came {glows} times, {glowing / 60.0:0.0} minutes of glow (its mean charge {charged / System.Math.Max(glowing, 1.0):0.00}), {strikes} strikes, {unseen} without the glow first");
        Assert.GreaterOrEqual(glows, 40, "the glow comes and goes: once at least to every ship");
        Assert.Greater(strikes, 0);
        Assert.AreEqual(0, unseen, "no strike without the glow first");
    }

    [Test]
    public void AMastUnderTheSecondOfTwoStormsOfOneSiteIsCharged()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var heart = new Vector2(54080f, -30322f);
        Storms.Gather(14, pace.Weather(47031.0), pace, heart, 3000f, s);
        Assert.Greater(Storms.StormAt(heart, s), 0.9f, "a full storm overhead");
        Assert.Greater(MastLightning.FlashNear(s, heart), 0.1f, "its lightning reaches the mast (#1584)");
    }

    [Test]
    public void NoneAwayFromAStormWithLightning()
    {
        var pace = PaceSettings.Default;
        var s = new WeatherCells.Systems();
        var home = World.HomeCentre;
        var ship = BoatDesign.Ship;
        var sails = SailsOf(ship);
        var book = new ChanceBook(Seed);
        var mast = new MastLightning(0);
        double from = Storms.QuietSeconds(pace) + 3600.0;
        for (double now = from; now < from + 6 * 3600.0; now += 1.0)
        {
            if ((long)now % 30 == 0)
            {
                Storms.Gather(Seed, pace.Weather(now), pace, home, 1000f, s);
                Assert.AreEqual(0f, MastLightning.FlashNear(s, home), "no storm over home");
            }
            mast.Step(book, now, 0f, ship, sails);
            Assert.AreEqual(0f, mast.Glow);
        }
        Assert.AreEqual(0, book.Begun, "six hours at home: no glow, no strike");
        Assert.AreEqual(0f, MastLightning.Charge(0f, MastLightning.ShipTop));
    }

    [Test]
    public void StruckTheMastsSailIsDownAndTheShipSailsOnTheOthers()
    {
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(new SeaWaves()), Vector3.zero) { wind = new Vector3(8f, 0f, 0f) };
        ship.crew.Add(new Hand { Place = Vector3.zero });
        ship.LayOnSea();
        foreach (var sail in ship.step.Sails) sail.sheet = 60f;
        for (int i = 0; i < 1600; i++) ship.Tick();
        float before = Push(ship);
        var book = new ChanceBook(Seed);
        var mast = new MastLightning(3);
        double now = 0.0;
        while (mast.Strikes == 0)
        {
            now += 0.5;
            mast.Step(book, now, 1f, ship.design, ship.step.Sails);
            if (!book.IsWaiting && !book.CanBegin(now)) now = book.Shared.quietUntil;
        }
        Assert.AreEqual(0, mast.Struck, "the tallest, the main mast, is struck");
        Assert.IsTrue(ship.step.Sails[0].Split);
        var p0 = ship.body.position;
        for (int i = 0; i < 1600; i++) ship.Tick();
        float after = Push(ship), split = ship.step.Sails[0].Force.magnitude;
        float made = (ship.body.position - p0).magnitude / (1600 * CoreBody.PhysicsStep);
        TestContext.Out?.WriteLine($"the ship in an 8 m/s beam wind: her sails push {before:0} N; the main mast struck, its sail {split:0} N, the others {after:0} N; she makes {made:0.00} m/s");
        Assert.AreEqual(0f, split, "the struck mast's sail is down");
        Assert.Greater(after, 0.3f * before, "she sails on the others");
        Assert.Greater(made, 0.5f, "and makes way");
        Assert.IsFalse(ship.step.Sails[1].Split || ship.step.Sails[2].Split);
        ship.step.Sails[0].MendMast();
        Assert.IsFalse(ship.step.Sails[0].Split, "mended at the village");
        Assert.Greater(ship.step.Sails[0].area, 0f);
        Assert.IsTrue(MastLightning.ThrowsDown(10f) && !MastLightning.ThrowsDown(0.5f), "one aloft is thrown down, one on deck is not");
    }

    [Test]
    public void AStrikeHeatsThePatchesAtTheStruckMastsHead()
    {
        var d = BoatDesign.Ship;
        var sails = SailsOf(d);
        var set = BoatPatches.Ship();
        var fire = new PatchFire(new PatchWeather(set));
        var book = new ChanceBook(Seed);
        var mast = new MastLightning(3);
        double now = 0.0;
        while (mast.Strikes == 0)
        {
            Assert.AreEqual(0, set.CountOf(i => set.HeatOf(i) > 0f), "no heat before the strike");
            now += 0.5;
            mast.Step(book, now, 1f, d, sails, fire);
            if (!book.IsWaiting && !book.CanBegin(now)) now = book.Shared.quietUntil;
        }
        var head = MastLightning.Head(d, mast.Struck);
        int heated = set.CountOf(i => set.HeatOf(i) > 0f);
        float farthest = 0f;
        for (int i = 0; i < set.Count; i++)
            if (set.HeatOf(i) > 0f) farthest = Mathf.Max(farthest, (set.PlaceOf(i) - head).magnitude);
        TestContext.Out?.WriteLine($"the main mast struck at its head {head}: {heated} patches heated, the farthest {farthest:0.00} m from it");
        Assert.Greater(heated, 0, "the bolt heats the patches where it lands");
        Assert.LessOrEqual(farthest, set.Rules[PatchRule.StrikeReach] + 0.01f, "only round the masthead");
    }

    static float Push(CoreBoat b)
    {
        float sum = 0f;
        foreach (var s in b.step.Sails) sum += s.Force.magnitude;
        return sum;
    }
}

[NonParallelizable, Property("Alone", "moves the world's origin under the scene, which every sea and every sky asks")]
public class MastLightningInACitysSceneTests
{
    [TearDown]
    public void Unshift() => World.ShiftTo(Vector2.zero);

    [Test]
    public void InACitysSceneShiftedFromTheWorldTheMastFeelsTheSameStormAsInTheOpenWorld()
    {
        const int seed = 13;
        var pace = PaceSettings.Default;
        var ship = new Vector2(101146f, 24585f);
        var by = new Vector2(101000f, 25000f);
        var systems = new WeatherCells.Systems();
        int flashes = 0;
        for (int i = 0; i < 800; i++)
        {
            double weather = pace.Weather(i * 20.0 * pace.DaySeconds / 800.0);
            World.ShiftTo(Vector2.zero);
            float open = MastLightning.FlashOver(seed, weather, pace, ship, systems, 20000f, 0f);
            World.ShiftTo(by);
            float shifted = MastLightning.FlashOver(seed, weather, pace, World.InScene(ship), systems, 20000f, 0f);
            if (open > 0f) flashes++;
            Assert.AreEqual(open, shifted, 0.01f, $"look {i}");
        }
        TestContext.Out?.WriteLine($"lightning near the ship at the city in {flashes} of 800 looks over 20 days, in either scene");
        Assert.Greater(flashes, 50);
    }

    [Test]
    public void TheLightningNearAMastIsTheSameWithNoFarStormLaid()
    {
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        int near = 0;
        for (int k = 0; k < 400; k++)
        {
            float U(int salt) => Seeded.Unit(341, k, salt);
            var at = new Vector2(U(1) - 0.5f, U(2) - 0.5f) * 90000f;
            double weather = U(3) * 200000.0;
            float wide = MastLightning.FlashOver(1, weather, pace, at, systems, 20000f, 0f);
            Assert.AreEqual(wide, MastLightning.FlashOver(1, weather, pace, at, systems, WeatherAhead.Near, 0f), $"{at}, {weather}");
            if (wide > 0f) near++;
        }
        Assert.Greater(near, 10, "some with a flash near");
    }
}
