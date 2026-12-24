// Every place has somewhere to sit within a short walk (#1667): the seats read from the villages' own recipes (VillageSeats) at home, on the near isle and on eleven of the ordinary islands' homes, how far from a door the nearest is, and that a village's seats are found where it was stood and go with it (SeatsLaid).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class VillageSeatsTests
{
    const float AShortWalk = 30f;

    static string Told(string name, SettlementPlan plan, List<LaidSeat> rests, out float furthest)
    {
        var seats = rests.Where(r => !r.lying).ToList();
        var away = plan.buildings.Where(b => b.household.people > 0).Select(b => seats.Count == 0 ? float.PositiveInfinity : seats.Min(s => (new Vector2(s.at.x, s.at.z) - b.at).magnitude)).OrderBy(d => d).ToList();
        furthest = away.Count == 0 ? 0f : away[^1];
        return $"{name}: {seats.Sum(s => s.takes)} to sit on, {rests.Count(r => r.lying)} to lie on; from a home to the nearest seat {(away.Count == 0 ? 0f : away[away.Count / 2]):0} m in the middle, {furthest:0} m at most";
    }

    [Test]
    public void AnOrdinaryIslandsHomeHasASeat([NUnit.Framework.Range(0, 10)] int which)
    {
        var (land, _, place) = HomesLandTests.Made(which);
        string told = Told(HomesLandTests.chosen[which].name + ", " + land.places[0].home.people, place.plan, place.rests, out float furthest);
        TestContext.Out?.WriteLine(told);
        Assert.LessOrEqual(furthest, AShortWalk);
        foreach (var r in place.rests.Where(r => !r.lying)) Assert.Less(Mathf.Abs(r.at.y - land.HeightHere(r.at.x, r.at.z)), 4f);
    }

    [Test]
    public void HomeAndTheNearIsleHaveTheirs()
    {
        HomeIslandGround.Fill();
        NearIsleGround.Fill();
        foreach (string key in new[] { HomeVillageMade.Key, NearVillageMade.Key })
        {
            var place = PlaceList.Find(key);
            var plan = place.Plan;
            var ground = place.Ground;
            string told = Told(key, plan, VillageSeats.Of(plan, (x, z) => ground.Height(x, z)), out float furthest);
        TestContext.Out?.WriteLine(told);
            Assert.LessOrEqual(furthest, 40f);
        }
    }

    [Test]
    public void SeatsAreFoundWhereTheVillageStandsAndGoWithIt()
    {
        var by = new object();
        SeatsLaid.Lay(by, new[] { new LaidSeat(new Vector3(2f, 0.4f, 0f), 90f, false, 2) }, Matrix4x4.TRS(new Vector3(1000f, 3f, 500f), Quaternion.Euler(0f, 90f, 0f), Vector3.one));
        var there = SeatsLaid.Near(new Vector3(1000f, 3f, 497f));
        Assert.AreEqual(1, there.Count);
        Assert.Less((there[0].at - new Vector3(1000f, 3.4f, 498f)).magnitude, 0.01f);
        Assert.AreEqual(180f, there[0].facing, 0.01f);
        Assert.IsEmpty(SeatsLaid.Near(new Vector3(0f, 3f, 0f)));
        SeatsLaid.Take(by);
        Assert.IsEmpty(SeatsLaid.Near(new Vector3(1000f, 3f, 497f)));
    }
}
