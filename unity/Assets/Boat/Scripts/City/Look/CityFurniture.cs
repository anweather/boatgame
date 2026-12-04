using System.Collections.Generic;
using UnityEngine;

// A great city's street furniture in play (C45): each thing its plan places (CityPlan.furniture: the market's stalls, well-head and troughs, the quay's bollards and the waterfront's moorings, the lamp posts and benches along the major roads) drawn as its city kit's own piece for that kind (PieceOf: for the bone city the kelp stall, the oil lamp, the jawbone bench and the bone bollard, its furniture.md's lines), or, where the kit has none (the well-head, the troughs; C61: the inn's tables, benches, lamp and fire in a city whose kit has no piece for them), a plain shape in the city's footing look (Plain, said as the guide's silence), and where it has neither (C109: chalk's stalls, lamp posts, benches and bollards) a block of the part's size in the missing look, magenta and black (KitBuildings.Missing), never another kit's piece; and the guide's own street things the plan does not place, by a rule (Guided): for the bone city the jaw gate at the market's way in along the main street when the city has no wall with gates (C52: else its gates are the wall's great jaw gates, BoneWall), the ambergris censer beside it, and a harpoon rack at the quay's landward end "where the boats come in". Every piece stands on the ground at its place, its front (the recipe's street side) the way the plan faces it; gathered into tiles of Tile metres by its size (F51: SmallLevels' size classes, a piece's longest side), each one KitMesh, so a tile is a mesh a look (KitDrawn) dither cross-faded to nothing at its class's line from the tile's middle (SmallStandIns), or for the largest drawn to StandIns.CityPlain and faded out there by a dither as the buildings' levels are (F47, KitLevels); no colliders, so nothing stands in a street's way or a door. A piece the plan puts within a street's own width (and StreetClear) or a doorway's step (InADoorway: DoorHalf either side of the door's middle and DoorClear out from its wall; C66: the plan's doors and each laid recipe's own, which may stand off its front's middle) is slid along its way up to 8 m either side (Slides: the plan's rhythm kept), else moved straight off it, up to MovesMost times, else left out (Cleared; the jaw gate stands over its way by design; within the market's square no street's way counts, the square being open ground); counts by kind, how many were moved or left out, and how many stand within a street's width or at a door after (onWay, atDoor: none).
public sealed class CityFurniture
{
    public const float Tile = 64f, DoorClear = 1.6f, DoorHalf = 0.8f, GateBack = 2f, StreetClear = 0.15f;
    public const int MovesMost = 8;

    public readonly struct Placed
    {
        public readonly string kind, piece;
        public readonly Vector2 at, facing;

        public Placed(string kind, string piece, Vector2 at, Vector2 facing)
        {
            this.kind = kind;
            this.piece = piece;
            this.at = at;
            this.facing = facing;
        }
    }

    public readonly List<Placed> placed = new();
    public readonly Dictionary<string, int> counts = new(), blockers = new();
    public readonly Dictionary<(long tile, int size), KitMesh> tiles = new();
    public int onWay, atDoor, tilesDrawn, moved, leftOut, underBuildings, byTower;
    public const float TowerClear = 1.5f;

    static bool ByATower(CityPlan plan, Vector2 at)
    {
        if (plan.wall == null) return false;
        foreach (var t in plan.wall.towers)
            if ((at - t.at).magnitude < t.wide * 0.5f + TowerClear) return true;
        return false;
    }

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
    public int heldBy;

    static readonly List<(Vector2 at, Vector2 front)> laid = new();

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

    float deck, sea;
    public int underSea, outOfReach;

    public void Lay(CityPlan plan, System.Func<Vector2, float> ground, IEnumerable<(Vector2 mid, Vector2 front, float wide, float deep)> kept = null, bool stallsHeld = false, IEnumerable<(Vector2 door, Vector2 front)> laidDoors = null, float seaLevel = 0f)
    {
        deck = CityPaving.QuayDeck(seaLevel);
        sea = seaLevel;
        underSea = 0;
        outOfReach = 0;
        laid.Clear();
        if (laidDoors != null) laid.AddRange(laidDoors);
        var city = KitBuildings.City(CityThemes.KitOf(plan.theme).id);
        var all = new List<Placed>();
        foreach (var f in plan.furniture)
            if (f.kind != "bollard" || !OnTheQuay(plan, f.at)) all.Add(new Placed(f.kind, PieceOf(plan.theme.id, f.kind), f.at, f.facing));
        foreach (var (at, facing) in QuayBollards(plan)) all.Add(new Placed("bollard", PieceOf(plan.theme.id, "bollard"), at, facing));
        foreach (var e in plan.waterfront)
            if (e.kind == CityEdgeKind.Quay)
                foreach (var m in e.moorings) all.Add(new Placed("bollard", PieceOf(plan.theme.id, "bollard"), m, plan.seaward));
        all.AddRange(Guided(plan));
        foreach (var asked in all)
        {
            var p = asked;
            if (stallsHeld && p.kind == "stall")
            {
                heldBy++;
                continue;
            }
            if (kept != null && p.kind == "well-head" && CityBlocks.InKept(kept, p.at))
                foreach (var k in kept)
                    if (CityBlocks.InKept(new[] { k }, p.at)) p = new Placed(p.kind, p.piece, k.mid + k.front * (k.deep * 0.5f + BesideKept), p.facing);
            if (kept != null && p.kind != "jaw gate" && CityBlocks.InKept(kept, p.at))
            {
                underBuildings++;
                continue;
            }
            if (ByATower(plan, p.at))
            {
                byTower++;
                continue;
            }
            if (p.kind != "jaw gate")
            {
                var at = Slid(plan, p.at, p.facing, out bool clear);
                if (!clear)
                {
                    leftOut++;
                    var by = BlockedBy(plan, at);
                    blockers[by] = blockers.TryGetValue(by, out int b) ? b + 1 : 1;
                    continue;
                }
                if ((at - p.at).sqrMagnitude > 1e-4f) moved++;
                p = new Placed(p.kind, p.piece, at, p.facing);
            }
            var facing = p.facing.sqrMagnitude > 1e-6f ? p.facing.normalized : Vector2.up;
            var recipe = city != null && p.piece != null ? KitBuildings.Furniture(city.id, p.piece) : null;
            float y = p.kind == "bollard" && OnTheQuay(plan, p.at) ? Mathf.Max(ground(p.at), deck) : ground(p.at);
            if (p.kind == "bollard" && y < sea + BollardOverSea)
            {
                underSea++;
                continue;
            }
            if (p.kind == "bollard" && y > sea + BollardHighest)
            {
                outOfReach++;
                continue;
            }
            var back = new Vector3(-facing.x, 0f, -facing.y);
            var turn = Quaternion.LookRotation(back, Vector3.up);
            var mesh = new KitMesh();
            if (recipe != null || !Plain(mesh, p.kind, new Vector3(p.at.x, y, p.at.y), turn, FootingOf(plan.theme.id)))
            {
                recipe ??= city != null ? KitBuildings.Missing(city.id, p.kind) : null;
                if (recipe == null) continue;
                var corner = new Vector3(p.at.x, y, p.at.y) - turn * new Vector3(recipe.frontage * 0.5f, 0f, recipe.depth * 0.5f);
                mesh.Add(recipe, corner, turn);
            }
            Into(mesh, TileOf(p.at, SmallLevels.ClassOf(SizeOf(mesh))));
            placed.Add(p);
            counts[p.kind] = counts.TryGetValue(p.kind, out int n) ? n + 1 : 1;
            if (p.kind != "jaw gate" && OnAStreet(plan, p.at)) onWay++;
            if (NearADoor(plan, p.at)) atDoor++;
        }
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
            case "inn table":
                mesh.Add(new KitSolid(SolidShape.Box, look, 0, at + Vector3.up * 0.7f, new Vector3(1.8f, 0.06f, 0.7f), turn, 0), Vector3.zero, Quaternion.identity);
                foreach (float x in new[] { -0.7f, 0.7f })
                    mesh.Add(new KitSolid(SolidShape.Box, look, 0, at + turn * new Vector3(x, 0.34f, 0f), new Vector3(0.12f, 0.68f, 0.5f), turn, 0), Vector3.zero, Quaternion.identity);
                return true;
            case "inn bench":
                mesh.Add(new KitSolid(SolidShape.Box, look, 0, at + Vector3.up * 0.42f, new Vector3(1.7f, 0.06f, 0.32f), turn, 0), Vector3.zero, Quaternion.identity);
                foreach (float x in new[] { -0.7f, 0.7f })
                    mesh.Add(new KitSolid(SolidShape.Box, look, 0, at + turn * new Vector3(x, 0.2f, 0f), new Vector3(0.1f, 0.4f, 0.28f), turn, 0), Vector3.zero, Quaternion.identity);
                return true;
            case "inn lamp":
                mesh.Add(new KitSolid(SolidShape.Round, look, 0, at + Vector3.up * 0.5f, new Vector3(0.12f, 1f, 0.12f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                mesh.Add(new KitSolid(SolidShape.Round, look, 0, at + Vector3.up * 0.84f, new Vector3(0.3f, 0.08f, 0.3f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                return true;
            case "inn fire":
                mesh.Add(new KitSolid(SolidShape.Round, look, 0, at + Vector3.up * 0.15f, new Vector3(1f, 0.3f, 1f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                mesh.Add(new KitSolid(SolidShape.Round, CityLooks.Opening, 0, at + Vector3.up * 0.31f, new Vector3(0.7f, 0.02f, 0.7f), Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
                return true;
        }
        return false;
    }

    public static readonly float[] Slides = { 0f, 2f, -2f, 4f, -4f, 6f, -6f, 8f, -8f };

    public static Vector2 Slid(CityPlan plan, Vector2 at, Vector2 facing, out bool clear)
    {
        var f = facing.sqrMagnitude > 1e-6f ? facing.normalized : Vector2.up;
        var along = new Vector2(f.y, -f.x);
        foreach (float by in Slides)
        {
            var tried = at + along * by;
            if (!Free(plan, tried)) continue;
            clear = true;
            return tried;
        }
        return Cleared(plan, at, facing, out clear);
    }

    static bool Free(CityPlan plan, Vector2 at)
    {
        if (OnAStreetCleared(plan, at)) return false;
        foreach (var (door, front) in Doors(plan))
            if (InADoorway(at, door, front)) return false;
        return true;
    }

    static string BlockedBy(CityPlan plan, Vector2 at)
    {
        foreach (var s in plan.streets)
            if ((at - NearestOn(s.way.points, at)).magnitude < s.way.halfWidth + StreetClear) return s.rank + " " + s.kind;
        return "a doorway";
    }

    static bool OnAStreetCleared(CityPlan plan, Vector2 at)
    {
        if ((at - plan.market).magnitude < plan.marketRadius) return false;
        foreach (var s in plan.streets)
            if ((at - NearestOn(s.way.points, at)).magnitude < s.way.halfWidth + StreetClear) return true;
        return false;
    }

    public static Vector2 Cleared(CityPlan plan, Vector2 at, Vector2 facing, out bool clear)
    {
        for (int k = 0; k < MovesMost; k++)
        {
            bool blocked = false;
            bool inSquare = (at - plan.market).magnitude < plan.marketRadius;
            foreach (var s in plan.streets)
            {
                if (inSquare) break;
                var q = NearestOn(s.way.points, at);
                float d = (at - q).magnitude, want = s.way.halfWidth + StreetClear;
                if (d >= want) continue;
                var away = d > 1e-3f ? (at - q) / d : (facing.sqrMagnitude > 1e-6f ? -facing.normalized : Vector2.up);
                at = q + away * want;
                blocked = true;
                break;
            }
            if (!blocked)
                foreach (var (door, front) in Doors(plan))
                {
                    if (!InADoorway(at, door, front)) continue;
                    var side = new Vector2(front.y, -front.x);
                    at += side * (Vector2.Dot(at - door, side) >= 0f ? 1f : -1f) * (DoorHalf + 0.2f);
                    blocked = true;
                    break;
                }
            if (!blocked)
            {
                clear = true;
                return at;
            }
        }
        clear = false;
        return at;
    }

    static Vector2 NearestOn(List<Vector3> pts, Vector2 p)
    {
        var best = new Vector2(pts[0].x, pts[0].z);
        float most = (p - best).sqrMagnitude;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var ab = new Vector2(pts[k].x, pts[k].z) - a;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            var q = a + ab * t;
            float d = (p - q).sqrMagnitude;
            if (d < most)
            {
                most = d;
                best = q;
            }
        }
        return best;
    }

    static IEnumerable<(Vector2 at, Vector2 front)> Doors(CityPlan plan)
    {
        foreach (var q in plan.plots)
        {
            if (!CityBlocks.Drawn(q)) continue;
            var front = q.front.sqrMagnitude > 1e-6f ? q.front.normalized : Vector2.up;
            yield return (q.Building + front * (q.BuildingDepth * 0.5f), front);
        }
        foreach (var d in laid) yield return d;
    }

    public static bool InADoorway(Vector2 at, Vector2 door, Vector2 front)
    {
        var d = at - door;
        float out_ = Vector2.Dot(d, front), side = Mathf.Abs(Vector2.Dot(d, new Vector2(front.y, -front.x)));
        return out_ > -0.3f && out_ < DoorClear && side < DoorHalf;
    }

    static bool OnAStreet(CityPlan plan, Vector2 at)
    {
        if ((at - plan.market).magnitude < plan.marketRadius) return false;
        foreach (var s in plan.streets)
            if (s.way.Nearest(at, out _) < s.way.halfWidth) return true;
        return false;
    }

    static bool NearADoor(CityPlan plan, Vector2 at)
    {
        foreach (var (door, front) in Doors(plan))
            if (InADoorway(at, door, front)) return true;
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
        return string.Join(", ", parts) + (why.Count > 0 ? " (left out: " + string.Join(", ", why) + ")" : "") + string.Format(System.Globalization.CultureInfo.InvariantCulture, "; {3} moved off a street's way or a door, {4} left out with no room, {5} left out under a building that has its own, {6} stalls held under the market's arches, {7} kept off a coastal tower, {8} bollards left out under the sea, {9} out of a boat's reach over it; {0} within a street's width, {1} at a door; {2} tiles", onWay, atDoor, tilesDrawn, moved, leftOut, underBuildings, heldBy, byTower, underSea, outOfReach);
    }
}
