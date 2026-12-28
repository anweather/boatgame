using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Step 7 of a fresh city (#1792): plots and houses on the ground made for them. What a district is for is placed first, on the best front of its own (the inn and the shops by the market, the fish and the stores by the landing, the smoke and the smell at the works, the hall on its court); then homes front the streets, wall to wall in the core and looser outward. Each stands at its street's height, and none is put where the ground was not levelled for it.
public sealed class FreshPlot
{
    public string type;
    public BuildingRole role;
    public Vector2 at, front;
    public float wide, deep, y;
    public FreshWay on;
    public District district;
    public bool Home => role is BuildingRole.House or BuildingRole.PoorHouse;
}

public sealed class FreshPlots
{
    public const float Off = 0.35f, OffLevel = 0.45f, GreenPad = 1.9f, CorePad = 2.5f, DensePad = 3.6f, RowBreak = 2.2f, RoundEvery = 0.5f;

    public readonly SideStreets streets;
    public readonly Levelled level;
    public readonly Districts districts;
    public readonly List<FreshPlot> all = new();
    public readonly List<string> without = new();
    public readonly List<FreshPlot> greens = new();

    public FreshPlots(SideStreets streets)
    {
        this.streets = streets;
        level = streets.level;
        districts = level.main.districts;
        Hall();
        foreach (var (type, near, wide, deep, role) in Works()) Placed(type, near, wide, deep, role);
        Mill();
        foreach (var near in new[] { Districts.Core, Districts.Upper, Districts.Poor, Districts.Later }) Green(near);
        RoundTheCourts();
        Homes(true);
        Homes(false);
        level.Bared(q => all.Exists(o => (o.at - q).sqrMagnitude < 900f && new SquareOblong(o.at, o.front, o.wide, o.deep).Off(q) < 0.3f));
        _ = new FreshBanks(level, all.Concat(greens).ToList());
    }

    public static IEnumerable<(string type, string near, float wide, float deep, BuildingRole role)> Works()
    {
        yield return ("inn", Districts.MarketPlace, 12f, 18f, BuildingRole.Shop);
        yield return ("bakery", Districts.MarketPlace, 8f, 12f, BuildingRole.Shop);
        yield return ("cider house", Districts.MarketPlace, 8f, 12f, BuildingRole.Shop);
        yield return ("chandlery", Districts.Quay, 8f, 14f, BuildingRole.Shop);
        yield return ("fishmonger", Districts.Quay, 7f, 10f, BuildingRole.Shop);
        yield return ("warehouse", Districts.Quay, 10f, 13f, BuildingRole.Store);
        yield return ("smithy", Districts.Works, 9f, 12f, BuildingRole.Shop);
        yield return ("tannery", Districts.Works, 10f, 13f, BuildingRole.Works);
        yield return ("tar shed", Districts.Works, 8f, 12f, BuildingRole.Works);
        yield return ("workshop", Districts.Works, 7f, 12f, BuildingRole.Works);
        yield return ("workshop", Districts.Core, 7f, 12f, BuildingRole.Works);
        yield return ("workshop", Districts.Later, 7f, 12f, BuildingRole.Works);
        yield return ("bakery", Districts.Later, 8f, 12f, BuildingRole.Shop);
        yield return ("loom hall", Districts.Later, 10f, 24f, BuildingRole.Works);
        yield return ("tithe barn", Districts.Gardens, 10f, 24f, BuildingRole.Works);
        yield return ("burial ground", Districts.Upper, 18f, 18f, BuildingRole.Sacred);
    }

    void Hall()
    {
        var hall = new FreshPlot { type = "wool hall", role = BuildingRole.Great, at = level.hallAt, front = level.hallFront, wide = Levelled.HallWide, deep = level.hallDeep, y = level.courts[2].y, district = districts.Kind(Districts.Great) };
        Pad(hall);
        all.Add(hall);
    }

    void Mill()
    {
        FreshPlot best = null;
        float most = float.MinValue;
        foreach (var w in level.ways)
            if (w.kind != CityStreetKind.Lane)
                for (int side = 0; side < 2; side++)
                    foreach (var (p, _) in Fronts(w, side, 12f, 12f, 3f))
                    {
                        float high = level.before[p.at] + level.read.ridge[p.at] * 0.6f - (p.at - districts.market).magnitude * 0.03f;
                        if (high <= most || (p.at - districts.market).magnitude < 110f || Uneven(p, p.y) > Levelled.WallHigh || !Free(p, false)) continue;
                        (most, best) = (high, p);
                    }
        if (best == null)
        {
            without.Add("windmill");
            return;
        }
        (best.type, best.role, best.district) = ("windmill", BuildingRole.Works, districts.Kind(Districts.Later));
        Pad(best);
        all.Add(best);
    }

    void Green(string near)
    {
        var d = districts.Kind(near);
        FreshPlot best = null;
        float least = 130f;
        foreach (var w in level.ways)
            if (w.kind != CityStreetKind.Lane && !w.main)
                for (int side = 0; side < 2; side++)
                    foreach (var (p, _) in Fronts(w, side, 13f, 11f, 2f))
                    {
                        float cost = (p.at - d.at).magnitude + (districts.At(p.at) == d ? 0f : 40f);
                        if (cost >= least || Uneven(p, p.y) > GreenPad || !Free(p, false)) continue;
                        (least, best) = (cost, p);
                    }
        if (best == null) without.Add("a green in the " + near);
        else
        {
            best.type = CityOpen.Green;
            Pad(best);
            greens.Add(best);
        }
    }

    void Pad(FreshPlot p) => level.Pad(p.at, p.front, p.wide + 2f, p.deep + 2f, p.y, p.type, q => all.Exists(o => o != p && new SquareOblong(o.at, o.front, o.wide, o.deep).Off(q) < 0.03f));

    static IEnumerable<Vector2> Within(FreshPlot p, float past)
    {
        var side = new Vector2(p.front.y, -p.front.x);
        for (float y = -p.deep * 0.5f - past; y <= p.deep * 0.5f + past; y += 0.7f)
            for (float x = -p.wide * 0.5f - past; x <= p.wide * 0.5f + past; x += 0.7f) yield return p.at + p.front * y + side * x;
    }

    float Uneven(FreshPlot p, float y)
    {
        float most = 0f;
        foreach (var q in Within(p, 0f)) most = Mathf.Max(most, Mathf.Abs(level.ground[q] - y));
        return most;
    }

    bool Free(FreshPlot p, bool levelled = true, float apart = 0.05f)
    {
        var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
        if (level.BeforeTheShips(p.at) || !level.ground.Holds(p.at + new Vector2(30f, 30f)) || !level.ground.Holds(p.at - new Vector2(30f, 30f))) return false;
        foreach (var g in greens)
            if (box.Meets(new SquareOblong(g.at, g.front, g.wide, g.deep), 0.3f)) return false;
        foreach (var o in all)
            if (box.Meets(new SquareOblong(o.at, o.front, o.wide, o.deep), apart)) return false;
        foreach (var c in level.courts)
            if (box.Off(c.at) < c.radius + 0.3f) return false;
        foreach (var c in streets.corners)
            if (SideStreets.Square(c) && box.Off(c.at) < 4.4f) return false;
        foreach (var q in Within(p, 0f))
        {
            if (level.before[q] < 0.4f || level.read.toStream[q] < 5f || level.read.flood[q] > 0.5f && level.before[q] > LandRead.WavesReach) return false;
            if (levelled && Mathf.Abs(level.ground[q] - p.y) > OffLevel) return false;
        }
        int across = Mathf.CeilToInt(p.wide / 3f), back = Mathf.CeilToInt(p.deep / 3f);
        foreach (var w in level.ways)
        {
            if (w.Nearest(p.at, out _) > (p.wide + p.deep) * 0.5f + w.half) continue;
            for (int i = 0; i <= across; i++)
                for (int j = 0; j <= back; j++)
                    if (w.Nearest(box.At(i * 2f / across - 1f, j * 2f / back - 1f), out _) < w.half + (w == p.on || p.on == null ? 0.15f : Levelled.Shoulder + 0.2f)) return false;
        }
        return true;
    }

    IEnumerable<(FreshPlot p, float along)> Fronts(FreshWay w, int side, float wide, float deep, float step)
    {
        float along = 0f;
        for (int k = 1; k < w.line.Count; k++)
        {
            float far = (w.Flat(k) - w.Flat(k - 1)).magnitude;
            for (float t = 0f; t < far; t += step)
            {
                float share = t / far;
                var way = Vector2.Lerp(Levelled.Side(w, k - 1, side), Levelled.Side(w, k, side), share).normalized;
                var at = Vector2.Lerp(w.Flat(k - 1), w.Flat(k), share);
                yield return (new FreshPlot { front = -way, at = at + way * (w.half + Off + deep * 0.5f), wide = wide, deep = deep, y = Mathf.Lerp(w.line[k - 1].y, w.line[k].y, share), on = w }, along + t);
            }
            along += far;
        }
    }

    void Placed(string type, string near, float wide, float deep, BuildingRole role)
    {
        var to = districts.Kind(near);
        var court = level.courts.Find(c => near == Districts.MarketPlace && c.kind == "market" || near == Districts.Quay && c.kind == "landing");
        FreshPlot best = null;
        float least = float.MaxValue;
        void Try(FreshPlot p, float more)
        {
            p.type = type;
            p.role = role;
            float cost = (p.at - to.at).magnitude + more;
            if (cost >= least || cost > 130f || !Free(p, false)) return;
            float spread = Mathf.Max(Uneven(p, p.y), 0f);
            if (spread > Levelled.WallHigh + 0.4f) return;
            cost += spread * 6f;
            if (cost >= least) return;
            least = cost;
            best = p;
        }
        if (court != null)
            for (int k = 0; k < 60; k++)
            {
                float a = k * Mathf.PI / 30f;
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Try(new FreshPlot { front = -way, at = court.at + way * (court.radius + 0.6f + deep * 0.5f + wide * wide / (8f * court.radius)), wide = wide, deep = deep, y = court.y }, -30f);
            }
        foreach (var w in level.ways)
            if (w.kind != CityStreetKind.Lane)
                for (int side = 0; side < 2; side++)
                    foreach (var (p, _) in Fronts(w, side, wide, deep, 2f)) Try(p, near == Districts.Works ? 0f : w.main ? 0f : 15f);
        if (best == null)
        {
            without.Add(type + " by the " + near);
            return;
        }
        best.district = to;
        if (Uneven(best, best.y) > OffLevel) Pad(best);
        all.Add(best);
    }

    void RoundTheCourts()
    {
        foreach (var c in level.courts)
        {
            float free = 0f, round = c.radius * Mathf.PI * 2f, first = -1f;
            for (float along = 0f; along < round - Mathf.Max(0f, first); along += RoundEvery)
            {
                if (along < free) continue;
                float a = along / c.radius;
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var d = districts.At(c.at + way * (c.radius + 5f)) ?? districts.At(c.at);
                if (!Levelled.Dense(d) || Full(d)) continue;
                var home = Facing(c, way, d);
                if (home == null) continue;
                all.Add(home);
                if (first < 0f) first = home.wide * 0.5f - along;
                free = along + home.wide * (1f + home.deep * 0.25f / c.radius) + 0.3f;
            }
        }
    }

    FreshPlot Facing(FreshCourt c, Vector2 way, District d)
    {
        foreach (var (wide, deep, small) in Sizes)
        {
            var p = new FreshPlot { type = small ? "lean-to cottage" : "flint house", role = small ? BuildingRole.PoorHouse : BuildingRole.House, front = -way, at = c.at + way * (c.radius + 0.6f + deep * 0.5f + wide * wide / (8f * c.radius)), wide = wide, deep = deep, y = c.y, district = d };
            if (Stood(p)) return p;
        }
        return null;
    }

    bool Stood(FreshPlot p)
    {
        if (Free(p)) return true;
        if (!Levelled.Dense(p.district) || Uneven(p, p.y) > DensePad || !Free(p, false)) return false;
        Pad(p);
        return true;
    }

    static readonly (float wide, float deep, bool small)[] Sizes = { (7f, 12f, false), (7f, 10f, false), (6f, 9f, false), (5f, 7f, true) }, PoorSizes = { (5f, 7f, true) };

    void Homes(bool dense)
    {
        var order = level.ways.Where(w => w.half > 1.8f || w.kind != CityStreetKind.Lane).OrderBy(w => w.name == "Down Road" ? 1 : 0).ThenBy(w => w.line.Min(q => districts.fromMarket[new Vector2(q.x, q.z)])).ToList();
        foreach (var w in order)
            for (int side = 0; side < 2; side++)
            {
                float free = 0f;
                int row = 0;
                foreach (var (tried, along) in Fronts(w, side, 7f, 12f, 0.5f))
                {
                    if (along < free) continue;
                    var d = districts.At(tried.at) ?? districts.At(tried.at + tried.front * 8f);
                    if (d == null || d.kind is Districts.Gardens || Levelled.Dense(d) != dense || Full(d)) continue;
                    var home = Sized(tried, d);
                    if (home == null) continue;
                    all.Add(home);
                    row++;
                    float gap = d.apart <= 0f ? 0.12f : d.apart * (0.5f + Seeded.Unit(1793, all.Count));
                    if (row % 5 == 0) gap = Mathf.Max(gap, RowBreak);
                    free = along + (home.wide + 7f) * 0.5f + gap;
                }
            }
    }

    FreshPlot Sized(FreshPlot at, District d)
    {
        bool poor = d.kind is Districts.Poor || d.kind is Districts.Works;
        foreach (var (wide, deep, small) in poor ? PoorSizes : Sizes)
        {
            var p = new FreshPlot { type = small ? "lean-to cottage" : "flint house", role = small ? BuildingRole.PoorHouse : BuildingRole.House, front = at.front, wide = wide, deep = deep, y = at.y, on = at.on, district = d };
            p.at = at.at + at.front * (6f - deep * 0.5f);
            if (Levelled.Dense(d) ? Stood(p) : Free(p)) return p;
            if (d.apart > 0f || poor || wide < 7f || Uneven(p, p.y) > CorePad || !Free(p, false)) continue;
            Pad(p);
            return p;
        }
        return null;
    }

    bool Full(District d) => all.Count(p => p.Home && FreshTerraces.Shared(p.district.kind) == FreshTerraces.Shared(d.kind)) >= FreshTerraces.Homes(FreshTerraces.Shared(d.kind));

    public int Houses => all.Count(p => p.Home);
}
