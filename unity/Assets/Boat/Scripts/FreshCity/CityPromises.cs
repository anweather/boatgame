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
    public const string ToAbove = "decks, rooms and the gallery walked to from the landing", IntoTheAir = "nowhere above that one walks off into the air";
    public const float DoorGap = 1.2f, DoorStep = 0.8f, SeenWithin = 9f, CartMost = StreetGrades.StepsFrom + 0.01f, StairMost = 0.8f, Fifth = 0.2f, HomesLeast = 0.75f, FrontEvery = 3f, BoatOff = 300f, BoatEye = 2.4f, RoofHigh = 5f, HungLeast = 0.8f;
    public const int GalleriesLeast = 5, StairsLeast = 3, MostSaid = 12;

    public readonly FreshCity city;
    public readonly List<CityPromise> all = new();
    public readonly float full, seen;
    public float climbs;
    readonly Levelled level;
    readonly CityPlan plan;
    readonly CityTheme theme;

    public CityPromises(FreshCity city, IReadOnlyCollection<string> refusedBy = null)
    {
        this.city = city;
        level = city.level;
        plan = city.Plan;
        theme = plan.theme;
        Homes();
        AtTheirStreets();
        NotTooSteep();
        OnePiece();
        SomethingAtEachEnd();
        SomethingAtEachCorner();
        DoorsReached();
        NothingInAWall();
        TradesFound();
        bool refused = refusedBy != null && all.Exists(p => !p.Kept && refusedBy.Contains(p.name));
        if (plan.above != null && !refused) Above();
        if (level.walls != null) all.Add(new CityPromise { name = $"walls over {SteppedWalls.Highest:0} m stepped back", found = $"{level.walls.tall:0} m stand higher, of {level.WallMetres(false) + level.WallMetres(true):0} m" });
        if (SeaFace.Is(city.land.shape.recipe)) Hung();
        full = Full();
        seen = SeenFromTheSea();
        if (city.read.town is { } site) all.Add(new CityPromise { name = "a reason of its own", found = $"{site.found}, {(site.thing - city.districts.market).magnitude:0} m from its market; {site.fromTheCity:0} m from the city's, on the road from there" });
        else all.Add(new CityPromise { name = "houses seen from a boat 300 m out", found = $"{Percent(seen)}, over {Mathf.RoundToInt(climbs)} m of height" });
        all.Add(new CityPromise { name = level.Recipe.ground.rows == RowsOn.Uphill ? "streets of the core with houses along them" : "streets of the core with houses on both sides", found = Percent(full) });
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
        int rooms = plan.above?.rooms.Count ?? 0, wanted = level.Recipe.Homes + (plan.above != null ? level.Recipe.above.rooms : 0), found = city.plots.Houses + rooms;
        p.found = $"{found} of {wanted}{(rooms > 0 ? $", {rooms} of them rooms under the caps" : "")}";
        if (found < wanted * HomesLeast) p.wrong.Add("too few homes find ground: let people build steeper, or terraces lie closer");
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
            if (Mathf.Abs(h.y - y) > LashedGround.StepOf(level.Recipe, DoorStep)) p.wrong.Add($"a {h.type} stands {Mathf.Abs(h.y - y):0.0} m {(h.y > y ? "over" : "under")} its street {Where(h.at)}");
        }
        p.found = $"{homes - p.wrong.Count} of {homes}";
    }

    void NotTooSteep()
    {
        var p = Add("streets no steeper than who goes there can take");
        float steepest = 0f, stairs = 0f, fifth = 0f;
        foreach (var w in level.ways)
        {
            bool cart = w.kind != CityStreetKind.Lane && !w.stair && !LashedGround.Of(level.Recipe);
            float most = cart ? CartMost : StairMost, worst = 0f;
            var at = Vector2.zero;
            for (int k = 1; k < w.line.Count; k++)
            {
                float run = (w.Flat(k) - w.Flat(k - 1)).magnitude, grade = Mathf.Abs(w.line[k].y - w.line[k - 1].y) / Mathf.Max(0.05f, run);
                if (grade > StreetGrades.StepsFrom) stairs += run;
                if (cart && grade > Fifth) fifth += run;
                if (grade > worst) (worst, at) = (grade, w.Flat(k));
            }
            steepest = Mathf.Max(steepest, worst);
            if (worst > most) p.wrong.Add($"{w.name} climbs {worst * 100f:0} in 100, more than {(cart ? "a cart" : "a stair")} can: {Where(at)}");
        }
        p.found = $"the steepest {steepest * 100f:0} in 100; {stairs:0} m of steps and {fifth:0} m of cart way over 1 in 5, of {level.ways.Sum(w => w.Length):0} m";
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
            var type = CityRecipes.TypeOf(theme, h.type);
            if (type.role == BuildingRole.Sacred || type.wades) continue;
            float wide = Mathf.Min(type.width, h.wide), deep = Mathf.Min(type.depth, h.deep);
            var off = p - (h.at + h.front * (h.deep - deep) * 0.5f);
            if (Mathf.Abs(Vector2.Dot(off, h.front)) < deep * 0.5f + past && Mathf.Abs(off.x * h.front.y - off.y * h.front.x) < wide * 0.5f + past) return true;
        }
        return false;
    }

    public bool Inside(Vector2 p) => InAHouse(p, -0.1f) || level.InAWall(p, Levelled.WallThick);

    void NothingInAWall()
    {
        var p = Add("nothing standing inside a house or a wall");
        foreach (var f in plan.furniture)
            if (Inside(f.at)) p.wrong.Add($"a {f.kind} {Where(f.at)}");
        p.found = $"{plan.furniture.Count - p.wrong.Count} of {plan.furniture.Count} things stand free";
    }

    void Hung()
    {
        var hung = new HungInTheFace(city);
        var p = Add("homes hung in the face");
        p.found = $"{Percent(hung.high)} over {HungInTheFace.Foot:0} m, from {hung.lowest:0} to {hung.highest:0} m; {hung.galleries} galleries one over another; {Percent(hung.bare)} of the face between them bare rock";
        if (hung.high < HungLeast) p.wrong.Add($"only {Percent(hung.high)} of the homes hang higher than {HungInTheFace.Foot:0} m");
        if (hung.galleries < GalleriesLeast) p.wrong.Add($"only {hung.galleries} galleries lie one over another before the landing");
    }

    void Above()
    {
        var c = plan.above;
        var walked = new AboveWalked(c, level, city.plots);
        int decks = c.Decks().Count(), stairs = c.Decks().Count(c.Stair);
        var reached = Add(ToAbove);
        foreach (string s in walked.unreached) reached.wrong.Add(s);
        reached.found = $"{decks} decks, {c.rooms.Count} rooms and the queen's gallery, by {stairs} stairs and {c.spans.Count} bridges, {walked.cells * AboveWalked.Cell * AboveWalked.Cell:0} m2 trodden above the ground";
        var falls = Add(IntoTheAir);
        foreach (var (at, drop) in walked.falls.Take(MostSaid)) falls.wrong.Add($"one falls {drop:0.0} m {Where(new Vector2(at.x, at.z))} at {at.x:0.0}, {at.y:0.0}, {at.z:0.0}");
        falls.found = walked.falls.Count == 0 ? "none" : $"{walked.falls.Count} places";
        var ends = Add("two ways off every deck");
        foreach (int k in c.Decks())
            if (c.Ways(k).Length + (c.Stair(k) ? 1 : 0) < (k == CityAbove.Queen ? 1 : 2)) ends.wrong.Add($"{(k == CityAbove.Queen ? "the queen's deck" : c.caps[k].name + "'s deck")} has one way off it");
        if (stairs < StairsLeast) ends.wrong.Add($"only {stairs} stairs go up");
        ends.found = $"{decks - ends.wrong.Count} of {decks}";
    }

    void DoorsReached()
    {
        var p = Add("doors walked to from the landing");
        var walked = new CityWalked(level, city.plots);
        foreach (var h in city.plots.all)
            if (!walked.ToTheDoor(h)) p.wrong.Add($"nobody gets to the door of a {h.type} {Where(h.at)}");
        p.found = $"{city.plots.all.Count - p.wrong.Count} of {city.plots.all.Count}";
    }

    float SeenFromTheSea()
    {
        var d = city.districts;
        var land = city.land.bed;
        var boat = d.quay + d.seaward * BoatOff;
        int seen = 0;
        var heights = new List<float>();
        foreach (var h in city.plots.all)
        {
            float far = (h.at - boat).magnitude, top = Mathf.Max(h.y, 0f) + RoofHigh;
            bool clear = true;
            for (float off = 20f; off < far - 10f && clear; off += 8f) clear = land[Vector2.Lerp(boat, h.at, off / far)] < Mathf.Lerp(BoatEye, top, off / far);
            if (!clear) continue;
            seen++;
            heights.Add(h.y);
        }
        heights.Sort();
        climbs = heights.Count > 4 ? heights[heights.Count * 19 / 20] - heights[heights.Count / 20] : 0f;
        return seen / Mathf.Max(1f, city.plots.all.Count);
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
                bool one = Fronted(at, side, w.half), other = Fronted(at, -side, w.half);
                if (one && other || (one || other) && level.Recipe.ground.rows == RowsOn.Uphill) both++;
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
