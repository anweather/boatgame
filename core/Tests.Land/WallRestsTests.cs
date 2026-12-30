// The crew's wall as plain sums (-our-shelf; WallRests, ShelfBook, HomeFinds): every kind of thing a hand holds finds a place on it by its shape, where one looks and turned as one stands; nothing lies in anything else; forty and no more; put back by somebody else it lies otherwise and still on the wall; and the book of it reads back as it was written.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WallRestsTests
{
    const float Reach = 3.4f;
    static readonly Vector3 eye = new(0.4f, 1.62f, 2f);

    static readonly LooseKind[] carried = Enum.GetValues(typeof(LooseKind)).Cast<LooseKind>().Where(WallRests.Takes).ToArray();

    static ShelfRest? Put(LooseKind kind, Vector3 on, IReadOnlyList<ShelfRest> there, float yaw = 170f, Vector3? from = null)
    {
        var at = from ?? eye;
        return WallRests.Goes(kind, at, (on - at).normalized, yaw, Reach, there);
    }

    static float Yaw(Quaternion q) => q * Vector3.forward is var f ? Mathf.Repeat(Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg, 360f) : 0f;

    static float Apart(Quaternion a, Quaternion b) => Mathf.Max(Vector3.Angle(a * Vector3.forward, b * Vector3.forward), Vector3.Angle(a * Vector3.up, b * Vector3.up));

    static readonly ShelfRest[] bare = Array.Empty<ShelfRest>();

    [TestCaseSource(nameof(carried))]
    public void WhateverAHandHoldsFindsAPlaceOnABareWall(LooseKind kind)
    {
        var rest = Put(kind, new Vector3(0.3f, 1f, 0.18f), bare);
        Assert.IsTrue(rest.HasValue, kind.ToString());
        var r = rest.Value;
        Assert.LessOrEqual(Mathf.Abs(r.at.x), WallRests.Half + 1.2f);
        Assert.GreaterOrEqual(r.at.y, 0.02f, "not in the ground");
        Assert.Less(r.at.y, WallRests.RidgeUp);
        if (WallRests.BoardOf(r) is >= 0 and var board) Assert.AreEqual(WallRests.Boards[board], r.at.y - WallRests.SizeOf(kind).y * 0.5f, 1e-3f, "on its board");
    }

    [Test]
    public void OnlyWhatTwoHandsHoldIsNotTaken()
    {
        CollectionAssert.AreEquivalent(new[] { LooseKind.Log, LooseKind.Mast, LooseKind.Timber, LooseKind.GuestsBundle }, Enum.GetValues(typeof(LooseKind)).Cast<LooseKind>().Except(carried));
    }

    [Test]
    public void ItLiesWhereOneLooksAndTurnedAsOneStands()
    {
        foreach (var on in new[] { new Vector3(-1.4f, WallRests.Boards[0] + 0.05f, 0.18f), new Vector3(0.1f, WallRests.Boards[1] + 0.05f, 0.18f), new Vector3(1.5f, WallRests.Boards[2] + 0.05f, 0.18f) })
        {
            var one = Put(LooseKind.ShoreStone, on, bare, 140f, new Vector3(on.x * 0.7f, 1.62f, 1.9f)).Value;
            var other = Put(LooseKind.ShoreStone, on, bare, 215f, new Vector3(on.x * 0.7f, 1.62f, 1.9f)).Value;
            Assert.AreEqual(on.x, one.at.x, 0.02f);
            Assert.AreEqual(on.y - 0.05f, one.at.y - HomeFinds.StoneHigh * 0.5f, 1e-3f);
            Assert.AreEqual(140f, Yaw(one.turn), 0.1f);
            Assert.AreEqual(215f, Yaw(other.turn), 0.1f);
        }
    }

    [Test]
    public void AThingBesideAnotherMovesAsideAndNoFartherThanItMust()
    {
        var on = new Vector3(0f, WallRests.Boards[1] + 0.05f, 0.18f);
        var there = new List<ShelfRest> { Put(LooseKind.SaltCake, on, bare, 180f).Value };
        var next = Put(LooseKind.ShoreStone, on, there, 180f).Value;
        float apart = Mathf.Abs(next.at.x - there[0].at.x), touch = (WallRests.WideOf(next) + WallRests.WideOf(there[0])) * 0.5f;
        Assert.GreaterOrEqual(apart, touch);
        Assert.Less(apart, touch + 0.08f);
    }

    static List<ShelfRest> Filled(int seed, int many, out int refused)
    {
        var all = new List<ShelfRest>();
        var small = carried.Where(k => WallRests.WayOf(k) is ShelfWay.Lies or ShelfWay.Stands or ShelfWay.Hangs).ToArray();
        refused = 0;
        for (int k = 0; k < many * 30 && all.Count < many; k++)
        {
            float U(int salt) => Seeded.Unit(seed, k, salt);
            var kind = k % 5 == 4 ? carried[(int)(U(1) * carried.Length) % carried.Length] : small[(int)(U(1) * small.Length) % small.Length];
            var on = new Vector3(Mathf.Lerp(-2f, 2f, U(2)), Mathf.Lerp(0.5f, 1.95f, U(3)), 0.18f);
            if (Put(kind, on, all, 120f + 120f * U(4), new Vector3(on.x * 0.8f, 1.62f, 1.8f)) is { } r) all.Add(r);
            else refused++;
        }
        return all;
    }

    static void NothingInAnything(IReadOnlyList<ShelfRest> all)
    {
        for (int i = 0; i < all.Count; i++)
            for (int j = 0; j < i; j++)
            {
                if (WallRests.BoardOf(all[i]) != WallRests.BoardOf(all[j]) || WallRests.BoardOf(all[i]) < 0) continue;
                Assert.GreaterOrEqual(Mathf.Abs(all[i].at.x - all[j].at.x) + 1e-3f, (WallRests.WideOf(all[i]) + WallRests.WideOf(all[j])) * 0.5f, $"{all[i].kind} in {all[j].kind}");
            }
    }

    [Test]
    public void FortyThingsHaveRoomAndTheFortyFirstHasNone([NUnit.Framework.Range(1, 12)] int seed)
    {
        var all = Filled(seed, WallRests.Most, out int refused);
        TestContext.Out?.WriteLine($"{all.Count} on the wall, {refused} times a hand had to look elsewhere");
        Assert.AreEqual(WallRests.Most, all.Count);
        NothingInAnything(all);
        foreach (var kind in carried) Assert.IsNull(Put(kind, new Vector3(0f, 1f, 0.18f), all), kind.ToString());
        all.RemoveAt(7);
        Assert.IsTrue(carried.Any(k => Put(k, new Vector3(0f, 1.9f, 0.1f), all).HasValue), "one taken down makes room");
    }

    [Test]
    public void PutBackBySomebodyElseItLiesOtherwiseAndStillOnTheWall([NUnit.Framework.Range(1, 8)] int seed)
    {
        var all = Filled(seed, 24, out _);
        int moved = 0;
        for (int k = 0; k < all.Count; k++)
        {
            var others = all.Where((_, i) => i != k).ToList();
            var was = all[k];
            var now = WallRests.PutBack(was, others, Seeded.Unit(seed, k, 51), Seeded.Unit(seed, k, 52));
            if ((now.at - was.at).magnitude > 0.01f || Apart(now.turn, was.turn) > 4f) moved++;
            else Assert.IsTrue(WallRests.WayOf(was.kind) is ShelfWay.Burns or ShelfWay.Leans or ShelfWay.Under || others.Count > 20, $"{was.kind} is as it was");
            Assert.Less((now.at - was.at).magnitude, 0.45f, "where it was, nearly");
            Assert.AreEqual(WallRests.BoardOf(was), WallRests.BoardOf(now));
            all[k] = now;
        }
        NothingInAnything(all);
        Assert.Greater(moved, 12);
    }

    [Test]
    public void AHandThatLooksPastTheWallOrStandsBehindItPutsNothingThere()
    {
        Assert.IsNull(Put(LooseKind.Coconut, new Vector3(3.4f, 1f, 0.18f), bare));
        Assert.IsNull(Put(LooseKind.Coconut, new Vector3(0f, 2.8f, 0.18f), bare));
        Assert.IsNull(WallRests.Goes(LooseKind.Coconut, new Vector3(0f, 1.6f, -1.5f), Vector3.forward, 0f, Reach, bare), "from behind");
        Assert.IsNull(WallRests.Goes(LooseKind.Coconut, new Vector3(0f, 1.6f, 6f), Vector3.back, 180f, Reach, bare), "from afar");
    }

    [Test]
    public void TheBookReadsBackAsItWasWritten()
    {
        Assert.AreEqual("", new ShelfBook().Text);
        Assert.AreEqual("", ShelfBook.Read("").Text);
        var book = new ShelfBook();
        var from = book.Took(new Vector2(4120.5f, -88f), "mangrove", 3, "a player|of;two");
        Assert.AreEqual(1, from.number);
        book.Begins(3, 512.5f);
        book.Begins(5, 1f);
        book.rows.Add(new ShelfRow { thing = 131, kind = LooseKind.ShellString, from = TakenUpAt.Read(from.Text) });
        book.rows.Add(new ShelfRow { thing = 7, kind = LooseKind.Torch });
        book.errands.Add(new ShelfErrand { thing = 131, who = 14, day = 3, leaves = 500.25f, lies = new Vector2(3f, -4f), to = new Vector2(1f, 2f), goesAt = new Vector3(1f, 2f, 3f), goesTurn = Quaternion.Euler(0f, 90f, 0f) });
        book.errands.Add(new ShelfErrand { thing = 7, who = 3, day = 3, job = ShelfJob.SavesIt, leaves = 560f, goesTurn = Quaternion.identity });
        book.down = true;
        book.brought = 2;
        book.held.Add(new ShelfHeld { thing = 131, who = 6, from = 9000.5, to = 9010.5, worn = true, at = new Vector3(5f, 1.5f, -6f), turn = Quaternion.Euler(10f, 20f, 30f), goesAt = new Vector3(5.1f, 1.5f, -6f), goesTurn = Quaternion.identity });
        book.held.Add(new ShelfHeld { thing = 7, who = 2, from = 9002, to = 9012, turn = Quaternion.identity, goesTurn = Quaternion.identity });
        (book.asked, book.askedBy, book.askedDay) = (1, 14, 3);
        var read = ShelfBook.Read(book.Text);
        Assert.AreEqual(book.Text, read.Text);
        Assert.AreEqual(3, read.sinceDay);
        Assert.AreEqual("mangrove", read.Of(1).Value.from.land);
        Assert.AreEqual("a_player_of_two", read.Of(1).Value.from.who);
        Assert.IsFalse(read.rows[1].from.Known);
        Assert.IsTrue(read.held[0].At(9001) && !read.held[0].At(9011));
        Assert.AreEqual((2, true, ShelfJob.SavesIt), (read.held.Count, read.down, read.errands[1].job));
        Assert.AreEqual(7, read.HeldBy(2, 9003).Value.thing);
        Assert.AreEqual(book.Stamp, read.Stamp);
        var saved = ShelfBook.Read(book.Saved);
        Assert.AreEqual(0, saved.rows.Count, "a save has each thing's own line for that");
        Assert.AreEqual((book.next, book.sinceDay, book.asked, 2), (saved.next, saved.sinceDay, saved.asked, saved.brought));
        Assert.AreEqual(3, ShelfBook.Read("1 5 3 512.5 1 1 14 3 -1 -1").sinceDay, "a save from before the storm took walls");
        foreach (string bad in new[] { "x", "2 1 0 0 0 0 0 0 0 0", "1 2 3", book.Text + "|5", book.Text.Replace("131", "NaN") }) Assert.IsNull(ShelfBook.Read(bad), bad);
    }

    [Test]
    public void TheWallIsLookedAtOnlyOnceSomethingHangsThere()
    {
        var book = new ShelfBook();
        Assert.IsNull(book.LookedAtFrom(4));
        book.Begins(3, 512f);
        Assert.IsNull(book.LookedAtFrom(2));
        Assert.AreEqual(512f, book.LookedAtFrom(3));
        Assert.AreEqual(0f, book.LookedAtFrom(4));
    }

    [Test]
    public void EachIslandHasOneStoneAndItsLookIsKept()
    {
        var sorts = new HashSet<int>();
        for (int k = 0; k < 60; k++)
        {
            int stone = HomeFinds.StoneOf(3, new Vector2(k * 900f, k * -350f));
            sorts.Add(stone);
            Assert.AreEqual(stone, HomeFinds.StoneBy(HomeFinds.MarkOf(stone)));
        }
        Assert.AreEqual(HomeFinds.Stones, sorts.Count);
        var at = HomeFinds.StoneAt(3, Vector2.zero, p => p.x * 0.1f);
        Assert.IsTrue(at is { } s && s.x * 0.1f > HomeFinds.StoneFromTheSea);
        Assert.IsNull(HomeFinds.StoneAt(3, Vector2.zero, _ => -1f));
    }

    [Test]
    public void AHandTakesItWhereItRestsAndLetsGoWhereItGoes()
    {
        var h = new ShelfHeld { thing = 1, who = 1, from = 100, to = 112, at = new Vector3(0f, 1.8f, 0f), turn = Quaternion.identity, goesAt = new Vector3(0.1f, 1.8f, 0f), goesTurn = Quaternion.Euler(0f, 30f, 0f) };
        Vector3 palm = new(0f, 1.2f, 0.7f), was = h.at;
        for (double t = 100; t < 112; t += 0.02)
        {
            var (to, much) = ShelfReach.Hand(h, t);
            var hand = Vector3.Lerp(palm, to, much);
            var (at, _) = ShelfReach.Thing(h, t, hand, palm, 0f);
            Assert.Less((at - was).magnitude, 0.09f, $"it jumps at {t:0.00}");
            if (!ShelfReach.Free(h, t)) Assert.Less((at - hand).magnitude, 0.12f, $"it is in the hand at {t:0.00}");
            was = at;
        }
        Assert.AreEqual(1f, ShelfReach.Hand(h, 100 + ShelfReach.Takes).much, 1e-3f);
        Assert.AreEqual(0f, ShelfReach.Hand(h, 106).much, 1e-3f);
        Assert.Less((was - h.goesAt).magnitude, 1e-3f);
    }
}
