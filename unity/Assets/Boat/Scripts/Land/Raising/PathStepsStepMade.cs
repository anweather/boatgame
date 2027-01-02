using System;
using System.Collections.Generic;
using UnityEngine;

// The steps of what lies there on an island's own paths (704, -steps-of-what-lies), the half the core holds: every path of it that climbs is cut into flights (PathFlights), each made of what the ground round it gives (StepsPlace: how rocky, how sandy, how near the beach, what grows), laid on the island's own grid of heights, which stays as it was. Only the ground's fine skin is lowered under them, in the grid's cells they lie in, so nothing beside them moves. What is seen is made by StepsShapes in two forms, near and afar: the trodden earth in the land's own corners, the stone and wood in the steps' own. Raising it is PathStepsStep.cs.
public sealed partial class PathStepsStep : RaisingStep
{
    public const float NearTo = 22f, SeenTo = 190f, ThingsTo = 85f, FromWorked = 2.4f, FromShore = 1.1f, LedgesLeaves = 2.2f;
    public static readonly float[] From = { NearTo };

    public sealed class Piece
    {
        public LandLevels square;
        public StepsForm[] earth, things;
    }

    public sealed partial class Made
    {
        public List<FlightLaid> flights = new();
        public List<Piece> pieces;
        internal Func<int, int, bool> kept;
    }

    public override int MakeOrder => 61;
    public override int RaiseOrder => 21;

    public static Func<Vector2, float> UnderOf(RaisedIsland island)
    {
        var flights = island.Of<Made>().flights;
        return flights.Count == 0 ? null : local => FlightsLaid.Under(flights, local);
    }

    public static List<WornPath> Worn(RaisedIsland island, List<WornPath> paths)
    {
        foreach (var f in island.Of<Made>().flights)
            if (f.Worn(island.plan.centre) is { line: { Count: > 1 } } own) paths.Add(own);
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
            if (ground(local) < FromShore || broken != null && FlightsLaid.Broken(broken, island.n, island.step, plan.half, local)) return false;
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
            for (int k = 0; k < great.Laid.Count; k++) g.flights.Add(new FlightLaid { of = great.Flights[k], onRock = true, dug = true, stuff = StepStuff.Slabs, laid = great.Laid[k], leaves = 0.1f, place = new StepsPlace { ground = PathGround.Rock, bareRock = 1f, ledges = 1f, fromBeach = 100f } }.Bounded());
        if (ledges != null) g.flights.Add(OfTheLedges(plan, ledges));
        if (g.flights.Count == 0) return areas;
        areas ??= new List<FineArea>();
        g.kept = FlightsLaid.Cells(island.n, island.step, plan.half, plan.centre, g.flights, areas);
        return areas;
    }

    static Func<Vector2, float> GridOf(RaisedIsland island)
    {
        var (heights, n, step, half) = (island.heights, island.n, island.step, island.plan.half);
        return local => IslandRocks.GroundAt(heights, n, step, half, local);
    }

    static FlightLaid Of(RaisedIsland island, PathFlight flight, Func<Vector2, float> ground)
    {
        var place = FlightsLaid.Place(flight, ground, local => Bare(island, local), StepsPaint.WoodOn(island.plan));
        var stuff = place.Chosen();
        float age = Mathf.Lerp(0.35f, 0.85f, Seeded.Unit(flight.path.seed, 7041, 1)), used = Mathf.Clamp01(flight.path.wear * 0.85f);
        var laid = new StepsLaid(flight.path, ground, stuff, age, used, PathFlights.Steep * 0.8f, PathFlights.LedIn);
        if (laid.steps.Count < 3) return null;
        return new FlightLaid { of = flight, place = place, stuff = stuff, laid = laid, leaves = Mathf.Clamp01(0.15f + place.wood) * (stuff == StepStuff.Drift ? 0.2f : 1f) }.Bounded();
    }

    static FlightLaid OfTheLedges(IslandPlan plan, LedgesGround ledges)
    {
        float wood = StepsPaint.WoodOn(plan);
        var stuff = wood > 0.5f ? StepStuff.Squared : StepStuff.Slabs;
        var way = ledges.Way(plan.seed);
        var laid = new StepsLaid(way, ledges.Stands, stuff, 0.6f, 0.7f);
        return new FlightLaid { of = new PathFlight { path = way, to = laid.length, climbs = laid.Rises(laid.length) - laid.Rises(0f), up = 1, middle = laid.Point(laid.length * 0.5f) }, onRock = true, stuff = stuff, laid = laid, leaves = LedgesLeaves * Mathf.Clamp01(0.35f + wood), place = new StepsPlace { ground = PathGround.ForestFloor, wood = wood, ledges = 1f, fromBeach = 160f } }.Bounded();
    }

    public static FineGround.Truth Truth(RaisedIsland island, FineGround.Truth before)
    {
        var (plan, g) = (island.plan, island.Of<Made>());
        return g.kept == null ? before : FlightsLaid.Truth(g.kept, GridOf(island), island.step, plan.half, plan.centre, before);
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

    static Piece PieceOf(RaisedIsland island, FlightLaid f, StepsPaint paint)
    {
        var piece = new Piece { square = new LandLevels(From), earth = new StepsForm[2], things = new StepsForm[2] };
        for (int l = 0; l < 2; l++)
        {
            piece.earth[l] = Earthen(island, f, StepsShapes.Earth(f.laid, l == 1));
            piece.things[l] = FlightsLaid.Lying(StepsShapes.Things(f.laid, l == 1, f.leaves), f, paint);
        }
        foreach (var form in new[] { piece.earth[0], piece.things[0] })
            foreach (var v in form.verts) (piece.square.lo, piece.square.hi) = (Vector3.Min(piece.square.lo, v), Vector3.Max(piece.square.hi, v));
        return piece;
    }

    static StepsForm Earthen(RaisedIsland island, FlightLaid f, StepsShapes shape)
    {
        var plan = island.plan;
        int many = shape.verts.Count;
        var form = new StepsForm { verts = shape.verts.ToArray(), normals = shape.normals.ToArray(), tris = shape.tris.ToArray(), colors = new Color[many] };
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

    static (float rock, float sand) Bare(RaisedIsland island, Vector2 local)
    {
        var plan = island.plan;
        plan.Shape(plan.centre + local, out float coral, out float rock, out _);
        if (plan.made == null) return (rock, coral);
        var under = plan.made.UnderAt(local, out float sand);
        return (under is MadeLook.Cliff ? 1f : Mathf.Max(rock, under is MadeLook.High ? 0.3f : 0f), under is MadeLook.Beach ? 1f : Mathf.Clamp01(sand));
    }
}
