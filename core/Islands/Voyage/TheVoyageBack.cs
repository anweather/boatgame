// The whole voyage of a crew that goes back to the three far cities (docs/design/studies/why-one-goes-back/): what it carries there, what stands there the next time and what somebody says, all by the game's own rules (CityBook, BroughtRound, CityVisits); only the minutes a deed takes are guessed here, and which ways pass a city is TheVoyageAside's; OnPurpose also sets out twice from home with nothing else to do there, for the cave with a nut and for the mountain with the salt. It buys no hour with the kite or the lamp: nobody has measured one.
using System;
using System.Linq;
using UnityEngine;

public sealed partial class TheVoyage
{
    const double LaysDown = 25.0, OneLine = 30.0, FishesTwo = 240.0, CarriesALog = 180.0, LooksRound = 90.0, PeakAgain = 300.0, DeepAgain = 480.0;

    public readonly CityBook brought = new();
    readonly BroughtRound handed = new();

    bool GoesBack => aside is CitiesAside.AndBack or CitiesAside.OnPurpose;

    bool ByTheWay => aside == CitiesAside.OnTheWay || GoesBack;

    double DayNow => GameDay.Of(now);

    void Comes(FarTown town, string what, params (Brought thing, int many, double takes, string doing)[] carried)
    {
        if (!GoesBack) return;
        var was = CityMarks.Of(brought, town, Math.Max(0.0, brought.Of(town).last));
        brought.There(town, DayNow);
        var stands = CityMarks.Of(brought, town, DayNow);
        if (stands.palmHigh > was.palmHigh + 0.2f) book.Met(played, $"the palm stands {stands.palmHigh:0.0} m high");
        Speaks(town);
        foreach (var (thing, many, takes, doing) in carried)
        {
            if (brought.Count(town, thing) > 0 && thing != Brought.Fish || !brought.RoomFor(town, thing, DayNow)) continue;
            Hands(takes, doing);
            for (int k = 0; k < many; k++)
            {
                Hands(LaysDown, doing);
                handed.Takes(brought, town, new[] { new ThingLying { id = k, thing = thing, gotAt = now, still = true, burns = true, by = Ann } }, now);
            }
            book.Met(played, $"{thing} laid down in {what}");
            Pass(BroughtRound.AnswersAfter, "waiting for an answer");
            handed.Gives(brought, town, now);
            Pass(BroughtRound.AnswersAfter * 2.0, "waiting for an answer");
            if (handed.Gives(brought, town, now) is var gift && gift != TownGift.None) book.Met(played, $"{gift} given in {what}");
        }
        Speaks(town);
        if (brought.Of(town).visits > 1) Hands(LooksRound, $"looking at what stands in {what}");
    }

    void Speaks(FarTown town)
    {
        while (CityVisits.Says(brought, town, DayNow) is { } line)
        {
            Hands(OneLine, "listening to somebody who knows one");
            book.Met(played, $"somebody in the {town} says: {line.words}");
        }
    }

    void SetsOutAgain()
    {
        if (aside != CitiesAside.OnPurpose || NearestTo(at) != homeIsle) return;
        if (hollowCalls > 0 && brought.Count(FarTown.Hollow, Brought.Nut) == 0) Hollow();
        else if (peakCalls > 0 && brought.Of(FarTown.Peak).visits < 2 && brought.Of(FarTown.Hollow).given.ContainsKey(TownGift.SaltCake)) Peak();
        else return;
        Lies(homeIsle, "home");
    }

    void PeakOnceMore()
    {
        book.Met(played, "a small fire high up that is one's own doing");
        Hands(PeakAgain, "going up in the basket");
        Hands(180.0, "going down in the basket");
    }

    public string WentBack() => string.Join(", ", Enumerable.Range(0, CityBook.Towns).Select(k => brought.Of((FarTown)k)).Select(t => $"{t.visits} visits, {t.laid.Sum(l => l.Value.count)} things, {t.said.Count} lines"));
}
