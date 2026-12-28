using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands and hangs between the ships of a city of hulks (#1794), as building kit recipes in the pack's own frame, made by the hulk landing's own makers: the rafts of every way and the steps between them, brows, planks over and gangways that reach from one riding hull to the next in the swell given, lashings and fenders between ships side by side, lamps, water butts, benches and cooks where ways meet, sails and lanterns over the main street and washing over the lanes, boats, and the boats lived in where the half hulls leave room.
public static class HulkWorks
{
    static float U(int k, int n, int salt) => RigShapes.U(k, n, salt);

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces(HulkPack pack, HulkSwell swell)
    {
        var p = pack.plan;
        var all = new List<(KitRecipe, Vector3, float)>();
        void Put(KitRecipe r, Vector3 at, float turn = 0f) => all.Add((r, at, turn));
        int n = 0;
        foreach (var w in p.ways.Where(w => w.Afloat)) HulkLandingWorks.Rafts(w, swell, Put, ref n);
        HulkLandingWorks.Joints(p, swell, Put);
        foreach (var w in p.ways.Where(w => w.kind == HulkWayKind.Door)) HulkLandingWorks.Brow(p, w, swell, Put);
        foreach (var (from, to, half) in p.spans) HulkLandingWorks.Span(p, from, to, half, swell, Put);
        HulkLandingWorks.Gangway(p, swell, Put);
        BoatBridge(p, swell, Put);
        Lashed(pack, swell, Put);
        Over(pack, swell, Put);
        foreach (var (at, turn, kind) in p.boats) Put(kind == HulkLeeSide.LivedIn ? HulkLandingTown.Moored(n++) : HulkLandingWorks.Boat(n++, kind), new Vector3(at.x, swell.At(at.y) - 0.1f, at.y), turn);
        HulkYard.Pieces(pack, swell, Put);
        Lamps(p, swell, Put);
        Butts(p, swell, Put);
        Things(pack, swell, Put);
        return all;
    }

    static float LevelAt(HulkWay w, Vector2 at)
    {
        HulkLanding.Nearest(w.line, at, out float along);
        return HulkLandingWorks.Level(w, along);
    }

    static void BoatBridge(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        if (p.Way(HulkPack.BoatBridge) is not { } w) return;
        Vector3 P(int i) => new(w.line[i].x, w.up[i] + swell.At(w.line[i].y) + 0.03f, w.line[i].y);
        for (int k = 0; k < 3; k++) put(HulkLandingWorks.Planked("the boat bridge", 31 + k, P(k), P(k + 1), w.half, k != 1, true, out var at), at, 0f);
        var side = new Vector2(-(w.line[3] - w.line[0]).normalized.y, (w.line[3] - w.line[0]).normalized.x);
        foreach (int i in new[] { 1, 2 })
        {
            var r = HulkLandingWorks.Recipe("the boat bridge's posts", 40 + i);
            var g = new Grown(r);
            foreach (float s in new[] { -1f, 1f })
            {
                var foot = new Vector3(side.x, 0f, side.y) * (s * (w.half + 0.16f));
                RigShapes.Spar(g, foot - Vector3.up * 2.6f, foot + Vector3.up * 1.5f, 0.24f, 0.18f, RigShapes.Red, 8);
                RigShapes.Lantern(r, g, foot + Vector3.up * 1.95f, 0f, 0.2f);
            }
            RigShapes.Beam(g, RigShapes.OldTar, new Vector3(side.x, 0f, side.y) * -(w.half + 0.2f) - Vector3.up * 0.2f, new Vector3(side.x, 0f, side.y) * (w.half + 0.2f) - Vector3.up * 0.2f, 0.2f, 0.2f);
            put(r, P(i), 0f);
        }
    }

    static Vector3 Rail(HulkStand s, HullForm h, float at, float hand, float up) => s.World(h.Skin(at, h.Rail(at) + up, hand));

    static float Beside(HulkStand s, HullForm h, float hand, Vector3 to)
    {
        float best = h.length * 0.5f, off = float.MaxValue;
        for (float at = 1.5f; at < h.length - 0.8f; at += 0.25f)
        {
            float far = (s.World(h.Skin(at, 3f, hand)) - to).sqrMagnitude;
            if (far < off) (best, off) = (at, far);
        }
        return best;
    }

    static void Lashed(HulkPack pack, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var p = pack.plan;
        int n = 0;
        foreach (var (first, second) in pack.beside)
        {
            SettlementBuilding a = p.Hull(first), b = p.Hull(second);
            HullForm ha = HulkLandingKit.FormOf(a), hb = HulkLandingKit.FormOf(b);
            HulkStand sa = HulkLanding.Stand(a, swell), sb = HulkLanding.Stand(b, swell);
            int east = b.at.x > a.at.x ? 1 : -1;
            float handA = HulkLanding.HandOf(a, ha, east), handB = HulkLanding.HandOf(b, hb, -east);
            foreach (float share in new[] { 0.28f, 0.5f, 0.72f })
            {
                n++;
                float at = share * ha.length;
                Vector3 l = Rail(sa, ha, at, handA, 0.12f);
                float over = Beside(sb, hb, handB, l);
                var q = Rail(sb, hb, over, handB, 0.12f);
                if ((q - l).magnitude > 3f) continue;
                var r = HulkLandingWorks.Recipe("a lashing", n);
                var g = new Grown(r) { shown = GrownShown.Whole };
                for (int t = 0; t < 3; t++) RigShapes.Line(g, new Vector3(0f, 0.02f * t, 0.09f * t), q - l + new Vector3(0f, 0.02f * (2 - t), 0.09f * (2 - t) - 0.1f), 0.03f, 0.075f, 2, t == 1 ? CityLooks.OldRope : RigShapes.Rope);
                foreach (var e in new[] { Vector3.zero, q - l }) RigShapes.Spar(g, e - Vector3.up * 0.5f, e + Vector3.up * 0.3f, 0.2f, 0.17f, RigShapes.OldTar, 6);
                put(r, l, 0f);
                if (share == 0.5f) continue;
                Vector3 f0 = sa.World(ha.Skin(at, 1.6f, handA)), f1 = sb.World(hb.Skin(over, 1.6f, handB)), way = f1 - f0;
                var f = HulkLandingWorks.Recipe("a fender", n);
                RigShapes.Fender(new Grown(f) { shown = GrownShown.Whole }, Vector3.zero, way.normalized, 0.36f, Mathf.Clamp(way.magnitude * 0.42f, 0.12f, 0.26f), n % 3, new Vector3(0f, 2.3f, 0f));
                put(f, (f0 + f1) * 0.5f, 0f);
            }
        }
    }

    static readonly string[] Sails = { RigShapes.Sail, RigShapes.TanSail, RigShapes.OldSail }, Worn = { CityLooks.Linen, RigShapes.TanSail, CityLooks.Cloth, CityLooks.Woad, RigShapes.OldSail };

    static void Over(HulkPack pack, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var p = pack.plan;
        int n = 0;
        foreach (var w in p.ways.Where(w => w.kind is HulkWayKind.Street or HulkWayKind.Squeeze))
        {
            if (Facing(p, w) is not { } sides) continue;
            HullForm hw = HulkLandingKit.FormOf(sides.west), he = HulkLandingKit.FormOf(sides.east);
            HulkStand sw = HulkLanding.Stand(sides.west, swell), se = HulkLanding.Stand(sides.east, swell);
            float handW = HulkLanding.HandOf(sides.west, hw, 1), handE = HulkLanding.HandOf(sides.east, he, -1), least = Mathf.Min(hw.length, he.length);
            (Vector3 a, Vector3 b) Meet(float share, float up)
            {
                var a = Rail(sw, hw, share * least, handW, up);
                return (a, Rail(se, he, Beside(se, he, handE, a), handE, up));
            }
            bool street = w.kind == HulkWayKind.Street;
            foreach (float share in street ? new[] { 0.3f, 0.78f } : new[] { 0.55f }) Lanterns(Meet(share, street ? 0.5f : 0.2f), street, n++, put);
            if (street || U(n, 5, 611) < 0.5f) Shade(Meet(street ? 0.46f : 0.34f, 0.2f), Meet(street ? 0.66f : 0.48f, 0.35f), street, n++, put);
            foreach (float share in street ? new[] { 0.38f } : new[] { 0.26f, 0.7f, 0.84f }) Washing(Meet(share, 0.3f), street ? 5 : 3, n++, put);
        }
    }

    static (SettlementBuilding west, SettlementBuilding east)? Facing(HulkLandingPlan p, HulkWay w)
    {
        Vector2 way = (w.line[^1] - w.line[^2]).normalized, side = new(way.y, -way.x), mid = Vector2.Lerp(w.line[^2], w.line[^1], 0.5f);
        int By(float s) => p.buildings.FindIndex(b => b.kit == HulkLandingKit.Broadside && HulkLanding.OffPlot(b, mid + side * (s * (w.half + 1f))) < 0.4f);
        int west = By(-1f), east = By(1f);
        return west < 0 || east < 0 ? null : (p.buildings[west], p.buildings[east]);
    }

    static void Lanterns((Vector3 a, Vector3 b) line, bool street, int n, Action<KitRecipe, Vector3, float> put)
    {
        var to = line.b - line.a;
        var r = HulkLandingWorks.Recipe("a line of lanterns", n);
        var g = new Grown(r);
        float sag = street ? 0.45f : 0.2f;
        int lamps = street ? 3 : 1;
        RigShapes.Line(g, Vector3.zero, to, sag, 0.035f, 8);
        for (int k = 0; k < lamps; k++)
        {
            float t = (k + 0.7f) / (lamps + 0.4f);
            RigShapes.Lantern(r, g, to * t - Vector3.up * (4f * sag * t * (1f - t)), 0.08f, 0.17f);
        }
        put(r, line.a, 0f);
    }

    static void Shade((Vector3 a, Vector3 b) near, (Vector3 a, Vector3 b) far, bool street, int n, Action<KitRecipe, Vector3, float> put)
    {
        Vector3 a = near.a, b = near.b, c = far.b, d = far.a;
        var r = HulkLandingWorks.Recipe("a sail over the street", n);
        var g = new Grown(r);
        Vector3 In(Vector3 from, Vector3 to) => Vector3.Lerp(from, to, 0.06f) - a;
        RigShapes.Awning(g, In(a, c), In(b, d), In(c, a), In(d, b), street ? 0.6f : 0.3f, 40 + n, Sails[n % 3], 7, 0.16f);
        foreach (var (from, to) in new[] { (a, c), (b, d), (c, a), (d, b) }) RigShapes.Line(g, from - a, In(from, to), 0f, 0.045f, 1);
        r.canopies.Add(new KitCanopy((a + b + c + d) * 0.25f - a, Mathf.Min(Vector3.Distance(a, b), Vector3.Distance(a, d)) * 0.5f));
        put(r, a, 0f);
    }

    static void Washing((Vector3 a, Vector3 b) line, int cloths, int n, Action<KitRecipe, Vector3, float> put)
    {
        var to = line.b - line.a;
        var r = HulkLandingWorks.Recipe("washing", n);
        var g = new Grown(r);
        float sag = 0.05f * to.magnitude;
        RigShapes.Line(g, Vector3.zero, to, sag, 0.03f, 8);
        Vector3 On(float t) => to * t - Vector3.up * (4f * sag * t * (1f - t) + 0.02f);
        for (int k = 0; k < cloths; k++)
        {
            float t0 = 0.08f + 0.86f * k / cloths, t1 = t0 + 0.68f / cloths * (0.7f + 0.3f * U(n, k, 612));
            RigShapes.Cloth(g, On(t0), On(t1), 0.6f + 0.6f * U(n, k, 613), k + n, Worn[(int)(4.99f * U(n, k, 614))]);
        }
        put(r, line.a, 0f);
    }

    static void Lamps(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        foreach (var w in p.ways.Where(w => w.Afloat && w.kind is not (HulkWayKind.Squeeze or HulkWayKind.Street)))
        {
            float length = HulkLanding.LengthOf(w.line), every = w.kind switch { HulkWayKind.Quay => 11f, HulkWayKind.Ring => 10f, HulkWayKind.Low => 14f, _ => 13f };
            for (float s = 2.4f; s < length; s += every, n++) Lamp(p, swell, put, w, s, length - 0.4f, n);
        }
    }

    static void Lamp(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put, HulkWay w, float from, float end, int n)
    {
        bool red = w.name == HulkLanding.FingerName || w.name == HulkPack.Forefoot, stands = false;
        void Counted(KitRecipe r, Vector3 at, float turn)
        {
            stands = true;
            put(r, at, turn);
        }
        for (int k = 0; k < 8 && !stands; k++) HulkLandingWorks.LampPost(p, swell, Counted, w, Mathf.Min(end, from + 1.3f * (k / 2)), (n + k) % 2 == 0 ? 1f : -1f, n, red);
    }

    static void Butts(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        foreach (var q in p.places.Where(q => q.use == HulkUse.Water).ToList())
        {
            var w = p.DeckUnder(q.at);
            HulkLanding.Nearest(w.line, q.at, out float along);
            bool stands = false;
            for (float shift = 0f; shift < 14f && !stands; shift += 1f)
                foreach (float side in new[] { 1f, -1f })
                {
                    var on = HulkLanding.Along(w.line, Mathf.Min(HulkLanding.LengthOf(w.line) - 1f, along + shift), out var way);
                    var out_ = new Vector2(way.y, -way.x) * side;
                    var at = on + out_ * (w.half + 0.1f);
                    if (p.OffHulls(at + out_ * 1.6f) < 1.5f || p.ways.Any(o => o != w && SettlementSums.Nearest(o.line, at + out_ * 1.4f, out _) < o.half + 1.9f)) continue;
                    float up = LevelAt(w, on);
                    put(HulkLandingTown.Butt(n++, true, up), new Vector3(at.x + out_.x * 1.5f, up + swell.At(at.y), at.y + out_.y * 1.5f), Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg);
                    stands = true;
                    break;
                }
        }
        foreach (var w in p.ways.Where(w => w.name.StartsWith(HulkPack.Quay)))
        {
            float length = HulkLanding.LengthOf(w.line);
            for (float s = 7f; s < length - 4f; s += 8.6f, n++)
            {
                var on = HulkLanding.Along(w.line, s, out var way);
                var out_ = new Vector2(way.y, -way.x) * (new Vector2(way.y, -way.x).y > 0f ? 1f : -1f);
                var at = on + out_ * (w.half - 1.35f);
                if (p.ways.Any(o => o != w && SettlementSums.Nearest(o.line, at, out _) < o.half + 2.1f)) continue;
                var r = (n % 5) switch { 0 => HulkLandingTown.CookStall(n), 1 or 3 => HulkLandingTown.InnTable(n), 2 => HulkLandingTown.FireBasket(n), _ => HulkLandingTown.Bench(n) };
                put(r, new Vector3(at.x, LevelAt(w, on) + swell.At(at.y), at.y), Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg);
            }
        }
    }

    static void Things(HulkPack pack, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var p = pack.plan;
        int n = 0;
        foreach (var w in p.ways.Where(w => w.Afloat && w.half - w.clear > 0.4f && !w.name.StartsWith(HulkPack.Quay) && pack.yards.All(y => y.way != w)))
        {
            float length = HulkLanding.LengthOf(w.line), room = (w.half - w.clear) * 0.5f;
            for (float s = 1.4f; s < length - 1f; s += 1.7f)
                foreach (float side in new[] { -1f, 1f })
                {
                    n++;
                    if (KitNoise.Noise(s / 5.2f + 13f * side, w.name.Length * 3.1f, 621) < 0.1f && U(n, 1, 622) > 0.07f) continue;
                    var on = HulkLanding.Along(w.line, s, out var way);
                    var out_ = new Vector2(way.y, -way.x) * side;
                    var at = on + out_ * (w.half - Mathf.Min(0.42f, room));
                    if (p.OffClear(at) < Mathf.Min(0.36f, room * 0.9f) || p.buildings.Any(b => b.kit != HulkLandingKit.Flagship && Vector2.Distance(HulkLanding.DoorOf(b), at) < 1.7f)) continue;
                    if (p.ways.Any(o => o.Afloat && o != w && SettlementSums.Nearest(o.line, at, out _) < o.half + 0.65f)) continue;
                    string kind = w.kind switch { HulkWayKind.Quay => "quay", HulkWayKind.Low => "low", HulkWayKind.Fire => "fire", HulkWayKind.Ring => "ring", _ => "street" };
                    put(HulkLandingWorks.Thing(kind, n, room), new Vector3(at.x, HulkLandingWorks.Level(w, s) + swell.At(at.y), at.y), Mathf.Atan2(-out_.x, -out_.y) * Mathf.Rad2Deg);
                }
        }
    }
}
