// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit; all 60 on stack/1224-next as they stood at abf210f8d, where the plans had new fields and the cliffs fresh scars: taken as they were, not proved island by island): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit (the sum itself is WorldPrint's, which a built game says too, -world-prints). A digest moves only where a change means to move an island, and is retaken in that change's own commit. All were taken once more on the play stack at 25a75dd0 when the drawing's own cuts were left out of them (#1647, OnlyHowItIsCut: how the ground, the rocks and the path's stones are parted into squares for drawing; the ground, the rocks and every face of the stones are still in). All 60 were taken again on stack/1224-evening: two merges of 24 December had moved them on purpose and kept no new ones, the ten more mends of the first three hours (50636c3e9: bushes with stems, split logs, landings, grass that thins out) and the last things on the ground (6437af6f3: the dry reef, landings, hillsides), found by making home and the near isle of seed 1 at each merge; the evening's own joins, the hanging stones' among them, moved neither of those two. The cities and the other seeds were taken as they stood, not traced one by one. The home island's twenty were taken again when the logs round its fire were laid across and its brooms and paddles leaned with their heads at the wall's face; with those two put back all but the seeds whose walk-in hut's broom moved were as before. The home island's twenty were taken once more where those two branches met (batch/faults-on-develop): both had moved home. On 27 December the home island's twenty were taken again for the cooking smoke (0a2fa6c06): the village's ground says where the great tree's crown is (VillageGroundMap.crown), and with that one field left out all twenty were as before. The cities' twenty were taken again for the cities' own colours (acfd9fce2): their materials name the ground they come from (CityMaterials.biome) and two roofs have looks of their own; with those put back all twenty were as before. The home island's twenty were taken once more on 27 December for the houses, sheds and racks that stood in the sea and now stand ashore (88facc1d9, HomeVillage.Ashore and Shore): sixteen moved, worlds 1, 2, 8 and 16 did not, and with those two moves put back all twenty were as before. The cities' twenty again when the cities' branches were joined (#1794): today's planner had been mended by briefs 495, 502 and 503 (streets in their hill, level squares, floors raised to a street, chalk's dug rib), so all moved; home and the near isles kept theirs to the bit, the fields a plan got since left out while empty. Eleven home islands' were taken again when the cities were joined (28 December): the fine ground's cells are listed an area at a time and no longer row by row, and with the cells put in one order all 20 homes and 20 near isles were the same to the bit as develop's. The homes once more for 637: the village's ground map was laid wider, so that nothing on it touches a side; of all an island's parts only its ground's look moved.
using System;
using System.Collections.Generic;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "fills the islands' plan's village hooks and puts its own islands' world in place, which every island fixture reads")]
public class RaisedTheSameTests
{
    static readonly string[] Homes =
    {
        "1b84fc63f26de278",
        "d1036f8a5bb4cd95",
        "47d4644c3add8c9e",
        "bea223be6435bd35",
        "1fa19222f81cdc23",
        "1ec2662774597bb9",
        "2cbc9e1dfeb396e0",
        "88ae3070e02bfd1b",
        "02d7f3589e41a56b",
        "68e4d48a21419302",
        "efd68d8debbb39f0",
        "dd9fe8a8b746a469",
        "5c04a1da7ce5c174",
        "dd35fb6fbf69bf88",
        "492d830ab824f990",
        "a61f5f3b143d987d",
        "ff06f2ff6190fae9",
        "455fcc998ef05224",
        "4ec03fa13e3014fa",
        "d87eaba5551ea295"
    };

    static readonly string[] Isles =
    {
        "aaaf28da6770288e",
        "f6cf9d0d9ceb2c42",
        "63f416c636290fe8",
        "682434ec1e17215e",
        "7717878c5eec8e95",
        "107f0b5d04f18aa6",
        "8292e4977ac8861e",
        "cf3e82087712b8d3",
        "57f4090393e3a7f9",
        "e7a195940ca205e7",
        "4011dfccdb641cc0",
        "4121d67fa35de973",
        "d5977f2d39970a4e",
        "20950c253708de06",
        "43e4ed8588a6f72b",
        "c4420b659a273b8a",
        "82a00c17a3e0bd35",
        "758fd7545ac5a947",
        "26755f7d8fc3f099",
        "2e5118885f1812f9"
    };

    static readonly string[] Cities =
    {
        "f45435b6222ec772",
        "c2527885b00d226b",
        "b93469134b214853",
        "20e09dd62479c900",
        "f69779ed7288a61d",
        "08ef570f3c11d2b9",
        "cfc9cb9db585e200",
        "a3f6691488d7dad9",
        "d54c0895a2aa4e4a",
        "05635231e3c675b2",
        "58764fda64d7c526",
        "b3b9fd015f81179d",
        "f664fe9d0d0a3214",
        "689992544936d8ff",
        "6b628ba86afc4c33",
        "b7553f1307f16c80",
        "5ef93e43626b1a42",
        "6b4e072018f520d4",
        "55ed4843470f84ac",
        "62d591de01b0fe00"
    };

    IslandWorld before;
    readonly List<Action> put = new();

    [SetUp]
    public void InAWorldOfItsOwn()
    {
        var (works, ground, areas, fine, reach) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf);
        put.Add(() => (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf) = (works, ground, areas, fine, reach));
        HomeVillageLaid.Fill();
        before = IslandWorld.Use(new IslandWorld());
    }

    [TearDown]
    public void AsItWas()
    {
        IslandWorld.Use(before);
        foreach (var p in put) p();
        put.Clear();
    }

    [Test]
    public void SeedOnesNearIsleIsMadeTheSame() => Same(Isles, 1, s => WorldPrint.Isle(s).Said);

    [Test, Category("Long")]
    public void TheHomeIslandIsMadeTheSame([NUnit.Framework.Range(1, 20)] int seed) => Same(Homes, seed, s => WorldPrint.Home(s).Said);

    [Test, Category("Long")]
    public void ANearIsleIsMadeTheSame([NUnit.Framework.Range(2, 20)] int seed) => Same(Isles, seed, s => WorldPrint.Isle(s).Said);

    [Test, Category("Long")]
    public void AGreatCityIsMadeTheSame([NUnit.Framework.Range(1, 20)] int seed) => Same(Cities, seed, s => WorldPrint.City(s).Said);

    static void Same(string[] kept, int seed, Func<int, string> make)
    {
        string print = make(seed);
        TestContext.Out?.WriteLine($"{seed} {print}");
        Assert.AreEqual(kept[seed - 1], print, "seed " + seed);
    }
}
