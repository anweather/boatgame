// Everything an island's making gives, over seeds 1 to 20, held to a digest each taken on code without the faster making (develop's at 9f81fbde, then the play stack's at d9bc4f16; the isles' and the cities' again when the plans took new fields, each island that moved named in that commit; all 60 on stack/1224-next as they stood at abf210f8d, where the plans had new fields and the cliffs fresh scars: taken as they were, not proved island by island): the home island, a made island and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), every number to the last bit (the sum itself is WorldPrint's, which a built game says too, -world-prints). A digest moves only where a change means to move an island, and is retaken in that change's own commit. All were taken once more on the play stack at 25a75dd0 when the drawing's own cuts were left out of them (#1647, OnlyHowItIsCut: how the ground, the rocks and the path's stones are parted into squares for drawing; the ground, the rocks and every face of the stones are still in). All 60 were taken again on stack/1224-evening: two merges of 24 December had moved them on purpose and kept no new ones, the ten more mends of the first three hours (50636c3e9: bushes with stems, split logs, landings, grass that thins out) and the last things on the ground (6437af6f3: the dry reef, landings, hillsides), found by making home and the near isle of seed 1 at each merge; the evening's own joins, the hanging stones' among them, moved neither of those two. The cities and the other seeds were taken as they stood, not traced one by one. The home island's twenty were taken again when the logs round its fire were laid across and its brooms and paddles leaned with their heads at the wall's face; with those two put back all but the seeds whose walk-in hut's broom moved were as before. The home island's twenty were taken once more where those two branches met (batch/faults-on-develop): both had moved home. On 27 December the home island's twenty were taken again for the cooking smoke (0a2fa6c06): the village's ground says where the great tree's crown is (VillageGroundMap.crown), and with that one field left out all twenty were as before. The cities' twenty were taken again for the cities' own colours (acfd9fce2): their materials name the ground they come from (CityMaterials.biome) and two roofs have looks of their own; with those put back all twenty were as before. The home island's twenty were taken once more on 27 December for the houses, sheds and racks that stood in the sea and now stand ashore (88facc1d9, HomeVillage.Ashore and Shore): sixteen moved, worlds 1, 2, 8 and 16 did not, and with those two moves put back all twenty were as before. The cities' twenty again when the cities' branches were joined (#1794): today's planner had been mended by briefs 495, 502 and 503 (streets in their hill, level squares, floors raised to a street, chalk's dug rib), so all moved; home and the near isles kept theirs to the bit, the fields a plan got since left out while empty. Eleven home islands' were taken again when the cities were joined (28 December): the fine ground's cells are listed an area at a time and no longer row by row, and with the cells put in one order all 20 homes and 20 near isles were the same to the bit as develop's. The homes once more for 637: the village's ground map was laid wider, so that nothing on it touches a side; of all an island's parts only its ground's look moved. All 60 on 31 December for the sixth play build, each world's print held against the build before by its parts: the mended edge of the finer ground (#1804) moved only the island itself of 19 homes (not world 11's) and of the 20 cities, and the loose rocks' own shapes (667, 676) only the rocks, of all 60.
using System;
using System.Collections.Generic;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "fills the islands' plan's village hooks and puts its own islands' world in place, which every island fixture reads")]
public class RaisedTheSameTests
{
    static readonly string[] Homes =
    {
        "e2ad20abf4052853",
        "05a32307a93a47ef",
        "e10f7c2d6263d56f",
        "b6c59f8402bcaffc",
        "2d354b39d08d4f0a",
        "c9f85e3fbe856ba2",
        "2c13d388f1f892f1",
        "e08225091eeb4f75",
        "6391342726f1b3e4",
        "c44d023b7cf567cf",
        "95be0c3f70a1b916",
        "4def04ce459341b7",
        "bc71ca1c5c649613",
        "f4a090726b862d24",
        "908fb5dbdf81fd62",
        "df1fa6e07aae777e",
        "f6c621b81c725dab",
        "42b6b2da9ddd5d5f",
        "3f03cecfa780764d",
        "b9b2b881c9a21baa"
    };

    static readonly string[] Isles =
    {
        "88cbf584b90f741e",
        "0f2e3f290ccbb391",
        "cb3fa31efc20184a",
        "2d98bb153a1b9650",
        "7d62219dfa71b3b9",
        "8db8989f2b3a8323",
        "f924a62950899368",
        "bca79988c699f40c",
        "d00ddb325c02c2bd",
        "58941c312f40c77c",
        "8cbf5d101b851eb7",
        "5baf3acbebcd488d",
        "fdd0695af18a66d9",
        "5731940b8341a832",
        "818958c03b4ab0a2",
        "6b3be2eca24b8df8",
        "12c04a7891fa15a9",
        "8031412b1b484535",
        "0b14d08509aa3663",
        "9baf32108e602c17"
    };

    static readonly string[] Cities =
    {
        "a333fa5ce0cffc7e",
        "963ba3cbaf25abed",
        "d8d2baf4ae97d9d4",
        "145bd34277bf6f02",
        "5e840628bf7c570f",
        "bc1442c4022d404f",
        "8e3cbeb8fd3c8eae",
        "04333a472452044c",
        "b07c36b855fc60d9",
        "ad4b3ed723a15079",
        "5dc2ba8f7b2c2000",
        "60922b3eff5c730e",
        "154e4f3384dd4e60",
        "3854f2034bfee17c",
        "0435e2c858b3138a",
        "a350b7088801dabc",
        "ce1b8aef09793f2d",
        "4d62f9c8c5ee2965",
        "c23b6312f16d1d6c",
        "2280a6b8a5e55e01"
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
