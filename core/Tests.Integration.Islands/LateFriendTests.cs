// Two worlds in one process: a friend with a world of their own comes an hour late into a host's. Whatever is told as a text is the host's whole and nothing of the friend's own; it stays when the host is gone; and the friend's own save brings back the friend's own and nothing of the host's.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class LateFriendTests
{
    static KnownShores Shores(params int[] froms)
    {
        var book = new KnownShores();
        foreach (int from in froms)
        {
            var told = book.Hears(new ShoreTold { from = from, to = from + 1, biome = "palms", sign = "smoke at dusk", toward = new Vector2(from, 5f) });
            book.Lays(told, from % 3, new Vector2(from, 1f), 20f);
        }
        return book;
    }

    static CityBook Towns(FarTown town, double day)
    {
        var book = new CityBook();
        book.Did(town, "deed" + day);
        book.Keeps("day" + day, "morning");
        return book;
    }

    static RisingDeeds Home(double at, int huts)
    {
        var deeds = new RisingDeeds();
        deeds.Land(at, huts);
        return deeds;
    }

    static WingKeeping Wings(int who)
    {
        var wings = new WingKeeping();
        wings.Take(0, who, 0f);
        return wings;
    }

    static HensOutSaid Hens(int brought)
    {
        var said = new HensOutSaid { evening = HensEvening.Out, day = 1, brought = brought, since = 100.0, until = 900.0 };
        for (int k = 0; k < HensOutSaid.Hens; k++) said.hens[k] = new HenSaid { does = HenDoes.Sits, from = new Vector2(k, brought), to = new Vector2(k, brought), who = -1 };
        return said;
    }

    static SpokenBook Book(string deed)
    {
        var book = new SpokenBook();
        book.Done(deed, 2);
        book.Talked("somebody-" + deed, 2);
        return book;
    }

    static IEnumerable<TestCaseData> Kept()
    {
        TestCaseData Of<T>(string what, T host, T friend, T fresh, Func<T, string> text, Func<T, string, T> hears) =>
            new TestCaseData((Func<string>)(() => text(host)), (Func<string>)(() => text(fresh)), (Func<string>)(() => text(friend)), (Func<string, string>)(told => text(friend = hears(friend, told)))).SetName("{m}: " + what);
        yield return Of("the shores somebody told of", Shores(3, 7, 8), Shores(1, 7), new KnownShores(), b => b.Text(), (b, t) => { b.Take(t); return b; });
        yield return Of("what was brought to the far towns", Towns(FarTown.Peak, 3), Towns(FarTown.Hollow, 5), new CityBook(), b => CityBookText.Of(b, true), (b, t) => { CityBookText.Into(b, t); return b; });
        yield return Of("the new home", Home(50.0, 3), Home(80.0, 5), new RisingDeeds(), d => d.Text, (_, t) => RisingDeeds.TryRead(t, out var read) ? read : null);
        yield return Of("the wings", Wings(1), Wings(4), new WingKeeping(), w => w.Text, (w, t) => { w.Hears(t); return w; });
        yield return Of("the hens of the first evening", Hens(1), Hens(2), new HensOutSaid(), h => h.Text, (_, t) => HensOutSaid.Read(t));
        yield return Of("the sea lion", new SeaLionSaid { does = SeaLionDoes.Sleeps, island = 9L, day = 1 }, new SeaLionSaid { does = SeaLionDoes.Eats, island = 4L, day = 2 }, default, s => s.Text, (_, t) => SeaLionSaid.Read(t, out var read) ? read : default);
        yield return Of("what the villages have said", Book("a"), Book("b"), new SpokenBook(), b => b.Text(), (b, t) => { b.Take(t); return b; });
    }

    [TestCaseSource(nameof(Kept))]
    public void AFriendAnHourLateHasTheHostsWholeAndTheirOwnBackAgain(Func<string> host, Func<string> fresh, Func<string> friend, Func<string, string> hears)
    {
        string own = friend();
        Assert.AreNotEqual(own, host());
        Assert.AreEqual(host(), hears(host()), "the host's and nothing of one's own");
        Assert.AreEqual(host(), hears(host()), "told again, nothing changes");
        Assert.AreEqual(own, hears(own), "one's own save, and nothing of the host's");
        Assert.AreEqual(fresh(), hears(fresh()), "a host who has done nothing yet");
    }
}
