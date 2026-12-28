using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What a fresh city promises, asked of the city as laid (#1794): homes enough, every house at its street, no street too steep for who goes there, something at every end and corner, every door walked to from the landing, nothing standing in a house or a wall. Each promise is kept, or says what is wrong and where; how full the core's streets are says which of several seeds is the best.
public sealed class CityPromise
{
    public string name, found;
    public readonly List<string> wrong = new();

    public bool Kept => wrong.Count == 0;
}

public sealed class CityPromises
{
    public const float DoorGap = 1.2f, DoorStep = 0.8f, SeenWithin = 9f, Foot = 0.5f, StepUp = 0.45f, DoorWithin = 1.6f, WallThick = 0.3f, CartMost = 0.2f, HomesLeast = 0.75f, FrontEvery = 3f;

    public readonly FreshCity city;
    public readonly List<CityPromise> all = new();
    public readonly float full;
    readonly Levelled level;
    readonly CityPlan plan;

    public CityPromises(FreshCity city)
    {
        this.city = city;
        level = city.level;
        plan = city.Plan;
        Homes();
        AtTheirStreets();
        NotTooSteep();
        OnePiece();
        SomethingAtEachEnd();
        SomethingAtEachCorner();
        DoorsReached();
        NothingInAWall();
        TradesFound();
        full = Full();
        all.Add(new CityPromise { name = "streets of the core with houses on both sides", found = Percent(full) });
    }

    public int Wrong => all.Sum(p => p.wrong.Count);

    static string Percent(float v) => Mathf.RoundToInt(v * 100f) + " in 100";

    public string Where(Vector2 p)
    {
        var by = level.ways.OrderBy(w => w.Nearest(p, out _)).First();
        var off = p - city.districts.market;
        string[] winds = { "east", "north-east", "north", "north-west", "west", "south-west", "south", "south-east" };
        return $"by {by.name}, {Mathf.RoundToInt(off.magnitude)} m {winds[Mathf.RoundToInt(Mathf.Atan2(off.y, off.x) / (Mathf.PI * 0.25f) + 8f) % 8]} of the market";
    }

    CityPromise Add(string name)
    {
        var p = new CityPromise { name = name };
        all.Add(p);
        return p;
    }

    void Homes()
    {
        var p = Add("homes");
        int wanted = level.Recipe.homes.wanted;
        p.found = $"{city.plots.Houses} of {wanted}";
        if (city.plots.Houses < wanted * HomesLeast) p.wrong.Add("too few homes find ground: let people build steeper, or terraces lie closer");
    }

    void AtTheirStreets()
    {
        var p = Add("houses at their street");
        int homes = 0;
        foreach (var h in city.plots.all)
        {
            if (h.on == null) continue;
            homes++;
            float off = h.on.Nearest(h.at + h.front * (h.deep * 0.5f), out float y) - h.on.half;
            if (off > DoorGap) p.wrong.Add($"a {h.type} stands {off:0.0} m from its street {Where(h.at)}");
            if (Mathf.Abs(h.y - y) > DoorStep) p.wrong.Add($"a {h.type} stands {Mathf.Abs(h.y - y):0.0} m {(h.y > y ? "over" : "under")} its street {Where(h.at)}");
        }
        p.found = $"{homes - p.wrong.Count} of {homes}";
    }

    void NotTooSteep()
    {
        var p = Add("streets no steeper than who goes there can take");
        float steepest = 0f, stairs = 0f;
        foreach (var w in level.ways)
        {
            bool cart = w.kind != CityStreetKind.Lane && !w.stair;
            float most = cart ? Mathf.Max(CartMost, level.Recipe.ground.cartGrade * 1.5f) : level.Recipe.streets.steepest + 0.02f, worst = 0f;
            var at = Vector2.zero;
            for (int k = 1; k < w.line.Count; k++)
            {
                float run = (w.Flat(k) - w.Flat(k - 1)).magnitude, grade = Mathf.Abs(w.line[k].y - w.line[k - 1].y) / Mathf.Max(0.05f, run);
                if (grade > StreetGrades.StepsFrom) stairs += run;
                if (grade > worst) (worst, at) = (grade, w.Flat(k));
            }
            steepest = Mathf.Max(steepest, worst);
            if (worst > most) p.wrong.Add($"{w.name} climbs {worst * 100f:0} in 100, more than {(cart ? "a cart" : "a stair")} can: {Where(at)}");
        }
        p.found = $"the steepest {steepest * 100f:0} in 100; {stairs:0} m of steps in {level.ways.Sum(w => w.Length):0} m";
    }

    void OnePiece()
    {
        var p = Add("one whole net of streets");
        int pieces = city.streets.Pieces().Distinct().Count();
        p.found = pieces == 1 ? "yes" : $"{pieces} pieces";
        if (pieces > 1) p.wrong.Add($"{pieces - 1} streets are joined to no other");
    }

    bool Something(Vector2 at) => plan.furniture.Exists(f => f.kind != "lamp post" && (f.at - at).magnitude < SeenWithin) || plan.areas.Exists(a => a.radius > 3f && (a.at - at).magnitude < a.radius + SeenWithin * 0.5f) || city.plots.all.Exists(o => !o.Home && (o.at - at).magnitude < SeenWithin + (o.wide + o.deep) * 0.35f) || city.plots.greens.Exists(o => (o.at - at).magnitude < SeenWithin + (o.wide + o.deep) * 0.35f);

    void SomethingAtEachEnd()
    {
        var p = Add("something at each street's end");
        foreach (var (at, reason) in city.streets.ends)
            if (reason != SideStreets.ToTheFields && !Something(at)) p.wrong.Add($"\"{reason}\" is said and nothing stands there: {Where(at)}");
        p.found = $"{city.streets.ends.Count - p.wrong.Count} of {city.streets.ends.Count}";
    }

    void SomethingAtEachCorner()
    {
        var p = Add("something at each corner");
        foreach (var c in city.streets.corners)
            if (c.reason != SideStreets.HallSeen && !Something(c.at)) p.wrong.Add($"\"{c.reason}\" is said and nothing stands there: {Where(c.at)}");
        p.found = $"{city.streets.corners.Count - p.wrong.Count} of {city.streets.corners.Count}";
    }

    void TradesFound()
    {
        var p = Add("room for every trade");
        foreach (string t in city.plots.without) p.wrong.Add($"no room for {t}");
        p.found = $"{level.Recipe.trades.Length - city.plots.without.Count} of {level.Recipe.trades.Length}";
    }

    bool InAHouse(Vector2 p, float past)
    {
        foreach (var h in city.plots.all)
        {
            if ((h.at - p).sqrMagnitude > (h.wide + h.deep) * (h.wide + h.deep)) continue;
            var type = level.Recipe.Theme.buildings.First(b => b.name == h.type);
            if (type.role == BuildingRole.Sacred || type.wades) continue;
            float wide = Mathf.Min(type.width, h.wide), deep = Mathf.Min(type.depth, h.deep);
            var off = p - (h.at + h.front * (h.deep - deep) * 0.5f);
            if (Mathf.Abs(Vector2.Dot(off, h.front)) < deep * 0.5f + past && Mathf.Abs(off.x * h.front.y - off.y * h.front.x) < wide * 0.5f + past) return true;
        }
        return false;
    }

    bool InAWall(Vector2 p, float past)
    {
        foreach (var r in level.runs)
            for (int k = 1; k < r.line.Count; k++)
                if (FreshLines.Off(p, new Vector2(r.line[k - 1].x, r.line[k - 1].z), new Vector2(r.line[k].x, r.line[k].z)) < past) return true;
        return false;
    }

    public bool Inside(Vector2 p) => InAHouse(p, -0.1f) || InAWall(p, WallThick);

    void NothingInAWall()
    {
        var p = Add("nothing standing inside a house or a wall");
        foreach (var f in plan.furniture)
            if (Inside(f.at)) p.wrong.Add($"a {f.kind} {Where(f.at)}");
        p.found = $"{plan.furniture.Count - p.wrong.Count} of {plan.furniture.Count} things stand free";
    }

    void DoorsReached()
    {
        var p = Add("doors walked to from the landing");
        var g = level.ground;
        int step = Mathf.Max(1, Mathf.RoundToInt(Foot / g.cell));
        var high = new float[g.v.Length];
        Array.Fill(high, float.NaN);
        foreach (var w in level.ways)
            for (int k = 1; k < w.line.Count; k++)
            {
                Vector2 a = w.Flat(k - 1), b = w.Flat(k);
                foreach (int c in Box(g, a, b, w.half + 0.2f))
                {
                    var at = g.At(c);
                    if (FreshLines.Off(at, a, b) > w.half + 0.2f) continue;
                    float share = Mathf.Clamp01(Vector2.Dot(at - a, b - a) / Mathf.Max(1e-4f, (b - a).sqrMagnitude)), y = Mathf.Lerp(w.line[k - 1].y, w.line[k].y, share);
                    if (float.IsNaN(high[c]) || Mathf.Abs(y - g.v[c]) < Mathf.Abs(high[c] - g.v[c])) high[c] = y;
                }
            }
        for (int c = 0; c < high.Length; c++)
            if (float.IsNaN(high[c])) high[c] = g.v[c] > 0.3f ? g.v[c] : float.NaN;
        foreach (var h in city.plots.all)
            foreach (int c in Box(g, h.at, h.at, Mathf.Max(h.wide, h.deep) * 0.5f))
                if (new SquareOblong(h.at, h.front, h.wide - 0.4f, h.deep - 0.4f).Off(g.At(c)) <= 0f) high[c] = float.NaN;
        var reached = new bool[high.Length];
        var open = new Queue<int>();
        foreach (int c in Box(g, level.courts[0].at, level.courts[0].at, 2f))
            if (!float.IsNaN(high[c]))
            {
                reached[c] = true;
                open.Enqueue(c);
            }
        while (open.Count > 0)
        {
            int c = open.Dequeue(), x = c % g.wide, y = c / g.wide;
            foreach (var (i, j) in new[] { (x + step, y), (x - step, y), (x, y + step), (x, y - step) })
            {
                if (i < 0 || j < 0 || i >= g.wide || j >= g.wide) continue;
                int o = j * g.wide + i;
                if (reached[o] || float.IsNaN(high[o]) || Mathf.Abs(high[o] - high[c]) > StepUp) continue;
                reached[o] = true;
                open.Enqueue(o);
            }
        }
        int doors = 0;
        foreach (var h in city.plots.all)
        {
            doors++;
            var door = h.at + h.front * (h.deep * 0.5f + 0.4f);
            if (!Box(g, door, door, DoorWithin).Any(c => reached[c] && (g.At(c) - door).magnitude < DoorWithin && Mathf.Abs(high[c] - h.y) < DoorStep)) p.wrong.Add($"nobody gets to the door of a {h.type} {Where(h.at)}");
        }
        p.found = $"{doors - p.wrong.Count} of {doors}";
    }

    static IEnumerable<int> Box(LandField g, Vector2 a, Vector2 b, float past)
    {
        int low = g.CellOf(Vector2.Min(a, b) - new Vector2(past, past)), high = g.CellOf(Vector2.Max(a, b) + new Vector2(past, past));
        for (int j = low / g.wide; j <= high / g.wide; j++)
            for (int i = low % g.wide; i <= high % g.wide; i++) yield return j * g.wide + i;
    }

    float Full()
    {
        float both = 0f, whole = 0f;
        foreach (var w in level.ways)
        {
            if (w.kind == CityStreetKind.Lane) continue;
            foreach (var at in FreshLines.Even(Enumerable.Range(0, w.line.Count).Select(k => w.Flat(k)).ToList(), FrontEvery))
            {
                if (city.districts.At(at)?.kind is not (Districts.Core or Districts.MarketPlace or Districts.Quay) || level.CourtAt(at) != null) continue;
                w.Nearest(at, out _, out int k, out _);
                var side = Levelled.Side(w, k, 1);
                whole++;
                if (Fronted(at, side, w.half) && Fronted(at, -side, w.half)) both++;
            }
        }
        return whole > 0f ? both / whole : 0f;
    }

    bool Fronted(Vector2 at, Vector2 side, float half)
    {
        for (float off = half + 0.5f; off <= half + 3.5f; off += 1f)
            foreach (var p in city.plots.all)
                if ((p.at - at).sqrMagnitude < 900f && new SquareOblong(p.at, p.front, p.wide, p.deep).Off(at + side * off) <= 1.5f) return true;
        return false;
    }
}
