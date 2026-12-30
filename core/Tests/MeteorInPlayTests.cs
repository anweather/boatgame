// The meteor module's plain rules in play (R47, moved out of its MonoBehaviours): the iceberg's facets and how it rides, a calving's slab, the rules read and a running rogue's line, the berg's strike and deck watch, the charm in the hand, a storm's dangers and a meteor on the ice. On the game's strikes.json, without Unity.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class MeteorInPlayTests
{
    const int Tps = 6;

    static (StrikeSpell spell, StrikeRules rules)? read;

    static (StrikeSpell spell, StrikeRules rules) Read() => read ??= MeteorRules.Read(ChemistryTests.RulesFolder());

    static Iceberg Berg() => Iceberg.Of(new MeteorCast(200, 200, 300, 200, 600), Read().rules, Tps);

    [Test]
    public void AnIcebergsFacetsAreWholeTrianglesInItsThreeLooksAndLevelsGoByDistance()
    {
        var b = Berg();
        foreach (IcebergFacets.Level level in System.Enum.GetValues(typeof(IcebergFacets.Level)))
        {
            var subs = new[] { new List<int>(), new List<int>(), new List<int>() };
            var verts = IcebergFacets.Piece(b, 0, level, true, subs);
            Assert.Greater(verts.Count, 0, level.ToString());
            Assert.AreEqual(verts.Count, subs.Sum(s => s.Count), "each facet its own three corners");
            if (level == IcebergFacets.Level.Block) Assert.AreEqual(0, subs[2].Count, "far off, plain boxes, no spur");
            else Assert.Greater(subs[2].Count, 0, "the spur and the keel under the sea");
        }
        var whole = new[] { new List<int>(), new List<int>(), new List<int>() };
        var plain = new[] { new List<int>(), new List<int>(), new List<int>() };
        Assert.Greater(IcebergFacets.Piece(b, 0, IcebergFacets.Level.Whole, false, whole).Count, IcebergFacets.Piece(b, 0, IcebergFacets.Level.Plain, false, plain).Count);
        Assert.AreEqual(IcebergFacets.Level.Whole, IcebergFacets.LevelAt(300f));
        Assert.AreEqual(IcebergFacets.Level.Plain, IcebergFacets.LevelAt(300.5f));
        Assert.AreEqual(IcebergFacets.Level.Block, IcebergFacets.LevelAt(601f));
        var hull = IcebergFacets.HullPoints(b, b.Lumps[0]);
        Assert.AreEqual(3 * IcebergFacets.PlainSides + 1, hull.Count, "three plain rings and the top");
        Assert.AreEqual(3 * (hull.Count - 2), IcebergFacets.HullTriangles(hull.Count).Count);
        Assert.AreEqual(8, IcebergFacets.SpurCorners(b).Length);
    }

    [Test]
    public void AnIcebergRidesLevelOnAFlatSeaAndItsPiecesPartAsItSinks()
    {
        var b = Berg();
        var (at, tilt) = IcebergFloat.Where(b, b.RisenAt + 10, null, (x, z) => 0.5f);
        Assert.That(at.y, Is.EqualTo(0.5f).Within(1e-4f), "risen, its waterline at the sea's");
        Assert.That(Mathf.Abs(tilt.x) + Mathf.Abs(tilt.y) + Mathf.Abs(tilt.z), Is.LessThan(1e-5f), "no slope under it, no tilt");
        var (under, _) = IcebergFloat.Where(b, b.Cast.Tick, null, (x, z) => 0f);
        Assert.Less(under.y, -(float)b.Top, "before it rises it is under the sea");
        int spur = IcebergFloat.SpurPiece(b);
        double nearest = b.Lumps.Min(l => System.Math.Abs(l.Along));
        Assert.IsTrue(b.Lumps.Any(l => l.Piece == spur && System.Math.Abs(l.Along) == nearest), "the spur on the piece of the lump nearest its middle");
        var middle = IcebergFloat.PieceMiddle(b, 0);
        var (still, turn) = IcebergFloat.Sunk(b, middle, 0, 0f);
        Assert.AreEqual(Vector3.zero, still);
        var (sunk, _) = IcebergFloat.Sunk(b, middle, 0, 1f);
        Assert.Less(sunk.y, -(float)b.Top, "sunk at the end");
        var (way, side) = IcebergFloat.GrowlersWay(b, Vector2.zero);
        Assert.That(Vector2.Dot(way, side), Is.EqualTo(0f).Within(1e-6f));
        var g = IcebergFloat.Growler(b, Read().rules, way, side, 0);
        Assert.That(g.size, Is.InRange(1f, 3f));
    }

    [Test]
    public void ACalvingsSlabIsFreshAMomentAfterItFallsAndReadsTheWallsFaceBetweenRows()
    {
        Assert.AreEqual(0f, CalvingSlab.Freshness(-1f));
        Assert.AreEqual(1f, CalvingSlab.Freshness(1.5f), 1e-3f);
        Assert.AreEqual(0f, CalvingSlab.Freshness(CalvingSlab.Fresh));
        var c = new IceCalving.Calving { stretch = 3, k = 7 };
        Assert.AreEqual((3L << 32) ^ 7, CalvingSlab.KeyOf(c));
        var outward = new float[IceStrip.Rows];
        var up = new float[IceStrip.Rows];
        for (int i = 0; i < IceStrip.Rows; i++)
        {
            outward[i] = i;
            up[i] = i * 10f;
        }
        Assert.AreEqual(2.5f, CalvingSlab.OutwardAt(outward, up, 25f), 1e-5f);
        Assert.AreEqual(outward[IceStrip.FaceRowsTop], CalvingSlab.OutwardAt(outward, up, 1e6f));
        var s = new CalvingShown { plan = new IceCalving.Calving { at = 100.0 }, falls = 2f };
        Assert.AreEqual(609L, CalvingSlab.RingTick(s, Tps), "its ring at four fifths of its fall");
    }

    static long CompiledBy(System.Action play)
    {
        long before = System.Runtime.JitInfo.GetCompiledMethodCount(currentThread: true);
        play();
        return System.Runtime.JitInfo.GetCompiledMethodCount(currentThread: true) - before;
    }

    [TestCase(StrikeOn.Sea)]
    [TestCase(StrikeOn.Boat)]
    [TestCase(StrikeOn.Cells)]
    public void TheFirstCastInPlayFindsItsMethodsCompiled(StrikeOn on)
    {
        var r = Read();
        MeteorRules.Warmed(r);
        MeteorStrike strike = null;
        long compiled = CompiledBy(() => strike = MeteorRules.PlayedOnce(r, on));
        TestContext.Out?.WriteLine($"a cast on {on} after the warming compiled {compiled} methods");
        Assert.AreEqual(on, strike.On);
        Assert.That(on != StrikeOn.Sea || strike.Wave != null, "a ring wave");
        Assert.That(on != StrikeOn.Boat || strike.Boats[0].Torn.Count > 0 && strike.Boats[0].Heat.Count > 0, "the deck torn and heated");
        Assert.LessOrEqual(compiled, 1, "its own call at most");
    }

    [Test]
    public void NothingAsksForAMethodToBeCompiledWithoutCallingIt()
    {
        string scripts = Path.Combine(ChemistryTests.RulesFolder(), "..", "..", "Boat", "Scripts");
        Assert.IsEmpty(Directory.GetFiles(scripts, "*.cs", SearchOption.AllDirectories).Where(f => File.ReadAllText(f).Contains("RuntimeHelpers.PrepareMethod")), "Unity's Mono compiles nothing for it");
    }

    [Test]
    public void TheRulesReadAreWarmedAndARunningRoguesLineReadsBackToTheBit()
    {
        var r = Read();
        Assert.AreSame(r.rules, MeteorRules.Warmed(r).rules);
        var from = new Vector3(1.1f, -2.25f, 3.3333333f);
        var aim = new Vector3(-4f, 0f, 1e-7f);
        var line = MeteorRules.RunningLine(from, aim, 1234, MeteorsCodes.FreakSent, 0xDEADBEEFUL);
        Assert.IsTrue(MeteorRules.RunningOf(line, out var f, out var a, out long tick, out int on, out ulong fate));
        Assert.AreEqual(from, f);
        Assert.AreEqual(aim, a);
        Assert.AreEqual(1234, tick);
        Assert.AreEqual(MeteorsCodes.FreakSent, on);
        Assert.AreEqual(0xDEADBEEFUL, fate);
        Assert.IsTrue(MeteorRules.RunningOf("1 2 3 4 5 6 7 8", out _, out _, out _, out _, out fate));
        Assert.AreEqual(0UL, fate, "an older line has no fate");
        Assert.IsFalse(MeteorRules.RunningOf("1 2 3", out _, out _, out _, out _, out _));
        var play = new MeteorPlay(r.spell, r.rules, new StrikeTally());
        var flight = play.Cast(new MeteorCast(0, 0, 0, 50, 0), (x, z) => 0.0);
        var landings = new List<(double x, double z, double reach)>();
        Assert.IsTrue(MeteorRules.Contains(play.Flying, flight));
        Assert.IsFalse(MeteorRules.Landings(play, flight.Fall.LandsAt - 1, landings));
        Assert.IsTrue(MeteorRules.Landings(play, flight.Fall.LandsAt, landings));
        Assert.AreEqual(1, landings.Count);
    }

    static class MeteorsCodes
    {
        public const int FreakSent = -31;
    }

    [Test]
    public void ABergsStrikeClosesAlongTheWayToItAndBouncesAwayAndTheDeckWatchesASuddenStop()
    {
        Assert.AreEqual(3f, IcebergsPlan.Closing(new Vector3(3f, 5f, 0f), new Vector3(10f, -2f, 0f)), 1e-5f);
        Assert.AreEqual(5f, IcebergsPlan.Closing(new Vector3(3f, 9f, 4f), Vector3.zero), 1e-5f, "on top of it, the whole speed");
        var push = IcebergsPlan.Bounce(new Vector3(1f, 0f, 0f), new Vector3(-2f, 0f, 0f), new Vector3(-1f, 0f, 0f), new Vector3(-2f, 0f, 0f), 2f, 0.5);
        Assert.AreEqual(1f, (new Vector3(-2f, 0f, 0f) + push).x * -1f, 1e-5f, "away from the berg, toward the boat, at half the speed it closed with");
        Assert.AreEqual(0.123, IcebergsPlan.Rounded(0.1234f), 1e-12);
        var ends = IcebergsPlan.Ends(new Vector3(10f, 1f, 0f), new Vector3(0f, 1f, 1f), 8f);
        Assert.AreEqual(new Vector3(10f, 1f, -4f), ends[0]);
        Assert.AreEqual(new Vector3(10f, 1f, 4f), ends[2]);
        var deck = new IcebergsPlan.DeckWatch();
        Assert.AreEqual(4f, deck.Lost(0f, 4f));
        Assert.AreEqual(4f, deck.Lost(0.3f, 0.5f), "the fastest within the half second");
        Assert.AreEqual(0.5f, deck.Lost(0.9f, 0.5f), "forgotten after it");
        Assert.IsFalse(deck.CopiedSpeed(1f, Vector3.zero, out _));
        Assert.IsTrue(deck.CopiedSpeed(1.15f, new Vector3(0.45f, 0f, 0.6f), out float speed));
        Assert.AreEqual(5f, speed, 1e-3f, "a copy's speed from its places");
    }

    [Test]
    public void ACharmInTheHandIsNamedColouredAndAimedByItsKind()
    {
        Assert.AreEqual("Wave charm", CharmHeld.Name("wave"));
        Assert.AreEqual("METEOR CHARM", CharmHeld.Says("meteor"));
        Assert.IsTrue(CharmShelfPlan.Kinds.Where(CharmHeld.Gives).Count() == 4);
        Assert.IsFalse(CharmHeld.Gives("anchor"));
        Assert.AreNotEqual(CharmHeld.Colour("wave"), CharmHeld.Colour("meteor"));
        var ring = new Vector3[(int)CharmHeld.RingSteps];
        CharmHeld.Ring(ring, new Vector3(5f, 9f, 5f), 3f);
        Assert.IsTrue(ring.All(p => Mathf.Abs(new Vector2(p.x - 5f, p.z - 5f).magnitude - 3f) < 1e-4f && p.y == 0f));
        var r = Read();
        Assert.AreEqual((float)r.rules.LightningStrikingDistance, CharmHeld.AimRadius("lightning", r.spell, r.rules));
        Assert.Greater(CharmHeld.WaveRest(r.rules), 0f);
        Assert.AreEqual(0.25f, CharmHeld.RingWidth(Vector3.zero, Vector3.one, 0.25f));
        Assert.AreEqual(4f, CharmHeld.RingWidth(Vector3.zero, new Vector3(1000f, 0f, 0f), 0.25f), 1e-4f);
        Assert.AreEqual(1f, CharmHeld.Beat(CharmCasting.Stage.Half, 0.1f, 0.3f));
        float best = CharmHeld.LookedWithinDegrees;
        Assert.IsTrue(CharmHeld.Looked(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 1f), 2f, ref best));
        Assert.AreEqual(0f, best);
        Assert.IsFalse(CharmHeld.Looked(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 3f), 2f, ref best), "beyond the reach");
        Assert.AreEqual(0.7f, CharmHeld.RumbleLow(CharmCasting.Stage.Full));
        Assert.AreEqual(-1f, CharmHeld.RumbleUntil(CharmCasting.Stage.None, 0f, 5f));
        var disc = CharmHeld.Disc(8);
        Assert.Greater(disc[3 * 8 + 3].a, disc[0].a, "brighter in its middle");
        Assert.AreEqual(CharmHeld.GlowSize(0.1f, 1f), 0.1f * CharmHeld.HaloMost, 1e-6f);
        Assert.AreEqual(1f, CharmHeld.SeenSize(5f, 0.1f, 0.65f, false, 60f, 1.5f), 1e-6f, "another's glow kept off the eyes");
    }

    [Test]
    public void AStormsRoguesAreLookedForEachSecondAndABoatsDriftIsKept()
    {
        double watched = double.NaN;
        Assert.IsFalse(StormsInPlay.Watched(ref watched, 10.0, out _), "the first look only starts the watch");
        Assert.IsFalse(StormsInPlay.Watched(ref watched, 10.5, out _));
        Assert.IsTrue(StormsInPlay.Watched(ref watched, 11.2, out double from));
        Assert.AreEqual(10.0, from);
        Assert.IsFalse(StormsInPlay.Watched(ref watched, 100.0, out _), "a jump of the clock starts it again");
        Assert.AreEqual(Vector2.up, StormsInPlay.Way(Vector3.zero));
        Assert.IsTrue(StormsInPlay.Near(new Vector3(1000f, 50f, 0f), Vector3.zero));
        Assert.IsFalse(StormsInPlay.Near(new Vector3(1600f, 0f, 0f), Vector3.zero));
        var drifts = new StormsInPlay.Drifts<string>();
        drifts.Keep("raft", 0.0, Vector3.zero);
        Assert.AreEqual(Vector3.zero, drifts.Drift("raft", 4.0, new Vector3(8f, 3f, 0f)), "one place known, no drift");
        drifts.Keep("raft", 2.0, new Vector3(4f, 0f, 0f));
        Assert.AreEqual(new Vector3(2f, 0f, 0f), drifts.Drift("raft", 4.0, new Vector3(8f, 3f, 0f)));
        Assert.AreEqual(0.5f, StormsInPlay.Flash(0.3f, 0f), 1e-5f);
        Assert.AreEqual(new Vector3(-1f, 0.5f, -3f), StormsInPlay.Station(2f, 0.5f, 7f, 0, -1));
        Assert.AreEqual(new Vector3(1f, 0.5f, 3f), StormsInPlay.Station(2f, 0.5f, 7f, StormsInPlay.CrestStations - 1, 1));
        var rules = Read().rules;
        Assert.IsNull(StormsInPlay.MastKnock(new Vector3(30f, 0f, 0f), Vector3.zero, 0f, rules), "far from her mast, not felt");
        Assert.IsNotNull(StormsInPlay.MastKnock(new Vector3(0.2f, 0f, 0f), Vector3.zero, 0f, rules), "at its foot, the side flash");
    }

    [Test]
    public void AMeteorFarFromTheIceStrikesNoIce()
    {
        int bitten = IceStruck.Bitten, shattered = IceStruck.Shattered;
        Assert.AreEqual(IceStruck.Struck.Nothing, IceStruck.Landed(1, 0f, IceWall.Line - IceDrift.FirstFrom - IceStruck.Looked - 100f, 20f, 50.0));
        Assert.AreEqual(bitten, IceStruck.Bitten);
        Assert.AreEqual(shattered, IceStruck.Shattered);
    }

    [Test]
    public void AStormRogueReadsAFreshDrift()
    {
        var drifts = new StormsInPlay.Drifts<string>();
        for (int s = 0; s < 8; s++) drifts.Keep("the raft", 5000.0 + s, new Vector3(s, 0f, 0f));
        drifts.ClockWentBack(5000.0 + 8.0, 4000.0);
        for (int s = 0; s < 8; s++) drifts.Keep("the raft", 4000.0 + s, new Vector3(0f, 0f, 2f * s));
        Assert.AreEqual(2f, drifts.Drift("the raft", 4000.0 + 7.0, new Vector3(0f, 0f, 14f)).z, 1e-3f);
    }
}
