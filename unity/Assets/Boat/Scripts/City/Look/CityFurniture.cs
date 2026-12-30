using System.Collections.Generic;
using UnityEngine;

// A great city's street furniture in play (C45): each thing its plan places (CityPlan.furniture: the market's stalls, well-head and troughs, the quay's bollards and the waterfront's moorings, the lamp posts and benches along the major roads) drawn as its city kit's own piece for that kind (PieceOf: for the bone city the kelp stall, the oil lamp, the jawbone bench and the bone bollard, its furniture.md's lines), or, where the kit has none (the well-head, the troughs; C61: the inn's fire in a city whose kit has no piece for it), a plain shape in the city's footing look (Plain, said as the guide's silence) where the kit keeps it (KitBuildings.DrawsPlain; C116: only bone's; C117: chalk's well-heads its own sarsen well-head, its streetPieces), and where it has neither (C109: chalk's stalls, lamp posts, benches and bollards; C110: the inn's tables, benches and lamp, which have no plain shape) a block of the part's size in the missing look, magenta and black (KitBuildings.Missing), never another kit's piece; and the guide's own street things the plan does not place, by a rule (Guided): for the bone city the jaw gate at the market's way in along the main street when the city has no wall with gates (C52: else its gates are the wall's great jaw gates, BoneWall), the ambergris censer beside it, and a harpoon rack at the quay's landward end "where the boats come in". Every piece stands on the ground at its place, its front (the recipe's street side) the way the plan faces it; gathered into tiles of Tile metres by its size (F51: SmallLevels' size classes, a piece's longest side), each one KitMesh, so a tile is a mesh a look (KitDrawn) dither cross-faded to nothing at its class's line from the tile's middle (SmallStandIns), or for the largest drawn to StandIns.CityPlain and faded out there by a dither as the buildings' levels are (F47, KitLevels); no colliders, so nothing stands in a street's way or a door. A piece the plan puts within a street's own width (and StreetClear) or a doorway's step (InADoorway: DoorHalf either side of the door's middle and DoorClear out from its wall; C66: the plan's doors and each laid recipe's own, which may stand off its front's middle) is slid along its way up to 8 m either side (Slides: the plan's rhythm kept), else moved straight off it, up to MovesMost times, else left out (Cleared; the jaw gate stands over its way by design; within the market's square no street's way counts, the square being open ground); counts by kind, how many were moved or left out, and how many stand within a street's width or at a door after (onWay, atDoor: none).
public sealed class CityFurniture
{
    public const float Tile = 64f, GateBack = 2f;

    public readonly struct Placed
    {
        public readonly string kind, piece;
        public readonly Vector2 at, facing;
        public readonly Vector3? flame;

        public Placed(string kind, string piece, Vector2 at, Vector2 facing, Vector3? flame = null)
        {
            this.kind = kind;
            this.piece = piece;
            this.at = at;
            this.facing = facing;
            this.flame = flame;
        }
    }

    public readonly List<Placed> placed = new();
    public readonly List<(KitRecipe recipe, Vector3 corner, Quaternion turn)> burning = new();
    public readonly Dictionary<string, int> counts = new(), blockers = new();
    public readonly Dictionary<(long tile, int size), KitMesh> tiles = new();
    public int onWay, atDoor, tilesDrawn, moved, leftOut, underBuildings, byTower;

    public static string PieceOf(string theme, string kind) => KitBuildings.Face(theme)?.StreetPiece(kind);

    public static string FootingOf(string theme) => KitBuildings.Face(theme)?.Footing ?? CityLooks.Stone;

    public static IEnumerable<Placed> Guided(CityPlan plan)
    {
        var things = KitBuildings.Face(plan.theme.id)?.PlaceThings;
        if (things == null || things.Count == 0) yield break;
        var main = plan.Main;
        bool marketWay = false;
        Vector2 best = plan.market, toMarket = Vector2.up, side = Vector2.right;
        float half = 0f;
        if (main != null && main.way.points.Count > 1)
        {
            marketWay = true;
            Vector2 dir = Vector2.up;
            float most = float.MaxValue;
            var pts = main.way.points;
            for (int i = 1; i < pts.Count; i++)
            {
                var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
                var b = new Vector2(pts[i].x, pts[i].z);
                float off = Mathf.Abs((a - plan.market).magnitude - plan.marketRadius);
                if (off >= most) continue;
                most = off;
                best = a;
                dir = (b - a).sqrMagnitude > 1e-6f ? (b - a).normalized : dir;
            }
            toMarket = (plan.market - best).sqrMagnitude > 1e-6f ? (plan.market - best).normalized : dir;
            side = new Vector2(toMarket.y, -toMarket.x);
            half = main.way.halfWidth;
        }
        var landward = plan.seaward.sqrMagnitude > 1e-6f ? -plan.seaward.normalized : Vector2.up;
        var across = new Vector2(landward.y, -landward.x);
        foreach (var t in things)
        {
            if (t.place == KitPlace.QuayLanding) yield return new Placed(t.piece, t.piece, plan.quay + landward * 4f + across * (CityPaving.QuayWide * 0.5f + 1.5f), across);
            else if (!marketWay) continue;
            else if (t.place == KitPlace.MarketWay)
            {
                if (!t.onlyWithoutWallGates || !CityWalls.GatesAtTheWall(plan)) yield return new Placed(t.piece, t.piece, best - toMarket * GateBack, -toMarket);
            }
            else yield return new Placed(t.piece, t.piece, best - toMarket * GateBack + side * (half + 1.2f), -side);
        }
    }

    public const float BesideKept = 2.5f;
    public int heldBy, givenWay;
    public SquaresLaid squares;

    public const string LampPost = "lamp post";
    public const float PostHigh = 0.92f;
    public const float BollardOverSea = 0.1f, BollardHighest = 2f, BollardIn = 0.35f, BollardFirst = 1.5f, BollardEndRoom = 0.5f, BollardOffEnd = 0.3f, QuayEndBeyond = 2f;

    public static bool OnTheQuay(CityPlan plan, Vector2 at)
    {
        var (from, to) = CityPaving.QuayLine(plan);
        float len = (to - from).magnitude;
        if (len < 1e-3f) return false;
        var dir = (to - from) / len;
        var rel = at - from;
        float along = Vector2.Dot(rel, dir), across = Vector2.Dot(rel, new Vector2(dir.y, -dir.x));
        return along > -CityPaving.QuayWide * 0.5f && along < len + QuayEndBeyond && Mathf.Abs(across) < CityPaving.QuayWide * 0.5f;
    }

    public static List<(Vector2 at, Vector2 facing)> QuayBollards(CityPlan plan)
    {
        var laid = new List<(Vector2, Vector2)>();
        var (from, to) = CityPaving.QuayLine(plan);
        float len = (to - from).magnitude;
        if (len < CityFronts.QuayKerbFrom) return laid;
        var dir = (to - from) / len;
        var across = new Vector2(dir.y, -dir.x);
        float edge = CityPaving.QuayWide * 0.5f - BollardIn;
        var along = new List<float> { BollardFirst };
        float t = CityFronts.QuayKerbFrom;
        for (; t + CityFronts.Shortest < len; t += CityFronts.KerbLong + CityFronts.KerbGap)
        {
            float end = t + Mathf.Min(CityFronts.KerbLong, len - t);
            if (end + CityFronts.KerbGap < len) along.Add(end + CityFronts.KerbGap * 0.5f);
            else if (len - end >= BollardEndRoom) along.Add(len - BollardOffEnd);
        }
        foreach (float a in along)
            for (int sd = -1; sd <= 1; sd += 2) laid.Add((from + dir * a + across * (sd * edge), across * sd));
        return laid;
    }

    const float Draught = 0.12f;
    public List<Vector3> flames;
    float deck, sea;
    public int underSea, outOfReach;

    public void Lay(CityPlan plan, System.Func<Vector2, float> ground, IEnumerable<(Vector2 mid, Vector2 front, float wide, float deep)> kept = null, bool stallsHeld = false, IEnumerable<(Vector2 door, Vector2 front)> laidDoors = null, float seaLevel = 0f)
    {
        deck = CityPaving.QuayDeck(seaLevel);
        sea = seaLevel;
        underSea = 0;
        outOfReach = 0;
        var ways = new CityWaysClear(plan, laidDoors);
        var city = KitBuildings.City(CityThemes.KitOf(plan.theme).id);
        if (squares != null) LampsOf(squares, ground);
        if (flames != null)
            foreach (var f in flames) placed.Add(new Placed(LampPost, null, new Vector2(f.x, f.z), Vector2.up, Vector3.up * (f.y - ground(new Vector2(f.x, f.z)))));
        bool followed = city != null && city.following.Count > 0 && KitBuildings.Grained(city.id);
        foreach (var asked in Asked(plan))
        {
            if (stallsHeld && asked.kind == "stall")
            {
                heldBy++;
                continue;
            }
            if (squares != null && squares.known.Holds(asked.kind, asked.at))
            {
                givenWay++;
                continue;
            }
            var p = asked;
            if (!Spotted(ref p, plan, ways, kept)) continue;
            bool onThePier = p.kind is "bollard" or LampPost && OnTheQuay(plan, p.at);
            float y = onThePier ? Mathf.Max(ground(p.at), deck) : ground(p.at);
            if (p.kind == "bollard" && !BollardServes(y)) continue;
            if (plan.boarded && y < sea && !CityBoardwalks.OnBoards(plan, p.at)) y = sea - Draught;
            if (y < sea && CityDecks.Afloat(plan))
            {
                underSea++;
                continue;
            }
            var mesh = followed && city.following.TryGetValue(p.piece ?? "", out var along) ? Following(p, y, ground, along) : Shaped(p, y, city, FootingOf(plan.theme.id));
            if (mesh == null || mesh.skins.Count == 0) continue;
            if (!onThePier && p.kind != "bollard" && p.kind != "jaw gate" && Floats(mesh, ground))
            {
                tooSteep++;
                continue;
            }
            if (p.kind == CitySquares.Stone && city != null && KitBuildings.Grained(city.id))
                foreach (var k in mesh.skins) surfaces.Add(k.look);
            Into(mesh, TileOf(p.at, SmallLevels.ClassOf(SizeOf(mesh))));
            if (plan.above != null && p.piece != null) CityLanterns.Into(burning, KitBuildings.Furniture(city.id, p.piece, SeedAt(p.at)), new Vector3(p.at.x, y, p.at.y), Turned(p.facing));
            var flame = KitBuildings.FlameOf(city, p.piece);
            if (flame == null && onThePier && p.kind == LampPost) flame = Vector3.up * PostHigh;
            placed.Add(flame == null ? p : new Placed(p.kind, p.piece, p.at, p.facing, Turned(p.facing) * flame.Value + Vector3.up * (onThePier ? y - ground(p.at) : 0f)));
            counts[p.kind] = counts.TryGetValue(p.kind, out int n) ? n + 1 : 1;
            if (p.kind != "jaw gate" && ways.OnAStreet(p.at)) onWay++;
            if (ways.NearADoor(p.at)) atDoor++;
        }
        if (surfaces.Count == 0) return;
        foreach (var tile in tiles.Values)
            for (int i = 0; i < tile.skins.Count; i++)
                if (surfaces.Contains(tile.skins[i].look)) tile.skins[i] = KitGrain.Laid(tile.skins[i]);
    }

    public const float FloatsBy = 0.9f;
    public int tooSteep;

    public static bool Floats(KitMesh mesh, System.Func<Vector2, float> ground)
    {
        Vector2 lo = Vector2.one * float.MaxValue, hi = -lo;
        foreach (var k in mesh.skins)
            foreach (var v in k.vertices) (lo, hi) = (Vector2.Min(lo, new Vector2(v.x, v.z)), Vector2.Max(hi, new Vector2(v.x, v.z)));
        var mid = (lo + hi) * 0.5f;
        float a = ground(new Vector2(lo.x, mid.y)), b = ground(new Vector2(hi.x, mid.y)), c = ground(new Vector2(mid.x, lo.y)), d = ground(new Vector2(mid.x, hi.y));
        return Mathf.Max(Mathf.Abs(a - b), Mathf.Abs(c - d)) > FloatsBy;
    }

    public void Beside(CityPlan plan, StreetSides sides)
    {
        var make = KitBuildings.City(CityThemes.KitOf(plan.theme).id)?.beside;
        if (make == null) return;
        foreach (var t in sides.things)
        {
            var recipe = make(t.kind, SeedAt(t.at));
            var turn = Turned(t.facing);
            var mesh = new KitMesh();
            mesh.Add(recipe, new Vector3(t.at.x, t.y, t.at.y) - turn * new Vector3(recipe.frontage * 0.5f, 0f, recipe.depth * 0.5f), turn);
            Into(mesh, TileOf(t.at, SmallLevels.ClassOf(SizeOf(mesh))));
        }
    }

    const float SteepestWall = 0.4f;
    readonly HashSet<string> surfaces = new();

    KitMesh Following(Placed p, float y, System.Func<Vector2, float> ground, System.Func<float, float, int, KitRecipe> along)
    {
        var turn = Turned(p.facing);
        var recipe = along(0f, 0f, SeedAt(p.at));
        var half = turn * new Vector3(recipe.frontage * 0.5f, 0f, 0f);
        float At(float hand) => ground(p.at + new Vector2(half.x, half.z) * hand) - y;
        if (Mathf.Abs(At(1f) - At(-1f)) > SteepestWall * recipe.frontage) return new KitMesh();
        recipe = KitBuildings.Dressed(along(At(-1f), At(1f), SeedAt(p.at)), SeedAt(new Vector2(Mathf.Floor(p.at.x / Tile), Mathf.Floor(p.at.y / Tile))), SeedAt(p.at));
        var mesh = new KitMesh();
        mesh.Add(recipe, new Vector3(p.at.x, y, p.at.y) - turn * new Vector3(recipe.frontage * 0.5f, 0f, recipe.depth * 0.5f), turn);
        foreach (var k in mesh.skins) surfaces.Add(k.look);
        return mesh;
    }

    void LampsOf(SquaresLaid lived, System.Func<Vector2, float> ground)
    {
        foreach (var q in lived.squares)
            foreach (var p in q.placed)
                foreach (var flame in p.piece.lamps) placed.Add(new Placed("lamp post", null, p.Flat(flame), p.thing.on.front, Vector3.up * (p.On(flame).y - ground(p.Flat(flame)))));
    }

    static List<Placed> Asked(CityPlan plan)
    {
        var all = new List<Placed>();
        foreach (var f in plan.furniture)
            if (f.kind != "bollard" || !OnTheQuay(plan, f.at)) all.Add(new Placed(f.kind, CityLanterns.PieceIn(plan, f.kind) ?? PieceOf(plan.theme.id, f.kind), f.at, f.facing));
        foreach (var (at, facing) in QuayBollards(plan)) all.Add(new Placed("bollard", PieceOf(plan.theme.id, "bollard"), at, facing));
        foreach (var e in plan.waterfront)
            if (e.kind == CityEdgeKind.Quay)
                foreach (var m in e.moorings) all.Add(new Placed("bollard", PieceOf(plan.theme.id, "bollard"), m, plan.seaward));
        all.AddRange(Guided(plan));
        return all;
    }

    bool Spotted(ref Placed p, CityPlan plan, CityWaysClear ways, IEnumerable<(Vector2 mid, Vector2 front, float wide, float deep)> kept)
    {
        if (kept != null && p.kind == "well-head" && CityBlocks.InKept(kept, p.at))
            foreach (var k in kept)
                if (CityBlocks.InKept(new[] { k }, p.at)) p = new Placed(p.kind, p.piece, k.mid + k.front * (k.deep * 0.5f + BesideKept), p.facing);
        if (kept != null && p.kind != "jaw gate" && CityBlocks.InKept(kept, p.at))
        {
            underBuildings++;
            return false;
        }
        if (squares != null && squares.InAHouse(p.at))
        {
            givenWay++;
            return false;
        }
        if (ways.ByATower(p.at))
        {
            byTower++;
            return false;
        }
        if (p.kind == "jaw gate") return true;
        var at = ways.Slid(p.at, p.facing, out bool clear);
        if (!clear)
        {
            leftOut++;
            var by = ways.BlockedBy(at);
            blockers[by] = blockers.TryGetValue(by, out int b) ? b + 1 : 1;
            return false;
        }
        if ((at - p.at).sqrMagnitude > 1e-4f) moved++;
        p = new Placed(p.kind, p.piece, at, p.facing);
        return true;
    }

    bool BollardServes(float y)
    {
        if (y < sea + BollardOverSea)
        {
            underSea++;
            return false;
        }
        if (y > sea + BollardHighest)
        {
            outOfReach++;
            return false;
        }
        return true;
    }

    const int SeedFrom = 9700, Seeds = 1000;

    static int SeedAt(Vector2 at) => Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f)) * Seeds);

    static Quaternion Turned(Vector2 facing)
    {
        var front = facing.sqrMagnitude > 1e-6f ? facing.normalized : Vector2.up;
        return Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y), Vector3.up);
    }

    static KitMesh Shaped(in Placed p, float y, KitCity city, string footing)
    {
        var recipe = city != null && p.piece != null ? KitBuildings.Furniture(city.id, p.piece, SeedAt(p.at)) : null;
        var foot = new Vector3(p.at.x, y, p.at.y);
        var turn = Turned(p.facing);
        var mesh = new KitMesh();
        if (recipe == null && KitBuildings.DrawsPlain(city, p.kind) && Plain(mesh, p.kind, foot, turn, footing)) return mesh;
        recipe ??= city != null ? KitBuildings.Missing(city.id, p.kind) : null;
        if (recipe == null) return null;
        mesh.Add(recipe, foot - Vector3.up * recipe.sunk - turn * new Vector3(recipe.frontage * 0.5f, 0f, recipe.depth * 0.5f), turn);
        return mesh;
    }

    KitMesh TileOf(Vector2 at, int size)
    {
        long key = ((long)Mathf.FloorToInt(at.x / Tile) << 32) ^ (uint)Mathf.FloorToInt(at.y / Tile);
        if (!tiles.TryGetValue((key, size), out var m)) tiles[(key, size)] = m = new KitMesh();
        return m;
    }

    public static Vector3 MiddleOf(long tile) => new Vector3(((int)(tile >> 32) + 0.5f) * Tile, 0f, ((int)(uint)tile + 0.5f) * Tile);

    public static float SizeOf(KitMesh mesh)
    {
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        foreach (var k in mesh.skins)
            foreach (var v in k.vertices)
            {
                lo = Vector3.Min(lo, v);
                hi = Vector3.Max(hi, v);
            }
        if (hi.x < lo.x) return 0f;
        var size = hi - lo;
        return Mathf.Max(size.x, Mathf.Max(size.y, size.z));
    }

    static void Into(KitMesh from, KitMesh to)
    {
        to.recipes += from.recipes;
        to.solids += from.solids;
        foreach (var k in from.skins)
        {
            var into = to.Of(k.look);
            int at = into.vertices.Count;
            into.vertices.AddRange(k.vertices);
            into.normals.AddRange(k.normals);
            foreach (int i in k.triangles) into.triangles.Add(at + i);
        }
    }

    static bool Plain(KitMesh mesh, string kind, Vector3 at, Quaternion turn, string look)
    {
        switch (kind)
        {
            case "well-head":
                mesh.Add(new KitSolid(SolidShape.Round, look, 0, at + Vector3.up * 0.4f, new Vector3(1.4f, 0.8f, 1.4f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                mesh.Add(new KitSolid(SolidShape.Round, CityLooks.Opening, 0, at + Vector3.up * 0.81f, new Vector3(1f, 0.02f, 1f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                return true;
            case "trough":
                mesh.Add(new KitSolid(SolidShape.Box, look, 0, at + Vector3.up * 0.3f, new Vector3(1.6f, 0.6f, 0.6f), turn, 0), Vector3.zero, Quaternion.identity);
                mesh.Add(new KitSolid(SolidShape.Box, CityLooks.Opening, 0, at + Vector3.up * 0.605f, new Vector3(1.3f, 0.02f, 0.35f), turn, 0), Vector3.zero, Quaternion.identity);
                return true;
            case "inn fire":
                mesh.Add(new KitSolid(SolidShape.Round, look, 0, at + Vector3.up * 0.15f, new Vector3(1f, 0.3f, 1f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                mesh.Add(new KitSolid(SolidShape.Round, CityLooks.Opening, 0, at + Vector3.up * 0.31f, new Vector3(0.7f, 0.02f, 0.7f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                return true;
        }
        return false;
    }

    public void DrawTile(Transform all, KitMesh mesh, int size)
    {
        var t = KitDrawn.Draw(all, SmallLevels.Fades(size) ? "Tile, to " + SmallLevels.SizeClasses[size] + " m" : "Tile", mesh, false);
        var renderers = t.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;
        tilesDrawn++;
        if (SmallLevels.Fades(size))
        {
            SmallStandIns.Fade(t.gameObject, renderers, SmallLevels.SizeClasses[size], SmallLevels.ClassLine(size));
            return;
        }
        var lod = t.gameObject.AddComponent<LODGroup>();
        KitLevels.Set(lod, new[] { renderers }, new[] { StandIns.CityPlain });
    }

    public string Said()
    {
        var parts = new List<string>();
        foreach (var kv in counts) parts.Add(kv.Value + " " + kv.Key);
        parts.Sort(System.StringComparer.Ordinal);
        var why = new List<string>();
        foreach (var kv in blockers) why.Add(kv.Value + " by a " + kv.Key);
        return string.Join(", ", parts) + (why.Count > 0 ? " (left out: " + string.Join(", ", why) + ")" : "") + string.Format(System.Globalization.CultureInfo.InvariantCulture, "; {3} moved off a street's way or a door, {4} left out with no room, {5} left out under a building that has its own, {6} stalls held under the market's arches, {7} kept off a coastal tower, {8} bollards left out under the sea, {9} out of a boat's reach over it, {10} left off ground too steep to stand on; {0} within a street's width, {1} at a door; {2} tiles", onWay, atDoor, tilesDrawn, moved, leftOut, underBuildings, heldBy, byTower, underSea, outOfReach, tooSteep);
    }
}
