// A great city laid on its made island for the ashore bench (#1769), in the order the game lays one (CitySums): its streets as they are today in the building kit's plain looks or paved (--city today|paved), its buildings, what stands between them, its stairs and its furniture from their recipes in their looks' own colours: whole within Near of an eye, plain within Middle, a block past that. Eyes in the city's plan: market, rim (along the market's edge), main, side, lane, meet, forsaken, square and over (a place where streets meet, the greatest first, from its edge and from above), quay, roof, each with a number after it for the nth such place (lane2); or x:z:up>x:z:up.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class CityLaid
{
    public const float Near = 150f, Middle = 400f, WorksNear = EarthworksLaid.WholeTo;
    public static float WorksMiddle => EarthworksLaid.PaintedTo;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    readonly CityPlan plan;
    readonly CityBlocks blocks = new();
    readonly CityPaving today;
    const float Plank = 0.42f;
    readonly PavedStreets paved;
    readonly EarthworksLaid works;
    readonly SquaresLaid squares;
    readonly Func<Vector2, float> ground, underfoot;
    readonly string said = "[]";

    public string Said => said;
    public string Lamps { get; }
    public string Stuffs { get; }

    public CityLaid(string folder, Scene.Subject of, IslandShape shape, IslandSites sites, View view, string[] asked)
    {
        plan = sites.city ?? throw new Exception("no great city on that island");
        ground = p => Mathf.Max(of.plan.made.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
        today = new CityPaving(plan);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        float sea = 0f, line = (plan.reach > float.NegativeInfinity ? plan.reach : sea) + CityShore.Margin - 0.3f;
        foreach (var s in plan.streets) today.Street(s, ground, line);
        bool bare = !(view.city == "paved" && PavedStreets.PavingOf(plan) != null && !CityFloors.Earthen(plan));
        foreach (var a in plan.areas)
            if (a.kind == "market" && bare) today.Earth(a, ground, CityPaving.Reach(plan, a, ground, sea));
            else if (a.kind == "market") continue;
            else if (CityJoins.IsJoint(a)) today.Joint(a, ground);
            else today.Square(a, ground);
        foreach (var e in plan.waterfront) today.DoorQuay(e, ground);
        today.Open(plan, ground);
        foreach (var p in plan.plots) blocks.Add(p, ground, sea, plan.slip);
        var underfoot = new CityUnderfoot(ground);
        this.underfoot = underfoot.At;
        blocks.Market(plan, ground);
        blocks.Walkways(plan, ground, sea, underfoot);
        Console.WriteLine(CityDecks.Lay(plan, blocks, underfoot, ground, sea).Said());
        today.MarketFloor(blocks.marketAt, blocks.marketFront, blocks.marketWide, blocks.marketDeep, ground);
        today.DoorPaths(plan, blocks.Doors(undressed: true), ground);
        today.DoorPaths(plan, blocks, ground);
        var buildings = blocks.StopPaving();
        if (CommandLine.Has(PavedStreets.Flag) && PavedStreets.PavingOf(plan) != null) underfoot.Paved(paved = new PavedStreets(plan, ground, buildings, today.paths));
        Console.WriteLine($"{StreetBridges.Lay(plan, blocks, underfoot, ground, paved)} bridges");
        works = EarthworksLaid.Lay(plan, blocks, shape.beds.runs, ground);
        Console.WriteLine(works.Said());
        var steps = StreetSteps.Lay(plan, blocks, underfoot.At);
        Console.WriteLine(string.Format(Inv, "steps: {0} in {1} flights, {2:0} m, the steepest {3:0.00}", steps.steps, steps.flights, steps.metres, steps.steepest));
        QuayStone.Lay(plan, blocks, ground);
        Console.WriteLine($"{GreatBones.Lay(plan, blocks, ground)} great bones");
        Console.WriteLine($"{BrinePans.Lay(plan, blocks, ground)} salt pans");
        SquareFlights.Lay(plan, blocks, underfoot);
        Console.WriteLine($"edge stones: {SquareEdges.Lay(plan, blocks, shape.beds.runs, ground)}; walls past 3 m: {CityStone.Tall(works):0} m");
        Console.WriteLine(CapsAbove.Lay(plan, blocks, ground));
        Console.WriteLine(GirthRopes.Lay(plan, blocks, ground).Said());
        var sleeper = SleeperShown.Lay(plan, blocks, shape, ground);
        if (SleeperShown.Is(shape)) Console.WriteLine(sleeper.Said());
        Console.WriteLine(CityBoardwalks.Lay(plan, blocks, underfoot, ground, sea).Said() + "; " + today.leftOut + " paths from doors left out for standing too high");
        if (view.city == "lived")
        {
            squares = SquaresLaid.Lay(plan, blocks, p => CityDecks.Stands(plan, underfoot, p));
            Console.WriteLine(squares.Said() + "; " + squares.Uncovers(today) + " triangles of bare earth taken up");
        }
        var fronts = new CityFronts();
        fronts.Lay(plan, blocks, ground, sea, today.paths);
        if (fronts.ties != null) Console.WriteLine(fronts.ties.Said());
        CityStairs.Lay(plan, blocks, ground);
        blocks.DressPieces();
        var furniture = new CityFurniture { squares = squares, flames = sleeper.flames };
        furniture.Lay(plan, underfoot.At, blocks.kept, blocks.stallsHeld, blocks.Doors(), sea);
        var sides = StreetSides.Lay(plan, blocks, underfoot, ground, sea);
        furniture.Beside(plan, sides);
        Console.WriteLine(sides.Said());
        double laid = clock.Elapsed.TotalSeconds;
        bool lived = view.city == "lived", pave = lived && PavedStreets.PavingOf(plan) != null || view.city == "paved";
        if (PavedStreets.PavingOf(plan) != null) paved ??= new PavedStreets(plan, ground, buildings, today.paths);
        else if (pave) throw new Exception($"{plan.name} has no paving of its own: --city today");
        if (paved == null) Console.WriteLine(string.Format(Inv, "city {0}: {1} streets, {2:0} m; laid {3:0.0} s", plan.name, today.streets, today.metres, laid));
        else Console.WriteLine(string.Format(Inv, "city {0}: {1} streets, {2:0} m; laid {3:0.0} s; paved in {4:0.0} s: {5} pieces, {6} kerbs, {7:0} m, a map of {8} by {9}, {10} triangles; forsaken {11}; today's {12} triangles", plan.name, today.streets, today.metres, laid, clock.Elapsed.TotalSeconds - laid, paved.pieces, paved.kerbs, paved.kerbMetres, paved.laid.wide, paved.laid.deep, paved.Triangles, string.Join(" ", paved.upkeep.forsaken), today.skins.Where(k => k.Key is not (CityPaving.Surface.Wall or CityPaving.Surface.Bare or CityPaving.Surface.Green)).Sum(k => k.Value.triangles.Count / 3)));
        if (Environment.GetEnvironmentVariable("BENCH_CITY_FAULTS") != null)
        {
            steps.Ramps(plan, ground);
            var found = CityFaults.Of(plan, of.island, blocks, today, !pave || CityFloors.Earthen(plan), pave ? paved : null, true, works, steps, underfoot.OnBoards, underfoot.At);
            Console.WriteLine(found.Said);
            foreach (var step in found.tooHigh) Console.WriteLine("first step " + step);
            foreach (var house in found.low) Console.WriteLine("first step, no: low house " + house);
            Environment.Exit(0);
        }
        if (view.city == "map" || Environment.GetEnvironmentVariable("BENCH_CITY_MAP") != null) Map(Path.Combine(folder, "city.txt"));
        of.eyes = e =>
        {
            var (from, to) = Eye(e, of.own.Of);
            Console.WriteLine(string.Format(Inv, "eye {0}: {1:0.0}:{2:0.0}:{3:0.0} to {4:0.0}:{5:0.0}:{6:0.0}", e, from.x, from.z, from.y, to.x, to.z, to.y));
            return (from, to);
        };
        var looks = asked.Select(of.eyes).ToList();
        var eyes = looks.Select(l => l.eye).ToList();
        if (pave) paved.Replaces(today);
        foreach (var skin in today.skins.Values)
        {
            bool kept = skin.surface is CityPaving.Surface.Wall or CityPaving.Surface.Bare or CityPaving.Surface.Green;
            if (pave && !kept && !CityFloors.Earthen(plan) || skin.Count == 0) continue;
            of.stands.Add(Flat("Street " + skin.surface, skin, skin.surface is CityPaving.Surface.Trodden or CityPaving.Surface.Bare ? KitPalette.SwatchOf(KitLook.Earth).colour : skin.surface == CityPaving.Surface.Wall ? KitMesh.ColourOf((CityThemes.KitOf(plan.theme)?.earthwork ?? EarthworkLooks.Plain).old) : KitPalette.SwatchOf(KitLook.Stone).colour));
        }
        of.stands.Add(Flat("Quay deck", Boards(plan), new Color(0.46f, 0.39f, 0.3f)));
        var stuffs = new StuffsLaid();
        void Plainly(string name, KitMesh left)
        {
            if (left.Triangles > 0) of.stands.Add(PlaceScene.Kit(name, left, eyes, false));
        }
        foreach (var (name, mesh) in Built(eyes, furniture)) Plainly(name, stuffs.Taken(mesh));
        if (squares != null)
            foreach (var q in squares.squares)
            {
                float away = eyes.Min(e => (e - q.Middle).magnitude);
                bool whole = away < q.Whole;
                foreach (var (what, mesh) in new[] { ("Houses of ", whole ? q.houses : away < 600f ? q.housesPlain : q.housesBlock), ("Things of ", away > SquaresLaid.ThingsTo ? new KitMesh() : whole ? q.things : q.thingsPlain) })
                    Plainly(what + q.laid.site.name, stuffs.Taken(mesh));
                if (away < SquaresLaid.ThingsTo) Water(of, q.water);
            }
        var carried = new List<Vector3>();
        var standing = new List<Vector3>();
        if (squares != null)
        {
            var crowd = CityFolkStood.Crowd(view.seed, view.key, plan, shape, squares, blocks);
            standing.AddRange(crowd.Everyone(3, view.hour).Where(f => f.Shown).Select(f => new Vector3(f.at.x, underfoot.At(f.at), f.at.y)));
            Console.WriteLine(CityFolkStood.Counted(crowd, squares, 3, view.hour));
            Console.WriteLine(CityFolkFree.Said(crowd, plan, shape.beds.runs, 3, view.hour));
            var people = CityFolkStood.Stood(crowd, 3, view.hour, eyes, p => CityFolkStood.Feet(plan, p, underfoot.At(p)), KitBuildings.People(plan.theme.kit), carried, kept => new RainFound(RainCover.Of(blocks, furniture.tiles.Values, squares, underfoot.At, kept)));
            if (people != null) of.stands.Add(people);
            if (Environment.GetEnvironmentVariable("BENCH_PEOPLE_ONLY") != null) Environment.Exit(0);
            if (plan.above != null) standing.AddRange(new AboveFolk(plan.above).At(view.hour, 400.0).Select(f => f.at));
            if (CityFolkStood.StoodAbove(plan, view.hour, eyes, KitBuildings.People(plan.theme.kit)) is { } above) of.stands.Add(above);
        }
        if (view.recipe != null) Console.WriteLine(new CityWeighed(blocks, furniture, squares, standing, view.sunWay).Said(asked.Zip(looks, (name, e) => (name, e.eye, e.at)), plan, underfoot.At) + "\n" + CityWeighed.Kinds(blocks));
        foreach (var type in (Environment.GetEnvironmentVariable("BENCH_MADE_OF") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries)) Console.WriteLine(CityWeighed.Made(blocks, type));
        Stuffs = stuffs.Write(folder, "tools/ashore-bench/build/stuffs");
        if (lived) Lamps = CityLampsLaid.Write(folder, plan, blocks, squares, furniture, carried, ground, view.hour);
        for (int k = of.stands.Count - 1; k >= 0; k--)
            if (of.stands[k].by != StandBy.Own && of.stands[k].places.Count > 1) of.stands[k].places.RemoveAll(m => plan.streets.Any(s => s.way.Nearest(new Vector2(m.m03, m.m23), out _) < s.way.halfWidth + 0.5f));
        if (pave) said = Paved(folder, of);
        var weeds = new StreetWeeds((pave ? paved.Growths() : Enumerable.Empty<(PavingGrowth growth, Vector3 at, Vector2 slope)>()).Concat(sides.growths));
        for (int k = 0; k < eyes.Count; k++) PavingScene.Weeds(of, weeds, k, eyes[k], PavingWeeds.DotOf(view.fov, 1080f));
    }

    static void Water(Scene.Subject of, SquareWater water)
    {
        of.falls ??= new FallsShape();
        foreach (var (from, to) in new[] { (water.still, of.falls.stream), (water.falling, of.falls.sheet) })
        {
            int first = to.at.Count;
            to.at.AddRange(from.at);
            to.uv.AddRange(from.uv);
            to.more.AddRange(from.more);
            to.tint.AddRange(from.tint);
            foreach (int t in from.tris) to.tris.Add(first + t);
        }
    }

    IEnumerable<(string, KitMesh)> Built(List<Vector3> eyes, CityFurniture furniture)
    {
        KitMesh whole = KitMesh.Made(), plain = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, walls = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, block = new();
        foreach (var k in blocks.kits)
        {
            float away = eyes.Min(e => (e - k.corner).magnitude);
            bool work = EarthworksLaid.Is(k.recipe);
            if (away < (work ? WorksNear : Near)) whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
            else if (away < (work ? WorksMiddle : Middle) && k.recipe.role != BuildingRole.Furniture) (work ? walls : plain).Add(k.recipe, k.corner, k.turn, k.mirrored);
            else if (k.recipe.role != BuildingRole.Furniture) block.AddBlock(k.recipe, k.corner, k.turn, k.mirrored);
        }
        if (KitBuildings.Grained(plan.theme.kit)) KitGrain.LaidAll(whole);
        if (KitBuildings.Grained(plan.theme.kit)) KitGrain.LaidAll(walls);
        yield return ("City", whole);
        yield return ("Walls", walls);
        yield return ("Plain", plain);
        yield return ("Block", block);
        int n = 0;
        foreach (var kv in furniture.tiles)
            if (eyes.Min(e => (new Vector2(e.x, e.z) - new Vector2(CityFurniture.MiddleOf(kv.Key.tile).x, CityFurniture.MiddleOf(kv.Key.tile).z)).magnitude) < 110f) yield return ("Furniture " + n++, kv.Value);
    }

    static CityPaving.Skin Boards(CityPlan plan)
    {
        var skin = new CityPaving.Skin { surface = CityPaving.Surface.Smooth };
        var (from, to) = CityPaving.QuayLine(plan);
        float deck = CityPaving.QuayDeck(0f), len = (to - from).magnitude;
        Vector2 dir = (to - from) / len, side = new(dir.y, -dir.x);
        for (float s = 0f; s < len; s += Plank)
        {
            Vector3 At(float along, float across, float y) => new(from.x + dir.x * along + side.x * across, y, from.y + dir.y * along + side.y * across);
            float a = s + 0.02f, b = Mathf.Min(len, s + Plank) - 0.02f, half = CityPaving.QuayWide * 0.5f, low = deck - CityPaving.QuayThick;
            Quad(skin, At(a, -half, deck), At(b, -half, deck), At(b, half, deck), At(a, half, deck));
            Quad(skin, At(a, half, low), At(a, half, deck), At(b, half, deck), At(b, half, low));
            Quad(skin, At(b, -half, low), At(b, -half, deck), At(a, -half, deck), At(a, -half, low));
            Quad(skin, At(a, -half, low), At(a, -half, deck), At(a, half, deck), At(a, half, low));
        }
        return skin;
    }

    static void Slab(CityPaving.Skin skin, Vector2 from, Vector2 to, float half, float low, float top)
    {
        var dir = (to - from).normalized;
        var side = new Vector2(dir.y, -dir.x) * half;
        Vector3 At(Vector2 p, float y) => new(p.x, y, p.y);
        Quad(skin, At(from - side, top), At(to - side, top), At(to + side, top), At(from + side, top));
        Quad(skin, At(from + side, low), At(from + side, top), At(to + side, top), At(to + side, low));
        Quad(skin, At(to - side, low), At(to - side, top), At(from - side, top), At(from - side, low));
        Quad(skin, At(to + side, low), At(to + side, top), At(to - side, top), At(to - side, low));
        Quad(skin, At(from - side, low), At(from - side, top), At(from + side, top), At(from + side, low));
    }

    static void Quad(CityPaving.Skin skin, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int k = skin.vertices.Count;
        skin.vertices.AddRange(new[] { a, b, c, d });
        skin.triangles.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
    }

    static Stand Flat(string name, CityPaving.Skin skin, Color colour)
    {
        var s = new ForestShapes.Shape();
        var normals = new Vector3[skin.Count];
        for (int t = 0; t < skin.triangles.Count; t += 3)
        {
            var n = Vector3.Cross(skin.vertices[skin.triangles[t + 1]] - skin.vertices[skin.triangles[t]], skin.vertices[skin.triangles[t + 2]] - skin.vertices[skin.triangles[t]]);
            for (int k = 0; k < 3; k++) normals[skin.triangles[t + k]] += n;
        }
        var c = colour.linear;
        c.a = 0f;
        for (int k = 0; k < skin.Count; k++)
        {
            s.verts.Add(skin.vertices[k]);
            s.normals.Add(normals[k].sqrMagnitude > 1e-12f ? normals[k].normalized : Vector3.up);
            s.colors.Add(c);
            s.sway.Add(Vector4.zero);
        }
        s.tris.AddRange(skin.triangles);
        var stand = new Stand(name, (s, 1e9f)) { shadow = false, foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f), by = StandBy.Own };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        return stand;
    }

    string Paved(string folder, Scene.Subject of)
    {
        var corners = new List<float>();
        var tris = new List<int>();
        foreach (var cut in paved.cuts)
        {
            int from = corners.Count / 14;
            foreach (var c in cut.corners) corners.AddRange(new[] { c.at.x, c.at.y, c.at.z, c.normal.x, c.normal.y, c.normal.z, c.lies.x, c.lies.y, c.lies.z, c.lies.w, c.way.x, c.way.y, c.way.z, c.way.w });
            foreach (int t in cut.triangles) tris.Add(from + t);
        }
        Bytes.Write(Path.Combine(folder, "paving-0.bin"), corners);
        Bytes.Write(Path.Combine(folder, "paving-0-tris.bin"), tris);
        Bytes.Write(Path.Combine(folder, "paving-0.map"), paved.laid.cells.Select(x => x / 255f).ToArray());
        var palette = GroundPalette.Of(of.plan.made);
        string V(Vector4 v) => string.Format(Inv, "[{0},{1},{2},{3}]", v.x, v.y, v.z, v.w);
        return $"[{{\"id\":0,\"cut\":true,\"count\":{tris.Count},\"map\":[{paved.laid.wide},{paved.laid.deep}],\"numbers\":{{{string.Join(",", paved.laid.Numbers(palette.worn.linear * 0.9f, palette.lush.linear * 0.85f).Select(n => $"\"{n.name}\":{V(n.value)}"))}}}}}]";
    }

    static Vector2 At(CityStreet s, float share, out Vector2 way)
    {
        float want = s.Length * share, gone = 0f;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            Vector2 a = new(pts[k - 1].x, pts[k - 1].z), b = new(pts[k].x, pts[k].z);
            float len = (b - a).magnitude;
            if (gone + len >= want || k == pts.Count - 1)
            {
                way = (b - a).normalized;
                return Vector2.Lerp(a, b, Mathf.Clamp01((want - gone) / Mathf.Max(len, 1e-4f)));
            }
            gone += len;
        }
        way = Vector2.up;
        return new Vector2(pts[0].x, pts[0].z);
    }

    (Vector3 eye, Vector3 at) InTheMarket()
    {
        var way = (plan.quay - plan.market).normalized;
        float from = plan.plots.Any(p => p.type.role == BuildingRole.Works && (p.at - plan.market).magnitude < 1f) ? 0.85f : 0.35f;
        var things = squares.squares.SelectMany(q => q.laid.things).Select(t => t.on).Concat(blocks.marketWide > 0f ? new[] { new SquareOblong(blocks.marketAt, blocks.marketFront, blocks.marketWide, blocks.marketDeep) } : Array.Empty<SquareOblong>()).ToList();
        float Off(Vector2 p) => things.Count == 0 ? 9f : things.Min(o => o.Off(p));
        var stood = Enumerable.Range(0, 7 * 24).Select(k => plan.market + (Vector2)(Quaternion.Euler(0f, 0f, k % 24 * 15f) * way) * (plan.marketRadius * (from + 0.13f * (k / 24)))).Where(p => Off(p) > 1.2f && plan.plots.All(o => new SquareOblong(o.Building, o.front, o.BuildingWidth, o.BuildingDepth).Off(p) > 1f) && Mathf.Abs(underfoot(p) - underfoot(plan.market)) < 1.5f).OrderByDescending(p => Enumerable.Range(1, 6).Sum(n => Mathf.Min(2f, Off(Vector2.Lerp(p, plan.market, n / 6f)))) + Vector2.Dot((p - plan.market).normalized, way) * 1.5f).DefaultIfEmpty(plan.market + way * (plan.marketRadius * 0.45f)).First();
        var on = plan.market - (stood - plan.market).normalized * 12f;
        return (new Vector3(stood.x, underfoot(stood) + 1.65f, stood.y), new Vector3(on.x, underfoot(plan.market) + 1.4f, on.y));
    }

    (Vector3 eye, Vector3 at) OnItsDeck((Vector3 eye, Vector3 at) view)
    {
        float over = plan.theme.afloat ? Mathf.Max(0f, CityDecks.High(plan) + FreshEyes.Up - view.eye.y) : 0f;
        return (view.eye + Vector3.up * over, view.at + Vector3.up * over);
    }

    (Vector3 eye, Vector3 at) FromTheSea()
    {
        var middle = plan.plots.Aggregate(Vector2.zero, (sum, o) => sum + o.Building) / plan.plots.Count;
        var out_ = middle.normalized;
        var eye = middle + out_ * (plan.plots.Max(o => Vector2.Dot(o.Building - middle, out_)) + 300f);
        return (new Vector3(eye.x, 2.2f, eye.y), new Vector3(middle.x, 4f, middle.y));
    }

    (Vector3 eye, Vector3 at) Eye(string name, Func<string, (Vector3, Vector3)> others)
    {
        if (name == "f3" && squares != null) return OnItsDeck(InTheMarket());
        if (name == "f1" && plan.theme.afloat && plan.plots.Count > 0) return FromTheSea();
        if (name == "f8" && plan.pans.Count > 0) name = "pan";
        if (name == "f8" && plan.rock) name = "drop";
        if (FreshEyes.IsOfATown(name)) return FreshEyes.OfATown(name, FreshScene.towns[name[0] - '1'], ground);
        if (FreshEyes.Is(name)) return FreshEyes.Of(name, plan, ground);
        string word = name.StartsWith("kit-") ? "kit" : name.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9');
        int n = word.Length < name.Length && word != "kit" && !name.Contains(':') ? int.Parse(name.Substring(word.Length), Inv) : 0;
        (Vector3, Vector3) Stood(Vector2 p, Vector2 to, float up = 1.65f, float down = 0.75f) => (new Vector3(p.x, Mathf.Max(Mathf.Max(ground(p), plan.theme.afloat ? 1.2f : -99f), plan.streets.Where(o => (o.level || plan.theme.afloat) && o.way.Nearest(p, out _) < o.way.halfWidth).Select(o => o.way.points.OrderBy(q => (new Vector2(q.x, q.z) - p).sqrMagnitude).First().y).DefaultIfEmpty(-99f).Max()) + up, p.y), new Vector3(to.x, Mathf.Max(ground(to), plan.theme.afloat ? 1.2f : -99f) + down, to.y));
        (Vector3, Vector3) Along(IEnumerable<CityStreet> of, float share = 0.3f)
        {
            var listed = of.ToList();
            if (listed.Count == 0) listed = plan.streets.Where(o => o.Length > 30f).OrderBy(Off).ToList();
            var s = listed[n % listed.Count];
            var p = At(s, share, out var way);
            return Stood(p, p + way * 12f);
        }
        Vector2 Flat(Vector3 q) => new(q.x, q.z);
        float Off(CityStreet s) => (At(s, 0.5f, out _) - plan.market).magnitude;
        switch (word)
        {
            case "above":
            case "water":
            case "counter":
            case "shade":
                var lit = squares.squares.OrderByDescending(q => q.laid.site.use == SquareUse.Market ? 99f : q.laid.site.radius).ElementAt(n % 10);
                var site = lit.laid.site;
                if (word == "above") return (new Vector3(site.at.x, lit.y + site.radius * 1.35f, site.at.y - site.radius * 0.85f), new Vector3(site.at.x, lit.y, site.at.y - 1f));
                string[] kinds = word == "water" ? new[] { SquareKind.Fountain, SquareKind.WallFountain } : word == "counter" ? new[] { SquareKind.Kiosk, SquareKind.ClothStall } : new[] { SquareKind.TreeBench, SquareKind.Tree };
                var seen = kinds.SelectMany(k => lit.laid.things.Where(t => t.kind == k)).Skip(n / 10).First().on;
                var stood = seen.mid + seen.front * (seen.deep * 0.5f + 4.2f) + seen.Side * 2f;
                return Stood(stood, seen.mid, 1.65f, 1.2f);
            case "market":
                float a = n * 1.05f;
                var from = plan.market + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (plan.marketRadius - 3f);
                return Stood(from, plan.market);
            case "drop":
                var over = plan.streets.Where(o => !o.main && o.level && o.Length > 50f).SelectMany(o => Enumerable.Range(3, Math.Max(0, o.way.points.Count - 9)).Select(q => (o, q))).OrderByDescending(o => plan.furniture.Count(f => f.kind == "ledge rail" && (f.at - Flat(o.o.way.points[o.q + 3])).magnitude < 11f) * 10f + Mathf.Min(40f, o.o.way.points[o.q].y) * 0.5f + 4f * plan.plots.Count(h => (h.at - Flat(o.o.way.points[o.q + 3])).magnitude < 14f)).ElementAt(n);
                return Stood(Flat(over.o.way.points[over.q]), Flat(over.o.way.points[over.q + 5]), 1.65f, 1.1f);
            case "pan":
                var pump = plan.furniture.Where(f => f.kind == "windpump" && plan.pans.Any(o => o.Off(f.at) < 8f)).ElementAtOrDefault(n);
                if (pump != null)
                {
                    var hers = plan.pans.OrderBy(o => o.Off(pump.at)).First();
                    var foot = plan.streets.SelectMany(o => o.way.points).Select(q => new Vector2(q.x, q.z)).OrderBy(q => Mathf.Abs((q - pump.at).magnitude - 15f) + hers.Off(q)).First();
                    return Stood(foot, Vector2.Lerp(pump.at, hers.mid, 0.35f), 1.65f, 0.9f);
                }
                var near = plan.pans.OrderByDescending(o => Mathf.Min(6, plan.plots.Count(q => (q.at - o.mid).magnitude < 42f)) * 1000f + o.wide * o.deep).ElementAt(n);
                var onDike = plan.streets.SelectMany(o => o.way.points).Where(q => near.Off(new Vector2(q.x, q.z)) < 9f && plan.plots.All(h => new SquareOblong(h.at, h.front, h.width, h.depth).Off(new Vector2(q.x, q.z)) > 1f)).OrderByDescending(q => plan.plots.Min(h => new SquareOblong(h.at, h.front, h.width, h.depth).Off(Vector2.Lerp(new Vector2(q.x, q.z), near.mid, 0.3f)))).First();
                return Stood(new Vector2(onDike.x, onDike.z), near.mid, 1.65f, -1.2f);
            case "main": return Along(plan.streets.Where(s => s.main && s.Length > 40f).OrderBy(Off));
            case "middle":
                var whole = (plan.Main ?? plan.streets[0]).way.points;
                Vector3 here1 = whole[whole.Count / 2], ahead = whole[Math.Min(whole.Count - 1, whole.Count / 2 + 3)];
                return Stood(new Vector2(here1.x, here1.z), new Vector2(ahead.x, ahead.z), 1.65f, 1.65f);
            case "side": return Along(plan.streets.Where(s => !StreetUpkeep.Lane(s) && s.rank == RoadRank.Minor && s.Length > 40f).OrderBy(Off));
            case "lane": return Along(plan.streets.Where(s => StreetUpkeep.Lane(s) && s.Length > 30f && Off(s) > 120f).OrderBy(Off));
            case "forsaken":
                var f = paved.upkeep.forsaken[n];
                var by = plan.streets.OrderBy(s => s.way.Nearest(f, out _)).First();
                var way2 = new Vector2(by.way.points[^1].x - by.way.points[0].x, by.way.points[^1].z - by.way.points[0].z).normalized;
                return Stood(f - way2 * 9f, f + way2 * 2f);
            case "meet":
                var lanes = plan.streets.Where(s => StreetUpkeep.Lane(s) && s.Length > 14f && Off(s) > 60f).SelectMany(s => new[] { (s, at: At(s, 0f, out var w0), way: w0), (s, at: At(s, 1f, out var w1), way: -w1) }).Where(m => plan.streets.Any(o => o.rank == RoadRank.Minor && !StreetUpkeep.Lane(o) && o.way.Nearest(m.at, out _) < o.way.halfWidth + 0.5f)).OrderBy(m => Off(m.s)).ToList();
                var here = lanes[n % lanes.Count];
                return Stood(here.at + here.way * 7f + new Vector2(here.way.y, -here.way.x) * 0.5f, here.at - here.way * 1f, 1.65f, 0f);
            case "rim":
                float turn = n * 0.6f;
                Vector2 outward = new(Mathf.Sin(turn), Mathf.Cos(turn)), along = new(outward.y, -outward.x);
                var edge = plan.market + outward * (plan.marketRadius - 2f);
                return Stood(edge, edge + along * 9f + outward * 0.5f, 1.65f, 0f);
            case "square":
            case "over":
                var square = plan.areas.Where(CityPlaces.IsPlace).OrderByDescending(p => p.radius).ElementAt(n);
                var way3 = (plan.market - square.at).normalized;
                var stand = square.at + way3 * (word == "over" ? square.radius * 1.5f + 6f : square.radius - 1.5f);
                return word == "over" ? (new Vector3(stand.x, Mathf.Max(ground(stand), ground(square.at)) + square.radius * 0.8f, stand.y), new Vector3(square.at.x, ground(square.at), square.at.y)) : Stood(stand, square.at);
            case "quay": return Stood(plan.quay - plan.seaward * 14f, plan.quay - plan.seaward * 40f);
            case "roof":
                var at = plan.market + (plan.market - plan.quay).normalized * (plan.marketRadius + 8f);
                return (new Vector3(at.x, Mathf.Max(0f, ground(at)) + (plan.theme.afloat ? 17f : 13f), at.y), new Vector3(plan.market.x, Mathf.Max(0f, ground(plan.market)), plan.market.y));
            case "kit":
                var home = plan.plots.Where(h => h.type.kit == name.Split('-', 2)[1].Replace('_', ' ')).OrderBy(h => (h.at - plan.market).magnitude).First();
                Vector2 front = home.Building + home.front * (home.BuildingDepth * 0.5f), nook = front + home.Side * (home.BuildingWidth * 0.5f), off = nook + (home.front * 1.6f + home.Side).normalized * 9f;
                return Stood(off, home.Building, 1.65f, 3f);
            case "wall":
            case "cut":
                bool cut = word == "cut";
                Vector2 Before(EarthworksLaid.Piece p) => p.mid + p.front * 5f + new Vector2(p.front.y, -p.front.x) * 1.5f;
                bool Clear(EarthworksLaid.Piece p) => Mathf.Abs(ground(Before(p)) - p.foot) < 1f && works.pieces.All(o => (o.mid - Before(p)).magnitude > 3.8f);
                var piece = works.pieces.Where(p => p.face == cut && !p.street && p.length > 2f && Clear(p)).OrderByDescending(p => Mathf.Min(p.high, cut ? 3.8f : 2.6f) - 0.02f * (p.mid - plan.market).magnitude).ElementAt(n * 9);
                var before = Before(piece);
                return (new Vector3(before.x, ground(before) + 1.65f, before.y), new Vector3(piece.mid.x, cut ? piece.y + 1.5f : piece.y - 0.9f, piece.mid.y));
            default:
                if (!name.Contains('>')) return others(name);
                var v = name.Split('>').Select(x => x.Split(':').Select(y => float.Parse(y, Inv)).ToArray()).ToArray();
                Vector3 On(float[] w) => new(w[0], Mathf.Max(0f, ground(new Vector2(w[0], w[1]))) + w[2], w[1]);
                return (On(v[0]), On(v[1]));
        }
    }

    void Map(string file)
    {
        using var into = new StreamWriter(file);
        foreach (var s in plan.streets) into.WriteLine($"street\t{s.name}\t{s.rank}\t{s.kind}\t{s.main}\t{s.level}\t{s.way.halfWidth}\t{string.Join(" ", s.way.points.Select(p => string.Format(Inv, "{0:0.0},{1:0.0},{2:0.0}", p.x, p.y, p.z)))}");
        foreach (var a in plan.areas) into.WriteLine($"area\t{a.kind}\t{a.at.x:0.0},{a.at.y:0.0}\t{a.radius}\t{a.width}\t{a.depth}\t{a.top}");
        foreach (var k in blocks.kits) into.WriteLine(string.Format(Inv, "kit\t{0}\t{1:0.0},{2:0.0},{3:0.0}\t{4:0}\t{5:0.0} x {6:0.0}\t{7}", k.recipe.type, k.corner.x, k.corner.y, k.corner.z, Mathf.Atan2((k.turn * Vector3.forward).x, (k.turn * Vector3.forward).z) * Mathf.Rad2Deg, k.recipe.frontage, k.recipe.depth, k.plot?.street?.name));
        foreach (var b in blocks.made) into.WriteLine($"made\t{b.mid.x:0.0},{b.mid.y:0.0}\t{b.wide}\t{b.deep}");
    }
}
