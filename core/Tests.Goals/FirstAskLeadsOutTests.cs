// The first ask of a board told which shores a crew has walked (AskTerms.walked): it leads to one not walked within the boat's reach, whatever day it is; the board is as before when it is told nothing, or when every shore near has been walked; and it is the same on every machine.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class FirstAskLeadsOutTests
{
    sealed class Sea : IAskWorld
    {
        static readonly float[] Km = { 0f, 3f, 6f, 9f, 13f, 22f };

        public IReadOnlyList<int> Near(int place, int most) => Enumerable.Range(0, Km.Length).Where(p => p != place).OrderBy(p => KmBetween(place, p)).Take(most).ToList();
        public bool Charted(int place) => false;
        public bool Sighted(int place) => place < 3;
        public bool Peopled(int place) => true;
        public string[] GoodsOf(int place) => new[] { "coconut", "flax" };
        public string[] FishOf(int place) => new[] { "cod" };
        public string[] BeastsOf(int place) => new string[0];
        public string[] WrecksOf(int place) => new string[0];
        public float KmBetween(int a, int b) => System.Math.Abs(Km[a] - Km[b]);
    }

    static AskTerms Walked(float leadsKm, params int[] walked) => new() { boat = AskBoat.Raft, walked = p => p == 0 || walked.Contains(p), leadsKm = leadsKm };

    static List<Ask> Board(int day, AskTerms terms) => AskBoard.For(5, 0, day, new Sea(), terms: terms);

    static string Said(List<Ask> board) => string.Join("\n", board);

    static IEnumerable<int> Shores(Ask a) => a.steps.Where(s => s.where > 0).Select(s => s.where);

    [Test]
    public void EveryDaysFirstAskLeadsToAShoreNotWalked()
    {
        for (int day = 0; day < 60; day++)
        {
            var to = Shores(Board(day, Walked(14f, 1, 2))[0]).ToList();
            Assert.That(to, Is.SubsetOf(new[] { 3, 4 }), $"day {day}");
            Assert.IsNotEmpty(to, $"day {day}");
        }
    }

    [Test]
    public void OnlyAsFarAsTheBoatDares()
    {
        for (int day = 0; day < 60; day++) CollectionAssert.AreEqual(new[] { 3 }, Shores(Board(day, Walked(10f, 1, 2))[0]).Distinct(), $"day {day}");
    }

    [Test]
    public void WithEveryShoreWalkedTheBoardIsAsBefore()
    {
        for (int day = 0; day < 30; day++) Assert.AreEqual(Said(Board(day, new AskTerms { boat = AskBoat.Raft })), Said(Board(day, Walked(14f, 1, 2, 3, 4, 5))));
    }

    [Test]
    public void TheBoardStillHoldsNoTwoOfAKindAmongItsFirstThree()
    {
        for (int day = 0; day < 60; day++) CollectionAssert.AllItemsAreUnique(Board(day, Walked(14f, 1)).Take(AskBoard.Slots).Select(a => a.archetype));
    }

    [Test]
    public void ItIsTheSameTwice() => Assert.AreEqual(Said(Board(7, Walked(14f, 1))), Said(Board(7, Walked(14f, 1))));
}
