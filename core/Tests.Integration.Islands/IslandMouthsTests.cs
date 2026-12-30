// No river's or brook's sheet of water ends in sight on sand or over the sea, on the ordinary islands of worlds 1 to 6 (brief 628, SheetEdges): one island in six of each world here, another sixth in each; all of them by `ashorelaid.dll sheet-edges 1 2 3 4 5 6`.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class IslandMouthsTests
{
    const float LeastRadius = 60f, Forgiven = 1f;
    const int OneIn = 6;

    [TestCase(1), TestCase(2), TestCase(3), TestCase(4), TestCase(5), TestCase(6)]
    public void NoSheetEndsInSight(int seed)
    {
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        var asked = source.PlacedIn(seed).Where(p => p.recipe.radius >= LeastRadius && source.GrantOf(seed, p) != SiteGrant.City).OrderBy(p => p.key).Where((_, k) => k % OneIn == seed % OneIn).ToList();
        var cut = new List<string>();
        int waters = 0;
        Parallel.ForEach(asked, p =>
        {
            foreach (var (name, pieces) in Sheets(source, seed, p))
            {
                float sees = SheetEdges.Long(SheetEdges.AtTheMouth(SheetEdges.Of(pieces, name == "brooks")));
                lock (cut)
                {
                    waters++;
                    if (sees > Forgiven) cut.Add($"{p.key} {p.recipe.biome.id} {name}: {sees:0.0} m");
                }
            }
        });
        Assert.That(waters, Is.GreaterThan(4));
        Assert.That(cut, Is.Empty);
    }

    static IEnumerable<(string, List<RiverWater.Piece>)> Sheets(MadeIslands source, int seed, PlacedIsland p)
    {
        var (shape, sites) = source.SettledOf(seed, p);
        if (shape.rivers.Count == 0) yield break;
        float half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f;
        int n = new IslandPlan { half = half, radius = shape.recipe.radius }.GridPoints(out float step);
        var maker = new MadeGround(shape, half, step);
        var river = IslandRivers.Of(shape, sites, maker);
        if (river != null) yield return ("river", RiverWater.Whole(river.land, new RiverThings(river.land, Color.black).stones));
        if (IslandBrooks.Of(shape, river != null ? river : maker, maker, n, step, half, null, null) is { } brook) yield return ("brooks", BrookWater.Of(brook.land));
    }
}
