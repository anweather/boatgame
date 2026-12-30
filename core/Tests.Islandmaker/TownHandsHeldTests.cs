using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The rules of a town's hands (-town-hands) on a small made town: doors by the part of the day, barred at night, fallen to when nobody is by, never shut on anybody, and the same for two players however late a word comes (TownDoorsHeld); what sounds, struck for something and for nothing (TownStruck); a loaf taken, paid for, put back or walked away with (TownGoodsTaken); and who looks at whoever sits down beside them (TownSeat).
public class TownHandsHeldTests
{
    static TownDoor Leaf(TownDoorKind kind) => new() { who = "the net maker's", by = kind is TownDoorKind.Inn or TownDoorKind.Public ? "" : "the net maker's", kind = kind, hinge = Vector3.zero, wide = 0.9f, high = 1.95f, near = -0.05f, far = 0f, shut = 90f, turns = 120f };

    static TownDoorsHeld Doors(float hour, params TownDoorKind[] kinds)
    {
        var h = new TownHands();
        foreach (var k in kinds) h.doors.Add(Leaf(k));
        var held = new TownDoorsHeld(h);
        held.At(hour);
        return held;
    }

    static readonly Vector3 Out = new(0.45f, 0f, 0.6f), In = new(0.45f, 0f, -0.6f);
    static readonly Vector3[] Nobody = System.Array.Empty<Vector3>();

    [Test]
    public void AShopStandsOpenByDayAHomeIsShutAndAllButTheInnAreBarredAtNightFromOutside()
    {
        var day = Doors(12f, TownDoorKind.Shop, TownDoorKind.Home, TownDoorKind.Inn, TownDoorKind.Store);
        Assert.AreEqual(new[] { true, false, true, false }, Enumerable.Range(0, 4).Select(day.Open));
        Assert.IsTrue(day.Outside(1, Out) && !day.Outside(1, In));
        Assert.IsTrue(day.Push(1, Out, out bool open) && open);
        var night = Doors(23.5f, TownDoorKind.Shop, TownDoorKind.Home, TownDoorKind.Inn, TownDoorKind.Store);
        Assert.IsFalse(night.Push(0, Out, out _));
        Assert.IsFalse(night.Push(1, Out, out _));
        Assert.IsTrue(night.Push(2, Out, out _), "the inn is never barred");
        Assert.IsTrue(night.Push(1, In, out _), "from inside the bar is lifted");
        Assert.IsFalse(night.Push(3, In, out _));
    }

    [Test]
    public void AskingItsDoorsEveryFrameLeavesNothingBehind()
    {
        var d = Doors(12f, TownDoorKind.Home, TownDoorKind.Home, TownDoorKind.Shop);
        var by = new List<Vector3> { Out };
        d.Push(0, Out, out _);
        long from = 0;
        for (int i = 0; i < 1100; i++)
        {
            if (i == 100) from = System.GC.GetAllocatedBytesForCurrentThread();
            d.Fallen(1f / 60f, by);
            d.Step(1f / 60f, by);
        }
        Assert.Less((System.GC.GetAllocatedBytesForCurrentThread() - from) / 1000, 100, "bytes a frame");
    }

    [Test]
    public void WalkingIntoItOpensItAndItFallsToOnceNobodyIsBy()
    {
        var d = Doors(12f, TownDoorKind.Home);
        Assert.AreEqual(-1, d.WalkedInto(Out, Vector3.forward));
        Assert.AreEqual(0, d.WalkedInto(new Vector3(0.45f, 0f, 0.27f), Vector3.back * 0.02f));
        d.Push(0, Out, out _);
        for (int i = 0; i < 90; i++) d.Step(1f / 60f, Nobody);
        Assert.AreEqual(1f, d.Share(0), 1e-3f);
        for (int i = 0; i < 600; i++) Assert.IsEmpty(d.Fallen(1f / 60f, new[] { Out }), "somebody is by");
        Assert.IsEmpty(d.Fallen(TownDoorsHeld.FallsAfter * 0.5f, Nobody));
        Assert.AreEqual(new[] { 0 }, d.Fallen(TownDoorsHeld.FallsAfter * 0.6f, Nobody));
        Assert.IsFalse(d.Open(0));
    }

    [Test]
    public void ALeafTurningToWaitsForWhoeverStandsInItsWay()
    {
        var d = Doors(12f, TownDoorKind.Home);
        d.Push(0, Out, out _);
        for (int i = 0; i < 90; i++) d.Step(1f / 60f, Nobody);
        d.Push(0, In, out _);
        var stands = new Vector3(0.5f, 0f, -0.4f);
        for (int i = 0; i < 300; i++)
        {
            d.Step(1f / 60f, new[] { stands });
            var along = d.doors[0].Along(d.Share(0));
            Assert.Greater((stands - along * Mathf.Clamp(Vector3.Dot(stands, along), 0f, 0.9f)).magnitude, TownDoorsHeld.Body);
        }
        Assert.Greater(d.Share(0), 0.05f);
        for (int i = 0; i < 90; i++) d.Step(1f / 60f, Nobody);
        Assert.AreEqual(0f, d.Share(0), 1e-3f);
    }

    [Test]
    public void TwoPlayersSeeTheSameDoorsThoughAWordIsLostToldTwiceOrComesInTheEvening()
    {
        TownDoorsHeld keeper = Doors(18.9f, TownDoorKind.Home, TownDoorKind.Shop), guest = Doors(18.9f, TownDoorKind.Home, TownDoorKind.Shop);
        keeper.Push(0, Out, out _);
        keeper.Push(1, Out, out _);
        foreach (var (door, open, under) in keeper.Swung().Concat(keeper.Swung()).ToList()) guest.Told(door, open, under);
        for (int i = 0; i < 2; i++) Assert.AreEqual(keeper.Open(i), guest.Open(i));
        keeper.At(19.1f);
        guest.At(19.1f);
        Assert.IsFalse(guest.Told(0, true, TownDoorsHeld.Day), "a word from the day is not taken in the evening");
        for (int i = 0; i < 2; i++) Assert.AreEqual(keeper.Open(i), guest.Open(i));
    }

    [Test]
    public void AWatchStruckLaterIsNotAnsweredWhenAnEarlierSaveIsOpened()
    {
        var s = Struck(TownMeans.Watch);
        Assert.AreEqual(TownAnswer.TakesInAndShelters, s.Strike(0, 5000.0, true));
        s.ClockWentBack(5000.0, 4000.0);
        Assert.AreEqual(TownAnswer.HeadsTurn, s.AnswerAt(0, 5000.0));
        Assert.AreEqual(TownAnswer.KeeperAsks, s.Strike(0, 4000.0, false));
    }

    static TownStruck Struck(TownMeans means, string what = HandWords.Bell) => new(new TownHands { sounds = { new TownSounder { who = "the watch", what = what, means = means, size = Vector3.one * 0.6f } } });

    [Test]
    public void TheWatchsBellStruckForNothingIsAskedAboutThenHeldAndInAStormItWarns()
    {
        var s = Struck(TownMeans.Watch);
        Assert.AreEqual(TownAnswer.KeeperAsks, s.Strike(0, 100, false));
        Assert.AreEqual(TownAnswer.KeeperHoldsIt, s.Strike(0, 160, false));
        Assert.AreEqual(TownAnswer.OnlyKnocks, s.Strike(0, 300, false));
        Assert.AreEqual(TownStruck.Knocks, s.HeardTo(0, TownAnswer.OnlyKnocks));
        Assert.AreEqual(TownAnswer.TakesInAndShelters, s.Strike(0, 400, true), "a held bell rings for a storm");
        Assert.AreEqual(TownAnswer.KeeperAsks, s.Strike(0, 2000, false), "ten minutes on it is forgiven");
        var late = Struck(TownMeans.Watch);
        foreach (double at in new[] { 300.0, 2000.0, 160.0, 100.0 }) late.Strike(0, at, false);
        late.Strike(0, 400, true);
        foreach (double at in new[] { 100.0, 160.0, 300.0, 400.0, 2000.0 }) Assert.AreEqual(s.AnswerAt(0, at), late.AnswerAt(0, at), $"at {at}, told in another order");
        Assert.AreEqual(TownAnswer.FerryComes, Struck(TownMeans.Ferry, HandWords.ShellBell).Strike(0, 1, false));
        Assert.AreEqual(TownAnswer.HeadsTurn, Struck(TownMeans.Keepsake, HandWords.Drum).Strike(0, 1, false));
        var people = new[] { new Vector3(5f, 0f, 0f), new Vector3(100f, 0f, 0f), new Vector3(900f, 0f, 0f) };
        Assert.AreEqual(new[] { 0, 1 }, s.LookUp(0, TownAnswer.KeeperAsks, people));
        Assert.AreEqual(0, s.Keeper(0, people));
    }

    static TownGoodsTaken Table(bool sold, out Hoard crew)
    {
        var h = new TownHands();
        for (int k = 0; k < 3; k++) h.goods.Add(new TownGood { who = "the baker's", good = HandWords.Bread, at = new Vector3(k, 0.9f, 0f), size = Vector3.one * 0.2f, sold = sold });
        crew = new Hoard(HoardKind.Chest);
        crew.Add("fish", 5);
        return new TownGoodsTaken(h, new Settlement(1, SettlementKind.Village, 24, new[] { "bread" }, new[] { "fish" }) { barters = true });
    }

    [Test]
    public void ALoafOffAStallIsPaidForInFishAndTheFirstOffAHomesTableIsAGuests()
    {
        var t = Table(true, out var crew);
        Assert.AreEqual(TownSays.HoldsOutAHand, t.Take(0, "us", "one", 3, true));
        Assert.AreEqual("one", t.HeldBy(0));
        Assert.IsFalse(t.Lies(0, 3));
        int n = t.Wanted(0, "fish", "us", 5);
        Assert.That(n, Is.InRange(1, 5));
        Assert.AreEqual(TownSays.TooLittle, t.Pay(0, "us", crew, "pearl"));
        Assert.AreEqual(TownSays.Thanks, t.Pay(0, "us", crew, "fish"));
        Assert.AreEqual(5 - n, crew.Has("fish"));
        Assert.AreEqual(TownSays.Nods, t.Walks(0, "us", new Vector3(40f, 0f, 0f)));
        Assert.IsTrue(t.Lies(0, 4), "the stall is laid again the next day");
        var home = Table(false, out _);
        Assert.AreEqual(TownSays.Welcome, home.Take(0, "us", "one", 3, true));
        Assert.AreEqual(TownSays.HoldsOutAHand, home.Take(1, "us", "one", 3, true));
    }

    [Test]
    public void PutBackAllIsWellAndWalkedAwayWithItIsOwedAndAskedForFirst()
    {
        var t = Table(true, out var crew);
        t.Take(0, "us", "one", 3, true);
        Assert.IsFalse(t.PutBack(0, new Vector3(5f, 0f, 0f)));
        Assert.IsTrue(t.PutBack(0, new Vector3(0.2f, 0.9f, 0f)));
        Assert.IsTrue(t.Lies(0, 3));
        t.Take(0, "us", "one", 3, true);
        Assert.AreEqual(TownSays.CallsAfterYou, t.Walks(0, "us", new Vector3(10f, 0f, 0f)));
        Assert.AreEqual(TownSays.Nods, t.Walks(0, "us", new Vector3(11f, 0f, 0f)), "once");
        Assert.AreEqual(TownSays.Remembers, t.Walks(0, "us", new Vector3(30f, 0f, 0f)));
        Assert.AreEqual(1, t.Owed("us").Count);
        int alone = t.Price(1, "them");
        Assert.AreEqual(TownSays.AsksWhatIsOwedFirst, t.Take(1, "us", "two", 3, true));
        Assert.Greater(t.Price(1, "us"), alone);
        Assert.AreEqual(TownSays.Thanks, t.Pay(1, "us", crew, "fish"));
        Assert.IsEmpty(t.Owed("us"));
        Assert.AreEqual(TownSays.NobodySaw, t.Take(2, "us", "one", 3, false));
        Assert.AreEqual(TownSays.Remembers, t.Walks(2, "us", new Vector3(30f, 0f, 0f)), "no call, but they come to the bare place");
    }

    [Test]
    public void AGroundsFloorsAreTheSameWhicheverThreadAsksFirst()
    {
        var bare = PlaceList.Find("mountain-village").Ground is WorkedGround w ? w.Under : null;
        Assert.IsNotNull(bare);
        IEnumerable<(Vector2[] line, float floor)> Floors(ITestGround _)
        {
            for (int k = 0; k < 60; k++) yield return (new[] { new Vector2(4f * k, 0f), new Vector2(4f * k + 3f, 0f), new Vector2(4f * k + 3f, 3f), new Vector2(4f * k, 3f) }, 100f + k);
        }
        for (int round = 0; round < 100; round++)
        {
            var ground = new WorkedGround("floors", bare, _ => System.Array.Empty<EarthPad>(), floors: Floors);
            var said = new float[60];
            System.Threading.Tasks.Parallel.For(0, 60, k => said[k] = ground.FloorUnder(4f * k + 1.5f, 1.5f));
            Assert.AreEqual(Enumerable.Range(0, 60).Select(k => 100f + k), said, "round " + round);
        }
    }

    [Test]
    public void WhoeverSitsLooksAtWhoSitsDownBesideThem()
    {
        Assert.IsTrue(TownSeat.LooksAt(Vector3.zero, 0f, new Vector3(0.6f, 0f, 0.1f), out float turn));
        Assert.That(turn, Is.InRange(60f, 75.01f));
        Assert.IsFalse(TownSeat.LooksAt(Vector3.zero, 0f, new Vector3(3f, 0f, 0f), out _));
        Assert.IsFalse(TownSeat.LooksAt(Vector3.zero, 0f, new Vector3(0f, 0f, -1f), out _));
    }
}
