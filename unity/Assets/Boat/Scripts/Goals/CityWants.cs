using System.Collections.Generic;

// What each of the three far towns wants of a crew (D67; GLOSSARY: brought by hand), as rows: the thing, how many it takes before anything changes, how many there is room for, from which visit its people show the empty place for it, and what they lay in the crew's hand once it is enough. Nothing is refused for being early: an ask is only a place that stands empty and a pair of open hands beside it.
public enum FarTown { Peak, Hollow, Deep }

public enum Brought { Fish, Salt, Timber, Nut, Flax, Cloth, Flame }

public enum TownGift { None, Kite, LidLamp, SaltCake, SeaTook }

public sealed class CityWant
{
    public FarTown town;
    public Brought thing;
    public int enough = 1, most = 1, shownFrom = 1;
    public double eatenDays;
    public TownGift gives;
}

public static class CityWants
{
    public const int NeverShown = int.MaxValue;

    public static readonly CityWant[] All =
    {
        new() { town = FarTown.Peak, thing = Brought.Fish, enough = 2, most = 8, eatenDays = 1.5, gives = TownGift.Kite },
        new() { town = FarTown.Peak, thing = Brought.Salt, most = 3, shownFrom = 2 },
        new() { town = FarTown.Peak, thing = Brought.Timber, shownFrom = 4 },
        new() { town = FarTown.Hollow, thing = Brought.Timber, most = 6, gives = TownGift.LidLamp },
        new() { town = FarTown.Hollow, thing = Brought.Nut, most = 3, shownFrom = 2, gives = TownGift.SaltCake },
        new() { town = FarTown.Hollow, thing = Brought.Flax, most = 2, shownFrom = NeverShown },
        new() { town = FarTown.Hollow, thing = Brought.Cloth, shownFrom = 4 },
        new() { town = FarTown.Deep, thing = Brought.Flame, most = 2, gives = TownGift.SeaTook },
    };

    public static CityWant Of(FarTown town, Brought thing)
    {
        foreach (var w in All)
            if (w.town == town && w.thing == thing) return w;
        return null;
    }

    public static IEnumerable<CityWant> Of(FarTown town)
    {
        foreach (var w in All)
            if (w.town == town) yield return w;
    }

    public static bool GoodEnough(Brought thing, double gotAt, double now, bool burns, bool wet) => thing switch
    {
        Brought.Fish => !Goods.Spoiled("fish", gotAt, now),
        Brought.Flame => burns,
        Brought.Salt => !wet,
        _ => true,
    };
}
