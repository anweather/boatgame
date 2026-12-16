// The iceberg charm's berg (X25, docs/design/spells/iceberg.md): 84 by 40 m at its waterline, 24 m over the sea and 40 m under, the same berg in the same place on every peer from the cast and the wind's legs, 220 m down a fresh breeze in its 20 minutes, aground where its keel meets the bed, refused within 15 m of a boat, cracking at 15 minutes and calving at 20; a strike at 3 knots breaks no patch and at 8 knots one. On the game's strikes.json, without Unity.
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

public class IcebergTests
{
    const int Tps = 6;

    static StrikeRules rules;

    static StrikeRules Rules() => rules ??= StrikeRules.FromJson(File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName)));

    static Iceberg Berg(double aimX = 300, double aimZ = 200, long tick = 600) => Iceberg.Of(new MeteorCast(aimX - 100, aimZ, aimX, aimZ, tick), Rules(), Tps);

    static double HoledBy(double speed) => speed <= 1.2 ? 0.0 : Math.Min((speed - 1.2) * (speed - 1.2) * 0.5, 12.0);

    [Test]
    public void ItsNumbersAreTheUsersAnswers()
    {
        var r = Rules();
        Assert.AreEqual(84, r.IcebergLength, "three times the ship's 28 m");
        Assert.AreEqual(40, r.IcebergWidth);
        Assert.AreEqual(24, r.IcebergTop, "over her main mast's truck");
        Assert.AreEqual(40, r.IcebergKeel);
        Assert.AreEqual(1200, r.IcebergLastsSeconds, "20 minutes");
        Assert.AreEqual(900, r.IcebergCracksFrom, "cracking from 15");
        Assert.AreEqual(15, r.IcebergClearOf, "refused within 15 m of a boat or a swimmer");
        var b = Berg(tick: 600);
        Assert.AreEqual(600 + 8 * Tps, b.RisenAt);
        Assert.AreEqual(600 + 900 * Tps, b.CracksAt);
        Assert.AreEqual(600 + 1200 * Tps, b.CalvesAt);
        Assert.AreEqual(600 + 1260 * Tps, b.GoneAt);
        var far = Iceberg.Aim(new MeteorCast(0, 0, 0, 400, 0), r);
        Assert.That(far.z, Is.EqualTo(150).Within(1e-9), "past its reach it rises short along the line");
        Assert.IsTrue(far.isShort);
    }

    [Test]
    public void ItsLumpsFillItsWaterlineAndOneStandsAtItsTop()
    {
        foreach (var (x, z) in new[] { (300.0, 200.0), (-1234.0, 777.0), (5.0, -9000.0), (42.0, 42.0) })
        {
            var b = Berg(x, z);
            Assert.That(b.Lumps.Length, Is.InRange(5, 7));
            double front = b.Lumps.Max(l => l.Along + l.HalfLength), back = b.Lumps.Min(l => l.Along - l.HalfLength);
            double wide = b.Lumps.Max(l => 2 * l.HalfWidth);
            TestContext.Out?.WriteLine($"at ({x}, {z}): {b.Lumps.Length} lumps, {front - back:0.0} m long, {wide:0.0} m wide, its top {b.Lumps.Max(l => l.Top):0.0} m, its spur on the {(b.Spur > 0 ? "right" : "left")}");
            Assert.That(front - back, Is.InRange(82.0, 95.0));
            Assert.That(wide, Is.InRange(34.0, 40.0));
            Assert.AreEqual(24, b.Lumps.Max(l => l.Top));
            Assert.That(b.Lumps.Select(l => l.Piece).Distinct().Count(), Is.EqualTo(3), "three pieces when it calves");
        }
    }

    [Test]
    public void TheSameCastGivesTheSameShapeAndPlaceOnTwoThreads()
    {
        string Run()
        {
            var b = Berg(812.4, -77.9, 1234);
            b.Blow(1234, 7.3, -2.1);
            b.Blow(1234 + 360, -3.9, 8.8);
            var lumps = string.Join(";", b.Lumps.Select(l => $"{l.Along:R},{l.Across:R},{l.HalfLength:R},{l.HalfWidth:R},{l.Top:R},{l.Keel:R},{l.Piece}"));
            var places = string.Join(";", Enumerable.Range(0, 130).Select(k => b.AtStepMm(k, (x, z) => 200.0)));
            return $"{b.WayX:R} {b.WayZ:R} {b.Spur} {lumps} {places}";
        }
        var one = Task.Run(Run);
        var two = Task.Run(Run);
        Task.WaitAll(one, two);
        Assert.AreEqual(one.Result, two.Result);
    }

    [Test]
    public void ALegHeardLateGivesTheSamePlaceAsOneHeardInTime()
    {
        var inTime = Berg();
        inTime.Blow(600, 9, 0);
        inTime.Blow(600 + 600, 0, 9);
        var late = Berg();
        late.Blow(600, 9, 0);
        var early = late.At(600 + 900);
        late.Blow(600 + 600, 0, 9);
        Assert.AreEqual(inTime.At(600 + 1800), late.At(600 + 1800));
        Assert.AreNotEqual(early, late.At(600 + 900), "the late leg moves what was worked out without it");
    }

    [Test]
    public void TwentyMinutesDownAFreshBreezeItHasMoved220Metres()
    {
        var b = Berg(0, 0, 0);
        b.Blow(0, 9, 0);
        var (x, z) = b.At(b.CalvesAt);
        TestContext.Out?.WriteLine($"a fresh breeze of 9 m/s: {x:0.0} m in 20 minutes, {b.DriftShare * 9:0.00} m/s");
        Assert.That(x, Is.EqualTo(216).Within(1));
        Assert.That(z, Is.EqualTo(0).Within(1e-9));
        Assert.That(b.At(b.CalvesAt / 2).x, Is.EqualTo(108).Within(1), "it goes at its pace, not in a jump");
    }

    [Test]
    public void AgroundItStays()
    {
        var b = Berg(0, 0, 0);
        b.Blow(0, 9, 0);
        Func<double, double, double> depth = (x, z) => x > 100 ? 20 : 300;
        var stopped = b.At(3600, depth);
        var later = b.At(b.CalvesAt, depth);
        double end = b.Outline(stopped.x, stopped.z).Max(p => p.x);
        TestContext.Out?.WriteLine($"a bed 20 m deep from x = 100: stopped at {stopped.x:0.0}, its waterline's end at {end:0.0}; 20 minutes on {later.x:0.0}");
        Assert.That(end, Is.InRange(98.0, 100.0), "it stops where its waterline meets the shallow bed");
        Assert.AreEqual(stopped, later);
        Assert.IsTrue(b.AgroundBy(b.CalvesAt));
        b.Blow(5000, -9, 0);
        Assert.AreEqual(stopped, b.At(b.CalvesAt, depth), "a wind the other way does not float it off");
    }

    [Test]
    public void ItIsRefusedWithin15MetresOfABoatOrOnLand()
    {
        var b = Berg(0, 0, 0);
        var (endX, endZ) = b.Local(42 + 10, 0);
        var (clearX, clearZ) = b.Local(42 + 16, 0);
        Assert.IsFalse(b.ClearOfAll(new[] { (endX, endZ) }, b.X, b.Z), "a boat 10 m off its end");
        Assert.IsTrue(b.ClearOfAll(new[] { (clearX, clearZ) }, b.X, b.Z), "a boat 16 m off its end");
        var (sideX, sideZ) = b.Local(0, 20 + 14);
        Assert.IsFalse(b.ClearOfAll(new[] { (sideX, sideZ) }, b.X, b.Z), "a swimmer 14 m off its side");
        Assert.IsTrue(b.OnLand((x, z) => b.Within(x, z, 0, 0).along > 40), "its end on land");
        Assert.IsFalse(b.OnLand((x, z) => b.Within(x, z, 0, 0).along > 44));
    }

    [Test]
    public void ItCracksAtFifteenMinutesCalvesAtTwentyAndSinks()
    {
        var b = Berg(tick: 0);
        Assert.AreEqual(0, b.RiseShare(0));
        Assert.AreEqual(1, b.RiseShare(8 * Tps));
        Assert.IsFalse(b.Cracking(899 * Tps));
        Assert.IsTrue(b.Cracking(900 * Tps));
        Assert.IsTrue(b.Calved(1200 * Tps));
        Assert.IsFalse(b.Gone(1259 * Tps));
        Assert.IsTrue(b.Gone(1260 * Tps));
        Assert.AreEqual(0.5, b.SinkShare(1230 * Tps), 1e-9);
    }

    [Test]
    public void AStrikeAtThreeKnotsScrapesAndAtEightBreaksOnePatch()
    {
        double knot = 0.5144, onePatch = HoledBy(4);
        TestContext.Out?.WriteLine($"one patch {onePatch:0.00} L/s; 3 knots {HoledBy(3 * knot):0.000} L/s, 8 knots {HoledBy(8 * knot):0.00} L/s");
        Assert.AreEqual(0, Iceberg.BrokenPatches(HoledBy(3 * knot), onePatch));
        Assert.AreEqual(1, Iceberg.BrokenPatches(HoledBy(8 * knot), onePatch));
        Assert.AreEqual(3, Iceberg.BrokenPatches(HoledBy(6.5), onePatch));
        Assert.IsFalse(Iceberg.ThrowsDown(3 * knot, Rules()), "a scrape throws nobody down");
        Assert.IsTrue(Iceberg.ThrowsDown(8 * knot, Rules()));
    }

    [Test]
    public void ABergAfloatSentToOneWhoJoinsIsTheSameBergInTheSamePlace()
    {
        var host = Iceberg.Of(new MeteorCast(212.125, -40.5, 312.75, 10.0625, 900, 2), Rules(), Tps);
        host.Blow(900, 3.2, -1.1);
        host.Blow(900 + 60 * Tps, -2.4, 4.75);
        host.Blow(900 + 120 * Tps, 0.6, 0.3);
        host.CalveAt(900 + 600 * Tps);
        string sent = host.Afloat();
        var cast = Iceberg.CastOf(sent);
        Assert.AreEqual(host.Cast.Tick, cast.Tick);
        Assert.AreEqual(host.Cast.AimX, cast.AimX);
        Assert.AreEqual(host.Cast.AimZ, cast.AimZ);
        Assert.AreEqual(host.Cast.Charge, cast.Charge);
        var joiner = Iceberg.Of(cast, Rules(), Tps);
        Assert.AreEqual(3, joiner.Take(sent));
        Assert.AreEqual(host.Legs, joiner.Legs);
        Assert.AreEqual(host.CalvesAt, joiner.CalvesAt);
        Assert.AreEqual(host.GoneAt, joiner.GoneAt);
        foreach (double tick in new[] { 900.0, 900 + 30.0 * Tps, 900 + 200.0 * Tps, 900 + 590.0 * Tps })
        {
            var (hx, hz) = host.At(tick);
            var (jx, jz) = joiner.At(tick);
            Assert.AreEqual(hx, jx, 0.005, $"x at tick {tick}");
            Assert.AreEqual(hz, jz, 0.005, $"z at tick {tick}");
        }
        Assert.AreEqual(0, joiner.Take(sent), "taking it again changes nothing");
    }
}
