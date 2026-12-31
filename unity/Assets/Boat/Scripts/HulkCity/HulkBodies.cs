using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A city of ships as bodies (#1794), each with a place and a turn of its own and its parts told from there: every ship, every section of deck (two rafts, and what stands on them), every boat, and what reaches from one of these to another, a brow or a deck plank alone, the ropes, fenders, sails, lanterns and washing by the square they hang in. All of it as on a calm; the frame of a body is the pack's own, set at the water's level under its middle, so that a swell's rise and slope there are its place and its turn. Beside them what feet stand on, for whoever places a person or a sign, the lamps, the smoke holes and the posts a boat is made fast to.
public static class HulkBodies
{
    public const int RaftsASection = 2;
    public const float Hangs = 16f, BollardEvery = 9f;
    static readonly string[] Hung = { "a lashing", "a fender", "a line of lanterns", "a sail over the street", "washing" }, Crossing = { "a plank between the rafts", "steps between the rafts", "the gangway", "the west gangway", "the boat bridge", "the boat bridge's posts" };

    sealed class Section
    {
        public ShipBody body;
        public readonly List<Vector2> rafts = new();

        public Vector2 Middle => rafts.Aggregate(Vector2.zero, (s, r) => s + r) / rafts.Count;
    }

    static Section Nearest(List<Section> of, Vector2 at) => of.OrderBy(s => s.rafts.Min(r => (r - at).sqrMagnitude)).First();

    public static ShipsMade Of(HulkCity city, CityPlan plan)
    {
        var made = new ShipsMade { met = HulkLandingGround.Met, stepped = HulkSteps.Lay, glows = RigShapes.Lamp };
        var plots = new Dictionary<string, CityPlot>();
        if (plan != null)
            foreach (var p in plan.plots)
                if (p.use != null) plots[p.use] = p;
        Ships(city, made, plots);
        Between(city, made, HulkWorks.Pieces(city.pack, HulkSwell.Calm));
        if (city.pack.dock is { } dock) Dock(city, made, dock, plan?.shipyard);
        Walked(city, made);
        Lit(made);
        return made;
    }

    static ShipBody Body(HulkCity city, ShipsMade made, ShipBodyKind kind, string name, Vector2 at)
    {
        var b = new ShipBody { kind = kind, name = name, at = city.World(new Vector3(at.x, 0f, at.y)), turn = city.Turn };
        made.bodies.Add(b);
        return b;
    }

    static void Part(ShipBody b, Vector2 of, KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored = false) => b.parts.Add(new ShipPart(r, corner - new Vector3(of.x, 0f, of.y), turn, mirrored));

    static void Ships(HulkCity city, ShipsMade made, Dictionary<string, CityPlot> plots)
    {
        var p = city.Plan;
        var recipes = new KitRecipe[p.buildings.Count];
        LowWork.For(0, recipes.Length, k => recipes[k] = HulkLandingKit.Make(p.buildings[k], p));
        for (int k = 0; k < recipes.Length; k++)
        {
            var b = p.buildings[k];
            var stand = HulkLanding.Stand(b, HulkSwell.Calm);
            var body = Body(city, made, ShipBodyKind.Ship, b.household.name, b.at);
            body.plot = plots.TryGetValue(b.household.name, out var plot) ? plot : null;
            Part(body, b.at, recipes[k], stand.corner, stand.turn, b.mirrored);
        }
        foreach (var s in city.pack.through)
        {
            var (at, turn) = HulkThrough.Stand(s, HulkSwell.Calm);
            Part(Body(city, made, ShipBodyKind.Ship, "the ship the street runs through", s.at), s.at, HulkThrough.Make(s.length, city.recipe.pack.street, 7), at, turn);
        }
        foreach (var y in city.pack.yards.Where(y => y.kind == HulkYardKind.Green))
        {
            var (at, turn) = HulkThrough.Stand(y.Lies, HulkSwell.Calm);
            Part(Body(city, made, ShipBodyKind.Ship, y.name, y.at), y.at, HulkLandingTown.GrassShip(), at, turn);
        }
    }

    const string Raft = "a raft of ";

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static Dictionary<string, List<Section>> Sections(HulkCity city, ShipsMade made, List<(KitRecipe recipe, Vector3 corner, float turn)> pieces)
    {
        var sections = new Dictionary<string, List<Section>>();
        foreach (var way in pieces.Where(q => q.recipe.type.StartsWith(Raft)).GroupBy(q => q.recipe.type.Substring(Raft.Length)))
        {
            var list = sections[way.Key] = new List<Section>();
            var rafts = way.ToList();
            for (int k = 0; k < rafts.Count; k += RaftsASection)
            {
                var its = rafts.Skip(k).Take(RaftsASection).ToList();
                var middle = its.Aggregate(Vector2.zero, (s, q) => s + Flat(q.corner)) / its.Count;
                var section = new Section { body = Body(city, made, ShipBodyKind.Deck, way.Key, middle) };
                section.rafts.AddRange(its.Select(q => Flat(q.corner)));
                foreach (var q in its) Part(section.body, middle, q.recipe, q.corner, Quaternion.Euler(0f, q.turn, 0f));
                list.Add(section);
            }
        }
        return sections;
    }

    static void Between(HulkCity city, ShipsMade made, List<(KitRecipe recipe, Vector3 corner, float turn)> pieces)
    {
        var p = city.Plan;
        var sections = Sections(city, made, pieces);
        var hung = new Dictionary<(int, int), (ShipBody body, Vector2 at)>();
        var brows = p.ways.Where(w => w.kind == HulkWayKind.Door).ToList();
        int brow = 0, span = 0;
        void Put(ShipBody body, Vector2 of, (KitRecipe recipe, Vector3 corner, float turn) q) => Part(body, of, q.recipe, q.corner, Quaternion.Euler(0f, q.turn, 0f));
        void Alone((KitRecipe recipe, Vector3 corner, float turn) q, ShipBodyKind kind, string name, string from, string to)
        {
            var body = Body(city, made, kind, name, Flat(q.corner));
            (body.from, body.to) = (from, to);
            Put(body, Flat(q.corner), q);
        }
        void OnADeck((KitRecipe recipe, Vector3 corner, float turn) q)
        {
            var at = Flat(q.corner);
            var on = Nearest(sections[p.DeckUnder(at).name], at);
            Put(on.body, on.Middle, q);
        }
        foreach (var q in pieces.Where(q => !q.recipe.type.StartsWith(Raft)))
        {
            string type = q.recipe.type;
            var at = Flat(q.corner);
            if (type == "a brow")
            {
                var w = brows[brow++];
                Alone(q, ShipBodyKind.Between, w.name, w.name.Substring(0, w.name.LastIndexOf("'s ", System.StringComparison.Ordinal)), p.DeckUnder(w.line[^1]).name);
            }
            else if (type == "a deck plank") Alone(q, ShipBodyKind.Between, type, p.spans[span].from.hull, p.spans[span++].to.hull);
            else if (System.Array.IndexOf(Crossing, type) >= 0) Alone(q, ShipBodyKind.Between, type, null, null);
            else if (System.Array.IndexOf(Hung, type) >= 0)
            {
                var key = (Mathf.FloorToInt(at.x / Hangs), Mathf.FloorToInt(at.y / Hangs));
                if (!hung.TryGetValue(key, out var there)) hung[key] = there = (Body(city, made, ShipBodyKind.Between, "ropes and cloths", at), at);
                Put(there.body, there.at, q);
            }
            else if (p.OffDeck(at) > 0.75f && q.corner.y < 0.6f) Alone(q, ShipBodyKind.Boat, type, null, null);
            else OnADeck(q);
        }
        Bollards(city, made, sections);
    }

    static void Bollards(HulkCity city, ShipsMade made, Dictionary<string, List<Section>> sections)
    {
        var p = city.Plan;
        string piece = KitBuildings.Face(HulkKit.Id)?.StreetPiece("bollard");
        foreach (var name in new[] { HulkPack.Quay, HulkLanding.FingerName, "the ship's berth", "the boatmen's finger" })
        {
            var w = p.Way(name);
            float length = HulkLanding.LengthOf(w.line);
            int side = 1;
            for (float s = 2f; s < length - 0.6f; s += BollardEvery, side = -side)
            {
                var on = HulkLanding.Along(w.line, s, out var way);
                var out_ = new Vector2(way.y, -way.x) * side;
                if (name == HulkPack.Quay && out_.y < 0f) out_ = -out_;
                var at = on + out_ * (w.half - 0.45f);
                if (p.ways.Any(o => o.Afloat && o != w && o.Off(at) < 1.1f) || p.OffHulls(at) < 0.6f) continue;
                float up = HulkLandingWorks.Level(w, s);
                var section = Nearest(sections[name], at);
                if (piece != null && KitBuildings.Furniture(HulkKit.Id, piece) is { } bitts)
                {
                    var turn = Quaternion.LookRotation(new Vector3(-out_.x, 0f, -out_.y));
                    Part(section.body, section.Middle, bitts, new Vector3(at.x, up, at.y) - turn * new Vector3(bitts.frontage * 0.5f, 0f, bitts.depth * 0.5f), turn);
                }
                made.bollards.Add(city.World(new Vector3(at.x, up, at.y)));
            }
        }
    }

    static void Dock(HulkCity city, ShipsMade made, HulkDock dock, CityPlot plot)
    {
        var r = KitBuildings.Make(HulkKit.Id, plot?.type.kit ?? "breaking yard", CityThemes.YardWide, CityThemes.YardDeep, 1);
        var body = Body(city, made, ShipBodyKind.Dock, "the breaking yard", dock.at);
        body.plot = plot;
        var corner = dock.Head + dock.Across * (CityThemes.YardWide * 0.5f);
        Part(body, dock.at, r, new Vector3(corner.x, Afloat(r), corner.y), Quaternion.LookRotation(new Vector3(-dock.front.x, 0f, -dock.front.y)));
    }

    static float Afloat(KitRecipe r) => r.Rides ? -r.waterline : 0f;

    static void Walked(HulkCity city, ShipsMade made)
    {
        foreach (var w in city.Plan.ways.Where(w => HulkTold.Walked(city.pack, w)))
            for (int i = 1; i < w.line.Length; i++)
            {
                Vector2 a = city.place.World(w.line[i - 1]), b = city.place.World(w.line[i]), way = (b - a).normalized;
                float past = w.Afloat && w.line.Length > 2 ? w.half * 0.5f : 0f;
                made.walked.Add(new ShipDeck(a - way * (i > 1 ? past : 0f), b + way * (i < w.line.Length - 1 ? past : 0f), w.half, w.up[i - 1], w.up[i]));
            }
        foreach (var b in city.Plan.buildings.Where(b => b.kit is HulkLandingKit.Flagship or HulkLandingKit.CutHull or HulkLandingKit.Loft))
            made.walked.Add(new ShipDeck(city.place.World(b.at - b.front * (b.deep * 0.5f)), city.place.World(b.at + b.front * (b.deep * 0.5f)), b.wide * 0.5f, b.floor, b.floor));
        if (city.pack.dock is not { } dock) return;
        made.walked.Add(new ShipDeck(city.place.World(dock.Head), city.place.World(dock.Head - dock.front * HulkCityHomes.YardHead), CityThemes.YardWide * 0.5f, CityPlans.Freeboard, CityPlans.Freeboard));
    }

    const SolidShape Lantern = SolidShape.Dome;

    static bool Within(KitStorey s, Vector3 p) => p.x > s.lo.x && p.x < s.hi.x && p.y > s.lo.y && p.y < s.hi.y && p.z > s.lo.z && p.z < s.hi.z;

    static void Lit(ShipsMade made)
    {
        foreach (var b in made.bodies)
            foreach (var q in b.parts) Lit(made, b, q);
    }

    static void Lit(ShipsMade made, ShipBody b, ShipPart q)
    {
        foreach (var g in q.recipe.glows)
        {
            var at = b.at + b.turn * (q.corner + q.turn * (q.mirrored ? new Vector3(q.recipe.frontage - g.at.x, g.at.y, g.at.z) : g.at));
            if (g.look == CityLooks.SmokeHole) made.fires.Add(at);
            else if (g.look == RigShapes.Lamp && g.shape == Lantern && !q.recipe.storeys.Exists(s => Within(s, g.at))) made.lamps.Add((at, b.name == HulkLanding.Flag));
        }
    }
}
