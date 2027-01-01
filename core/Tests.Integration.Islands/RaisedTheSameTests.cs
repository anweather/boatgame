// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit; all 60 on stack/1224-next as they stood at abf210f8d, where the plans had new fields and the cliffs fresh scars: taken as they were, not proved island by island): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit (the sum itself is WorldPrint's, which a built game says too, -world-prints). A digest moves only where a change means to move an island, and is retaken in that change's own commit. All were taken once more on the play stack at 25a75dd0 when the drawing's own cuts were left out of them (#1647, OnlyHowItIsCut: how the ground, the rocks and the path's stones are parted into squares for drawing; the ground, the rocks and every face of the stones are still in). All 60 were taken again on stack/1224-evening: two merges of 24 December had moved them on purpose and kept no new ones, the ten more mends of the first three hours (50636c3e9: bushes with stems, split logs, landings, grass that thins out) and the last things on the ground (6437af6f3: the dry reef, landings, hillsides), found by making home and the near isle of seed 1 at each merge; the evening's own joins, the hanging stones' among them, moved neither of those two. The cities and the other seeds were taken as they stood, not traced one by one. The home island's twenty were taken again when the logs round its fire were laid across and its brooms and paddles leaned with their heads at the wall's face; with those two put back all but the seeds whose walk-in hut's broom moved were as before. The home island's twenty were taken once more where those two branches met (batch/faults-on-develop): both had moved home. On 27 December the home island's twenty were taken again for the cooking smoke (0a2fa6c06): the village's ground says where the great tree's crown is (VillageGroundMap.crown), and with that one field left out all twenty were as before. The cities' twenty were taken again for the cities' own colours (acfd9fce2): their materials name the ground they come from (CityMaterials.biome) and two roofs have looks of their own; with those put back all twenty were as before. The home island's twenty were taken once more on 27 December for the houses, sheds and racks that stood in the sea and now stand ashore (88facc1d9, HomeVillage.Ashore and Shore): sixteen moved, worlds 1, 2, 8 and 16 did not, and with those two moves put back all twenty were as before. The cities' twenty again when the cities' branches were joined (#1794): today's planner had been mended by briefs 495, 502 and 503 (streets in their hill, level squares, floors raised to a street, chalk's dug rib), so all moved; home and the near isles kept theirs to the bit, the fields a plan got since left out while empty. Eleven home islands' were taken again when the cities were joined (28 December): the fine ground's cells are listed an area at a time and no longer row by row, and with the cells put in one order all 20 homes and 20 near isles were the same to the bit as develop's. The homes once more for 637: the village's ground map was laid wider, so that nothing on it touches a side; of all an island's parts only its ground's look moved. All 60 on 31 December for the sixth play build, each world's print held against the build before by its parts: the mended edge of the finer ground (#1804) moved only the island itself of 19 homes (not world 11's) and of the 20 cities, and the loose rocks' own shapes (667, 676) only the rocks, of all 60. Once more the same day in the same way: the outline that holds along a bank too (671) moved only the ground of the same 19 homes and 20 cities, the great outcrops (684) only the rocks of 19 near isles and 16 cities. Where the fourth play build and the Mac's rounds met (round 35, 31 December) the home islands' were taken again, all but world 11's: the play build's had been taken before the fine ground lost those corners at its edge that the grid has not (ca3926a5c, #1804: other triangles join the edge), and with FineGround alone put back as the play build has it all 20 homes gave the play build's numbers. The cities' twenty were taken again for that edge in round 34 and hold here too; with it put back they gave those from before. None of the 60 moved for the stair of fallen stone in a gully (97460ae11) or for the parameters taken out in round 35. What had moved the play build's own homes before that was not traced here island by island. Where the fifth play build and the Mac's round 35 met (round 36, 31 December) one rule for the fine ground's edge is left of the two, the play build's (FineGroundOutline), so the homes' and the cities' numbers here are the play build's again. Where the sixth play build and the Mac's round 36 met (round 37, 1 January) all 60 gave the sixth's numbers, so nothing was taken anew: of the Mac's own changes only the other edge of the fine ground had moved the homes' (round 35), and that gave way in round 36.
using System;
using System.Collections.Generic;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "fills the islands' plan's village hooks and puts its own islands' world in place, which every island fixture reads")]
public class RaisedTheSameTests
{
    static readonly string[] Homes =
    {
        "f417ce17b1b5c44b",
        "f8b0d5c46375a005",
        "5049c6212527c1ad",
        "56c6faebf81ab2fa",
        "5723adfa712b97cd",
        "9c3dca42d435d345",
        "d7d9279728626431",
        "196de3a6c331fb80",
        "8131838475fedabf",
        "51f14c86f5a57877",
        "95be0c3f70a1b916",
        "165da84e5120f164",
        "a109ead890ddd886",
        "19d0fc0dd5d9ffd2",
        "f13eae45358d0edc",
        "df636b42246974ef",
        "57e4627ca3deddaf",
        "08b956b800a24284",
        "9d0775c1752296c8",
        "5777eb463a1bf1e4"
    };

    static readonly string[] Isles =
    {
        "ea4912a7a1eecda5",
        "678a2e2369b20d70",
        "ea96cf369addc438",
        "4913c9db1e6b67e3",
        "b4e57f51d1c5bfc1",
        "62850e1038cd4c43",
        "d3ad2faa876baa49",
        "333b054602bf2955",
        "b87c74f0c5f034d4",
        "1f2d3f5586defdbf",
        "b091daaeb350bc25",
        "d3006a5328bfa1a5",
        "39e3f1749a59e647",
        "0a5bf869f9523d96",
        "030befdbf9f5d3d8",
        "2eeca4c7f97b6a8a",
        "cb1fb6720309fb98",
        "d338e5352fccc097",
        "2e6e25f0ae16a160",
        "9baf32108e602c17"
    };

    static readonly string[] Cities =
    {
        "1eccdb34ded2f1f6",
        "89ad391e2a10666c",
        "aa92c53106aeddf3",
        "2ab903abd6539dc3",
        "b63fd013e5310557",
        "e7bf28da57876b93",
        "49bb4a7a496099e3",
        "f2b4fdc82831f308",
        "39179c51f6c15aa7",
        "a9af8e2aaaa72f59",
        "0c6b45c4cf6bed92",
        "c0ee6624476dd9b4",
        "41dbf6ea77175238",
        "d7ed192fa8b2a786",
        "258ca9f570e9a566",
        "627d27a321d11ac1",
        "d71416f9eff74624",
        "696f8e47d4b512a7",
        "78d39748754009b0",
        "a816da11c7e00f88"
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
