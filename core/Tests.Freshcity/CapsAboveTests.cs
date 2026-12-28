// The city grown round great caps (#1794): the stems stand on the land before anything is laid and nothing cuts the ground for them; a second level of decks, bridges, stairs and rooms over the ground's streets, every bit of it walked to from the landing in a player's own measures, with no place to walk off into the air; and that the walk finds a rail or a bridge taken away.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CapsAboveTests
{
    static readonly System.Lazy<FreshCity> made = new(Laid);

    static FreshCity Laid()
    {
        var r = CityRecipes.Kept("caps");
        return new FreshCity(FreshIsland.Shape(r.land, r.seed), GroundLayers.WeatherFrom(r.seed), r.seed, r);
    }

    static FreshCity City => made.Value;

    static CityAbove Above => City.Plan.above;

    static AboveWalked Walked(System.Predicate<AboveBox> without) => new(Above, City.level, City.plots, CityAboveSolids.Of(Above).Where(b => !without(b)).ToList());

    [Test]
    public void TheStemsAreOlderThanTheStreetsAndNoWayOrHouseGoesThroughOne()
    {
        Assert.That(City.read.caps.Count, Is.GreaterThan(100));
        foreach (var c in City.read.caps)
        {
            foreach (var w in City.level.ways) Assert.That(w.Nearest(c.At, out _), Is.GreaterThan(c.Round), w.name);
            foreach (var p in City.plots.all.Where(p => p.role != BuildingRole.Great)) Assert.That(new SquareOblong(p.at, p.front, p.wide, p.deep).Off(c.At), Is.GreaterThan(c.Round), p.type);
        }
    }

    [Test]
    public void TheGroundIsNotCutForIt()
    {
        for (int c = 0; c < City.level.ground.v.Length; c += 97)
            Assert.That(City.level.ground.v[c], Is.EqualTo(City.level.before.v[c]));
        Assert.That(City.level.runs, Is.Empty);
        Assert.That(City.Plan.uncut);
    }

    [Test]
    public void EveryDeckAndRoomIsWalkedToAndNobodyFalls()
    {
        var walked = Walked(_ => false);
        Assert.That(walked.unreached, Is.Empty);
        Assert.That(walked.falls, Is.Empty);
        Assert.That(Above.Decks().Count(), Is.GreaterThan(12));
        Assert.That(Above.rooms.Count, Is.GreaterThan(30));
        Assert.That(Above.Decks().Count(Above.Stair), Is.GreaterThan(2));
    }

    [Test]
    public void ARailTakenAwayIsFound()
    {
        var s = Above.spans[0];
        var middle = s.At(0.5f);
        var walked = Walked(b => b.size.y > 0.7f && b.size.y < 1.3f && (b.centre - middle).magnitude < 2.5f);
        Assert.That(walked.falls.Any(f => (f.at - middle).magnitude < 4f));
    }

    [Test]
    public void AStairTakenAwayLeavesTheQueensGalleryUnreached()
    {
        var hers = new Vector3(Above.queenAt.x, 0f, Above.queenAt.y);
        float over = Above.queenFloor + Above.queenDeck + 1f;
        var walked = Walked(b => b.size.y < 0.25f && b.centre.y > over && b.centre.y < over + 0.8f && (new Vector3(b.centre.x, 0f, b.centre.z) - hers).magnitude < 14f);
        Assert.That(walked.unreached, Has.Some.Contains("gallery"));
    }

    [Test]
    public void ABridgeStandsClearOfTheRoofsUnderIt()
    {
        foreach (var s in Above.spans)
            for (float t = 0.1f; t < 0.95f; t += 0.1f)
            {
                var p = s.At(t);
                Assert.That(p.y - City.level.before[new Vector2(p.x, p.z)], Is.GreaterThan(2.2f));
            }
    }

    [Test]
    public void TheMarketHasItsStallsUnderYoungCaps()
    {
        var plan = City.Plan;
        var stalls = plan.furniture.Where(f => f.kind == "spore stall").ToList();
        Assert.That(stalls.Count, Is.GreaterThanOrEqualTo(8));
        foreach (var s in stalls) Assert.That(plan.OffTheMarket(s.at), Is.LessThan(3f));
        Assert.That(plan.furniture.Count(f => f.kind == "young cap"), Is.GreaterThanOrEqualTo(3));
    }

    [Test]
    public void TheSameCityComesTwiceToTheBit()
    {
        var again = Laid().Plan.above;
        Assert.That(again.caps.Select(c => c.at), Is.EqualTo(Above.caps.Select(c => c.at)));
        Assert.That(again.spans.Select(s => (s.a, s.b)), Is.EqualTo(Above.spans.Select(s => (s.a, s.b))));
        Assert.That(again.rooms.Select(r => r.at), Is.EqualTo(Above.rooms.Select(r => r.at)));
        Assert.That(again.queenHead, Is.EqualTo(Above.queenHead));
    }

    [Test]
    public void ThoseAboveKeepToTheBoards()
    {
        var folk = new AboveFolk(Above);
        var boards = CityAboveSolids.Of(Above).Where(b => b.size.y < 0.3f).ToList();
        for (int k = 0; k < 40; k++)
            foreach (var p in folk.At(18.5f, k * 7.3))
                Assert.That(boards.Exists(b => b.Through(p.at.x, p.at.z, 0.02f, out _, out float high) && Mathf.Abs(high - p.at.y) < 0.35f), $"{p.who} at {p.at}");
    }
}
