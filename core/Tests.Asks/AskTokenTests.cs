// What a token shows (#1554): a notch for each thing asked and a peg for each given, the pay in discs that add up to it, the time left as a cord, every good that can be brought in a picture of its own, all of it on the slat, and cheap to draw.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class AskTokenTests
{
    static Ask Wanting(string what, int need, int coins, int done = 0, double until = double.PositiveInfinity)
    {
        var a = new Ask { id = "a", giver = HomeSea.Home, until = until };
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = what, where = HomeSea.Home, need = need, done = done });
        a.reward.coins = coins;
        return a;
    }

    static int Count(AskToken t, KitLook look, BuiltParts.Shape shape) => t.parts.Count(p => p.look == look && p.shape == shape);

    [Test]
    public void ItsNumbersAndPartsAreTheAsks()
    {
        var t = new AskToken(Wanting("coconut", 5, 123, 2), 0.0);
        Assert.AreEqual((5, 2, 1, 2, 3), (t.asked, t.given, t.gold, t.silver, t.bronze));
        Assert.AreEqual(5, Count(t, KitLook.Opening, BuiltParts.Shape.Box));
        Assert.AreEqual(2, Count(t, KitLook.Shell, BuiltParts.Shape.Box));
        Assert.AreEqual(123, t.discs.Sum(d => d.metal == CoinMetal.Gold ? Coins.Gold : d.metal == CoinMetal.Silver ? Coins.Silver : Coins.Bronze));
        Assert.IsFalse(t.hasDeadline);
    }

    [Test]
    public void ItsCordIsAsLongAsTheTimeLeft()
    {
        float Cord(double now)
        {
            var t = new AskToken(Wanting("fish", 3, 24, 0, 100.0), now);
            Assert.IsTrue(t.hasDeadline);
            return t.parts.Single(p => p.look == KitLook.Rope && p.shape == BuiltParts.Shape.Round).size.z;
        }
        Assert.AreEqual(AskToken.High, Cord(0.0), 1e-4f);
        Assert.AreEqual(AskToken.High * 0.25f, Cord(75.0), 1e-4f);
        Assert.Less(Cord(200.0), 0.01f);
    }

    [Test]
    public void ARacesCordIsWholeUntilItIsTaken()
    {
        var race = Wanting("coconut", 1, 24, 0);
        race.lasts = 100.0;
        Assert.AreEqual(1f, new AskToken(race, 500.0).timeLeft, 1e-4f);
        new Journal().Take(race, 500.0);
        Assert.AreEqual(0.25f, new AskToken(race, 575.0).timeLeft, 1e-4f);
    }

    [Test]
    public void TheNotchesTheDiscsAndTheThingKeepToTheSlat([Values("coconut", "fish", "resin", "flax", "a thing not drawn yet")] string what, [Values(1, 144, 199)] int coins)
    {
        var t = new AskToken(Wanting(what, 8, coins, 8), 0.0);
        foreach (var p in t.parts.Concat(t.discs.Select(d => d.part)))
            foreach (var c in p.Corners())
            {
                Assert.LessOrEqual(Mathf.Abs(c.x), AskToken.Wide * 0.5f + 0.006f, $"{p.look} {p.shape}");
                Assert.GreaterOrEqual(c.y, -AskToken.Drop - AskToken.High - 1e-4f, $"{p.look} {p.shape}");
            }
        for (int a = 0; a < t.discs.Count; a++)
            for (int b = a + 1; b < t.discs.Count; b++)
                Assert.Greater((t.discs[a].part.at - t.discs[b].part.at).magnitude, (t.discs[a].part.size.x + t.discs[b].part.size.x) * 0.5f, "no disc over another");
        int triangles = t.parts.Sum(p => p.Triangles) + t.discs.Sum(d => d.part.Triangles);
        TestContext.Out?.WriteLine($"{what}, 8 asked and given, {t.discs.Count} discs: {triangles} triangles");
        Assert.Less(triangles, 4000);
    }

    [Test]
    public void EachGoodHasAPictureOfItsOwn()
    {
        string Picture(string what) => string.Join(" ", new AskToken(Wanting(what, 1, 1), 0.0).parts.Select(p => $"{p.look}{p.shape}"));
        var all = new[] { "coconut", "fish", "resin", "flax", "?" }.Select(Picture).ToList();
        Assert.AreEqual(all.Count, all.Distinct().Count());
    }

    [Test]
    public void ADaysTokensAreItsAsks()
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(HomeBoardTests.At(0));
        var tokens = asks.Tokens(HomeBoardTests.At(0));
        CollectionAssert.AreEqual(asks.board.Select(a => (a.id, a.steps[0].what, a.steps[0].need)), tokens.Select(t => (t.ask, t.what, t.asked)));
    }
}
