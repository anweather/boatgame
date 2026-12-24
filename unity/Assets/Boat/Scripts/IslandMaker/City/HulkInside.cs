using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hulk landing from inside (docs/design/studies/city-from-ground/quarters/hulks/inside/): the rooms a dead ship has to give (a gun deck behind a ship's side, a hold with her ribs showing, a stern cabin under its windows, a deckhouse, the space under a sail or a hull turned over), each floor laid out for who lives there (HulkHousehold, HulkRoom, HulkThings) and joined to the next by a ship's ladder with treads, through a hatch with a rail to it; the lining, the ribs, the beams and the lamps where people sit. Drawn only within. What a hull could not hold is in left, which the tests hold empty.
public static class HulkInside
{
    public const string Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Weed = RigShapes.Weed, Red = RigShapes.Red;

    public static float U(int seed, int k, int salt) => RigShapes.U(seed, k, salt);

    static Vector2 P(Vector3 v) => new(v.x, v.z);

    public static Vector3 Plumb(SettlementBuilding b)
    {
        var down = Quaternion.Inverse(HulkLanding.Stand(b, HulkSwell.Calm).turn) * Vector3.down;
        return b.mirrored ? new Vector3(-down.x, down.y, down.z) : down;
    }

    const float HangsAt = 1.55f;

    public static List<Vector2> Edge(HullForm h, float from, float to, float y, float inset, float cut = 0f)
    {
        var ring = new List<Vector2>();
        foreach (float hand in new[] { -1f, 1f })
            for (int i = 0; i <= 7; i++)
            {
                float s = Mathf.Lerp(from, to, (hand < 0f ? i : 7 - i) / 7f);
                ring.Add(P(h.On(Mathf.Min(s, h.length - 0.02f), y, hand * (Mathf.Min(h.Wide(s, y), h.Wide(s, y + HangsAt) + 0.05f) - inset))));
            }
        return ring;
    }

    public static List<Vector2> Box(float x0, float z0, float x1, float z1) => new() { new(x0, z0), new(x1, z0), new(x1, z1), new(x0, z1) };

    public static KitStorey Storey(KitRecipe r, HulkRoom room, float past = 0.5f)
    {
        var l = new KitStorey
        {
            lo = new Vector3(room.edge.Min(p => p.x) - past, room.floor - 0.12f, room.edge.Min(p => p.y) - past),
            hi = new Vector3(room.edge.Max(p => p.x) + past, room.floor + room.high + 0.16f, room.edge.Max(p => p.y) + past),
        };
        r.storeys.Add(l);
        return l;
    }

    public static void Fill(KitRecipe r, Grown g, HulkRoom room, KitStorey lit, Vector3 plumb, int seed, bool rooms)
    {
        bool was = g.within;
        var (at, turn, shown) = (g.at, g.turn, g.shown);
        g.within = true;
        g.shown = GrownShown.Whole;
        foreach (var (what, u) in room.uses) lit.stands.Add((what, new Vector3(u.x, room.floor, u.y)));
        lit.wanting.AddRange(room.left);
        lit.wanting.AddRange(room.Unreached().Select(u => $"{room.name}: {u}, not reached"));
        if (rooms && room.entry is { } entry) r.Room(entry.lo, entry.hi);
        foreach (var c in room.Clear(KitRecipe.HeadRoom + 0.02f, 5))
        {
            lit.clear.Add(c);
            if (rooms) r.Room(c.lo, c.hi);
        }
        for (int k = r.rooms.Count - 1; rooms && k >= 0; k--)
            if (!KitShell.Reached(r, r.rooms[k])) r.rooms.RemoveAt(k);
        foreach (var p in room.edge) lit.outline.Add(p);
        int n = 0;
        foreach (var spot in room.placed)
        {
            g.at = new Vector3(spot.at.x, room.floor, spot.at.y);
            g.turn = Quaternion.Euler(0f, spot.turn, 0f);
            spot.thing.draw(new HulkCraft(g, r, lit, room, plumb, Mathf.Abs(seed) % 9973 * 7 + 31 * n++));
        }
        (g.at, g.turn, g.shown) = (at, turn, shown);
        g.within = was;
    }

    public static void Lamps(KitRecipe r, Grown g, HulkRoom room, KitStorey lit, Vector3 plumb, params Vector2[] hooks)
    {
        bool was = g.within;
        var shown = g.shown;
        g.within = true;
        g.shown = GrownShown.Whole;
        var c = new HulkCraft(g, r, lit, room, plumb, 1);
        for (int k = 0; k < hooks.Length; k++) c.Lamp(new Vector3(hooks[k].x, room.floor + room.high - 0.08f, hooks[k].y), Mathf.Clamp(room.high - 2.3f, 0f, 0.14f), 0.13f, k == 0, 5f);
        g.within = was;
        g.shown = shown;
    }

    public static void Climb(HulkRoom low, HulkRoom high, HulkLadder l)
    {
        low.Keep(l.On(l.Long * 0.5f - 0.05f), l.Way, l.Long * 0.5f + 0.06f, HulkLadder.Wide * 0.5f + 0.09f);
        low.Leave(l.On(-0.48f), l.Way, 0.34f, 0.36f);
        low.Use("the ladder's foot", l.On(-0.46f));
        if (high == null) return;
        high.Keep(l.On((l.HoleFrom + l.Long) * 0.5f - 0.02f), l.Way, (l.Long - l.HoleFrom) * 0.5f, HulkLadder.Wide * 0.5f + 0.08f);
        high.Leave(l.On(l.Long + 0.4f), l.Way, 0.4f, 0.36f);
        high.Use("the ladder's head", l.On(l.Long + 0.4f));
    }

    public static void Ladder(KitRecipe r, Grown g, HulkLadder l, float thick, bool rail)
    {
        r.ladders.Add((l.foot, l.head, HulkLadder.Wide));
        bool was = g.within;
        var shown = g.shown;
        g.within = true;
        g.shown = GrownShown.Whole;
        var way = new Vector3(l.Way.x, 0f, l.Way.y);
        var side = new Vector3(l.Side.x, 0f, l.Side.y);
        var turn = Quaternion.LookRotation(way, Vector3.up);
        int n = l.Steps;
        for (int k = 1; k < n; k++) RigShapes.Slab(g, k % 3 == 1 ? OldPlank : Plank, Vector3.Lerp(l.foot, l.head, k / (float)n) + way * 0.02f - Vector3.up * 0.025f, new Vector3(HulkLadder.Wide - 0.06f, 0.045f, HulkLadder.Run + 0.06f), turn);
        foreach (float s in new[] { -0.5f, 0.5f })
        {
            var off = side * (s * (HulkLadder.Wide - 0.03f));
            RigShapes.Beam(g, OldTar, l.foot + off, l.head + off - Vector3.up * 0.06f, 0.045f, 0.2f);
        }
        var hold = side * (HulkLadder.Wide * 0.5f + 0.02f);
        for (int k = 0; k < 2; k++) RigShapes.Spar(g, Vector3.Lerp(l.foot, l.head, 0.08f + 0.5f * k) + hold, Vector3.Lerp(l.foot, l.head, 0.08f + 0.5f * k) + hold + Vector3.up * 0.86f, 0.045f, 0.04f, OldPlank, 5);
        RigShapes.Line(g, l.foot + hold + way * 0.16f + Vector3.up * 1f, l.head + hold + Vector3.up * 0.86f, 0.04f, 0.035f, 4);
        if (rail)
        {
            float w = HulkLadder.Wide * 0.5f + 0.05f, h0 = l.HoleFrom - 0.03f;
            Vector3 Up(float along, float across, float up) => new Vector3(l.foot.x, l.head.y + up, l.foot.z) + way * along + side * across;
            var posts = new[] { Up(l.Long, -w, 0f), Up(h0, -w, 0f), Up(h0, w, 0f), Up(l.Long, w, 0f) };
            foreach (var p in posts) RigShapes.Spar(g, p, p + Vector3.up * 0.92f, 0.06f, 0.05f, OldPlank, 6);
            for (int k = 1; k < 4; k++)
                foreach (float y in new[] { 0.46f, 0.88f }) RigShapes.Line(g, posts[k - 1] + Vector3.up * y, posts[k] + Vector3.up * y, 0.03f, 0.03f, 4);
        }
        foreach (float s in new[] { -1f, 1f }) RigShapes.Beam(g, OldTar, new Vector3(l.foot.x, l.head.y - thick * 0.5f, l.foot.z) + way * (l.HoleFrom - 0.03f) + side * s * (HulkLadder.Wide * 0.5f + 0.05f), new Vector3(l.foot.x, l.head.y - thick * 0.5f, l.foot.z) + way * (l.Long + 0.02f) + side * s * (HulkLadder.Wide * 0.5f + 0.05f), 0.05f, thick);
        foreach (float a in new[] { l.HoleFrom - 0.04f, l.Long + 0.03f })
        {
            var mid = new Vector3(l.foot.x, l.head.y - thick * 0.5f, l.foot.z) + way * a;
            RigShapes.Beam(g, OldTar, mid - side * (HulkLadder.Wide * 0.5f + 0.06f), mid + side * (HulkLadder.Wide * 0.5f + 0.06f), 0.05f, thick);
        }
        g.within = was;
        g.shown = shown;
    }

    public static HulkGap GapOf(HullForm h, HulkLadder l, float slack = 0.02f)
    {
        float S(Vector2 p) => -Vector3.Dot(new Vector3(p.x, 0f, p.y) - new Vector3(h.stem.x, 0f, h.stem.z), h.fore);
        float A(Vector2 p) => Vector3.Dot(new Vector3(p.x, 0f, p.y) - new Vector3(h.stem.x, 0f, h.stem.z), h.abeam);
        float w = HulkLadder.Wide * 0.5f + slack;
        var ring = new[] { l.On(l.HoleFrom, -w), l.On(l.HoleFrom, w), l.On(l.Long + slack, -w), l.On(l.Long + slack, w) };
        return new HulkGap(ring.Min(S), ring.Max(S), ring.Min(A), ring.Max(A));
    }

    public enum Side { Lined, Ribbed, Washed }

    public static void Hold(Grown g, HullForm h, float from, float to, float floor, float high, IReadOnlyList<HullHole> holes, Side side, HulkGap? gap, bool ends = true, bool ceiled = true, bool aft = true, HulkGap? under = null, bool floored = true)
    {
        bool was = g.within;
        var shown = g.shown;
        g.within = true;
        g.shown = GrownShown.Whole;
        int seed = h.number;
        string Board(int j, int k) => side switch
        {
            Side.Washed => j < 2 ? OldPlank : U(seed + j, k, 9402) < 0.15f ? Plank : CityLooks.OldLimewash,
            Side.Ribbed => U(seed + j, k, 9402) is var u && u < 0.2f ? Weed : u < 0.45f ? OldTar : Brown,
            _ => U(seed + j, k, 9402) is var u && u < 0.12f ? Fresh : u < 0.5f ? OldPlank : Plank,
        };
        float inward = side == Side.Ribbed ? 0.09f : 0.2f;
        HulkShapes.Strakes(g, h, from, to, _ => floor - 0.05f, _ => floor + high + 0.05f, 8, Board, holes, 1.6f, false, inward);
        if (floored) HulkShapes.Deck(g, h, from, to, _ => floor + 0.004f, 0.28f, (k, i) => U(seed + k, i, 9403) is var u && u < 0.3f ? OldPlank : u < 0.36f ? Fresh : Plank, inward - 0.02f, 1.6f, true, under, 0f);
        if (ceiled) HulkShapes.Deck(g, h, from, to, _ => floor + high + 0.04f, 0.34f, (k, i) => U(seed + k, i, 9404) < 0.3f ? Brown : OldPlank, inward - 0.02f, 1.6f, false, gap, 0f);
        if (ceiled) HulkShapes.Deck(g, h, from, to, _ => floor + high + 0.055f, 0.8f, (_, _) => OldTar, inward - 0.08f, 1.6f, true, gap, 0f);
        float each = side == Side.Ribbed ? 0.72f : 1.15f;
        for (float s = from + 0.42f; s < to - 0.1f; s += each)
        {
            bool shut(float hand, float y) => holes != null && holes.Any(o => o.hand == hand && Mathf.Abs(o.at - s) < o.half + 0.12f && y > o.lo - 0.1f && y < o.hi + 0.1f);
            foreach (float hand in new[] { -1f, 1f })
            {
                if (Enumerable.Range(0, 8).Any(i => shut(hand, floor + high * i / 7f))) continue;
                g.Tube(Enumerable.Range(0, 7).Select(i => h.Skin(s, floor + high * i / 6f, hand, -inward - 0.02f)).ToArray(), _ => side == Side.Ribbed ? 0.085f : 0.06f, 5, (_, _) => side == Side.Ribbed ? OldPlank : OldTar, null, false);
                if (!ceiled) continue;
                Vector3 knee = h.Skin(s, floor + high - 0.42f, hand, -inward - 0.04f), up = h.On(s, floor + high - 0.05f, hand * (h.Wide(s, floor + high) - inward - 0.5f));
                RigShapes.Beam(g, Brown, knee, up, 0.1f, 0.14f);
            }
            if (!ceiled) continue;
            float w = h.Wide(s, floor + high) - inward;
            void Across(float a, float b) { if (b - a > 0.15f) RigShapes.Beam(g, side == Side.Washed ? OldPlank : Brown, h.On(s, floor + high - 0.045f, a), h.On(s, floor + high - 0.045f, b), 0.16f, 0.16f); }
            if (gap is { } cut && s > cut.s0 - 0.1f && s < cut.s1 + 0.1f)
            {
                Across(-w, cut.a0 - 0.02f);
                Across(cut.a1 + 0.02f, w);
            }
            else Across(-w, w);
        }
        if (ends)
            foreach (float s in aft ? new[] { from, to } : new[] { from })
            {
                float w = h.Wide(s, floor + high * 0.6f) - 0.1f;
                int n = Mathf.RoundToInt(2f * w / 0.27f);
                for (int k = 0; k < n; k++) RigShapes.Slab(g, side == Side.Washed && k % 5 != 0 ? CityLooks.OldLimewash : U(seed + (int)s, k, 9405) < 0.35f ? OldPlank : Plank, h.On(s, floor + high * 0.5f, -w + 2f * w * (k + 0.5f) / n), new Vector3(2f * w / n + 0.002f, high + 0.08f, 0.05f + 0.02f * (k % 2)), Quaternion.LookRotation(h.fore, Vector3.up));
                RigShapes.Beam(g, OldTar, h.On(s + (s == from ? 0.05f : -0.05f), floor + high * 0.52f, -w), h.On(s + (s == from ? 0.05f : -0.05f), floor + high * 0.52f, w), 0.05f, 0.12f);
            }
        g.within = was;
        g.shown = shown;
    }

    public static void Daylight(KitStorey lit, HullForm h, IEnumerable<HullHole> holes, float from, float to, float inward = 0.3f)
    {
        foreach (var o in holes)
            if (o.hand != 0f && o.at > from && o.at < to && o.hi < 20f) lit.windows.Add((h.Skin(o.at, (o.lo + o.hi) * 0.5f, o.hand, -inward), 1.25f, RigShapes.Sail));
    }

    public static void Floorcloth(Grown g, HulkRoom room, Vector2 at, float wide, float deep, string look, string other, int seed)
    {
        bool was = g.within;
        var shown = g.shown;
        g.within = true;
        g.shown = GrownShown.Whole;
        int nx = Mathf.RoundToInt(wide / 0.3f), nz = Mathf.RoundToInt(deep / 0.3f);
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                bool edge = i == 0 || j == 0 || i == nx - 1 || j == nz - 1;
                string laid = edge ? other : (i + j) % 2 == 0 ? look : CityLooks.OldSail;
                RigShapes.Flat(g.Of(laid), new Vector3(at.x + (i - nx * 0.5f) * 0.3f, room.floor + 0.012f, at.y + (j - nz * 0.5f) * 0.3f), new Vector3(at.x + (i + 1 - nx * 0.5f) * 0.3f, room.floor + 0.012f, at.y + (j - nz * 0.5f) * 0.3f), new Vector3(at.x + (i + 1 - nx * 0.5f) * 0.3f, room.floor + 0.012f, at.y + (j + 1 - nz * 0.5f) * 0.3f), new Vector3(at.x + (i - nx * 0.5f) * 0.3f, room.floor + 0.012f, at.y + (j + 1 - nz * 0.5f) * 0.3f), Vector3.up);
            }
        g.within = was;
        g.shown = shown;
    }

    public static void Below(HulkRoom room, HulkHousehold who, int seed, Vector2 street, Vector2 deep, bool hearth)
    {
        var mid = room.Middle;
        Vector2 At(float along, float into) => mid + deep * along + street * into;
        bool turn = U(seed, 3, 9407) < 0.5f;
        float s = turn ? 1f : -1f;
        room.Put(HulkWorkThings.Work(who.trade), At(2.4f * s, 1.6f));
        if (who.children > 3) room.Put(HulkThings.Stacked(who.cover, who.second, 3), At(-3.4f * s, -1.6f));
        if (who.children > 1) room.Put(HulkThings.Stacked(who.cover, who.second, who.children > 2 ? 3 : 2), At(-2.6f * s, -2f));
        else if (who.children == 1) room.Put(HulkThings.Bunk(who.second, CityLooks.Linen, false), At(-2.6f * s, -2f));
        if (!hearth) room.Put(HulkThings.Bunk(who.cover, CityLooks.Linen, who.grown > 1), At(3.4f * s, -1.8f));
        room.Put(HulkOwnThings.Own(who), At(-0.6f * s, -2.4f));
        if (who.People > 2) room.Stand(HulkThings.LowTable(who.People), At(-1.2f * s, -0.3f), 0f, false);
        room.Put(HulkThings.Pegs(who.cover, who.People), At(-1.4f * s, 2f));
        room.Put(HulkThings.Water(), At(1.2f * s, 2f));
        room.Put(HulkThings.Stores(seed), At(3.8f * s, 1f));
        room.Put(HulkThings.Chest(U(seed, 4, 9407) < 0.3f ? Red : U(seed, 5, 9407) < 0.5f ? Brown : RigShapes.OldTar, Mathf.Abs(seed)), At(-3.6f * s, 0.6f), true, false);
        room.Stand(HulkThings.Sailcloth(who.second), At(-1.9f * s, -1.4f), 90f, false);
    }

    public static void UnderSail(HulkRoom room, HulkHousehold who, int seed, float back)
    {
        float x = room.Middle.x, front = room.edge.Min(p => p.y), s = U(seed, 3, 9407) < 0.5f ? 1f : -1f;
        room.Put(HulkWorkThings.Work(who.trade), new Vector2(x, back));
        room.Put(HulkThings.EmberTray(), new Vector2(x + 1.4f * s, front + 1.9f));
        room.Put(HulkThings.Pallet(who.cover, who.grown), new Vector2(x - 1.7f * s, back - 1.4f));
        if (who.children > 0) room.Put(HulkThings.Pallet(who.second, Mathf.Min(3, who.children)), new Vector2(x + 1.7f * s, back - 1.4f));
        for (int k = 3; k < who.children; k += 1) room.Put(HulkThings.Hammock(k % 2 == 0 ? who.cover : who.second), new Vector2(x - 1.2f * s, front + 2.6f));
        room.Put(HulkOwnThings.Own(who), new Vector2(x - 1.2f * s, front + 1f));
        room.Put(HulkThings.Water(), new Vector2(x - 1.5f * s, front + 1.6f));
        room.Put(HulkThings.LowTable(who.People), new Vector2(x - 1.2f * s, front + 2.8f), true, false);
        if (who.grown > 2) room.Put(HulkThings.Pallet(who.second, 1), new Vector2(x + 1.6f * s, front + 3.4f), true, false);
    }

    public static void TapRoom(HulkRoom room, HulkHousehold who, int seed, Vector2 deep)
    {
        var mid = room.Middle;
        room.Put(HulkWorkThings.Work(who.trade), new Vector2(mid.x, deep.y));
        room.Put(HulkWorkThings.Work(HulkTrade.Cooking), new Vector2(mid.x - 3f, deep.y - 1f), true, false);
        room.Put(HulkThings.Pegs(who.cover, 4), new Vector2(mid.x - 2f, 1.2f));
        room.Put(HulkOwnThings.Own(who), new Vector2(mid.x + 2f, 1.2f), false);
        room.Stand(HulkThings.HungTable(4, 1.5f), new Vector2(mid.x - 1.2f, 4.2f), 90f);
        room.Stand(HulkThings.HungTable(4, 1.5f), new Vector2(mid.x - 0.4f, 6.8f), 0f, false);
        room.Put(HulkThings.Stool(Brown), new Vector2(mid.x + 1f, deep.y - 1.4f), true, false);
        room.Put(HulkThings.Stool(OldPlank), new Vector2(mid.x - 3f, 3f), true, false);
    }

    public static Vector2? InnRooms(HulkRoom room, int seed, float x)
    {
        room.Put(HulkThings.WindowSeat(CityLooks.Madder), new Vector2(x, 0f), true, false);
        room.Put(HulkThings.Stacked(CityLooks.Woad, CityLooks.TanSail, 2), new Vector2(x - 3f, 2.4f));
        room.Put(HulkThings.Stacked(CityLooks.Madder, CityLooks.OldSail, 2), new Vector2(x + 3f, 2.4f));
        room.Put(HulkThings.Stacked(CityLooks.Cloth, CityLooks.Woad, 2), new Vector2(x - 3f, 4.6f));
        bool lit = room.Put(HulkThings.Stove(), new Vector2(x - 2.4f, 7.6f));
        var spot = room.placed[^1];
        room.Stand(HulkThings.HungTable(4, 1.4f), new Vector2(x, 4f), 90f, false);
        room.Put(HulkThings.Wash(), new Vector2(x + 2.6f, 7f), true, false);
        room.Put(HulkThings.Chest(Brown, 1), new Vector2(x, 7.8f), true, false);
        return lit ? spot.On(0.1f, 0.16f) : null;
    }

    public static void Workshop(HulkRoom low, HulkRoom up, string name, int seed)
    {
        var mid = low.Middle;
        Vector2 left = new(low.edge.Min(p => p.x), mid.y), back = new(mid.x, low.edge.Max(p => p.y)), front = new(low.edge.Min(p => p.x) + 1f, low.edge.Min(p => p.y));
        var trades = name switch
        {
            "the sail loft" => new[] { HulkTrade.Sails, HulkTrade.Twine, HulkTrade.Rags },
            "the net loft" => new[] { HulkTrade.Nets, HulkTrade.Mussels, HulkTrade.Twine },
            "the rope walk" => new[] { HulkTrade.Rope, HulkTrade.Knots, HulkTrade.Oakum },
            "the tar boiler" => new[] { HulkTrade.Caulking, HulkTrade.Fire, HulkTrade.Oakum },
            _ => new[] { HulkTrade.Eels, HulkTrade.Casks, HulkTrade.Fire },
        };
        low.Put(HulkWorkThings.Work(trades[0]), left);
        low.Put(HulkWorkThings.Work(trades[1]), back);
        low.Put(HulkThings.Stores(seed), front, true, false);
        low.Put(HulkThings.Water(), front, true, false);
        low.Put(HulkThings.Pegs(CityLooks.TanSail, 3), front, true, false);
        low.Put(HulkThings.Hammock(CityLooks.OldSail), back, true, false);
        if (up == null) return;
        up.Put(HulkWorkThings.Work(trades[2]), new Vector2(up.edge.Min(p => p.x), up.Middle.y));
        up.Stand(HulkThings.LowTable(3), up.Middle, 0f, false);
        up.Put(HulkThings.Pallet(CityLooks.OldSail, 1), new Vector2(up.edge.Max(p => p.x), up.edge.Min(p => p.y)), true, false);
        up.Put(HulkThings.Chest(Brown, 3), up.edge[1], true, false);
    }

    public static Vector2? Above(HulkRoom room, HulkHousehold who, int seed, Vector2 bed, Vector2 fire, bool stove, bool sleeps)
    {
        if (sleeps) room.Put(HulkThings.Bunk(who.cover, CityLooks.Linen, who.grown > 1), bed);
        bool lit = room.Put(stove ? HulkThings.Stove() : HulkThings.EmberTray(), fire);
        Vector2? pipe = null;
        if (lit && stove)
        {
            var spot = room.placed[^1];
            pipe = spot.On(0.1f, 0.16f);
        }
        room.Stand(HulkThings.HungTable(Mathf.Clamp(who.People, 2, 6), who.People > 4 ? 1.7f : 1.3f), room.Middle, U(seed, 6, 9407) < 0.5f ? 0f : 90f);
        room.Put(HulkThings.Galley(who.People), fire + (room.Middle - fire) * 0.4f);
        room.Put(HulkThings.Wash(), bed, true, false);
        room.Put(HulkThings.Chest(Red, Mathf.Abs(seed) + 1), room.Middle, true, false);
        return pipe;
    }

    public static void Walls(KitRecipe r, Grown g, HulkRoom room, KitStorey lit, Vector3 plumb, IReadOnlyList<Vector2> shut, int seed, int most) => HulkRoomWalls.Walls(r, g, room, lit, plumb, shut, seed, most);

    public static void Overhead(KitRecipe r, Grown g, HulkRoom room, KitStorey lit, Vector3 plumb, int seed, int most, HulkLadder climb) => HulkRoomWalls.Overhead(r, g, room, lit, plumb, seed, most, climb);
}

public readonly struct HulkLadder
{
    public const float Wide = 0.72f, Rise = 0.232f, Run = 0.2f;

    public readonly Vector3 foot, head;

    public HulkLadder(Vector3 foot, Vector2 way, float up)
    {
        this.foot = foot;
        int steps = Mathf.RoundToInt(up / Rise);
        head = foot + new Vector3(way.x, 0f, way.y) * (steps * Run) + Vector3.up * up;
    }

    public int Steps => Mathf.RoundToInt((head.y - foot.y) / Rise);

    public Vector2 Way => new Vector2(head.x - foot.x, head.z - foot.z).normalized;

    public Vector2 Side => new(-Way.y, Way.x);

    public Vector2 On(float along, float side = 0f) => new Vector2(foot.x, foot.z) + Way * along + Side * side;

    public float Long => new Vector2(head.x - foot.x, head.z - foot.z).magnitude;

    public float HoleFrom => Mathf.Max(0.12f, Long * (1f - 2.4f / (head.y - foot.y)));
}
