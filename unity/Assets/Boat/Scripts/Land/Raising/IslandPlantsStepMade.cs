using System.Collections.Generic;
using UnityEngine;

// An ordinary island's own plants (#202, -island-plants), the half the core holds: laid by its kind's rules round its rocks and palms once those stand (IslandPlanting), the ground shaded under its trees, and the pieces put in squares for the drawing; raising and drawing them is IslandPlantsStep.cs. An island nobody handed a planting (IslandPlan.planted) has none, and PlantsStep plants it as before.
public sealed partial class IslandPlantsStep : RaisingStep
{
    public sealed partial class Made
    {
        public IslandPlanting planting;
        public IslandPlantStand.Laid laid;
        public WoodVoices wood;
        public List<PlantedPiece> tall;
        public List<Vector3> solid;
        public IWildWood wild;
    }

    public const float RockRoom = 0.42f;
    public const int SolidIslandTrees = 4;

    public override int MakeOrder => 45;
    public override int RaiseOrder => 75;
    public override int DrawRound => 1;

    public static bool Plants(IslandPlan plan) => plan.planted != null && plan.made != null && PlantRules.Of(plan.planted.biome) != null;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        if (!Plants(plan)) return;
        var g = island.Of<Made>();
        var solid = new List<Vector3>();
        var rocks = island.Of<RocksStep.Made>().rocks;
        if (rocks != null)
            foreach (var r in rocks.rocks) solid.Add(new Vector3(r.at.x, r.at.z, Mathf.Max(r.size.x, r.size.z) * RockRoom));
        var palms = island.Of<PalmsStep.Made>().palms;
        foreach (var p in palms) solid.Add(new Vector3(p.at.x, p.at.z, 0.6f));
        g.wild = plan.planted.wild ? WildWoods.Settles?.Invoke(plan, island.worldSeed, solid) : null;
        g.wild?.Clear(plan.planted);
        g.planting = IslandPlanting.Lay(plan.planted, plan.made, island.heights, island.n, island.step, plan.half, solid);
        g.wild?.Grown(g.planting.pieces, g.planting.Height);
        foreach (var p in g.planting.pieces)
            if (p.stem > 0f) island.standing.Add(p.Local);
        g.tall = g.planting.pieces.FindAll(p => p.stem > 0f);
        g.solid = solid;
        var shade = PalmGroves.Shade(palms);
        shade.AddRange(g.planting.shade);
        if (shade.Count > 0) island.shade = PalmPlan.Map(shade);
        g.wood = WoodVoices.From(g.planting.pieces);
        g.laid = IslandPlantStand.Lay(g.planting.pieces);
        IslandPlantStand.Prepare(g.planting.pieces);
    }
}
