// Every door, stair, ladder, gangway, bridge and way of the ten towns tried close up (core/Islands/TownTried.cs) by a body of the player's size, both ways, and none may stop it; and with a log on its shoulder, where the few that stop it are counted: a wound stair round a mast or a stem, a low lintel, a narrow turn. And the walk itself held: it tries the town that is drawn, and says so if a second making differs by one part.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TownsTriedTests
{
    static readonly Dictionary<string, int> StopsALog = new() { [CapLanding.Key] = 1, [ConeLanding.Key] = 2, [ChalkQuarter.Key] = 1, [BoneLanding.Key] = 1, [FjordTown.Key] = 1, [HulkLanding.Key] = 2 };

    static IEnumerable<string> Others => new[] { CapLanding.Key, ConeLanding.Key, ChalkQuarter.Key, SaltQuarter.Key, BoneLanding.Key, FjordTown.Key, HulkLanding.Key, GiantLanding.Key, RookeryLanding.Key };

    [Test]
    public void NothingInTheStiltCityStopsAPersonOrTheirLog() => Tried(StiltQuarter.Key);

    [TestCaseSource(nameof(Others)), Category("Long")]
    public void NothingInTheOtherTownsStopsAPersonAndFewThingsTheirLog(string key) => Tried(key);

    static void Tried(string key)
    {
        var tried = new TownTried(new TownWalked(key));
        TestContext.Out?.WriteLine(tried.Table());
        Assert.IsEmpty(tried.town.faults.Where(f => f.kind is "drawn" or "made again").Select(f => f.ToString()));
        Assert.IsEmpty(tried.faults, $"dotnet run --project core/Islands -c Release -- tried {key}\n{string.Join("\n", tried.faults)}");
        Assert.LessOrEqual(tried.laden.Count, StopsALog.TryGetValue(key, out int n) ? n : 0, string.Join("\n", tried.laden));
    }

    static KitRecipe Hut(bool basket)
    {
        var r = KitRecipe.Made("test", "hut", 3f, 3f);
        r.Begin(KitPart.Wall, CityLooks.Stone);
        r.Box(CityLooks.Stone, Vector3.zero, new Vector3(3f, 2f, 0.2f));
        if (basket) r.Box(CityLooks.Stone, new Vector3(1f, 0f, 1f), new Vector3(1.4f, 0.4f, 1.4f));
        return r;
    }

    static KitMesh Town(params bool[] baskets) => KitMesh.Followed(() =>
    {
        var m = KitMesh.Made();
        for (int i = 0; i < baskets.Length; i++)
        {
            m.Owner(QuarterPieces.Building, i);
            m.Add(Hut(baskets[i]), new Vector3(5f * i, 0f, 0f), Quaternion.identity);
        }
        return m;
    });

    [Test]
    public void ATownMadeASecondTimeWithOnePartLessIsToldFromTheFirstAndByWhoseItIs()
    {
        KitMesh first = Town(true, true), again = Town(true, true), less = Town(true, false);
        KitMesh.Owned Of(KitMesh m, int i) => m.Parted.Single(o => o.kind == QuarterPieces.Building && o.index == i);
        Assert.AreEqual(first.Triangles, first.Parted.Sum(o => o.triangles.Sum(t => t.to - t.from)) / 3, "every triangle has its owner");
        for (int i = 0; i < 2; i++) Assert.IsNull(TownWalked.Unlike(first, Of(first, i), again, Of(again, i)));
        Assert.IsNull(TownWalked.Unlike(first, Of(first, 0), less, Of(less, 0)));
        Assert.IsNotNull(TownWalked.Unlike(first, Of(first, 1), less, Of(less, 1)));
    }

    [Test]
    public void APieceMadeOnlyOfGrownBasketsHasItsHeightAndItsRoom()
    {
        var piece = KitRecipe.Thing("stilt", "baskets", 1f, 0.5f, 3);
        StiltParts.Basket(piece, new Vector3(0.5f, 0f, 0.25f), 0.4f, 0.3f, null, 3);
        Assert.IsEmpty(piece.near);
        Assert.IsTrue(piece.Extent(out var lo, out var hi));
        Assert.That(hi.y - lo.y, Is.InRange(0.2f, 0.5f));
        var room = new StiltRoom(KitRecipe.Made("stilt", "room", 3f, 3f), 0f, 0f, 3f, 3f, 0f, null);
        room.Keep(new Vector2(0f, 0f), new Vector2(3f, 1.5f));
        var at = room.Stand(piece, new Vector2(1.5f, 0f), new[] { StiltRoom.Front, StiltRoom.Back }, 0f, false, 0.03f, false);
        Assert.IsNotNull(at);
        Assert.Greater(at.Value.z, 1.5f, "it stands clear of what is kept free");
    }
}
