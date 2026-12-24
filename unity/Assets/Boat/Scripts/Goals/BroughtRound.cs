using System.Collections.Generic;

// One look at what lies in a far town's places (D67), as plain rules for the machine that decides: which of the things lying still there its people take, by the book and by whether each is still good, and when what they give for it lies ready. The caller sees where things lie and takes them away; nothing here knows a scene.
public struct ThingLying
{
    public int id;
    public Brought thing;
    public double gotAt;
    public bool still, burns, wet;
    public string by;
}

public sealed class BroughtRound
{
    public const double AnswersAfter = 2.5;

    readonly double[] answersAt = { double.NaN, double.NaN, double.NaN };

    public List<int> Takes(CityBook book, FarTown town, IEnumerable<ThingLying> lying, double now)
    {
        var taken = new List<int>();
        double day = GameDay.Of(now);
        foreach (var x in lying)
            if (x.still && CityWants.GoodEnough(x.thing, x.gotAt, now, x.burns, x.wet) && book.Lay(town, x.thing, day, x.by)) taken.Add(x.id);
        return taken;
    }

    public TownGift Gives(CityBook book, FarTown town, double now)
    {
        var due = book.Due(town);
        ref double at = ref answersAt[(int)town];
        if (due is TownGift.None or TownGift.SeaTook)
        {
            at = double.NaN;
            return TownGift.None;
        }
        if (double.IsNaN(at)) at = now + AnswersAfter;
        if (now < at) return TownGift.None;
        at = double.NaN;
        book.Gave(town, due);
        return due;
    }
}
