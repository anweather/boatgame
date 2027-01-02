// The towns as the game lays them, each on its raised island, asked whether any place holds a player (brief 601): the great cities made land first with their blocks, shells, stairs, bridges, paving, quays and ships; the castle town and the castle island.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HeldTowns
{
    public static HeldPlaces.Asked City(int world, string kind, float cell)
    {
        var w = IslandWorld.Current;
        var all = IslandLayout.All(world, w.HandMade(world));
        var sites = WorldSites.Make(world, all);
        var placed = all.First(p => sites.cityKeys.Contains(p.key) && sites.ThemeOf(p.key).id == kind);
        var source = MadeIslands.Use(w);
        source.Only = placed.key;
        var found = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, found);
        var island = HeldIsland.Raised(found[0], world);
        var a = HeldIsland.Asked(island, $"world {world}, the city {kind}", cell);
        var shape = ((MadeGround)found[0].made).shape;
        var plan = IslandMaker.Settle(shape, sites.GrantOf(placed), sites.OrderOf(placed)).city;
        a.roofsStop = plan.ships == null;
        float Ground(Vector2 p) => Mathf.Max(found[0].Height(found[0].centre + p), shape.banks.Masonry(p));
        Lay(a, plan, shape, Ground);
        Vector2 lo = plan.quayEnd, hi = plan.quayEnd;
        foreach (var p in plan.plots.Select(p => p.at).Concat(plan.streets.SelectMany(s => s.way.points.Select(q => new Vector2(q.x, q.z)))).Concat(plan.waterfront.SelectMany(e => e.line)).Concat(plan.ships == null ? Array.Empty<Vector2>() : a.solids.Where(s => s.name.StartsWith("ship") && s.triangles.Count > 0).SelectMany(s => new[] { s.triangles[0], s.triangles[^1] }).Select(q => new Vector2(q.x, q.z)))) (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        (a.lo, a.hi) = (lo - Vector2.one * 40f, hi + Vector2.one * 40f);
        return a;
    }

    static void Boxes(HeldPlaces.Asked a, string what, IEnumerable<(Vector3 centre, Vector3 size, Quaternion turn)> boxes)
    {
        foreach (var (centre, size, turn) in boxes) HeldIsland.Box(a, what, centre, size, turn);
    }

    static void Lay(HeldPlaces.Asked a, CityPlan plan, IslandShape shape, Func<Vector2, float> ground)
    {
        const float sea = 0f;
        var blocks = new CityBlocks();
        var underfoot = new CityUnderfoot(ground);
        var hinterland = shape.hinterland ?? Hinterland.Plan(shape, new IslandSites { city = plan });
        void Country()
        {
            if (!CityFarmsteads.Lays(plan)) return;
            CityFarmsteads.Lay(plan, hinterland.places, blocks, ground, sea, shape.ways);
            CityHamlets.Lay(plan, hinterland.places, blocks, ground, sea, shape.ways);
            CityVillages.Lay(plan, hinterland, blocks, ground, sea, shape.ways);
            CityFieldWalls.Lay(plan, hinterland, blocks, ground, shape.ways, shape.Left is { } left ? left.InTheBed : null);
        }
        if (plan.ships != null)
        {
            var ships = new ShipsLaid(LandFirst.By.Ships(plan), false);
            foreach (var b in ships.bodies) a.solids.Add(HeldIsland.Of("ship " + b.body.name, b.solid.Select(v => b.body.at + b.body.turn * v).ToList(), b.solidTriangles));
            ships.As(blocks, underfoot);
            a.town = (x, z) => ships.Off(new Vector2(x, z)) < BesideShips;
            Country();
            blocks.DressPieces();
            Shells(a, blocks);
            return;
        }
        var paving = new CityPaving(plan);
        foreach (var p in plan.plots) blocks.Add(p, ground, sea, plan.slip);
        blocks.Market(plan, ground);
        blocks.Walkways(plan, ground, sea, underfoot);
        CityDecks.Lay(plan, blocks, underfoot, ground, sea);
        foreach (var e in plan.waterfront.Where(e => e.kind == CityEdgeKind.Quay))
        {
            for (int k = 1; k < e.line.Count; k++) underfoot.Add(e.line[k - 1], e.line[k], e.half + CityShore.FillPad, e.top);
            foreach (var (from, to, half, _) in QuayBacks.Of(e, ground)) underfoot.Add(from, to, half, e.top);
        }
        paving.DoorPaths(plan, blocks.Doors(undressed: true), ground);
        paving.DoorPaths(plan, blocks, ground);
        PavedStreets paved = null;
        if (PavedStreets.PavingOf(plan) != null)
        {
            paved = new PavedStreets(plan, ground, blocks.StopPaving(), paving.paths);
            underfoot.Paved(paved);
            foreach (var cut in paved.cuts) a.solids.Add(HeldIsland.Of("paving", cut.corners.Select(c => c.at).ToList(), cut.triangles));
        }
        StreetBridges.Lay(plan, blocks, underfoot, ground, paved);
        EarthworksLaid.Lay(plan, blocks, shape.beds.runs, ground);
        var steps = StreetSteps.Lay(plan, blocks, underfoot.At);
        GreatBones.Lay(plan, blocks, ground);
        CapsAbove.Lay(plan, blocks, ground);
        BrinePans.Lay(plan, blocks, ground);
        SquareFlights.Lay(plan, blocks, underfoot);
        SquareEdges.Lay(plan, blocks, shape.beds.runs, ground);
        GirthRopes.Lay(plan, blocks, ground);
        SleeperShown.Lay(plan, blocks, shape, ground);
        CityBoardwalks.Lay(plan, blocks, underfoot, ground, sea);
        steps.Ramps(plan, ground);
        if (CommandLine.Has(SquaresLaid.Flag)) Boxes(a, "a square's thing", SquaresLaid.Lay(plan, blocks, p => CityDecks.Stands(plan, underfoot, p)).solid);
        new CityFronts().Lay(plan, blocks, ground, sea, paving.paths);
        Country();
        CityStairs.Lay(plan, blocks, ground);
        blocks.DressPieces();
        Boxes(a, "street steps", steps.ramps);
        Shells(a, blocks);
        Quays(a, plan, ground, sea);
    }

    static readonly float[] BeforeADoor = { 0.4f, 0.8f, 1.2f, 1.8f };
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, List<(string of, Vector3[] before)>> doors = new();

    public static List<(string of, Vector3[] before)> DoorsOf(HeldPlaces.Asked a) => doors[a.name];

    static void Shells(HeldPlaces.Asked a, CityBlocks blocks)
    {
        doors[a.name] = blocks.kits.Where(k => k.plot != null).SelectMany(k => k.recipe.doors.Select(d =>
        {
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            var at = KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z);
            return ($"{k.recipe.type} on {k.plot.street?.name}", BeforeADoor.Select(ahead => new Vector3(at.x + front.x * ahead, k.corner.y + d.at.y, at.y + front.y * ahead)).ToArray());
        })).ToList();
        foreach (var (k, boxes) in blocks.held)
        {
            var laid = blocks.kits[k];
            var s = new HeldPlaces.Solid(laid.recipe.type);
            foreach (var (centre, size, turn) in boxes) s.Box(laid.corner + laid.turn * centre, size, laid.turn * turn);
            a.solids.Add(s);
        }
        foreach (var b in blocks.blocks.Where(b => !b.open)) HeldIsland.Box(a, "house", b.centre, b.size, Quaternion.Euler(0f, b.yaw, 0f));
        foreach (var k in blocks.kits.Where(k => k.WalkedInto))
        {
            KitMesh open = KitMesh.Made(), closed = CityBlocks.Closed();
            k.Solid(open, closed);
            foreach (var skin in open.skins.Concat(closed.skins)) a.solids.Add(HeldIsland.Of(k.recipe.type, skin.vertices, skin.triangles));
        }
    }

    const float BesideShips = 6f, FillUnder = 0.5f, WallThick = 0.6f, WallUnder = 1.5f, DeckThick = 0.3f, CornerFrom = 0.03f, CornerLower = 0.012f;

    static void Quays(HeldPlaces.Asked a, CityPlan plan, Func<Vector2, float> ground, float sea)
    {
        void Built(string what, Vector3 top, Vector2 along, float length, float high, float wide)
        {
            var turn = Quaternion.LookRotation(new Vector3(along.x, 0f, along.y));
            HeldIsland.Box(a, what, top + Vector3.down * (high * 0.5f), new Vector3(wide, high, length + 0.05f), turn);
        }
        var (qf, qt) = CityPaving.QuayLine(plan);
        float deck = CityPaving.QuayDeck(sea);
        Built("quay deck", new Vector3((qf.x + qt.x) * 0.5f, deck, (qf.y + qt.y) * 0.5f), (qt - qf).normalized, (qt - qf).magnitude, CityPaving.QuayThick, CityPaving.QuayWide);
        foreach (var e in plan.waterfront)
        {
            if (e.kind == CityEdgeKind.Boardwalk)
                for (int k = 1; k < e.line.Count; k++)
                {
                    float top = Mathf.Max(k - 1 < e.heights.Count ? e.heights[k - 1] : e.top, k < e.heights.Count ? e.heights[k] : e.top);
                    var mid = (e.line[k] + e.line[k - 1]) * 0.5f;
                    Built("boardwalk", new Vector3(mid.x, top, mid.y), e.line[k] - e.line[k - 1], (e.line[k] - e.line[k - 1]).magnitude, DeckThick, e.half * 2f);
                }
            if (e.kind != CityEdgeKind.Quay) continue;
            for (int k = 1; k < e.edge.Count; k++)
            {
                var mid = (e.edge[k] + e.edge[k - 1]) * 0.5f;
                Built("quay wall", new Vector3(mid.x, e.top, mid.y), e.edge[k] - e.edge[k - 1], (e.edge[k] - e.edge[k - 1]).magnitude, e.top - Mathf.Min(ground(mid), sea - WallUnder), WallThick);
            }
            for (int k = 1; k < e.line.Count; k++)
            {
                Vector2 p = e.line[k - 1], q = e.line[k], mid = (p + q) * 0.5f;
                float foot = Mathf.Min(Mathf.Min(Mathf.Min(ground(p), ground(q)), ground(mid)) - FillUnder, sea - WallUnder);
                Built("quay", new Vector3(mid.x, e.top, mid.y), q - p, (q - p).magnitude, e.top - foot, (e.half + CityShore.FillPad) * 2f);
            }
            foreach (var (p, q, half, _) in QuayBacks.Of(e, ground))
            {
                var mid = (p + q) * 0.5f;
                float foot = Mathf.Min(Mathf.Min(ground(p), Mathf.Min(ground(q), ground(mid))) - FillUnder, sea - WallUnder);
                Built("quay's back", new Vector3(mid.x, e.top - CornerLower, mid.y), q - p, (q - p).magnitude, e.top - CornerLower - foot, half * 2f);
            }
            for (int k = 1; k + 1 < e.line.Count; k++)
            {
                Vector2 at = e.line[k], into = (at - e.line[k - 1]).normalized, on = (e.line[k + 1] - at).normalized, along = into + on;
                float turn = Vector2.Angle(into, on) * Mathf.Deg2Rad * 0.5f, half = e.half + CityShore.FillPad;
                if (turn < CornerFrom || along.sqrMagnitude < 1e-4f) continue;
                Built("quay's corner", new Vector3(at.x, e.top - CornerLower, at.y), along, 2f * half * Mathf.Sin(turn), e.top - CornerLower - Mathf.Min(ground(at) - FillUnder, sea - WallUnder), 2f * half * Mathf.Cos(turn));
            }
        }
    }

    static void Solid(HeldPlaces.Asked a, IEnumerable<PlaceSolids.Box> boxes, Vector3 moved)
    {
        foreach (var b in boxes) HeldIsland.Box(a, b.what, b.middle + moved, b.size, b.turn);
    }

    public static HeldPlaces.Asked HomeVillage(int world, float cell)
    {
        var island = HeldIsland.Raised(IslandWorld.Current.Home(world), world);
        var a = HeldIsland.Asked(island, $"world {world}, home's village", cell);
        var plan = HomeVillageLaid.PlanOf(island.plan);
        var moved = -new Vector3(island.plan.centre.x, 0f, island.plan.centre.y);
        Solid(a, HomeVillageSolids.Of(plan), moved);
        var shapes = HomeVillageShapes.Of(plan, null, false, false);
        foreach (var mesh in new[] { shapes.stops, shapes.waitsAndStops })
            foreach (var k in HomeVillageSolids.Stopping(mesh)) a.solids.Add(HeldIsland.Of(k.look, k.vertices.Select(v => v + moved).ToList(), k.triangles));
        foreach (var l in shapes.ladders) a.climbs.Add((l.before + moved, l.past + moved));
        var middle = plan.site.middle - island.plan.centre;
        (a.lo, a.hi) = (middle - Vector2.one * 90f, middle + Vector2.one * 90f);
        return a;
    }

    public static HeldPlaces.Asked NearVillage(int world, float cell)
    {
        var island = HeldIsland.Raised(IslandWorld.Current.NearIsle(world), world);
        var a = HeldIsland.Asked(island, $"world {world}, the near village", cell);
        var on = ((NearIsleLaid)island.plan.made).Plan;
        float High(float x, float z) => on.Ground(new Vector2(x, z));
        Solid(a, PlaceSolids.Of(NearVillageMade.Settlement(on), High), Vector3.zero);
        var (at, triangles) = PlaceSolids.Walls(NearVillageMade.Settlement(on), High);
        a.solids.Add(HeldIsland.Of("its walls", at, triangles));
        return a;
    }

    static RaisedIsland Stood(int world, IMadeGround ground) => HeldIsland.Raised(IslandWorld.Current.Spires(world).First(p => ReferenceEquals(p.made, ground)), world);

    public static HeldPlaces.Asked Castle(int world, float cell)
    {
        var isle = IslandWorld.Current.Beside<CastleHanded>().Of(world);
        var a = HeldIsland.Asked(Stood(world, isle.Ground), $"world {world}, the castle town", cell);
        var faces = new CastleTown(isle.Plan).Faces;
        var pieces = new CastlePieces(faces, isle.Plan);
        foreach (var s in pieces.squares.Where(s => s.Solid))
        {
            var (at, tris) = CastlePieces.SolidOf(s);
            a.solids.Add(HeldIsland.Of("castle town", at, tris));
        }
        foreach (var t in isle.Plan.turning.Where(t => t.part == CastlePart.Leaf)) a.solids.Add(Leaf(faces.Skip(t.first).Take(t.last - t.first)));
        return a;
    }

    static HeldPlaces.Solid Leaf(IEnumerable<CastleFace> faces)
    {
        List<Vector3> at = new();
        List<int> tris = new();
        foreach (var f in faces.Where(f => f.solid && (f.seen & CastleWeight.Solid) != 0))
        {
            int first = at.Count;
            at.AddRange(f.triangle ? new[] { f.a, f.b, f.c } : new[] { f.a, f.b, f.c, f.d });
            tris.AddRange(f.triangle ? new[] { first, first + 1, first + 2 } : new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        if (tris.Count == 0) throw new InvalidOperationException("a bridge's leaf has nothing to stand on");
        return HeldIsland.Of("bridge leaf", at, tris);
    }

    public static HeldPlaces.Asked DamIsle(int world, float cell)
    {
        if (DamIslesHanded.Current == null) new DamIslesHanded(IslandWorld.Current).HandIn();
        var isle = DamIslesHanded.Current.Of(world);
        var a = HeldIsland.Asked(Stood(world, isle.Ground), $"world {world}, the dam's island", cell);
        foreach (var c in new CastleFirmLaid(CastleFirm.All(DamIslesHanded.Whole.FirmInGame())).cells) a.solids.Add(HeldIsland.Of("dam", c.at, c.tris));
        return a;
    }

    public static HeldPlaces.Asked CastleIsle(int world, float cell)
    {
        var isle = IslandWorld.Current.Beside<CastleIslesHanded>().Of(world);
        var a = HeldIsland.Asked(Stood(world, isle.Ground), $"world {world}, the castle island", cell);
        var whole = CastleIslesHanded.Whole;
        foreach (var c in new CastleFirmLaid(CastleFirm.All(whole.Solids())).cells) a.solids.Add(HeldIsland.Of("castle", c.at, c.tris));
        foreach (var p in new CastleIslePieces(whole).pieces.Where(p => p.solid)) a.solids.Add(HeldIsland.Of(p.name, p.at, p.tris));
        return a;
    }
}
