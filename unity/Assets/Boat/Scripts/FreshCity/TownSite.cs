using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where a town of a great city stands (#1794): on the city's own island, far enough from it to be a place of its own, where the land gives a reason: a stream is crossed, a spring rises, a rock face can be quarried, a second shore takes boats, a way goes over between two heights, or a channel runs through the flats. Of all such places the one with the best reason and the levelest ground is taken, and none near another town. It says where the road from the city comes in, where that road leaves the city, and where it goes on to.
public sealed class TownSite
{
    public const float Every = 12f, TownsApart = 260f, GateOff = 46f, OnTo = 190f, OutOfTheCity = 26f, WalkTimes = 2.6f, UnevenMinds = 0.09f, RoomLeast = 0.5f, PitRound = 24f, BenchWide = 8f, BenchHigh = 4f, OldOneWorth = 0.9f, SoilWorth = 0.8f, SoughtFrom = 70f, SoughtTo = 210f;

    public Vector2 at, thing, gate, toTheCity, joins, beyond;
    public float score, fromTheCity;
    public string found;
    public bool[] taken;
    public LandField quarried;
    public readonly LandField under;

    public readonly List<Levelled> laidBefore = new();

    readonly FreshCity city;
    readonly TownRecipe asked;
    readonly LandRead read;
    readonly LandField land;

    TownSite(FreshCity city, TownRecipe asked)
    {
        (this.city, this.asked) = (city, asked);
        read = city.read;
        under = city.land.worn;
        land = city.land.worn;
    }

    public static TownSite Found(FreshCity city, CityRecipe recipe, IReadOnlyList<Vector2> others)
    {
        var site = new TownSite(city, recipe.town);
        return site.Placed(others) && site.Joined() ? site : null;
    }

    public IEnumerable<FreshWay> WaysBefore => laidBefore.SelectMany(l => l.ways);

    public void AsLeft(LandField ground)
    {
        foreach (var l in laidBefore)
            for (int c = 0; c < ground.v.Length; c++)
                if (ground.At(c) is var p && l.ground.Holds(p) && Mathf.Abs(l.ground[p] - l.before[p]) > LevelledTiles.Touch) ground.v[c] = l.ground[p];
    }

    bool Placed(IReadOnlyList<Vector2> others)
    {
        Taken();
        var walk = city.districts.fromMarket;
        var reason = new TownReasons(city, asked.by);
        int step = Mathf.RoundToInt(Every / land.cell);
        score = float.MinValue;
        for (int y = step; y < land.wide - step; y += step)
            for (int x = step; x < land.wide - step; x += step)
            {
                int c = y * land.wide + x;
                var p = land.At(c);
                float far = (p - city.districts.market).magnitude;
                if (far < asked.least || far > asked.most || walk.v[c] > far * WalkTimes || !read.Dry(p) || others.Any(o => (o - p).magnitude < TownsApart)) continue;
                if (!reason.At(p, out var by, out float worth)) continue;
                float room = Room(p);
                if (room < RoomLeast) continue;
                float s = worth + room * 2f - (far - asked.least) / 400f - Uneven(p) * UnevenMinds + read.living.NearAnOldOne(p) * OldOneWorth;
                if (s <= score) continue;
                (score, at, thing, fromTheCity) = (s, p, by, far);
            }
        found = reason.Said;
        return score > float.MinValue;
    }

    void Taken()
    {
        taken = new bool[land.v.Length];
        foreach (var p in city.plots.all.Concat(city.plots.greens)) Take(p.at, asked.apart);
        foreach (var w in city.level.ways)
            if (!w.outward)
                foreach (var q in w.line.Points) Take(new Vector2(q.x, q.z), OutOfTheCity);
    }

    void Take(Vector2 p, float round)
    {
        int c = land.CellOf(p), r = Mathf.CeilToInt(round / land.cell), x = c % land.wide, y = c / land.wide;
        for (int j = Mathf.Max(0, y - r); j <= Mathf.Min(land.wide - 1, y + r); j++)
            for (int i = Mathf.Max(0, x - r); i <= Mathf.Min(land.wide - 1, x + r); i++)
                if ((i - x) * (i - x) + (j - y) * (j - y) <= r * r) taken[j * land.wide + i] = true;
    }

    float Uneven(Vector2 p)
    {
        float low = float.MaxValue, high = float.MinValue;
        for (int k = 0; k < 12; k++)
        {
            float a = k * Mathf.PI / 6f, h = read.Height(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * GateOff);
            (low, high) = (Mathf.Min(low, h), Mathf.Max(high, h));
        }
        return high - low;
    }

    float Room(Vector2 p)
    {
        int good = 0, all = 0;
        for (float y = -asked.room; y <= asked.room; y += Every)
            for (float x = -asked.room; x <= asked.room; x += Every)
            {
                if (x * x + y * y > asked.room * asked.room) continue;
                all++;
                int c = land.CellOf(p + new Vector2(x, y));
                if (land.Holds(p + new Vector2(x, y)) && !taken[c] && read.Builds(c)) good++;
            }
        return good / (float)all;
    }

    bool Joined()
    {
        var d = city.districts;
        var streets = new Dictionary<int, FreshWay>();
        foreach (var w in city.level.ways)
            if (w.kind != CityStreetKind.Lane)
                foreach (var q in w.line.Points) streets[land.CellOf(new Vector2(q.x, q.z))] = w;
        var came = new int[land.v.Length];
        int reached = -1;
        land.Walked(new[] { (land.CellOf(at), 0f) }, d.Cost, came, 4000f, c => streets.ContainsKey(c) && (reached = c) >= 0);
        if (reached < 0) return false;
        var path = new List<Vector2>();
        for (int c = reached; c != land.CellOf(at); c = came[c]) path.Add(land.At(c));
        if (path.Count < 6) return false;
        joins = path[0];
        path.Reverse();
        int k = path.FindIndex(q => (q - at).magnitude > GateOff);
        if (k < 0) k = path.Count / 2;
        gate = path[k];
        toTheCity = (path[Mathf.Min(k + 4, path.Count - 1)] - path[Mathf.Max(0, k - 2)]).normalized;
        beyond = Beyond();
        if (asked.by == TownBy.Quarry) Quarried();
        return true;
    }

    void Quarried()
    {
        var out_ = (at - thing).normalized;
        float floor = land[thing + out_ * PitRound];
        quarried = land.Like();
        for (int c = 0; c < land.v.Length; c++)
        {
            float off = (land.At(c) - thing).magnitude, bench = Mathf.Floor(Mathf.Max(0f, off - PitRound * 0.55f) / BenchWide) * BenchHigh;
            quarried.v[c] = off > PitRound + BenchWide && taken[c] ? land.v[c] : Mathf.Min(land.v[c], floor + bench);
        }
        thing += out_ * (PitRound * 0.3f);
    }

    Vector2 ToWhatGrows()
    {
        float most = 0f;
        var best = thing;
        for (int c = 0; c < land.v.Length; c++)
        {
            var p = land.At(c);
            float far = (p - at).magnitude;
            if (far < SoughtFrom || far > SoughtTo || taken[c] || !read.Dry(p) || land.v[c] < read.WavesReach) continue;
            float s = read.living.Seeks(p, asked.seeks) - Mathf.Abs(far - (SoughtFrom + SoughtTo) * 0.5f) / 500f - read.slope.v[c];
            if (s > most) (most, best) = (s, p);
        }
        sought = most > 0f;
        return best;
    }

    public bool sought;

    Vector2 Beyond()
    {
        if (read.living.Any && asked.seeks != Grows.Nothing && ToWhatGrows() is var growing && sought) return growing;
        float most = float.MinValue;
        var best = thing;
        var away = (at - city.districts.market).normalized;
        for (int k = 0; k < 48; k++)
        {
            float a = k * Mathf.PI / 24f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var p = at + way * OnTo;
            if (!land.Holds(p) || !read.Dry(p) || taken[land.CellOf(p)]) continue;
            float s = Vector2.Dot(way, away) + Vector2.Dot(way, (thing - at).normalized) * 0.7f - read.slope[p] * 3f - Mathf.Abs(land[p] - land[at]) * 0.02f + (read.living.Any ? read.living.Soil(land.CellOf(p)) * SoilWorth : 0f);
            if (s > most) (most, best) = (s, p);
        }
        return best;
    }
}
