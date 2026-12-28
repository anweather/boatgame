using UnityEngine;

// Where a square of a kind's own shape lies and how it is turned (#1794): a long one along the shore if it is the landing, else the way that moves the least earth; a wedge with its broad end where the ways part and its narrow end toward the ships, falling a little with the hill; a flight of broad steps straight up the slope, its steps as high as the hill makes them; the water between decks along the channel; the great house's yard the way the hill is levelest.
public static class CourtForms
{
    public const int Turns = 24;
    public const float LeastRise = 0.3f, MostRise = 0.96f, EarthMinds = 1f, TowardTheShips = 1.4f;

    public static SquareForm Laid(Levelled l, string kind, Vector2 at, SquareRecipe asked)
    {
        var d = l.main.districts;
        if (kind == "landing") return Evened(l, SquareForm.Oblong(d.quay - d.seaward * (asked.wide * 0.5f - 4f), new Vector2(d.seaward.y, -d.seaward.x), 0f, asked.length, asked.wide));
        if (asked.shape == SquareForm.BasinShape) return Evened(l, SquareForm.Basin(at, Channel(l, at), 0f, asked.length, asked.wide, asked.deck));
        if (asked.shape == SquareForm.FlightShape) return Flight(l, at, asked);
        SquareForm best = null;
        float least = float.MaxValue;
        for (int k = 0; k < Turns; k++)
        {
            float a = k * Mathf.PI * 2f / Turns;
            var axis = DikeGrid.Of(l.Recipe) ? d.seaward : new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var one = Evened(l, asked.shape == SquareForm.WedgeShape ? SquareForm.Wedge(at, axis, 0f, asked.length, asked.wide, asked.narrow, Falls(l, at, axis, asked)) : SquareForm.Oblong(at, axis, 0f, asked.length, asked.wide, asked.shape));
            float cost = Earth(l, one) * EarthMinds;
            if (asked.shape == SquareForm.WedgeShape) cost -= Vector2.Dot(axis, (d.quay - at).normalized) * TowardTheShips;
            if (cost >= least) continue;
            (least, best) = (cost, one);
        }
        return best;
    }

    static float Falls(Levelled l, Vector2 at, Vector2 axis, SquareRecipe asked) => Mathf.Clamp((l.before[at + axis * (asked.length * 0.5f)] - l.before[at - axis * (asked.length * 0.5f)]) / Mathf.Max(1f, asked.length), -asked.falls, asked.falls);

    static Vector2 Channel(Levelled l, Vector2 at)
    {
        var water = l.read.alongWater ?? l.read.smooth;
        var up = water.Uphill(at, 8f);
        return up.sqrMagnitude > 1e-8f ? new Vector2(up.y, -up.x).normalized : Vector2.up;
    }

    static SquareForm Flight(Levelled l, Vector2 at, SquareRecipe asked)
    {
        var up = l.read.smooth.Uphill(at, asked.length * 0.4f);
        var axis = up.sqrMagnitude > 1e-6f ? up.normalized : Vector2.up;
        float climbs = (l.read.smooth[at + axis * (asked.length * 0.4f)] - l.read.smooth[at - axis * (asked.length * 0.4f)]) / (asked.length * 0.8f), rise = Mathf.Clamp(climbs * asked.tread, LeastRise, MostRise);
        return Evened(l, SquareForm.Flight(at, axis, 0f, asked.length, asked.wide, asked.tread, rise));
    }

    static SquareForm Evened(Levelled l, SquareForm f)
    {
        float sum = 0f, least = float.MaxValue;
        int n = 0;
        foreach (int o in l.Round(f.at, f.Widest))
        {
            var p = l.before.At(o);
            if (f.Off(p) > 0f) continue;
            sum += Mathf.Max(0.5f, l.before.v[o]) - f.YAt(p);
            least = Mathf.Min(least, f.YAt(p));
            n++;
        }
        f.y = Mathf.Max(Levelled.OverSea - Mathf.Min(0f, least), sum / Mathf.Max(1, n));
        return f;
    }

    static float Earth(Levelled l, SquareForm f)
    {
        float sum = 0f;
        int n = 0;
        foreach (int o in l.Round(f.at, f.Widest))
        {
            var p = l.before.At(o);
            if (f.Off(p) > 0f) continue;
            sum += Mathf.Abs(l.before.v[o] - f.YAt(p)) + (l.read.toStream[p] < 6f ? 3f : 0f);
            n++;
        }
        return sum / Mathf.Max(1, n);
    }
}
