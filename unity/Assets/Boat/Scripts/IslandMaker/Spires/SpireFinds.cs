using System;
using UnityEngine;

// What one finds on an island of spires (brief 427), laid as a settlement plan of pieces like any small place, in metres round the island's middle: a rag on a stick and an old fire ring at the landing; on the saddle a flat stone one can sit on, an arrow and three strokes cut in it by somebody, pointing the way the next island lies; on a small one a stone tied with a rag at the end of the way, behind the highest needle; on a middle one the rope that hangs down a needle and over to the next, and there a nest with a spar in it that no tree here grew; both are climbed (SpireClimb), and from the nest one sees an arrow of pale stones that points to the island with the city. The great one has its city, of which the sea shows one lamp.
public static class SpireFinds
{
    public const string Fire = "an old fire ring", Pointer = "the stone that points", Rope = "the rope between two needles", Nest = "the nest with the spar", Tied = "a stone tied with a rag", Perch = "the perch on the needle", Arrow = "the arrow of pale stones";
    public const float SlabLong = 1.5f, SlabWide = 0.85f, SlabHigh = 0.46f, RopeThick = 0.05f, NestWide = 2.1f, SparLong = 9.5f, ClearRound = 9f, GapHalf = 5f, GapWidens = 0.1f, GapLongest = 190f, Crowns = 22f, LampOver = 2.6f, LampClear = 4000f;
    static readonly string[] Rags = { CityLooks.FlameDeep, CityLooks.Linen, CityLooks.FlaxBlue };

    public static Vector2 StoneAt(SpireIsle isle)
    {
        var way = isle.way;
        Vector2 saddle = new(way.Saddle.x, way.Saddle.z), best = saddle;
        float most = float.MinValue;
        for (int k = 0; k < 32; k++)
        {
            var at = saddle + IslandShape.Compass(11.25f * k) * (way.half + 0.7f * SpireWay.Terrace);
            if (!SpireWay.Clear(isle, at, 2f) || !way.Nearest(at, out float off, out _)) continue;
            float worth = off - 0.5f * Mathf.Abs(isle.Land(at) - way.Saddle.y);
            if (worth > most) (most, best) = (worth, at);
        }
        return best;
    }

    public static Vector3 EyeAt(SpireIsle isle)
    {
        var at = StoneAt(isle);
        return new Vector3(at.x, isle.Land(at) + 1.65f, at.y);
    }

    public static bool Open(SpireIsle isle, Vector3 eye, Vector2 way, float rises)
    {
        for (float d = 1.5f; d < 2.2f * isle.half; d += Mathf.Clamp(0.5f * d, 1f, Mathf.Max(3f, d * 0.02f)))
        {
            var p = new Vector2(eye.x, eye.z) + way * d;
            if (Mathf.Abs(p.x) > isle.half || Mathf.Abs(p.y) > isle.half) return true;
            float line = eye.y + rises * d;
            if (isle.Land(p) > line || isle.Rock(new Vector3(p.x, line, p.y)) > 0f) return false;
        }
        return true;
    }

    static System.Collections.Generic.IEnumerable<(Vector2 at, float reach)> Gap(SpireIsle isle, Vector2 from, Vector2 way, float falls)
    {
        float eye = isle.Land(from) + 1.65f;
        for (float d = 4f; d < GapLongest; d += 5f)
            if (isle.Land(from + way * d) + Crowns > eye - 1f - falls * d) yield return (from + way * d, GapHalf + GapWidens * d);
    }

    public static System.Collections.Generic.IEnumerable<(Vector2 at, float reach)> Felled(SpireIsle isle, float toward)
    {
        var stone = StoneAt(isle);
        yield return (stone, ClearRound);
        yield return (Flat(isle.way.Top), ClearRound);
        if (isle.rope != null)
            for (float s = 0f; s < 1f; s += 0.2f) yield return (Vector2.Lerp(Flat(isle.way.Top), Flat(isle.rope.far), s), ClearRound + 3f);
        foreach (var f in Gap(isle, stone, IslandShape.Compass(toward), 0f)) yield return f;
        if (isle.climb?.arrow is { } laid)
        {
            yield return (laid, SpireClimb.ArrowClear);
            var nest = isle.climb.nest;
            var toArrow = laid - Flat(nest);
            for (float s = 0.05f; s < 1f; s += 0.08f)
                if (isle.Land(Flat(nest) + toArrow * s) + Crowns > Mathf.Lerp(nest.y, isle.Land(laid), s)) yield return (Flat(nest) + toArrow * s, Mathf.Lerp(5f, SpireClimb.ArrowClear, s));
        }
        if (isle.way.browAt < 0) yield break;
        var brow = isle.way.Brow(isle);
        var down = isle.RaftLies - brow;
        yield return (brow, 4f);
        foreach (var f in Gap(isle, brow, down.normalized, isle.Land(brow) / down.magnitude)) yield return f;
    }

    public static SettlementPlan Of(SpireIsle isle, float toward, Func<Vector2, float> height, float city = 0f)
    {
        var plan = new SettlementPlan("spires-" + isle.seed);
        int seed = isle.seed % 1000;
        string rag = Rags[seed % Rags.Length];
        void Piece(string type, Vector2 at, Action<KitRecipe, Func<float, float, float, Vector3>> lay)
        {
            var r = new KitRecipe("plain", type, BuildingRole.Street, true, 1f, 1f, plan.pieces.Count + 5);
            plan.pieces.Add((r, new Vector3(at.x, 0f, at.y), 0f));
            lay(r, (x, z, up) => new Vector3(x - at.x, height(new Vector2(x, z)) + up, z - at.y));
        }
        var way = isle.way;
        Vector2 start = Flat(way.line[4]), ahead = (Flat(way.line[6]) - start).normalized, ring = isle.landing + new Vector2(ahead.y, -ahead.x) * 7f + ahead * 5f, stone = StoneAt(isle), end = Flat(way.Top);
        Piece(TrailPieces.Start, start, (r, on) => TrailPieces.Sign(r, on, start, Bearing(ahead), seed, rag));
        Piece(Fire, ring, (r, on) => TrailPieces.WorthAStop(r, on, ring, 0, seed, rag));
        Piece(Pointer, stone, (r, on) => Stone(r, on, stone, toward, seed));
        if (isle.rope == null)
        {
            Piece(Tied, end, (r, on) => TrailPieces.WorthAStop(r, on, end, 1, seed, rag));
            return plan;
        }
        var rope = isle.rope;
        var climb = isle.climb;
        Vector2 out_ = rope.Flat.normalized;
        Piece(Rope, end, (r, _) => Hanging(r, climb, new Vector3(end.x, 0f, end.y), seed));
        Piece(Perch, Flat(climb.perch), (r, _) => PerchLaid(r, new Vector3(0f, climb.perch.y, 0f), new Vector3(out_.x, 0f, out_.y), seed));
        plan.decks.Add((new[] { Flat(climb.perch) - out_ * SpireClimb.PerchHalf, Flat(climb.perch) + out_ * SpireClimb.PerchHalf }, SpireClimb.PerchHalf, new[] { climb.perch.y, climb.perch.y }));
        plan.decks.Add((new[] { Flat(climb.nest) - out_ * SpireClimb.NestHalf, Flat(climb.nest) + out_ * SpireClimb.NestHalf }, SpireClimb.NestHalf, new[] { climb.nest.y, climb.nest.y }));
        if (climb.arrow is { } laid) Piece(Arrow, laid, (r, on) => ArrowLaid(r, on, laid, city, seed));
        Piece(Nest, Flat(rope.far), (r, _) => NestLaid(r, new Vector3(0f, rope.far.y, 0f), Bearing(-rope.Flat), seed));
        return plan;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static float Bearing(Vector2 way) => Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);

    static void Stone(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, float toward, int seed)
    {
        r.Begin(KitPart.Tub, CityLooks.Damp);
        Vector3 way = HomeParts.Way(toward), side = HomeParts.Way(toward + 90f), middle = on(at.x, at.y, 0f);
        const int round = 15;
        new Grown(r).Sheet(round, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / round, uneven = 0.86f + 0.24f * HomeParts.U(seed, i % round, 9371), out_ = j switch { 0 => 1.16f, 1 => 1.12f, 2 => 1.04f, 3 => 0.95f, 4 => 0.55f, _ => 0f } * uneven, up = j switch { 0 => -0.7f, 1 => 0.12f, 2 => SlabHigh - 0.1f, _ => SlabHigh };
            return middle + side * (Mathf.Sin(a) * SlabWide * 1.2f * out_) + way * (Mathf.Cos(a) * SlabLong * 1.12f * out_) + Vector3.up * up;
        }, (_, _) => CityLooks.Damp, true);
        HomeParts.Stone(r, middle - way * SlabLong + side * 0.3f + Vector3.up * 0.1f, new Vector3(0.7f, 0.28f, 0.5f), toward + 20f, seed + 3, CityLooks.Damp);
        HomeParts.Stone(r, middle + way * (0.7f * SlabLong) - side * SlabWide + Vector3.up * 0.06f, new Vector3(0.42f, 0.24f, 0.6f), toward - 12f, seed + 4, CityLooks.Damp);
        float top = middle.y + SlabHigh + 0.004f;
        Vector3 P(float s, float a) => new(middle.x + side.x * s + way.x * a, top, middle.z + side.z * s + way.z * a);
        void Cut(Vector3 a, Vector3 b, float wide) => r.Add(SolidShape.Box, CityLooks.DarkWood, 0.5f * (a + b), new Vector3(wide, 0.012f, (b - a).magnitude), Quaternion.LookRotation(b - a, Vector3.up));
        Cut(P(0f, -0.95f), P(0f, 1.15f), 0.11f);
        foreach (float s in new[] { -1f, 1f }) Cut(P(0.03f * s, 1.17f), P(0.46f * s, 0.66f), 0.1f);
        for (int k = 0; k < 3; k++) Cut(P(0.28f + 0.13f * k, -1f), P(0.3f + 0.13f * k, -0.62f), 0.05f);
        r.Rest(new Vector3(middle.x, middle.y + SlabHigh, middle.z), toward, RestPose.Seat, 2);
        float up = 0f;
        for (int k = 0; k < 5; k++)
        {
            float wide = 0.4f - 0.06f * k, thick = 0.15f - 0.018f * k;
            HomeParts.Stone(r, middle - side * (SlabWide + 0.6f) - way * 0.9f + Vector3.up * (up + thick), new Vector3(wide, thick, wide * 0.85f), 50f * k + seed, seed + 31 + k, k == 4 ? CityLooks.OldCoral : CityLooks.Damp);
            up += thick * 1.72f;
        }
    }

    static void Hanging(KitRecipe r, SpireClimb climb, Vector3 from, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.OldRope);
        var g = new Grown(r);
        const int parts = 40;
        var over = new Vector3[parts + 1];
        for (int k = 0; k <= parts; k++) over[k] = climb.over.On(climb.over.Length * k / parts) - from;
        g.Tube(over, _ => RopeThick, 6, (_, _) => CityLooks.OldRope);
        Vector3 head = climb.over.foot - from, foot = climb.up.foot - from + Vector3.up * 0.25f, lip = climb.up.head - from + Vector3.up * 0.1f;
        var down = new Vector3[17];
        for (int k = 0; k <= 16; k++) down[k] = Vector3.Lerp(lip, foot, k / 16f) + climb.up.Side * (0.05f * Mathf.Sin(5f * k + seed));
        g.Tube(down, _ => RopeThick * 0.8f, 6, (_, _) => CityLooks.OldRope);
        for (float d = 1f; d < climb.up.Length - 0.5f; d += 1.4f) HomeParts.Ball(r, CityLooks.OldRope, Vector3.Lerp(foot, lip, d / climb.up.Length), new Vector3(0.17f, 0.15f, 0.17f));
        HomeParts.Bar(r, CityLooks.OldRope, lip, head, RopeThick * 1.6f);
    }

    static void PerchLaid(KitRecipe r, Vector3 top, Vector3 away, int seed)
    {
        r.Begin(KitPart.Plank, CityLooks.Drift);
        var side = new Vector3(away.z, 0f, -away.x);
        var turn = Quaternion.LookRotation(away, Vector3.up);
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Box, k % 2 == 0 ? CityLooks.Drift : CityLooks.HullBleached, top + side * (-0.84f + 0.336f * k) + Vector3.down * 0.035f + away * (0.08f * (HomeParts.U(seed, k, 9381) - 0.5f)), new Vector3(0.31f, 0.07f, 2f * SpireClimb.PerchHalf), turn);
        foreach (float s in new[] { -0.7f, 0.7f })
        {
            HomeParts.Bar(r, CityLooks.GreyLog, top + side * s - away * 2.6f + Vector3.down * 0.16f, top + side * s + away * 0.95f + Vector3.down * 0.16f, 0.18f);
            HomeParts.Bar(r, CityLooks.GreyLog, top + side * s - away * 1.7f + Vector3.down * 2.2f, top + side * s + away * 0.8f + Vector3.down * 0.2f, 0.14f);
        }
        HomeParts.Bar(r, CityLooks.GreyLog, top + away * 0.05f + Vector3.up * (ClimbLine.HangsUnder + 0.1f) - away * 2.4f, top + away * 0.1f + Vector3.up * ClimbLine.HangsUnder, 0.2f);
    }

    static void ArrowLaid(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, float toward, int seed)
    {
        r.Begin(KitPart.Tub, CityLooks.Coral);
        Vector2 way = IslandShape.Compass(toward), side = new(way.y, -way.x);
        void Laid(Vector2 a, Vector2 b, int salt)
        {
            int n = Mathf.CeilToInt((b - a).magnitude / 0.62f);
            for (int k = 0; k <= n; k++)
            {
                var p = at + Vector2.Lerp(a, b, k / (float)n) + 0.16f * new Vector2(HomeParts.U(seed, k, salt) - 0.5f, HomeParts.U(seed, k, salt + 1) - 0.5f);
                HomeParts.Stone(r, on(p.x, p.y, 0.1f), new Vector3(0.5f, 0.3f, 0.44f), 70f * k, seed + k + salt, k % 4 == 0 ? CityLooks.OldCoral : CityLooks.Coral);
            }
        }
        float half = 0.5f * SpireClimb.ArrowLong;
        foreach (float s in new[] { -0.45f, 0.45f }) Laid(way * -half + side * s, way * (half - 0.8f) + side * s, 9385);
        foreach (float s in new[] { -1f, 1f }) Laid(way * half, way * (half - 5.5f) + side * (5f * s), 9387);
    }

    static void NestLaid(KitRecipe r, Vector3 top, float faces, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.GreyLog);
        float U(int k, int salt) => HomeParts.U(seed, k, 9400 + salt);
        for (int k = 0; k < 74; k++)
        {
            float ring = 360f * k / 74f + 14f * U(k, 1), layer = k % 4 * 0.24f, wide = NestWide * (0.72f + 0.1f * (k % 4)) * (0.92f + 0.16f * U(k, 2));
            Vector3 out_ = HomeParts.Way(ring), along = HomeParts.Way(ring + 90f + 34f * (U(k, 3) - 0.5f)), middle = top + out_ * wide + Vector3.up * (layer - 0.75f + 0.12f * U(k, 4));
            float half = 0.7f + 0.75f * U(k, 5);
            HomeParts.Bar(r, k % 3 == 0 ? CityLooks.Drift : k % 3 == 1 ? CityLooks.GreyLog : CityLooks.TreeBark, middle - along * half + Vector3.up * (0.2f * (U(k, 6) - 0.6f)), middle + along * half + Vector3.up * (0.24f * (U(k, 7) - 0.4f)), 0.06f + 0.06f * U(k, 8));
        }
        for (int k = 0; k < 16; k++)
        {
            Vector3 out_ = HomeParts.Way(22.5f * k), foot = top + out_ * 0.4f + Vector3.down * (1.5f + 0.6f * U(k, 9));
            HomeParts.Bar(r, CityLooks.GreyLog, foot, top + out_ * (NestWide * 0.95f) + Vector3.down * 0.35f, 0.11f);
        }
        r.Add(SolidShape.Round, CityLooks.HomeStraw, top + Vector3.down * 0.42f, new Vector3(NestWide * 1.5f, 0.3f, NestWide * 1.5f), Quaternion.identity);
        Vector3 way = HomeParts.Way(faces + 28f), butt = top - way * (SparLong * 0.36f) + Vector3.up * 0.05f, tip = top + way * (SparLong * 0.64f) + Vector3.up * 2.1f;
        HomeParts.Bar(r, CityLooks.HullBleached, butt, tip, 0.3f);
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, CityLooks.OldRed, Vector3.Lerp(butt, tip, 0.8f + 0.035f * k), new Vector3(0.34f, 0.07f, 0.34f), Quaternion.FromToRotation(Vector3.up, tip - butt));
        HomeParts.Bar(r, CityLooks.GreyLog, top - HomeParts.Way(faces + 180f) * 0.8f + Vector3.down * 1.4f, top - HomeParts.Way(faces + 180f) * 0.55f + Vector3.up * (ClimbLine.HangsUnder + 0.1f), 0.16f);
        TrailPieces.Cloth(new Grown(r), Vector3.Lerp(butt, tip, 0.93f), HomeParts.Way(faces + 100f), 1.7f, 0.5f, CityLooks.OldSail, seed);
    }

    static int OpenSides(SpireIsle isle, Vector3 at)
    {
        int open = 0;
        for (int k = 0; k < 24; k++)
            if (Open(isle, at, IslandShape.Compass(15f * k), -at.y / (isle.half + LampClear))) open += k is > 9 and < 15 ? 2 : 1;
        return open;
    }

    public static Vector3? LampAt(SpireIsle isle)
    {
        if (!isle.Great) return null;
        Vector3? best = null;
        int most = 0;
        foreach (var w in PeakWays.All)
            foreach (var p in w.line)
            {
                var at = p + Vector3.up * LampOver - new Vector3(SpireIsle.TownHalf, -SpireIsle.TownHigh, SpireIsle.TownHalf);
                int open = OpenSides(isle, at);
                if (open > most) (most, best) = (open, at);
            }
        return best;
    }
}
