// The map of a village's own ground (VillageGroundMap) ends in nothing on all four sides: the land's shader reads past a side what lies on it, so whatever touches one is drawn on in a straight band as far as the island goes (the near isle's salt pans did, over the beach and the lagoon to the reef).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "fills the islands' plan's village hooks, which every island fixture reads")]
public class GroundMapsEndTests
{
    static readonly string[] channels = { "trodden", "worn", "damp", "shaded" };

    static IEnumerable<string> OnTheSides(VillageGroundMap map)
    {
        for (int c = 0; c < 4; c++)
        {
            int At(int i, int j) => map.rgba[(j * map.width + i) * 4 + c];
            foreach (var (side, values) in new[]
            {
                ("west", Enumerable.Range(0, map.height).Select(j => At(0, j))), ("east", Enumerable.Range(0, map.height).Select(j => At(map.width - 1, j))),
                ("south", Enumerable.Range(0, map.width).Select(i => At(i, 0))), ("north", Enumerable.Range(0, map.width).Select(i => At(i, map.height - 1))),
            })
                if (values.Count(v => v > 0) is var many && many > 0) yield return $"{channels[c]} touches the {side} side over {many * map.texel:0.0} m, up to {values.Max()}";
        }
    }

    [Test]
    public void TheNearIslesGroundEndsInsideItsMap() => Assert.IsEmpty(OnTheSides(new NearIsleLaid().Trodden));

    [Test]
    public void AnIslandsHomesGroundEndsInsideItsMap([NUnit.Framework.Range(0, 10)] int which) => Assert.IsEmpty(OnTheSides(HomesLandTests.Made(which).plan.VillageGround));

    [Test]
    public void TheStartingVillagesGroundEndsInsideItsMapInFortyWorlds()
    {
        var (works, ground, areas, fine, reach, stands, roofs, made) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf, HomeVillageLaid.Made);
        try
        {
            HomeVillageLaid.Made = true;
            IslandPlan.VillageWorks = null;
            var wrong = new List<string>[40];
            Parallel.For(0, wrong.Length, k =>
            {
                var map = HomeVillageGround.Of(HomeVillage.Lay(HomeVillageLaid.Site(IslandPlan.MakeKeptHome(k + 1)), HomeVillageLayout.Made));
                wrong[k] = OnTheSides(new VillageGroundMap { corner = map.corner, texel = map.texel, width = map.width, height = map.height, rgba = map.rgba }).Select(w => $"world {k + 1}: {w}").ToList();
            });
            Assert.IsEmpty(wrong.SelectMany(w => w));
        }
        finally
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf) = (works, ground, areas, fine, reach);
            (IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf, HomeVillageLaid.Made) = (stands, roofs, made);
        }
    }
}
