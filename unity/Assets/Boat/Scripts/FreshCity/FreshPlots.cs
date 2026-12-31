using System;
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
    public const float Off = 0.35f, OffLevel = 0.45f, RowBreak = 2.2f, RoundEvery = 0.5f, NextTo = 0.03f, Keeps = 0.6f, StepApart = 1f, StepLeast = 0.5f, OnARing = 0.82f;

    CityRecipe Recipe => level.Recipe;
    float GreenPad => Recipe.ground.greenPad;
    float CorePad => Recipe.ground.corePad;
    float DensePad => Recipe.ground.densePad;

    public readonly SideStreets streets;
    public readonly Levelled level;
    public readonly Districts districts;
    public readonly List<FreshPlot> all = new();
    public readonly List<string> without = new();
    public readonly List<FreshPlot> greens = new();
    public readonly List<SquareOblong> pans = new();
    public readonly FreshPlot hard;
    public readonly List<PanWork> panWork = new();
    readonly FreshPlot lane;

    public FreshPlots(SideStreets streets)
    {
        this.streets = streets;
        level = streets.level;
        districts = level.main.districts;
        Hall();
        InTheMiddle();
        hard = BoatHard.Of(level);
        lane = hard == null ? null : BoatHard.LaneTo(level, hard);
        foreach (var (type, near, wide, deep, role) in Works()) Placed(type, near, wide, deep, role);
        Mill();
        foreach (var near in Recipe.houses.greens) Green(near);
        RoundTheCourts();
        Homes(true);
        Homes(false);
        level.Bared(q => all.Exists(o => (o.at - q).sqrMagnitude < 900f && new SquareOblong(o.at, o.front, o.wide, o.deep).Off(q) < Keeps));
        Finished(all.Concat(greens).ToList());
        LashedGround.GivenBack(level, all.Concat(greens));
        if (!DikeGrid.Of(Recipe)) return;
        panWork = PanWork.Of(level, all.Concat(greens).ToList(), hard, lane);
        pans.AddRange(new DikesAndPans(level, all.Concat(greens).Concat(panWork.Select(p => p.stand)).Concat(new[] { hard, lane }.Where(p => p != null)).ToList()).pans);
    }

    void Finished(List<FreshPlot> standing)
    {
        if (LashedGround.Of(Recipe)) return;
        if (!Recipe.ground.rock) WallsFaced.All(level, standing);
        _ = new FreshBanks(level, standing);
        if (Recipe.ground.rock) _ = new BrokenLedges(level, standing);
        else _ = new LastWalls(level, standing);
    }

    IEnumerable<(string type, string near, float wide, float deep, BuildingRole role)> Works()
    {
        foreach (var t in Recipe.trades) yield return (t.type, t.near, t.wide, t.deep, t.Role);
    }

    void Hall()
    {
        var hall = new FreshPlot { type = Recipe.great.type, role = BuildingRole.Great, at = level.hallAt, front = level.hallFront, wide = level.HallWide, deep = level.hallDeep, y = districts.queen == null ? level.courts[2].y : level.before[level.hallAt + level.hallFront * (level.hallDeep * 0.5f + 0.4f)], district = districts.Kind(Districts.Great) };
        Pad(hall);
        all.Add(hall);
    }

    void InTheMiddle()
    {
        if (Recipe.market.middle == null) return;
        var c = level.courts[1];
        all.Add(new FreshPlot { type = Recipe.market.middle, role = BuildingRole.Works, at = c.at, front = (districts.quay - c.at).normalized, wide = Recipe.market.middleWide, deep = Recipe.market.middleWide, y = c.y, district = districts.Kind(Districts.MarketPlace) });
    }

    void Mill()
    {
        var asked = Recipe.high;
        if (asked == null) return;
        FreshPlot best = null;
        float most = float.MinValue;
        foreach (var w in level.ways)
            if (w.kind != CityStreetKind.Lane)
                for (int side = 0; side < 2; side++)
                    foreach (var (p, _) in Fronts(w, side, asked.wide, asked.wide, 3f))
                    {
                        float high = level.before[p.at] + level.read.ridge[p.at] * 0.6f - (p.at - districts.market).magnitude * 0.03f;
                        if (high <= most || (p.at - districts.market).magnitude < asked.past || Uneven(p, p.y) > level.WallHigh || !Free(p, false)) continue;
                        (most, best) = (high, p);
                    }
        if (best == null)
        {
            without.Add(asked.type);
            return;
        }
        (best.type, best.role, best.district) = (asked.type, BuildingRole.Works, districts.Kind(asked.near));
        Pad(best);
        all.Add(best);
    }

    void Green(string near)
    {
        var d = districts.Kind(near);
        FreshPlot best = null;
        float least = level.read.living.Any ? 175f : 130f;
        foreach (var w in level.ways)
            if (w.kind != CityStreetKind.Lane && !w.main)
                for (int side = 0; side < 2; side++)
                    foreach (var (p, _) in Fronts(w, side, 13f, 11f, 2f))
                    {
                        float cost = (p.at - d.at).magnitude + (districts.At(p.at) == d ? 0f : 40f);
                        if (cost >= least || Uneven(p, p.y) > GreenPad || !Free(p, false)) continue;
                        (least, best) = (cost, p);
                    }
        if (best == null && level.courts.Exists(c => c.kind == Levelled.UnderATree && districts.At(c.at) == d)) return;
        if (best == null) without.Add("a green in the " + near);
        else
        {
            best.type = CityOpen.Green;
            Pad(best);
            greens.Add(best);
        }
    }

    void Pad(FreshPlot p) => level.Pad(p.at, p.front, p.wide + 2f, p.deep + 2f, p.y, p.type, q => all.Exists(o => o != p && new SquareOblong(o.at, o.front, o.wide, o.deep).Off(q) < NextTo));

    Vector2[] spots = new Vector2[1024];

    int Within(FreshPlot p)
    {
        var side = new Vector2(p.front.y, -p.front.x);
        int across = Mathf.CeilToInt(p.wide / 0.7f), back = Mathf.CeilToInt(p.deep / 0.7f), n = 0;
        if (spots.Length < (across + 1) * (back + 1)) spots = new Vector2[(across + 1) * (back + 1)];
        for (int j = 0; j <= back; j++)
        {
            var on = p.at + p.front * (p.deep * (j / (float)back - 0.5f));
            for (int i = 0; i <= across; i++) spots[n++] = on + side * (p.wide * (i / (float)across - 0.5f));
        }
        return n;
    }

    float Uneven(FreshPlot p, float y)
    {
        float most = 0f;
        for (int k = 0, n = Within(p); k < n; k++) most = Mathf.Max(most, Mathf.Abs(level.ground[spots[k]] - y));
        return most;
    }

    bool Free(FreshPlot p, bool levelled = true, float apart = 0.05f)
    {
        if (p.Home && p.y < Recipe.houses.above - StepLeast || LashedGround.TooHigh(level, p)) return false;
        var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
        if (level.BeforeTheShips(p.at) || !level.ground.Holds(p.at + new Vector2(30f, 30f)) || !level.ground.Holds(p.at - new Vector2(30f, 30f))) return false;
        foreach (var w in level.read.land.whales)
            foreach (var r in w.ribs)
                if (box.Off(r.Foot(1)) < GreatWhale.FootRound || box.Off(r.Foot(-1)) < GreatWhale.FootRound) return false;
        if (p.role != BuildingRole.Great)
            foreach (var c in level.read.caps)
                if (box.Off(c.At) < c.Round * GreatCap.Foot + GreatCap.OffAFoot) return false;
        if (level.read.living.Roofed(box)) return false;
        if (hard != null && BoatHard.Keeps(hard, lane, box)) return false;
        foreach (var g in greens)
            if (box.Meets(new SquareOblong(g.at, g.front, g.wide, g.deep), 0.3f)) return false;
        foreach (var o in all)
            if (box.Meets(new SquareOblong(o.at, o.front, o.wide, o.deep), Mathf.Abs(o.y - p.y) > StepLeast ? Mathf.Max(apart, StepApart) : apart)) return false;
        foreach (var c in level.courts)
            if (c.form == null ? box.Off(c.at) < c.radius + 0.3f : InTheCourt(p, c)) return false;
        foreach (var c in streets.corners)
            if (SideStreets.Square(c) && box.Off(c.at) < 4.4f) return false;
        for (int k = 0, n = Within(p); k < n; k++)
        {
            var q = spots[k];
            if (level.before[q] < 0.4f || level.read.toStream[q] < 5f || level.read.flood[q] > 0.5f && level.before[q] > level.read.WavesReach) return false;
            if (p.role != BuildingRole.Great && level.OnALedge(q)) return false;
            if (levelled && Mathf.Abs(level.ground[q] - p.y) > OffLevel) return false;
        }
        int across = Mathf.CeilToInt(p.wide / 3f), back = Mathf.CeilToInt(p.deep / 3f);
        foreach (var w in level.ways)
        {
            if (w.Nearest(p.at, out _) > (p.wide + p.deep) * 0.5f + w.half) continue;
            for (int i = 0; i <= across; i++)
                for (int j = 0; j <= back; j++)
                    if (w.Nearest(box.At(i * 2f / across - 1f, j * 2f / back - 1f), out float high) < w.half + (w == p.on || p.on == null && Mathf.Abs(high - p.y) < StepLeast ? 0.15f : Levelled.Shoulder + 0.2f)) return false;
        }
        return true;
    }

    bool InTheCourt(FreshPlot p, FreshCourt c)
    {
        if ((p.at - c.at).magnitude > c.radius + p.wide + p.deep) return false;
        for (int k = 0, n = Within(p); k < n; k++)
            if (c.Reaches(spots[k], 0.3f) && c.Off(spots[k]) < 0.3f) return true;
        return false;
    }

    IEnumerable<(FreshPlot p, float along)> Fronts(FreshWay w, int side, float wide, float deep, float step)
    {
        float along = 0f;
        for (int k = 1; k < w.line.Count; k++)
        {
            float far = (w.Flat(k) - w.Flat(k - 1)).magnitude;
            bool drop = Recipe.ground.rock && Stairways.OnlyUphill(level, w, k, Levelled.Side(w, k, side));
            for (float t = 0f; t < far && !drop; t += step)
            {
                float share = t / far;
                var way = Vector2.Lerp(Levelled.Side(w, k - 1, side), Levelled.Side(w, k, side), share).normalized;
                var at = Vector2.Lerp(w.Flat(k - 1), w.Flat(k), share);
                yield return (new FreshPlot { front = -way, at = at + way * (w.half + (LashedGround.Ropes(Recipe) ? LashedGround.SetBack : Off) + deep * 0.5f), wide = wide, deep = deep, y = Mathf.Lerp(w.line[k - 1].y, w.line[k].y, share), on = w }, along + t);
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
            if (spread > level.WallHigh + 0.4f) return;
            cost += spread * 6f;
            if (cost >= least) return;
            least = cost;
            best = p;
        }
        if (court?.form != null)
            foreach (var (on, way, from, left) in court.form.AlongTheRim(1f))
                if (Mathf.Min(from, left) > wide * 0.3f) Try(new FreshPlot { front = -way, at = on + way * (0.6f + deep * 0.5f), wide = wide, deep = deep, y = court.YAt(on) }, -30f);
        if (court != null && court.form == null)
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
            if (c.form != null)
            {
                RoundTheRim(c);
                continue;
            }
            float free = 0f, round = c.radius * Mathf.PI * 2f, first = -1f;
            for (float along = 0f; along < round - Mathf.Max(0f, first); along += RoundEvery)
            {
                if (along < free) continue;
                float a = along / c.radius;
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var d = districts.At(c.at + way * (c.radius + 5f)) ?? districts.At(c.at);
                if (d == null || !Levelled.Dense(d) && c.kind != Levelled.UnderATree || Alone(d) || Full(d)) continue;
                var home = Facing(c, way, d);
                if (home == null) continue;
                all.Add(home);
                if (first < 0f) first = home.wide * 0.5f - along;
                free = along + home.wide * (1f + home.deep * 0.25f / c.radius) + 0.3f;
            }
        }
    }

    void RoundTheRim(FreshCourt c)
    {
        float free = 0f;
        foreach (var (on, way, from, left) in c.form.AlongTheRim(RoundEvery))
        {
            if (from <= 0f) free = 0f;
            if (from < free) continue;
            var d = districts.At(on + way * 5f) ?? districts.At(c.at);
            if (!Levelled.Dense(d) || Alone(d) || Full(d)) continue;
            foreach (var kind in Recipe.houses.kinds)
            {
                if (Mathf.Min(from, left) < kind.wide * 0.5f || !Fits(kind, PoorIn(d))) continue;
                var p = new FreshPlot { type = kind.type, role = kind.poor ? BuildingRole.PoorHouse : BuildingRole.House, front = -way, at = on + way * (0.6f + kind.deep * 0.5f), wide = kind.wide, deep = kind.deep, y = c.YAt(on), district = d };
                if (!Stood(p)) continue;
                all.Add(p);
                free = from + kind.wide + 0.15f;
                break;
            }
        }
    }

    FreshPlot Facing(FreshCourt c, Vector2 way, District d)
    {
        foreach (var kind in Recipe.houses.kinds)
        {
            if (!Fits(kind, d != null && PoorIn(d))) continue;
            var (wide, deep, small) = (kind.wide, kind.deep, kind.poor);
            var p = new FreshPlot { type = kind.type, role = small ? BuildingRole.PoorHouse : BuildingRole.House, front = -way, at = c.at + way * (c.radius + 0.6f + deep * 0.5f + wide * wide / (8f * c.radius)), wide = wide, deep = deep, y = c.y, district = d };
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

    void Homes(bool dense)
    {
        var order = level.ways.Where(w => w.half > 1.8f || w.kind != CityStreetKind.Lane).OrderBy(w => w.outward ? 1 : 0).ThenBy(w => w.line.Points.Min(q => districts.fromMarket[new Vector2(q.x, q.z)])).ToList();
        foreach (var w in order)
            for (int side = 0; side < 2; side++)
            {
                float free = 0f;
                int row = 0;
                foreach (var (tried, along) in Fronts(w, side, Recipe.houses.kinds[0].wide, Recipe.houses.kinds[0].deep, 0.5f))
                {
                    if (along < free) continue;
                    var d = StemRows.Of(level, w, tried.at) ?? districts.At(tried.at) ?? districts.At(tried.at + tried.front * 8f);
                    if (d == null || d.kind is Districts.Gardens || Alone(d) || Levelled.Dense(d) != dense || Full(d)) continue;
                    var home = Sized(tried, d);
                    if (home == null) continue;
                    all.Add(home);
                    row++;
                    float gap = d.apart <= 0f ? 0.12f : d.apart * (0.5f + Seeded.Unit(1793, all.Count));
                    if (row % Recipe.houses.gapEvery == 0) gap = Mathf.Max(gap, RowBreak);
                    free = along + (home.wide + Recipe.houses.kinds[0].wide) * 0.5f * (w.ring ? OnARing : 1f) + gap;
                }
            }
    }

    bool PoorIn(District d) => Array.IndexOf(Recipe.houses.poorIn, d.kind) >= 0;

    bool Fits(HomeRecipe kind, bool poorHere) => !kind.poor || poorHere || !Recipe.houses.poorApart;

    FreshPlot Sized(FreshPlot at, District d)
    {
        bool poor = PoorIn(d);
        var best = Recipe.houses.kinds[0];
        foreach (var kind in Recipe.houses.kinds)
        {
            if (poor && !kind.poor || !Fits(kind, poor)) continue;
            var (wide, deep, small) = (kind.wide, kind.deep, kind.poor);
            var p = new FreshPlot { type = kind.type, role = small ? BuildingRole.PoorHouse : BuildingRole.House, front = at.front, wide = wide, deep = deep, y = at.y, on = at.on, district = d };
            p.at = at.at + at.front * (best.deep * 0.5f - deep * 0.5f);
            if (Levelled.Dense(d) ? Stood(p) : Free(p)) return p;
            if (d.apart > 0f || poor || wide < best.wide || Uneven(p, p.y) > CorePad || !Free(p, false)) continue;
            Pad(p);
            return p;
        }
        return null;
    }

    bool Alone(District d) => Recipe.great.alone && d.kind == Districts.Great;

    bool Full(District d) => StemRows.Of(level) ? Houses >= Recipe.Homes : all.Count(p => p.Home && FreshTerraces.Shared(p.district.kind) == FreshTerraces.Shared(d.kind)) >= Recipe.HomesIn(FreshTerraces.Shared(d.kind));

    public int Houses => all.Count(p => p.Home);
}
