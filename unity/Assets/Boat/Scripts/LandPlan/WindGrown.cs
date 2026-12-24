using System.Collections.Generic;
using System.Collections.Concurrent;
using UnityEngine;

// The wind over one island (#1745, WindPruned): its ground, the wind that blows most there, and how blown each place is. Of a tree is worked out where it stands; low growth, thousands to an island, reads the middle of its 8 m square, worked out once. In a wood (ShapeWood, the forest island's and home's) every tree to windward covers the next a little, so the wood's seaward edge is low and it rises inward to its full height. Which of an ordinary island's planted kinds are trees the wind keeps low and which are bushes and grasses it presses down is here too (Tree, Low); a stone, a log or a creeper is neither.
public sealed class WindGrown
{
    const float Square = 8f, WoodCell = 5f, WoodLong = 90f, WoodHalfWide = 7f, ATreeCovers = 1.1f, StandsOver = 12f;

    static readonly HashSet<IslandPlant> trees = new()
    {
        IslandPlant.Oak, IslandPlant.Hawthorn, IslandPlant.UmbrellaThorn, IslandPlant.JarTree, IslandPlant.TreeMallow, IslandPlant.RedPine, IslandPlant.Birch, IslandPlant.FanTree, IslandPlant.ButtressTree,
        IslandPlant.BrowsedTree, IslandPlant.TreeFern, IslandPlant.Breadfruit, IslandPlant.TallBreadfruit, IslandPlant.Candlenut, IslandPlant.HillTree, IslandPlant.UncutTree, IslandPlant.Ironwood, IslandPlant.Pandanus,
        IslandPlant.Bamboo, IslandPlant.BambooStand, IslandPlant.CrustedThorn, IslandPlant.DatePalm, IslandPlant.BrushTree, IslandPlant.RustIronwood,
    };

    static readonly HashSet<IslandPlant> low = new()
    {
        IslandPlant.Gorse, IslandPlant.Bracken, IslandPlant.MeadowGrass, IslandPlant.Thornbush, IslandPlant.DryGrass, IslandPlant.Tussock, IslandPlant.Heather, IslandPlant.Bilberry, IslandPlant.Hibiscus, IslandPlant.HillBush,
        IslandPlant.SwordGrass, IslandPlant.Saltbush, IslandPlant.DwarfWillow, IslandPlant.RustScrub, IslandPlant.LilacGrass, IslandPlant.DuneGrass, IslandPlant.TeaBush,
    };

    public readonly Vector2 wind;
    readonly System.Func<Vector2, float> height;
    readonly ConcurrentDictionary<(int, int), float> squares = new();

    public WindGrown(System.Func<Vector2, float> height, Vector2 wind)
    {
        this.height = height;
        this.wind = wind;
    }

    public static WindGrown Over(System.Func<Vector2, float> height, Vector2 wind) => WindPruned.On && wind.sqrMagnitude > 1e-6f ? new WindGrown(height, wind) : null;

    public static bool Tree(IslandPlant kind) => trees.Contains(kind);

    public static bool Low(IslandPlant kind) => low.Contains(kind);

    public float At(Vector2 p) => WindPruned.Blown(height, p, wind);

    public float Round(Vector2 p) => squares.GetOrAdd((Mathf.FloorToInt(p.x / Square), Mathf.FloorToInt(p.y / Square)), s => At(new Vector2(s.Item1 + 0.5f, s.Item2 + 0.5f) * Square));

    ForestTrees.Tree Of(ForestTrees.Tree t, float wood) => WindPruned.Of(t, ForestTrees.Low(t.kind) ? Round(t.Local) : WindPruned.Blown(height, t.Local, wind, wood), wind, Own(t.Local));

    public void Shape(List<ForestTrees.Tree> trees)
    {
        for (int k = 0; k < trees.Count; k++) trees[k] = Of(trees[k], 0f);
    }

    public void ShapeWood(List<ForestTrees.Tree> trees)
    {
        var stands = new Dictionary<long, List<Vector3>>();
        foreach (var t in trees)
            if (ForestTrees.Standing(t.kind)) PlantBuckets.Add(stands, t.Local / WoodCell, t.foot);
        for (int k = 0; k < trees.Count; k++) trees[k] = Closed(Of(trees[k], ForestTrees.Standing(trees[k].kind) ? Behind(stands, trees[k].foot) : 0f));
    }

    ForestTrees.Tree Closed(ForestTrees.Tree t)
    {
        if (t.blown <= 0f || !ForestTrees.Standing(t.kind)) return t;
        const float broad = 4f;
        var p = t.Local;
        var rise = new Vector2(height(p + new Vector2(broad, 0f)) - height(p - new Vector2(broad, 0f)), height(p + new Vector2(0f, broad)) - height(p - new Vector2(0f, broad))) / (2f * broad);
        return WindCushion.Of(t, rise, wind, WindCushion.OnACrest(height, p, t.foot.y));
    }

    float Behind(Dictionary<long, List<Vector3>> stands, Vector3 foot)
    {
        var from = wind.normalized;
        float lid = 0f;
        var middle = (new Vector2(foot.x, foot.z) + from * (WoodLong * 0.5f)) / (WoodCell * PlantBuckets.Size);
        int x0 = Mathf.FloorToInt(middle.x), z0 = Mathf.FloorToInt(middle.y), reach = Mathf.CeilToInt((WoodLong * 0.5f + WoodHalfWide) / (WoodCell * PlantBuckets.Size));
        for (int z = z0 - reach; z <= z0 + reach; z++)
            for (int x = x0 - reach; x <= x0 + reach; x++)
                if (stands.TryGetValue(PlantBuckets.Bucket(x, z), out var here)) lid += Covered(here, foot, from);
        return lid;
    }

    static float Covered(List<Vector3> stands, Vector3 foot, Vector2 from)
    {
        float lid = 0f;
        foreach (var o in stands)
        {
            float dx = o.x - foot.x, dz = o.z - foot.z, along = dx * from.x + dz * from.y;
            if (along < 1f || along > WoodLong || Mathf.Abs(dx * from.y - dz * from.x) > WoodHalfWide) continue;
            lid += ATreeCovers * Mathf.Clamp01(1f + (o.y - foot.y) / StandsOver);
        }
        return lid;
    }

    public static float Own(Vector2 p) => Seeded.Unit(Mathf.RoundToInt(p.x * 4f), Mathf.RoundToInt(p.y * 4f), 1746);

    public PlantedPiece Of(PlantedPiece p, float tall)
    {
        bool tree = Tree(p.kind);
        if (!tree && !Low(p.kind)) return p;
        float blown = tree ? At(p.Local) : Round(p.Local);
        if (blown <= WindPruned.Unfelt) return p;
        p.high *= tree ? WindPruned.Kept(tall * p.high, blown, Own(p.Local)) : WindPruned.Cushioned(blown);
        p.up = WindPruned.Leaned(p.up, blown, wind);
        p.blown = blown;
        return p;
    }
}
