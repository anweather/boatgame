using System.Collections.Generic;
using UnityEngine;

// The starting village drawn into the island's ground (C149): a map over the village at Texel, each texel how trodden its ground is (the plan's cleared footprints, a pad's whole floor as a yard trodden less toward its kerb (OnPad), and the worn rings at the posts and the gong), how worn bare it is in a ring, how damp it is in a soft band round every hut's foot, post and stilt, piece and thing (but the fire, its seats and the bench, dry ground, ByTheFire), and how shaded close round and under what is built (C150's contact shade baked from the plan: every wall foot, post and stilt, under a raised floor and the eaves, with each roof's drip line); the heights the kit's ground stain reads (none inside a walled home, so its inner faces stay clean, none over the sea) and the top of each home's wall under its eaves, which shades the wall below it; the ways, each with its width swelling and narrowing along it (HalfAt) and its wear (PathWear: only the way to the dock worn deep), and the trodden ground at every door, the fire's seats and the bench, handed to the path kit (Paths: worn paths and trodden areas), which draws them as the hill path is drawn; and the island's own small plants tucked at the backs and sides of the homes (a place taken tried again nearer the wall and a little round it, and small ferns and bushes hugging the walls between them, so a crowded hut still has its plants), never by a door, on a way or on a thing.
public static class HomeVillageGround
{
    public const float Texel = 0.5f, Around = 6f, DoorRing = 1.15f, SeatRing = 0.75f, PostRing = 1f, ContactReach = 1.3f, PostContact = 0.5f, PieceContact = 0.65f, ThingContact = 0.3f, UnderStilts = 0.55f;
    public const float Overhang = 0.55f, EavesEnds = 1.3f, EavesSides = 1.2f, RoundOverhang = 0.6f, DripWide = 0.28f, SeaLine = 0.15f;
    public const float TuckFrom = 0.3f, TuckTo = 1.3f, TuckEvery = 0.6f, TuckShare = 0.8f, TuckDoorTurn = 50f, TuckDoorClear = 1.8f, TuckWayClear = 0.45f, TuckThingClear = 0.4f, TuckPieceClear = 0.9f, TuckHug = 0.22f, TuckHugShare = 0.55f;
    public const int TuckTries = 4;
    public const float FootShade = 0.7f, FootDark = 0.85f, EavesDark = 0.3f, FloorDark = 0.55f, FloorDeep = 0.25f, FloorPast = 0.5f, PostShade = 0.35f, PieceShade = 0.35f, ThingShade = 0.25f, DripShare = 0.6f, TopPast = 0.15f;
    public const float Inside = 1e4f, PathEvery = 1f, TroddenShare = 0.85f, WayWiden = 0.3f, WayKnots = 2.5f, LeastWear = 0.25f, MostWear = 0.65f;
    public const int Salt = 14990;

    public sealed class Map
    {
        public Vector2 corner;
        public float texel;
        public int width, height;
        public byte[] rgba;
        public readonly List<WornPath> paths = new();

        public Vector2 Centre(int i, int j) => corner + new Vector2((i + 0.5f) * texel, (j + 0.5f) * texel);

        public Color At(Vector2 p)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt((p.x - corner.x) / texel), 0, width - 1), j = Mathf.Clamp(Mathf.FloorToInt((p.y - corner.y) / texel), 0, height - 1);
            int k = (j * width + i) * 4;
            return new Color(rgba[k] / 255f, rgba[k + 1] / 255f, rgba[k + 2] / 255f, rgba[k + 3] / 255f);
        }
    }

    public enum TuckKind { Fern, Bush, Flowering, Screwpine }

    public struct Tuck
    {
        public Vector2 at;
        public float size, turn;
        public TuckKind kind;
        public int hut;
    }

    public static (Vector2 lo, Vector2 hi) Bounds(HomeVillagePlan plan)
    {
        Vector2 lo = plan.site.middle, hi = plan.site.middle;
        void Grow(Vector2 p, float r)
        {
            lo = Vector2.Min(lo, p - Vector2.one * r);
            hi = Vector2.Max(hi, p + Vector2.one * r);
        }
        foreach (var h in plan.huts) Grow(h.at, Mathf.Max(h.wide, h.deep) * 0.8f + Around);
        foreach (var c in plan.clearings) Grow(c.at, c.round + c.margin + Around);
        foreach (var w in plan.ways)
            foreach (var p in w.line) Grow(p, w.wide + 2f);
        foreach (var s in plan.shore) Grow(s.at, Mathf.Max(s.lng, s.wide) + 2f);
        return (lo, hi);
    }

    public static Map Of(HomeVillagePlan plan)
    {
        var (lo, hi) = Bounds(plan);
        var map = new Map { corner = lo, texel = Texel, width = Mathf.CeilToInt((hi.x - lo.x) / Texel), height = Mathf.CeilToInt((hi.y - lo.y) / Texel) };
        map.rgba = new byte[map.width * map.height * 4];
        for (int j = 0; j < map.height; j++)
            for (int i = 0; i < map.width; i++)
            {
                var p = map.Centre(i, j);
                int k = (j * map.width + i) * 4;
                map.rgba[k] = Byte(Trodden(plan, p));
                map.rgba[k + 1] = Byte(Worn(plan, p));
                map.rgba[k + 2] = Byte(Damp(plan, p));
                map.rgba[k + 3] = Byte(Mathf.Max(Shade(plan, p), DripShare * Drip(plan, p)));
            }
        map.paths.AddRange(Paths(plan));
        return map;
    }

    public static float Wear(HomeWay w) => w.kind == HomeWayKind.Landing ? 1f : Mathf.Lerp(LeastWear, MostWear, Mathf.InverseLerp(0.4f, 1f, w.worn));

    public static float HalfAt(HomeVillagePlan plan, HomeWay w, float along)
    {
        int index = plan.ways.IndexOf(w);
        float t = along / WayKnots;
        int k = Mathf.FloorToInt(t);
        float f = t - k;
        f = f * f * (3f - 2f * f);
        float a = Seeded.Unit(plan.site.seed * 613 + index, Salt + 500 + k), b = Seeded.Unit(plan.site.seed * 613 + index, Salt + 501 + k);
        float wide = w.kind == HomeWayKind.Landing ? 0.5f : 1f;
        return w.wide * 0.5f * (1f + WayWiden * wide * (Mathf.Lerp(a, b, f) * 2f - 1f));
    }

    public static (float d, float along) Nearest(HomeWay w, Vector2 p)
    {
        float best = float.MaxValue, at = 0f, run = 0f;
        for (int i = 1; i < w.line.Length; i++)
        {
            var a = w.line[i - 1];
            var e = w.line[i] - a;
            float len = e.magnitude;
            float t = len < 1e-4f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, e) / (len * len));
            float d = (p - (a + e * t)).magnitude;
            if (d < best)
            {
                best = d;
                at = run + t * len;
            }
            run += len;
        }
        return (best, at);
    }

    public static (HomeWay way, float d, float half) NearestWay(HomeVillagePlan plan, Vector2 p)
    {
        HomeWay best = null;
        float bestPast = float.MaxValue, bestD = 0f, bestHalf = 0f;
        foreach (var w in plan.ways)
        {
            var (d, along) = Nearest(w, p);
            if (d - w.wide > bestPast) continue;
            float half = HalfAt(plan, w, along);
            if (d - half < bestPast)
            {
                bestPast = d - half;
                best = w;
                bestD = d;
                bestHalf = half;
            }
        }
        return (best, bestD, bestHalf);
    }

    public static List<WornPath> Paths(HomeVillagePlan plan)
    {
        var paths = new List<WornPath>();
        int seed = plan.site.seed * 613;
        for (int index = 0; index < plan.ways.Count; index++)
        {
            var w = plan.ways[index];
            if (w.line == null || w.line.Length < 2) continue;
            var path = new WornPath { wear = PathWear(w), ground = w.kind == HomeWayKind.Landing || w.kind == HomeWayKind.Shore ? PathGround.Sand : PathGround.Lawn, seed = seed + index };
            float run = 0f;
            for (int i = 0; i < w.line.Length; i++)
            {
                if (i > 0)
                {
                    var a = w.line[i - 1];
                    float len = (w.line[i] - a).magnitude;
                    int steps = Mathf.Max(1, Mathf.CeilToInt(len / PathEvery));
                    for (int k = 1; k < steps; k++)
                    {
                        path.line.Add(Vector2.Lerp(a, w.line[i], (float)k / steps));
                        path.halfWide.Add(HalfAt(plan, w, run + len * k / steps));
                    }
                    run += len;
                }
                path.line.Add(w.line[i]);
                path.halfWide.Add(HalfAt(plan, w, run));
            }
            paths.Add(path);
        }
        int area = 0;
        foreach (var h in plan.huts)
            if (h.form != HomeForm.Shed) paths.Add(WornPath.Trodden(h.DoorOut, DoorRing * TroddenShare, 1f, PathGround.Lawn, seed + 1000 + area++));
        var fire = plan.site.middle;
        foreach (var piece in plan.pieces)
            if (piece.kind == HomePieceKind.Seat) paths.Add(WornPath.Trodden(piece.at + (fire - piece.at).normalized * 0.55f, SeatRing * TroddenShare + 0.2f, 1f, PathGround.Sand, seed + 1000 + area++));
            else if (piece.kind == HomePieceKind.Bench) paths.Add(WornPath.Trodden(piece.at, Mathf.Max(piece.half.x, piece.half.y) + SeatRing * TroddenShare, 1f, PathGround.Sand, seed + 1000 + area++));
        return paths;
    }

    public static float PathWear(HomeWay w) => Mathf.Lerp(0.7f, 1f, Mathf.InverseLerp(LeastWear, 1f, Wear(w)));

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static float Ring(float d, float r) => d >= r ? 0f : 1f - (d / r) * (d / r);

    public static float Rings(HomeVillagePlan plan, Vector2 p)
    {
        float most = 0f;
        foreach (var piece in plan.pieces)
            switch (piece.kind)
            {
                case HomePieceKind.GamePost:
                case HomePieceKind.RaceStake:
                case HomePieceKind.Gong:
                case HomePieceKind.Bell:
                    most = Mathf.Max(most, Ring(piece.Outside(p), PostRing));
                    break;
            }
        return most;
    }

    public static float Cleared(HomeVillagePlan plan, Vector2 p)
    {
        float most = 0f;
        foreach (var c in plan.clearings) most = Mathf.Max(most, c.Bare(p, plan));
        return plan.layout.made ? Mathf.Max(most, MadeYard(plan, p)) : most;
    }

    public static readonly Vector2 FamilyYard = new(11.2f, 7f);
    public const float FamilyYardOut = 4.6f, FamilyYardFades = 1.6f, UnderTheTree = 11f, TreesBare = 0.55f;

    static float MadeYard(HomeVillagePlan plan, Vector2 p)
    {
        var d = plan.site.Local(p) - FamilyYard;
        float yard = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((FamilyYardOut - new Vector2(d.x, d.y * 1.1f).magnitude) / FamilyYardFades));
        float shade = Mathf.Clamp01(1.25f - Vector2.Distance(p, plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y)) / UnderTheTree);
        return Mathf.Max(yard, shade * TreesBare);
    }

    public static float Trodden(HomeVillagePlan plan, Vector2 p) => Mathf.Max(Mathf.Max(Cleared(plan, p), Rings(plan, p)), OnPad(plan, p));

    public const float PadYardEdge = 0.55f, PadYardIn = 1.2f;

    public static float OnPad(HomeVillagePlan plan, Vector2 p)
    {
        float most = 0f;
        foreach (var pad in plan.pads)
        {
            float d = pad.pad.Outside(p);
            if (d <= 0f) most = Mathf.Max(most, Mathf.Lerp(PadYardEdge, 1f, Mathf.Clamp01(-d / PadYardIn)));
        }
        return most;
    }

    public static float Worn(HomeVillagePlan plan, Vector2 p)
    {
        return Rings(plan, p) * 0.85f;
    }

    public static bool Walled(HomeHut h) => h.form != HomeForm.Shed && h.raise != HomeRaise.Stilts;

    public static float Damp(HomeVillagePlan plan, Vector2 p)
    {
        float most = 0f;
        foreach (var h in plan.huts)
        {
            float d = h.Outside(p);
            if (d > ContactReach + 0.5f && h.posts.Count == 0) continue;
            if (Walled(h))
            {
                if (d > -0.05f && d < ContactReach) most = Mathf.Max(most, Soft(1f - d / ContactReach));
            }
            else if (d < 0.6f) most = Mathf.Max(most, UnderStilts * Soft(Mathf.Clamp01(0.5f - d / 1.2f)));
            foreach (var post in h.posts) most = Mathf.Max(most, Soft(1f - (p - post).magnitude / PostContact));
        }
        foreach (var piece in plan.pieces)
        {
            if (!Kept(piece) || ByTheFire(piece)) continue;
            float d = piece.Outside(p);
            if (d < PieceContact) most = Mathf.Max(most, 0.8f * Soft(1f - Mathf.Max(d, 0f) / PieceContact));
        }
        foreach (var s in plan.shore)
        {
            float d = s.Outside(p);
            if (d < PieceContact) most = Mathf.Max(most, 0.7f * Soft(1f - Mathf.Max(d, 0f) / PieceContact));
        }
        foreach (var t in plan.things)
        {
            if (t.inside || t.under) continue;
            float d = t.Past(p);
            if (d < ThingContact) most = Mathf.Max(most, 0.6f * Soft(1f - d / ThingContact));
        }
        return most;
    }

    static float Soft(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }

    public static float EavesPast(HomeHut h) => h.Round ? RoundOverhang : Overhang;

    public static float Drip(HomeVillagePlan plan, Vector2 p)
    {
        float most = 0f;
        foreach (var h in plan.huts)
        {
            float d;
            if (h.Round) d = (p - h.at).magnitude - (h.Radius + RoundOverhang);
            else
            {
                var l = h.Local(p);
                float ax = (h.wide * 0.5f + Overhang) * EavesEnds, az = (h.deep * 0.5f + Overhang) * EavesSides;
                float qx = Mathf.Abs(l.x) - ax, qz = Mathf.Abs(l.y) - az;
                d = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qz), 0f);
            }
            if (Mathf.Abs(d) < DripWide) most = Mathf.Max(most, Soft(1f - Mathf.Abs(d) / DripWide));
        }
        return most;
    }

    public static bool ByTheFire(HomePiece piece) => piece.kind is HomePieceKind.Fire or HomePieceKind.Seat or HomePieceKind.Bench;

    public static bool Kept(HomePiece piece) => piece.kind is not (HomePieceKind.Dock or HomePieceKind.DockHead or HomePieceKind.Landing or HomePieceKind.CanoeLaunch or HomePieceKind.WalkInHut or HomePieceKind.CanoeYard);

    public static float Shade(HomeVillagePlan plan, Vector2 p)
    {
        float most = 0f;
        foreach (var h in plan.huts)
        {
            float d = h.Outside(p);
            if (Walled(h))
            {
                if (d > -0.05f && d < FootShade) most = Mathf.Max(most, FootDark * Soft(1f - Mathf.Max(d, 0f) / FootShade));
                if (d >= 0f && d < EavesPast(h)) most = Mathf.Max(most, EavesDark * Soft((EavesPast(h) - d) / 0.2f));
            }
            else if (d < 0f) most = Mathf.Max(most, FloorDark + FloorDeep * Soft(-d / 1.5f));
            else if (d < FloorPast) most = Mathf.Max(most, FloorDark * Soft(1f - d / FloorPast));
            foreach (var post in h.posts) most = Mathf.Max(most, FootDark * Soft(1f - (p - post).magnitude / PostShade));
        }
        foreach (var piece in plan.pieces)
        {
            if (!Kept(piece)) continue;
            float d = piece.Outside(p);
            if (d < PieceShade) most = Mathf.Max(most, 0.6f * Soft(1f - Mathf.Max(d, 0f) / PieceShade));
        }
        foreach (var sh in plan.shore)
        {
            float d = sh.Outside(p);
            if (d < PieceShade) most = Mathf.Max(most, 0.5f * Soft(1f - Mathf.Max(d, 0f) / PieceShade));
        }
        foreach (var t in plan.things)
        {
            if (t.inside || t.under) continue;
            float d = t.Past(p);
            if (d < ThingShade) most = Mathf.Max(most, 0.5f * Soft(1f - d / ThingShade));
        }
        return most;
    }

    public static float WallTop(HomeVillagePlan plan, Vector2 p)
    {
        float top = -Inside;
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            float d = h.Outside(p);
            if (d >= -0.05f && d <= EavesPast(h) + TopPast) top = Mathf.Max(top, h.floor + h.wall);
        }
        return top;
    }

    public static float Stained(HomeVillagePlan plan, Vector2 p)
    {
        foreach (var h in plan.huts)
            if (Walled(h) && h.Outside(p) < -0.02f) return Inside;
        float g = plan.Ground(p);
        return g < SeaLine ? -Inside : g;
    }

    public static List<Tuck> Tucked(HomeVillagePlan plan)
    {
        var list = new List<Tuck>();
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            float reach = h.Round ? h.Radius : Mathf.Max(h.wide, h.deep) * 0.5f;
            int n = Mathf.Max(8, Mathf.CeilToInt(2f * Mathf.PI * (reach + TuckTo) / TuckEvery));
            for (int k = 0; k < n; k++)
            {
                float turn = h.doorTo + 360f * k / n + 12f * U(plan, h.index, k, 1);
                if (Mathf.Abs(Mathf.DeltaAngle(turn, h.doorTo)) < TuckDoorTurn) continue;
                if (U01(plan, h.index, k, 2) > TuckShare) continue;
                var way = HomeVillageSite.Compass(turn);
                var at = Edge(h, way, Mathf.Lerp(TuckFrom, TuckTo, U01(plan, h.index, k, 3)));
                for (int tried = 1; tried < TuckTries && !Free(plan, h, at); tried++)
                    at = Edge(h, HomeVillageSite.Compass(turn + 10f * U(plan, h.index, k, 10 + tried)), Mathf.Lerp(TuckHug, TuckTo, U01(plan, h.index, k, 20 + tried) * (1f - tried / (float)TuckTries)));
                if (!Free(plan, h, at)) continue;
                var hugAt = Edge(h, HomeVillageSite.Compass(turn + 180f / n), Mathf.Lerp(TuckHug, TuckFrom, U01(plan, h.index, k, 30)));
                if (U01(plan, h.index, k, 31) < TuckHugShare && Free(plan, h, hugAt))
                    list.Add(new Tuck { at = hugAt, hut = h.index, kind = U01(plan, h.index, k, 32) < 0.7f ? TuckKind.Fern : TuckKind.Bush, size = Mathf.Lerp(0.35f, 0.7f, U01(plan, h.index, k, 33)), turn = 360f * U01(plan, h.index, k, 34) });
                bool back = Mathf.Abs(Mathf.DeltaAngle(turn, h.doorTo)) > 120f;
                float pick = U01(plan, h.index, k, 4);
                var kind = back ? (pick < 0.12f ? TuckKind.Screwpine : pick < 0.75f ? TuckKind.Fern : TuckKind.Bush) : pick < 0.4f ? TuckKind.Fern : pick < 0.75f ? TuckKind.Bush : TuckKind.Flowering;
                float size = Mathf.Lerp(0.45f, 1.1f, U01(plan, h.index, k, 5));
                if (kind == TuckKind.Screwpine) size = Mathf.Lerp(0.8f, 1.2f, U01(plan, h.index, k, 5));
                list.Add(new Tuck { at = at, hut = h.index, kind = kind, size = size, turn = 360f * U01(plan, h.index, k, 6) });
            }
        }
        return list;
    }

    static Vector2 Edge(HomeHut h, Vector2 way, float out_)
    {
        float lo = 0f, hi = Mathf.Max(h.wide, h.deep) + 2f;
        for (int k = 0; k < 24; k++)
        {
            float mid = (lo + hi) * 0.5f;
            if (h.Outside(h.at + way * mid) < out_) lo = mid;
            else hi = mid;
        }
        return h.at + way * lo;
    }

    public static bool Free(HomeVillagePlan plan, HomeHut mine, Vector2 at)
    {
        foreach (var h in plan.huts)
        {
            if (h.Outside(at) < 0.2f) return false;
            if ((at - h.Door).magnitude < TuckDoorClear || (at - h.DoorOut).magnitude < TuckDoorClear) return false;
            if (h.raise == HomeRaise.Stilts && HomeWay.Segment(at, h.Door, h.stepFoot) < 1f) return false;
        }
        foreach (var w in plan.ways)
            if (w.Distance(at) < w.wide * 0.5f + TuckWayClear) return false;
        foreach (var t in plan.things)
            if (!t.inside && t.Past(at) < TuckThingClear) return false;
        foreach (var p in plan.pieces)
            if (p.kind != HomePieceKind.WalkInHut && p.Outside(at) < TuckPieceClear) return false;
        foreach (var s in plan.shore)
            if (s.Outside(at) < TuckPieceClear) return false;
        foreach (var c in plan.clearings)
            if (c.hut < 0 && (at - c.at).magnitude < c.round) return false;
        foreach (var w in plan.site.washUp)
            if ((at - w).magnitude < HomeVillage.WashUpClear + 0.5f) return false;
        return plan.Ground(at) > SeaLine + 0.6f;
    }

    static float U01(HomeVillagePlan plan, int hut, int k, int salt) => Seeded.Unit(plan.site.seed * 977 + hut * 131 + salt, Salt + k);

    static float U(HomeVillagePlan plan, int hut, int k, int salt) => U01(plan, hut, k, salt) * 2f - 1f;
}
