using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rooms of the chalk quarter: each home furnished by who lives in it (their beds for everyone, their fire, table and water, the bench or loom of their trade and one thing no other home has), and the working rooms: the wool store, the loom house and the dye house, the mould loft with the ship's ribs drawn on its white floor, the tar house, the smithy, the mill, the harbour watch and the great hall. A thing is stood against a wall or on the floor where nothing else is, where a person can use it, and off the ways to the door, the stair and the hearth (ChalkRoom).
public sealed class ChalkRoom
{
    public const int Front = 0, Right = 1, Back = 2, Left = 3;
    const float Step = 0.08f;

    readonly KitRecipe r;
    readonly ChalkFloor f;
    readonly ChalkParts.Thatch roof;
    readonly List<(float x0, float z0, float x1, float z1)> solid = new(), clear = new();
    public readonly List<string> left = new();

    public ChalkRoom(KitRecipe r, ChalkFloor f, ChalkParts.Thatch roof)
    {
        this.r = r;
        this.f = f;
        this.roof = roof;
        if (f.gap is { } g) solid.Add(g);
        if (f.stair is { } s) solid.Add(s);
        if (f.hearth.x1 > f.hearth.x0)
        {
            var h = f.hearth;
            solid.Add(h);
            bool right = h.x0 < (f.x0 + f.x1) * 0.5f;
            if (f.y == 0f) Keep(right ? h.x1 : h.x0 - 0.95f, h.z0 + 0.1f, right ? h.x1 + 0.95f : h.x0, h.z1 - 0.1f);
        }
        if (f.door is { } d) Keep(d.Lo - 0.08f, f.z0, d.Hi + 0.08f, f.z0 + 1.25f);
        if (f.door != null && r.Leaves.Count > 0)
            foreach (var l in r.Leaves) Keep(l.side > 0 ? l.hinge.x - l.wide : l.hinge.x, f.z0, l.side > 0 ? l.hinge.x : l.hinge.x + l.wide, l.hinge.z + l.wide);
        Keep(f.stairFoot.x - 0.42f, f.stairFoot.y - 0.42f, f.stairFoot.x + 0.42f, f.stairFoot.y + 0.42f);
        if (f.nextFoot is { } n && f.stair != null) Keep(n.x - 0.42f, n.y - 0.42f, n.x + 0.42f, n.y + 0.42f);
        if (f.gap is { } q && !f.loft)
        {
            bool side = q.x1 - q.x0 < q.z1 - q.z0;
            if (side) Keep(q.x0 < (f.x0 + f.x1) * 0.5f ? q.x1 : q.x0 - 0.62f, q.z0 - 0.4f, q.x0 < (f.x0 + f.x1) * 0.5f ? q.x1 + 0.62f : q.x0, q.z1 + 0.5f);
            else Keep(q.x0 - 0.5f, q.z0 - 0.62f, q.x1 + 0.5f, q.z0);
        }
    }

    public void Keep(float x0, float z0, float x1, float z1) => clear.Add((x0, z0, x1, z1));

    static bool Meet((float x0, float z0, float x1, float z1) a, (float x0, float z0, float x1, float z1) b, float by = 0f) => a.x0 < b.x1 + by && a.x1 > b.x0 - by && a.z0 < b.z1 + by && a.z1 > b.z0 - by;

    static float High(KitRecipe p)
    {
        float top = 0f;
        foreach (var s in p.near)
        {
            s.Bounds(out _, out var hi);
            top = Mathf.Max(top, hi.y);
        }
        return top;
    }

    bool Fits((float x0, float z0, float x1, float z1) a, float high, float by)
    {
        if (a.x0 < f.x0 - 0.001f || a.x1 > f.x1 + 0.001f || a.z0 < f.z0 - 0.001f || a.z1 > f.z1 + 0.001f) return false;
        foreach (var s in solid) if (Meet(a, s, by)) return false;
        foreach (var c in clear) if (Meet(a, c)) return false;
        if (high > f.high) return false;
        if (!f.under || roof == null) return true;
        foreach (float x in new[] { a.x0, a.x1 })
            foreach (float z in new[] { a.z0, a.z1 })
                if ((roof.alongZ ? roof.Under(x, z) : roof.Under(z, x)) - 0.12f < f.y + high) return false;
        return true;
    }

    bool Reached((float x0, float z0, float x1, float z1) use)
    {
        if (use.x0 < f.x0 - 0.05f || use.x1 > f.x1 + 0.05f || use.z0 < f.z0 - 0.05f || use.z1 > f.z1 + 0.05f) return false;
        foreach (var s in solid) if (Meet(use, s)) return false;
        return true;
    }

    public Vector2? Stand(KitRecipe p, Vector2 wish, int[] walls = null, float use = 0.55f, float by = 0.03f)
    {
        float high = High(p), w = p.frontage, d = p.depth, best = float.MaxValue;
        (Vector2 at, float turn, (float, float, float, float) rect, (float, float, float, float) use)? found = null;
        foreach (int wall in walls ?? new[] { Back, Left, Right, Front })
        {
            bool alongX = wall is Front or Back;
            float from = (alongX ? f.x0 : f.z0) + w * 0.5f + 0.01f, to = (alongX ? f.x1 : f.z1) - w * 0.5f - 0.01f;
            for (float a = from; a <= to + 1e-3f; a += Step)
                for (float off = 0.02f; off < (f.under && f.loft ? 1.2f : 0.1f); off += 0.1f)
                {
                    bool window = false;
                    foreach (var (q, lo, hi) in f.walls) window |= q == wall && a + w * 0.5f > lo && a - w * 0.5f < hi && high > 0.95f;
                    if (window) break;
                    var (rect, front, turn) = wall switch
                    {
                        Front => ((a - w * 0.5f, f.z0 + off, a + w * 0.5f, f.z0 + off + d), (a - w * 0.3f, f.z0 + off + d, a + w * 0.3f, f.z0 + off + d + use), 180f),
                        Back => ((a - w * 0.5f, f.z1 - off - d, a + w * 0.5f, f.z1 - off), (a - w * 0.3f, f.z1 - off - d - use, a + w * 0.3f, f.z1 - off - d), 0f),
                        Left => ((f.x0 + off, a - w * 0.5f, f.x0 + off + d, a + w * 0.5f), (f.x0 + off + d, a - w * 0.3f, f.x0 + off + d + use, a + w * 0.3f), 270f),
                        _ => ((f.x1 - off - d, a - w * 0.5f, f.x1 - off, a + w * 0.5f), (f.x1 - off - d - use, a - w * 0.3f, f.x1 - off - d, a + w * 0.3f), 90f),
                    };
                    var at = new Vector2((rect.Item1 + rect.Item3) * 0.5f, (rect.Item2 + rect.Item4) * 0.5f);
                    float score = Vector2.Distance(at, wish) + off * 2f;
                    if (score >= best || !Fits(rect, high, by) || use > 0f && !Reached(front)) continue;
                    best = score;
                    found = (at, turn, rect, front);
                    break;
                }
        }
        if (found is not { } g)
        {
            left.Add(p.type);
            return null;
        }
        solid.Add(g.rect);
        if (use > 0f) clear.Add(g.use);
        Put(p, g.at.x, g.at.y, g.turn);
        return g.at;
    }

    public Vector2? Free(KitRecipe p, Vector2 wish, float by = 0.5f, float turn = 0f, bool must = true)
    {
        float high = High(p), w = turn is 90f or 270f ? p.depth : p.frontage, d = turn is 90f or 270f ? p.frontage : p.depth, best = float.MaxValue;
        Vector2? at = null;
        for (float x = f.x0 + w * 0.5f; x <= f.x1 - w * 0.5f; x += Step)
            for (float z = f.z0 + d * 0.5f; z <= f.z1 - d * 0.5f; z += Step)
            {
                float score = Vector2.Distance(new Vector2(x, z), wish);
                if (score >= best || !Fits((x - w * 0.5f, z - d * 0.5f, x + w * 0.5f, z + d * 0.5f), high, by)) continue;
                best = score;
                at = new Vector2(x, z);
            }
        if (at is not { } p0)
        {
            if (must) left.Add(p.type);
            return null;
        }
        solid.Add((p0.x - w * 0.5f, p0.y - d * 0.5f, p0.x + w * 0.5f, p0.y + d * 0.5f));
        Put(p, p0.x, p0.y, turn);
        return at;
    }

    public void Put(KitRecipe p, float x, float z, float turn, float up = 0f)
    {
        r.Inside = true;
        r.Place(p, x, z, turn, f.y + up);
        r.Inside = false;
    }

    public Vector2 Mid => new((f.x0 + f.x1) * 0.5f, (f.z0 + f.z1) * 0.5f);

    public ChalkFloor Floor => f;
}

public static class ChalkRooms
{
    static float U(int seed, int k, int salt) => ChalkParts.U(seed, k, salt);

    static readonly Dictionary<string, (string[] work, string own)> Trades = new()
    {
        ["inn"] = (new[] { "casks", "rack:hams" }, "game"),
        ["fisher:the fishwife's"] = (new[] { "bench:fish", "heap:baskets" }, "scales"),
        ["chandler"] = (new[] { "bench:chandler", "rack:ropes", "heap:rope" }, "rack:lamps"),
        ["cider maker"] = (new[] { "press", "casks" }, "shelves"),
        ["cooper"] = (new[] { "barrel", "bench:cooper", "rack:tools" }, "barrel"),
        ["candle maker"] = (new[] { "bench:candle maker", "heap:dips" }, "rack:lamps"),
        ["tailor"] = (new[] { "bench:tailor", "heap:dummy" }, "rack:coats"),
        ["baker"] = (new[] { "oven", "trough", "heap:sacks" }, "rack:hams"),
        ["glover"] = (new[] { "bench:glover", "rack:shears" }, "heap:chest"),
        ["carter"] = (new[] { "heap:wheel", "rack:ropes" }, "heap:toys"),
        ["smith"] = (new[] { "bench:smith", "rack:tools" }, "heap:chest"),
        ["cheesemonger"] = (new[] { "shelves", "shelves", "heap:sacks" }, "scales"),
        ["wool grader"] = (new[] { "bench:wool grader", "heap:fleeces" }, "scales"),
        ["herb woman"] = (new[] { "bench:herb woman", "rack:herbs" }, "heap:pots"),
        ["shipmaster"] = (new[] { "heap:chart", "heap:chest" }, "ship model"),
        ["wool merchant"] = (new[] { "bench:wool merchant", "scales" }, "heap:chest"),
        ["master framer"] = (new[] { "bench:master framer", "rack:tools" }, "horse board"),
        ["bell keeper"] = (new[] { "rack:bells" }, "game"),
        ["map maker"] = (new[] { "bench:map maker", "heap:chart" }, "game"),
        ["old captain"] = (new[] { "harpoon" }, "figurehead"),
        ["cloth merchant"] = (new[] { "bench:tailor", "rack:coats" }, "loom:gold"),
        ["spinner"] = (new[] { "wheel", "wheel", "heap:fleeces" }, "heap:baskets"),
        ["weaver"] = (new[] { "loom:blue", "wheel" }, "heap:toys"),
        ["shearer"] = (new[] { "rack:shears", "heap:fleeces" }, "heap:toys"),
        ["shepherd"] = (new[] { "rack:crooks" }, "heap:lamb"),
        ["midwife"] = (new[] { "rack:herbs", "cradle" }, "cradle"),
        ["horse scourer"] = (new[] { "rack:tools", "heap:baskets" }, "horse board"),
        ["fisher:the ferryman's"] = (new[] { "rack:oars" }, "heap:rope"),
        ["net maker"] = (new[] { "rack:nets", "heap:rope" }, "wheel"),
        ["fisher:the crabber's"] = (new[] { "heap:crab pots", "rack:nets" }, "cradle"),
        ["lamp lighter"] = (new[] { "rack:lamps" }, "heap:pots"),
        ["sawyer"] = (new[] { "rack:saws", "bench:sawyer" }, "heap:toys"),
        ["apprentices"] = (new[] { "rack:tools" }, "game"),
        ["caulker"] = (new[] { "bench:caulker", "heap:rope" }, "cradle"),
        ["steam box man"] = (new[] { "rack:pipes", "heap:pots" }, "ship model"),
        ["trenail maker"] = (new[] { "bench:trenail maker", "heap:baskets" }, "heap:toys"),
        ["thread seller"] = (new[] { "rack:thread", "rack:thread" }, "wheel"),
        ["rope walker"] = (new[] { "rack:ropes", "heap:rope" }, "cradle"),
    };

    static (string[] work, string own) Of(SettlementBuilding h) => Trades.TryGetValue($"{h.household.use}:{h.household.name}", out var t) ? t : Trades.TryGetValue(h.household.use, out t) ? t : (Array.Empty<string>(), "game");

    public static string Own(SettlementBuilding h) => Of(h).own;

    static KitRecipe Thing(string said, int seed)
    {
        int at = said.IndexOf(':');
        string kind = at < 0 ? said : said.Substring(0, at), what = at < 0 ? "" : said.Substring(at + 1);
        return kind switch
        {
            "rack" => ChalkThings.Rack(seed, what),
            "heap" => ChalkThings.Heap(seed, what),
            "bench" => ChalkThings.Bench(seed, what, 1.75f),
            "loom" => ChalkThings.Loom(seed, what == "gold" ? ChalkParts.Gold : ChalkParts.Blue),
            "wheel" => ChalkThings.Wheel(seed),
            "press" => ChalkThings.CiderPress(seed),
            "casks" => ChalkThings.Casks(seed),
            "shelves" => ChalkThings.CheeseShelves(seed, 1.5f),
            "barrel" => ChalkThings.HalfBarrel(seed),
            "oven" => ChalkThings.Oven(seed),
            "trough" => ChalkThings.DoughTrough(seed),
            "cradle" => ChalkThings.Cradle(seed),
            "ship model" => ChalkThings.Bench(seed, "master framer", 1.3f),
            _ => ChalkThings.Heap(seed, kind),
        };
    }

    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, List<string>> leftOut = new();

    public static IReadOnlyList<string> LeftOut(SettlementBuilding h)
    {
        ChalkQuarterKit.Make(h);
        return leftOut.TryGetValue(h.household.name, out var l) ? l : new List<string>();
    }

    public static void Furnish(KitRecipe r, SettlementBuilding h, List<ChalkFloor> floors, ChalkParts.Thatch roof)
    {
        int seed = h.seed, people = h.household.people;
        var (work, own) = Of(h);
        bool inn = h.household.use == "inn";
        var rooms = floors.Select(f => new ChalkRoom(r, f, f.under ? roof : null)).ToList();
        var ground = rooms[0];
        var fire = new Vector2((floors[0].hearth.x0 + floors[0].hearth.x1) * 0.5f, (floors[0].hearth.z0 + floors[0].hearth.z1) * 0.5f);
        var away = ground.Mid * 2f - fire;
        bool heavy(string w) => w is "oven" or "press" or "casks" or "trough" or "barrel" or "heap:wheel" or "heap:lamb" || w.StartsWith("bench") || w.StartsWith("shelves");

        if (inn)
        {
            ground.Stand(ChalkThings.Casks(seed, 4), new Vector2(floors[0].x1, floors[0].z1 * 0.4f), new[] { ChalkRoom.Right, ChalkRoom.Back }, 0.7f);
            var bar = ChalkThings.Table(seed + 3, 2.4f, 0.6f, "");
            ground.Free(bar, new Vector2(floors[0].x1 - 2.2f, 2.6f), 0.55f, 90f);
            for (int k = 0; k < 3; k++)
            {
                var at = ground.Free(ChalkThings.Table(seed + 10 + k, 1.7f, 0.75f), new Vector2(3.4f + 1.9f * k, k % 2 == 0 ? 2.2f : 5.4f), 0.62f, k % 2 == 0 ? 90f : 0f, false);
                if (at is not { } p) continue;
                foreach (int s in new[] { -1, 1 }) ground.Put(ChalkThings.Form(seed, 1.5f), k % 2 == 0 ? p.x + s * 0.6f : p.x, k % 2 == 0 ? p.y : p.y + s * 0.6f, k % 2 == 0 ? 90f : 0f);
            }
            ground.Stand(ChalkThings.Dresser(seed, 1.3f), away, null, 0.4f);
        }
        else
        {
            foreach (var w in work.Where(w => heavy(w)).OrderByDescending(w => w is "oven" or "press")) ground.Stand(Thing(w, seed + w.Length), w.StartsWith("bench") ? new Vector2(ground.Mid.x, floors[0].z0) : away, null, 0.5f);
            var table = ChalkThings.Table(seed + 1, people > 3 ? 1.5f : 1.1f, 0.7f);
            var at = ground.Free(table, Vector2.Lerp(ground.Mid, fire, 0.35f), 0.46f, U(seed, 5, 8801) < 0.5f ? 90f : 0f, false) ?? ground.Free(ChalkThings.Table(seed + 1, 0.9f, 0.6f), ground.Mid, 0.36f, 0f, false);
            if (at == null) ground.Stand(ChalkThings.Table(seed + 1, 0.95f, 0.55f), ground.Mid, null, 0.4f);
        }
        ground.Stand(ChalkThings.WaterJar(seed), new Vector2(floors[0].door.Value.middle, floors[0].z0), null, 0f);
        ground.Stand(ChalkThings.Logs(seed), fire, null, 0f, 0.02f);
        if (!inn) ground.Stand(ChalkThings.Settle(seed, h.kit == ChalkQuarterKit.Cottage ? 1.3f : 1.6f), fire, null, 0.4f);

        int beds = people;
        var up = rooms.Skip(1).Reverse().ToList();
        int turn = 0;
        string[] blankets = { ChalkParts.Blue, ChalkParts.PaleBlue, ChalkParts.Gold, ChalkParts.Wool };
        if (inn)
        {
            foreach (var x in new[] { 1.4f, 4f, 6.6f, 9.2f, 11.6f }) up[0].Stand(ChalkThings.Cot(seed + (int)(x * 10f), 1.9f, 0.85f, blankets[turn++ % 4]), new Vector2(x, 0.5f), new[] { ChalkRoom.Front, ChalkRoom.Left, ChalkRoom.Right }, 0.4f);
            up[0].Stand(ChalkThings.BoxBed(seed), new Vector2(up[0].Floor.x1, up[0].Floor.z1), null, 0.45f);
            up[0].Stand(ChalkThings.Hutch(seed), up[0].Mid, null, 0.4f);
        }
        else
        {
            for (int k = 0; beds > 0 && k < 8; k++)
            {
                var room = up[k % up.Count];
                bool pair = k == 0 && people > 1;
                var bed = pair && !room.Floor.loft ? ChalkThings.BoxBed(seed, 2, blankets[seed % 3]) : pair ? ChalkThings.Cot(seed, 1.95f, 1.2f, blankets[seed % 3]) : people >= 5 && beds >= 3 && !room.Floor.loft ? ChalkThings.Bunks(seed + k) : ChalkThings.Cot(seed + k, beds > 2 ? 1.6f : 1.85f, 0.78f, blankets[(k + seed) % 4]);
                int before = room.left.Count;
                var at = room.Stand(bed, new Vector2(k % 2 == 0 ? room.Floor.x0 : room.Floor.x1, k < 2 ? room.Floor.z1 : room.Floor.z0), null, 0.38f);
                if (at == null)
                {
                    room.left.RemoveAt(before);
                    bed = ChalkThings.Cot(seed + k, 1.6f, 0.7f, blankets[(k + seed) % 4]);
                    foreach (var other in up.Append(ground))
                        if (at == null)
                        {
                            before = other.left.Count;
                            at = other.Stand(bed, other.Mid, null, 0.3f, 0.02f);
                            if (at == null && other != ground) other.left.RemoveAt(before);
                        }
                }
                beds -= bed.rests.Where(q => q.lying).Sum(q => pair ? 2 : q.takes);
            }
            foreach (var w in work.Where(w => !heavy(w)))
            {
                var thing = Thing(w, seed + w.Length * 3);
                bool big = w.StartsWith("loom") || w == "wheel" || w == "heap:dummy" || w.StartsWith("bench");
                Try(big ? up.Concat(new[] { ground }) : new[] { ground }.Concat(up), thing, away);
            }
        }
        if (Trades.ContainsKey(h.household.use) || Trades.ContainsKey($"{h.household.use}:{h.household.name}"))
        {
            var mine = Thing(own, seed + 77);
            Try(rooms, mine, ground.Mid);
        }
        Try(up.Append(ground), ChalkThings.Hutch(seed + 5, 1f), up[0].Mid, true);
        if (h.kit == ChalkQuarterKit.House && !inn) Try(new[] { ground }.Concat(up), ChalkThings.Dresser(seed + 6, 1.1f), away, true);
        string[] more = { "heap:baskets", "heap:pots", "heap:sacks", "rack:coats", "heap:chest", "rack:hams" };
        for (int k = 0; k < (h.kit == ChalkQuarterKit.House ? 5 : 2); k++) Try(k % 2 == 0 ? new[] { ground } : up.Concat(new[] { ground }), Thing(more[(k + seed) % more.Length], seed + 40 + k), k % 2 == 0 ? new Vector2(floors[0].x0, floors[0].z1) : new Vector2(floors[0].x1, floors[0].z0), true);
        foreach (var room in up.Where(q => !q.Floor.loft))
        {
            Try(new[] { room }, ChalkThings.Hutch(seed + 8, 0.9f), new Vector2(room.Floor.x1, room.Mid.y), true);
            Try(new[] { room }, Thing(more[(seed + 3) % 2 * 4], seed + 51), new Vector2(room.Mid.x, room.Floor.z1), true);
            Try(new[] { room }, ChalkThings.Table(seed + 52, 0.8f, 0.5f), new Vector2(room.Floor.x0, room.Mid.y), true);
            Try(new[] { room }, ChalkThings.Stool(seed + 53), new Vector2(room.Floor.x0, room.Mid.y), true);
        }
        for (int k = 0; k < Mathf.Min(3, people); k++) ground.Free(ChalkThings.Stool(seed + k), Vector2.Lerp(ground.Mid, fire, 0.4f + 0.1f * k) + new Vector2(0.5f - 0.5f * k, 0.6f * (k % 2)), 0.1f, 90f * k, false);

        void Try(IEnumerable<ChalkRoom> where, KitRecipe thing, Vector2 wish, bool may = false)
        {
            foreach (float use in new[] { 0.42f, 0.2f })
                foreach (var room in where)
                {
                    int before = room.left.Count;
                    if (room.Stand(thing, wish, null, use) != null) return;
                    room.left.RemoveRange(before, room.left.Count - before);
                }
            if (!may) ground.left.Add(thing.type);
        }

        Hung(r, h, floors[0], seed);
        foreach (var room in rooms)
        {
            var f = room.Floor;
            if (f.lit != null) f.lit.Windowed(w => w * 3.2f);
            float x = room.Mid.x, z = room.Mid.y, head = f.under ? (roof.alongZ ? roof.Under(x, z) : roof.Under(z, x)) - 0.35f : f.y + f.high;
            float drop = f.under ? Mathf.Max(0.4f, head - f.y - 2.35f) : 0.18f;
            r.Within = true;
            var at = ChalkParts.Lamp(r, new Vector3(x, head, z), drop, 0.8f);
            r.Within = false;
            if (f.lit != null)
            {
                f.lit.lamp = at;
                r.storeys.Add(f.lit);
            }
            if (f == floors[0] && !inn) room.Put(ChalkThings.Rug(seed, 2.1f, 1.5f), Mathf.Lerp(room.Mid.x, fire.x, 0.42f), Mathf.Lerp(room.Mid.y, fire.y, 0.42f), 90f, 0.002f);
            else room.Put(ChalkThings.Rug(seed + 9, f.loft ? 1.3f : 2f, f.loft ? 0.9f : 1.35f), room.Mid.x, room.Mid.y, 90f * (seed % 2), 0.002f);
        }
        leftOut[h.household.name] = rooms.SelectMany(q => q.left).ToList();
    }

    static void Hung(KitRecipe r, SettlementBuilding h, ChalkFloor f, int seed)
    {
        string dado = h.household.standing == Standing.High ? ChalkParts.PaleBlue : U(seed, 1, 8831) < 0.35f ? CityLooks.Cob : U(seed, 1, 8831) < 0.65f ? ChalkParts.PaleBlue : CityLooks.OchreBoard;
        void Band(bool alongX, float plane, int into, float a, float b, IEnumerable<(float lo, float hi)> gaps)
        {
            var cuts = gaps.OrderBy(g => g.lo).ToList();
            float at = a;
            void Lay(float p, float q)
            {
                if (q - p < 0.05f) return;
                Vector3 P(float s, float y) => alongX ? new Vector3(s, y, plane + into * 0.006f) : new Vector3(plane + into * 0.006f, y, s);
                var n = alongX ? new Vector3(0f, 0f, into) : new Vector3(into, 0f, 0f);
                ChalkParts.Quad(r, dado, P(p, 0f), P(q, 0f), P(q, 0.78f), P(p, 0.78f), n, GrownShown.Whole, true);
                ChalkParts.Quad(r, ChalkParts.DarkOak, P(p, 0.78f), P(q, 0.78f), P(q, 0.84f), P(p, 0.84f), n, GrownShown.Whole, true);
            }
            foreach (var (lo, hi) in cuts)
            {
                Lay(at, Mathf.Min(b, lo));
                at = Mathf.Max(at, hi);
            }
            Lay(at, b);
        }
        Band(true, f.z0, 1, f.x0, f.x1, new[] { (f.door.Value.Lo - 0.02f, f.door.Value.Hi + 0.02f) });
        Band(true, f.z1, -1, f.x0, f.x1, Array.Empty<(float, float)>());
        Band(false, f.x0, 1, f.z0, f.z1, Array.Empty<(float, float)>());
        Band(false, f.x1, -1, f.z0, f.z1, Array.Empty<(float, float)>());
        r.Within = true;
        r.Begin(KitPart.Beam, ChalkParts.Ash);
        float y = f.high - 0.08f, z = Mathf.Lerp(f.z0, f.z1, 0.62f);
        if (f.high > 2.1f)
            for (int k = 0; k < 7; k++)
            {
                float x = Mathf.Lerp(f.x0 + 1.2f, f.x1 - 1.2f, k / 6f);
                if (k % 3 == 0) r.Add(SolidShape.Cone, U(seed, k, 8832) < 0.5f ? ChalkParts.Hedge : ChalkParts.PaleBlue, new Vector3(x, y - 0.12f, z), new Vector3(0.18f, 0.3f, 0.18f), Quaternion.identity);
                else if (k % 3 == 1) r.Add(SolidShape.Round, CityLooks.OchreBoard, new Vector3(x, y - 0.06f, z), new Vector3(0.3f, 0.16f, 0.3f), Quaternion.identity);
                else r.Add(SolidShape.Cone, CityLooks.Smoked, new Vector3(x, y - 0.16f, z), new Vector3(0.17f, 0.36f, 0.17f), Quaternion.identity);
            }
        r.Begin(KitPart.Panel, ChalkParts.Blue);
        float bz = Mathf.Lerp(f.z0, f.z1, 0.22f);
        bool right = f.hearth.x0 > (f.x0 + f.x1) * 0.5f;
        float wall = right ? f.x1 - 0.012f : f.x0 + 0.012f;
        string[] stripe = { ChalkParts.Blue, ChalkParts.Wool, ChalkParts.Gold, ChalkParts.PaleBlue, ChalkParts.Linen };
        if (f.hearth.z0 - f.z0 > 2f)
            for (int k = 0; k < 6; k++) r.Box(stripe[(k + seed) % 5], new Vector3(wall - 0.012f, 1.02f, bz - 0.6f + 0.2f * k), new Vector3(wall + 0.012f, 1.95f, bz - 0.4f + 0.2f * k));
        r.Within = false;
    }

    static void Set(KitRecipe r, KitRecipe piece, float x, float z, float turn, float y)
    {
        r.Inside = true;
        r.Place(piece, x, z, turn, y);
        r.Inside = false;
    }

    public static void Store(KitRecipe r, float x0, float x1, float z0, float z1, float y, float up, (float x0, float z0, float x1, float z1) keep, int seed)
    {
        for (int k = 0; k < 4; k++)
        {
            float z = z0 + 1.9f + k * 2.9f;
            if (z > z1 - 1f) break;
            Set(r, ChalkThings.Bales(seed + k, 2, k % 2 == 0 ? 3 : 2, 2), x0 + 0.95f, z, 270f, y);
            if (z + 1.3f < keep.z0) Set(r, k % 2 == 0 ? ChalkThings.Casks(seed + k, 3) : ChalkThings.Bales(seed + k + 9, 2, 2, 2), x1 - (k % 2 == 0 ? 0.6f : 0.95f), z, 90f, y);
            Set(r, ChalkThings.Bales(seed + k + 20, 2, k == 1 ? 1 : 2, 2), x0 + 0.95f, z, 270f, up);
            if (z + 1.3f < keep.z0 && k > 0) Set(r, k == 2 ? ChalkThings.Heap(seed, "sacks") : ChalkThings.CheeseShelves(seed + k, 2.2f), x1 - (k == 2 ? 0.6f : 0.35f), z, 90f, up);
        }
        Set(r, ChalkThings.Heap(seed, "scales"), (x0 + x1) * 0.5f + 1.5f, z0 + 1.4f, 90f, y);
        Set(r, ChalkThings.Heap(seed, "rope"), x1 - 1f, z0 + 1f, 0f, up);
    }

    public static void Works(KitRecipe r, bool dyes, float w, float d, float up, float top, (float x0, float z0, float x1, float z1) stair, int seed, KitStorey lit, ChalkHole door)
    {
        const float T = ChalkParts.Thick;
        lit.Windowed(_ => 3f);
        if (dyes)
        {
            string[] dye = { ChalkParts.Blue, ChalkParts.Gold, ChalkParts.PaleBlue };
            Set(r, ChalkThings.Vat(seed, dye[0]), T + 1.25f, T + 1.3f, 0f, 0f);
            Set(r, ChalkThings.Vat(seed + 1, dye[1]), T + 1.25f, d - T - 2.6f, 90f, 0f);
            Set(r, ChalkThings.Vat(seed + 2, dye[2]), w - T - 1.4f, T + 1.4f, 180f, 0f);
            Set(r, ChalkThings.Heap(seed, "baskets"), w * 0.5f - 0.6f, d - T - 0.5f, 0f, 0f);
            var at = new Vector3(0.95f, 0f, d - T - 0.62f);
            r.Within = true;
            r.Begin(KitPart.Wall, ChalkParts.Flint);
            r.Box(ChalkParts.Flint, new Vector3(T, 0f, d - T - 1.15f), new Vector3(1.6f, 0.4f, d - T));
            ChalkThings.Fire(r, at + Vector3.up * 0.42f, seed, 1.2f);
            r.Within = false;
            lit.fire = at + new Vector3(0.3f, 0.8f, -0.3f);
            lit.fireMost = 1f;
        }
        else
        {
            for (int k = 0; k < 4; k++)
            {
                float x = T + 1.15f + k * 3f;
                if (Mathf.Abs(x - door.middle) < 2.8f) x = door.middle + (k == 1 ? -2.8f : 2.8f);
                if (x > w - T - 1f || x < T + 0.95f) continue;
                Set(r, ChalkThings.Loom(seed + k, new[] { ChalkParts.Blue, ChalkParts.Wool, ChalkParts.Gold, ChalkParts.PaleBlue }[k]), x, T + 0.95f, 180f, 0f);
            }
            Set(r, ChalkThings.Loom(seed + 8, ChalkParts.PaleBlue), T + 1.1f, d - T - 1f, 0f, 0f);
            Set(r, ChalkThings.Loom(seed + 9, ChalkParts.Blue), T + 3.6f, d - T - 1f, 0f, 0f);
            Set(r, ChalkThings.Wheel(seed), T + 5.6f, d - T - 0.5f, 0f, 0f);
            Set(r, ChalkThings.Heap(seed, "fleeces"), T + 6.8f, d - T - 0.5f, 0f, 0f);
            Set(r, ChalkThings.Table(seed + 4, 2.2f, 0.9f, ""), w * 0.5f, d * 0.5f, 0f, 0f);
            for (int k = 0; k < 4; k++) r.Box(new[] { ChalkParts.Blue, ChalkParts.Gold, ChalkParts.Wool, ChalkParts.PaleBlue }[k], new Vector3(w * 0.5f - 0.95f + 0.48f * k, 0.76f, d * 0.5f - 0.36f), new Vector3(w * 0.5f - 0.55f + 0.48f * k, 0.88f + 0.09f * (k % 3), d * 0.5f + 0.36f));
            Set(r, ChalkThings.Heap(seed + 5, "baskets"), w * 0.5f - 1.9f, d * 0.5f, 0f, 0f);
            Set(r, ChalkThings.Bales(seed, 1, 1), w - T - 0.9f, d * 0.45f, 90f, 0f);
        }
        string[] cloths = { ChalkParts.PaleBlue, ChalkParts.Wool, ChalkParts.Blue, ChalkParts.Gold, ChalkParts.Linen };
        int rows = Mathf.RoundToInt((w - 3f) / 1.7f);
        for (int k = 0; k < rows; k++)
        {
            float x = 1.4f + 1.7f * k, z0 = 1.6f, z1 = x > stair.x0 - 1.2f ? stair.z0 - 0.5f : d - 1.8f;
            r.Within = true;
            ChalkParts.Bar(r, ChalkParts.Ash, new Vector3(x, top - 0.4f, z0 - 0.2f), new Vector3(x, top - 0.4f, z1 + 0.2f), 0.07f, SolidShape.Box);
            foreach (float z in new[] { z0, z1 }) ChalkParts.Bar(r, ChalkParts.Rope, new Vector3(x, top - 0.4f, z), new Vector3(x, top + 0.9f, z), 0.03f);
            r.Within = false;
            var g = new Grown(r) { shown = GrownShown.Whole, within = true };
            float drop = Mathf.Min(top - 0.45f - up - 0.35f, 1.6f + U(seed, k, 8811));
            int salt = k;
            ChalkParts.TwoSided(g, 4, 2, (i, j) => new Vector3(x + 0.07f * Mathf.Sin(i * 1.9f + salt + j), top - 0.42f - drop * j / 2f, Mathf.Lerp(z0, z1, i / 4f)), cloths[(k + (dyes ? 2 : 0)) % cloths.Length]);
        }
        var loft = new KitStorey { lo = new Vector3(0.1f, up, 0.1f), hi = new Vector3(w - 0.1f, top + 6f, d - 0.1f), faces = true, doors = { new Vector3(w * 0.3f, up + 1.2f, -0.6f), new Vector3(w * 0.7f, up + 1.2f, d + 0.6f) } };
        foreach (var (x, z) in new[] { (0.2f, -0.5f), (0.8f, -0.5f), (0.25f, d + 0.5f), (0.75f, d + 0.5f) }) loft.Open((new Vector3(w * x, up + 1.3f, z), 2.6f));
        r.storeys.Add(loft);
    }

    public static void Loft(KitRecipe r, float w, float d, float up, (float x0, float z0, float x1, float z1) stair, int seed)
    {
        Set(r, ChalkThings.Bench(seed, "sawyer", 2.4f), 2f, d - 1f, 0f, 0f);
        Set(r, ChalkThings.Rack(seed, "tools", 2.2f), 5.2f, d - 0.36f, 0f, 0f);
        Set(r, ChalkThings.Rack(seed + 1, "saws", 2.2f), 8.2f, d - 0.36f, 0f, 0f);
        Set(r, ChalkThings.Bench(seed + 1, "trenail maker", 2.2f), 9.4f, d - 2.6f, 0f, 0f);
        Set(r, ChalkThings.Bench(seed + 2, "caulker", 2f), 14f, d - 1f, 0f, 0f);
        r.Within = true;
        r.Begin(KitPart.Plank, ChalkParts.Oak);
        for (int k = 0; k < 9; k++)
        {
            float y = 0.12f + 0.16f * (k / 3), z = 4.6f + 0.36f * (k % 3);
            r.Box(k % 2 == 0 ? ChalkParts.Oak : CityLooks.FreshPlank, new Vector3(1.2f + 0.15f * (k % 2), y, z), new Vector3(8.6f - 0.3f * (k % 3), y + 0.12f, z + 0.32f));
        }
        Vector3 last = Vector3.zero;
        for (int s = 0; s < 2; s++)
            for (int k = 0; k <= 8; k++)
            {
                float a = Mathf.PI * (0.05f + 0.45f * k / 8f);
                var p = new Vector3(12.2f + 3f * Mathf.Cos(a), 0.35f + 0.5f * s, 3.2f + 3.2f * Mathf.Sin(a));
                if (k > 0) ChalkParts.Slat(r, s == 0 ? ChalkParts.Oak : CityLooks.FreshPlank, last, p, 0.26f, 0.24f, Vector3.up);
                last = p;
            }
        foreach (var (x, z) in new[] { (14.9f, 3.9f), (12.6f, 6.1f) }) r.Box(ChalkParts.DarkOak, new Vector3(x - 0.2f, 0f, z - 0.2f), new Vector3(x + 0.2f, 0.23f, z + 0.2f));
        const float y1 = 0.012f;
        for (int k = 0; k < 9; k++)
        {
            float half = 3.4f * Mathf.Sqrt(1f - Mathf.Pow(k / 9f, 2.2f)), high = 4.6f + 0.3f * k;
            foreach (int s in new[] { -1, 1 })
            {
                Vector2 before = default;
                for (int q = 0; q <= 8; q++)
                {
                    float t = q / 8f, wide = half * Mathf.Pow(1f - Mathf.Pow(1f - t, 2.6f), 1f / 2.6f);
                    var p = new Vector2(7.4f + s * wide, 1.5f + high * t);
                    if (q > 0)
                    {
                        var way = (p - before).normalized;
                        var n = new Vector2(-way.y, way.x) * 0.022f;
                        ChalkParts.Quad(r, k % 3 == 0 ? ChalkParts.Blue : ChalkParts.Iron, new Vector3(before.x - n.x, up + y1, before.y - n.y), new Vector3(before.x + n.x, up + y1, before.y + n.y), new Vector3(p.x + n.x, up + y1, p.y + n.y), new Vector3(p.x - n.x, up + y1, p.y - n.y), Vector3.up, GrownShown.Whole, true);
                    }
                    before = p;
                }
            }
        }
        for (int k = 0; k < 7; k++) ChalkParts.Quad(r, ChalkParts.Iron, new Vector3(3.6f, up + y1, 1.5f + k * 0.9f), new Vector3(11.2f, up + y1, 1.5f + k * 0.9f), new Vector3(11.2f, up + y1, 1.52f + k * 0.9f), new Vector3(3.6f, up + y1, 1.52f + k * 0.9f), Vector3.up, GrownShown.Whole, true);
        for (int k = 0; k < 6; k++)
        {
            Vector3 before = default;
            for (int q = 0; q <= 6; q++)
            {
                float t = q / 6f, a = Mathf.PI * 0.5f * t;
                var p = new Vector3(13f + 1.2f * k + 0.9f * Mathf.Cos(a), up + 1.3f + 2.4f * Mathf.Sin(a) * (1f - 0.05f * k), d * 0.5f + 1.2f);
                if (q > 0) ChalkParts.Slat(r, ChalkParts.Ash, before, p, 0.1f, 0.03f, Vector3.forward);
                before = p;
            }
        }
        ChalkParts.Bar(r, ChalkParts.DarkOak, new Vector3(12.6f, up + 3.8f, d * 0.5f + 1.2f), new Vector3(20f, up + 3.8f, d * 0.5f + 1.2f), 0.1f);
        r.Within = false;
        Set(r, ChalkThings.Bench(seed + 5, "master framer", 2.4f), 15f, 1.2f, 180f, up);
        Set(r, ChalkThings.Bench(seed + 6, "map maker", 2f), 18.4f, 1.2f, 180f, up);
        Set(r, ChalkThings.Stool(seed), 15f, 2.1f, 180f, up);
        Set(r, ChalkThings.Stool(seed), 18.2f, 2.1f, 180f, up);
    }

    public static void Tar(KitRecipe r, float w, float d, float stack, int seed, KitStorey lit)
    {
        float x = w * 0.5f, z = d - 1.7f;
        r.Begin(KitPart.Wall, ChalkParts.Flint);
        r.Box(ChalkParts.Flint, new Vector3(x - 1.1f, 0f, z - 0.8f), new Vector3(x - 0.7f, 0.8f, z + 1.2f));
        r.Box(ChalkParts.Flint, new Vector3(x + 0.7f, 0f, z - 0.8f), new Vector3(x + 1.1f, 0.8f, z + 1.2f));
        r.Box(ChalkParts.Flint, new Vector3(x - 0.7f, 0f, z + 0.8f), new Vector3(x + 0.7f, 0.8f, z + 1.2f));
        r.Add(SolidShape.Round, CityLooks.OchreBoard, new Vector3(x, 0.98f, z), new Vector3(1.7f, 0.5f, 1.7f), Quaternion.identity);
        r.Add(SolidShape.Round, ChalkParts.Iron, new Vector3(x, 1.24f, z), new Vector3(1.5f, 0.03f, 1.5f), Quaternion.identity);
        r.Within = true;
        ChalkThings.Fire(r, new Vector3(x, 0.02f, z - 0.2f), seed, 1.5f);
        r.Within = false;
        lit.fire = new Vector3(x, 0.55f, z - 0.75f);
        ChalkParts.Stack(r, new Vector3(x - 0.5f, 0.8f, d - 0.85f), 1f, 0.6f, stack, seed);
        for (int k = 0; k < 3; k++) ChalkParts.Barrel(r, new Vector3(0.75f + 0.1f * k, 0f, 2.2f + 0.85f * k), 0.66f, 0.92f, ChalkParts.Iron);
        ChalkParts.Barrel(r, new Vector3(w - 0.8f, 0f, d - 1.2f), 0.66f, 0.92f, ChalkParts.Iron);
        Set(r, ChalkThings.Logs(seed), w - 0.75f, d - 2.5f, 90f, 0f);
        Set(r, ChalkThings.Logs(seed + 1), w - 0.75f, d - 3.5f, 90f, 0f);
    }

    public static void Forge(KitRecipe r, float w, float d, float stack, int seed, KitStorey lit)
    {
        float x = w - 2f, z = d - 1.3f;
        r.Begin(KitPart.Wall, ChalkParts.Flint);
        r.Box(ChalkParts.Flint, new Vector3(x - 1.1f, 0f, z - 0.8f), new Vector3(x + 1.1f, 0.85f, d - 0.26f));
        r.Within = true;
        ChalkThings.Fire(r, new Vector3(x, 0.85f, z - 0.1f), seed, 1.3f);
        r.Within = false;
        lit.fire = new Vector3(x - 0.3f, 1.3f, z - 0.5f);
        r.Add(SolidShape.Pyramid, ChalkParts.White, new Vector3(x, 2.75f, z + 0.1f), new Vector3(2.3f, 1.6f, 1.7f), Quaternion.identity);
        ChalkParts.Stack(r, new Vector3(x - 0.45f, 2.9f, z - 0.2f), 0.9f, 0.75f, stack, seed);
        Set(r, ChalkThings.Anvil(seed), x - 0.6f, z - 1.9f, 0f, 0f);
        Set(r, ChalkThings.Bench(seed, "smith", 2f), 1.4f, d - 0.7f, 0f, 0f);
        Set(r, ChalkThings.Rack(seed, "tools", 1.8f), 3.5f, d - 0.45f, 0f, 0f);
        Set(r, ChalkThings.Heap(seed, "wheel"), 0.6f, d * 0.55f, 270f, 0f);
        ChalkParts.Barrel(r, new Vector3(x - 1.6f, 0f, z), 0.6f, 0.7f);
    }

    public static void Mill(KitRecipe r, float x0, float x1, float z0, float z1, float y, int seed)
    {
        float x = (x0 + x1) * 0.5f, z = z1 - 1.25f;
        r.Within = true;
        r.Begin(KitPart.Tub, ChalkParts.Sarsen);
        r.Add(SolidShape.Round, ChalkParts.Oak, new Vector3(x, y + 0.42f, z), new Vector3(1.85f, 0.84f, 1.85f), Quaternion.identity);
        r.Add(SolidShape.Round, ChalkParts.Sarsen, new Vector3(x, y + 0.98f, z), new Vector3(1.6f, 0.28f, 1.6f), Quaternion.identity);
        ChalkParts.Bar(r, ChalkParts.DarkOak, new Vector3(x, y + 1f, z), new Vector3(x, y + 4.4f, z), 0.28f);
        r.Add(SolidShape.Round, ChalkParts.Oak, new Vector3(x, y + 4.4f, z + 0.35f), new Vector3(2.2f, 0.2f, 2.2f), Quaternion.Euler(90f, 0f, 0f));
        ChalkParts.Bar(r, ChalkParts.DarkOak, new Vector3(x, y + 4.4f, z - 1.6f), new Vector3(x, y + 4.4f, z1), 0.34f);
        r.Add(SolidShape.Pyramid, ChalkParts.Oak, new Vector3(x + 0.35f, y + 1.7f, z - 0.35f), new Vector3(0.9f, 0.7f, 0.9f), Quaternion.Euler(180f, 0f, 0f));
        r.Within = false;
        Set(r, ChalkThings.Heap(seed, "sacks"), x1 - 0.55f, z0 + 0.8f, 90f, y);
        Set(r, ChalkThings.Heap(seed + 1, "sacks"), x0 + 0.55f, z1 - 0.75f, 270f, y);
    }

    public static void Watch(KitRecipe r, float w, float up, int seed)
    {
        Set(r, ChalkThings.Table(seed, 0.95f, 0.62f), w * 0.5f, w * 0.5f, 0f, 0f);
        Set(r, ChalkThings.Stool(seed), w * 0.5f - 0.1f, w * 0.5f + 0.62f, 0f, 0f);
        float c = w * 0.5f;
        r.Begin(KitPart.Tower, ChalkParts.White);
        r.Box(ChalkParts.White, new Vector3(c - 0.4f, up, c + 0.35f), new Vector3(c + 0.4f, up + 0.95f, c + 1.15f));
        r.Add(SolidShape.Round, ChalkParts.Iron, new Vector3(c, up + 1.1f, c + 0.75f), new Vector3(0.95f, 0.3f, 0.95f), Quaternion.identity);
        ChalkThings.Fire(r, new Vector3(c, up + 1.18f, c + 0.75f), seed, 1.6f);
        r.Glow(SolidShape.Round, CityLooks.Glow, new Vector3(c, up + 1.55f, c + 0.75f), new Vector3(0.75f, 0.8f, 0.75f), Quaternion.identity);
        r.Inside = true;
        r.Place(ChalkThings.Form(seed, 1.5f), w - 1.2f, c + 0.6f, 90f, up);
        r.Inside = false;
        ChalkParts.Bar(r, ChalkParts.DarkOak, new Vector3(0.75f, up + 2.5f, w - 0.9f), new Vector3(0.75f, up + 2.5f, 1.8f), 0.1f, SolidShape.Box);
        r.Add(SolidShape.Cone, ChalkParts.Gold, new Vector3(0.75f, up + 2.05f, w * 0.62f), new Vector3(0.5f, 0.6f, 0.5f), Quaternion.identity);
        ChalkParts.Bar(r, ChalkParts.Rope, new Vector3(0.75f, up + 1.85f, w * 0.62f), new Vector3(0.75f, up + 1.05f, w * 0.62f), 0.03f);
    }

    public static void Hall(KitRecipe r, float w, float d, int seed)
    {
        float mid = w * 0.5f;
        for (int k = 0; k < 7; k++)
        {
            float z = 9f + k * 6.4f;
            if (z > d - 3f) break;
            Set(r, ChalkThings.Bales(seed + k, 3, k % 3 == 1 ? 4 : 3, 3), 2.1f, z, 270f, 0f);
            if (z > ChalkHall.StairFrom + 2.5f) Set(r, k % 3 == 2 ? ChalkThings.Bales(seed + k + 40, 2, 2, 3) : ChalkThings.Bales(seed + k + 40, 3, k % 2 == 0 ? 4 : 3, 3), w - 2.1f, z, 90f, 0f);
        }
        for (int k = 0; k < 4; k++)
        {
            float z = 12f + k * 10.4f + (k > 1 ? 1.5f : 0f);
            foreach (int s in new[] { -1, 1 })
            {
                Set(r, ChalkThings.Bench(seed + k + s, "wool grader", 2.6f), mid + s * 2.5f, z, s < 0 ? 270f : 90f, 0f);
                Set(r, ChalkThings.Heap(seed + k * 3 + s, k % 2 == 0 ? "fleeces" : "baskets"), mid + s * 2.6f, z + 2f, 0f, 0f);
            }
        }
        r.Within = true;
        r.Begin(KitPart.Footing, ChalkParts.Sarsen);
        var c = new Vector3(mid, 0f, d * 0.5f);
        r.Add(SolidShape.Round, ChalkParts.Sarsen, c + Vector3.up * 0.2f, new Vector3(3.2f, 0.4f, 3.2f), Quaternion.identity);
        r.Add(SolidShape.Round, ChalkParts.Flint, c + Vector3.up * 0.3f, new Vector3(2.5f, 0.42f, 2.5f), Quaternion.identity);
        ChalkThings.Fire(r, c + Vector3.up * 0.5f, seed, 2.6f);
        foreach (float z in new[] { 14f, 40f })
        {
            ChalkParts.Bar(r, ChalkParts.Iron, new Vector3(mid, 10.8f, z), new Vector3(mid, 4.4f, z), 0.06f);
            ChalkParts.Slat(r, ChalkParts.DarkOak, new Vector3(mid - 2.2f, 4.4f, z), new Vector3(mid + 2.2f, 4.4f, z), 0.2f, 0.14f, Vector3.up);
            foreach (int s in new[] { -1, 1 })
            {
                foreach (float q in new[] { -0.5f, 0.5f }) ChalkParts.Bar(r, ChalkParts.Rope, new Vector3(mid + s * 2.1f, 4.4f, z), new Vector3(mid + s * 2.1f + q, 1.35f + 0.3f * s, z), 0.03f);
                r.Box(ChalkParts.Oak, new Vector3(mid + s * 2.1f - 0.6f, 1.25f + 0.3f * s, z - 0.5f), new Vector3(mid + s * 2.1f + 0.6f, 1.33f + 0.3f * s, z + 0.5f));
            }
        }
        r.Box(ChalkParts.Wool, new Vector3(mid - 2.6f, 1.03f, 13.6f), new Vector3(mid - 1.6f, 1.75f, 14.4f));
        r.Within = false;
        string[] hung = { ChalkParts.Blue, ChalkParts.Gold, ChalkParts.PaleBlue, ChalkParts.Red, ChalkParts.Wool, ChalkParts.Blue, ChalkParts.Gold };
        for (int k = 1; k < ChalkHall.Bays; k++)
        {
            float z = d * k / ChalkHall.Bays;
            foreach (int s in new[] { -1, 1 })
            {
                var g = new Grown(r) { shown = GrownShown.Whole, within = true };
                int salt = k * 3 + s;
                float x = mid + s * 2.55f, wide = 1.15f, drop = k == 4 ? 4.4f : 3.2f + 0.8f * U(seed, salt, 8821);
                ChalkParts.TwoSided(g, 4, 3, (i, j) => new Vector3(x + wide * (i / 4f - 0.5f) * 2f, 10.88f - drop * j / 3f, z + 0.1f * Mathf.Sin(i * 1.4f + j * 0.9f + salt)), hung[(k + (s > 0 ? 3 : 0)) % hung.Length]);
            }
            foreach (int s in new[] { -1, 1 })
            {
                r.Within = true;
                ChalkParts.Lamp(r, new Vector3(mid + s * ChalkHall.Nave, 5.2f, z - 0.55f), 0.5f, 1.3f);
                ChalkParts.Bar(r, ChalkParts.Iron, new Vector3(mid + s * ChalkHall.Nave, 5.2f, z - 0.2f), new Vector3(mid + s * ChalkHall.Nave, 5.2f, z - 0.55f), 0.05f);
                r.Within = false;
            }
        }
        Set(r, ChalkThings.Settle(seed, 1.7f), 3f, 5.9f, 0f, ChalkHall.GalleryUp);
        Set(r, ChalkThings.Heap(seed, "chart"), 1.2f, 4f, 270f, ChalkHall.GalleryUp);
        Set(r, ChalkThings.Table(seed, 1.6f, 0.8f), 4.6f, 3.4f, 0f, ChalkHall.GalleryUp);
    }
}
