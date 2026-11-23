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

    public override void Begin(Islands islands)
    {
        if (islands.forestTree == null && Shader.Find(Islands.ForestTreeShader) is { } trees) islands.forestTree = new Material(trees) { name = Islands.ForestTreeShader, hideFlags = HideFlags.DontSave };
    }

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        if (plan.tall == null) return;
        var g = island.Of<Made>();
        g.trees = ForestTrees.Place(plan);
        g.laid = ForestStand.Lay(plan, g.trees);
        ForestStand.Prepare();
        island.shade = PalmPlan.Map(ForestStand.Shade(g.trees));
        foreach (var tree in g.trees) if (!ForestTrees.Low(tree.kind)) island.standing.Add(new Vector2(tree.foot.x, tree.foot.z));
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.trees == null) return;
        g.stand = new ForestStand(g.laid ?? ForestStand.Lay(island.plan, g.trees), island.owner.forestTree);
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
        island.Of<Made>().stand?.Draw(eye);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.stand?.Release();
        g.stand = null;
    }
}

public partial class Islands
{
    [System.NonSerialized] internal Material forestTree;
    public const string ForestTreeShader = "Boat/Forest Tree";
}
