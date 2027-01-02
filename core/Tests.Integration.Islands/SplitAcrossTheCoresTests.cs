// What stands on an island, placed with its work split across the cores (C158), is the same, piece for piece, as placed on one thread: the palms, the fallen palms and the ferns under them, the beach, shore, garden and inland plants and the rocks, on today's home island and the grown one.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SplitAcrossTheCoresTests
{
    sealed class Placed
    {
        public List<PalmGroves.Palm> palms;
        public List<FallenPalms.Log> fallen;
        public List<BeachPlants.Piece> beach;
        public List<FloraPiece> shore, garden;
        public List<InlandPlants.Piece> inland, ferns;
        public IslandRocks.Made rocks;
        public float landShare;
    }

    static Placed Place(bool grown)
    {
        var plan = grown ? IslandPlan.MakeHome(1) : IslandPlan.MakeKeptHome(1);
        var options = new IslandOptions();
        var placed = new Placed { palms = PalmGroves.Place(plan, 1) };
        var h = BeachPlants.Heights(plan, out int n, out float step);
        var layers = GroundLayers.Make(h, n, step, plan.half, GroundLayers.WeatherFrom(1), plan.seed, plan.AnchorShift);
        var standing = placed.palms.Select(p => p.Foot).ToList();
        placed.fallen = FallenPalms.Place(plan, placed.palms, h, n, step);
        var stems = new List<Vector2>(standing);
        foreach (var f in placed.fallen) stems.Add(f.Middle);
        placed.beach = BeachPlants.Build(options, plan, h, n, step, stems);
        var shade = PalmGroves.Shade(placed.palms);
        placed.shore = ShoreFlora.Build(plan, h, n, step, layers, shade, placed.beach, stems);
        placed.garden = GardenFlora.Build(plan, h, n, step, layers, shade, stems);
        var rounds = new List<InlandPlants.Round>();
        foreach (var f in placed.shore.Concat(placed.garden)) rounds.Add(new InlandPlants.Round { at = f.Local, reach = f.Reach * 1.1f });
        placed.inland = InlandPlants.Build(options, plan, h, n, step, layers, shade, placed.beach, rounds);
        placed.ferns = FallenPalms.Ferns(plan, placed.palms, placed.fallen, h, n, step);
        placed.rocks = IslandRocks.Build(options, plan, h, n, step, standing);
        placed.landShare = plan.Grown != null ? plan.Grown.LandShare : 1f;
        return placed;
    }

    static Placed PlacedBy(int threads, bool grown)
    {
        int were = LowWork.Threads.AtWork;
        LowWork.Threads.AtWork = System.Math.Min(threads - 1, LowWork.Threads.Count);
        try { return Place(grown); }
        finally { LowWork.Threads.AtWork = were; }
    }

    [Test]
    public void PlacedSplitIsPlacedOnOneThread([Values(false, true)] bool grown, [Values(2, 64)] int threads)
    {
        var split = PlacedBy(threads, grown);
        var one = GridRows.Serially(() => Place(grown));
        Assert.AreEqual(one.landShare, split.landShare, "the land's share");
        CollectionAssert.AreEqual(one.palms, split.palms, "the palms");
        CollectionAssert.AreEqual(one.fallen, split.fallen, "the fallen palms");
        CollectionAssert.AreEqual(one.beach, split.beach, "the beach plants");
        CollectionAssert.AreEqual(one.shore, split.shore, "the shore plants");
        CollectionAssert.AreEqual(one.garden, split.garden, "the garden");
        CollectionAssert.AreEqual(one.inland, split.inland, "the inland plants");
        CollectionAssert.AreEqual(one.ferns, split.ferns, "the ferns");
        CollectionAssert.AreEqual(one.rocks.rocks, split.rocks.rocks, "the rocks");
        CollectionAssert.AreEqual(one.rocks.verts, split.rocks.verts, "the rocks' shapes");
        Assert.Greater(split.palms.Count, grown ? 1000 : 100);
        Assert.Greater(split.rocks.rocks.Count, grown ? 1000 : 100);
    }
}
