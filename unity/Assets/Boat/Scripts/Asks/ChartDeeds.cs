using System.Collections.Generic;
using UnityEngine;

// The crew's chart told as deeds (#228, D25): looked at after each feed, it says what is new since the last look: an island on the chart for the first time is Sighted, once ever; each of its sixteen sides newly known from aloft or better is Charted, in hundredths of its shore, all sixteen making exactly a hundred whatever their order; and a landing, which the game says as it tells the chart, is Reached. Every deed is at the island's place, by the number home's asks know it by (HomePlaces). It keeps nothing of its own to save: what the chart already holds as this is made is where the first look starts. The chart held up at a board is given there once a holding.
public sealed class ChartDeeds
{
    public const string ChartGood = "chart";
    public const int WholeShore = 100;

    readonly Chart chart;
    readonly Dictionary<long, int> named, places = new();
    readonly Dictionary<long, int> told = new();
    readonly List<Deed> news = new();
    readonly List<long> landings = new();
    bool shown;

    public ChartDeeds(Chart chart)
    {
        this.chart = chart;
        named = HomePlaces.Named(chart.worldSeed);
        foreach (var island in chart.islands.Values) told[island.key] = SidesDrawn(island);
    }

    static int SidesDrawn(ChartedIsland island)
    {
        int drawn = 0;
        foreach (var side in island.sides)
            if (side >= Charted.Aloft) drawn++;
        return drawn;
    }

    static int Hundredths(int sides) => sides * WholeShore / ChartedIsland.Sides;

    public static int ShoreDrawn(ChartedIsland island) => Hundredths(SidesDrawn(island));

    public int PlaceOf(long island)
    {
        if (!places.TryGetValue(island, out int place)) places[island] = place = HomePlaces.PlaceOf(chart.worldSeed, island, named);
        return place;
    }

    public void Landed(Vector2 where)
    {
        ChartedIsland on = null;
        float nearest = chart.settings.landedWithin;
        foreach (var island in chart.islands.Values)
        {
            float off = World.Distance(island.Centre, where) - island.width * 0.5f;
            if (off > nearest) continue;
            nearest = off;
            on = island;
        }
        if (on != null) landings.Add(on.key);
    }

    public IReadOnlyList<Deed> Look(double now)
    {
        news.Clear();
        foreach (var island in chart.islands.Values)
        {
            bool known = told.TryGetValue(island.key, out int before);
            if (before == ChartedIsland.Sides) continue;
            int drawn = SidesDrawn(island);
            if (known && drawn == before) continue;
            told[island.key] = drawn;
            if (!known) news.Add(new Deed(DeedKind.Sighted, "", PlaceOf(island.key), 1, now));
            int more = Hundredths(drawn) - Hundredths(before);
            if (more > 0) news.Add(new Deed(DeedKind.Charted, "", PlaceOf(island.key), more, now));
        }
        foreach (long island in landings) news.Add(new Deed(DeedKind.Reached, "", PlaceOf(island), 1, now));
        landings.Clear();
        return news;
    }

    public bool ChartShown(int place, double now, out Deed gave)
    {
        gave = new Deed(DeedKind.Gave, ChartGood, place, 1, now);
        if (shown) return false;
        return shown = true;
    }

    public void ChartPutAway() => shown = false;
}
