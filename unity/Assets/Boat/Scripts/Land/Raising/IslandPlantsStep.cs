using System.Collections;
using UnityEngine;

public sealed partial class IslandPlantsStep : RaisingStep
{
    public sealed partial class Made
    {
        public IslandPlantStand stand;
    }

    public const string Stood = "IslandPlantsStep.Stand", Trunks = "IslandPlantsStep.Trunks";

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.planting == null) yield break;
        var plan = island.plan;
        var material = island.owner.forestTree;
        if (material != null)
        {
            foreach (var _ in IslandPlantStand.MeshesInParts(g.laid, PlantsStep.MeshesMsAFrame)) yield return null;
            using (Cost.Of(Stood)) g.stand = new IslandPlantStand(plan, g.laid, material);
            yield return null;
        }
        using (Cost.Of(Trunks))
        {
            SolidTrunks.Drop(plan, SolidIslandTrees);
            foreach (var p in g.planting.pieces)
            {
                if (p.stem <= 0f) continue;
                var foot = island.Centre + p.at;
                SolidTrunks.Add(plan, SolidIslandTrees, foot, foot + Vector3.up * (SolidTrunks.High + 0.5f), p.stem, p.kind.ToString());
            }
        }
        g.laid = null;
        g.planting = null;
    }

    public static WoodVoices WoodNear(Islands islands, Vector2 xz, out RaisedIsland on)
    {
        on = null;
        WoodVoices nearest = null;
        float best = float.MaxValue;
        foreach (var b in islands.Raised)
        {
            if (b.owner == null) continue;
            var wood = b.Of<Made>().wood;
            float away = (xz - b.plan.centre).magnitude - b.plan.half * 1.5f;
            if (wood == null || away > WoodVoices.HeardWithin || away >= best) continue;
            best = away;
            nearest = wood;
            on = b;
        }
        return nearest;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        if (!island.shown) return;
        if (island.Of<Made>().stand is not { } stand) return;
        stand.hills = island.Of<LandShownStep.Made>().hills;
        stand.Draw(eye);
    }

    public override void Drop(RaisedIsland island)
    {
        SolidTrunks.Drop(island.plan, SolidIslandTrees);
        var g = island.Of<Made>();
        g.stand?.Release();
        g.stand = null;
    }
}
