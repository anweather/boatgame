using System.Collections.Generic;
using UnityEngine;

// What stands on the tops of an island shaped by thousands of years of water (#1770), beside what its kind has: small trees the wind has bent, close by the crags they root under (PlantedIsland.tors) and so in their lee; stones that came off the crags; and low growth between them, thinning to bare turf away from the rock. Laid with the kind's own rules, the trees before them and the rest after; an island with no crags has none of this.
public static partial class PlantRules
{
    public const float TorReach = 48f;

    readonly struct Topped
    {
        public readonly IslandPlant tree, stones, low;
        public readonly float small, large, stones0, stones1;
        public readonly int treeShapes, firstTree, stoneShapes, lowShapes;

        public Topped(IslandPlant tree, int treeShapes, float small, float large, IslandPlant stones, int stoneShapes, float stones0, float stones1, IslandPlant low, int lowShapes, int firstTree = 0)
        {
            (this.tree, this.treeShapes, this.small, this.large, this.firstTree) = (tree, treeShapes, small, large, firstTree);
            (this.stones, this.stoneShapes, this.stones0, this.stones1) = (stones, stoneShapes, stones0, stones1);
            (this.low, this.lowShapes) = (low, lowShapes);
        }
    }

    static readonly Dictionary<string, Topped> tops = new()
    {
        ["pines"] = new(IslandPlant.RedPine, 3, 0.36f, 0.62f, IslandPlant.GreyStones, 3, 0.7f, 1.7f, IslandPlant.Heather, 2),
        ["glowmoss"] = new(IslandPlant.Hawthorn, 1, 0.6f, 1f, IslandPlant.GreyStones, 3, 0.7f, 1.7f, IslandPlant.GlowMoss, 1, 1),
        ["moor"] = new(IslandPlant.Hawthorn, 1, 0.6f, 1.05f, IslandPlant.GreyStones, 3, 0.8f, 1.9f, IslandPlant.Heather, 2, 1),
        ["downs"] = new(IslandPlant.Hawthorn, 2, 0.6f, 1.1f, IslandPlant.Sarsen, 1, 0.5f, 1f, IslandPlant.Gorse, 1),
        ["organ"] = new(IslandPlant.Hawthorn, 1, 0.55f, 0.9f, IslandPlant.ColumnStumps, 1, 0.7f, 1.5f, IslandPlant.Thrift, 1, 1),
        ["jungle"] = new(IslandPlant.Ironwood, 3, 0.42f, 0.7f, IslandPlant.GreyStones, 3, 0.8f, 1.8f, IslandPlant.SwordGrass, 3),
        ["palms"] = new(IslandPlant.Ironwood, 3, 0.4f, 0.7f, IslandPlant.GreyStones, 3, 0.7f, 1.6f, IslandPlant.SwordGrass, 3),
        ["bamboo"] = new(IslandPlant.RedPine, 3, 0.34f, 0.58f, IslandPlant.GreyStones, 3, 0.7f, 1.7f, IslandPlant.SwordGrass, 3),
        ["thorn"] = new(IslandPlant.UmbrellaThorn, 1, 0.45f, 0.75f, IslandPlant.RedStones, 1, 0.8f, 1.7f, IslandPlant.DryGrass, 1),
        ["rust"] = new(IslandPlant.RustIronwood, 1, 0.45f, 0.75f, IslandPlant.BandedStone, 1, 0.6f, 1.2f, IslandPlant.RustScrub, 1),
        ["ashgarden"] = new(IslandPlant.BrushTree, 1, 0.45f, 0.7f, IslandPlant.CinderStones, 1, 0.8f, 1.6f, IslandPlant.Fireweed, 1),
        [PlantFields.ConeBiome] = new(IslandPlant.DeadThorn, 1, 0.5f, 0.9f, IslandPlant.CinderStones, 1, 0.8f, 1.7f, IslandPlant.FireLily, 1),
    };

    public static PlantRule[] WithTops(PlantRule[] own, string biome)
    {
        if (own == null || !tops.TryGetValue(biome, out var t)) return own;
        var all = new List<PlantRule>
        {
            new() { kind = t.tree, shapes = t.treeShapes, firstShape = t.firstTree, every = 4.6f, share = 0.8f, room = 1.1f, crown = 1.5f, stem = 0.16f, size = new Vector2(t.small, t.large), combed = true, steepest = 0.95f, fromAWay = 1.3f, sunk = 0.12f, where = at => at.Green ? 0.75f * PlantFields.Band(0.4f, 1.5f, 6f, 13f, at.tor) + 0.05f * S(TorReach, 20f, at.tor) : 0f },
        };
        all.AddRange(own);
        all.Add(new() { kind = t.stones, shapes = t.stoneShapes, every = 2.6f, share = 0.85f, room = 0.6f, size = new Vector2(t.stones0 * 0.55f, t.stones1 * 0.75f), withSlope = 0.8f, fromAWay = 0.7f, sunk = 0.16f, steepest = 1.2f, where = at => at.Green ? 0.7f * S(7f, 1f, at.tor) + 0.12f * S(26f, 8f, at.tor) * S(0.5f, 0.62f, at.bed) : 0f });
        all.Add(new() { kind = t.low, shapes = t.lowShapes, every = 1.5f, share = 0.85f, size = new Vector2(0.6f, 1.1f), withSlope = 0.9f, fromAWay = 0.3f, sunk = 0.02f, steepest = 1.25f, where = at => at.Green ? S(TorReach, 12f, at.tor) * S(0.56f, 0.44f, at.bed) * (1f - 0.8f * S(0.2f, 0.5f, at.shade)) : 0f });
        return all.ToArray();
    }
}
