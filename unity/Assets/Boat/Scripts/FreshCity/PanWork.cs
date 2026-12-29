using System.Collections.Generic;
using UnityEngine;

// The dikes nobody lives on (#1794): of a city's grid, of each stretch between two crossings the longest part with no house on either side. The people who made it work the pan beside it: a stand of earth is raised at its middle, on the side toward the market, for a hut or a pump, and there is room along its edge for what the work needs. Which things those are the recipe says (things.pans, the first two of them on the stands).
public sealed class PanWork
{
    public const float Wide = 4.4f, Deep = 3.4f, FromAHouse = 7f, Off = 0.5f, Every = 7f, Edge = 0.95f, FromTheEnds = 5f, Shortest = 18f, Step = 2f;

    public readonly Vector2 at, way, side;
    public readonly float half, length;
    public readonly FreshPlot stand;

    PanWork(Vector2 at, Vector2 way, Vector2 side, float half, float length, float y)
    {
        (this.at, this.way, this.side, this.half, this.length) = (at, way, side, half, length);
        stand = new FreshPlot { type = "stand", at = at + side * (half + Off + Deep * 0.5f), front = -side, wide = Wide, deep = Deep, y = y };
    }

    public static List<PanWork> Of(Levelled l, List<FreshPlot> plots, params FreshPlot[] kept)
    {
        var found = new List<PanWork>();
        if (!DikeGrid.Of(l.Recipe) || l.Recipe.things.pans.Length == 0) return found;
        float cell = l.Recipe.terraces.twoRows;
        foreach (var w in l.ways)
        {
            if (w.main || w.kind == CityStreetKind.Lane || w.line.Count < 2) continue;
            Vector2 from = w.Flat(0), to = w.Flat(w.line.Count - 1), way = (to - from).normalized;
            float all = (to - from).magnitude;
            for (int k = 0; k < Mathf.RoundToInt(all / cell); k++)
            {
                var (first, last) = Bare(l, plots, from, way, cell * k + FromTheEnds, cell * (k + 1) - FromTheEnds);
                if (last - first < Shortest) continue;
                var mid = from + way * ((first + last) * 0.5f);
                var side = new Vector2(way.y, -way.x);
                if (Vector2.Dot(l.courts[1].at - mid, side) < 0f) side = -side;
                var one = new PanWork(mid, way, side, w.half, last - first, l.before[mid]);
                if (System.Array.Exists(kept, p => p != null && Box(p).Meets(Box(one.stand), 1f))) continue;
                found.Add(one);
            }
        }
        return found;
    }

    static SquareOblong Box(FreshPlot p) => new(p.at, p.front, p.wide, p.deep);

    static (float first, float last) Bare(Levelled l, List<FreshPlot> plots, Vector2 from, Vector2 way, float start, float end)
    {
        (float first, float last) best = (0f, 0f);
        float since = start;
        for (float t = start; t <= end; t += Step)
        {
            var p = from + way * t;
            if (l.CourtAt(p, FromAHouse) != null || plots.Exists(o => Box(o).Off(p) < FromAHouse)) since = t + Step;
            else if (t - since > best.last - best.first) best = (since, t);
        }
        return best;
    }

    public IEnumerable<(string kind, Vector2 at, Vector2 facing, Vector2 along)> Things(string[] kinds, int nth)
    {
        yield return (kinds[nth % Mathf.Min(2, kinds.Length)], stand.at, side, way);
        for (int k = 2; k < kinds.Length; k++)
            foreach (int s in new[] { -1, 1 })
            {
                float along = s * (Wide * 0.5f + 2f + ((k - 2) * 2 + (s > 0 ? 1 : 0)) * Every * 0.5f);
                if (Mathf.Abs(along) < length * 0.5f) yield return (kinds[2 + (k - 2 + (s > 0 ? 1 : 0) + nth) % (kinds.Length - 2)], at + way * along + side * (half + Edge), -side, way);
            }
    }
}
