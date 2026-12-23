// The board asks only for what a crew can do (#1641): nothing the game cannot do yet (raising, hunting) is offered to any boat, sounding waits for the canoe and a storm for the ship; the first three asks lie within the reach of the boat the crew has, and the ship's lie anywhere; a race runs from when it is taken, for twice the fair time, and one hung back is new again.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class BoardWithinReachTests
{
    sealed class Sea : IAskWorld
    {
        static readonly float[] Km = { 0f, 3f, 6f, 9f, 14f, 22f, 31f, 48f };

        public IReadOnlyList<int> Near(int place, int most) => Enumerable.Range(0, Km.Length).Where(p => p != place).OrderBy(p => KmBetween(place, p)).Take(most).ToList();
        public bool Charted(int place) => place % 2 == 0;
        public bool Sighted(int place) => place != 3;
        public bool Peopled(int place) => true;
        public string[] GoodsOf(int place) => new[] { "coconut", "flax" };
        public string[] FishOf(int place) => new[] { "cod" };
        public string[] BeastsOf(int place) => new[] { "wolf" };
        public string[] WrecksOf(int place) => new[] { "old canoe" };
        public float KmBetween(int a, int b) => System.Math.Abs(Km[a] - Km[b]);
    }

    const int Days = 400;
    static readonly Sea sea = new();

    static IEnumerable<List<Ask>> Boards(AskTerms terms) => Enumerable.Range(0, Days).Select(day => AskBoard.For(1, 0, day, sea, AskBoard.Slots, null, terms));

    static HashSet<string> Kinds(AskTerms terms) => Boards(terms).SelectMany(b => b).Select(a => a.archetype).ToHashSet();

    [Test]
    public void NothingNobodyCanDoYetIsOffered()
    {
        foreach (var terms in new[] { null, new AskTerms { boat = AskBoat.Raft }, new AskTerms { boat = AskBoat.Canoe }, new AskTerms { boat = AskBoat.Ship } })
        {
            var kinds = Kinds(terms);
            CollectionAssert.DoesNotContain(kinds, "raise");
            CollectionAssert.DoesNotContain(kinds, "hunt");
            Assert.AreEqual(terms?.boat == AskBoat.Ship, kinds.Contains("weather"), $"a storm to ride out, for {terms?.boat}");
            Assert.AreEqual(terms?.boat is AskBoat.Canoe or AskBoat.Ship, kinds.Contains("sound"), $"a gap to sound, for {terms?.boat}");
            foreach (var always in new[] { "fetch", "carry", "ferry", "chart", "catch", "race", "supply", "gather" }) CollectionAssert.Contains(kinds, always);
        }
    }

    [Test]
    public void TheFirstThreeAsksLieWithinTheBoatsReach()
    {
        float Furthest(AskBoat boat) => Boards(new AskTerms { boat = boat }).SelectMany(b => b).SelectMany(a => a.steps).Where(s => s.where >= 0).Max(s => sea.KmBetween(0, s.where));
        Assert.LessOrEqual(Furthest(AskBoat.Raft), AskPace.Default.raftReachKm);
        Assert.That(Furthest(AskBoat.Canoe), Is.InRange(AskPace.Default.raftReachKm, AskPace.Default.canoeReachKm));
        Assert.Greater(Furthest(AskBoat.Ship), AskPace.Default.canoeReachKm);
        foreach (var board in Boards(new AskTerms { boat = AskBoat.Raft })) Assert.AreEqual(AskBoard.Slots, board.Count(a => int.Parse(a.id.Split(':')[2]) < AskBoard.Slots), "three asks still hang");
    }

    [Test]
    public void ARaceRunsFromWhenItIsTakenAndOneHungBackIsNewAgain()
    {
        var race = Boards(new AskTerms { boat = AskBoat.Raft }).SelectMany(b => b).First(a => a.archetype == "race");
        double fair = 2.0 * AskPace.Default.Seconds(sea.KmBetween(0, race.steps[0].where)), late = race.offered + 1000.0;
        var j = new Journal();
        Assert.AreEqual(late + 2.0 * fair, race.DueBy(late), 1e-6);
        Assert.IsTrue(j.Take(race, late));
        Assert.AreEqual(late + 2.0 * fair, race.until, 1e-6);
        Assert.IsFalse(race.Lapse(late + 1.99 * fair));
        Assert.IsTrue(j.GiveUp(race));
        Assert.IsTrue(double.IsPositiveInfinity(race.until));
        Assert.IsTrue(j.Take(race, late + 5000.0));
        Assert.AreEqual(late + 5000.0 + 2.0 * fair, race.until, 1e-6);
        Assert.IsTrue(race.Lapse(race.until + 1.0));
    }
}
