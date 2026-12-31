using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Step 8 of a fresh city (#1792): work and life. What the planner found is told as the plain record every part of the game reads (CityPlan: streets, places, plots, what stands in the streets), with none of today's planner asked: the paving, the squares' rules, the houses, the walls and the people take it from there. Then what the days need: lamps where the next is always seen, a well, a trough, a tree or a bench at the corners given to them, nets and boats by the landing, wood and barrels in the lanes, fields and gardens on the good soil.
public sealed class FreshLife
{
    public const float Carry = 62f, QuayHalf = 4.2f, UnderTheBoards = 1.1f, PierPast = 14f, SquareSunk = 0.1f, StepsSunk = 0.38f, Tucked = 1f, SeatWithin = 0.35f, MooredOff = 0.9f, MooredEvery = 5f, JawHalf = 5.4f, JawHigh = 12f, CanoesCrowd = 42f, CanoesNear = 26f, EmptyShare = 0.5f, RailOff = 0.1f, RailEvery = 2.4f, DropWithin = 2.2f, DropFrom = 1.2f, LiftLeast = 60f, LiftIn = 0.4f, LiftFrom = 5f, TrunkRoom = 1.7f;

    static readonly float[] OneStep = { 2f }, FromAnEnd = { 2f, 1f, -1f, 3f, -2f, -3f, -4.5f, -6f };
    public readonly FreshPlots plots;
    public readonly Levelled level;
    public readonly CityPlan plan;
    readonly Districts districts;
    public readonly List<FreshLife> towns = new();
    CityRecipe Recipe => level.Recipe;

    public FreshLife(FreshPlots plots, string name, int seed)
    {
        this.plots = plots;
        level = plots.level;
        districts = plots.districts;
        var harbour = districts.read.harbour;
        var theme = CityRecipes.ThemeOf(Recipe);
        plan = new CityPlan
        {
            theme = theme, name = name, centre = districts.market, market = level.courts[1].at, marketRadius = level.courts[1].form?.Within ?? level.MarketRadius, marketForm = level.courts[1].form, radius = 260f, wind = districts.read.land.weatherFrom,
            quay = harbour.shore, seaward = harbour.seaward, quayEnd = harbour.shore + harbour.seaward * (harbour.deepOff + PierPast), housesWanted = plots.Houses, landShare = 1f,
        };
        (plan.wornEdges, plan.boarded) = (!Boarded, Boarded);
        (plan.rock, plan.hall) = (Recipe.ground.rock, Recipe.market.hall);
        (plan.floatingQuay, plan.lashed, plan.uncut) = (LashedGround.Ropes(Recipe), LashedGround.Ropes(Recipe), LashedGround.Of(Recipe));
        plan.pans.AddRange(plots.pans);
        if (plots.hard is { } hard) plan.hards.Add(new SquareOblong(hard.at, hard.front, hard.wide, hard.deep));
        foreach (var w in level.read.land.whales)
        {
            foreach (var r in w.ribs) plan.bones.Add((r.at, r.way, r.half, r.high, false));
            plan.bones.Add((w.At(1f), w.Way(1f), JawHalf, JawHigh, true));
        }
        if (level.walls != null) plan.planted.AddRange(level.walls.planted);
        plan.anchorage = plan.quayEnd + harbour.seaward * 40f;
        plan.materials = theme.own;
        plan.oldTrees.AddRange(level.read.living.trees.ConvertAll(t => new Vector3(t.at.x, t.at.y, t.stem * TrunkRoom)));
        Streets();
        Places();
        SunkSquares.Of(level, plan);
        Greens();
        foreach (var p in plots.all) plan.plots.Add(PlotOf(p));
        foreach (var d in districts.all) plan.quarters.Add(new CityQuarter { name = d.kind, kind = QuarterOf(d.kind), at = d.at });
        if (plan.lashed) FloatingYard.Moor(plan);
        (plan.above, plan.people) = (StemsAbove.Laid(level, plots.all), CityPlans.Households(plan, seed));
        plan.quayLandings.Add(plan.quay);
        MarketStood.In(this);
        Lamps();
        AtTheCorners();
        WaterForAll();
        if (level.Inland) CityTowns.AtItsReason(this);
        else ByTheWater();
        ByTheHouses();
        AtThePans();
        OverTheDrop();
        if (Boarded)
        {
            Moored();
            InTheChannels();
        }
    }

    bool Boarded => Recipe.ground.by == LevelledBy.Boards;

    Vector3 AsStood(Vector3 p) => Boarded ? new Vector3(p.x, AsStood(new Vector2(p.x, p.z), p.y), p.z) : p;

    float AsStood(Vector2 p, float y) => Boarded ? BoardedGround.Down(level.read.land.bed, p, Recipe.ground.boardsHigh) : y;

    static string QuarterOf(string kind) => kind switch { Districts.MarketPlace => "Market", Districts.Quay => "Quay", Districts.Works or Districts.Poor => "Yards", Districts.Great or Districts.Upper => "Hill", Districts.Gardens => "Fields", _ => "Rows" };

    void Streets()
    {
        foreach (var w in level.ways)
        {
            int from = 0;
            foreach (var (first, last) in Over(w))
            {
                if (first > from) Street(w, from, first);
                Street(w, first, last, true);
                from = last;
            }
            if (from < w.line.Count - 1) Street(w, from, w.line.Count - 1);
        }
    }

    IEnumerable<(int first, int last)> Over(FreshWay w)
    {
        int first = -1;
        for (int k = 0; k < w.line.Count; k++)
        {
            bool on = level.main.bridges.Exists(b => (b.on == w || w.Within((b.from + b.to) * 0.5f, 4f)) && (w.Flat(k) - (b.from + b.to) * 0.5f).magnitude < (b.to - b.from).magnitude * 0.5f + 2f);
            if (on && first < 0) first = Mathf.Max(0, k - 1);
            if (on || first < 0) continue;
            if (k - first >= 2) yield return (first, k);
            first = -1;
        }
    }

    bool OnBroadSteps(Vector2 p) => level.courts.Exists(c => c.form != null && c.form.tread > 0f && c.Off(p) < -0.5f);

    void Street(FreshWay w, int from, int to, bool bridge = false)
    {
        for (int k = from; k <= to; k++)
        {
            if (!OnBroadSteps(w.Flat(k))) continue;
            int on = k;
            while (on < to && OnBroadSteps(w.Flat(on + 1))) on++;
            if (k > from) Street(w, from, k - 1, bridge);
            if (on < to) Street(w, on + 1, to, bridge);
            return;
        }
        if (to - from < 1) return;
        var way = new Way { kind = bridge ? WayKind.Bridge : w.rank == RoadRank.Major ? WayKind.MainStreet : w.rank == RoadRank.Minor ? WayKind.Street : WayKind.Path, halfWidth = w.half, grade = 1f, laid = true };
        for (int k = from; k <= to; k++) way.points.Add(AsStood(w.line[k]));
        if (!bridge && from == 0) Trimmed(w, way.points, true);
        if (!bridge && to == w.line.Count - 1) Trimmed(w, way.points, false);
        way.Seal();
        plan.streets.Add(new CityStreet { name = w.name, kind = bridge ? CityStreetKind.Bridge : w.kind == CityStreetKind.Lane ? CityStreetKind.Lane : w.main ? CityStreetKind.Main : CityStreetKind.Street, rank = w.rank, way = way, main = w.main, level = !bridge });
    }

    void Trimmed(FreshWay w, List<Vector3> points, bool first)
    {
        Vector2 Flat(Vector3 p) => new(p.x, p.z);
        int end = first ? 0 : points.Count - 1;
        FreshWay on = null;
        foreach (var o in level.ways)
            if (o != w && o.half >= w.half && (o.Flat(0) - Flat(points[end])).magnitude > o.half + 1f && (o.Flat(o.line.Count - 1) - Flat(points[end])).magnitude > o.half + 1f && (on == null || o.half > on.half) && o.Within(Flat(points[end]), 1.2f) && o.Nearest(Flat(points[first ? 1 : points.Count - 2]), out _) > 1.2f) on = o;
        if (on == null) return;
        float to = on.half - Tucked;
        while (points.Count > 2 && on.Within(Flat(points[first ? 1 : points.Count - 2]), to)) points.RemoveAt(first ? 0 : points.Count - 1);
        end = first ? 0 : points.Count - 1;
        Vector3 a = points[end], b = points[first ? 1 : points.Count - 2];
        for (float t = 0f; t < 0.9f; t += 0.05f)
        {
            points[end] = Vector3.Lerp(a, b, t);
            if (on.Nearest(Flat(points[end]), out _) >= to) return;
        }
    }

    void Places()
    {
        foreach (var c in level.courts)
            plan.areas.Add(new CityArea { kind = c.kind == "market" ? CityYard.Square : CityPlaces.Kind, name = c.kind == "market" ? null : c.name, at = c.at, radius = c.radius, form = Stood(c.form), front = c.form != null ? c.form.Across : Vector2.up, width = c.radius * 2f, depth = c.radius * 2f, top = level.FarOff(c) ? float.NegativeInfinity : AsStood(c.at, c.y), whole = true, use = c.kind == "market" ? null : c.kind == Levelled.UnderATree ? CityPlaces.Yard : CityPlaces.Sarsen });
        foreach (var c in plots.streets.corners)
            if (SideStreets.Square(c)) plan.areas.Add(new CityArea { kind = CityPlaces.Kind, name = $"{c.ways[0].name} corner", at = c.at, radius = SideStreets.CornerRound, width = SideStreets.CornerRound * 2f, depth = SideStreets.CornerRound * 2f, top = AsStood(c.at, c.y), whole = true, use = c.reason == "well" ? CityPlaces.Well : CityPlaces.Yard });
    }

    SquareForm Stood(SquareForm f)
    {
        if (f != null && Boarded) f.y = AsStood(f.at, f.y);
        return f;
    }

    void Greens()
    {
        foreach (var g in plots.greens) plan.areas.Add(new CityArea { kind = CityOpen.Green, at = g.at, front = g.front, width = g.wide, depth = g.deep, plots = 3 });
    }

    CityPlot PlotOf(FreshPlot p)
    {
        var type = CityRecipes.TypeOf(plan.theme, p.type);
        var o = new CityPlot { type = type, zone = type.zone, at = p.at, front = p.front, width = p.wide, depth = p.deep, floor = AsStood(p.at, p.y), onBoards = Boarded, onPoles = LashedGround.Ropes(Recipe), underACap = level.stems.Count > 0, quarter = p.district?.kind, street = p.on == null ? null : plan.streets.Find(s => s.name == p.on.name && s.kind != CityStreetKind.Bridge), standing = p.district?.kind switch { Districts.Upper or Districts.Great => Standing.High, Districts.Poor or Districts.Works => Standing.Low, _ => Standing.Middle }, name = p.type };
        if (p.role == BuildingRole.Great) plan.great = o;
        return o;
    }

    public bool Put(string kind, Vector2 at, Vector2 facing, Vector2 along)
    {
        if (!CityClear.Stand(plan, at, along, out var stood) || level.ground[stood] < 0.6f || level.read.land.whales.Exists(w => w.OnAFoot(stood, 0.5f)) || level.InAWall(stood, Levelled.WallThick) || Recipe.ground.rock && !StairLandings.OnALedge(level, stood)) return false;
        plan.furniture.Add(new CityThing { kind = kind, at = stood, facing = facing });
        return true;
    }

    bool SitsFree(Vector2 at) => level.read.land.left == null || !level.InAWall(at, Levelled.WallThick) && !plan.plots.Exists(h => new SquareOblong(h.at, h.front, h.width, h.depth).Off(at) < 0.1f);

    static float U(Vector2 at, int salt) => Seeded.Unit(1794, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f), salt);

    void Lamps()
    {
        foreach (var w in level.ways.OrderBy(w => w.main ? 0 : 1))
        {
            float every = w.main ? Recipe.evening.lampMain : Recipe.evening.lampSide, gone = every * 0.5f;
            int side = 0;
            for (int k = 1; k < w.line.Count; k++)
            {
                gone += (w.Flat(k) - w.Flat(k - 1)).magnitude;
                if (gone < every || w.outward && districts.At(w.Flat(k)) == null) continue;
                var way = Levelled.Side(w, k, side);
                var at = w.Flat(k) + way * (w.half + 0.45f);
                if (plan.furniture.Exists(f => f.kind == "lamp post" && (f.at - at).magnitude < every * 0.7f)) continue;
                if (!Put("lamp post", at, -way, new Vector2(way.y, -way.x))) continue;
                side = 1 - side;
                gone = 0f;
            }
        }
    }

    void AtTheCorners()
    {
        foreach (var c in plots.streets.corners)
        {
            var way = new Vector2(Mathf.Cos(c.at.x), Mathf.Sin(c.at.x));
            if (c.reason == "well") Put("well-head", c.at + way * 2.2f, way, way);
            if (c.reason is SideStreets.HallSeen or "bench") Seat(c, (districts.great - c.at).normalized);
            if (c.reason == "shrine") Put(Recipe.things.shrine, c.at + way * 3f, way, way);
        }
        foreach (var (at, reason) in plots.streets.ends.Where(e => e.reason != SideStreets.ToTheFields))
        {
            var to = reason == "a seat and the view" ? -level.read.smooth.Uphill(at, 8f).normalized : (at - districts.market).normalized;
            foreach (float off in Recipe.ground.rock || plots.streets.leftOut > 0 ? FromAnEnd : OneStep)
                if (Put(reason == "a yard with a well" ? "well-head" : "bench", at + to * off, to, new Vector2(to.y, -to.x))) break;
        }
    }

    void Seat(FreshCorner c, Vector2 to)
    {
        foreach (float turn in new[] { 0f, 45f, -45f, 90f, -90f, 135f, -135f, 180f })
        {
            float a = turn * Mathf.Deg2Rad;
            var way = new Vector2(to.x * Mathf.Cos(a) - to.y * Mathf.Sin(a), to.x * Mathf.Sin(a) + to.y * Mathf.Cos(a));
            if (Mathf.Abs(level.ground[c.at - way * 3.6f] - c.y) < (plan.uncut ? LashedGround.SeatWithin : SeatWithin) && Put("bench", c.at - way * 3.6f, way, new Vector2(way.y, -way.x))) return;
        }
    }

    void WaterForAll()
    {
        foreach (var p in plots.all)
        {
            if (!p.Home || plan.areas.Exists(a => a.kind != CityOpen.Green && (a.at - p.at).magnitude < Carry) || plan.furniture.Exists(f => f.kind == "well-head" && (f.at - p.at).magnitude < Carry)) continue;
            var side = new Vector2(p.front.y, -p.front.x);
            foreach (float along in new[] { 0f, 8f, -8f, 14f, -14f })
                if (Put("well-head", p.at + p.front * (p.deep * 0.5f + p.on.half * 2f + 2.2f) + side * along, -p.front, side)) break;
        }
    }

    void ByTheWater()
    {
        if (!Boarded && !plan.lashed) PierLamps.Stand(plan);
        var (along, kinds) = (new Vector2(plan.seaward.y, -plan.seaward.x), Recipe.things.shore);
        for (int k = 0; k < 12; k++)
        {
            float off = (k / 2 + 1) * 7.5f * (k % 2 == 0 ? 1f : -1f);
            var at = plan.quay + along * off;
            for (float back = -6f; back < 24f; back += 1f)
                if (level.ground[at - plan.seaward * back] is > 0.7f and < 2.4f)
                {
                    Put(kinds[k % kinds.Length], at - plan.seaward * back, plan.seaward, along);
                    break;
                }
        }
    }

    void AtThePans()
    {
        for (int k = 0; k < plots.panWork.Count; k++)
            foreach (var (kind, at, facing, along) in plots.panWork[k].Things(Recipe.things.pans, k)) Put(kind, at, facing, along);
    }

    void OverTheDrop()
    {
        if (Recipe.things.edge == null && Recipe.things.end == null) return;
        foreach (var w in level.ways)
        {
            if (!w.terrace && !w.main) continue;
            float next = RailEvery, gone = 0f;
            for (int k = 1; k < w.line.Count; k++)
            {
                Vector2 a = w.Flat(k - 1), way = w.Flat(k) - a;
                float far = way.magnitude;
                for (; next <= gone + far && far > 0f; next += RailEvery) AtTheEdge(w, a + way * ((next - gone) / far), way / far, next);
                gone += far;
            }
        }
    }

    void AtTheEdge(FreshWay w, Vector2 on, Vector2 way, float along)
    {
        foreach (int hand in new[] { -1, 1 })
        {
            var side = new Vector2(way.y, -way.x) * hand;
            var at = on + side * (w.half + RailOff);
            if (level.ground[at] - level.ground[at + side * DropWithin] < DropFrom) continue;
            float fromAnEnd = Mathf.Min(along, w.Length - along);
            bool lift = Recipe.things.end != null && w.terrace && w.Length > LiftLeast && fromAnEnd >= LiftFrom && fromAnEnd < LiftFrom + RailEvery;
            if (lift && Put(Recipe.things.end, on + side * (w.half - LiftIn), side, way)) continue;
            if (Recipe.things.edge != null) Put(Recipe.things.edge, at, -side, way);
        }
    }

    string Afloat(Vector2 at) => Recipe.things.empty != null && U(at, 4) < EmptyShare ? Recipe.things.empty : Recipe.things.afloat;

    void Moored()
    {
        var c = level.courts[1];
        if (c.form != null)
        {
            foreach (var (on, outward, from, left) in c.form.AlongTheRim(MooredEvery))
                if (from > 1f && left > 1f) Put(Afloat(on + outward * MooredOff), on + outward * MooredOff, -outward, new Vector2(outward.y, -outward.x));
            foreach (var (way, half, along, far) in new[] { (c.form.Across, c.form.poolWide, c.form.axis, c.form.poolLong), (-c.form.Across, c.form.poolWide, c.form.axis, c.form.poolLong) })
                for (float t = -far * 0.5f + 3f; t <= far * 0.5f - 3f; t += MooredEvery) Put(Afloat(c.at + way * (half * 0.5f - MooredOff) + along * t), c.at + way * (half * 0.5f - MooredOff) + along * t, way, along);
            return;
        }
        float round = c.radius + MooredOff;
        int many = Mathf.FloorToInt(round * Mathf.PI * 2f / MooredEvery);
        for (int k = 0; k < many; k++)
        {
            float a = k * Mathf.PI * 2f / many;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            Put(Afloat(c.at + way * round), c.at + way * round, -way, new Vector2(way.y, -way.x));
        }
    }

    void InTheChannels()
    {
        foreach (var c in level.read.land.flats.creeks)
            for (int k = 2; k < c.line.Count - 1; k += 2)
            {
                var way = (c.line[k + 1] - c.line[k - 1]).normalized;
                var at = c.line[k] + new Vector2(way.y, -way.x) * (c.half[k] * (k % 4 == 0 ? 0.6f : -0.6f));
                float market = (at - districts.market).magnitude, near = market < CanoesCrowd ? 0f : plots.all.Min(p => (p.at - at).magnitude);
                if (near < CanoesNear && U(at, 3) < (market < CanoesCrowd ? 0.9f : 0.45f)) Put(Afloat(at), at, new Vector2(way.y, -way.x), way);
            }
    }

    void ByTheHouses()
    {
        string[] poor = Recipe.things.poor, rest = Recipe.things.doors;
        foreach (var p in plots.all)
        {
            if (!p.Home || U(p.at, 1) > 0.42f) continue;
            var side = new Vector2(p.front.y, -p.front.x);
            var kinds = p.role == BuildingRole.PoorHouse ? poor : rest;
            string kind = kinds[(int)(U(p.at, 2) * kinds.Length) % kinds.Length];
            Put(kind, p.at + p.front * (p.deep * 0.5f + 0.5f) + side * (p.wide * 0.32f), p.front, side);
        }
        foreach (var p in plots.all)
            if (p.type == "inn")
                for (int k = 0; k < 3; k++)
                {
                    var side = new Vector2(p.front.y, -p.front.x);
                    if (!Put("inn table", p.at + p.front * (p.deep * 0.5f + 2f) + side * ((k - 1) * 3f), p.front, side)) continue;
                    var stood = plan.furniture[^1].at;
                    foreach (float off in new[] { 0.75f, -0.75f }) if (SitsFree(stood + p.front * off)) plan.furniture.Add(new CityThing { kind = "inn bench", at = stood + p.front * off, facing = off > 0f ? -p.front : p.front });
                }
    }

    bool Moved(Vector2 p) => level.ground.Holds(p) && Mathf.Abs(level.ground[p] - (level.main.districts.read.town?.under ?? level.read.land.worn)[p]) > LevelledTiles.Touch;

    public float Ground(Vector2 p)
    {
        if (Boarded) return level.read.land.bed[p];
        for (int k = towns.Count - 1; k >= 0; k--)
            if (towns[k].Moved(p)) return towns[k].Ground(p);
        if (!level.ground.Holds(p)) return DikeGrid.Of(Recipe) ? level.read.land.bed[p] : level.read.land.worn[p];
        float h = level.ground[p];
        var off = p - plan.quay;
        float along = Vector2.Dot(off, plan.seaward);
        if (!level.Inland && along > 0.4f && along < (plan.quayEnd - plan.quay).magnitude && Mathf.Abs(off.x * plan.seaward.y - off.y * plan.seaward.x) < QuayHalf) return Mathf.Min(h, UnderTheBoards);
        foreach (var c in level.courts)
            if (c.sunk && c.Holds(p, 0.2f) && !LashedGround.Of(Recipe)) return h - (c.form is { tread: > 0f } ? StepsSunk : SquareSunk);
        return h;
    }

    public void Give(IslandShape shape)
    {
        shape.given = Ground;
        shape.beds.Clear();
        (shape.beds.byTheMetre, shape.beds.planned) = (CityFloors.On, true);
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || LashedGround.Of(Recipe)) continue;
            var b = new StreetBed { half = s.way.halfWidth, street = s, under = CityFloors.On ? StreetBeds.UnderFlags : StreetBeds.DrawnUnder };
            b.path.AddRange(s.way.points);
            b.before.AddRange(b.path);
            b.stands = b.path.ConvertAll(_ => 0f).ToArray();
            shape.beds.Add(b);
            for (int side = 0; side < 2; side++)
            {
                b.walls[side] = new float[Mathf.CeilToInt(b.Length / EarthRuns.Every) + 1];
                System.Array.Fill(b.walls[side], 1f);
            }
        }
        shape.givenWet = p => level.read.land.worn.Holds(p) && level.read.toStream[p] < 0.8f && level.read.overStream[p] < 1f;
        if (plan.streets.Count == 0) throw new System.InvalidOperationException("no street could be laid on this island");
        foreach (var r in level.runs.Concat(towns.SelectMany(t => t.level.runs)))
        {
            var mid = r.line[r.line.Count / 2];
            r.of = plan.streets.OrderBy(s => s.level ? 0 : 1).ThenBy(s => s.way.Nearest(new Vector2(mid.x, mid.z), out _)).First();
            shape.beds.Ran(r);
        }
        plan.wall = CityTowns.Without(plan, towns, () => CityWalls.Lay(shape, plan));
        shape.fields.AddRange(districts.FieldsRound(plan, shape.recipe.seed));
    }
}
