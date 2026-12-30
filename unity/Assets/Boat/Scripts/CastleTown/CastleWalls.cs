using System.Collections.Generic;
using UnityEngine;

// The two great walls of the castle town (#1824): stretches with a walk under battlements, a round tower at every corner whose top the walk crosses, stairs up from inside, and the ditch's far side faced with stone. One can walk each from end to end.
public sealed partial class CastleWalls
{
    public const float Parapet = 1f, Merlon = 1.9f, WalkIn = 0.55f;

    static readonly Color32 Stone = new(158, 149, 131, 255), Dressed = new(186, 176, 155, 255), Roof = new(84, 84, 92, 255), Oak = new(104, 76, 50, 255);

    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastleWalls(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
    }

    public void Lay()
    {
        m.trim = Dressed;
        m.panels = plan.ground.High;
        var town = plan.recipe.town;
        var hold = plan.recipe.castle;
        m.step = 1;
        Round(plan.holdWall, hold.high, hold.thick, 5.2f, hold.ditch, true);
        m.step = 4;
        Round(plan.townWall, town.high, town.thick, 4.4f, town.ditch, false);
        for (int k = 0; k < 2; k++) WalkDoor(plan.WalkDoors[k], k == 0 ? plan.townWall.points[1] : plan.townWall.points[^2]);
        foreach (var gate in plan.gates)
        {
            m.step = (byte)(gate.ofCastle ? 1 : 4);
            new CastleGatehouse(plan, m, gate).Lay();
        }
        m.panels = null;
        m.step = 0;
    }

    void WalkDoor(Vector2 at, Vector2 toward)
    {
        var w = plan.townWall;
        float along = (toward - at).magnitude, whole = along / 0.78f, y = Mathf.Lerp(WalkHigh(plan, false, 0), WalkHigh(plan, false, toward == w.points[1] ? 1 : w.points.Length - 2), (whole * 0.22f - 4.9f) / (whole - 9.8f));
        m.Stand(at, y, toward - at);
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Wall(new Vector2(1.6f, 0f), new Vector2(-1.6f, 0f), -0.4f, 3.2f, 0.6f, new[] { new CastleHole(1.6f, 1.5f, 0.4f, 2.2f, CastleHoleFill.Open, true) });
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Gable(-1.7f, 1.7f, -0.4f, 0.4f, 3.2f, 1f, 0.1f, 0.12f, true);
    }

    public static float WalkHigh(CastlePlan plan, bool ofCastle, int corner)
    {
        var wall = ofCastle ? plan.holdWall : plan.townWall;
        Vector2 p = wall.points[corner];
        if (ofCastle) return plan.recipe.castle.ground + plan.recipe.castle.high;
        if (corner == 0 || corner == wall.points.Length - 1) return plan.recipe.castle.ground + plan.recipe.castle.high;
        float raw = 0f;
        for (int k = -1; k <= 1; k++)
        {
            Vector2 q = wall.points[Mathf.Clamp(corner + k, 0, wall.points.Length - 1)];
            raw += Inside(plan, wall, q) / 3f;
        }
        return Mathf.Max(raw, Inside(plan, wall, p) - 0.6f) + plan.recipe.town.high;
    }

    static float Inside(CastlePlan plan, CastleLine wall, Vector2 p)
    {
        Vector2 heart = Vector2.zero;
        foreach (Vector2 q in wall.points) heart += q / wall.points.Length;
        return plan.ground.High(p + (heart - p).normalized * 6f);
    }

    void Round(CastleLine wall, float high, float thick, float tower, float ditch, bool ofCastle)
    {
        for (int side = 0; side + 1 < wall.points.Length; side++)
        {
            float a = WalkHigh(plan, ofCastle, side), b = WalkHigh(plan, ofCastle, side + 1);
            Stretch(wall, side, a, b, thick, tower, ofCastle);
            if (!(ofCastle && (side == 0 || side == wall.points.Length - 2))) Facing(wall, side, thick * 0.5f + 1.2f + ditch, ofCastle);
        }
        for (int k = 0; k < wall.points.Length; k++)
        {
            if (!ofCastle && (k == 0 || k == wall.points.Length - 1)) continue;
            if (ofCastle && k == plan.recipe.castle.gate) continue;
            Tower(wall, k, WalkHigh(plan, ofCastle, k), tower, ofCastle);
        }
    }

    CastlePlan.Gate GateOn(CastleLine wall, int side, bool ofCastle)
    {
        foreach (var g in plan.gates)
            if (g.ofCastle == ofCastle && (ofCastle ? g.side == side || g.side == side + 1 : g.side == side)) return g;
        return null;
    }

    void Stretch(CastleLine wall, int side, float y0, float y1, float thick, float tower, bool ofCastle)
    {
        Vector2 a = wall.points[side], b = wall.points[side + 1], way = (b - a).normalized, outward = CastlePlan.Outward(wall, side);
        float length = (b - a).magnitude, from = tower * 0.72f, to = length - tower * 0.72f;
        var gate = GateOn(wall, side, ofCastle);
        if (!ofCastle && side == 0 || ofCastle && gate != null && gate.side == side) from = ofCastle ? CastleGatehouse.HalfBody : 0f;
        if (!ofCastle && side == wall.points.Length - 2 || ofCastle && gate != null && gate.side == side + 1) to = length - (ofCastle ? CastleGatehouse.HalfBody : 0f);
        if (gate == null || ofCastle)
        {
            Piece(a, way, outward, from, to, y0, y1, length, thick, tower);
            if (ofCastle ? side % 4 == 2 : side % 4 == 1) StairUp(wall, a, way, outward, y0, y1, length, thick);
            return;
        }
        float mid = Vector2.Dot(gate.at - a, way);
        Piece(a, way, outward, from, mid - CastleGatehouse.HalfBody, y0, y1, length, thick, tower);
        Piece(a, way, outward, mid + CastleGatehouse.HalfBody, to, y0, y1, length, thick, tower);
        StairUp(wall, a, way, outward, y0, y1, length, thick);
    }

    void Piece(Vector2 a, Vector2 way, Vector2 outward, float from, float to, float y0, float y1, float length, float thick, float tower)
    {
        if (to - from < 0.5f) return;
        float flat = tower + 0.5f, open0 = Mathf.Max(from, tower + 0.1f), open1 = Mathf.Min(to, length - tower - 0.1f);
        float Y(float u) => Mathf.Lerp(y0, y1, (u - flat) / (length - 2f * flat));
        Vector3 P(float u, float y, float n)
        {
            Vector2 p = a + way * u + outward * n;
            return new Vector3(p.x, y, p.y);
        }
        bool turned = way.x * outward.y - way.y * outward.x < 0f;
        void Face(Vector3 p, Vector3 q, Vector3 r, Vector3 s) => m.World(p, q, r, s, false, turned);
        int cuts = Mathf.Max(1, Mathf.CeilToInt((to - from) / 8f));
        float half = thick * 0.5f;
        for (int k = 0; k < cuts; k++)
        {
            float u = Mathf.Lerp(from, to, k / (float)cuts), v = Mathf.Lerp(from, to, (k + 1f) / cuts);
            float lowU = Mathf.Min(plan.ground.High(a + way * u + outward * (half + 4f)), plan.ground.High(a + way * u + outward * half)) - 0.8f, lowV = Mathf.Min(plan.ground.High(a + way * v + outward * (half + 4f)), plan.ground.High(a + way * v + outward * half)) - 0.8f;
            float inU = plan.ground.High(a + way * u - outward * (half + 0.4f)) - 1.2f, inV = plan.ground.High(a + way * v - outward * (half + 0.4f)) - 1.2f;
            m.Use(CastleStuff.Rubble, Stone);
            float footU = Mathf.Min(Y(u) - 3f, lowU + 4.5f), footV = Mathf.Min(Y(v) - 3f, lowV + 4.5f), bandU = Mathf.Max(footU, Y(u) - Damp), bandV = Mathf.Max(footV, Y(v) - Damp);
            Weathers(lowU, Y(u));
            Face(P(u, lowU, half + 1.1f), P(v, lowV, half + 1.1f), P(v, footV, half), P(u, footU, half));
            Face(P(u, footU, half), P(v, footV, half), P(v, bandV, half), P(u, bandU, half));
            Face(P(u, bandU, half), P(v, bandV, half), P(v, Y(v), half), P(u, Y(u), half));
            Weathers(inU, Y(u) + 1.2f);
            float midU = Mathf.Min(inU + 3.2f, Y(u) - 0.5f), midV = Mathf.Min(inV + 3.2f, Y(v) - 0.5f);
            Face(P(v, inV, -half), P(u, inU, -half), P(u, midU, -half), P(v, midV, -half));
            Face(P(v, midV, -half), P(u, midU, -half), P(u, Y(u), -half), P(v, Y(v), -half));
            m.wear = null;
            m.Use(CastleStuff.Flags, Dressed, CastleSeen.Wide);
            Face(P(u, Y(u), half), P(v, Y(v), half), P(v, Y(v), -half), P(u, Y(u), -half));
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
            Face(P(u, Y(u) - 0.55f, half), P(v, Y(v) - 0.55f, half), P(v, Y(v), half + 0.25f), P(u, Y(u), half + 0.25f));
            Holes(P, turned, u, v, x => Mathf.Lerp(footU, footV, (x - u) / (v - u)), Y, half);
        }
        int many = Mathf.Max(1, Mathf.RoundToInt((open1 - open0) / 2.3f));
        for (int k = 0; k < many; k++)
        {
            float u = Mathf.Lerp(open0, open1, (k + 0.5f) / many), y = Y(u), c = Mathf.Lerp(open0, open1, k / (float)many), d = Mathf.Lerp(open0, open1, (k + 1f) / many), low = Mathf.Min(Y(c), Y(d)) - 0.05f;
            m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
            Weathers(y - 9f, y + Parapet + 0.6f);
            Block(P, turned, c, d, low, y + Parapet, half - WalkIn, half + 0.25f);
            m.wear = null;
            m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
            Block(P, turned, u - 0.62f, u + 0.62f, y + Parapet - 0.1f, y + Merlon, half - WalkIn, half + 0.25f);
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
            Block(P, turned, u - 0.7f, u + 0.7f, y + Merlon, y + Merlon + 0.12f, half - WalkIn - 0.07f, half + 0.33f);
            if (k % 3 != 1) continue;
            Slit(P, turned, u, y - 4.6f, half);
        }
        if (Seeded.Unit(61, Mathf.RoundToInt(a.x), Mathf.RoundToInt(a.y)) < 0.45f) Ivy(P, turned, Mathf.Lerp(from, to, 0.25f + 0.5f * Seeded.Unit(62, Mathf.RoundToInt(a.x), Mathf.RoundToInt(a.y))), u => plan.ground.High(a + way * u + outward * (half + 1.3f)), Y, half);
        if (Seeded.Unit(63, Mathf.RoundToInt(a.x), Mathf.RoundToInt(a.y)) < 0.16f && open1 - open0 > 14f) Brattice(P, turned, Mathf.Lerp(open0, open1, 0.3f), Mathf.Lerp(open0, open1, 0.7f), Y, half);
    }

    void Block(System.Func<float, float, float, Vector3> p, bool turned, float u0, float u1, float y0, float y1, float n0, float n1)
    {
        void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => m.World(a, b, c, d, false, turned);
        Face(p(u0, y0, n1), p(u1, y0, n1), p(u1, y1, n1), p(u0, y1, n1));
        Face(p(u1, y0, n0), p(u0, y0, n0), p(u0, y1, n0), p(u1, y1, n0));
        Face(p(u0, y1, n1), p(u1, y1, n1), p(u1, y1, n0), p(u0, y1, n0));
        Face(p(u0, y0, n0), p(u0, y0, n1), p(u0, y1, n1), p(u0, y1, n0));
        Face(p(u1, y0, n1), p(u1, y0, n0), p(u1, y1, n0), p(u1, y1, n1));
    }

    void Tower(CastleLine wall, int corner, float y, float r, bool ofCastle)
    {
        Vector2 at = wall.points[corner], into = -(CastlePlan.Outward(wall, Mathf.Max(0, corner - 1)) + CastlePlan.Outward(wall, Mathf.Min(corner, wall.points.Length - 2))).normalized;
        float low = float.MaxValue;
        for (int k = 0; k < 12; k++) low = Mathf.Min(low, plan.ground.High(at + CastleMason.Round(r + 2f, k * 30f)));
        low = Mathf.Max(low - 1f, ofCastle ? plan.recipe.castle.ground - plan.recipe.castle.deep - 4f : -3f);
        m.Stand(at, 0f, -into);
        const int sides = 16;
        m.Use(CastleStuff.Rubble, Stone);
        float skirt = Mathf.Min(low + 5f, y - 2.5f), band = Mathf.Max(skirt, y - 0.7f - Damp);
        Weathers(low, y);
        m.Drum(0f, 0f, r + 1.3f, r, low, skirt, sides, 0f, false);
        m.Drum(0f, 0f, r, r, skirt, band, sides, 0f, false);
        m.Drum(0f, 0f, r, r, band, y - 0.7f, sides, 0f, false);
        m.wear = null;
        if (ofCastle && (corner == 0 || corner == wall.points.Length - 1)) Founded(r + 1.3f, low);
        m.Use(CastleStuff.Ashlar, Dressed);
        m.Drum(0f, 0f, r, r + 0.35f, y - 0.7f, y, sides, 0f, false);
        m.Use(CastleStuff.Flags, Dressed, CastleSeen.Wide);
        m.Drum(0f, 0f, r + 0.3f, r + 0.3f, y - 0.05f, y, sides);
        for (int k = 0; k < sides; k++)
        {
            float mid = (k + 0.5f) * 360f / sides;
            Vector2 p = at + Turned(CastleMason.Round(r - 0.2f, mid));
            if (CrossedByWalk(wall, corner, p)) continue;
            m.Use(CastleStuff.Rubble, Stone);
            m.Slice(0f, 0f, r - 0.35f, r + 0.35f, k * 360f / sides, (k + 1f) * 360f / sides, y, y + Parapet, CastleMason.Side.Under);
            m.seen = CastleSeen.Wide;
            m.Slice(0f, 0f, r - 0.35f, r + 0.35f, k * 360f / sides + 5f, (k + 1f) * 360f / sides - 5f, y + Parapet, y + Merlon, CastleMason.Side.Under);
        }
        for (int k = 1; k < sides; k += 3)
            for (float h = y - 4.8f; h > low + 5.5f; h -= 4.2f) RoundSlit(r, (k + (int)(h * 0.5f) % 3) * 360f / sides + 11f, h);
        bool boards = ofCastle ? corner % 4 == 2 : corner % 3 == 0;
        if (boards) Hoarding(r, y, p => CrossedByWalk(wall, corner, at + Turned(p)));
        if (Seeded.Unit(64, corner, ofCastle ? 1 : 0) < 0.3f) TowerIvy(r, low, y, 200f + 90f * Seeded.Unit(65, corner));
        if (boards || (ofCastle ? corner % 2 == 0 : corner % 3 != 2)) Hat(boards ? r + 1.25f : r, y, r);
    }

    void Founded(float r, float low)
    {
        const int Steps = 5;
        for (int k = 0; k < Steps; k++)
        {
            float wide = r * (1f - 0.13f * k), next = r * (1f - 0.13f * (k + 1)), top = low - 2.1f * k;
            m.Drum(0f, 0f, next, wide - 0.12f, top - 2.1f, top - 0.35f, 16, 0f, false);
            m.Drum(0f, 0f, wide, wide, top - 0.35f, top + 0.02f, 16, 0f, false, true);
        }
    }

    Vector2 Turned(Vector2 p) => m.OnGround(p.x, p.y) - m.OnGround(0f, 0f);

    bool CrossedByWalk(CastleLine wall, int corner, Vector2 p)
    {
        foreach (int other in new[] { corner - 1, corner + 1 })
        {
            if (other < 0 || other >= wall.points.Length) continue;
            Vector2 at = wall.points[corner], way = (wall.points[other] - at).normalized, by = p - at;
            if (Vector2.Dot(by, way) > 0f && Mathf.Abs(way.x * by.y - way.y * by.x) < 2.15f) return true;
        }
        return false;
    }

    void Hat(float r, float y, float stands)
    {
        for (int k = 0; k < 8; k++)
        {
            Vector2 at = CastleMason.Round(stands, k * 45f + 11f);
            m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
            m.Cube(at.x, y + Parapet, at.y, 0.24f, 2.3f, 0.24f, CastleMason.Side.Under);
        }
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(0f, 0f, r + 0.95f, r * 0.62f, y + 3.1f, y + 5.4f, 16, 0f, false);
        m.Drum(0f, 0f, r * 0.62f, 0.12f, y + 5.4f, y + 10.4f, 16, 0f, false);
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        m.Drum(0f, 0f, r + 0.95f, r + 0.9f, y + 3.08f, y + 3.1f, 16, 0f, false, true);
        m.solid = false;
        m.Use(CastleStuff.Iron, new Color32(60, 58, 54, 255), CastleSeen.Close);
        m.Drum(0f, 0f, 0.06f, 0.04f, y + 10.2f, y + 13f, 5);
        m.Use(CastleStuff.Cloth, new Color32(150, 38, 34, 255), CastleSeen.Wide);
        Pennant(y + 11.9f, y + 12.9f, 2.4f);
        m.solid = true;
    }

    void StairUp(CastleLine wall, Vector2 a, Vector2 way, Vector2 outward, float y0, float y1, float length, float thick)
    {
        const float wide = 1.7f, run = 0.3f;
        bool turned = way.x * outward.y - way.y * outward.x < 0f;
        float mid = length * 0.5f, end = -1f, half = thick * 0.5f;
        bool gate = false;
        foreach (var g in plan.gates) gate |= !g.ofCastle && wall == plan.townWall && Mathf.Abs(Vector2.Dot(g.at - a, way) - mid) < 2f && Mathf.Abs(Vector2.Dot(g.at - a, outward)) < 2f;
        float topAt = gate ? mid + CastleGatehouse.HalfBody + 1.2f : mid - 5f, top = Mathf.Lerp(y0, y1, (topAt - 4.9f) / (length - 9.8f));
        for (float u = topAt + 1.4f; u < length + 14f; u += run)
        {
            float y = top - (u - topAt - 1.4f) / run * 0.2f;
            if (y > plan.ground.High(a + way * u - outward * (half + wide * 0.5f)) + 0.1f) continue;
            end = u;
            break;
        }
        if (end < 0f) return;
        Vector3 P(float u, float y, float n)
        {
            Vector2 p = a + way * u + outward * n;
            return new Vector3(p.x, y, p.y);
        }
        float Ground(float u) => plan.ground.High(a + way * u - outward * (half + wide * 0.5f)) - 1.2f;
        m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
        Block(P, turned, topAt - 0.2f, topAt + 1.4f, Ground(topAt), top, -half - wide, -half + 0.05f);
        for (float u = topAt + 1.4f; u < end; u += run)
        {
            float y = top - (u - topAt - 1.4f) / run * 0.2f - 0.2f;
            Block(P, turned, u, u + run, Mathf.Min(Ground(u), y - 0.3f), y, -half - wide, -half + 0.05f);
        }
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        for (float u = topAt; u < end; u += 1.8f)
        {
            float y = Mathf.Min(top, top - (u - topAt - 1.4f) / run * 0.2f);
            Block(P, turned, u - 0.05f, u + 0.05f, y - 0.1f, y + 1f, -half - wide, -half - wide + 0.1f);
        }
        m.Set(CastleMason.Flat);
        m.Beam(P(topAt, top + 1f, -half - wide + 0.05f), P(topAt + 1.4f, top + 1f, -half - wide + 0.05f), 0.08f, 0.08f);
        m.Beam(P(topAt + 1.4f, top + 1f, -half - wide + 0.05f), P(end, top - (end - topAt - 1.4f) / run * 0.2f + 1f, -half - wide + 0.05f), 0.08f, 0.08f);
    }

    void Facing(CastleLine wall, int side, float out_, bool ofCastle)
    {
        Vector2 a = wall.points[side], b = wall.points[side + 1], way = (b - a).normalized, outward = CastlePlan.Outward(wall, side);
        float length = (b - a).magnitude;
        Vector2 Corner(int k, Vector2 at)
        {
            int other = k == 0 ? side - 1 : side + 1;
            if (other < 0 || other >= wall.points.Length - 1) return at + outward * out_;
            Vector2 n = (outward + CastlePlan.Outward(wall, other)).normalized;
            return at + n * (out_ / Mathf.Max(0.5f, Vector2.Dot(n, outward)));
        }
        Vector2 p = Corner(0, a), q = Corner(1, b);
        bool turned = way.x * outward.y - way.y * outward.x > 0f;
        int cuts = Mathf.Max(1, Mathf.CeilToInt(length / 4f));
        for (int k = 0; k < cuts; k++)
        {
            Vector2 u = Vector2.Lerp(p, q, k / (float)cuts), v = Vector2.Lerp(p, q, (k + 1f) / cuts);
            if (plan.land.stream.Off((u + v) * 0.5f) < 5f || ofCastle && Under(u)) continue;
            float topU = Bank(u, way, outward), topV = Bank(v, way, outward), lowU = plan.ground.High(u - outward * 2.6f) - 0.6f, lowV = plan.ground.High(v - outward * 2.6f) - 0.6f;
            if (topU - lowU < 1.2f || topV - lowV < 1.2f) continue;
            Vector3 L(Vector2 at, float n, float y) => new(at.x + outward.x * n, y, at.y + outward.y * n);
            m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
            m.World(L(u, -0.7f, lowU), L(v, -0.7f, lowV), L(v, -0.2f, topV), L(u, -0.2f, topU), false, turned);
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
            m.World(L(u, -0.25f, topU), L(v, -0.25f, topV), L(v, 2.6f, topV - 0.1f), L(u, 2.6f, topU - 0.1f), false, turned);
        }
    }

    float Bank(Vector2 p, Vector2 way, Vector2 outward) => (plan.ground.High(p + outward * 3.4f) * 2f + plan.ground.High(p + outward * 3.4f + way * 4f) + plan.ground.High(p + outward * 3.4f - way * 4f)) * 0.25f + 0.12f;

    bool Under(Vector2 p) => plan.townWall.Off(p) < 1.4f;
}
