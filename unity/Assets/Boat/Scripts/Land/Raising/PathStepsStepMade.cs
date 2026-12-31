using System;
using System.Collections.Generic;
using UnityEngine;

// The steps of what lies there on an island's own paths (704, -steps-of-what-lies), the half the core holds: every path of it that climbs is cut into flights (PathFlights), each made of what the ground round it gives (StepsPlace: how rocky, how sandy, how near the beach, what grows), laid on the island's own grid of heights, which stays as it was. Only the ground's fine skin is lowered under them, in the grid's cells they lie in, so nothing beside them moves. What is seen is made by StepsShapes in two forms, near and afar: the trodden earth in the land's own corners, the stone and wood in the steps' own. Raising it is PathStepsStep.cs.
public sealed partial class PathStepsStep : RaisingStep
{
    public const float NearTo = 22f, SeenTo = 190f, ThingsTo = 85f, FromWorked = 2.4f, FromShore = 1.1f, Reach = 3.4f, SquaredShare = 0.62f, WornEvery = 0.6f, WornBeside = 0.42f, LedgesLeaves = 2.2f;
    public static readonly float[] From = { NearTo };

    public sealed class Flight
    {
        public PathFlight of;
        public StepsPlace place;
        public StepStuff stuff;
        public StepsLaid laid;
        public Vector2 low, high;
        public float leaves;
        public bool onRock, dug;

        public bool Near(Vector2 local, float past) => local.x > low.x - past && local.y > low.y - past && local.x < high.x + past && local.y < high.y + past;
    }

    public sealed class Form
    {
        public Vector3[] verts, normals;
        public Color[] colors;
        public Vector4[] looks, overs, tints, tells;
        public Vector2[] grains;
        public int[] tris;
    }

    public sealed class Piece
    {
        public LandLevels square;
        public Form[] earth, things;
    }

    public sealed partial class Made
    {
        public List<Flight> flights = new();
        public List<Piece> pieces;
        internal Func<int, int, bool> kept;
    }

    public override int MakeOrder => 61;
    public override int RaiseOrder => 21;

    public static Func<Vector2, float> UnderOf(RaisedIsland island)
    {
        var flights = island.Of<Made>().flights;
        return flights.Count == 0 ? null : local => Under(flights, local);
    }

    public static List<WornPath> Worn(RaisedIsland island, List<WornPath> paths)
    {
        foreach (var f in island.Of<Made>().flights)
        {
            var own = new WornPath { wear = f.of.path.wear, ground = f.of.path.ground, seed = f.of.path.seed };
            foreach (var s in f.laid.stretches)
                for (float along = s.from; along < s.to; along += WornEvery)
                {
                    own.line.Add(f.laid.Point(along) + island.plan.centre);
                    own.halfWide.Add(Mathf.Min(f.laid.HalfAt(along) + WornBeside, PathNear.MostHalfWide));
                }
            if (own.line.Count > 1) paths.Add(own);
        }
        return paths;
    }

    public static List<Vector2> KeptClear(RaisedIsland island)
    {
        var flights = island.Of<Made>().flights;
        if (flights.Count == 0) return island.standing;
        var clear = new List<Vector2>(island.standing);
        foreach (var f in flights)
            for (int k = 0; k < f.of.path.line.Count; k += 4) clear.Add(f.of.path.line[k]);
        if (LedgesGround.In(island.plan.made) is { } ledges) clear.AddRange(ledges.Within(4f, 13f));
        return clear;
    }

    static float Under(List<Flight> flights, Vector2 local)
    {
        float most = 0f;
        foreach (var f in flights)
            if (!f.dug && f.Near(local, 0f)) most = Mathf.Max(most, f.laid.Under(local));
        return most;
    }

    public static List<FineArea> Plan(RaisedIsland island, List<FineArea> areas)
    {
        var ledges = LedgesGround.In(island.plan.made);
        if (!IslandWorld.Current.PathSteps && ledges == null) return areas;
        var (plan, g) = (island.plan, island.Of<Made>());
        var paths = plan.WornPaths();
        if (paths.Count == 0) return areas;
        var worked = areas == null ? new List<FineArea>() : new List<FineArea>(areas);
        var broken = BrokenCliffsStep.Hole(island);
        var ground = GridOf(island);
        bool Free(Vector2 local)
        {
            var world = plan.centre + local;
            if (ground(local) < FromShore || broken != null && Broken(broken, island, local)) return false;
            if (IslandPlan.VillageStandsOn != null && IslandPlan.VillageStandsOn(plan, world)) return false;
            if (plan.made != null && plan.made.GroundAt(local) is MadeLook.River or MadeLook.Lake or MadeLook.Sea) return false;
            foreach (var a in worked) if (a.Outside(world) < FromWorked + island.step) return false;
            return true;
        }
        foreach (var path in paths)
        {
            if (path.maker == LedgesGround.Maker || !IslandWorld.Current.PathSteps) continue;
            var own = new WornPath { wear = path.wear, ground = path.ground, seed = path.seed, maker = path.seed };
            for (int k = 0; k < path.line.Count; k++) own.line.Add(path.line[k] - plan.centre);
            own.halfWide.AddRange(path.halfWide);
            foreach (var flight in PathFlights.Of(own, ground, Free))
                if (Of(island, flight, ground) is { } laid) g.flights.Add(laid);
        }
        if (RiverGround.In(plan.made)?.land.great is { } great)
            for (int k = 0; k < great.Laid.Count; k++) g.flights.Add(Bounded(new Flight { of = great.Flights[k], onRock = true, dug = true, stuff = StepStuff.Slabs, laid = great.Laid[k], leaves = 0.1f, place = new StepsPlace { ground = PathGround.Rock, bareRock = 1f, ledges = 1f, fromBeach = 100f } }));
        if (ledges != null) g.flights.Add(OfTheLedges(plan, ledges));
        if (g.flights.Count == 0) return areas;
        areas ??= new List<FineArea>();
        g.kept = Cells(island, g.flights, areas);
        return areas;
    }

    static Func<Vector2, float> GridOf(RaisedIsland island)
    {
        var (heights, n, step, half) = (island.heights, island.n, island.step, island.plan.half);
        return local => IslandRocks.GroundAt(heights, n, step, half, local);
    }

    static bool Broken(Func<int, int, bool> broken, RaisedIsland island, Vector2 local)
    {
        int i = Mathf.FloorToInt((local.x + island.plan.half) / island.step), j = Mathf.FloorToInt((local.y + island.plan.half) / island.step);
        for (int k = 0; k < 9; k++)
        {
            int a = i + k % 3 - 1, b = j + k / 3 - 1;
            if (a >= 0 && b >= 0 && a < island.n - 1 && b < island.n - 1 && broken(a, b)) return true;
        }
        return false;
    }

    static Flight Of(RaisedIsland island, PathFlight flight, Func<Vector2, float> ground)
    {
        var place = PlaceOf(island, flight, ground);
        var stuff = place.Chosen();
        float age = Mathf.Lerp(0.35f, 0.85f, Seeded.Unit(flight.path.seed, 7041, 1)), used = Mathf.Clamp01(flight.path.wear * 0.85f);
        var laid = new StepsLaid(flight.path, ground, stuff, age, used, PathFlights.Steep * 0.8f, PathFlights.LedIn);
        if (laid.steps.Count < 3) return null;
        return Bounded(new Flight { of = flight, place = place, stuff = stuff, laid = laid, leaves = Mathf.Clamp01(0.15f + place.wood) * (stuff == StepStuff.Drift ? 0.2f : 1f) });
    }

    static Flight OfTheLedges(IslandPlan plan, LedgesGround ledges)
    {
        float wood = StepsPaint.WoodOn(plan);
        var stuff = wood > 0.5f ? StepStuff.Squared : StepStuff.Slabs;
        var way = ledges.Way(plan.seed);
        var laid = new StepsLaid(way, ledges.Stands, stuff, 0.6f, 0.7f);
        return Bounded(new Flight { of = new PathFlight { path = way, to = laid.length, climbs = laid.Rises(laid.length) - laid.Rises(0f), up = 1, middle = laid.Point(laid.length * 0.5f) }, onRock = true, stuff = stuff, laid = laid, leaves = LedgesLeaves * Mathf.Clamp01(0.35f + wood), place = new StepsPlace { ground = PathGround.ForestFloor, wood = wood, ledges = 1f, fromBeach = 160f } });
    }

    static Flight Bounded(Flight f)
    {
        (f.low, f.high) = (Vector2.one * float.MaxValue, Vector2.one * float.MinValue);
        f.of.path.Bounds(ref f.low, ref f.high, Reach);
        return f;
    }

    static Func<int, int, bool> Cells(RaisedIsland island, List<Flight> flights, List<FineArea> into)
    {
        var (n, step, half, centre) = (island.n, island.step, island.plan.half, island.plan.centre);
        var taken = new HashSet<int>();
        foreach (var f in flights)
        {
            if (f.onRock) continue;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((f.low.x + half) / step)), i1 = Mathf.Min(n - 2, Mathf.FloorToInt((f.high.x + half) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((f.low.y + half) / step)), j1 = Mathf.Min(n - 2, Mathf.FloorToInt((f.high.y + half) / step));
            int wide = i1 - i0 + 1;
            for (int k = 0; k < wide * (j1 - j0 + 1); k++)
            {
                int i = i0 + k % wide, j = j0 + k / wide;
                var low = new Vector2(-half + i * step, -half + j * step);
                if (taken.Contains(j * n + i) || !Digs(f, low, step)) continue;
                taken.Add(j * n + i);
                into.Add(new FineArea(centre + low + Vector2.one * (0.5f * step), 0.1f, 0.1f, 0f, true));
            }
        }
        return (i, j) => taken.Contains(j * n + i);
    }

    static bool Digs(Flight f, Vector2 low, float wide)
    {
        int across = Mathf.Max(2, Mathf.CeilToInt(wide / FineGround.Step));
        for (int k = 0; k < (across + 1) * (across + 1); k++)
            if (f.laid.Under(low + new Vector2(k % (across + 1), k / (across + 1)) * (wide / across)) > 0f) return true;
        return false;
    }

    public static FineGround.Truth Truth(RaisedIsland island)
    {
        var (plan, g) = (island.plan, island.Of<Made>());
        if (g.kept == null) return plan.DrawnFine;
        var ground = GridOf(island);
        return (Vector2 world, out float coral, out float rock) =>
        {
            float truly = plan.DrawnFine(world, out coral, out rock);
            var local = world - plan.centre;
            float fx = (local.x + plan.half) / island.step, fz = (local.y + plan.half) / island.step;
            int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fz);
            if (g.kept(i, j) || fx - i < 1e-3f && g.kept(i - 1, j) || fz - j < 1e-3f && g.kept(i, j - 1)) return ground(local);
            return truly;
        };
    }

    public static void Sink(RaisedIsland island, FineGround skin)
    {
        if (skin != null && UnderOf(island) is { } under) skin.Sink(under);
    }

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.flights.Count == 0) return;
        var pieces = new Piece[g.flights.Count];
        var looks = StepsPaint.Of(island.plan);
        GridRows.Each(pieces.Length, k => pieces[k] = PieceOf(island, g.flights[k], looks));
        g.pieces = new List<Piece>(pieces);
    }

    static Piece PieceOf(RaisedIsland island, Flight f, StepsPaint paint)
    {
        var piece = new Piece { square = new LandLevels(From), earth = new Form[2], things = new Form[2] };
        for (int l = 0; l < 2; l++)
        {
            piece.earth[l] = Earthen(island, f, StepsShapes.Earth(f.laid, l == 1));
            piece.things[l] = Lying(StepsShapes.Things(f.laid, l == 1, f.leaves), f, paint);
        }
        foreach (var form in new[] { piece.earth[0], piece.things[0] })
            foreach (var v in form.verts) (piece.square.lo, piece.square.hi) = (Vector3.Min(piece.square.lo, v), Vector3.Max(piece.square.hi, v));
        return piece;
    }

    static Form Earthen(RaisedIsland island, Flight f, StepsShapes shape)
    {
        var plan = island.plan;
        int many = shape.verts.Count;
        var form = new Form { verts = shape.verts.ToArray(), normals = shape.normals.ToArray(), tris = shape.tris.ToArray(), colors = new Color[many] };
        if (plan.made != null) (form.looks, form.overs) = (new Vector4[many], new Vector4[many]);
        for (int k = 0; k < many; k++)
        {
            var local = new Vector2(form.verts[k].x, form.verts[k].z);
            plan.DrawnFine(plan.centre + local, out float coral, out float rock);
            form.colors[k] = new Color(coral, f.stuff == StepStuff.Hewn ? Mathf.Max(rock, 0.95f * f.laid.Bared(local)) : rock, 0f, 1f);
            if (plan.made != null) form.looks[k] = MadeLooks.Drawn(plan.made, local, out _, out form.overs[k]);
        }
        return form;
    }

    static Form Lying(StepsShapes shape, Flight f, StepsPaint paint)
    {
        int many = shape.verts.Count;
        var form = new Form { verts = shape.verts.ToArray(), normals = shape.normals.ToArray(), tris = shape.tris.ToArray(), tints = new Vector4[many], tells = new Vector4[many], grains = shape.grain.ToArray() };
        for (int k = 0; k < many; k++)
        {
            var told = shape.told[k];
            var c = paint.Under(told.a, f.stuff);
            form.tints[k] = new Vector4(c.r, c.g, c.b, told.a);
            form.tells[k] = new Vector4(told.r, told.g, told.b, f.place.fromBeach < 40f ? 0f : 1f);
        }
        return form;
    }

    static StepsPlace PlaceOf(RaisedIsland island, PathFlight flight, Func<Vector2, float> ground)
    {
        var plan = island.plan;
        float rock = 0f, sand = 0f, wide = 0f, beach = 160f;
        var line = flight.path.line;
        foreach (var p in line)
        {
            var (r, s) = Bare(island, p);
            rock += r / line.Count;
            sand += s / line.Count;
        }
        for (int k = 0; k < 24; k++)
        {
            float turn = k * 2.399f, far = 3f + 11f * k / 23f;
            wide += Bare(island, flight.middle + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * far).rock / 24f;
        }
        for (int k = 0; k < 12; k++)
            for (float far = 6f; far < beach; far += 6f)
                if (ground(flight.middle + new Vector2(Mathf.Cos(k * Mathf.PI / 6f), Mathf.Sin(k * Mathf.PI / 6f)) * far) < 1.4f) beach = far;
        return new StepsPlace { ground = sand > 0.5f ? PathGround.Sand : rock > 0.6f ? PathGround.Rock : PathGround.ForestFloor, bareRock = rock, ledges = Mathf.Clamp01(wide * 1.6f), wood = StepsPaint.WoodOn(plan), fromBeach = beach, tools = Seeded.Unit(flight.path.maker, 7042, 1) < SquaredShare };
    }

    static (float rock, float sand) Bare(RaisedIsland island, Vector2 local)
    {
        var plan = island.plan;
        plan.Shape(plan.centre + local, out float coral, out float rock, out _);
        if (plan.made == null) return (rock, coral);
        var under = plan.made.UnderAt(local, out float sand);
        return (under is MadeLook.Cliff ? 1f : Mathf.Max(rock, under is MadeLook.High ? 0.3f : 0f), under is MadeLook.Beach ? 1f : Mathf.Clamp01(sand));
    }
}
