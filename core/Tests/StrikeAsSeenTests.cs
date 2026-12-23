// A strike as its players see it (D41, X23, X24, B163), where no other test looks: a meteor held longer strikes harder, a bolt called from anywhere in the world and its place and top, and a great storm's rogue wave rising when it is due, seen coming for as long as it says and standing as a wall about three of its lengths across.
using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;

public class StrikeAsSeenTests
{
    const int Tps = 6;

    static StrikeRules Rules() => StrikeRules.FromJson(File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName)));

    static readonly StrikeSpell Meteor = new StrikeSpell("meteor", 4, 3, 4, 11, Tps);

    sealed class Plank : IStruckBoat
    {
        public double x, y, z;
        public int Id => 1;
        public int PatchCount => 1;
        public bool Holds(double atX, double atZ, long tick) => false;
        public (double x, double y, double z) PatchAt(int patch, long tick) => (x, y, z);
        public double DeckAt(double atX, double atZ, long tick) => y;
        public bool Sheltered(int patch) => false;
        public string MaterialOf(int patch) => "plank";
    }

    sealed class OpenSea : IStrikeTargets
    {
        public readonly List<IStruckBoat> boats = new List<IStruckBoat>();
        public IReadOnlyList<IStruckBoat> Boats => boats;
        public double SurfaceAt(double x, double z) => 0;
        public StrikeGround GroundAt(double x, double z) => StrikeGround.Sea;
    }

    static MeteorStrike Struck(int charge, double x = 0, double y = 0, double z = 0)
    {
        var sea = new OpenSea();
        sea.boats.Add(new Plank { x = 1000 + x, y = y, z = 2000 + z });
        return MeteorStrike.Resolve(new MeteorCast(1050, 2000, 1000, 2000, 0, charge), Meteor, Rules(), sea);
    }

    [Test]
    public void AMeteorHeldTwiceAsLongRaisesTwiceTheWaveAndSplashAndBurnsAndStrikesTwiceAsHard()
    {
        var one = Struck(1);
        var two = Struck(2);
        Assert.AreEqual(1.2, one.Wave.Height, 1e-9);
        Assert.AreEqual(2.4, two.Wave.Height, 1e-9);
        Assert.AreEqual(2 * one.Splash.Height, two.Splash.Height, 1e-9);
        Assert.AreEqual(2 * one.Boats[0].Heat[0].Heat, two.Boats[0].Heat[0].Heat, 1e-6);
        Assert.AreEqual(2 * one.Boats[0].Blow.Size, two.Boats[0].Blow.Size, 1e-6);
    }

    [Test]
    public void AMastheadHighOverTheBurstIsOutOfItsReach()
    {
        Assert.AreEqual(1, Struck(1, y: 6).Boats.Count, "six metres up, inside the burst");
        Assert.AreEqual(5.0, Struck(1, 3, 4).Boats[0].Heat[0].Distance, 1e-9, "as far as it is, up as well as along");
        Assert.IsEmpty(Struck(1, y: 7).Boats, "seven metres up, over it");
    }

    static LightningBolt Bolt(double fromX, double fromZ, double aimX, double aimZ, params TallThing[] tall) =>
        LightningStrike.Resolve(new MeteorCast(fromX, fromZ, aimX, aimZ, 0), Rules(), tall, false);

    [Test]
    public void ABoltCalledFarFromTheWorldsMiddleFallsWhereItIsAimed()
    {
        var near = Bolt(-4000, 9000, -4030, 9040);
        Assert.IsFalse(near.Short, "fifty metres off is within reach wherever the caster stands");
        Assert.AreEqual((-4030.0, 9040.0), (near.X, near.Z));
        var far = Bolt(-4000, 9000, -4000, 9500);
        Assert.IsTrue(far.Short);
        Assert.AreEqual(9200.0, far.Z, 1e-9);
    }

    [Test]
    public void ABoltIsDrawnToTheTopOfWhatItStruckNotToTheAim()
    {
        var mast = new TallThing(BoltOn.Mast, 3, 0, 110, 18, 215);
        var bolt = Bolt(100, 150, 100, 200, mast);
        Assert.AreEqual((110.0, 18.0, 215.0), (bolt.X, bolt.Top, bolt.Z));
    }

    [Test]
    public void OfTwoMastsAsTallTheNearerIsStruckWhereverTheyStand()
    {
        var near = new TallThing(BoltOn.Mast, 9, 0, 105, 12, 200);
        var far = new TallThing(BoltOn.Mast, 2, 0, 90, 12, 200);
        Assert.AreEqual(9, Bolt(100, 150, 100, 200, near, far).Id);
        Assert.AreEqual(9, Bolt(100, 150, 100, 200, far, near).Id);
        var low = new TallThing(BoltOn.Mast, 9, 2, 105, 12, 200);
        Assert.AreEqual(0, Bolt(100, 150, 100, 200, low, near).Part, "one boat's two as tall and as near: her first mast");
    }

    [Test]
    public void ABoltThatHitNothingTallNamesNoBoatOrSailor()
    {
        var bolt = Bolt(100, 150, 100, 200);
        Assert.AreEqual(BoltOn.Water, bolt.On);
        Assert.AreEqual(-1, bolt.Id);
        Assert.AreEqual(-1, bolt.Part);
    }

    [Test]
    public void AStormsRogueRisesAtItsTimeAndPeaksWhenItIsSaidTo()
    {
        var rogue = new StormRogues.Rogue(0, 0, 0, 100, 200, 600);
        foreach (double hs in new[] { 6.0, 10.0 })
        {
            var wave = StormRogues.Of(rogue, 0, -1, hs, Tps);
            Assert.AreEqual(3600, wave.StartTick, "ten minutes in");
            Assert.AreEqual(StormRogues.SecondsToPeak(hs), wave.PeakSeconds, 3.0);
            Assert.Greater(wave.EndSeconds, 600 + wave.PeakSeconds);
            Assert.Less(wave.EndSeconds, 600 + 1800, "gone within half an hour");
        }
    }

    [Test]
    public void AStormsRogueStandsAsAWallAboutThreeOfItsLengthsAcross()
    {
        const double hs = 8.0;
        var rogue = new StormRogues.Rogue(0, 0, 0, 100, 200, 600);
        var wave = StormRogues.Of(rogue, 0, -1, hs, Tps);
        double length = StormRogues.Length(hs);
        double Crest(double aside)
        {
            double most = 0;
            for (long t = wave.StartTick; t < wave.EndTick; t++) most = Math.Max(most, wave.HeightAt(rogue.X + aside * length, rogue.Z, t));
            return most;
        }
        double middle = Crest(0);
        foreach (double side in new[] { -1.2, 1.2 })
            Assert.Greater(Crest(side), 0.9 * middle, $"{side} lengths to the side the wall still stands");
        foreach (double side in new[] { -1.7, 1.7 })
            Assert.Less(Crest(side), 0.1 * middle, $"{side} lengths to the side it is past");
    }

    [Test]
    public void AGreatStormsRoguesFillHalfTheSquaresAndTimesNoMore()
    {
        int seen = 0, all = 0;
        for (int i = 0; i < 40; i++)
            for (int j = 0; j < 40; j++, all++)
                if (StormRogues.In(5, i, j, 3, out _)) seen++;
        Assert.That(seen / (double)all, Is.InRange(0.45, 0.55));
    }

    [Test]
    public void ARingsReachIsInMetresFromWhereItFell()
    {
        var wave = Struck(1).Wave;
        Assert.AreEqual(0.0, wave.ReachAt(wave.StartTick - 1));
        for (double d = 30; d <= 90; d += 30)
        {
            long at = wave.ArrivesAt(d);
            Assert.AreEqual(d, wave.ReachAt(at), 1.0, $"at {d} m when it says it arrives");
        }
    }
}
