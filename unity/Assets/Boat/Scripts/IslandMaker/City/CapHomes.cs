using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The homes of the cap landing from inside (docs/design/studies/city-from-ground/quarters/cap/inside/): a cap house's or a root hut's floors laid out for the household that lives there (CapHousehold) and drawn: the ceiling of gills under its own cap, the stair of shelf fungus grown up the wall through its hole in the floor, its rail, the beds, the hearth, the table, the stores, the work half done and the one thing that is only theirs; the light each room is lit by; and the floor left clear for the game's rooms. What a home could not hold is in left, which the tests hold empty.
public readonly struct CapStair
{
    public const int Steps = 11;
    public const float Wide = 0.74f, Run = 0.265f;

    public readonly float from, way, pitch, up;

    public CapStair(float from, float way, float round, float up)
    {
        this.from = from;
        this.way = way;
        this.up = up;
        pitch = Run / (round - Wide * 0.52f);
    }

    public float Rise => up / Steps;

    public float Angle(float step) => from + way * pitch * (step - 0.5f);

    public float Top => Angle(Steps + 0.35f);

    public bool Covers(float angle, float low, float high, float half)
    {
        for (int k = 1; k < Steps; k++)
            if (Rise * k > low - 0.05f && Rise * k - 0.37f < high + 0.05f && Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, Angle(k) * Mathf.Rad2Deg)) * Mathf.Deg2Rad < half + 0.6f * pitch) return true;
        return false;
    }

    public bool Holed(float angle, float slack = 0f)
    {
        float t = Mathf.DeltaAngle(from * Mathf.Rad2Deg, angle * Mathf.Rad2Deg) * Mathf.Deg2Rad * way / pitch;
        return t > 0.6f - slack && t < Steps - 1.2f + slack;
    }
}

public sealed class CapHome
{
    public readonly List<CapRoom> floors = new();
    public readonly List<KitStorey> lit = new();
    public CapStair? stair;
    public float hearth = float.NaN;
}

public static class CapHomes
{
    const float Front = -Mathf.PI * 0.5f, Round = 2f * Mathf.PI;

    static float Rel(float degrees) => Front + degrees * Mathf.Deg2Rad;

    static readonly float[][] Ways =
    {
        new[] { 95f, 178f, 262f, 62f, 215f, 300f, 140f }, new[] { 262f, 150f, 90f, 200f, 308f, 55f, 228f }, new[] { 180f, 100f, 262f, 300f, 60f, 230f, 140f },
        new[] { 235f, 295f, 170f, 62f, 120f, 325f, 95f }, new[] { 135f, 215f, 62f, 280f, 312f, 95f, 175f }, new[] { 200f, 62f, 125f, 290f, 250f, 320f, 160f },
    };

    static Vector2 P(Vector3 v) => new(v.x, v.z);

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static void Doorway(CapRoom room, float x, float plane, float wide, int hinge)
    {
        float half = wide * 0.5f;
        room.Leave(new Vector2(x, plane + 0.5f), Vector2.right, half + 0.08f, 0.62f);
        if (hinge == 0) return;
        room.Leave(new Vector2(x - hinge * (half + 0.3f), plane + 0.45f), Vector2.right, 0.42f, 0.46f);
        room.Keep(new Vector2(x - hinge * (half + 0.44f), plane + 0.24f), Vector2.right, 0.44f, 0.4f);
    }

    static Vector2 Polar(CapRoom room, float angle, float into) => room.Middle + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (room.Reach(angle) - into);

    public static void Climb(CapRoom low, CapRoom high, CapStair s)
    {
        for (int k = 1; k < CapStair.Steps; k++)
        {
            float a = s.Angle(k);
            var way = new Vector2(-Mathf.Sin(a), Mathf.Cos(a));
            low.Keep(Polar(low, a, CapStair.Wide * 0.5f - 0.1f), way, s.pitch * 0.62f * low.Reach(a), CapStair.Wide * 0.5f + 0.1f);
        }
        for (float a = 0f; a < Round; a += 0.05f)
            if (s.Holed(a)) high.Keep(Polar(high, a, CapStair.Wide * 0.5f), new Vector2(-Mathf.Sin(a), Mathf.Cos(a)), 0.07f, CapStair.Wide * 0.5f + 0.05f);
        low.Use("the stair's foot", Polar(low, s.Angle(-1f), CapStair.Wide * 0.5f + 0.1f));
        high.Use("the stair's head", Polar(high, s.Top, CapStair.Wide * 0.5f + 0.02f));
        var foot = Polar(low, s.Angle(-0.8f), CapStair.Wide * 0.5f);
        low.Leave(foot, new Vector2(-Mathf.Sin(s.Angle(-0.8f)), Mathf.Cos(s.Angle(-0.8f))), 0.33f, 0.36f);
        var head = Polar(high, s.Top + s.way * 0.1f, CapStair.Wide * 0.5f);
        high.Leave(head, new Vector2(-Mathf.Sin(s.Top), Mathf.Cos(s.Top)), 0.36f, 0.38f);
    }

    static Vector3 At(CapRoom room, float angle, float into, float y)
    {
        var p = Polar(room, angle, into);
        return new Vector3(p.x, y, p.y);
    }

    public static KitClimb Stair(Grown g, CapRoom low, CapRoom high, CapStair s, int seed)
    {
        bool was = g.within;
        g.within = true;
        for (int k = 1; k < CapStair.Steps; k++)
        {
            float y = low.floor + s.Rise * k, a0 = s.Angle(k) - 0.58f * s.pitch, a1 = s.Angle(k) + 0.58f * s.pitch, out_ = CapStair.Wide + 0.03f * CapGrowth.Wave(k * 1.7f, seed, 1, 3);
            float A(int i) => Mathf.Lerp(a0, a1, i / 4f);
            float In(int i) => out_ - 0.05f * Mathf.Pow(Mathf.Abs(i / 2f - 1f), 3f);
            g.Sheet(4, 3, (i, j) => At(low, A(i), Mathf.Lerp(-0.05f, In(i), j / 3f), y), (_, j) => j == 2 ? CapGrowth.Puff : k % 2 == 0 ? CapGrowth.Shelf : CapGrowth.WornShelf);
            g.Sheet(4, 1, (i, j) => At(low, A(i), In(i), y - 0.07f * j), (_, _) => CapGrowth.Puff);
            g.Sheet(4, 3, (i, j) => At(low, A(i), Mathf.Lerp(-0.05f, In(i), j / 3f), y - 0.07f - 0.3f * Mathf.Pow(1f - j / 3f, 1.8f)), (_, _) => CityLooks.CapGill);
            foreach (int side in new[] { 0, 4 }) g.Sheet(3, 1, (i, j) => At(low, A(side), Mathf.Lerp(-0.05f, In(side), i / 3f), j == 0 ? y : y - 0.07f - 0.3f * Mathf.Pow(1f - i / 3f, 1.8f)), (_, _) => CapGrowth.WornShelf);
        }
        Vector3 Hand(float k, float into = 0.06f) => At(low, s.Angle(k), into, low.floor + s.Rise * k + 0.88f + 0.03f * (Mathf.RoundToInt(k) % 2));
        var hand = Enumerable.Range(1, 10).Select(k => Hand(k)).ToList();
        hand.Insert(0, Hand(0.4f, -0.04f));
        hand.Add(Hand(10.6f, -0.04f));
        g.Tube(hand, _ => 0.017f, 5, (_, _) => CityLooks.Rope);
        foreach (int k in new[] { 1, 4, 7, 10 })
        {
            g.Tube(new[] { Hand(k, -0.05f) - Vector3.up * 0.03f, Hand(k, 0.075f) }, _ => 0.022f, 6, (_, _) => CapGrowth.Shelf);
            CapGrowth.Puffball(g, Hand(k, 0.085f), 0.032f, 3, CityLooks.CapSkin);
        }
        var held = new List<Vector3>();
        for (int k = 1; k <= 5; k += 2)
        {
            var p = At(low, s.Angle(k), CapStair.Wide + 0.05f, low.floor + s.Rise * k);
            g.Tube(new[] { p - Vector3.up * 0.05f, p + Vector3.up * 0.84f }, t => 0.024f - 0.005f * t, 6, (_, _) => CapGrowth.Shelf);
            CapGrowth.Puffball(g, p + Vector3.up * 0.86f, 0.034f, 3, CityLooks.CapSkin);
            held.Add(p + Vector3.up * 0.8f);
        }
        for (int k = 1; k < held.Count; k++) CapGrowth.Rope(g, held[k - 1], held[k], 0.03f, 0.02f, 4);
        var rail = new List<Vector3>();
        for (int k = 0; k <= 40; k++)
        {
            float a = s.from + s.way * s.pitch * CapStair.Steps * k / 40f;
            if (s.Holed(a, 0.05f)) rail.Add(At(high, a, CapStair.Wide + 0.035f, high.floor));
        }
        var posts = Enumerable.Range(0, 5).Select(k => rail[Mathf.RoundToInt((rail.Count - 1) * k / 4f)]).Prepend(At(high, s.Angle(0.95f), 0.06f, high.floor)).ToList();
        foreach (var p in posts) g.Tube(new[] { p - Vector3.up * 0.06f, p + Vector3.up * 0.86f }, t => 0.026f - 0.006f * t, 6, (_, _) => CapGrowth.Shelf);
        foreach (var p in posts) CapGrowth.Puffball(g, p + Vector3.up * 0.88f, 0.038f, 3, CityLooks.CapSkin);
        for (int k = 1; k < posts.Count; k++)
            foreach (float y in new[] { 0.45f, 0.8f }) CapGrowth.Rope(g, posts[k - 1] + Vector3.up * y, posts[k] + Vector3.up * y, 0.03f, 0.018f, 4);
        g.within = was;
        return new KitClimb("the stair in the wall", Enumerable.Range(1, CapStair.Steps - 1).Select(k => At(low, s.Angle(k), CapStair.Wide * 0.5f, low.floor + s.Rise * k)));
    }

    public static void Decked(Grown g, CapRoom room, CapStair? stair, string look, string other, float thick)
    {
        const int sides = 72;
        bool was = g.within;
        g.within = true;
        float A(int i) => Round * i / sides;
        Vector3 On(int i, int j, float y)
        {
            float a = A(i), past = thick > 0f ? 0.2f : 0.28f, reach = room.Reach(a) + past, hole = reach - CapStair.Wide - past, d = new[] { 0f, 0.36f * hole, 0.7f * hole, hole, reach }[j];
            var m = room.Middle;
            return new Vector3(m.x + Mathf.Cos(a) * d, y, m.y + Mathf.Sin(a) * d);
        }
        bool Holed(int i) => stair is { } s && s.Holed(A(i) + Round / sides * 0.5f);
        g.Sheet(sides, 4, (i, j) => On(i, 4 - j, room.floor), (i, j) => thick > 0f ? i / 2 % 3 == 0 ? other : look : j == 0 ? other : look, true, false, (i, j) => j == 0 && Holed(i));
        if (thick > 0f)
        {
            g.Sheet(sides, 4, (i, j) => On(i, j, room.floor - thick), (_, _) => other, true, false, (i, j) => j == 3 && Holed(i));
            for (int k = 0; k < 9; k++)
            {
                int i = 4 + 8 * k;
                if (Holed(i) || Holed(i - 1)) continue;
                g.Tube(new[] { On(i, 1, room.floor - thick - 0.02f), On(i, 4, room.floor - thick - 0.04f) }, t => 0.035f + 0.03f * t, 6, (_, _) => look, null, false);
            }
            for (int i = 0; i < sides; i++)
            {
                if (!Holed(i)) continue;
                int q = i;
                g.Leaf(1, 1, (e, j) => On((q + e) % sides, 3, room.floor - thick * j), look);
                foreach (var (edge, next) in new[] { (i, (i + sides - 1) % sides), (i + 1, (i + 1) % sides) })
                    if (!Holed(next)) g.Leaf(1, 1, (e, j) => On(edge % sides, 3 + e, room.floor - thick * j), look);
            }
        }
        g.within = was;
    }

    public static CapCraft Draw(Grown g, KitRecipe r, CapRoom room, KitStorey lit, int seed)
    {
        bool was = g.within;
        var frame = (g.at, g.turn);
        g.within = true;
        foreach (var (what, at) in room.uses) lit.stands.Add((what, new Vector3(at.x, room.floor, at.y)));
        lit.wanting.AddRange(room.left);
        lit.wanting.AddRange(room.Unreached().Select(u => u + ", not reached"));
        lit.clear.AddRange(room.Clear(1.9f));
        for (int k = 0; k < 40; k++) lit.outline.Add(Polar(room, Round * k / 40f, 0f));
        var craft = new CapCraft(g, r, lit, room, seed);
        int n = 0;
        foreach (var p in room.placed)
        {
            g.at = new Vector3(p.at.x, room.floor, p.at.y);
            g.turn = Quaternion.Euler(0f, p.turn, 0f);
            p.thing.draw(new CapCraft(g, r, lit, room, seed * 17 + 101 * n++));
        }
        (g.at, g.turn) = frame;
        g.within = was;
        return craft;
    }

    public static void OnTheWalls(CapCraft c, CapRoom room, CapStair? stair, int seed, int most)
    {
        bool was = c.g.within;
        c.g.within = true;
        int hung = 0;
        for (int k = 0; k < 48 && hung < most; k++)
        {
            float a = Front + Round * Mathf.Repeat(0.31f + 0.382f * k + CapGrowth.U(seed, 1, 8351), 1f);
            var p = Polar(room, a, 0f);
            if (!Away(a, Front, 38f) || room.Windowed(a, 0.34f) || stair is { } s && (s.Holed(a, 3.4f) || s.Holed(a + 0.2f, 2f) || s.Holed(a - 0.2f, 2f))) continue;
            if (room.placed.Any(q => (q.thing.high > 1.05f || q.thing.name.Contains("bed")) && Mathf.Abs(Vector2.Dot(p - q.at, q.Along)) < q.thing.wide * 0.5f + 0.38f && Mathf.Abs(Vector2.Dot(p - q.at, q.In)) < 0.8f)) continue;
            if (c.lit.fire is { } fire && new Vector2(p.x - fire.x, p.y - fire.z).magnitude < 1.25f) continue;
            c.number = seed + 71 * k;
            c.g.at = new Vector3(p.x, room.floor, p.y);
            c.g.turn = Quaternion.Euler(0f, -90f - a * Mathf.Rad2Deg, 0f);
            switch ((hung++ + seed) % 5)
            {
                case 0:
                    foreach (float y in new[] { 1.3f, 1.62f })
                    {
                        c.Shelves(0f, 0.72f, y);
                        c.Clutter(0f, 0.64f, y, 5);
                    }
                    break;
                case 1: c.Hanging(0f, 0.52f, 1.9f, 1.05f, c.Any(CapCraft.Dye, CityLooks.Woad, CityLooks.Madder)); break;
                case 2:
                    c.Stick(c.OnWall(-0.3f, 1.8f, 0.05f), c.OnWall(0.3f, 1.8f, 0.05f), 0.015f);
                    for (int j = 0; j < 4; j++) c.Skein(c.OnWall(-0.24f + 0.16f * j, 1.8f, 0.04f), c.Between(0.3f, 0.5f), c.Any(CityLooks.Rope, CityLooks.Linen, CapCraft.WornDye, CityLooks.Woad), 0.06f);
                    break;
                case 3:
                    foreach (var (x, y, r) in new[] { (-0.14f, 1.6f, 0.17f), (0.2f, 1.42f, 0.13f), (0.17f, 1.74f, 0.1f) })
                        c.In(c.OnWall(x, y, 0.02f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, c.Any(CityLooks.OldPlait, CityLooks.Plait, CapCraft.WornShelf), 14, (r, 0f), (r, 0.03f), (r * 0.85f, 0.045f), (r * 0.5f, 0.02f), (0.001f, 0.015f)));
                    break;
                default:
                    c.Shelves(0f, 0.6f, 1.48f);
                    foreach (float x in new[] { -0.17f, 0f }) c.Lit(c.OnWall(x, 1.48f, 0.1f), 0.045f, x < 0f ? 0.17f : 0.12f);
                    c.MossJar(c.OnWall(0.17f, 1.48f, 0.1f), 0.05f, 0.15f);
                    break;
            }
            room.Window(a, 0.3f);
        }
        (c.g.at, c.g.turn, c.g.within) = (Vector3.zero, Quaternion.identity, was);
    }

    public static void Litter(CapCraft c, CapRoom room, int seed, bool poor, int most)
    {
        bool was = c.g.within;
        c.g.within = true;
        int k = 0;
        foreach (var p in room.Corners(most, 0.13f, seed))
        {
            c.number = seed + 31 * k;
            c.g.at = new Vector3(p.x, room.floor, p.y);
            c.g.turn = Quaternion.Euler(0f, 360f * c.U(), 0f);
            switch ((k++ + seed) % 7)
            {
                case 0: foreach (float s in new[] { -0.05f, 0.05f }) CapGrowth.Boulder(c.g, V(s, 0.035f, 0.02f * s * 20f), V(0.04f, 0.055f, 0.11f), 14f * s * 20f, 2, c.Any(CapCraft.WornShelf, CityLooks.CapBrown)); break;
                case 1: c.Basket(Vector3.zero, 0.12f, 0.17f, c.Any(CapCraft.Flesh, CityLooks.Linen, CapCraft.Puff)); break;
                case 2: c.Jar(Vector3.zero, 0.1f, 0.3f, c.Any(CapCraft.Tuff, CapCraft.WornTuff), CapCraft.Shelf); c.Jar(V(0.09f, 0f, 0.08f), 0.055f, 0.14f, CapCraft.Flesh); break;
                case 3: for (int j = 0; j < 5; j++) c.Stick(V(-0.11f, 0.03f + 0.045f * (j / 2), -0.05f + 0.05f * (j % 3)), V(0.12f, 0.03f + 0.045f * (j / 2), -0.05f + 0.05f * (j % 3)), 0.024f, CapCraft.WornShelf, 6); break;
                case 4: c.Sack(Vector3.zero, 0.24f, c.Any(CapCraft.Puff, CityLooks.Cloth)); break;
                case 5: for (int j = 0; j < 3; j++) CapGrowth.Little(c.g, V(0.07f * Mathf.Cos(2.1f * j), 0f, 0.07f * Mathf.Sin(2.1f * j)), 0.2f - 0.05f * j, 0.07f - 0.012f * j, seed + j); break;
                default: c.Coil(V(0f, 0.01f, 0f), 0.11f, 0.014f, 4); break;
            }
            if (c.U() < 0.5f) CapGrowth.Puffball(c.g, V(0.15f, 0.03f, 0.04f), 0.045f, k, c.Any(CapCraft.Puff, CityLooks.CapSkin, CapCraft.Shelf));
            if (c.U() < 0.5f) c.Jar(V(-0.15f, 0f, 0.06f), 0.05f, 0.13f, c.Any(CapCraft.Flesh, CapCraft.WornTuff));
            else if (c.U() < 0.5f) c.Bowl(V(-0.14f, 0f, 0.05f), 0.07f, 0.045f, CapCraft.WornFlesh);
        }
        (c.g.at, c.g.turn) = (Vector3.zero, Quaternion.identity);
        c.g.within = was;
    }

    static bool Away(float a, float from, float degrees) => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, from * Mathf.Rad2Deg)) > degrees;

    public static int Climbs(int hinge, bool annex) => annex ? -1 : hinge;

    public static CapHome Plan(CapHousehold who, WallForm w, float x, float plane, float wide, int hinge, float upper, bool flue, bool annex, IReadOnlyList<(float angle, float y, float half)> windows, int seed, bool poor, bool balcony, float ceiling)
    {
        var home = new CapHome();
        var start = new Vector2(x, plane + KitRecipe.Body + 0.62f * wide + 0.05f);
        CapRoom room = null;
        float least = float.MaxValue;
        for (int tried = 0; tried < 40; tried++)
        {
            var next = Lower(home, who, w, x, plane, wide, hinge, upper, flue, annex, windows, seed + tried * 7, (Array.IndexOf(CapHousehold.All, who) is var known && known >= 0 ? known : Mathf.Abs(seed) % 89) + tried, poor, ceiling, start);
            float worth = next.left.Count + (Entry(next, start, plane) ? 0f : 0.5f);
            if (worth >= least) continue;
            (room, least) = (next, worth);
            if (least == 0f) break;
        }
        home.floors.Add(room);
        home.hearth = float.NaN;
        foreach (var p in room.placed)
            if (p.thing.name == "a tuff stove") home.hearth = Mathf.Atan2(p.at.y - room.Middle.y, p.at.x - room.Middle.x);
        if (upper > 0f) home.floors.Add(Upstairs(home, who, w, x, plane, upper, windows, seed, balcony, room.placed.All(p => p.thing.name != who.own)));
        return home;
    }

    static bool Entry(CapRoom room, Vector2 start, float plane)
    {
        var clear = room.Clear(1f, start - new Vector2(0f, 0.05f), 1);
        return clear.Count > 0 && clear[0].hi.x - clear[0].lo.x >= 0.65f && clear[0].hi.z - start.y >= 0.75f;
    }

    public static CapStair StairOf(WallForm w, int hinge, bool annex, float upper)
    {
        int climbs = Climbs(hinge, annex);
        return new CapStair(Rel((climbs == hinge ? 46f : 60f) * climbs), climbs, Mathf.Min(w.across, w.deep) - w.thick, upper - CapLandingKit.FloorTop);
    }

    static CapRoom Lower(CapHome home, CapHousehold who, WallForm w, float x, float plane, float wide, int hinge, float upper, bool flue, bool annex, IReadOnlyList<(float angle, float y, float half)> windows, int seed, int order, bool poor, float ceiling, Vector2 start)
    {
        var room = new CapRoom(w, CapLandingKit.FloorTop, start);
        Doorway(room, x, plane, wide, hinge);
        foreach (var (angle, y, half) in windows)
            if (upper <= 0f || y < upper) room.Window(angle, half);
        bool tall = upper > 0f;
        if (tall)
        {
            home.stair = StairOf(w, hinge, annex, upper);
            Climb(room, new CapRoom(w, upper, start), home.stair.Value);
        }
        var ways = Ways[order % Ways.Length];
        float turned = 14f * (CapGrowth.U(seed, 2, 8331) - 0.5f), side = order / Ways.Length % 2 == 0 ? 1f : -1f;
        float Way(int k) => Rel(side * (ways[k] + turned));
        bool smokes = who.work == CapWork.Smoking;
        if (!tall)
            for (int left = who.grown; left > 0; left -= 2) room.Lay(left > 1 ? CapThings.Double(who.cover, poor) : CapThings.Single(left == 1 && who.grown > 1 ? who.second : who.cover, poor), Way(0));
        int young = tall ? 0 : who.children;
        if (young > 1 && room.Lay(CapThings.Shared(who.second), Way(6), true, false)) young -= 2;
        if (!tall)
            for (int k = 0; k < young; k++) room.LayOne(Way(6), true, true, CapThings.Child(k == 0 ? who.second : who.cover, poor), CapThings.Child(k == 0 ? who.second : who.cover, true));
        if (flue) room.Lay(CapThings.Stove(), Way(1), true, true, a => Away(a, Front, 60f) && (upper <= 0f || Away(a, Front + 1.15f, 17f) && Away(a, Front - 1.2f, 17f) && Away(a, Mathf.PI * 0.5f, 17f)) && (!annex || Away(a, 0f, 50f)));
        else if (!smokes) room.Lay(CapThings.EmberPot(poor), Way(1));
        room.LayOne(Way(3), true, true, CapThings.Work(who.work, poor), CapThings.Work(who.work, poor, true));
        int table = (int)(3f * CapGrowth.U(seed, 4, 8331));
        var tray = CapThings.LowTray(who.People, who.cover, poor);
        var nook = CapThings.Nook(who.People, table == 1 ? who.cover : who.second, ceiling);
        var round = CapThings.RoundTable(who.People, who.cover, ceiling);
        var small = CapThings.SmallTable(table == 1 ? who.cover : who.second, ceiling, poor);
        var least = CapThings.LowTray(1, who.cover, poor);
        if (poor) room.LayOne(Way(2), false, true, tray, small, least, CapThings.Squat(who.cover));
        else room.LayOne(Way(2), false, true, table == 0 ? new[] { round, nook, small, least } : new[] { nook, round, small, least });
        if (annex) room.Lay(CapThings.Sacks(), Way(4), false, false);
        else room.LayOne(Way(4), false, true, CapThings.Niche(!poor), CapThings.Sacks(), CapThings.SackAndJar());
        room.Lay(CapThings.Own(who), Way(6), false, !tall);
        room.LayOne(Way(5), false, true, CapThings.Water(), CapThings.WaterJars());
        if (!room.Lay(CapThings.Pegs(who.People, who.cover, who.second), Way(4), false, false)) room.LayOne(Way(0), false, !tall, CapThings.Hooks(who.People, who.cover, who.second), CapThings.Hooks(1, who.cover, who.second));
        if (tall) room.Lay(CapThings.Sacks(), Way(0), false, false);
        if (poor || !room.placed.Any(p => p.thing.name.Contains("table"))) room.Lay(CapThings.Lamp(), Way(2), false, false);
        return room;
    }

    static CapRoom Upstairs(CapHome home, CapHousehold who, WallForm w, float x, float plane, float upper, IReadOnlyList<(float angle, float y, float half)> windows, int seed, bool balcony, bool own)
    {
        CapRoom best = null;
        var s = home.stair.Value;
        for (int tried = 0; tried < 40; tried++)
        {
            var probe = new CapRoom(w, upper, Vector2.zero);
            var room = new CapRoom(w, upper, Polar(probe, s.Top, CapStair.Wide * 0.5f + 0.02f));
            Climb(new CapRoom(w, 0f, Vector2.zero), room, s);
            foreach (var (angle, y, half) in windows)
                if (y > upper) room.Window(angle, half);
            if (balcony)
            {
                room.Leave(P(CapGrowth.OnWall(w, Front, upper, -w.thick - 0.35f)), Vector2.right, 0.42f, 0.4f);
                room.Use("the balcony", P(CapGrowth.OnWall(w, Front, upper, -w.thick - 0.38f)));
            }
            float mid = s.Top + s.way * Mathf.Lerp(0.5f, 3.2f, CapGrowth.U(seed, tried, 8341)), off = s.way * Mathf.Lerp(0.8f, 1.6f, CapGrowth.U(seed, tried, 8342));
            bool crowded = who.grown == 1 && who.children > 2;
            if (who.grown > 1 || crowded) room.Lay(CapThings.Double(who.cover), mid);
            else room.Lay(CapThings.Single(who.cover), mid);
            int young = who.children - (crowded ? 1 : 0);
            if (young > 1 && room.Lay(CapThings.Shared(who.second), mid + off, true, false)) young -= 2;
            for (int k = 0; k < young; k++) room.LayOne(mid + off * (k + 2), true, true, CapThings.Child(k % 2 == 0 ? who.cover : who.second), CapThings.Child(k % 2 == 0 ? who.cover : who.second, true));
            if (own) room.Lay(CapThings.Own(who), mid - 1.5f * off, false);
            room.Lay(CapThings.Lamp(), mid - off, false);
            if (!room.Lay(CapThings.Pegs(who.People, who.second, who.cover), mid + 2f * off, true, false)) room.LayOne(mid + 2f * off, false, true, CapThings.Hooks(who.People, who.second, who.cover), CapThings.Hooks(1, who.second, who.cover));
            room.Lay(CapThings.Wash(), mid - 2f * off, true, false);
            if (best != null && room.left.Count >= best.left.Count) continue;
            best = room;
            if (best.left.Count == 0) break;
        }
        return best;
    }
}
