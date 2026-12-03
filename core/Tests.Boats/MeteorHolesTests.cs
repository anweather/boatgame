// A meteor that lands on the ship tears holes in her (X26; the user, 2026-12-01: "Yes, holes where it lands"): on her real patches (BoatPatches.Ship), mid-deck it breaks the planks of her deck within tear.radius of where it lands and none of her hull, near the rail her side too, at its tarred planks' share; nothing under her deck takes the burst's heat, and the wood round the hole chars and catches by the patch rules; the holes over her waterline leak only when the sea comes over them; the same strike gives the same broken set and the same patches' hash every time.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

public class MeteorHolesTests
{
    public const string TornGolden = "a258f6f2", HashGolden = "40A0801EDAC8328E";

    static string Folder()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string rel = Path.Combine("unity", "Assets", "StreamingAssets", "Chemistry");
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, rel, StrikeRules.FileName))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "the game's strike rules, " + rel);
        return Path.Combine(dir.FullName, rel);
    }

    sealed class Waters : IStrikeTargets
    {
        public readonly List<IStruckBoat> boats = new List<IStruckBoat>();

        public IReadOnlyList<IStruckBoat> Boats => boats;

        public double SurfaceAt(double x, double z) => ShipPlan.Waterline;

        public StrikeGround GroundAt(double x, double z) => StrikeGround.Sea;
    }

    sealed class Landing
    {
        public Patches Set;
        public MeteorStrike Strike;
        public StrikePatches Sink;
        public int[] Torn;
        public int HullTorn, DeckTorn, Heated, ShelteredHeated;
    }

    static Landing Land(double x, double z)
    {
        string folder = Folder();
        var spell = MeteorSpell.FromRules(File.ReadAllText(Path.Combine(folder, MeteorSpell.SpellsFile)), File.ReadAllText(Path.Combine(folder, MeteorSpell.SimFile)));
        var rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(folder, StrikeRules.FileName)));
        var set = BoatPatches.Ship();
        var ship = new PatchedBoat(1, set, new PatchWeather(set), p => p, p => p, p => Math.Abs(p.z) <= ShipPlan.Length / 2f && Math.Abs(p.x) <= ShipPlan.Breadth / 2f, ShipPlan.MainDeck, skin => BoatPatches.RoleOf(skin).part == BoatPatches.Part.Other);
        var sea = new Waters();
        sea.boats.Add(ship);
        var sink = new StrikePatches(id => id == 1 ? set : null);
        var play = new MeteorPlay(spell, rules, sink);
        play.Cast(new MeteorCast(x - 60, z, x, z, 600), (gx, gz) => ShipPlan.MainDeck);
        var strike = play.Land(611, sea).Single();
        var hit = strike.Boats.Single();
        var l = new Landing { Set = set, Strike = strike, Sink = sink, Torn = hit.Torn.ToArray(), Heated = hit.Heat.Count };
        foreach (int i in l.Torn)
        {
            if (BoatPatches.RoleOf(set.SkinOf(i)).part == BoatPatches.Part.Hull) l.HullTorn++;
            else l.DeckTorn++;
        }
        l.ShelteredHeated = hit.Heat.Count(h => ship.Sheltered(h.Patch));
        return l;
    }

    static float RailAt(float z) => HullPlan.HalfWidthAt(ShipPlan.Lines, z, ShipPlan.MainDeck);

    static (int scorched, int burning, int burnt) After(Patches set, float seconds)
    {
        int steps = (int)Math.Round(seconds / set.StepSeconds);
        for (int k = 0; k < steps; k++) set.Step(0);
        return (set.CountOf(set.Scorched), set.BurningCount, set.CountOf(set.BurntThrough));
    }

    static string Fnv(IEnumerable<int> torn)
    {
        uint hash = 2166136261;
        foreach (int i in torn)
            for (int b = 0; b < 4; b++)
            {
                hash ^= (byte)(i >> (8 * b));
                hash *= 16777619;
            }
        return hash.ToString("x8");
    }

    [Test]
    public void MidDeckItTearsHerDeckAndNotHerHull()
    {
        var l = Land(0, 3);
        var (scorched, burning, burnt) = After(l.Set, 10f);
        TestContext.Out?.WriteLine($"mid-deck at (0, 3), the burst at {l.Strike.Y:0.00} m: {l.Torn.Length} torn ({l.DeckTorn} deck, {l.HullTorn} hull), {l.Heated} heated ({l.ShelteredHeated} sheltered); 10 s on: {scorched} scorched, {burning} burning, {burnt} burnt through, {l.Set.CountOf(l.Set.Broken)} broken");
        Assert.That(l.Strike.On, Is.EqualTo(StrikeOn.Boat));
        Assert.That(l.Strike.Y, Is.EqualTo(ShipPlan.MainDeck).Within(0.01), "the burst stands on her main deck");
        Assert.That(l.HullTorn, Is.Zero, "her sides are 3.5 m off: past the tarred planks' 1.2 m");
        Assert.That(l.DeckTorn, Is.InRange(80, 140), "a hole about 3 m across in 25 cm planks");
        Assert.That(l.Sink.Broken, Is.EqualTo(l.Torn.Length));
        Assert.That(l.ShelteredHeated, Is.Zero, "nothing under her deck takes the burst's heat");
        foreach (int i in l.Torn) Assert.That(l.Set.PlaceOf(i).y, Is.GreaterThan(ShipPlan.LowerDeck + 0.5f), "her lower deck is not torn");
        Assert.That(burning, Is.GreaterThan(0), "the dry planks round the hole catch");
        Assert.That(scorched, Is.GreaterThan(burning), "and more char than catch");
    }

    [Test]
    public void NearTheRailItTearsHerSideTooOverHerWaterline()
    {
        float rail = RailAt(3f);
        var l = Land(rail - 0.4f, 3);
        var hull = BoatFire.HullOf(l.Set);
        float lowest = l.Torn.Where(i => BoatPatches.RoleOf(l.Set.SkinOf(i)).part == BoatPatches.Part.Hull).Select(i => l.Set.PlaceOf(i).y).DefaultIfEmpty(float.NaN).Min();
        var (_, leaksUpright, litresUpright) = BoatFire.Leak(l.Set, hull, l.Set.Broken, _ => ShipPlan.Waterline);
        float overLowest = lowest + 0.3f;
        var (_, leaksAwash, litresAwash) = BoatFire.Leak(l.Set, hull, l.Set.Broken, _ => overLowest);
        var (_, leaksHeeled, litresHeeled) = BoatFire.Leak(l.Set, hull, l.Set.Broken, BoatFire.StillSea(ShipPlan.Waterline, 25f));
        var (scorched, burning, _) = After(l.Set, 10f);
        TestContext.Out?.WriteLine($"near the rail at ({rail - 0.4f:0.00}, 3): {l.Torn.Length} torn ({l.DeckTorn} deck, {l.HullTorn} hull, the lowest {lowest - ShipPlan.Waterline:0.00} m over her waterline), {l.Heated} heated; upright {leaksUpright} leaking {litresUpright:0.00} L/s; heeled 25 degrees onto it {leaksHeeled} leaking {litresHeeled:0.00} L/s; the sea 0.3 m over the lowest {leaksAwash} leaking {litresAwash:0.00} L/s; 10 s on: {scorched} scorched, {burning} burning");
        Assert.That(l.HullTorn, Is.GreaterThan(0), "the burst reaches over the rail: her side is torn");
        Assert.That(l.DeckTorn, Is.GreaterThan(0));
        Assert.That(lowest, Is.GreaterThan(ShipPlan.Waterline), "the side's hole stays over her waterline");
        Assert.That(leaksUpright, Is.Zero, "upright on a still sea she does not leak");
        Assert.That(leaksAwash, Is.GreaterThan(0), "a crest over the hole comes in (B373)");
        Assert.That(litresAwash, Is.GreaterThan(Bilge.HoledBy(BoatFire.HoleIsABlowOf) * 0.5f));
    }

    [Test]
    public void TheSameStrikeBreaksTheSameSetAndGivesTheSameHash()
    {
        var a = Land(0, 3);
        var b = Land(0, 3);
        var rail = Land(RailAt(3f) - 0.4f, 3);
        After(a.Set, 10f);
        After(b.Set, 10f);
        string torn = Fnv(a.Torn.Concat(rail.Torn));
        TestContext.Out?.WriteLine($"torn {torn}, the patches' hash 10 s on {a.Set.Hash():X16}");
        Assert.That(b.Torn, Is.EqualTo(a.Torn));
        Assert.That(b.Set.Hash(), Is.EqualTo(a.Set.Hash()));
        Assert.That(torn, Is.EqualTo(TornGolden));
        Assert.That(a.Set.Hash().ToString("X16"), Is.EqualTo(HashGolden));
    }
}
