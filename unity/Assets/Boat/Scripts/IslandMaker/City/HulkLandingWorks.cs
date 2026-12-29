using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What lies between the hulk landing's hulls, as building kit recipes: the streets as short rafts of plank on casks and baulks, worn pale where feet go, each riding the water at its own small tilt; the brow from each street to each door; the High Planks from deck to deck and the gangway up the flagship; the fenders of old rope and the lashings that take the strain between neighbours; the sails and lines of lanterns and washing over the ways; the boats at the finger and the quay; the lamp posts; the wreck being broken at the west edge; and what the people make, dry, mend and leave lying, by plain rules: on a street's margin, outside its clear walk and off every brow.
public static class HulkLandingWorks
{
    const string Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Weed = RigShapes.Weed, Rope = RigShapes.Rope, Iron = RigShapes.Iron, Red = RigShapes.Red, Lamp = RigShapes.Lamp;
    public const string WornPale = CityLooks.TroddenPlank;
    public const float Section = 5.4f;
    public static readonly string[] Lying = { "a street thing", "a street lamp" };

    static float U(int k, int n, int salt) => RigShapes.U(k, n, salt);

    public static KitRecipe Recipe(string what, int seed) => new(HulkLandingKit.Id, what, BuildingRole.Street, true, 1f, 1f, seed);

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces(HulkLandingPlan p, HulkSwell swell)
    {
        var all = new List<(KitRecipe, Vector3, float)>();
        void Put(KitRecipe r, Vector3 at, float turn = 0f) => all.Add((r, at, turn));
        int n = 0;
        foreach (var w in p.ways.Where(w => w.Afloat)) Rafts(w, swell, Put, ref n);
        Joints(p, swell, Put);
        foreach (var w in p.ways.Where(w => w.kind == HulkWayKind.Door)) Brow(p, w, swell, Put);
        foreach (var (from, to, half) in p.spans) Span(p, from, to, half, swell, Put);
        Gangway(p, swell, Put);
        Strain(p, swell, Put);
        Overhead(p, swell, Put);
        foreach (var (at, turn, kind) in p.boats) Put(Boat(n++, kind), new Vector3(at.x, swell.At(at.y) - 0.1f, at.y), turn);
        Lamps(p, swell, Put);
        Things(p, swell, Put);
        Wreck(swell, Put);
        Moorings(p, swell, Put);
        HulkLandingTown.Pieces(p, swell, Put);
        return all;
    }

    public static float Level(HulkWay w, float along)
    {
        float run = 0f;
        for (int i = 1; i < w.line.Length; i++)
        {
            float l = Vector2.Distance(w.line[i - 1], w.line[i]);
            if (along <= run + l || i == w.line.Length - 1) return Mathf.Lerp(w.up[i - 1], w.up[i], (along - run) / Mathf.Max(1e-4f, l));
            run += l;
        }
        return w.up[0];
    }

    public static void Rafts(HulkWay w, HulkSwell swell, Action<KitRecipe, Vector3, float> put, ref int n)
    {
        for (int i = 1; i < w.line.Length; i++)
        {
            Vector2 a = w.line[i - 1], b = w.line[i];
            float length = Vector2.Distance(a, b);
            var way = (b - a) / length;
            if (i > 1) (a, length) = (a - way * w.half * 0.55f, length + w.half * 0.55f);
            if (i < w.line.Length - 1) length += w.half * 0.55f;
            int parts = Mathf.Max(1, Mathf.RoundToInt(length / Section));
            for (int k = 0; k < parts; k++, n++)
            {
                float each = length / parts;
                var mid = a + way * (each * (k + 0.5f));
                float slope = Mathf.Atan((swell.At(mid.y + 1.5f) - swell.At(mid.y - 1.5f)) / 3f) * Mathf.Rad2Deg;
                var tilt = Quaternion.AngleAxis(-slope, Vector3.right) * Quaternion.Euler(1.1f * (U(n, 1, 9801) - 0.5f), 0f, 1.6f * (U(n, 2, 9801) - 0.5f));
                put(Raft(w, each, n, tilt * Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up)), new Vector3(mid.x, Level(w, HulkLanding.LengthOf(w.line.Take(i).ToArray()) + each * (k + 0.5f)) + swell.At(mid.y) + 0.05f * (U(n, 3, 9801) - 0.5f) + (i % 2) * 0.012f, mid.y), 0f);
            }
        }
    }

    const float Meets = 0.04f, Reaches = 1.3f, Rise = 0.2f, Tread = 0.34f;

    const float Inside = 0.45f;

    static (Vector2 from, Vector2 to) Nearest(HulkWay w, HulkWay o, Vector2 end, float inset)
    {
        Vector2 a = end, b = o.Within(end, inset);
        for (int k = 0; k < 12; k++) (a, b) = (w.Within(b, inset), o.Within(a, inset));
        return (a, b);
    }

    static float Gap(HulkWay w, HulkWay o, Vector2 end)
    {
        var (a, b) = Nearest(w, o, end, 0f);
        return Vector2.Distance(a, b);
    }

    static float At(HulkWay w, Vector2 p)
    {
        HulkLanding.Nearest(w.line, p, out float along);
        return Level(w, along);
    }

    public static void Joints(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var rafts = p.ways.Where(w => w.Afloat).ToList();
        int n = 0;
        foreach (var w in rafts)
            foreach (bool last in new[] { false, true })
            {
                Vector2 end = last ? w.line[^1] : w.line[0], out_ = (end - (last ? w.line[^2] : w.line[1])).normalized;
                var near = rafts.Where(o => o != w && Gap(w, o, end) < Reaches && o.Off(end) < w.half + Reaches).ToList();
                foreach (var o in near.Where(o => o.Off(end) <= Meets)) Stepped(w, o, end, out_, swell, put, n++);
                if (near.Any(o => Gap(w, o, end) <= Meets)) continue;
                foreach (var o in near.OrderBy(o => Gap(w, o, end)).Take(1)) Bridged(w, o, end, swell, put, n++);
            }
    }

    static Vector3 OnDeck(Vector2 at, float y, HulkSwell swell) => new(at.x, y + swell.At(at.y) + 0.02f, at.y);

    static void Bridged(HulkWay w, HulkWay o, Vector2 end, HulkSwell swell, Action<KitRecipe, Vector3, float> put, int number)
    {
        var (a, b) = Nearest(w, o, end, Inside);
        put(Planked("a plank between the rafts", number, OnDeck(a, At(w, a), swell), OnDeck(b, At(o, b), swell), Mathf.Min(w.clear, 0.6f), Mathf.Abs(At(w, a) - At(o, b)) > Rise, false, out var at), at, 0f);
    }

    static void Stepped(HulkWay w, HulkWay o, Vector2 end, Vector2 out_, HulkSwell swell, Action<KitRecipe, Vector3, float> put, int number)
    {
        float up = At(w, end), to = At(o, end), half = Mathf.Min(w.clear, 1.2f);
        int steps = Mathf.CeilToInt(Mathf.Abs(up - to) / Rise) - 1;
        if (steps < 1) return;
        bool down = up > to;
        var edge = end;
        if (!down) while (o.Off(edge) < 0.01f && Vector2.Distance(edge, end) < 2f * o.half) edge -= out_ * 0.05f;
        var way = down ? out_ : -out_;
        var r = Recipe("steps between the rafts", number);
        r.Begin(KitPart.Stair, Plank);
        var turn = Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up);
        float low = Mathf.Min(up, to), top = Mathf.Max(up, to);
        for (int k = 0; k < steps; k++)
        {
            float y = Mathf.Lerp(top, low, (k + 1f) / (steps + 1f)) - low, long_ = Tread * (k + 1);
            r.Add(SolidShape.Box, k % 2 == 0 ? OldTar : Brown, turn * new Vector3(0f, y * 0.5f - 0.03f, long_ * 0.5f), new Vector3(half * 2f, y, long_), turn);
            r.Add(SolidShape.Box, WornPale, turn * new Vector3(0f, y - 0.01f, long_ - Tread * 0.5f), new Vector3(half * 2f - 0.1f, 0.05f, Tread - 0.03f), turn);
        }
        put(r, OnDeck(edge, low, swell), 0f);
    }

    static KitRecipe Raft(HulkWay w, float length, int n, Quaternion turn)
    {
        var r = Recipe($"a raft of {w.name}", n);
        var g = new Grown(r) { turn = turn };
        float half = w.half, up = w.up[0];
        bool low = w.kind is HulkWayKind.Low or HulkWayKind.Fire;
        void Slab(string look, Vector3 at, Vector3 size, float yaw = 0f) => RigShapes.Slab(g, look, at, size, Quaternion.Euler(0f, yaw, 0f));
        g.shown = GrownShown.Whole;
        Boarded(g, half, length, n, low);
        Slab(low ? OldPlank : WornPale, new Vector3(0f, 0.005f, length * 0.5f + 0.02f), new Vector3(w.clear * 1.7f, 0.05f, 0.34f), 1.2f * (U(n, 7, 9819) - 0.5f));
        foreach (float x in new[] { -half + 0.16f, half - 0.16f })
        {
            Slab(OldTar, new Vector3(x, -0.18f, 0f), new Vector3(0.2f, 0.22f, length - 0.1f));
            int casks = low ? 0 : Mathf.Max(1, Mathf.RoundToInt(length / 1.5f));
            for (int k = 0; k < casks; k++)
            {
                float z = -length * 0.5f + length * (k + 0.5f) / casks, thick = Mathf.Min(1f, up);
                RigShapes.Spar(g, new Vector3(x * 0.86f, -up - 0.42f + 0.5f * thick, z - 0.57f), new Vector3(x * 0.86f, -up - 0.42f + 0.5f * thick, z + 0.57f), 0.94f * thick, 0.94f * thick, k % 2 == 0 ? Brown : OldTar, 7);
            }
            if (low) RigShapes.Spar(g, new Vector3(x, -up + 0.08f, -length * 0.5f), new Vector3(x, -up + 0.08f, length * 0.5f), 0.42f, 0.38f, Float(n), 8);
        }
        for (float z = -length * 0.5f + 0.5f; z < length * 0.5f; z += 1.8f) Slab(OldTar, new Vector3(0f, -0.2f, z), new Vector3(half * 2f - 0.2f, 0.16f, 0.16f));
        foreach (float x in new[] { -half * 0.7f, half * 0.7f }) RigShapes.Line(g, new Vector3(x, -0.06f, length * 0.5f - 0.25f), new Vector3(x, -0.06f, length * 0.5f + 0.25f), 0.03f, 0.07f, 2);
        g.shown = GrownShown.Plain;
        Boarded(g, half, length, n, false, 1, 0.22f);
        g.shown = GrownShown.Always;
        return r;
    }

    static void Boarded(Grown g, float half, float length, int n, bool gaps, int strips = 0, float thick = 0.075f)
    {
        int boards = Mathf.Max(2, Mathf.RoundToInt((length - 0.08f) / StreetPaint.Board));
        bool whole = strips == 0;
        if (whole) strips = boards;
        float z0 = -length * 0.5f + 0.04f, each = (length - 0.08f) / strips, first = Mathf.Floor(32f * U(n, 0, 9811));
        var p = new Vector3[2, strips + 1];
        var up = new Vector3[2, strips + 1];
        var uv = new Vector2[2, strips + 1];
        for (int j = 0; j <= strips; j++)
            foreach (int i in new[] { 0, 1 })
            {
                float ragged = whole ? 0.1f * U(n, j / 2, 9811 + i) - 0.04f : 0f, x = (half + ragged) * (2f * i - 1f);
                p[i, j] = g.at + g.turn * new Vector3(x, 0f, z0 + each * j);
                up[i, j] = g.turn * Vector3.up;
                uv[i, j] = new Vector2(Mathf.Clamp(0.5f + 0.5f * x / half, 0.004f, 0.996f), (first + boards * j / (float)strips) / StreetPaint.Across);
            }
        bool Rotten(int j) => U(n, j, 9815) < 0.045f;
        bool Gone(int j) => gaps && j > 0 && j < boards - 1 && Rotten(j) && !Rotten(j - 1);
        g.Of(CityLooks.StreetSkin).Painted(p, up, uv, (_, j) => Gone(j));
        var edge = g.Of(OldPlank);
        var down = g.turn * Vector3.down * thick;
        for (int j = 0; j < strips; j++)
        {
            if (Gone(j)) continue;
            foreach (int i in new[] { 0, 1 }) RigShapes.Flat(edge, p[i, j], p[i, j + 1], p[i, j + 1] + down, p[i, j] + down, g.turn * new Vector3(2f * i - 1f, 0f, 0f));
            if (j == 0 || Gone(j - 1)) RigShapes.Flat(edge, p[0, j], p[1, j], p[1, j] + down, p[0, j] + down, g.turn * Vector3.back);
            if (j == strips - 1 || Gone(j + 1)) RigShapes.Flat(edge, p[0, j + 1], p[1, j + 1], p[1, j + 1] + down, p[0, j + 1] + down, g.turn * Vector3.forward);
        }
    }

    static void Lengthwise(Grown g, Quaternion turn, float half, float length, float thick, int number)
    {
        RigShapes.Slab(g, OldPlank, turn * new Vector3(0f, -thick * 0.5f - 0.004f, length * 0.5f - 0.15f), new Vector3(half * 2f, thick, length), turn);
        var p = new Vector3[2, 2];
        var up = new Vector3[2, 2];
        var uv = new Vector2[2, 2];
        foreach (int i in new[] { 0, 1 })
            foreach (int j in new[] { 0, 1 })
            {
                p[i, j] = turn * new Vector3((2f * i - 1f) * half, 0f, length * j - 0.15f);
                up[i, j] = turn * Vector3.up;
                uv[i, j] = new Vector2(length * j / HullPaint.DeckLong + 0.37f * number, (Mathf.Round(16f * U(number, 0, 9821)) + i * Mathf.Round(half * 2f / 0.3f)) / HullPaint.DeckRows);
            }
        g.Of(CityLooks.DeckSkin).Painted(p, up, uv);
    }

    static string Float(int n) => n % 2 == 0 ? Weed : OldTar;

    public static KitRecipe Planked(string what, int number, Vector3 a, Vector3 b, float half, bool cleats, bool rails, out Vector3 at)
    {
        at = a;
        var r = Recipe(what, number);
        var g = new Grown(r);
        var to = b - a;
        var turn = Quaternion.LookRotation(to.normalized, Vector3.up);
        float length = to.magnitude;
        g.shown = GrownShown.Whole;
        Lengthwise(g, turn, half, length + 0.3f, 0.06f, number);
        if (cleats)
            for (float z = 0.3f; z < length; z += 0.42f) RigShapes.Slab(g, OldPlank, turn * new Vector3(0f, 0.015f, z), new Vector3(half * 1.7f, 0.035f, 0.06f), turn);
        g.shown = GrownShown.Plain;
        Lengthwise(g, turn, half, length, 0.08f, number);
        g.shown = GrownShown.Always;
        if (length > 3f) foreach (float x in new[] { -half * 0.7f, half * 0.7f }) RigShapes.Slab(g, OldTar, turn * new Vector3(x, -0.13f, length * 0.5f), new Vector3(0.12f, 0.16f, length), turn);
        if (!rails) return r;
        int posts = Mathf.Max(1, Mathf.RoundToInt(length / 2.6f));
        foreach (float x in new[] { -half, half })
        {
            g.Rail(turn * new Vector3(x, 0f, 0f), turn * new Vector3(x, 0f, length));
            for (int k = 0; k <= posts; k++) RigShapes.Spar(g, turn * new Vector3(x, 0f, length * k / posts), turn * new Vector3(x, 0f, length * k / posts) + Vector3.up * 1.02f, 0.07f, 0.055f, OldPlank, 5);
            for (int k = 0; k < posts; k++)
                foreach (float up in new[] { 0.55f, 0.98f }) RigShapes.Line(g, turn * new Vector3(x, 0f, length * k / posts) + Vector3.up * up, turn * new Vector3(x, 0f, length * (k + 1) / posts) + Vector3.up * up, 0.09f, 0.04f, 4);
        }
        return r;
    }

    const float EasyBrow = 0.42f;

    public static (Vector3 door, Vector3 street) BrowEnds(HulkLandingPlan p, HulkWay w, HulkSwell swell)
    {
        var b = p.buildings.Find(o => w.name == $"{o.household.name}'s brow");
        var d = HulkLandingKit.DoorAt(b);
        var door = HulkLanding.Stand(b, swell).World(new Vector3(d.x, 0f, w.line.Length > 2 ? HulkLanding.OpenEnd : d.y - 0.1f));
        Vector2 at = new(door.x, door.z), to = w.line[^1], way = (to - at).normalized;
        float length = Vector2.Distance(at, to), reach = length;
        for (float s = 0f; s < length; s += 0.05f)
            if (Decked(p, at + way * s))
            {
                reach = Mathf.Min(length, s + 0.35f);
                break;
            }
        Vector3 Lands(float run)
        {
            var end = at + way * run;
            var deck = p.DeckUnder(end);
            HulkLanding.Nearest(deck.line, end, out float along);
            return new Vector3(end.x, Level(deck, along) + swell.At(end.y) + 0.02f, end.y);
        }
        var street = Lands(reach);
        while (reach < length && Mathf.Abs(door.y - street.y) > EasyBrow * reach) street = Lands(reach = Mathf.Min(length, reach + 0.1f));
        return (door, street);
    }

    static bool Decked(HulkLandingPlan p, Vector2 at)
    {
        foreach (var o in p.ways)
            if (o.Afloat && o.Under(at)) return true;
        return false;
    }

    public static void Brow(HulkLandingPlan p, HulkWay w, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var (door, street) = BrowEnds(p, w, swell);
        put(Planked("a brow", (int)(door.x * 7f + door.z), door, street, 0.55f, Mathf.Abs(door.y - street.y) > 0.22f, false, out var at), at, 0f);
    }

    public static void Span(HulkLandingPlan p, HulkGate from, HulkGate to, float half, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        Vector3 a = HulkLanding.Gate(p, from, swell) + Vector3.up * 0.06f, b = HulkLanding.Gate(p, to, swell) + Vector3.up * 0.06f;
        bool long_ = Vector3.Distance(a, b) > 3f;
        put(Planked("a deck plank", (int)(a.x * 5f + b.z), a, b, half, Mathf.Abs(a.y - b.y) > 0.4f, long_, out var at), at, 0f);
    }

    public static void Gangway(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var flag = p.Hull(HulkLanding.Flag);
        var stand = HulkLanding.Stand(flag, swell);
        var h = HulkLandingKit.FormOf(flag);
        int n = 11;
        foreach (var (name, s, east) in HulkLanding.Gangways)
        {
            var w = p.Way(name);
            Vector3 P(int i) => new(w.line[i].x, w.up[i] + swell.At(w.line[i].y), w.line[i].y);
            var gate = stand.World(h.Skin(s, 5.6f, HulkLanding.HandOf(flag, h, east), -0.2f));
            Vector3 foot = P(1), head = new(foot.x, gate.y - 0.02f, gate.z);
            put(Planked(name, n++, P(0), foot, 1f, false, false, out var a0), a0, 0f);
            put(Planked(name, n++, foot, head, w.half, true, true, out var a1), a1, 0f);
            var r = Recipe(name, n++);
            var g = new Grown(r);
            float inner = gate.x - head.x - 0.1f * east, outer = 1.15f * east;
            RigShapes.Slab(g, OldPlank, new Vector3((inner + outer) * 0.5f, -0.08f, 0.4f), new Vector3(Mathf.Abs(outer - inner), 0.14f, 2.4f), Quaternion.identity);
            foreach (float z in new[] { -0.6f, 1.4f })
            {
                RigShapes.Spar(g, new Vector3(east, -0.1f, z), new Vector3(east, 2.1f, z), 0.13f, 0.1f, Red, 7);
                RigShapes.Beam(g, OldTar, new Vector3(east, -0.1f, z), new Vector3(-1.9f * east, -2f, z), 0.16f, 0.16f);
            }
            RigShapes.Line(g, new Vector3(east, 1.05f, -0.6f), new Vector3(east, 1.05f, 1.4f), 0.08f, 0.05f);
            put(r, head, 0f);
            var f = Recipe(name, n++);
            var q = new Grown(f);
            foreach (float x in new[] { -1.25f, 1.25f })
            {
                RigShapes.Spar(q, new Vector3(x, -1.2f, 0f), new Vector3(x, 2.7f, 0f), 0.2f, 0.15f, Red, 8);
                RigShapes.Lantern(f, q, new Vector3(x, 3.4f, 0f), 0f, 0.27f);
            }
            put(f, foot - Vector3.forward * 0.3f, 0f);
        }
    }

    static void Strain(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var hulls = p.buildings.Where(b => b.kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern).ToList();
        for (int i = 0; i < hulls.Count; i++)
            for (int k = i + 1; k < hulls.Count; k++)
            {
                var (a, b) = hulls[i].at.x < hulls[k].at.x ? (hulls[i], hulls[k]) : (hulls[k], hulls[i]);
                HullForm ha = HulkLandingKit.FormOf(a), hb = HulkLandingKit.FormOf(b);
                float gap = b.at.x - a.at.x - (ha.beam + hb.beam) * 0.5f, z0 = Mathf.Max(a.at.y, b.at.y) - 11f, z1 = Mathf.Min(a.at.y, b.at.y) + 11f;
                if (gap is < 0f or > 1f || z1 - z0 < 10f) continue;
                HulkStand sa = HulkLanding.Stand(a, swell), sb = HulkLanding.Stand(b, swell);
                Vector3 On(SettlementBuilding o, HullForm h, HulkStand s, float z, float up, int east, float proud)
                {
                    float from = o.at.y - h.length * 0.5f + (o.kit == HulkLandingKit.HighStern ? -0.45f : 0f), at = Mathf.Clamp(z - from, 1f, h.length - 0.5f);
                    bool castle = o.kit == HulkLandingKit.HighStern && at > h.length * 0.62f;
                    return s.World(h.Skin(at, up > 90f ? h.Rail(at) + 0.12f : up, HulkLanding.HandOf(o, h, east), up > 90f && castle ? 0.16f : proud));
                }
                int n = i * 40 + k;
                for (int c = 0; c < 4; c++)
                {
                    float z = Mathf.Lerp(z0 + 1.5f, z1 - 1.5f, c / 3f) + 1.2f * (U(n, c, 9831) - 0.5f);
                    Vector3 l = On(a, ha, sa, z, 99f, 1, -0.1f), q = On(b, hb, sb, z, 99f, -1, -0.1f);
                    var r = Recipe("a lashing", n + c);
                    var g = new Grown(r) { shown = GrownShown.Whole };
                    for (int t = 0; t < 4; t++) RigShapes.Line(g, new Vector3(0f, 0.02f * t, 0.09f * t), q - l + new Vector3(0f, 0.02f * (3 - t), 0.09f * (3 - t) - 0.1f), 0.03f, 0.075f, 2, t == 1 ? CityLooks.OldRope : Rope);
                    var mid = (q - l) * 0.5f + new Vector3(0f, 0.03f, 0.1f);
                    RigShapes.Wrap(g, mid, q - l, 0.12f, 0.045f, 4);
                    foreach (var e in new[] { Vector3.zero, q - l }) RigShapes.Spar(g, e - Vector3.up * 0.5f, e + Vector3.up * 0.32f, 0.2f, 0.17f, OldTar, 7);
                    put(r, l, 0f);
                    Vector3 f0 = On(a, ha, sa, z + 1.3f, 2.4f, 1, 0f), f1 = On(b, hb, sb, z + 1.3f, 2.4f, -1, 0f);
                    var f = Recipe("a fender", n + c);
                    var w = new Grown(f) { shown = GrownShown.Whole };
                    RigShapes.Fender(w, Vector3.zero, Vector3.right, 0.36f, Mathf.Clamp((f1 - f0).magnitude * 0.42f, 0.12f, 0.26f), c, new Vector3(-0.2f, 2.3f, 0f));
                    put(f, (f0 + f1) * 0.5f, 0f);
                }
            }
        foreach (var b in p.buildings.Where(b => b.kit is HulkLandingKit.Broadside))
        {
            var h = HulkLandingKit.FormOf(b);
            var s = HulkLanding.Stand(b, swell);
            var d = HulkLandingKit.DoorAt(b);
            var r = Recipe("a fender", b.seed);
            var g = new Grown(r) { shown = GrownShown.Whole };
            var zero = s.World(h.Skin(b.wide * 0.5f, 1f, -1f));
            foreach (float at in new[] { b.wide * 0.2f, b.wide * 0.36f, b.wide * 0.66f, b.wide * 0.82f })
            {
                if (Mathf.Abs(b.wide - at - d.x) < 1f) continue;
                Vector3 c = s.World(h.Skin(at, 1.05f, -1f, 0.16f)) - zero, o = s.Way(h.Out(at, 1.05f, -1f));
                RigShapes.Fender(g, c, o, 0.33f, 0.13f, (int)at, s.World(h.Skin(at, h.Rail(at) - 0.9f, -1f, 0.1f)) - zero);
            }
            put(r, zero, 0f);
        }
    }

    static Vector3 Rail(HulkLandingPlan p, HulkSwell swell, string hull, float s, int east, float up = 0.1f)
    {
        var b = p.Hull(hull);
        var h = HulkLandingKit.FormOf(b);
        return HulkLanding.Stand(b, swell).World(h.Skin(s, h.Rail(s) + up, HulkLanding.HandOf(b, h, east)));
    }

    static void Overhead(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        void Sail(string west, float w0, float w1, string east, float e0, float e1, float sag, string look, float up = 0.15f)
        {
            Vector3 a = Rail(p, swell, west, w0, 1, up), b = Rail(p, swell, east, e0, -1, up + 0.3f), c = Rail(p, swell, east, e1, -1, up), d = Rail(p, swell, west, w1, 1, up + 0.2f);
            var r = Recipe("a sail over the street", n++);
            var g = new Grown(r);
            Vector3 In(Vector3 from, Vector3 to) => Vector3.Lerp(from, to, 0.06f) - a;
            RigShapes.Awning(g, In(a, c), In(b, d), In(c, a), In(d, b), sag, 40 + n, look, 7, 0.16f);
            foreach (var (from, to) in new[] { (a, c), (b, d), (c, a), (d, b) }) RigShapes.Line(g, from - a, In(from, to), 0f, 0.045f, 1);
            r.canopies.Add(new KitCanopy((a + b + c + d) * 0.25f - a, Mathf.Min(Vector3.Distance(a, b), Vector3.Distance(a, d)) * 0.5f));
            put(r, a, 0f);
        }
        void Lights(string west, float ws, string east, float es, float sag, int lamps, float up = 0.5f)
        {
            Vector3 a = Rail(p, swell, west, ws, 1, up), b = Rail(p, swell, east, es, -1, up);
            var r = Recipe("a line of lanterns", n++);
            var g = new Grown(r);
            RigShapes.Line(g, Vector3.zero, b - a, sag, 0.035f, 8);
            for (int k = 0; k < lamps; k++)
            {
                float t = (k + 0.7f) / (lamps + 0.4f);
                RigShapes.Lantern(r, g, (b - a) * t - Vector3.up * (4f * sag * t * (1f - t)), 0.08f, 0.17f);
            }
            put(r, a, 0f);
        }
        void Wash(string west, float ws, string east, float es, int cloths, float up = 0.3f)
        {
            Vector3 a = Rail(p, swell, west, ws, 1, up), b = Rail(p, swell, east, es, -1, up);
            var r = Recipe("washing", n++);
            var g = new Grown(r);
            float sag = 0.05f * Vector3.Distance(a, b);
            RigShapes.Line(g, Vector3.zero, b - a, sag, 0.03f, 8);
            string[] looks = { CityLooks.Linen, RigShapes.TanSail, CityLooks.Cloth, CityLooks.Woad, RigShapes.OldSail };
            for (int k = 0; k < cloths; k++)
            {
                float t0 = 0.08f + 0.86f * k / cloths, t1 = t0 + 0.68f / cloths * (0.7f + 0.3f * U(n, k, 9841));
                Vector3 On(float t) => (b - a) * t - Vector3.up * (4f * sag * t * (1f - t) + 0.02f);
                RigShapes.Cloth(g, On(t0), On(t1), 0.6f + 0.6f * U(n, k, 9842), k + n, looks[(int)(4.99f * U(n, k, 9843))]);
            }
            put(r, a, 0f);
        }
        Sail("the lamp trimmer's hull", 13.5f, 19f, "the chandler's hull", 14.5f, 20.5f, 0.7f, RigShapes.Sail);
        Lights("the lamp trimmer's hull", 8.5f, "the chandler's hull", 9.5f, 0.45f, 3);
        Lights("the lamp trimmer's hull", 22.6f, "the chandler's hull", 22.2f, 0.4f, 3);
        Sail("the lasher's hull", 2.4f, 7.4f, "the salvage seller's hull", 3f, 8.6f, 0.6f, RigShapes.TanSail);
        Lights("the lasher's hull", 14f, "the salvage seller's hull", 13.6f, 0.45f, 3);
        Wash("the lamp trimmer's hull", 11f, "the chandler's hull", 10.6f, 5);
        Wash("the sail patcher's hull", 7f, "the oar maker's hull", 6.4f, 3, 0.1f);
        Sail("the sail patcher's hull", 10f, 14.4f, "the oar maker's hull", 9.6f, 13.6f, 0.3f, RigShapes.OldSail, 0.05f);
        Lights("the sail patcher's hull", 17f, "the oar maker's hull", 16f, 0.2f, 1, 0.2f);
        Wash("the sail patcher's hull", 20f, "the oar maker's hull", 20.4f, 3, 0.15f);
        Wash("the bell ringer's hull", 4.6f, "the cooper's hull", 5f, 3, 0.2f);
        Sail("the bell ringer's hull", 8.6f, 12.8f, "the cooper's hull", 9f, 13.4f, 0.3f, RigShapes.Sail, 0.05f);
        Lights("the bell ringer's hull", 16f, "the cooper's hull", 16.6f, 0.2f, 1, 0.2f);
        Wash("the bell ringer's hull", 19f, "the cooper's hull", 19.6f, 3, 0.1f);
        Lights("the rope seller's hull", 6f, HulkLanding.Flag, 13f, 0.9f, 5, 0.9f);
        Lights("the rope seller's hull", 19.6f, HulkLanding.Flag, 30f, 0.9f, 5, 0.9f);
        Lights(HulkLanding.Flag, 25f, "the lantern maker's hull", 20f, 0.9f, 5, 0.9f);
        Lights(HulkLanding.Flag, 33f, "the caulker's hull", 8f, 0.9f, 5, 0.9f);
    }

    public static KitRecipe Boat(int number, int kind)
    {
        var r = Recipe("a boat", number);
        var g = new Grown(r);
        float length = kind == 2 ? 6.4f : 4.6f;
        var h = new HullForm { length = length, beam = kind == 2 ? 1.9f : 1.5f, side = 0.58f, draw = 0.25f, bowRise = 0.45f, sternRise = 0.22f, flare = 0.3f, tumble = 0f, tuck = 0.45f, sternWide = 0.7f, rake = 0.45f, bluff = 0.45f, stem = new Vector3(0f, 0f, length * 0.5f), fore = Vector3.forward, abeam = Vector3.right, number = number };
        string tone = number % 4 == 0 ? Brown : number % 4 == 1 ? Tar : number % 4 == 2 ? OldTar : RigShapes.Bleached;
        g.shown = GrownShown.Plain;
        string skin = HulkSkin.Of(tone);
        HulkSkin.Sides(g, h, 0f, length, _ => -0.25f, h.Rail, skin, 3f, 5f, float.NaN, null, 1.6f, 9f);
        HulkShapes.Deck(g, h, 0.25f, length, _ => 0.3f, 0.8f, (_, _) => OldPlank, 0.05f, 2f);
        g.shown = GrownShown.Whole;
        HulkSkin.Sides(g, h, 0f, length, _ => -0.25f, h.Rail, skin, 3f, 5f, float.NaN, null, 0.6f, 0.4f);
        HulkSkin.Lining(g, h, 0f, length, _ => -0.2f, h.Rail, 0.05f, null, 0.6f);
        HulkSkin.Stern(g, h, -0.2f, h.Rail(length), skin, 3f, 5f, -0.2f);
        HulkShapes.Ribbon(g, h, 0f, length, s => h.Rail(s) - 0.03f, 0.06f, 0.05f, Plank, null, 0.7f, 0.07f);
        HulkShapes.Deck(g, h, 0.25f, length, _ => 0.08f, 0.2f, (k, _) => k % 2 == 0 ? OldPlank : Plank, 0.05f, 0.7f);
        foreach (float s in new[] { 0.3f, 0.52f, 0.76f })
        {
            float w = h.Wide(s * length, 0.4f) - 0.03f;
            RigShapes.Beam(g, Plank, h.On(s * length, 0.42f, -w), h.On(s * length, 0.42f, w), 0.24f, 0.05f);
        }
        foreach (float x in new[] { -0.2f, 0.16f }) RigShapes.Spar(g, new Vector3(x, 0.5f, -length * 0.36f), new Vector3(x + 0.08f, 0.52f, length * 0.3f), 0.07f, 0.055f, Fresh, 5);
        if (kind == 1)
        {
            RigShapes.Cask(g, new Vector3(0.1f, 0.1f, -0.5f), 0.55f, 0.2f, false, 0f, Brown);
            RigShapes.Coil(g, new Vector3(-0.05f, 0.1f, 0.45f), 0.26f, 3, 0.05f);
        }
        if (kind == 2)
        {
            RigShapes.Spar(g, new Vector3(0f, 0f, 1.1f), new Vector3(0f, 5.2f, 0.9f), 0.13f, 0.07f, OldPlank, 6);
            RigShapes.Furled(g, new Vector3(0f, 4.6f, 1.9f), new Vector3(0.1f, 1.2f, -1.7f), 0.13f, number, RigShapes.TanSail);
            RigShapes.Line(g, new Vector3(0f, 5f, 0.9f), new Vector3(0f, 1f, 3.2f), 0f, 0.03f, 1);
        }
        RigShapes.Line(g, new Vector3(0f, 0.95f, length * 0.5f + 0.2f), new Vector3(number % 2 == 0 ? 1.7f : -1.7f, 1f, length * 0.5f + 0.9f), 0.2f, 0.035f);
        return r;
    }

    public static void LampPost(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put, HulkWay w, float along, float side, int n, bool red)
    {
        var on = HulkLanding.Along(w.line, along, out var way);
        var at = on + new Vector2(way.y, -way.x) * side * (w.half - 0.2f);
        if (p.OffClear(at) < 0.15f || p.OffHulls(at) < 0.12f) return;
        var r = Recipe("a street lamp", n);
        var g = new Grown(r);
        var into = new Vector3(-way.y * side, 0f, way.x * side);
        RigShapes.Spar(g, -Vector3.up * 0.5f, new Vector3(0f, 3f, 0f) - into * 0.05f, 0.16f, 0.12f, red ? Red : OldPlank, 7);
        var tip = Vector3.up * 3.15f + into * 0.75f;
        RigShapes.Spar(g, Vector3.up * 2.5f, tip, 0.09f, 0.06f, OldPlank, 5);
        RigShapes.Lantern(r, g, tip, 0.14f, 0.19f);
        g.shown = GrownShown.Whole;
        RigShapes.Wrap(g, Vector3.up * 0.57f, Vector3.up, 0.078f, 0.035f, 3);
        put(r, new Vector3(at.x, Level(w, along) + swell.At(at.y), at.y), 0f);
    }

    static void Lamps(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        foreach (var (name, first, each, red) in new[] { (HulkLanding.QuayName, 5f, 12f, false), (HulkLanding.FingerName, 1.2f, 9f, true), (HulkLanding.StreetName, 2f, 9.6f, true), (HulkLanding.RowName, 5f, 11f, false), ("the upper street", 4f, 9.6f, true), (HulkLanding.SternRow, 6f, 11f, false), (HulkLanding.RingName, 4f, 10.5f, true), ("High Stern Row", 5f, 12f, false), (HulkLanding.LowName, 9f, 15f, false), (HulkLanding.ScuttleName, 2.5f, 9f, true), ("the Windward Walk", 6f, 15f, false), ("the captains' green", 2f, 11.5f, false), ("the north walk", 5f, 14f, false), ("the breakers' way", 7f, 12f, false), (HulkLanding.BreakersName, 3f, 13f, false), ("the net green", 5f, 20f, false), ("the washing raft", 0.7f, 20f, false), ("the fire float", 3f, 20f, false), ("the island causeway", 12f, 22f, false) })
        {
            var w = p.Way(name);
            float length = HulkLanding.LengthOf(w.line);
            for (float s = first; s < length; s += each, n++) LampPost(p, swell, put, w, s, n % 2 == 0 ? 1f : -1f, n, red);
        }
    }

    static void Things(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        foreach (var w in p.ways.Where(w => w.Afloat && w.half - w.clear > 0.4f && w.name is not ("the Forefoot" or "the island causeway" or HulkLanding.ScuttleName or "the captains' green" or "the net green" or "the washing raft" or "the watch raft" or HulkLanding.BreakersName)))
        {
            float length = HulkLanding.LengthOf(w.line), room = (w.half - w.clear) * 0.5f;
            for (float s = 1.4f; s < length - 1f; s += 1.35f)
                foreach (float side in new[] { -1f, 1f })
                {
                    n++;
                    float cluster = KitNoise.Noise(s / 5.2f + 13f * side, w.name.Length * 3.1f, 9861);
                    if (cluster < 0.02f && U(n, 1, 9862) > 0.12f) continue;
                    var on = HulkLanding.Along(w.line, s, out var way);
                    var out_ = new Vector2(way.y, -way.x) * side;
                    var at = on + out_ * (w.half - Mathf.Min(0.42f, room));
                    if (p.OffClear(at) < Mathf.Min(0.36f, room * 0.9f) || p.buildings.Any(b => b.kit != HulkLandingKit.Flagship && Vector2.Distance(HulkLanding.DoorOf(b), at) < 1.7f)) continue;
                    if (p.ways.Any(o => o.Afloat && o != w && SettlementSums.Nearest(o.line, at, out _) < o.half + 0.65f)) continue;
                    string kind = w.kind switch { HulkWayKind.Quay => "quay", HulkWayKind.Low => "low", HulkWayKind.Fire => "fire", HulkWayKind.Ring => "ring", _ => "street" };
                    var r = Thing(kind, n, room);
                    put(r, new Vector3(at.x, Level(w, s) + swell.At(at.y), at.y), Mathf.Atan2(-out_.x, -out_.y) * Mathf.Rad2Deg);
                }
        }
    }

    public static KitRecipe Thing(string where, int n, float room)
    {
        var r = Recipe("a street thing", n);
        var g = new Grown(r) { shown = GrownShown.Whole };
        int pick = (int)(7.99f * U(n, 2, 9871));
        float turn = 40f * (U(n, 3, 9871) - 0.5f), size = Mathf.Min(1f, 0.55f + room * 0.5f);
        if (pick == 7 && U(n, 4, 9871) < 0.45f) pick = 8;
        if (where == "low" && pick is 0 or 5) pick = 8;
        if (where == "fire") pick = pick % 2 == 0 ? 1 : 4;
        switch (pick)
        {
            case 0:
                for (int k = 0; k < 3; k++) Crate(g, new Vector3((k == 1 ? 0.55f : k == 2 ? 0.2f : -0.2f) * size, k == 2 ? 0.44f * size : 0f, 0f), turn + 13f * k, 0.62f * size, n + k);
                break;
            case 1:
                for (int k = 0; k < 2 + n % 2; k++) RigShapes.Cask(g, new Vector3((-0.32f + 0.6f * k) * size, k == 2 ? 0.76f * size : 0f, 0.04f * k) - (k == 2 ? Vector3.right * 0.9f * size : Vector3.zero), 0.76f * size, 0.28f * size, false, 0f, k == 0 ? Brown : Plank, k == 0 && where != "fire" ? Weed : null);
                break;
            case 2:
                RigShapes.Coil(g, Vector3.zero, 0.4f * size, 4 + n % 3);
                if (n % 2 == 0) RigShapes.Coil(g, new Vector3(0.75f * size, 0f, 0.05f), 0.28f * size, 3);
                break;
            case 3:
                for (int k = 0; k < 2; k++) Pot(g, new Vector3((-0.3f + 0.62f * k) * size, 0f, 0f), size, turn);
                Pot(g, new Vector3(0f, 0.42f * size, 0f), size, turn + 30f);
                break;
            case 4:
                for (int k = 0; k < 6; k++) RigShapes.Spar(g, new Vector3(-0.9f + 0.1f * k, 0.07f + 0.11f * (k / 3), 0.13f * (k % 3) - 0.1f), new Vector3(1f + 0.1f * (k % 2), 0.07f + 0.11f * (k / 3), 0.13f * (k % 3) - 0.1f), 0.12f, 0.1f, k == 4 ? Fresh : OldPlank, 6);
                break;
            case 5:
                RigShapes.Beam(g, Plank, new Vector3(-0.75f, 0.44f, 0f), new Vector3(0.75f, 0.44f, 0f), 0.34f, 0.06f);
                foreach (float x in new[] { -0.5f, 0.5f }) RigShapes.Cask(g, new Vector3(x, 0f, 0f), 0.41f, 0.19f, false, 0f, Brown);
                HulkLandingKit.Crock(g, new Vector3(0.42f, 0.47f, 0f), 0.3f, CityLooks.Smoked);
                break;
            case 6:
                for (int k = 0; k < 4; k++) HulkLandingKit.Crock(g, new Vector3((-0.45f + 0.3f * k) * size, 0f, 0.06f * (k % 2)), 0.3f + 0.12f * U(n, k, 9872), k % 2 == 0 ? CityLooks.Cob : Brown);
                break;
            case 8:
                RigShapes.NetHeap(g, Vector3.zero, 0.85f, Mathf.Min(0.42f, room + 0.1f), 0.42f, n, n % 3 == 0 ? Brown : CityLooks.Net);
                break;
            default:
                HulkLandingKit.FishRack(g, new Vector3(-0.95f, 0f, 0f), new Vector3(0.95f, 0f, 0f), 1.75f, n);
                break;
        }
        return r;
    }

    static void Crate(Grown g, Vector3 at, float turn, float size, int n) => SmallThings.Crate(g, at, turn, new Vector3(size, 0.71f * size, 0.76f * size), k => U(n, k, 9881) < 0.2f ? Fresh : k == 1 ? OldPlank : Plank, OldPlank);

    public static void Pot(Grown g, Vector3 at, float size, float turn)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        for (int k = 0; k < 4; k++)
        {
            float x = (-0.27f + 0.18f * k) * size;
            g.Tube(Enumerable.Range(0, 5).Select(i => at + q * new Vector3(x, 0.4f * size * Mathf.Sin(Mathf.PI * i / 4f) + 0.02f, 0.26f * size * Mathf.Cos(Mathf.PI * i / 4f))).ToArray(), _ => 0.018f, 3, (_, _) => OldPlank, null, false);
        }
        for (int i = 0; i < 5; i++)
        {
            var c = new Vector3(0f, 0.4f * size * Mathf.Sin(Mathf.PI * i / 4f) + 0.02f, 0.26f * size * Mathf.Cos(Mathf.PI * i / 4f));
            RigShapes.Line(g, at + q * (c - Vector3.right * 0.29f * size), at + q * (c + Vector3.right * 0.29f * size), 0f, 0.022f, 1, OldPlank, 3);
        }
    }

    static void Wreck(HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        var r = Recipe("the wreck being broken", 77);
        var g = new Grown(r);
        var tilt = Quaternion.Euler(1.2f, 0f, -5f);
        const float length = 27f;
        var h = new HullForm { length = length, beam = 7.6f, side = 5.4f, bowRise = 1.8f, sternRise = 1.4f, stem = tilt * new Vector3(0f, 0f, -length * 0.5f), fore = tilt * Vector3.back, up = tilt * Vector3.up, abeam = tilt * Vector3.right, number = 77, rake = 1.8f };
        var torn = Enumerable.Range(0, 11).SelectMany(k => new[] { -1f, 1f }.Select(hand => new HullHole(hand, 2.6f * k + 1.3f, 1.3f, 0.7f + 1.7f * U(77, 2 * k + (hand > 0f ? 1 : 0), 9891), 99f))).ToList();
        HulkSkin.Sides(g, h, 0f, length, _ => -0.6f, _ => 2.5f, HulkSkin.Of(Tar), 0f, 7f, 0f, torn);
        HulkSkin.Sides(g, h, 0f, length, _ => -0.6f, _ => 2.5f, HulkSkin.Of(OldTar), 0f, 7f, 0f, torn, inward: 0.08f);
        for (float s = 1.2f; s < length; s += 1.05f)
            foreach (float hand in new[] { -1f, 1f })
            {
                float top = h.Rail(s) * (U((int)(s * 9f), (int)hand + 2, 9893) < 0.22f ? 0.55f : 0.9f + 0.14f * U((int)(s * 7f), (int)hand + 2, 9894));
                g.Tube(Enumerable.Range(0, 7).Select(i => h.Skin(s, Mathf.Lerp(-0.5f, top, i / 6f), hand, -0.15f)).ToArray(), t => 0.16f - 0.03f * t, 5, (_, _) => U((int)(s * 5f), 1, 9895) < 0.3f ? OldPlank : RigShapes.Brown);
            }
        HulkShapes.Ribbon(g, h, 3f, length * 0.6f, s => h.Rail(s) - 0.5f, 0.24f, 0.05f, OldTar, null, 1.1f, 0.05f);
        HulkShapes.Stem(g, h, OldTar, 0.7f);
        for (float s = 5f; s < length - 2f; s += 3.2f)
        {
            float w = h.Wide(s, 3f) - 0.2f;
            RigShapes.Beam(g, OldPlank, h.On(s, 3f, -w), h.On(s, 3f, w), 0.26f, 0.26f);
        }
        g.shown = GrownShown.Whole;
        HulkShapes.Deck(g, h, 6f, 18f, _ => 3.14f, 0.34f, (k, i) => (k + i) % 5 == 0 ? null : k % 3 == 0 ? OldPlank : Plank, 2.1f);
        g.shown = GrownShown.Always;
        Vector3 apex = new(-0.6f, 15.5f, 3.4f);
        foreach (float s in new[] { -1f, 1f }) RigShapes.Spar(g, new Vector3(4.6f * s, 0.6f, 5.6f), apex + new Vector3(0.35f * s, 0.6f, 0f), 0.44f, 0.26f, OldTar, 8);
        RigShapes.Line(g, apex, new Vector3(0f, 5.6f, -length * 0.5f), 0.3f, 0.08f, 5);
        RigShapes.Line(g, apex, new Vector3(5.6f, 5f, 12f), 0.3f, 0.08f, 5);
        RigShapes.Line(g, apex, new Vector3(-0.6f, 7.6f, 3.4f), 0f, 0.07f, 1);
        RigShapes.Beam(g, OldPlank, new Vector3(-3f, 7.2f, 3f), new Vector3(1.9f, 7.5f, 3.8f), 0.34f, 0.34f);
        foreach (float x in new[] { -1.5f, 0.5f }) RigShapes.Line(g, new Vector3(-0.6f, 7.9f, 3.4f), new Vector3(x, 7.4f, 3.4f), 0f, 0.05f, 1);
        g.shown = GrownShown.Whole;
        RigShapes.Wrap(g, apex + Vector3.up * 0.3f, Vector3.up, 0.3f, 0.05f, 5);
        put(r, new Vector3(352.6f, swell.At(213f) * 0.3f, 213f), 0f);
        var f = Recipe("the breakers' plank", 78);
        var q = new Grown(f);
        RigShapes.Slab(q, OldPlank, new Vector3(0f, -0.05f, 0f), new Vector3(5.2f, 0.12f, 4f), Quaternion.identity);
        foreach (float x in new[] { -2.2f, 0f, 2.2f }) RigShapes.Spar(q, new Vector3(x, -0.7f, -2f), new Vector3(x, -0.7f, 2f), 0.7f, 0.7f, OldTar, 8);
        for (int k = 0; k < 9; k++) RigShapes.Slab(q, k % 4 == 1 ? Tar : k % 3 == 0 ? OldTar : OldPlank, new Vector3(-1.2f + 0.33f * (k % 3), 0.08f + 0.13f * (k / 3), 0.2f), new Vector3(0.3f, 0.1f, 3.3f), Quaternion.Euler(0f, 6f * (U(k, 1, 9896) - 0.5f), 0f));
        HulkLandingKit.Anchor(q, new Vector3(1.7f, 0f, -1.1f), Quaternion.Euler(0f, 30f, 0f), 1.9f);
        put(f, new Vector3(341.6f, 0.85f + swell.At(210f), 206.6f), 0f);
    }

    static void Moorings(HulkLandingPlan p, HulkSwell swell, Action<KitRecipe, Vector3, float> put)
    {
        int n = 0;
        void Pile(float x, float z, float up, bool lamp)
        {
            var r = Recipe("a mooring pile", n++);
            var g = new Grown(r);
            RigShapes.Spar(g, new Vector3(0f, -1f, 0f), new Vector3(0.06f, up, 0.03f), 0.5f, 0.42f, Tar, 10, 2);
            g.shown = GrownShown.Whole;
            RigShapes.Wrap(g, Vector3.up * (up * 0.55f + 0.25f), Vector3.up, 0.24f, 0.055f, 6);
            g.Tube(new[] { new Vector3(0f, 0.05f, 0f), new Vector3(0f, 0.55f, 0f) }, _ => 0.262f, 10, (_, _) => Weed, null, false);
            g.shown = GrownShown.Always;
            if (lamp) RigShapes.Lantern(r, g, new Vector3(0f, up + 0.75f, 0f), 0f, 0.3f);
            put(r, new Vector3(x, 0f, z), 0f);
        }
        foreach (var (x, z, up, lamp) in new[] { (272f, 176.5f, 5.2f, true), (282f, 176.5f, 4.4f, false), (300.4f, 177.5f, 4.4f, false), (309.6f, 177.5f, 5.2f, true), (252.6f, 206.4f, 3.6f, false), (327.8f, 206.4f, 3.6f, false), (244f, 208.6f, 3.4f, false), (293.6f, 272.4f, 0.4f, false) })
            if (up > 1f) Pile(x, z, up, lamp);
        foreach (var (hull, x, z) in new[] { ("the inn", 272f, 176.5f), ("the inn", 282f, 176.5f), ("the berth reeve's stern", 300.4f, 177.5f), ("the berth reeve's stern", 309.6f, 177.5f) })
        {
            var b = p.Hull(hull);
            var h = HulkLandingKit.FormOf(b);
            var from = HulkLanding.Stand(b, swell).World(h.Skin(1.8f, h.Rail(1.8f) - 0.6f, HulkLanding.HandOf(b, h, x > b.at.x ? 1 : -1)));
            var r = Recipe("a hawser", n++);
            var g = new Grown(r);
            RigShapes.Line(g, Vector3.zero, new Vector3(x, 3.2f, z) - from, 0.5f, 0.13f, 6);
            put(r, from, 0f);
        }
    }
}
