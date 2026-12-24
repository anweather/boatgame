using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fishing quarter's things as the building kit's plain parts (C145): each cottage rubble stone (or boards on a stone plinth) under a hipped thatch, a door and small windows, a chimney at one end, a step at its door (a village house's footing going down to the ground where it falls away, its step laid as stones, CottageDress; a boarded shed or barn battened over its boards, tarred or grey, its wide door's leaves ledged and braced, one sometimes stood open; frames round a washed house's openings tarred or worn and uneven, laid in layers a hand apart so each casts on the next, as the user's wall-shadow picture: the frame FrameProud off the wall, its head further, a sill board SillProud out under a window, an open shutter ShutterOff off the wall, a batten BattenProud over its boards; a washed house's foot a damp plinth PlinthProud out that the wall steps back from, and about half the limewashed houses timber-framed, Timbered: a sole plate on the plinth, a wall plate under the eaves, posts every StudEvery and a rail across, all TimberProud off the wash and stopping short of the openings); post-and-rail or wattle fences, each post on its own ground; boats of tarred planks drawn up, some turned over; net racks of poles with nets hung; a landing stage of planks on posts; woodpiles, barrels, crates, baskets, work tables, benches, pots, coils of rope and oars by the doors and the water; the green's swing and benches. All in the kit's plain looks (stone, planks, tarred planks, poles, logs, thatch, mat, rope), laid in one KitMesh in the ground's frame (or, made at a distance level, in cells of Cell metres, the furniture inside in FineCell's, the plain levels leaving the furniture and yard things out: lod-r1); at each gateway a village's way cuts through a bound, two gate stoops of stone in a wall's gap or two gateposts and an open barred gate in a fence's (Gate, C149).
public static class QuarterPieces
{
    public const string Houses = "houses", Furniture = "furniture inside", Yards = "yard things", Bounds = "walls and fences", Work = "boats, racks, work";
    public const float Cell = 40f, FineCell = 10f, InsideTo = 22f, FringeTo = 70f, NearTo = 160f, MiddleTo = 520f, SkylineTo = 1600f, SkylineLeast = 1.6f;
    public static readonly KitLevel Near = new(Cell, FineCell, Furniture, Yards, false), Middle = new(Cell, FineCell, Furniture, Yards, true), Skyline = new(Cell, FineCell, Furniture, Yards, true, SkylineLeast);
    const string City = "plain";

    static float U(int i, int j, int salt) => 0.5f + 0.5f * TestGround.Hash(i, j, salt);

    public static KitMesh Built(QuarterPlan plan, Func<float, float, float> height)
    {
        var mesh = KitMesh.Made();
        var lived = CottageInteriors.Of(FishingQuarter.Key);
        var seeds = new HashSet<int>(lived.Select(l => l.cottage.seed));
        mesh.Mark(Houses);
        foreach (var h in plan.houses) House(mesh, h, seeds.Contains(h.seed));
        mesh.Mark(Furniture);
        if (!mesh.leavesWithin) foreach (var l in lived) ThingPieces.Inside(mesh, l, plan.houses.First(h => h.seed == l.cottage.seed).eaves);
        mesh.Mark(Yards);
        if (!mesh.leavesWithin) ThingPieces.Yard(mesh, YardPlan.Lay(YardSites.Of(YardSites.Quarter)), height, YardSites.Quarter.Length * 7919);
        mesh.Mark(Bounds);
        for (int i = 0; i < plan.fences.Count; i++) Fence(mesh, plan.fences[i], plan.wattle[i], height, i);
        mesh.Mark(Work);
        int n = 0;
        foreach (var (at, heading, over) in plan.boats) Boat(mesh, at, heading, over, height, n++);
        foreach (var (from, to) in plan.racks) Rack(mesh, from, to, height, n++);
        foreach (var (kind, at, turn) in plan.things) Thing(mesh, kind, at, turn, height, n++);
        Landing(mesh, plan.landing.from, plan.landing.to, height);
        Green(mesh, plan.green, plan.greenTurn, height);
        mesh.Mark(null);
        return mesh;
    }

    public static KitRecipe Kinds(SettlementBuilding h, Func<Vector2, float> below = null) => SettlementKinds.Make(h, below);

    public const string Building = "building", Piece = "piece";

    public static KitMesh Village(SettlementPlan v, Func<float, float, float> height, string key = null)
    {
        var mesh = KitMesh.Made();
        var lived = key != null ? CottageInteriors.Of(key) : new List<InteriorLayout>();
        var seeds = new HashSet<int>(lived.Select(l => l.cottage.seed));
        mesh.Mark(Houses);
        var furnished = new List<(int building, KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)>();
        void Kit(SettlementBuilding h, int i)
        {
            var r = SettlementKinds.Make(h, CottageDress.Below(h, height));
            var (corner, turn) = PlaceList.Find(v.key)?.stands(h, 0f) ?? MadePlace.Upright(h);
            mesh.Add(r, corner, turn, h.mirrored);
            if (r.inside.Count > 0) furnished.Add((i, r, corner, turn, h.mirrored));
        }
        for (int i = 0; i < v.buildings.Count; i++)
        {
            var h = v.buildings[i];
            mesh.Owner(Building, i);
            if (h.kit != null) Kit(h, i);
            else Dressed(mesh, h, CottageDress.Below(h, height), seeds.Contains(h.seed), v.buildings);
        }
        mesh.Mark(Furniture);
        if (!mesh.leavesWithin)
            foreach (var l in lived)
            {
                int i = v.buildings.FindIndex(h => h.seed == l.cottage.seed);
                mesh.Owner(Building, i);
                ThingPieces.Inside(mesh, l, v.buildings[i].eaves);
            }
        foreach (var (i, r, corner, turn, mirrored) in furnished)
        {
            mesh.Owner(Building, i);
            mesh.AddInside(r, corner, turn, mirrored);
        }
        mesh.Owner(null);
        mesh.Mark(Yards);
        string yard = key?.Replace("-village", "");
        if (!mesh.leavesWithin && yard != null && Array.IndexOf(YardSites.All, yard) >= 0) ThingPieces.Yard(mesh, YardPlan.Lay(YardSites.Of(yard)), height, yard.Length * 7919);
        mesh.Mark(Bounds);
        int n = 0;
        foreach (var (line, kind) in v.bounds)
            for (int i = 1; i < line.Length; i++)
            {
                var piece = new[] { line[i - 1], line[i] };
                if (FieldWalls.Laid(kind)) DryStone(mesh, piece, kind, height, n++);
                else if (kind == VillageBound.Paling) Paling(mesh, piece, height, n++);
                else Fence(mesh, piece, kind == VillageBound.Wattle, height, n++);
            }
        foreach (var (at, along, half, kind) in v.gates) Gate(mesh, at, along, half, kind, height, n++, v.bounds);
        mesh.Mark(Work);
        for (int i = 0; i < v.pieces.Count; i++)
        {
            var (recipe, corner, turn) = v.pieces[i];
            mesh.Owner(Piece, i);
            mesh.Add(recipe, float.IsNaN(corner.y) ? new Vector3(corner.x, height(corner.x, corner.z), corner.z) : corner, Quaternion.Euler(0f, turn, 0f));
        }
        mesh.Owner(null);
        foreach (var (at, heading, over) in v.boats) Boat(mesh, at, heading, over, height, n++);
        foreach (var (from, to) in v.racks) Rack(mesh, from, to, height, n++, key == TundraVillage.Key);
        foreach (var (kind, at, turn) in v.things) Thing(mesh, kind, at, turn, height, n++);
        mesh.Mark(null);
        return mesh;
    }

    public static QuarterThing ThingNamed(string name)
    {
        string s = name.ToLowerInvariant();
        if (s.Contains("sledge") || s.Contains("sled")) return QuarterThing.Sledge;
        if (s.Contains("antler")) return QuarterThing.Antlers;
        if (s.Contains("bone")) return QuarterThing.Bones;
        if (s.Contains("netheap")) return QuarterThing.NetHeap;
        if (s.Contains("harpoon")) return QuarterThing.Oars;
        if (s.Contains("trough")) return QuarterThing.Trough;
        if (s.Contains("hurdle")) return QuarterThing.Hurdle;
        if (s == "stones") return QuarterThing.Stones;
        if (s == "tub") return QuarterThing.Tub;
        if (s.Contains("wood") || s.Contains("log") || s.Contains("faggot")) return QuarterThing.Woodpile;
        if (s.Contains("barrel") || s.Contains("butt") || s.Contains("bucket") || s.Contains("cask")) return QuarterThing.Barrel;
        if (s.Contains("pot") || s.Contains("creel") || s.Contains("float")) return QuarterThing.Pot;
        if (s.Contains("basket") || s.Contains("net")) return QuarterThing.Basket;
        if (s.Contains("bench") || s.Contains("seat")) return QuarterThing.Bench;
        if (s.Contains("rope") || s.Contains("coil")) return QuarterThing.Coil;
        if (s.Contains("oar") || s.Contains("mast") || s.Contains("ladder") || s.Contains("pole")) return QuarterThing.Oars;
        if (s.Contains("table") || s.Contains("trestle") || s.Contains("block") || s.Contains("cart") || s.Contains("barrow")) return QuarterThing.Table;
        return QuarterThing.Crate;
    }

    static void DryStone(KitMesh mesh, Vector2[] line, VillageBound kind, Func<float, float, float> height, int seed)
    {
        var a = line[0];
        var b = line[line.Length - 1];
        float length = Vector2.Distance(a, b);
        if (length < 0.3f) return;
        var dir = (b - a) / length;
        var across = new Vector2(-dir.y, dir.x);
        float baseY = height(a.x, a.y);
        bool bank = kind == VillageBound.HedgeBank;
        float top = FieldWalls.Top(kind), footHalf = FieldWalls.Half(kind, 0f);
        var r = Recipe(bank ? "hedge bank" : "dry-stone wall", seed);
        int k = 0;
        for (float x = 0f; x < length - 0.05f; k++)
        {
            float to = Mathf.Min(length, x + 0.9f);
            var p = a + dir * ((x + to) * 0.5f);
            float y = FieldWalls.Foot(height, p, across, footHalf) - baseY;
            float half = FieldWalls.Half(kind, top * 0.5f) - 0.1f;
            r.Begin(KitPart.Wall, CityLooks.Damp);
            r.Add(SolidShape.Box, CityLooks.Damp, new Vector3((x + to) * 0.5f, y + (top - 0.2f) * 0.5f, 0f), new Vector3(to - x + 0.02f, top + 0.2f - 0.06f, half * 2f), Quaternion.identity);
            if (bank)
            {
                r.Begin(KitPart.Pitch, CityLooks.Turf);
                float hump = FieldWalls.TurfHigh * (0.85f + 0.3f * U(k, seed, 791));
                r.Add(SolidShape.Round, CityLooks.Turf, new Vector3((x + to) * 0.5f, y + top - 0.05f, 0f), new Vector3(hump * 2f, to - x + 0.25f, FieldWalls.BankTopHalf * 2f + 0.12f), Quaternion.Euler(0f, 0f, 90f));
            }
            x = to;
        }
        Put(mesh, r, a, baseY, FishingQuarter.Bearing(across));
    }

    static void Paling(KitMesh mesh, Vector2[] line, Func<float, float, float> height, int seed)
    {
        var a = line[0];
        var b = line[line.Length - 1];
        float length = Vector2.Distance(a, b);
        if (length < 0.3f) return;
        var dir = (b - a) / length;
        float baseY = height(a.x, a.y);
        var r = Recipe("paling", seed);
        int k = 0;
        for (float x = 0.05f; x < length; x += 0.17f, k++)
        {
            var p = a + dir * x;
            float y = height(p.x, p.y) - baseY;
            float high = 1f + 0.06f * TestGround.Hash(k, seed, 781);
            r.Begin(KitPart.Plank, CityLooks.WornPlank);
            r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(x, y - 0.2f + high * 0.5f, 0.04f), new Vector3(0.1f, high + 0.2f, 0.025f), Quaternion.Euler(0f, 0f, 2.5f * TestGround.Hash(k, seed, 783)));
        }
        float yEnd = height(b.x, b.y) - baseY;
        foreach (float ry in new[] { 0.3f, 0.75f }) KitParts.Beam(r, CityLooks.WornPlank, new Vector3(0f, ry, 0f), new Vector3(length, yEnd + ry, 0f), 0.06f, false);
        Put(mesh, r, a, baseY, FishingQuarter.Bearing(new Vector2(-dir.y, dir.x)));
    }

    public static IEnumerable<TestTree> Trees(QuarterPlan plan, Func<float, float, float> height)
    {
        var along = new Vector2(Mathf.Cos(plan.greenTurn * Mathf.Deg2Rad), -Mathf.Sin(plan.greenTurn * Mathf.Deg2Rad));
        var back = new Vector2(Mathf.Sin(plan.greenTurn * Mathf.Deg2Rad), Mathf.Cos(plan.greenTurn * Mathf.Deg2Rad));
        foreach (var p in new[] { plan.green + along * 8f + back * 5f, plan.green - along * 9f + back * 3f })
            yield return new TestTree(new Vector3(p.x, height(p.x, p.y), p.y), 9f, 3.4f, 0.32f, 0.04f, 37f * p.x, 0.5f, TestTreeKind.Broadleaf, TestSpecies.Alder, 2f);
    }

    static KitRecipe Recipe(string type, int seed) => new(City, type, BuildingRole.PoorHouse, false, 1f, 1f, seed);

    static void Put(KitMesh mesh, KitRecipe r, Vector2 at, float y, float turn) => mesh.Add(r, new Vector3(at.x, y - Settle, at.y), Quaternion.Euler(0f, turn, 0f));

    const float Settle = 0.06f;

    static void House(KitMesh mesh, QuarterHouse h, bool open)
    {
        var corner = h.pad.World(new Vector2(-h.wide * 0.5f, -h.pad.deep * 0.5f + FishingQuarter.Apron));
        Cottage(mesh, corner, h.pad.turn, h.pad.floor, h.wide, h.deep, h.eaves, h.rise, h.doorAt, h.boards ? CityLooks.WornPlank : CityLooks.Rubble, CityLooks.Thatch, h.chimney, h.seed, open);
    }

    public static void Cottage(KitMesh mesh, Vector2 corner, float turn, float floor, float wide, float deep, float eaves, float rise, float doorAt, string wall, string roof, bool chimney, int seed, bool open = false)
    {
        var r = new KitRecipe(City, "cottage", BuildingRole.PoorHouse, false, wide, deep, seed);
        bool boards = wall == CityLooks.WornPlank || wall == CityLooks.Log;
        float t = boards ? 0.12f : 0.5f;
        float plinth = boards ? 0.45f : 0f;
        float window = 0.6f + 0.15f * U(seed, 1, 701);
        float other = doorAt > wide * 0.5f ? Mathf.Max(0.35f, doorAt - 1.3f) : Mathf.Min(wide - window - 0.35f, doorAt + 1.6f);
        var openings = new List<KitOpening> { new(doorAt, 0.9f, 1.85f, 0f, open) };
        if (wide > 4.4f) openings.Add(new KitOpening(other, window, 0.6f, 1f, open));
        KitParts.Wall(r, wall, null, CityLooks.Damp, Vector3.zero, true, wide, eaves, t, plinth, openings.ToArray());
        KitParts.Wall(r, wall, null, CityLooks.Damp, new Vector3(0f, 0f, deep - t), true, wide, eaves, t, plinth);
        KitParts.Wall(r, wall, null, CityLooks.Damp, new Vector3(0f, 0f, t), false, deep - 2f * t, eaves, t, plinth, new KitOpening((deep - 2f * t) * 0.5f - 0.3f, 0.55f, 0.5f, 1.1f, open));
        KitParts.Wall(r, wall, null, CityLooks.Damp, new Vector3(wide - t, 0f, t), false, deep - 2f * t, eaves, t, plinth);
        if (boards)
            for (float x = 0f; x <= wide + 0.01f; x += wide / Mathf.Max(1, Mathf.Round(wide / 1.6f)))
                KitParts.Post(r, CityLooks.Pole, new Vector3(Mathf.Clamp(x, 0.08f, wide - 0.08f), 0f, -0.05f), eaves, 0.14f);
        Seat(r, wide, deep, t, seed);
        if (roof == CityLooks.Thatch) CottageRoof.Thatched(r, U(seed, 9, 721) < 0.6f ? CityLooks.OldThatch : roof, wall, CityLooks.Lining, wide, deep, eaves, rise, t, seed, open);
        else KitParts.ShingleRoof(r, roof, wall, new Vector3(-0.35f, eaves - 0.05f, -0.35f), wide + 0.7f, deep + 0.7f, rise, false);
        if (chimney)
        {
            float cx = U(seed, 2, 703) < 0.5f ? 0.15f : wide - 0.85f;
            r.Begin(KitPart.Wall, CityLooks.Rubble);
            r.Box(CityLooks.Rubble, new Vector3(cx, eaves - 0.3f, deep * 0.5f - 0.35f), new Vector3(cx + 0.7f, eaves + rise + (roof == CityLooks.Thatch ? 0.75f : 0.5f), deep * 0.5f + 0.35f));
        }
        r.Begin(KitPart.Floor, CityLooks.Stone);
        r.Box(CityLooks.Stone, new Vector3(doorAt - 0.1f, -0.25f, -0.6f), new Vector3(doorAt + 1f, 0.06f, 0f));
        if (open)
        {
            var sided = new List<(int side, KitOpening o)>();
            foreach (var o in openings) sided.Add((0, o));
            sided.Add((2, new KitOpening((deep - 2f * t) * 0.5f - 0.3f, 0.55f, 0.5f, 1.1f, true)));
            Lined(r, wide, deep, t, eaves, sided);
        }
        mesh.Add(r, new Vector3(corner.x, floor, corner.y), Quaternion.Euler(0f, turn, 0f));
    }

    public const float GableBoard = 0.21f, GableSunk = 0.12f;

    static void AFrame(KitMesh mesh, KitRecipe r, SettlementBuilding h, string look, List<(int side, KitOpening o)> openings, Func<Vector2, float> below)
    {
        float wide = h.wide, deep = h.deep, t = CottageDress.Thick(h.walling), half = wide * 0.5f;
        r.Begin(KitPart.Wall, look);
        for (int side = 0; side < 2; side++)
        {
            float z0 = side == 0 ? 0f : deep - t, z1 = z0 + t;
            var holes = openings.FindAll(p => p.side == side).ConvertAll(p => p.o);
            int k = 0;
            for (float x = 0f; x < wide - 0.02f; k++)
            {
                float x1 = Mathf.Min(wide, x + GableBoard * (0.75f + 0.5f * U(h.seed, side * 97 + k, 771)));
                if (wide - x1 < 0.08f) x1 = wide;
                float mid = (x + x1) * 0.5f;
                float top = h.eaves + (half - Mathf.Abs(mid - half)) * h.rise / half - 0.04f - 0.05f * U(h.seed, side * 97 + k, 773);
                float y = -GableSunk;
                foreach (var o in holes)
                {
                    if (x1 <= o.at + 0.01f || x >= o.at + o.wide - 0.01f) continue;
                    if (o.sill > y + 0.05f) r.Box(look, new Vector3(x + 0.005f, y, z0), new Vector3(x1 - 0.005f, o.sill, z1));
                    y = o.sill + o.high;
                }
                if (top > y + 0.05f) r.Box(look, new Vector3(x + 0.005f, y, z0 - 0.01f * U(h.seed, side * 97 + k, 775)), new Vector3(x1 - 0.005f, top, z1));
                x = x1;
            }
            r.Begin(KitPart.Beam, CityLooks.OldLog);
            foreach (var o in holes)
            {
                r.Box(CityLooks.OldLog, new Vector3(o.at - 0.12f, o.sill + o.high, z0 - 0.04f), new Vector3(o.at + o.wide + 0.12f, o.sill + o.high + 0.13f, z1 + 0.02f));
                r.Box(CityLooks.OldLog, new Vector3(o.at - 0.1f, o.sill - (o.IsDoor ? GableSunk : 0.06f), z0 - 0.03f), new Vector3(o.at, o.sill + o.high, z1 + 0.01f));
                r.Box(CityLooks.OldLog, new Vector3(o.at + o.wide, o.sill - (o.IsDoor ? GableSunk : 0.06f), z0 - 0.03f), new Vector3(o.at + o.wide + 0.1f, o.sill + o.high, z1 + 0.01f));
            }
            r.Begin(KitPart.Wall, look);
        }
        Seat(r, wide, deep, t, h.seed, below, -0.03f);
        var corner = CottageDress.Corner(h);
        var turn = Quaternion.Euler(0f, h.Turn, 0f);
        mesh.Add(r, new Vector3(corner.x, h.floor, corner.y), turn);
        var roof = new KitRecipe(City, "cottage roof", BuildingRole.PoorHouse, false, deep, wide, h.seed);
        CottageRoof.Thatched(roof, h.roof, look, CityLooks.Lining, deep, wide, h.eaves, h.rise, t, h.seed, false, CottageRoof.Verge, CottageRoof.Verge, false);
        mesh.Add(roof, new Vector3(corner.x, h.floor, corner.y) + turn * new Vector3(wide, 0f, 0f), Quaternion.Euler(0f, h.Turn - 90f, 0f));
    }

    static void Dressed(KitMesh mesh, SettlementBuilding h, Func<Vector2, float> below, bool open, IReadOnlyList<SettlementBuilding> all)
    {
        var w = h.walling;
        bool boards = CottageDress.Boards(w);
        string look = CottageDress.Look(w, h.seed);
        float t = CottageDress.Thick(w);
        float plinth = boards ? 0.45f : 0f;
        float doorAt = CottageDress.DoorAt(h);
        var openings = CottageDress.Openings(h, doorAt);
        if (open) openings = openings.ConvertAll(p => (p.side, p.o.Opened()));
        var r = new KitRecipe(City, "cottage", BuildingRole.PoorHouse, false, h.wide, h.deep, h.seed);
        float wide = h.wide, deep = h.deep, eaves = h.eaves;
        if (h.AFrame)
        {
            AFrame(mesh, r, h, look, openings, below);
            return;
        }
        KitParts.Wall(r, look, null, CityLooks.Damp, Vector3.zero, true, wide, eaves, t, plinth, CottageDress.On(openings, 0));
        KitParts.Wall(r, look, null, CityLooks.Damp, new Vector3(0f, 0f, deep - t), true, wide, eaves, t, plinth, CottageDress.On(openings, 1));
        KitParts.Wall(r, look, null, CityLooks.Damp, new Vector3(0f, 0f, t), false, deep - 2f * t, eaves, t, plinth, CottageDress.On(openings, 2));
        KitParts.Wall(r, look, null, CityLooks.Damp, new Vector3(wide - t, 0f, t), false, deep - 2f * t, eaves, t, plinth, CottageDress.On(openings, 3));
        if (w is VillageWalling.RubbleAndLog or VillageWalling.Log)
        {
            float from = w == VillageWalling.Log ? plinth : CottageDress.LogFrom;
            Logs(r, h, openings, from);
            foreach (var (side, o) in openings)
                if (o.sill >= from - 0.05f || (o.IsDoor && w == VillageWalling.Log)) Cased(r, side, o, wide, deep, t, h.seed);
        }
        if (boards && Lapped(h)) Lap(r, h, openings, plinth);
        else if (boards) Boarded(r, h, openings, plinth);
        if (w is VillageWalling.Limewash or VillageWalling.Cob)
        {
            foreach (var (side, o) in openings) Frame(r, side, o, wide, deep, t, h.seed);
            foreach (var (side, o) in openings) Revealed(r, side, o, wide, deep, t, RevealLook(look));
            Plinth(r, openings, wide, deep, t);
            if (Timbered(h)) Timber(r, h, openings, wide, deep, t, eaves);
        }
        if (w is not (VillageWalling.Log or VillageWalling.RubbleAndLog))
            foreach (var (side, o) in openings) Shutter(r, side, o, wide, deep, t, h.seed, w is VillageWalling.Limewash or VillageWalling.Cob);
        Seat(r, wide, deep, t, h.seed, below, -0.03f);
        string gable = w is VillageWalling.Rubble or VillageWalling.RubbleAndLog ? CityLooks.Rubble : look;
        float vergeLo = Abuts(h, all, -ShingleVerge) ? 0f : CottageRoof.Verge, vergeHi = Abuts(h, all, wide + ShingleVerge) ? 0f : CottageRoof.Verge;
        if (h.roof == CityLooks.Thatch) CottageRoof.Thatched(r, U(h.seed, 9, 721) < 0.65f ? CityLooks.OldThatch : h.roof, gable, CityLooks.Lining, wide, deep, eaves, h.rise, t, h.seed, open, vergeLo, vergeHi);
        else if (h.roof == CityLooks.Turf) CottageRoof.Thatched(r, CityLooks.Turf, gable, CityLooks.Lining, wide, deep, eaves, h.rise, t, h.seed, open, vergeLo, vergeHi);
        else
        {
            float lo = vergeLo > 0f ? ShingleVerge : 0f, hi = vergeHi > 0f ? ShingleVerge : 0f;
            KitParts.ShingleRoof(r, h.roof, gable, new Vector3(-lo, eaves - 0.05f, -ShingleVerge), wide + lo + hi, deep + 2f * ShingleVerge, h.rise, false);
            if (open) CottageRoof.Underneath(r, CityLooks.Lining, wide, deep, eaves - CottageRoof.UnderShingle, h.rise, t, CottageRoof.Pitch(deep, h.rise));
        }
        if (h.chimney)
        {
            float cx = U(h.seed, 2, 703) < 0.5f ? 0.15f : wide - 0.85f;
            r.Begin(KitPart.Wall, CityLooks.Rubble);
            r.Box(CityLooks.Rubble, new Vector3(cx, eaves - 0.3f, deep * 0.5f - 0.35f), new Vector3(cx + 0.7f, eaves + h.rise + (h.roof is CityLooks.Thatch or CityLooks.Turf ? 0.75f : 0.5f), deep * 0.5f + 0.35f));
        }
        if (open) Lined(r, wide, deep, t, eaves, openings);
        mesh.Add(r, new Vector3(CottageDress.Corner(h).x, h.floor, CottageDress.Corner(h).y), Quaternion.Euler(0f, h.Turn, 0f));
    }

    public const float LiningThick = 0.015f, ShingleVerge = 0.35f, AbutPast = 0.1f;

    public static bool Abuts(SettlementBuilding h, IReadOnlyList<SettlementBuilding> all, float x)
    {
        foreach (var o in all)
            if (Touches(h, o, x)) return true;
        return false;
    }

    public static List<int> Joined(SettlementBuilding h, IReadOnlyList<SettlementBuilding> all)
    {
        var list = new List<int>();
        for (int i = 0; i < all.Count; i++)
            if (Touches(h, all[i], -ShingleVerge) || Touches(h, all[i], h.wide + ShingleVerge)) list.Add(i);
        return list;
    }

    static bool Touches(SettlementBuilding h, SettlementBuilding o, float x)
    {
        var corner = CottageDress.Corner(h);
        if (o.seed == h.seed && o.wide == h.wide && o.deep == h.deep && CottageDress.Corner(o) == corner) return false;
        var turn = Quaternion.Euler(0f, h.Turn, 0f);
        var back = Quaternion.Euler(0f, -o.Turn, 0f);
        var oc = CottageDress.Corner(o);
        foreach (float share in new[] { 0.2f, 0.5f, 0.8f })
        {
            var w = turn * new Vector3(x, 0f, h.deep * share);
            var p = back * new Vector3(corner.x + w.x - oc.x, 0f, corner.y + w.z - oc.y);
            if (p.x > -AbutPast && p.x < o.wide + AbutPast && p.z > -AbutPast && p.z < o.deep + AbutPast) return true;
        }
        return false;
    }

    static void Lined(KitRecipe r, float wide, float deep, float t, float eaves, List<(int side, KitOpening o)> openings)
    {
        KitOpening[] On(int side, float shift) => openings.FindAll(p => p.side == side).ConvertAll(p => new KitOpening(p.o.at - shift, p.o.wide, p.o.high, p.o.sill, true)).ToArray();
        float l = LiningThick, high = eaves - 0.02f;
        KitParts.Wall(r, CityLooks.Lining, null, null, new Vector3(t, 0f, t), true, wide - 2f * t, high, l, 0f, On(0, t));
        KitParts.Wall(r, CityLooks.Lining, null, null, new Vector3(t, 0f, deep - t - l), true, wide - 2f * t, high, l, 0f, On(1, t));
        KitParts.Wall(r, CityLooks.Lining, null, null, new Vector3(t, 0f, t), false, deep - 2f * t, high, l, 0f, On(2, 0f));
        KitParts.Wall(r, CityLooks.Lining, null, null, new Vector3(wide - t - l, 0f, t), false, deep - 2f * t, high, l, 0f, On(3, 0f));
    }

    public const float LogThick = 0.24f, LogPast = 0.22f;

    static void Logs(KitRecipe r, SettlementBuilding h, List<(int side, KitOpening o)> openings, float from)
    {
        string logs = CottageDress.LogLook(h.seed);
        float wide = h.wide, deep = h.deep, eaves = h.eaves, t = CottageDress.Thick(h.walling);
        r.Begin(KitPart.Wall, logs);
        int row = 0;
        for (float y = from; y < eaves - 0.05f; y += LogThick, row++)
            for (int side = 0; side < 4; side++)
            {
                bool alongX = side < 2;
                float lift = alongX ? 0f : LogThick * 0.5f;
                float d = Mathf.Min(LogThick, eaves - y) * (0.9f + 0.15f * U(row, side + h.seed * 4, 821));
                float lo = y + lift, hi = lo + d;
                if (hi > eaves + 0.02f) continue;
                float length = alongX ? wide : deep;
                float shift = alongX ? 0f : t;
                var pieces = new List<(float a, float b)> { (-LogPast - 0.06f * U(row, side, 823), length + LogPast + 0.06f * U(row, side, 825)) };
                foreach (var (sd, o) in openings)
                {
                    if (sd != side || hi <= o.sill + 0.02f || lo >= o.sill + o.high - 0.02f) continue;
                    float a0 = o.at + shift, a1 = o.at + shift + o.wide;
                    var next = new List<(float a, float b)>();
                    foreach (var (a, b) in pieces)
                    {
                        if (b <= a0 || a >= a1) { next.Add((a, b)); continue; }
                        if (a < a0) next.Add((a, a0));
                        if (b > a1) next.Add((a1, b));
                    }
                    pieces = next;
                }
                foreach (var (a, b) in pieces)
                {
                    if (b - a < 0.15f) continue;
                    float mid = (a + b) * 0.5f, at = (lo + hi) * 0.5f;
                    var size = new Vector3(d, b - a, d * 1.1f);
                    if (side == 0) r.Add(SolidShape.Smooth, logs, new Vector3(mid, at, -0.04f), size, Quaternion.Euler(0f, 0f, 90f));
                    else if (side == 1) r.Add(SolidShape.Smooth, logs, new Vector3(mid, at, deep + 0.04f), size, Quaternion.Euler(0f, 0f, 90f));
                    else if (side == 2) r.Add(SolidShape.Smooth, logs, new Vector3(-0.04f, at, mid), new Vector3(d * 1.1f, b - a, d), Quaternion.Euler(90f, 0f, 0f));
                    else r.Add(SolidShape.Smooth, logs, new Vector3(wide + 0.04f, at, mid), new Vector3(d * 1.1f, b - a, d), Quaternion.Euler(90f, 0f, 0f));
                }
            }
    }

    public const float BattenEvery = 0.3f, Batten = 0.06f, BattenProud = 0.05f;

    static void Boarded(KitRecipe r, SettlementBuilding h, List<(int side, KitOpening o)> openings, float plinth, bool battened = true)
    {
        int seed = h.seed;
        string look = h.walling == VillageWalling.Log ? CityLooks.WornPlank : CottageDress.PlankLook(seed);
        float wide = h.wide, deep = h.deep, eaves = h.eaves, t = CottageDress.Thick(h.walling);
        r.Begin(KitPart.Plank, look);
        for (int side = 0; side < 4 && battened && h.walling == VillageWalling.Plank; side++)
        {
            bool alongX = side < 2;
            float length = alongX ? wide : deep - 2f * t;
            int k = 0;
            for (float a = 0.12f; a < length - 0.05f; a += BattenEvery * (0.85f + 0.3f * U(seed, side * 97 + k, 803)), k++)
            {
                bool cut = false;
                foreach (var (sd, o) in openings) if (sd == side && a > o.at - 0.05f && a < o.at + o.wide + 0.05f && o.sill < 0.5f) cut = true;
                float bottom = plinth - 0.03f + 0.04f * U(seed, side * 97 + k, 805);
                float top = eaves - 0.02f;
                if (cut)
                {
                    foreach (var (sd, o) in openings) if (sd == side && a > o.at - 0.05f && a < o.at + o.wide + 0.05f) bottom = Mathf.Max(bottom, o.sill + o.high + 0.04f);
                    if (top - bottom < 0.1f) continue;
                }
                float w = Batten * (0.8f + 0.4f * U(seed, side * 97 + k, 807));
                Vector3 lo, hi;
                if (side == 0) { lo = new Vector3(a - w * 0.5f, bottom, -BattenProud); hi = new Vector3(a + w * 0.5f, top, 0.01f); }
                else if (side == 1) { lo = new Vector3(a - w * 0.5f, bottom, deep - 0.01f); hi = new Vector3(a + w * 0.5f, top, deep + BattenProud); }
                else if (side == 2) { lo = new Vector3(-BattenProud, bottom, t + a - w * 0.5f); hi = new Vector3(0.01f, top, t + a + w * 0.5f); }
                else { lo = new Vector3(wide - 0.01f, bottom, t + a - w * 0.5f); hi = new Vector3(wide + BattenProud, top, t + a + w * 0.5f); }
                r.Box(look, lo, hi);
            }
        }
        foreach (var (side, o) in openings)
        {
            if (side != 0 || !o.IsDoor) continue;
            bool open = U(seed, 2, 809) < 0.35f;
            int leaves = o.wide > 1.5f ? 2 : 1;
            string leaf = U(seed, 3, 811) < 0.5f ? look : CityLooks.WornPlank;
            r.Begin(KitPart.Plank, leaf);
            for (int i = 0; i < leaves; i++)
            {
                if (open && i == leaves - 1) continue;
                float from = o.at + o.wide * i / leaves + 0.01f, to = o.at + o.wide * (i + 1) / leaves - 0.01f;
                float z = 0.05f;
                r.Box(leaf, new Vector3(from, 0.03f, z), new Vector3(to, o.high - 0.02f, z + 0.04f));
                foreach (float y in new[] { 0.3f, o.high - 0.35f }) r.Box(leaf, new Vector3(from + 0.06f, y, z - 0.035f), new Vector3(to - 0.06f, y + 0.12f, z));
                float span = to - from - 0.12f, rise = o.high - 0.77f;
                float slant = Mathf.Atan2(rise, span) * Mathf.Rad2Deg * (i % 2 == 0 ? 1f : -1f);
                r.Add(SolidShape.Box, leaf, new Vector3((from + to) * 0.5f, 0.42f + rise * 0.5f, z - 0.02f), new Vector3(Mathf.Sqrt(span * span + rise * rise), 0.1f, 0.03f), Quaternion.Euler(0f, 0f, slant));
            }
        }
    }

    static void Frame(KitRecipe r, int side, KitOpening o, float wide, float deep, float t, int seed, float face = 0f)
    {
        string look = CityLooks.WornPlank;
        r.Begin(KitPart.Post, look);
        float lo = o.sill, hi = o.sill + o.high;
        int salt = (int)(o.at * 13f) + side * 7;
        float bar = FrameBar + 0.02f * U(seed, salt, 709), frameProud = face + FrameProud + 0.02f * U(seed, salt, 711);
        void Piece(float a0, float a1, float y0, float y1, float proud)
        {
            Vector3 p0, p1;
            if (side == 0) { p0 = new Vector3(a0, y0, -proud); p1 = new Vector3(a1, y1, 0.02f); }
            else if (side == 1) { p0 = new Vector3(a0, y0, deep - 0.02f); p1 = new Vector3(a1, y1, deep + proud); }
            else if (side == 2) { p0 = new Vector3(-proud, y0, t + a0); p1 = new Vector3(0.02f, y1, t + a1); }
            else { p0 = new Vector3(wide - 0.02f, y0, t + a0); p1 = new Vector3(wide + proud, y1, t + a1); }
            r.Box(look, Vector3.Min(p0, p1), Vector3.Max(p0, p1));
        }
        float sag = 0.025f * TestGround.Hash(seed, salt, 713);
        Piece(o.at - bar, o.at, lo - (o.IsDoor ? 0f : bar), hi + bar + sag, frameProud);
        Piece(o.at + o.wide, o.at + o.wide + bar * (0.85f + 0.3f * U(seed, salt, 715)), lo - (o.IsDoor ? 0f : bar), hi + bar - sag, frameProud);
        Piece(o.at - bar - 0.02f, o.at + o.wide + bar + 0.02f, hi + bar + sag * 0.5f - HeadDeep, hi + bar + sag * 0.5f, frameProud + HeadPast);
        if (!o.IsDoor) Piece(o.at - 0.01f, o.at + o.wide + 0.01f, lo - bar, lo, frameProud * 0.8f);
        if (!o.IsDoor) Piece(o.at - bar - SillPast, o.at + o.wide + bar + SillPast, lo - bar - SillDeep, lo - bar + 0.005f, face + SillProud + 0.02f * U(seed, salt, 717));
    }

    public const float TimberShare = 0.5f, TimberProud = 0.08f, Post = 0.16f, Plate = 0.18f, StudEvery = 1.15f, RailAt = 0.45f, PlinthHigh = 0.42f, PlinthProud = 0.06f;

    public static bool Timbered(SettlementBuilding h) => h.walling == VillageWalling.Limewash && !h.AFrame && U(h.seed, 21, 741) < TimberShare;

    static void Member(KitRecipe r, string look, int side, float a0, float a1, float y0, float y1, float proud, float wide, float deep, float t) =>
        Slab(r, look, side, a0, a1, y0, y1, proud, 0.02f, wide, deep, t);

    static void Slab(KitRecipe r, string look, int side, float a0, float a1, float y0, float y1, float outward, float inward, float wide, float deep, float t)
    {
        if (a1 - a0 < 0.005f || y1 - y0 < 0.005f) return;
        Vector3 p0, p1;
        if (side == 0) { p0 = new Vector3(a0, y0, -outward); p1 = new Vector3(a1, y1, inward); }
        else if (side == 1) { p0 = new Vector3(a0, y0, deep - inward); p1 = new Vector3(a1, y1, deep + outward); }
        else if (side == 2) { p0 = new Vector3(-outward, y0, t + a0); p1 = new Vector3(inward, y1, t + a1); }
        else { p0 = new Vector3(wide - inward, y0, t + a0); p1 = new Vector3(wide + outward, y1, t + a1); }
        r.Box(look, Vector3.Min(p0, p1), Vector3.Max(p0, p1));
    }

    public const float RevealSkin = 0.012f;

    public static string RevealLook(string wall) => wall == CityLooks.Limewash ? CityLooks.OldLimewash : CityLooks.Lining;

    static void Revealed(KitRecipe r, int side, KitOpening o, float wide, float deep, float t, string look)
    {
        if (o.IsDoor) return;
        r.Begin(KitPart.Wall, look);
        float back = t * 0.5f - KitParts.OpeningInset * 0.5f, lo = o.sill, hi = o.sill + o.high;
        Slab(r, look, side, o.at, o.at + RevealSkin, lo, hi, 0.005f, back, wide, deep, t);
        Slab(r, look, side, o.at + o.wide - RevealSkin, o.at + o.wide, lo, hi, 0.005f, back, wide, deep, t);
        Slab(r, look, side, o.at, o.at + o.wide, hi - RevealSkin, hi, 0.005f, back, wide, deep, t);
        Slab(r, look, side, o.at, o.at + o.wide, lo, lo + RevealSkin, 0.005f, back, wide, deep, t);
    }

    public const float CaseBar = 0.09f, CaseOut = 0.2f, CaseHead = 0.12f, CaseSillOut = 0.3f, CaseSill = 0.07f, CasePast = 0.1f;

    static void Cased(KitRecipe r, int side, KitOpening o, float wide, float deep, float t, int seed)
    {
        string look = U(seed, 24, 741) < 0.3f ? CityLooks.WornPlank : CityLooks.OldPlank;
        r.Begin(KitPart.Post, look);
        int salt = (int)(o.at * 13f) + side * 7;
        float inward = t * 0.5f + 0.01f, lo = o.sill, hi = o.sill + o.high, sag = 0.02f * TestGround.Hash(seed, salt, 745);
        Slab(r, look, side, o.at - CaseBar * 0.4f, o.at + CaseBar * 0.6f, o.IsDoor ? 0f : lo - CaseSill, hi + sag, CaseOut, inward, wide, deep, t);
        Slab(r, look, side, o.at + o.wide - CaseBar * 0.6f, o.at + o.wide + CaseBar * 0.4f, o.IsDoor ? 0f : lo - CaseSill, hi - sag, CaseOut, inward, wide, deep, t);
        Slab(r, look, side, o.at - CasePast, o.at + o.wide + CasePast, hi, hi + CaseHead, CaseOut + 0.03f, inward, wide, deep, t);
        if (!o.IsDoor) Slab(r, look, side, o.at - CasePast * 1.2f, o.at + o.wide + CasePast * 1.2f, lo - CaseSill, lo, CaseSillOut + 0.03f * U(seed, salt, 747), inward, wide, deep, t);
    }

    public const float LapShare = 0.5f, LapBoard = 0.2f, LapOver = 0.03f, LapProud = 0.055f, LapThick = 0.02f, CornerBoard = 0.12f;

    public static bool Lapped(SettlementBuilding h) => h.walling == VillageWalling.Plank && U(h.seed, 23, 741) < LapShare;

    static void Lap(KitRecipe r, SettlementBuilding h, List<(int side, KitOpening o)> openings, float plinth)
    {
        int seed = h.seed;
        string look = CottageDress.PlankLook(seed);
        float wide = h.wide, deep = h.deep, eaves = h.eaves, t = CottageDress.Thick(h.walling);
        float tilt = Mathf.Atan2(LapProud - LapThick * 0.5f, LapBoard) * Mathf.Rad2Deg;
        r.Begin(KitPart.Plank, look);
        for (int side = 0; side < 4; side++)
        {
            bool alongX = side < 2;
            float length = alongX ? wide : deep - 2f * t;
            float lo = alongX ? -LapProud : -t - LapProud, hi = alongX ? length + LapProud : length + t + LapProud;
            int row = 0;
            for (float y = plinth - 0.03f; y < eaves - 0.04f; y += LapBoard - LapOver, row++)
            {
                float y1 = Mathf.Min(y + LapBoard, eaves - 0.01f);
                var pieces = new List<(float a, float b)> { (lo, hi) };
                foreach (var (sd, o) in openings)
                {
                    if (sd != side || y1 <= o.sill + 0.01f || y >= o.sill + o.high - 0.01f) continue;
                    var next = new List<(float a, float b)>();
                    foreach (var (a, b) in pieces)
                    {
                        if (b <= o.at || a >= o.at + o.wide) { next.Add((a, b)); continue; }
                        if (a < o.at) next.Add((a, o.at));
                        if (b > o.at + o.wide) next.Add((o.at + o.wide, b));
                    }
                    pieces = next;
                }
                float lean = tilt * (0.85f + 0.3f * U(seed, side * 131 + row, 749));
                foreach (var (a, b) in pieces)
                {
                    if (b - a < 0.05f) continue;
                    float mid = (a + b) * 0.5f, at = (y + y1) * 0.5f, high = y1 - y, out_ = LapProud * 0.5f;
                    if (side == 0) r.Add(SolidShape.Box, look, new Vector3(mid, at, -out_), new Vector3(b - a, high, LapThick), Quaternion.Euler(lean, 0f, 0f));
                    else if (side == 1) r.Add(SolidShape.Box, look, new Vector3(mid, at, deep + out_), new Vector3(b - a, high, LapThick), Quaternion.Euler(-lean, 0f, 0f));
                    else if (side == 2) r.Add(SolidShape.Box, look, new Vector3(-out_, at, t + mid), new Vector3(LapThick, high, b - a), Quaternion.Euler(0f, 0f, -lean));
                    else r.Add(SolidShape.Box, look, new Vector3(wide + out_, at, t + mid), new Vector3(LapThick, high, b - a), Quaternion.Euler(0f, 0f, lean));
                }
            }
            float edge = alongX ? 0f : -t;
            Slab(r, look, side, edge - LapProud - 0.02f, edge + CornerBoard, plinth - 0.03f, eaves - 0.01f, LapProud + 0.025f, 0f, wide, deep, t);
            Slab(r, look, side, edge + length + (alongX ? 0f : 2f * t) - CornerBoard, edge + length + (alongX ? 0f : 2f * t) + LapProud + 0.02f, plinth - 0.03f, eaves - 0.01f, LapProud + 0.025f, 0f, wide, deep, t);
        }
        foreach (var (side, o) in openings) Frame(r, side, o, wide, deep, t, seed, LapProud);
        Boarded(r, h, openings, plinth, false);
    }

    static void Plinth(KitRecipe r, List<(int side, KitOpening o)> openings, float wide, float deep, float t)
    {
        r.Begin(KitPart.Footing, CityLooks.Damp);
        for (int side = 0; side < 4; side++)
        {
            float length = side < 2 ? wide : deep - 2f * t, from = side < 2 ? -PlinthProud : -t - PlinthProud, to = side < 2 ? length + PlinthProud : length + t + PlinthProud;
            float x = from;
            foreach (var (sd, o) in openings)
            {
                if (sd != side || !o.IsDoor) continue;
                Member(r, CityLooks.Damp, side, x, o.at, 0f, PlinthHigh, PlinthProud, wide, deep, t);
                x = o.at + o.wide;
            }
            Member(r, CityLooks.Damp, side, x, to, 0f, PlinthHigh, PlinthProud, wide, deep, t);
        }
    }

    static void Timber(KitRecipe r, SettlementBuilding h, List<(int side, KitOpening o)> openings, float wide, float deep, float t, float eaves)
    {
        string look = U(h.seed, 22, 741) < 0.5f ? CityLooks.Tarred : CityLooks.OldLog;
        r.Begin(KitPart.Beam, look);
        float sole = PlinthHigh, top = eaves;
        for (int side = 0; side < 4; side++)
        {
            float length = side < 2 ? wide : deep - 2f * t;
            float lo = side < 2 ? -TimberProud : -t, hi = side < 2 ? length + TimberProud : length + t;
            var holes = openings.FindAll(p => p.side == side).ConvertAll(p => p.o);
            bool Clear(float a0, float a1, float y0, float y1)
            {
                foreach (var o in holes)
                {
                    float b = o.IsDoor ? 0f : o.sill - 0.08f, e = o.sill + o.high + 0.1f;
                    if (a1 > o.at - 0.08f && a0 < o.at + o.wide + 0.08f && y1 > b && y0 < e) return false;
                }
                return true;
            }
            void Run(float y0, float y1, float proud)
            {
                float x = lo;
                for (float a = lo; a < hi; a += 0.05f)
                {
                    if (Clear(a, a + 0.05f, y0, y1)) continue;
                    Member(r, look, side, x, a, y0, y1, proud, wide, deep, t);
                    x = a + 0.05f;
                }
                Member(r, look, side, x, hi, y0, y1, proud, wide, deep, t);
            }
            Run(sole, sole + Plate * 0.8f, TimberProud);
            Run(top - Plate, top, TimberProud + 0.01f);
            float postLo = sole + Plate * 0.8f, postHi = top - Plate;
            var posts = new List<float> { lo + Post * 0.5f, hi - Post * 0.5f };
            int count = Mathf.Max(1, Mathf.RoundToInt(length / StudEvery));
            for (int k = 1; k < count; k++) posts.Add(length * k / count + 0.12f * TestGround.Hash(h.seed, side * 31 + k, 743));
            foreach (float p in posts)
                if (Clear(p - Post * 0.5f, p + Post * 0.5f, postLo, postHi)) Member(r, look, side, p - Post * 0.5f, p + Post * 0.5f, postLo, postHi, TimberProud, wide, deep, t);
            float rail = postLo + (postHi - postLo) * RailAt;
            Run(rail, rail + Post * 0.8f, TimberProud * 0.85f);
        }
    }

    public const float FrameBar = 0.06f, FrameProud = 0.045f, HeadDeep = 0.07f, HeadPast = 0.02f, SillProud = 0.1f, SillDeep = 0.05f, SillPast = 0.06f, ShutterThick = 0.035f, ShutterOff = 0.07f, ShutterShare = 0.55f;

    static void Shutter(KitRecipe r, int side, KitOpening o, float wide, float deep, float t, int seed, bool framed)
    {
        if (o.IsDoor) return;
        int salt = (int)(o.at * 17f) + side * 11;
        if (U(seed, salt, 731) > ShutterShare) return;
        string look = U(seed, salt, 733) < 0.3f ? CityLooks.Tarred : CityLooks.WornPlank;
        r.Begin(KitPart.Plank, look);
        bool pair = o.wide > 0.7f && U(seed, salt, 735) < 0.5f;
        float leaf = pair ? o.wide * 0.5f : o.wide;
        float past = framed ? FrameBar + 0.03f : 0.03f;
        float lo = o.sill - 0.01f, hi = o.sill + o.high + 0.01f;
        float length = side < 2 ? wide : deep - 2f * t;
        void Leaf(float a0, float a1, bool shut)
        {
            if (a0 < 0.02f || a1 > length - 0.02f) return;
            float off = shut ? 0f : ShutterOff;
            Board(a0, a1, lo, hi, off, off + ShutterThick);
            foreach (float y in new[] { lo + 0.12f, hi - 0.2f }) Board(a0 + 0.03f, a1 - 0.03f, y, y + 0.08f, off + ShutterThick, off + ShutterThick + 0.02f);
        }
        void Board(float a0, float a1, float y0, float y1, float out0, float out1)
        {
            Vector3 p0, p1;
            if (side == 0) { p0 = new Vector3(a0, y0, -out1); p1 = new Vector3(a1, y1, -out0); }
            else if (side == 1) { p0 = new Vector3(a0, y0, deep + out0); p1 = new Vector3(a1, y1, deep + out1); }
            else if (side == 2) { p0 = new Vector3(-out1, y0, t + a0); p1 = new Vector3(-out0, y1, t + a1); }
            else { p0 = new Vector3(wide + out0, y0, t + a0); p1 = new Vector3(wide + out1, y1, t + a1); }
            r.Box(look, Vector3.Min(p0, p1), Vector3.Max(p0, p1));
        }
        bool left = U(seed, salt, 737) < 0.5f;
        if (pair)
        {
            Leaf(o.at - past - leaf, o.at - past, false);
            Leaf(o.at + o.wide + past, o.at + o.wide + past + leaf, false);
        }
        else if (left) Leaf(o.at - past - leaf, o.at - past, false);
        else Leaf(o.at + o.wide + past, o.at + o.wide + past + leaf, false);
    }

    public const float Sunk = 0.3f, FootProud = 0.1f, FootShy = 0.005f;

    static void Seat(KitRecipe r, float wide, float deep, float t, int seed, Func<Vector2, float> below = null, float proud = FootProud)
    {
        r.Begin(KitPart.Footing, CityLooks.Damp);
        float thick = t + proud - FootShy;
        Side(r, CityLooks.Damp, new Vector2(-proud, -proud), new Vector2(wide + proud, -proud), thick, -Sunk, 0.1f, 0f, seed, -1f, 0f, below);
        Side(r, CityLooks.Damp, new Vector2(wide + proud, -proud), new Vector2(wide + proud, deep + proud), thick, -Sunk, 0.1f, 0f, seed + 1, -1f, 0f, below);
        Side(r, CityLooks.Damp, new Vector2(wide + proud, deep + proud), new Vector2(-proud, deep + proud), thick, -Sunk, 0.1f, 0f, seed + 2, -1f, 0f, below);
        Side(r, CityLooks.Damp, new Vector2(-proud, deep + proud), new Vector2(-proud, -proud), thick, -Sunk, 0.1f, 0f, seed + 3, -1f, 0f, below);
    }

    static void Side(KitRecipe r, string look, Vector2 a, Vector2 b, float thick, float lo, float hi, float jag, int seed, float gapFrom, float gapTo, Func<Vector2, float> below = null)
    {
        float length = Vector2.Distance(a, b);
        var along = (b - a) / length;
        var inward = new Vector2(-along.y, along.x);
        int k = 0;
        for (float x = 0f; x < length - 0.01f; k++)
        {
            float piece = Mathf.Min(length - x, 0.18f + 0.3f * U(k, seed, 787));
            float mid = x + piece * 0.5f;
            bool inGap = gapFrom >= 0f && mid > gapFrom && mid < gapTo;
            if (!inGap)
            {
                float top = hi + jag * TestGround.Hash(k, seed, 789);
                var c = a + along * mid + inward * (thick * 0.5f);
                float bottom = below == null ? lo : Mathf.Min(lo, below(a + along * mid - inward * 0.1f) + lo);
                float yaw = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;
                r.Add(SolidShape.Box, look, new Vector3(c.x, (bottom + top) * 0.5f, c.y), new Vector3(thick, top - bottom, piece + 0.01f), Quaternion.Euler(0f, yaw, 0f));
            }
            x += piece;
        }
    }

    public const float GateEndNear = 0.25f, GatePostHigh = 1.35f, GatePostThick = 0.16f, StoopHigh = 1.25f, StoopThick = 0.32f, LeafHigh = 1.05f, LeafSwung = 75f;

    static void Gate(KitMesh mesh, Vector2 at, Vector2 along, float half, VillageBound kind, Func<float, float, float> height, int seed, List<(Vector2[] line, VillageBound kind)> bounds)
    {
        bool Ends(Vector2 p)
        {
            foreach (var (line, _) in bounds)
                if ((line[0] - p).magnitude < GateEndNear || (line[line.Length - 1] - p).magnitude < GateEndNear) return true;
            return false;
        }
        if (!Ends(at - along * half) || !Ends(at + along * half)) return;
        var r = Recipe("gate", seed);
        bool stone = FieldWalls.Laid(kind);
        float baseY = height(at.x, at.y);
        var across = new Vector2(-along.y, along.x);
        for (int side = -1; side <= 1; side += 2)
        {
            var p = along * (side * (half + (stone ? StoopThick : GatePostThick) * 0.5f));
            float y = height(at.x + p.x, at.y + p.y) - baseY;
            if (stone)
            {
                r.Begin(KitPart.Post, CityLooks.Stone);
                r.Add(SolidShape.Box, CityLooks.Stone, new Vector3(p.x, y - 0.2f + (StoopHigh + 0.2f) * 0.5f, p.y), new Vector3(StoopThick, StoopHigh + 0.2f, StoopThick * 1.4f), Quaternion.Euler(0f, FishingQuarter.Bearing(across) + 4f * TestGround.Hash(side, seed, 941), 0f));
            }
            else
            {
                r.Begin(KitPart.Post, CityLooks.Pole);
                r.Add(SolidShape.Box, CityLooks.Pole, new Vector3(p.x, y - 0.3f + (GatePostHigh + 0.3f) * 0.5f, p.y), new Vector3(GatePostThick, GatePostHigh + 0.3f, GatePostThick), Quaternion.Euler(0f, FishingQuarter.Bearing(across), 0f));
            }
        }
        if (!stone)
        {
            float wide = half * 2f - 0.05f;
            var hinge = along * -half;
            float swing = FishingQuarter.Bearing(across) - 90f + LeafSwung * (TestGround.Hash(0, seed, 943) > 0f ? 1f : -1f);
            var leaf = Quaternion.Euler(0f, swing, 0f);
            float y = height(at.x + hinge.x, at.y + hinge.y) - baseY;
            r.Begin(KitPart.Plank, CityLooks.WornPlank);
            for (int bar = 0; bar < 4; bar++)
            {
                float by = y + 0.2f + bar * (LeafHigh - 0.25f) / 3f;
                var mid = leaf * new Vector3(wide * 0.5f, 0f, 0f);
                r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(hinge.x + mid.x, by, hinge.y + mid.z), new Vector3(wide, 0.07f, 0.035f), leaf);
            }
            var end = leaf * new Vector3(wide, 0f, 0f);
            r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(hinge.x + end.x, y + 0.2f + (LeafHigh - 0.2f) * 0.5f, hinge.y + end.z), new Vector3(0.07f, LeafHigh - 0.2f, 0.05f), leaf);
        }
        mesh.Add(r, new Vector3(at.x, baseY, at.y), Quaternion.identity);
    }

    static void Fence(KitMesh mesh, Vector2[] line, bool wattle, Func<float, float, float> height, int seed)
    {
        var a = line[0];
        var b = line[line.Length - 1];
        float length = Vector2.Distance(a, b);
        if (length < 0.3f) return;
        var dir = (b - a) / length;
        float turn = FishingQuarter.Bearing(new Vector2(-dir.y, dir.x));
        float baseY = height(a.x, a.y);
        var r = Recipe("fence", seed);
        float every = wattle ? 0.6f : 1.3f + 0.3f * U(seed, 0, 711);
        int posts = Mathf.Max(1, Mathf.CeilToInt(length / every));
        float top = wattle ? 0.95f : 1.05f;
        float lastY = 0f;
        for (int i = 0; i <= posts; i++)
        {
            float x = length * i / posts;
            var p = a + dir * x;
            float y = height(p.x, p.y) - baseY;
            float lean = 0.05f * TestGround.Hash(i, seed, 713);
            float high = top + 0.12f * TestGround.Hash(i, seed, 715) + 0.25f;
            r.Begin(KitPart.Post, CityLooks.Pole);
            r.Add(SolidShape.Round, CityLooks.Pole, new Vector3(x + lean * high * 0.5f, y - 0.25f + high * 0.5f, 0f), new Vector3(0.09f, high, 0.09f), Quaternion.Euler(0f, 0f, -lean * 57f));
            if (i > 0)
            {
                float x0 = length * (i - 1) / posts;
                if (wattle)
                {
                    for (int k = 0; k < 6; k++)
                    {
                        float ry = 0.12f + k * (top - 0.2f) / 5f;
                        KitParts.Beam(r, CityLooks.Mat, new Vector3(x0, lastY + ry, 0.04f * (k % 2 == 0 ? 1f : -1f)), new Vector3(x, y + ry, 0.04f * (k % 2 == 0 ? -1f : 1f)), 0.05f);
                    }
                }
                else
                    for (int k = 0; k < 2; k++)
                    {
                        if (U(i, seed * 3 + k, 717) < 0.12f) continue;
                        float ry = k == 0 ? 0.45f : top - 0.1f;
                        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(x0, lastY + ry, 0.06f), new Vector3(x, y + ry + 0.04f * TestGround.Hash(i, k, 719), 0.06f), 0.07f);
                    }
            }
            lastY = y;
        }
        Put(mesh, r, a, baseY, turn);
    }

    static void Boat(KitMesh mesh, Vector2 at, float heading, bool over, Func<float, float, float> height, int seed)
    {
        float length = 4.2f + 1.2f * U(seed, 0, 721), beam = 1.35f + 0.25f * U(seed, 1, 721), deep = 0.55f;
        var r = Recipe("boat", seed);
        float flip = over ? -1f : 1f, lift = over ? deep + 0.05f : 0.12f;
        Vector3 P(float x, float y, float z) => new(z, lift + flip * y, x);
        void Plank(float x0, float x1, float z0, float z1, float y, float tilt)
        {
            var c = (P(x0, y, z0) + P(x1, y, z1)) * 0.5f;
            float len = Vector2.Distance(new Vector2(x0, z0), new Vector2(x1, z1));
            float yaw = Mathf.Atan2(z1 - z0, x1 - x0) * Mathf.Rad2Deg;
            r.Begin(KitPart.Plank, CityLooks.Tarred);
            r.Add(SolidShape.Box, CityLooks.Tarred, c, new Vector3(0.045f, deep * 0.55f, len), Quaternion.Euler(0f, yaw, flip * tilt));
        }
        float half = beam * 0.5f, mid = length * 0.18f, bow = length * 0.5f, stern = -length * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int k = 0; k < 2; k++)
            {
                float y = 0.15f + k * deep * 0.42f, w = half * (0.82f + 0.18f * k);
                Plank(stern, mid, side * w * 0.9f, side * w, y, side * 18f);
                Plank(mid, bow, side * w, side * 0.06f, y, side * 18f);
            }
        r.Begin(KitPart.Plank, CityLooks.Tarred);
        r.Add(SolidShape.Box, CityLooks.Tarred, P((stern + bow) * 0.5f - 0.2f, 0.05f, 0f), new Vector3(half * 1.2f, 0.06f, length * 0.82f), Quaternion.identity);
        r.Box(CityLooks.Tarred, P(stern, 0.08f, -half * 0.85f) - new Vector3(0f, 0f, 0.03f), P(stern, deep, half * 0.85f) + new Vector3(0f, 0f, 0.03f));
        r.Begin(KitPart.Post, CityLooks.WornPlank);
        r.Add(SolidShape.Box, CityLooks.WornPlank, P(bow - 0.05f, deep * 0.5f, 0f), new Vector3(0.08f, deep + 0.15f, 0.1f), Quaternion.Euler(0f, 0f, 0f));
        if (!over)
            foreach (float x in new[] { -0.6f, 0.5f })
            {
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                r.Box(CityLooks.WornPlank, P(x - 0.11f, deep * 0.62f, -half * 0.82f), P(x + 0.11f, deep * 0.68f, half * 0.82f));
            }
        float y0 = height(at.x, at.y);
        var dir = new Vector2(Mathf.Sin(heading * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad));
        var fore = at + dir * length * 0.4f;
        var aft = at - dir * length * 0.4f;
        float pitch = Mathf.Atan2(height(fore.x, fore.y) - height(aft.x, aft.y), length * 0.8f) * Mathf.Rad2Deg;
        mesh.Add(r, new Vector3(at.x, y0 - 0.05f, at.y), Quaternion.Euler(0f, heading, 0f) * Quaternion.Euler(-pitch, 0f, 4f * TestGround.Hash(seed, 2, 723)));
    }

    static void Rack(KitMesh mesh, Vector2 from, Vector2 to, Func<float, float, float> height, int seed, bool fish = false)
    {
        float length = Vector2.Distance(from, to);
        var dir = (to - from) / length;
        var r = Recipe("net rack", seed);
        float y0 = height(from.x, from.y);
        int posts = length > 3.5f ? 3 : 2;
        float top = 2f + 0.2f * U(seed, 0, 731);
        for (int i = 0; i < posts; i++)
        {
            float x = length * i / (posts - 1);
            var p = from + dir * x;
            KitParts.Post(r, CityLooks.Pole, new Vector3(x, height(p.x, p.y) - y0 - 0.3f, 0f), top + 0.3f, 0.12f);
        }
        float yEnd = height(to.x, to.y) - y0;
        KitParts.Beam(r, CityLooks.Pole, new Vector3(-0.2f, top - 0.05f, 0f), new Vector3(length + 0.2f, yEnd + top - 0.05f, 0f), 0.08f);
        if (fish)
        {
            float low = top - FishTier;
            KitParts.Beam(r, CityLooks.Pole, new Vector3(-0.2f, low - 0.05f, 0f), new Vector3(length + 0.2f, yEnd + low - 0.05f, 0f), 0.07f);
            r.Begin(KitPart.Panel, CityLooks.Stockfish);
            foreach (float tier in new[] { top, low })
                for (float x = 0.15f; x < length - 0.1f; x += FishEvery)
                {
                    int k = (int)(x * 37f + tier * 11f);
                    if (U(seed, k, 761) < 0.12f) continue;
                    float y = Mathf.Lerp(0f, yEnd, x / length) + tier - 0.06f;
                    for (int side = -1; side <= 1; side += 2) Fish(r, new Vector3(x + 0.03f * TestGround.Hash(k, side, 763), y, side * 0.035f), 0.85f + 0.3f * U(k, side + seed, 765), 5f * TestGround.Hash(k, side, 767), side);
                }
            Put(mesh, r, from, y0, FishingQuarter.Bearing(new Vector2(-dir.y, dir.x)));
            return;
        }
        int nets = 2 + (int)(2f * U(seed, 1, 733));
        for (int k = 0; k < nets; k++)
        {
            float x0 = length * k / nets + 0.1f, x1 = length * (k + 1) / nets - 0.1f;
            float drop = 1.1f + 0.5f * U(seed, k, 735);
            float y = Mathf.Lerp(0f, yEnd, (x0 + x1) * 0.5f / length) + top - 0.08f;
            r.Begin(KitPart.Panel, CityLooks.Net);
            for (float x = x0; x < x1 - 0.05f; x += 0.16f)
            {
                float hang = drop * (0.8f + 0.25f * Mathf.Sin((x - x0) / (x1 - x0) * Mathf.PI)) * (0.9f + 0.1f * TestGround.Hash((int)(x * 50f), k, 739));
                r.Add(SolidShape.Box, CityLooks.Net, new Vector3(x + 0.05f, y - hang * 0.5f, 0.04f * TestGround.Hash((int)(x * 50f), seed, 737)), new Vector3(0.09f, hang, 0.02f), Quaternion.Euler(4f * TestGround.Hash(k, (int)(x * 50f), 741), 0f, 0f));
            }
            r.Add(SolidShape.Box, CityLooks.Net, new Vector3((x0 + x1) * 0.5f, y - 0.05f, -0.06f), new Vector3(x1 - x0, 0.12f, 0.1f), Quaternion.identity);
        }
        Put(mesh, r, from, y0, FishingQuarter.Bearing(new Vector2(-dir.y, dir.x)));
    }

    public const float FishEvery = 0.2f, FishTier = 0.75f;

    static readonly float[] FishWide = { 0.026f, 0.042f, 0.06f, 0.076f, 0.088f, 0.096f, 0.098f, 0.09f, 0.074f };
    public const float FishLong = 0.6f, FishFlat = 0.012f, FishTwist = 3.5f, FishHead = 0.05f;

    static void Fish(KitRecipe r, Vector3 hang, float size, float swing, int side)
    {
        var turn = Quaternion.Euler(side * 4f, 0f, swing);
        string look = CityLooks.Stockfish;
        foreach (int fan in new[] { -1, 1 })
            r.Add(SolidShape.Box, look, hang + turn * new Vector3(fan * 0.026f * size, 0.005f, 0f), new Vector3(0.026f * size, 0.07f * size, FishFlat), turn * Quaternion.Euler(0f, 0f, fan * 32f));
        float from = -0.04f * size, step = (FishLong - 0.04f) * size / FishWide.Length;
        for (int k = 0; k < FishWide.Length; k++)
        {
            var twist = turn * Quaternion.Euler(0f, side * FishTwist * k, 0f);
            r.Add(SolidShape.Box, look, hang + turn * new Vector3(0f, from - step * (k + 0.5f), 0f), new Vector3(FishWide[k] * size, step * 1.06f, FishFlat * (1f + 0.3f * Mathf.Min(k, 6))), twist);
        }
        var mouth = hang + turn * new Vector3(0f, from - step * FishWide.Length - FishHead * 0.3f * size, 0f);
        foreach (int jaw in new[] { -1, 1 })
            r.Add(SolidShape.Box, look, mouth + turn * new Vector3(jaw * 0.022f * size, 0f, 0f), new Vector3(0.026f * size, FishHead * size, FishFlat * 2.2f), turn * Quaternion.Euler(0f, 0f, -jaw * 14f));
        r.Add(SolidShape.Box, CityLooks.Soot, hang + turn * new Vector3(0f, from - step * (FishWide.Length - 2.5f), 0f), new Vector3(0.012f * size, step * 3f, FishFlat * 2.9f), turn);
    }

    static readonly Vector3[] AntlerBeam = { new(-0.05f, 0.2f, 0.08f), new(-0.16f, 0.42f, 0.16f), new(-0.21f, 0.66f, 0.29f), new(-0.15f, 0.88f, 0.41f), new(-0.03f, 1f, 0.45f) };
    static readonly float[] AntlerThick = { 0.06f, 0.05f, 0.04f, 0.032f };
    static readonly Quaternion AntlerFace = Quaternion.Euler(0f, 50f, 0f);

    static void Antlers(KitRecipe r, int seed)
    {
        r.Begin(KitPart.Beam, CityLooks.OldLimewash);
        for (int side = -1; side <= 1; side += 2)
        {
            float grow = 0.9f + 0.2f * U(seed, side, 771);
            Vector3 At(Vector3 p) => AntlerFace * new Vector3(p.x * grow, p.y * grow, side * p.z * grow);
            Vector3 Jit(Vector3 p, int k) => At(p) + 0.02f * new Vector3(TestGround.Hash(seed, side * 7 + k, 773), 0f, TestGround.Hash(seed, side * 11 + k, 775));
            var beam = new Vector3[AntlerBeam.Length];
            for (int k = 0; k < beam.Length; k++) beam[k] = k == 0 ? At(AntlerBeam[0]) : Jit(AntlerBeam[k], k);
            for (int k = 0; k + 1 < beam.Length; k++) KitParts.Beam(r, CityLooks.OldLimewash, beam[k], beam[k + 1], AntlerThick[k]);
            var brow = Vector3.Lerp(beam[0], beam[1], 0.3f);
            var browTip = brow + At(new Vector3(0.17f, 0.02f, -0.06f));
            KitParts.Beam(r, CityLooks.OldLimewash, brow, browTip, 0.026f);
            r.Add(SolidShape.Box, CityLooks.OldLimewash, browTip + At(new Vector3(0.03f, 0.02f, 0f)), new Vector3(0.12f, 0.13f, 0.018f), AntlerFace * Quaternion.Euler(0f, side * 10f, -20f));
            var bez = Vector3.Lerp(beam[1], beam[2], 0.45f);
            KitParts.Beam(r, CityLooks.OldLimewash, bez, bez + At(new Vector3(0.11f, 0.06f, -0.02f)), 0.02f);
            r.Add(SolidShape.Box, CityLooks.OldLimewash, beam[4] + At(new Vector3(0.02f, 0.02f, -0.02f)), new Vector3(0.16f, 0.09f, 0.02f), AntlerFace * Quaternion.Euler(0f, side * 25f, 12f));
            KitParts.Beam(r, CityLooks.OldLimewash, beam[4], beam[4] + At(new Vector3(-0.04f, 0.12f, 0.03f)), 0.018f);
        }
        r.Add(SolidShape.Round, CityLooks.OldLimewash, AntlerFace * new Vector3(-0.03f, 0.13f, 0f), new Vector3(0.2f, 0.17f, 0.17f), AntlerFace);
        r.Add(SolidShape.Smooth, CityLooks.OldLimewash, AntlerFace * new Vector3(0.13f, 0.06f, 0f), new Vector3(0.1f, 0.28f, 0.09f), AntlerFace * Quaternion.Euler(0f, 0f, 62f));
        foreach (int eye in new[] { -1, 1 })
            r.Add(SolidShape.Round, CityLooks.Soot, AntlerFace * new Vector3(0.05f, 0.15f, eye * 0.075f), new Vector3(0.05f, 0.045f, 0.035f), AntlerFace);
        r.Add(SolidShape.Round, CityLooks.Soot, AntlerFace * new Vector3(0.25f, 0.0f, 0f), new Vector3(0.035f, 0.03f, 0.05f), AntlerFace);
    }

    static void Thing(KitMesh mesh, QuarterThing kind, Vector2 at, float turn, Func<float, float, float> height, int seed)
    {
        var r = Recipe(kind.ToString(), seed);
        float u = U(seed, 0, 741);
        switch (kind)
        {
            case QuarterThing.Woodpile:
                for (int row = 0; row < 4; row++)
                    for (int k = 0; k < 6 - row; k++)
                    {
                        float thick = 0.14f + 0.06f * U(row, k + seed, 743);
                        r.Begin(KitPart.Beam, CityLooks.Log);
                        r.Add(SolidShape.Smooth, CityLooks.Log, new Vector3(-0.55f + (k + row * 0.5f) * 0.2f, 0.09f + row * 0.17f, 0.04f * TestGround.Hash(row, k, 745)), new Vector3(thick, 0.55f + 0.2f * U(row, k, 747), thick), Quaternion.Euler(90f, 0f, 0f));
                    }
                break;
            case QuarterThing.Barrel:
                r.Begin(KitPart.Tub, CityLooks.WornPlank);
                r.Add(SolidShape.Smooth, CityLooks.WornPlank, new Vector3(0f, 0.42f, 0f), new Vector3(0.55f, 0.84f, 0.55f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Tarred, new Vector3(0f, 0.2f, 0f), new Vector3(0.58f, 0.06f, 0.58f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Tarred, new Vector3(0f, 0.66f, 0f), new Vector3(0.58f, 0.06f, 0.58f), Quaternion.identity);
                break;
            case QuarterThing.Crate:
                Crated(r, new Vector3(0f, 0f, 0f), 0.64f, 0.5f, 0.42f + 0.1f * u, u < 0.5f ? CityLooks.FreshPlank : CityLooks.WornPlank, seed);
                if (u > 0.5f) Crated(r, new Vector3(0.02f, 0.53f + 0.1f * u, -0.01f), 0.52f, 0.42f, 0.36f, CityLooks.WornPlank, seed + 1);
                break;
            case QuarterThing.Sledge:
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                foreach (float z in new[] { -0.3f, 0.3f })
                {
                    r.Box(CityLooks.WornPlank, new Vector3(-0.75f, 0f, z - 0.025f), new Vector3(0.7f, 0.07f, z + 0.025f));
                    r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(0.82f, 0.12f, z), new Vector3(0.3f, 0.06f, 0.05f), Quaternion.Euler(0f, 0f, 40f));
                    foreach (float x in new[] { -0.6f, -0.1f, 0.4f }) r.Box(CityLooks.WornPlank, new Vector3(x - 0.03f, 0.07f, z - 0.025f), new Vector3(x + 0.03f, 0.24f, z + 0.025f));
                }
                for (int k = 0; k < 7; k++) r.Box(CityLooks.OldPlank, new Vector3(-0.7f + k * 0.21f, 0.24f, -0.36f), new Vector3(-0.56f + k * 0.21f, 0.27f, 0.36f));
                break;
            case QuarterThing.Antlers:
                Antlers(r, seed);
                break;
            case QuarterThing.Bones:
                r.Begin(KitPart.Beam, CityLooks.Spattered);
                for (int k = 0; k < 5; k++)
                {
                    var p = new Vector3(0.35f * TestGround.Hash(seed, k, 775), 0.03f, 0.35f * TestGround.Hash(seed, k, 777));
                    var d = Quaternion.Euler(0f, 180f * U(seed, k, 779), 0f) * new Vector3(0.18f + 0.15f * U(seed, k, 781), 0f, 0f);
                    KitParts.Beam(r, CityLooks.Spattered, p - d, p + d + new Vector3(0f, 0.02f, 0f), 0.035f);
                }
                r.Add(SolidShape.Dome, CityLooks.Spattered, new Vector3(-0.2f, 0f, 0.15f), new Vector3(0.2f, 0.14f, 0.26f), Quaternion.identity);
                break;
            case QuarterThing.Tub:
                r.Begin(KitPart.Tub, CityLooks.WornPlank);
                r.Add(SolidShape.Smooth, CityLooks.WornPlank, new Vector3(0f, 0.18f, 0f), new Vector3(0.7f, 0.36f, 0.7f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Tarred, new Vector3(0f, 0.3f, 0f), new Vector3(0.73f, 0.04f, 0.73f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Opening, new Vector3(0f, 0.355f, 0f), new Vector3(0.6f, 0.012f, 0.6f), Quaternion.identity);
                break;
            case QuarterThing.NetHeap:
                r.Begin(KitPart.Panel, CityLooks.Net);
                r.Add(SolidShape.Dome, CityLooks.Net, new Vector3(0f, 0f, 0f), new Vector3(1.1f, 0.32f, 0.8f), Quaternion.Euler(0f, 30f * u, 0f));
                r.Add(SolidShape.Dome, CityLooks.Net, new Vector3(0.35f, 0f, 0.2f), new Vector3(0.6f, 0.2f, 0.5f), Quaternion.identity);
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, CityLooks.Cloth, new Vector3(-0.45f + 0.3f * k, 0.05f + 0.12f * U(seed, k, 783), 0.3f * TestGround.Hash(seed, k, 785)), new Vector3(0.1f, 0.07f, 0.07f), Quaternion.identity);
                break;
            case QuarterThing.Stones:
                r.Begin(KitPart.Footing, CityLooks.Stone);
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Dome, CityLooks.Stone, new Vector3(0.5f * TestGround.Hash(seed, k, 787), -0.02f, 0.5f * TestGround.Hash(seed, k, 789)), new Vector3(0.22f + 0.2f * U(seed, k, 791), 0.14f + 0.12f * U(seed, k, 793), 0.2f + 0.2f * U(seed, k, 795)), Quaternion.Euler(0f, 90f * U(seed, k, 797), 0f));
                break;
            case QuarterThing.Trough:
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                r.Box(CityLooks.WornPlank, new Vector3(-0.7f, 0f, -0.22f), new Vector3(0.7f, 0.05f, 0.22f));
                foreach (float z in new[] { -0.22f, 0.18f }) r.Box(CityLooks.WornPlank, new Vector3(-0.7f, 0.05f, z), new Vector3(0.7f, 0.32f, z + 0.04f));
                foreach (float x in new[] { -0.7f, 0.66f }) r.Box(CityLooks.WornPlank, new Vector3(x, 0.05f, -0.18f), new Vector3(x + 0.04f, 0.3f, 0.18f));
                break;
            case QuarterThing.Hurdle:
                r.Begin(KitPart.Panel, CityLooks.Mat);
                for (int k = 0; k < 5; k++) KitParts.Beam(r, CityLooks.Mat, new Vector3(-0.7f, 0.15f + k * 0.17f, 0.03f * (k % 2 == 0 ? 1f : -1f)), new Vector3(0.7f, 0.15f + k * 0.17f, 0.03f * (k % 2 == 0 ? -1f : 1f)), 0.05f);
                foreach (float x in new[] { -0.65f, 0f, 0.65f }) KitParts.Post(r, CityLooks.Pole, new Vector3(x, -0.15f, 0f), 1.2f, 0.05f);
                break;
            case QuarterThing.Basket:
                r.Begin(KitPart.Tub, CityLooks.Mat);
                r.Add(SolidShape.Round, CityLooks.Mat, new Vector3(0f, 0.17f, 0f), new Vector3(0.5f, 0.34f, 0.5f), Quaternion.identity);
                if (u > 0.4f) r.Add(SolidShape.Round, CityLooks.Mat, new Vector3(0.55f, 0.15f, 0.1f), new Vector3(0.44f, 0.3f, 0.44f), Quaternion.identity);
                break;
            case QuarterThing.Table:
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                r.Box(CityLooks.WornPlank, new Vector3(-0.8f, 0.8f, -0.35f), new Vector3(0.8f, 0.86f, 0.35f));
                foreach (var (x, z) in new[] { (-0.7f, -0.28f), (0.7f, -0.28f), (-0.7f, 0.28f), (0.7f, 0.28f) }) KitParts.Post(r, CityLooks.Pole, new Vector3(x, -0.1f, z), 0.9f, 0.08f);
                r.Begin(KitPart.Tub, CityLooks.Mat);
                r.Add(SolidShape.Round, CityLooks.Mat, new Vector3(0.3f, 0.96f, 0f), new Vector3(0.4f, 0.2f, 0.4f), Quaternion.identity);
                break;
            case QuarterThing.Bench:
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                r.Box(CityLooks.WornPlank, new Vector3(-0.75f, 0.42f, -0.16f), new Vector3(0.75f, 0.47f, 0.16f));
                r.Begin(KitPart.Footing, CityLooks.Stone);
                r.Box(CityLooks.Stone, new Vector3(-0.7f, -0.1f, -0.15f), new Vector3(-0.45f, 0.42f, 0.15f));
                r.Box(CityLooks.Stone, new Vector3(0.45f, -0.1f, -0.15f), new Vector3(0.7f, 0.42f, 0.15f));
                break;
            case QuarterThing.Pot:
                for (int k = 0; k < 3; k++)
                {
                    r.Begin(KitPart.Tub, CityLooks.Mat);
                    r.Add(SolidShape.Dome, CityLooks.Mat, new Vector3(k * 0.65f - 0.65f, 0f, 0.1f * TestGround.Hash(k, seed, 749)), new Vector3(0.55f, 0.45f, 0.55f), Quaternion.identity);
                }
                break;
            case QuarterThing.Coil:
                r.Begin(KitPart.Lashing, CityLooks.Rope);
                r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0f, 0.07f, 0f), new Vector3(0.6f, 0.14f, 0.6f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0.05f, 0.18f, 0f), new Vector3(0.45f, 0.1f, 0.45f), Quaternion.identity);
                break;
            case QuarterThing.Oars:
                for (int k = 0; k < 2; k++) KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-1.3f, 0.06f + k * 0.07f, k * 0.25f), new Vector3(1.3f, 0.06f + k * 0.07f, k * 0.25f - 0.1f), 0.06f);
                break;
        }
        Put(mesh, r, at, height(at.x, at.y), turn);
    }

    public const float Slat = 0.09f, SlatGap = 0.035f, CornerPost = 0.045f;

    static void Crated(KitRecipe r, Vector3 lo, float wide, float deep, float high, string look, int seed)
    {
        r.Begin(KitPart.Plank, look);
        float x0 = lo.x - wide * 0.5f, x1 = lo.x + wide * 0.5f, z0 = lo.z - deep * 0.5f, z1 = lo.z + deep * 0.5f, y0 = lo.y, y1 = lo.y + high;
        foreach (var (x, z) in new[] { (x0, z0), (x1 - CornerPost, z0), (x0, z1 - CornerPost), (x1 - CornerPost, z1 - CornerPost) })
            r.Box(look, new Vector3(x, y0, z), new Vector3(x + CornerPost, y1, z + CornerPost));
        int k = 0;
        for (float y = y0 + 0.01f; y + Slat <= y1 + 0.005f; y += Slat + SlatGap, k++)
        {
            float o = 0.006f * TestGround.Hash(seed, k, 799);
            r.Box(look, new Vector3(x0 + CornerPost, y, z0 - 0.012f + o), new Vector3(x1 - CornerPost, y + Slat, z0 + 0.008f + o));
            r.Box(look, new Vector3(x0 + CornerPost, y, z1 - 0.008f), new Vector3(x1 - CornerPost, y + Slat, z1 + 0.012f));
            r.Box(look, new Vector3(x0 - 0.012f, y, z0 + CornerPost), new Vector3(x0 + 0.008f, y + Slat, z1 - CornerPost));
            r.Box(look, new Vector3(x1 - 0.008f, y, z0 + CornerPost), new Vector3(x1 + 0.012f, y + Slat, z1 - CornerPost));
        }
        for (float x = x0; x < x1 - 0.02f; x += Slat + SlatGap * 0.5f)
            r.Box(look, new Vector3(x, y1 - 0.02f, z0), new Vector3(Mathf.Min(x + Slat, x1), y1, z1));
        r.Box(CityLooks.Opening, new Vector3(x0 + 0.02f, y0 + 0.02f, z0 + 0.02f), new Vector3(x1 - 0.02f, y1 - 0.025f, z1 - 0.02f));
    }

    static void Landing(KitMesh mesh, Vector2 from, Vector2 to, Func<float, float, float> height)
    {
        float length = Vector2.Distance(from, to);
        if (length < 1f) return;
        var dir = (to - from) / length;
        var r = Recipe("landing stage", 0);
        float y0 = height(from.x, from.y) + 0.2f, yEnd = Mathf.Min(y0, height(to.x, to.y) + 1.1f);
        float Deck(float x) => Mathf.Lerp(y0, yEnd, Mathf.Clamp01(x / length));
        for (float x = 0.6f; x < length; x += 2f)
            for (int side = -1; side <= 1; side += 2)
            {
                var p = from + dir * x;
                float g = Mathf.Min(height(p.x, p.y), Deck(x)) - 0.8f;
                KitParts.Post(r, CityLooks.Pole, new Vector3(side * 0.75f, g - y0, x), Deck(x) - g + 0.15f, 0.16f);
            }
        for (float x = 0f; x < length; x += 0.28f)
        {
            r.Begin(KitPart.Plank, CityLooks.WornPlank);
            float ragged = 0.08f * TestGround.Hash((int)(x * 10f), 3, 751);
            float y = Deck(x + 0.12f) - y0;
            r.Box(CityLooks.WornPlank, new Vector3(-0.85f + ragged, y - 0.06f, x), new Vector3(0.85f + ragged, y, x + 0.24f));
        }
        float fall = yEnd - y0;
        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-0.75f, -0.12f, 0f), new Vector3(-0.75f, fall - 0.12f, length), 0.1f, false);
        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(0.75f, -0.12f, 0f), new Vector3(0.75f, fall - 0.12f, length), 0.1f, false);
        mesh.Add(r, new Vector3(from.x, y0, from.y), Quaternion.Euler(0f, FishingQuarter.Bearing(dir), 0f));
    }

    static void Green(KitMesh mesh, Vector2 at, float turn, Func<float, float, float> height)
    {
        var r = Recipe("swing", 0);
        float y0 = height(at.x, at.y);
        foreach (float x in new[] { -1.4f, 1.4f })
            foreach (float z in new[] { -0.7f, 0.7f })
                KitParts.Beam(r, CityLooks.Pole, new Vector3(x, -0.2f, z), new Vector3(x * 0.98f, 2.6f, 0f), 0.12f);
        KitParts.Beam(r, CityLooks.Pole, new Vector3(-1.6f, 2.55f, 0f), new Vector3(1.6f, 2.55f, 0f), 0.13f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(-0.3f, 2.5f, 0f), new Vector3(-0.3f, 0.6f, 0.05f), 0.025f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.3f, 2.5f, 0f), new Vector3(0.3f, 0.6f, 0.05f), 0.025f);
        r.Begin(KitPart.Plank, CityLooks.WornPlank);
        r.Box(CityLooks.WornPlank, new Vector3(-0.35f, 0.55f, -0.1f), new Vector3(0.35f, 0.6f, 0.2f));
        Put(mesh, r, at, y0, turn + 90f);
        var along = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));
        var back = new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));
        Thing(mesh, QuarterThing.Bench, at + along * 6f - back * 3f, turn + 20f, height, 901);
        Thing(mesh, QuarterThing.Bench, at - along * 6f + back * 1f, turn - 15f, height, 903);
    }
}
