// Where a crew's coins are kept and where people's own mats lie (#1563, #1567), on seeds 1 to 5: the crew's chest under the shelter with nothing of the village through it and nobody working within an arm of it; a mat by every door that no thing, wall or other mat is in; and nine coins of a metal in a palm each to be seen past the others.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HoardPlacesTests
{
    System.Action asItWas;

    [OneTimeSetUp]
    public void Made()
    {
        var (made, trades, traded, gathered) = (HomeVillageLaid.Made, HomeVillageLaid.Trades, HomeVillageWorks.Traded, Coconuts.Gathered);
        var (works, ground, fine, drawnFine, reach, stands) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn);
        var world = IslandWorld.Use(new IslandWorld());
        asItWas = () =>
        {
            (HomeVillageLaid.Made, HomeVillageLaid.Trades, HomeVillageWorks.Traded, Coconuts.Gathered) = (made, trades, traded, gathered);
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn) = (works, ground, fine, drawnFine, reach, stands);
            IslandWorld.Use(world);
        };
        IslandWorld.Current.GrowHome(true);
        HomeVillageLaid.Made = HomeVillageLaid.Trades = true;
        HomeVillageLaid.Fill();
    }

    [OneTimeTearDown]
    public void AsItWas() => asItWas();

    static List<string> Through(HomeVillagePlan plan, TradeFrame frame, float halfWide, float halfDeep, float from, float to)
    {
        var found = new List<string>();
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
            foreach (var s in recipe.near)
            {
                var at = frame.Local(corner + Quaternion.Euler(0f, turn, 0f) * s.at);
                if (Mathf.Abs(at.x) < halfWide && Mathf.Abs(at.z) < halfDeep && at.y > from && at.y < to) found.Add($"{recipe.type}: {s.look} at {at}");
            }
        return found;
    }

    [Test]
    public void TheCrewsChestStandsUnderTheShelterClearOfEverybody([NUnit.Framework.Range(1, 5)] int seed)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var chest = HoardPlaces.Chest(plan);
        CollectionAssert.IsEmpty(Through(plan, chest, PurseThings.ChestWide * 0.5f + 0.1f, PurseThings.ChestDeep * 0.5f + 0.1f, 0.03f, 0.9f));
        var shelter = plan.site.Local(plan.Piece(HomePieceKind.Shelter).at);
        Assert.Less(Mathf.Abs(HoardPlaces.ChestAt.x - shelter.x), HomeVillageKit.SailsWide * 0.5f - PurseThings.ChestWide);
        Assert.Less(Mathf.Abs(HoardPlaces.ChestAt.y - shelter.y), HomeVillageKit.SailsDeep * 0.5f - PurseThings.ChestDeep);
        for (int who = 0; who < HomeCast.Count; who++)
            foreach (HomeWhen when in System.Enum.GetValues(typeof(HomeWhen)))
                if (HomePosts.Of(who, when) is { } post) Assert.Greater((new Vector2(post.u, post.v) - HoardPlaces.ChestAt).magnitude, 1.1f, $"{who} {when}");
    }

    [Test]
    public void EverybodysMatLiesByTheirDoorWithNothingInIt([NUnit.Framework.Range(1, 5)] int seed)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var town = TalkTowns.Home(plan, null);
        var mats = town.homes.Zip(HoardPlaces.Mats(plan, town), (h, mat) => (h, mat)).ToList();
        foreach (var (h, mat) in mats)
        {
            var at = new Vector2(mat.at.x, mat.at.z);
            Assert.Less((at - h.door).magnitude, 2.7f, h.quarter);
            Assert.Greater(HoardPlaces.Room(town.ground, at), HoardPlaces.MatWide * 0.4f, h.quarter);
            CollectionAssert.IsEmpty(Through(plan, mat, HoardPlaces.MatWide * 0.4f, HoardPlaces.MatDeep * 0.4f, 0.06f, 1.2f), h.quarter);
            Assert.IsTrue(HoardPlaces.OnMat(mat, mat.at + Vector3.up * 0.1f));
            Assert.IsFalse(HoardPlaces.OnMat(mat, new Vector3(h.door.x, mat.at.y, h.door.y)));
            Assert.IsFalse(mats.Any(o => o.h != h && (o.mat.at - mat.at).magnitude < 1.2f));
        }
    }

    [Test]
    public void EveryCoinInAPalmShowsAndTheyAddUp()
    {
        for (int sum = 0; sum < 1000; sum++)
        {
            var coins = PurseThings.InPalm(sum);
            Assert.AreEqual(sum, coins.Sum(c => c.metal switch { CoinMetal.Gold => Coins.Gold, CoinMetal.Silver => Coins.Silver, _ => 1 }));
            for (int a = 0; a < coins.Count; a++)
                for (int b = a + 1; b < coins.Count; b++) Assert.Greater((coins[a].at - coins[b].at).magnitude, 0.0155f, $"{sum}: one hides another");
            Assert.LessOrEqual(coins.Select(c => Mathf.Abs(c.at.x)).DefaultIfEmpty().Max(), 0.033f);
        }
        Assert.AreEqual(9, PurseThings.InPalm(9).Count);
        CollectionAssert.AreEqual(new[] { 0, 1, 1, 2, 2, 3, 3, 4, 4 }, new[] { 0, 1, 9, 10, 49, 50, 149, 150, 900 }.Select(PurseThings.Fill));
    }

    [Test]
    public void APalmIsTurnedToWhoeverReadsIt([Values(0, 1)] int hand)
    {
        var body = Quaternion.Euler(0f, 30f, 0f);
        var ahead = body * Vector3.forward;
        Assert.Greater(Vector3.Dot(OpenPalm.Up(0f, ahead), ahead), 0.3f, "held out, it leans to a friend");
        Assert.Less(Vector3.Dot(OpenPalm.Up(60f, ahead), ahead), 0f, "looked into, to its own eyes");
        var up = OpenPalm.Up(20f, ahead);
        var fingers = OpenPalm.Fingers(hand, body, up);
        var turned = OpenPalm.Turned(new Vector3(0.1f, 0.9f, 0.2f), Vector3.right, fingers, up);
        Assert.Less((turned * Vector3.right - up).magnitude, 1e-3f);
        Assert.Greater(Vector3.Dot(turned * new Vector3(0f, 0.9f, 0.2f).normalized, fingers), 0.999f);
        var wrist = OpenPalm.Wrist(hand, Vector3.up * 1.6f, body, 20f);
        Assert.Less((wrist - new Vector3(0f, 1.32f, 0f)).magnitude, 0.58f, "within an arm of the shoulder");
    }
}
