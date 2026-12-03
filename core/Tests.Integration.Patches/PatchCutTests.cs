using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Boats and village buildings cut into patches (D38, X12): the raft, the dugout, the village canoe and the ship, a hut and the dock, each in skins linked where its parts touch, cut the same every time; a fire lit at the foot of the ship's main mast reaches her sail, the deck 2 m off and the lower deck, and one lit at a hut's door its thatch, in seconds the tables give.
public class PatchCutTests
{
    const float ReckonedShip = 20000f;
    static readonly HutPlan.Hut AHut = HutPlan.Of(1, Vector3.zero, 30f, 0);
    const float DockWalk = 2.4f, DockLength = 16.5f, DockHead = 7f, DockDepth = 2.6f;

    static readonly (string name, System.Func<Patches> cut)[] Things =
    {
        ("the raft", BoatPatches.Raft),
        ("the dugout", BoatPatches.Dugout),
        ("the village canoe", BoatPatches.VillageCanoe),
        ("the ship", BoatPatches.Ship),
        ("a hut", () => BuildingPatches.Hut(AHut)),
        ("the dock", () => BuildingPatches.Dock(DockWalk, DockLength, DockHead, DockDepth)),
    };

    static Patches.Skin Named(Patches set, string name) => set.Skins.First(s => s.name == name);

    static int Nearest(Patches set, Patches.Skin skin, Vector3 to)
    {
        int best = -1;
        float most = float.MaxValue;
        for (int i = skin.first; i < skin.End; i++)
        {
            float d = (set.PlaceOf(i) - to).sqrMagnitude;
            if (d < most)
            {
                most = d;
                best = i;
            }
        }
        return best;
    }

    [Test]
    public void EachThingIsCutIntoSkinsPatchesAndLinks()
    {
        TestContext.Out?.WriteLine("| the thing | skins | patches | links (each way) | cross-skin links | its skins |");
        TestContext.Out?.WriteLine("|---|---|---|---|---|---|");
        foreach (var (name, cut) in Things)
        {
            var set = cut();
            int across = 0;
            var into = new List<int>();
            for (int i = 0; i < set.Count; i++)
            {
                set.LinksOf(i, into);
                across += into.Count(j => set.SkinOf(j) != set.SkinOf(i));
            }
            string skins = string.Join("; ", set.Skins.Select(s => $"{s.name} {s.Count}"));
            TestContext.Out?.WriteLine($"| {name} | {set.Skins.Count} | {set.Count} | {set.Links / 2} | {across / 2} | {skins} |");
            Assert.IsTrue(set.Skins.All(s => s.Count > 0), $"{name}: no empty skin");
            Assert.Greater(across, 0, $"{name}: its parts are linked");
            for (int i = 0; i < set.Count; i++) Assert.Greater(set.LinksOf(i, into), 0, $"{name}: patch {i} of {set.SkinOf(i).name} has a neighbour");
        }
        int ship = BoatPatches.Ship().Count;
        TestContext.Out?.WriteLine($"the ship: {ship} patches against X11's reckoned {ReckonedShip:0} ({ship / ReckonedShip:P0})");
        Assert.LessOrEqual(ship, ReckonedShip * 1.25f, "near the count X11's step was measured at");
    }

    [Test]
    public void EachCutTwiceGivesTheSameHash()
    {
        foreach (var (name, cut) in Things)
        {
            ulong a = cut().ShapeHash(), b = cut().ShapeHash();
            TestContext.Out?.WriteLine($"{name}: {a:x16}");
            Assert.AreEqual(a, b, name);
        }
        Assert.AreNotEqual(BoatPatches.Raft().ShapeHash(), BoatPatches.Dugout().ShapeHash());
    }

    static string S(float t) => float.IsPositiveInfinity(t) ? "not in an hour" : $"{t:0} s ({t / 60f:0.0} min)";

    [Test]
    public void AFireAtTheFootOfTheMainMastReachesTheSailTheDeckAndTheLowerDeck()
    {
        var set = BoatPatches.Ship();
        var m = ShipPlan.MainMast;
        var main = Named(set, "main deck");
        var lower = Named(set, "lower deck");
        var course = Named(set, $"{m.name}, the course");
        var mast = Named(set, m.name);
        int lit = Nearest(set, main, new Vector3(0f, ShipPlan.MainDeck, m.z - m.diameter * 0.5f - 0.15f));
        int twoOff = Nearest(set, main, set.PlaceOf(lit) + Vector3.right * 2f);
        Assert.IsTrue(set.Light(lit));
        float mastAt = float.PositiveInfinity, sail = float.PositiveInfinity, deck = float.PositiveInfinity, below = float.PositiveInfinity;
        for (int s = 0; s < 4 * 3600; s++)
        {
            set.Step(0f);
            float t = (float)set.Seconds;
            if (float.IsPositiveInfinity(mastAt) && set.CountOf(set.Caught, mast) > 0) mastAt = t;
            if (float.IsPositiveInfinity(sail) && set.CountOf(set.Caught, course) > 0) sail = t;
            if (float.IsPositiveInfinity(deck) && set.Caught(twoOff)) deck = t;
            if (float.IsPositiveInfinity(below) && set.CountOf(set.Caught, lower) > 0) below = t;
            if (!float.IsPositiveInfinity(sail + deck + below)) break;
        }
        TestContext.Out?.WriteLine($"a fire lit on the main deck at the foot of the {m.name}, dry, no wind, nobody at it:");
        TestContext.Out?.WriteLine("| it reaches | after |");
        TestContext.Out?.WriteLine("|---|---|");
        TestContext.Out?.WriteLine($"| the mast | {S(mastAt)} |");
        TestContext.Out?.WriteLine($"| the course (the lower sail), set | {S(sail)} |");
        TestContext.Out?.WriteLine($"| the main deck 2 m off | {S(deck)} |");
        TestContext.Out?.WriteLine($"| the lower deck, down the mast | {S(below)} |");
        TestContext.Out?.WriteLine($"{set.CountOf(set.Caught)} of {set.Count} patches caught by then");
        Assert.Less(mastAt, sail, "up the mast before the sail");
        Assert.Less(deck, 3600f);
        Assert.Less(sail, 3600f);
        Assert.Less(below, 3600f);
    }

    [Test]
    public void AFireAtAHutsDoorReachesItsThatch()
    {
        var set = BuildingPatches.Hut(AHut);
        var wall = Named(set, "the hut's wall");
        var roof = Named(set, "the hut's thatch");
        var door = AHut.Door;
        var near = Enumerable.Range(wall.first, wall.Count).OrderBy(i => (set.PlaceOf(i) - door).sqrMagnitude).Take(2).ToList();
        foreach (int i in near) Assert.IsTrue(set.Light(i));
        float first = float.PositiveInfinity, half = float.PositiveInfinity, all = float.PositiveInfinity;
        for (int s = 0; s < 4 * 3600 && float.IsPositiveInfinity(all); s++)
        {
            set.Step(0f);
            float t = (float)set.Seconds;
            int caught = set.CountOf(set.Caught, roof);
            if (float.IsPositiveInfinity(first) && caught > 0) first = t;
            if (float.IsPositiveInfinity(half) && caught * 2 >= roof.Count) half = t;
            if (caught == roof.Count) all = t;
            if (set.BurningCount == 0) break;
        }
        TestContext.Out?.WriteLine($"a hut {AHut.Across:0.0} m across, its wall {AHut.wall:0.00} m, eaves {AHut.eaves:0.00}, peak {AHut.peak:0.00}: lit at the foot of its doorway, dry, no wind:");
        TestContext.Out?.WriteLine("| the thatch | after |");
        TestContext.Out?.WriteLine("|---|---|");
        TestContext.Out?.WriteLine($"| its first patch burns | {S(first)} |");
        TestContext.Out?.WriteLine($"| half of it | {S(half)} |");
        TestContext.Out?.WriteLine($"| all of it | {S(all)} |");
        Assert.Less(first, 3600f, "the roof burns");
        Assert.Less(first, half);
    }
}
