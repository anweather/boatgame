using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class ForestStep : RaisingStep
{
    public sealed class Made
    {
        public List<ForestTrees.Tree> trees;
        public ForestStand.Laid laid;
        public ForestStand stand;
    }

    public const int TrunksAFrame = 250;

    public override int MakeOrder => 20;
    public override int RaiseOrder => 50;
    public override int DrawRound => 1;

    static readonly int FootLightId = Shader.PropertyToID("_FootLight");

    public override void Begin(Islands islands)
    {
        if (islands.forestTree == null && Shader.Find(Islands.ForestTreeShader) is { } trees) islands.forestTree = new Material(trees) { name = Islands.ForestTreeShader, hideFlags = HideFlags.DontSave };
        if (islands.forestTrunks == null && islands.forestTree != null)
        {
            islands.forestTrunks = new Material(islands.forestTree) { name = Islands.ForestTreeShader + ", the forest's", hideFlags = HideFlags.DontSave };
            islands.forestTrunks.SetFloat(FootLightId, Islands.ForestFootLight);
        }
    }

    static bool Wooded(IslandPlan plan) => (plan.tall != null || plan.Grown != null) && !IslandPlantsStep.Home(plan);

    public override bool LeavesPainting(RaisedIsland island, float away) => Wooded(island.plan) && away < ForestStand.LeavesAsked && IslandLeavesDrawn.Painting(LeafSheet.Forest, away);

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        if (!Wooded(plan)) return;
        var g = island.Of<Made>();
        g.trees = BrokenCliffsStep.TreesOf(island) ?? (plan.Grown != null ? GrownForest.Place(plan, island.heights, island.n, island.step) : ForestTrees.Place(plan));
        g.laid = ForestStand.Lay(plan, g.trees);
        ForestStand.Prepare();
        if (plan.Grown == null) island.shade = PalmPlan.Map(ForestStand.Shade(g.trees));
        foreach (var tree in g.trees) if (!ForestTrees.Low(tree.kind)) island.standing.Add(new Vector2(tree.foot.x, tree.foot.z));
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.trees == null) return;
        g.stand = new ForestStand(g.laid ?? ForestStand.Lay(island.plan, g.trees), island.owner.forestTrunks);
    }

    public override IEnumerable Later(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.trees == null) yield break;
        foreach (var _ in ForestStand.Trunks(island.root.transform, island.plan, g.trees, TrunksAFrame)) yield return null;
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
        var g = island.Of<Made>();
        g.stand?.Release();
        g.stand = null;
        SolidTrunks.Drop(island.plan, ForestStand.SolidTrunksForest);
    }
}

public partial class Islands
{
    [System.NonSerialized] internal Material forestTree, forestTrunks;
    public const string ForestTreeShader = "Boat/Forest Tree";
    public const float ForestFootLight = 0.75f;
}
