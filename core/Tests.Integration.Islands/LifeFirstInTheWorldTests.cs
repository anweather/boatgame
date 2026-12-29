using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// World 1's chalk city as the game lays it with -land-first and -life-first (#1807): its island keeps what grows on it and is written and read back to the bit; its paving, signs and people are as well as without; nothing planted or cut stands in a house, on a street, in the slip or a garden; and the walls round an eye in its streets draw no more than they did.
[TestFixture, NonParallelizable]
public sealed class LifeFirstInTheWorldTests
{
    static System.Reflection.FieldInfo Given => typeof(CommandLine).GetField("given", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

    static LandFirstStands was, now;

    [OneTimeSetUp]
    public void Laid()
    {
        object given = Given.GetValue(null);
        Given.SetValue(null, new[] { CityFloors.Flag });
        LandFirstStands.HandIn();
        was = new LandFirstStands("chalk", 1);
        Given.SetValue(null, new[] { CityFloors.Flag, LifeFirst.Flag });
        LandFirstStands.HandIn();
        now = new LandFirstStands("chalk", 1);
        Given.SetValue(null, given);
    }

    [OneTimeTearDown]
    public void TakenBack()
    {
        LandFirst.By = null;
        was = now = null;
    }

    [Test]
    public void TheIslandKeepsWhatGrowsAndIsReadBackAsItWas()
    {
        Assert.That(was.shape.lived, Is.Null);
        Assert.That(was.plan.oldTrees, Is.Empty);
        Assert.That(now.shape.lived, Is.Not.Null);
        var bytes = KeptGraph.Write(now.shape.lived);
        var back = (GrownLand)KeptGraph.Read(bytes);
        Assert.That(back.grown, Is.EqualTo(now.shape.lived.grown));
        Assert.That(back.stood, Is.EqualTo(now.shape.lived.stood));
        TestContext.Out?.WriteLine($"{now.shape.lived.Bytes / 1024} KB kept in memory, {bytes.Length / 1024} KB written; homes {was.plan.Houses} to {now.plan.Houses}, towns with them");
        Assert.That(now.plan.Houses, Is.EqualTo(was.plan.Houses).Within(10).Percent);
    }

    [Test]
    public void ItsFloorItsSignsAndItsPeopleStandAsWell()
    {
        var floors = new FloorsRead(now.plan, now.shape);
        Assert.LessOrEqual(floors.bare, floors.asked * 0.00002f, floors.Said());
        Assert.LessOrEqual(floors.twice, floors.asked * 0.01f, floors.Said());
        var sights = new SightsRead(now.plan, now.shape);
        Assert.Zero(sights.holes + sights.inSquares + sights.together, sights.Said());
        var folk = new FolkRead(now.plan, now.shape, 1);
        Assert.LessOrEqual(folk.wet, 4, folk.Said());
        Assert.LessOrEqual(folk.crowded, folk.seen * 0.01f, folk.Said());
        Assert.GreaterOrEqual(folk.noonAtTheMarket, 15, folk.Said());
    }

    [Test]
    public void NothingPlantedStandsInAHouseOnAStreetOrInTheYard()
    {
        var plan = now.plan;
        var planted = new PlantedIsland();
        IslandPlantsHanded.Living(planted, now.shape.lived, plan);
        int off = 0;
        foreach (var s in now.shape.lived.stood)
        {
            if (planted.FromARound(s.at) < s.stem || plan.streets.Exists(o => o.way.Nearest(s.at, out _) < o.way.halfWidth + s.stem))
            {
                Assert.That(!s.old, $"the old tree at {s.at}");
                off++;
            }
            foreach (var p in plan.plots.Append(plan.shipyard)) Assert.That(new SquareOblong(p.at, p.front, p.width, p.depth).Off(s.at) > 0f || !s.old && off > 0, $"{s.kind} in {p.type.name} at {s.at}");
        }
        TestContext.Out?.WriteLine($"{off} of {now.shape.lived.stood.Count} left out; orchard trees at {string.Join(" ", now.shape.lived.stood.Where(s => s.kind == IslandPlant.Oak && !s.old).Select((s, k) => (s, k)).Where(o => o.k % 9 == 4).Select(o => $"{o.s.at.x:0},{o.s.at.y:0}"))}");
        Assert.That(off, Is.LessThan(now.shape.lived.stood.Count / 20), "what the slip's lane and the gardens take is left out when it is planted");
    }

    [Test]
    public void TheWallsDrawNoMoreThanTheyDid()
    {
        int before = Dearest(was), after = Dearest(now);
        TestContext.Out?.WriteLine($"walls and steps round the dearest eye: {before} triangles, now {after}");
        Assert.That(after, Is.LessThanOrEqualTo(before));
    }

    static int Dearest(LandFirstStands s)
    {
        var blocks = new CityBlocks();
        EarthworksLaid.Lay(s.plan, blocks, s.shape.beds.runs, s.shape.Height);
        StreetSteps.Lay(s.plan, blocks);
        int most = 0;
        foreach (var at in s.plan.areas.Select(a => a.at).Append(s.plan.market)) most = Math.Max(most, Round(blocks, new Vector3(at.x, s.shape.Height(at) + 1.65f, at.y)));
        return most;
    }

    static int Round(CityBlocks blocks, Vector3 eye)
    {
        KitMesh whole = new(), plain = new() { plain = true, plainBones = true, leavesWithin = true }, block = new();
        foreach (var k in blocks.kits)
        {
            float away = (k.corner - eye).magnitude;
            if (away < EarthworksLaid.WholeTo) whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
            else if (away < EarthworksLaid.PaintedTo) plain.Add(k.recipe, k.corner, k.turn, k.mirrored);
            else block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
        }
        return whole.Triangles + plain.Triangles + block.Triangles;
    }
}
