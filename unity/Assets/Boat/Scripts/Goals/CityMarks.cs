using System;

// What has changed in each of the three far towns by what a crew brought (D67), as plain sizes for whoever draws it: the fish on the peak's rack and the fire of their oil on its edge, the blue cloth the salt set, the bench of one trunk; the lamp at the hollow's water gate, the landing stage and the boat that grow out of timber, the palm that grows by the lamps and the flax in the box; the lamp that burns under the sea. All of it comes from the book and the day, so one who joins later sees the same.
public struct CityMarks
{
    public int fish, stagePlanks, palms, flax, flames, tears;
    public bool oilFire, blueCloth, bench, gateLamp, boat, colour;
    public float palmHigh, flaxHigh;

    public const double SproutsAfter = 2.0, FlaxStandsIn = 8.0;
    public const float PalmMost = 3.6f, PalmDays = 45f, FlaxMost = 0.85f;
    public const int PlanksALog = 7, BoatFrom = 6;

    public static float PalmHigh(double days) => days <= SproutsAfter ? 0f : PalmMost * (1f - (float)Math.Exp(-(days - SproutsAfter) / PalmDays));

    public static float FlaxHigh(double days)
    {
        float t = (float)Math.Min(1.0, Math.Max(0.0, days / FlaxStandsIn));
        return FlaxMost * t * t * (3f - 2f * t);
    }

    public const int GalesCounted = 3;
    const string Gale = "gale";

    static int Gales(CityBook book)
    {
        int many = 0;
        foreach (string deed in book.Of(FarTown.Peak).deeds)
            if (deed.StartsWith(Gale, StringComparison.Ordinal)) many++;
        return Math.Min(many, GalesCounted);
    }

    public static bool Torn(CityBook book, double day) => book.Enough(FarTown.Peak, Brought.Salt) && Gales(book) < GalesCounted && book.Did(FarTown.Peak, Gale + ((int)Math.Floor(day)).ToString(System.Globalization.CultureInfo.InvariantCulture));

    public static CityMarks Of(CityBook book, FarTown town, double day)
    {
        var m = new CityMarks();
        if (town == FarTown.Peak)
        {
            m.fish = book.OnRack(town, Brought.Fish, day);
            m.oilFire = book.Enough(town, Brought.Fish);
            m.blueCloth = book.Enough(town, Brought.Salt);
            m.tears = m.blueCloth ? Gales(book) : 0;
            m.bench = book.Enough(town, Brought.Timber);
        }
        if (town == FarTown.Hollow)
        {
            int logs = book.Count(town, Brought.Timber);
            m.gateLamp = logs > 0;
            m.stagePlanks = Math.Max(0, Math.Min(logs, BoatFrom - 1) - 1) * PlanksALog;
            m.boat = logs >= BoatFrom;
            m.colour = book.Enough(town, Brought.Cloth);
            if (book.LaidAt(town, Brought.Nut) is { } nut)
            {
                m.palms = nut.count;
                m.palmHigh = PalmHigh(day - nut.first);
            }
            if (book.LaidAt(town, Brought.Flax) is { } flax)
            {
                m.flax = flax.count;
                m.flaxHigh = FlaxHigh(day - flax.first);
            }
        }
        if (town == FarTown.Deep) m.flames = book.Count(town, Brought.Flame);
        return m;
    }
}
