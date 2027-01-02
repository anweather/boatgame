// The forms made ready by their names where Unity keeps no pipeline states (FormList, WarmOrder): a list written and read back, one that is old, broken, of another card, another game or another kind of drawing, the nearest place first, and never a form that would stop the game while one plays.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class WarmByNameTests
{
    const string Kind = "WindowsPlayer-Direct3D11", Head = "# " + Kind + ", x: y\n";

    static FormList Listed(string name, params (string form, double ms)[] forms)
    {
        var list = new FormList(name) { kind = Kind, card = "a card", game = "0.0.14 abc" };
        foreach (var (form, ms) in forms) list.forms.Add(new ListedForm(ShaderForm.Read(form), ms));
        return list;
    }

    static FormList Many(string name, int count, double ms, float x = float.NaN)
    {
        var list = Listed(name, Enumerable.Range(0, count).Select(i => ($"{name} {i} | LIT | A", ms)).ToArray());
        if (!float.IsNaN(x)) (list.placed, list.world, list.x) = (true, 1, x);
        return list;
    }

    static WarmOrder Order(Func<ShaderForm, bool> has, params FormList[] lists) => new(lists.ToList(), l => WarmOrder.Off(l, 1, 0f, 0f), has);

    static (double longest, int made, double spent) Played(WarmOrder order, bool dark, double slower = 1.0)
    {
        double longest = 0.0, spent = 0.0;
        int made = 0;
        for (int i = 0; i < 100000 && !order.Done(dark); i++)
        {
            var next = order.Next(dark, dark ? WarmOrder.DarkFrameMs : WarmPace.FrameMs, dark ? 64 : 4);
            double ms = next.Sum(f => f.ms) * slower;
            order.Took(next, ms);
            (longest, made, spent) = (Math.Max(longest, ms), made + next.Count, spent + ms);
        }
        Assert.That(order.Done(dark), Is.True);
        return (longest, made, spent);
    }

    [Test]
    public void AListIsWrittenAndReadBackTheSame()
    {
        var list = Listed("03-cave", ("Boat/Land | LIT | B A", 12.5), ("Boat/Sea | SEA | -", 0.0));
        (list.placed, list.world, list.x, list.z) = (true, 1, -3300f, 31300f);
        var back = FormList.Read("03-cave", list.Text(), Kind);
        Assert.That((back.card, back.game, back.placed, back.world, back.x, back.z), Is.EqualTo(("a card", "0.0.14 abc", true, 1, -3300f, 31300f)));
        Assert.That(back.forms.Select(f => (f.form.name, f.ms)), Is.EqualTo(new[] { ("Boat/Land | LIT | A B", 12.5), ("Boat/Sea | SEA | -", 0.0) }));
        Assert.That(back.Text(), Is.EqualTo(list.Text()));
        Assert.That(FormList.Read("03-cave", list.Text().Replace("\n", "\r\n"), Kind).forms.Count, Is.EqualTo(2), "a file whose lines Windows ended");
    }

    [Test]
    public void AListOfAnotherKindOfDrawingAsksForNothing()
    {
        var list = Many("a", 5, 1.0);
        list.kind = "OSXPlayer-Metal";
        Assert.That(FormList.Read("a", list.Text(), Kind).forms, Is.Empty);
        Assert.That(FormList.Read("a", "", Kind).forms, Is.Empty);
    }

    [Test]
    public void ABrokenListIsReadAsFarAsItIsWhole()
    {
        string text = Head + "Boat/Land | LIT | A | kept | 2.00\nBoat/Land | LI\n | | \n\0\u0001 garbage\nBoat/Sea | SEA | - | kept | much\nBoat/Sail | SAIL | - | kept | -3\nBoat/Sky | SKY | - | kept";
        var list = FormList.Read("a", text, Kind);
        Assert.That(list.forms.Select(f => (f.form.shader, f.ms)), Is.EqualTo(new[] { ("Boat/Land", 2.0), ("Boat/Sea", 0.0), ("Boat/Sail", 0.0), ("Boat/Sky", 0.0) }));
        Assert.That(FormList.Read("a", Head + "# stood here and there\n", Kind).placed, Is.False);
    }

    [Test]
    public void AnOldListsFormsThatTheGameHasNoMoreAreLeftOutAndTheRestMade()
    {
        var order = Order(f => f.shader != "Gone" && !f.on.Contains("GONE"), Listed("a", ("Gone | LIT | -", 40.0), ("Boat/Land | LIT | GONE", 1.0), ("Boat/Land | LIT | A", 1.0)));
        var (_, made, _) = Played(order, true);
        Assert.That((made, order.Made, order.Gone, order.Waits, order.WantsTheDark), Is.EqualTo((1, 1, 2, 0, false)), "and the dark is not kept for them");
    }

    [Test]
    public void AListOfAnotherGameAltogetherMakesNothingAndEnds()
    {
        var order = Order(_ => false, Many("a", 300, 2.0), Many("b", 300, 90.0));
        Assert.That(Played(order, true).made, Is.Zero);
        Assert.That(order.Gone, Is.EqualTo(600));
    }

    [Test]
    public void OnceOnePlaysNoFormIsMadeThatWouldStopTheGame()
    {
        var order = Order(_ => true, Listed("a", ("S | A | -", 4.0), ("S | B | -", 1700.0), ("S | C | -", 5.5), ("S | D | -", 0.2)));
        var (longest, made, _) = Played(order, false);
        Assert.That(longest, Is.LessThanOrEqualTo(WarmOrder.HoldsAtMost));
        Assert.That((made, order.DearLeft), Is.EqualTo((2, 2)));
    }

    [TestCase(3.0)]
    [TestCase(20.0)]
    [TestCase(0.2)]
    public void AnotherCardIsKnownByHowItGoesInTheDark(double slower)
    {
        var order = Order(_ => true, Many("near", 40, 1.0), Many("far", 200, 2.0));
        for (int i = 0; i < 40;)
        {
            var next = order.Next(true, WarmOrder.DarkFrameMs, 8);
            order.Took(next, next.Sum(f => f.ms) * slower);
            i += next.Count;
        }
        Assert.That(order.Factor, Is.EqualTo(slower).Within(1e-9));
        Assert.That(order.DearLeft, Is.EqualTo(2.0 * slower > WarmOrder.HoldsAtMost ? 200 : 0), "what takes 2 ms there takes this card so much");
        Assert.That(Played(order, false, slower).longest, Is.LessThanOrEqualTo(WarmOrder.HoldsAtMost));
    }

    [Test]
    public void AFrameThatWasLongForAnotherReasonMakesNoFormDear()
    {
        var order = Order(_ => true, Many("near", 40, 1.0), Many("far", 200, 2.0));
        for (int i = 0; i < 40;)
        {
            var next = order.Next(true, WarmOrder.DarkFrameMs, 8);
            order.Took(next, next.Sum(f => f.ms));
            i += next.Count;
        }
        var beside = order.Next(false, WarmPace.FrameMs, 4);
        order.Took(beside, 1100.0, false);
        Assert.That((order.Factor, order.DearLeft), Is.EqualTo((1.0, 0)), "only what was timed by itself behind the dark says how fast this card is");
    }

    [Test]
    public void AFormIsMadeBothWithAndWithoutTheWordThatComesLater()
    {
        var lists = new List<FormList> { Listed("valley", ("Cliff | LIT | A", 2.0), ("Cliff | LIT | A DARK", 2.0), ("Cliff | LIT | B", 1.0), ("Sea | LIT | -", 1.0)) };
        var order = new WarmOrder(lists, _ => 0.0, f => f.shader == "Cliff" || f.on.Count == 0, "DARK");
        var made = new List<string>();
        while (!order.Done(true)) made.AddRange(order.Next(true, 60.0, 64).Select(f => f.form.name));
        Assert.That(made, Is.EqualTo(new[] { "Cliff | LIT | A", "Cliff | LIT | A DARK", "Cliff | LIT | B", "Sea | LIT | -", "Cliff | LIT | B DARK" }));
        Assert.That((order.All, order.Gone), Is.EqualTo((5, 0)), "a shader without the word is asked for nothing");
    }

    [Test]
    public void TheNearestPlaceComesFirstAndAFormTwoPlacesAskForIsMadeOnce()
    {
        var shared = ("Boat/Land | LIT | A", 1.0);
        var far = Listed("01-home", shared, ("Home | LIT | -", 1.0));
        var near = Listed("02-castle", shared, ("Castle | LIT | -", 1.0));
        (far.placed, far.world, far.x, near.placed, near.world, near.x) = (true, 1, 9000f, true, 1, 50f);
        var order = Order(_ => true, far, near);
        var made = new List<string>();
        while (!order.Done(true)) made.AddRange(order.Next(true, 0.5, 1).Select(f => f.form.shader));
        Assert.That(made, Is.EqualTo(new[] { "Boat/Land", "Castle", "Home" }));
        Assert.That(order.All, Is.EqualTo(3));
    }

    [Test]
    public void WhoHasGoneElsewhereHasThatPlacesFormsNext()
    {
        var order = Order(_ => true, Many("a", 10, 1.0, 0f), Many("b", 10, 1.0, 5000f));
        order.Next(false, 3.0, 2);
        order.Stand(l => WarmOrder.Off(l, 1, 5000f, 0f));
        var next = order.Next(false, 3.0, 3);
        Assert.That(next.Select(f => f.form.shader), Is.EqualTo(new[] { "b 0", "b 1", "b 2" }));
        Assert.That(order.Waits, Is.EqualTo(15), "and nothing made is made again");
    }

    [Test]
    public void APlaceOfAnotherWorldIsNoNearerThanItsTurnInTheTour()
    {
        var a = Many("a", 1, 1.0, 9000f);
        var b = Many("b", 1, 1.0, 1f);
        b.world = 7;
        Assert.That(Order(_ => true, b, a).Next(true, 0.5, 1)[0].form.shader, Is.EqualTo("a 0"));
        Assert.That(WarmOrder.Off(b, 1, 0f, 0f), Is.EqualTo(double.MaxValue));
    }

    [Test]
    public void TheDarkIsKeptForTheNearestPlaceAndTheDearOnesAndNotForTheRest()
    {
        var order = Order(_ => true, Many("near", 30, 1.0, 0f), Many("far", 500, 1.0, 9000f), Many("dear", 6, 30.0, 9500f));
        int before = 0;
        while (order.WantsTheDark)
        {
            var next = order.Next(true, 10.0, 64);
            Assert.That(next, Is.Not.Empty);
            before += next.Count;
        }
        Assert.That(before, Is.LessThan(36 + 10));
        Assert.That((order.DearLeft, order.Waits), Is.EqualTo((0, 536 - before)));
        Assert.That(Played(order, false).longest, Is.LessThanOrEqualTo(WarmPace.FrameMs));
    }

    [Test]
    public void WhatTheDriverTookIsKeptWithTheFormEachStageBelongsTo()
    {
        HeardForm Heard(string form, string stage, string ms) => new(ShaderForm.Read(form), stage, ms);
        var all = ListedForm.Of(new List<HeardForm> { Heard("Land | LIT | A", "vertex", "2"), Heard("Land | LIT | A B", "fragment", "30"), Heard("Land | SHADOW | C", "vertex", "1"), Heard("Land | LIT | A B", "vertex", "3") }, h => double.Parse(h.took));
        Assert.That(all.Select(f => (f.form.name, f.ms)), Is.EqualTo(new[] { ("Land | LIT | A B", 35.0), ("Land | SHADOW | C", 1.0) }));
    }

    [Test]
    public void AThousandFormsAreReadyWithinAMinuteOfPlay()
    {
        var order = Order(_ => true, Many("a", 1000, 2.0));
        var pace = new WarmPace();
        int frames = 0;
        for (; !order.Done(false) && frames < 100000; frames++)
        {
            int most = pace.Next(WarmPace.FrameMs, 4);
            if (most == 0) continue;
            var next = order.Next(false, WarmPace.FrameMs, most);
            pace.Took(next.Sum(f => f.ms), next.Count, WarmPace.FrameMs);
            order.Took(next, next.Sum(f => f.ms));
        }
        Assert.That(frames / 60.0, Is.LessThan(60.0), "at sixty frames a second");
    }

    [Test]
    public void AMachineThatHasKeptNoneIsNewAndOneThatHasIsNot()
    {
        foreach (var (slower, isNew) in new[] { (1.0, false), (3.0, false), (20.0, true) })
        {
            var order = Order(_ => true, Many("near", 40, 1.0));
            Played(order, true, slower);
            Assert.That(order.New, Is.EqualTo(isNew), slower + " times");
        }
    }
}
