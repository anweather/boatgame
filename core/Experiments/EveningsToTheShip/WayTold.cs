// What one crew's way to the ship came to, kept as plain facts: what it had and had done at the end of every evening (Cut), what was new in each and when, what still held the ship up for how many minutes and until when, and the first voyage to the city.
using System;
using System.Collections.Generic;
using System.Linq;

public static class WayTemper
{
    public static int SetsOutWith(Temper t) => t.name == "careful" ? 300 : t.name == "greedy" ? 120 : 200;
}

public sealed class Cut
{
    public double played, world, km;
    public int coins, standing, earned, jobs, landed, places, sighted, nights, storms, harms, gales, waits, turned, works, villageCoins, pieces, timber, resin, cloth;
    public string at;
    public SortedDictionary<string, int> spent = new();
    public SortedDictionary<string, double> time = new();
}

public sealed class WayTold
{
    public int seed, players, cityKm, coinsFromAsks, coinsForTheirOwn;
    public string crew, theme;
    public double orderedAt = double.NaN, cityAt = double.NaN, citySeen = double.NaN, wayKnown = double.NaN, coinsWaited, dared;
    public double voyageMinutes, voyageWorldHours, voyageKm;
    public int voyageNights, voyageStorms, voyageTurned, voyageLandings;
    public List<Cut> cuts = new();
    public List<(double played, string kind, string what)> seen = new();
    public List<(double played, string name)> things = new();
    public List<(double played, string part, string ground)> parts = new();
    public List<double> towns = new();
    public double newWaterKm;
    public int townsSeen, sailedOn;
    public List<(double played, string kind, int pay)> paid = new();
    public SortedDictionary<string, double> missing = new(StringComparer.Ordinal), until = new(StringComparer.Ordinal);

    public void Missing(string what, double played, double minutes)
    {
        missing[what] = (missing.TryGetValue(what, out var m) ? m : 0.0) + minutes;
        until[what] = played;
    }

    public void Close(Evening e, Cut last)
    {
        orderedAt = e.orderedAt;
        if (cuts.Count == 0 || last.played > cuts[^1].played + 1.0) cuts.Add(last);
        seen.AddRange(e.seen);
        paid.AddRange(e.paid);
    }

    public bool Ordered => !double.IsNaN(orderedAt);

    public double End => cuts[^1].played;

    public string LastHeld => until.Where(u => u.Key != "the way to the city").OrderByDescending(u => u.Value).Select(u => u.Key).FirstOrDefault() ?? "nothing";

    public double Began(int evening) => evening * Evening.Length;

    public double Ends(int evening) => cuts[evening].played;

    public IEnumerable<(double played, string kind, string what)> NewIn(int evening) => seen.Where(s => s.played >= Began(evening) && s.played < Ends(evening) + (evening == cuts.Count - 1 ? 1.0 : 0.0));

    public double LongestWithoutNew(int evening)
    {
        double last = Began(evening), most = 0.0;
        foreach (var s in NewIn(evening))
        {
            most = Math.Max(most, s.played - last);
            last = s.played;
        }
        return Math.Max(most, Ends(evening) - last) / 60.0;
    }

    public double LongestOnTheWay()
    {
        double last = 0.0, most = 0.0;
        foreach (var s in seen.OrderBy(x => x.played))
        {
            most = Math.Max(most, s.played - last);
            last = s.played;
        }
        return Math.Max(most, End - last) / 3600.0;
    }

    public double FirstOfHer() => seen.Where(s => s.kind == "ship" && s.what != "the first timber for the ship" && s.what != "the ship's sails woven at home").Select(s => s.played / 3600.0).DefaultIfEmpty(double.NaN).First();

    public int TownsBy(int evening) => towns.Count(t => t <= Began(evening));

    public bool Whole(int evening) => Ends(evening) - Began(evening) >= Evening.Length - 1.0;

    public bool WorthPlaying(int evening) => NewIn(evening).Select(s => s.kind).Distinct().Count() >= 2 && LongestWithoutNew(evening) < 90.0;
}
