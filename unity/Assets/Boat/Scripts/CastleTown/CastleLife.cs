using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the castle town's life leaves about (#1824): stalls in the market, lamps along the streets, washing over the alleys, woodpiles and gardens behind the houses, people at the side of every way, hay in the fields, and at the forest's edge stumps, a sawpit and the charcoal burners' mounds.
public sealed class CastleLife
{
    static readonly Color32[] Awnings = { new(158, 60, 46, 255), new(66, 90, 124, 255), new(106, 120, 74, 255), new(190, 142, 64, 255) };
    static readonly Color32[] Wares = { new(178, 60, 44, 255), new(200, 150, 70, 255), new(112, 132, 62, 255), new(206, 188, 150, 255), new(142, 108, 80, 255) };

    readonly CastlePlan plan;
    readonly CastleMason m;
    readonly CastleThings things;
    readonly CastleFolk folk;

    public CastleLife(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
        things = new CastleThings(plan, mason);
        folk = new CastleFolk(plan, mason);
    }

    public void Lay()
    {
        m.step = 3;
        Market();
        Streets();
        Alleys();
        Yards();
        Guards();
        m.step = 5;
        Fields();
        Forest();
    }

    bool Free(Vector2 p, float room)
    {
        foreach (var plot in plan.plots)
            if (plot.Holds(p, room)) return false;
        return plan.land.stream.Off(p) > 3.4f && plan.townWall.Off(p) > 3.4f;
    }

    void Market()
    {
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 2; j++)
                if (i + j > 0) Stall(new Vector2(150f + i * 9.4f, 1.6f - j * 7.4f - i * 0.25f), j == 0 ? 0f : 180f, i * 2 + j);
        things.At(148f, 24.4f);
        things.Well();
        things.At(194f, 24.5f, 60f);
        things.Cart(true);
        Cross(new Vector2(111f, -11.4f));
        things.At(93.5f, -88f);
        things.Well();
        foreach (var (x, z, t) in new[] { (74f, -97.4f, 0f), (80f, -97.6f, 0f), (140.5f, 9f, 90f) })
        {
            things.At(x, z, t);
            things.Bench();
        }
    }

    void Cross(Vector2 at)
    {
        things.At(at.x, at.y);
        m.Use(CastleStuff.Ashlar, CastleThings.Quarried, CastleSeen.Wide);
        for (int k = 0; k < 3; k++) m.Drum(0f, 0f, 1.7f - k * 0.45f, 1.7f - k * 0.45f, -0.4f, 0.26f * (k + 1f), 8, 22.5f);
        m.Drum(0f, 0f, 0.24f, 0.16f, 0.78f, 4.2f, 8, 22.5f, false);
        m.Drum(0f, 0f, 0.16f, 0.4f, 4.2f, 4.6f, 8, 22.5f, true);
        m.Cube(0f, 4.6f, 0f, 0.24f, 1.2f, 0.24f);
        m.Cube(0f, 5.1f, 0f, 0.8f, 0.24f, 0.24f);
    }

    void Stall(Vector2 at, float turn, int seed)
    {
        things.At(at.x, at.y, turn);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
        foreach (var (x, z, h) in new[] { (-1.7f, -0.9f, 2.7f), (1.7f, -0.9f, 2.7f), (-1.7f, 1f, 2.15f), (1.7f, 1f, 2.15f) }) m.Cube(x, -0.1f, z, 0.1f, h, 0.1f);
        m.Use(CastleStuff.Planks, CastleThings.Pale, CastleSeen.Close);
        m.Box(-1.7f, 1.7f, 0.82f, 0.9f, -0.2f, 0.95f);
        m.Box(-1.65f, 1.65f, 0f, 0.82f, 0.82f, 0.88f, CastleMason.Side.Under | CastleMason.Side.Top);
        m.solid = false;
        for (int k = 0; k < 7; k++)
        {
            m.Use(CastleStuff.Cloth, k % 2 == 0 ? Awnings[seed % 4] : new Color32(228, 218, 196, 255), CastleSeen.Wide);
            float x = -1.9f + k * 3.8f / 7f, y = x + 3.8f / 7f;
            m.Quad(new Vector3(x, 2.05f, 1.45f), new Vector3(x, 2.72f, -1.1f), new Vector3(y, 2.72f, -1.1f), new Vector3(y, 2.05f, 1.45f));
            m.Quad(new Vector3(x, 1.8f, 1.46f), new Vector3(x, 2.05f, 1.45f), new Vector3(y, 2.05f, 1.45f), new Vector3(y, 1.8f, 1.46f));
        }
        for (int k = 0; k < 8; k++)
        {
            var ware = Wares[(seed + k / 2) % 5];
            float x = -1.45f + k * 0.41f;
            m.Use(CastleStuff.Straw, new Color32(170, 136, 88, 255), CastleSeen.Close);
            m.Drum(x, 0.38f, 0.15f, 0.19f, 0.9f, 1.02f, 6, 0f, false);
            m.Use(CastleStuff.Leaf, ware, CastleSeen.Close);
            m.Drum(x, 0.38f, 0.18f, 0.06f, 1f, 1.12f, 6);
        }
        m.solid = true;
        things.Barrel(-2.3f, -0.4f);
        folk.One(at + new Vector2(0f, turn > 90f ? 0.8f : -0.8f), turn);
        if (seed % 3 != 1) folk.One(at + new Vector2(0.7f * (seed % 2 * 2 - 1), turn > 90f ? -1.7f : 1.7f), turn + 180f);
    }

    void Streets()
    {
        int n = 0;
        foreach (var w in plan.ways.Where(w => !w.alley && !w.track))
            for (float t = 9f; t < w.line.Length - 6f; t += 11f) Kerb(w, t, n++);
    }

    void Kerb(CastlePlan.Way w, float t, int n)
    {
        int side = n++ % 2 * 2 - 1;
        Vector2 way = w.line.WayAbout(t, 3f), out_ = CastleLine.Left(way) * side, p = w.line.At(t) + out_ * (w.half - 0.1f);
        float turn = Mathf.Atan2(-out_.x, -out_.y) * Mathf.Rad2Deg;
        bool gate = plan.gates.Any(g => (g.at - p).magnitude < 15f), square = plan.squares.Any(s => CastleLine.Holds(s.ring, p));
        if (gate || square) return;
        if (n % 3 == 0 && Free(p, 0.25f))
        {
            things.At(p.x, p.y, turn);
            things.Lamp();
        }
        Vector2 q = w.line.At(t + 4f) + CastleLine.Left(w.line.WayAbout(t + 4f, 3f)) * side * (w.half - 0.7f);
        if (n % 5 < (w.main ? 4 : 2) && Free(q, 0.3f))
        {
            folk.One(q, turn + 70f * Seeded.Unit(3, n) - 20f);
            if (n % 4 == 0) folk.One(q + way * 0.95f, turn - 80f);
        }
        Vector2 r = w.line.At(t + 7f) + CastleLine.Left(w.line.WayAbout(t + 7f, 3f)) * side * (w.half + 0.15f);
        if (n % 4 == 1 && Free(r, 0.4f))
        {
            things.At(r.x, r.y, turn);
            if (n % 8 == 1) things.Bench();
            else things.Barrel();
        }
    }

    void Alleys()
    {
        int n = 0;
        foreach (var w in plan.ways.Where(w => w.alley))
            for (float t = 4f; t < w.line.Length - 3f; t += 4.6f) Behind(w, t, ++n);
    }

    void Behind(CastlePlan.Way w, float t, int n)
    {
        Vector2 at = w.line.At(t), out_ = CastleLine.Left(w.line.WayAbout(t, 2f));
        if (Hit(at, out_, 5.4f) is { } l && Hit(at, -out_, 5.4f) is { } r && l + r > 2f)
        {
            float y = plan.ground.High(at) + 3.5f + 0.8f * Seeded.Unit(4, n);
            Vector2 a = at + out_ * l, b = at - out_ * r;
            if (l + r < 5.6f && n % 3 == 0 && !w.line.points.Any(q => plan.plots.Any(p => p.passage != null && p.Holds(q) && (q - at).magnitude < 7f))) Across(a, b);
            else things.Washing(new Vector3(a.x, y, a.y), new Vector3(b.x, y - 0.1f, b.y), n);
        }
        for (int side = -1; side <= 1; side += 2) Beside(w, t, n, at, out_, side);
    }

    void Beside(CastlePlan.Way w, float t, int n, Vector2 at, Vector2 out_, int side)
    {
        float dice = Seeded.Unit(5, n, side + 1);
        Vector2 p = at + out_ * side * (w.half + 0.55f);
        float turn = Mathf.Atan2(-out_.x * side, -out_.y * side) * Mathf.Rad2Deg;
        if (Clear(p, 0.6f) && Hit(at, out_ * side, 9f) == null)
        {
            Vector2 next = w.line.At(t + 4.6f) + CastleLine.Left(w.line.WayAbout(t + 4.6f, 2f)) * side * (w.half + 0.45f), here = at + out_ * side * (w.half + 0.45f);
            bool core = CastlePlots.Core(at);
            if (core && dice < 0.9f && Clear((here + next) * 0.5f, 0.3f) && Clear(next, 0.3f)) YardWall(here, next, n);
            else if (!core && dice < 0.62f && Clear((here + next) * 0.5f, 0.5f) && Clear(next, 0.5f)) things.Fence(here, next, 1.25f, dice < 0.3f);
            return;
        }
        if (!Clear(p, 0.35f)) return;
        things.At(p.x, p.y, turn);
        if (dice < 0.16f) things.Woodpile(0.9f);
        else if (dice < 0.34f) things.Barrel();
        else if (dice < 0.42f) things.Crate();
        else if (dice < 0.5f) folk.One(p, turn + 40f);
    }

    void YardWall(Vector2 a, Vector2 b, int n)
    {
        things.Wall(a, b, 2.1f);
        bool gate = n % 3 == 0;
        m.Set(CastleMason.Flat);
        if (!gate) return;
        Vector2 mid = (a + b) * 0.5f, way = (b - a).normalized, side = CastleLine.Left(way);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Stand(mid + side * s * 0.17f, plan.ground.High(mid), side * s);
            var face = new CastleFront(m, new Vector2(1f, 0f), new Vector2(-1f, 0f));
            face.Door(1f, 0f, 1f, 1.85f, new Color32(98, 72, 50, 255), true);
        }
    }

    void Across(Vector2 a, Vector2 b)
    {
        Vector2 mid = (a + b) * 0.5f, way = (b - a).normalized;
        float half = (b - a).magnitude * 0.5f + 0.1f, y = plan.ground.High(mid);
        m.Stand(mid, y, CastleLine.Left(way));
        const float low = 2.75f, high = 5.2f, deep = 1.7f;
        m.Use(CastleStuff.Plaster, new Color32(222, 206, 174, 255), CastleSeen.Wide);
        m.Box(-half, half, low, high, -deep, deep, CastleMason.Side.Ends | CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Planks, new Color32(92, 68, 48, 255), CastleSeen.Close);
        m.Box(-half, half, low - 0.12f, low, -deep, deep, CastleMason.Side.Ends);
        m.Use(CastleStuff.Timber, new Color32(76, 56, 42, 255), CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
        {
            var face = new CastleFront(m, new Vector2(half * s, deep * s), new Vector2(-half * s, deep * s));
            face.Frame(low, high, new Color32(76, 56, 42, 255), 1, 3, new[] { half }, 1f, low + 0.85f, low + 1.9f);
            face.Window(half, low + 0.85f, low + 1.9f, 1f, new Color32(120, 58, 46, 255), false, false, true);
            m.Use(CastleStuff.Timber, new Color32(76, 56, 42, 255), CastleSeen.Close);
            for (int e = -1; e <= 1; e += 2) m.Beam(new Vector3(e * (half - 0.08f), low - 0.95f, s * (deep - 0.2f)), new Vector3(e * (half - 0.85f), low - 0.1f, s * (deep - 0.2f)), 0.16f, 0.16f);
        }
        m.Use(CastleStuff.Tile, new Color32(142, 80, 58, 255), CastleSeen.Wide);
        m.Gable(-half, half, -deep, deep, high, 1.7f, 0.3f, 0.14f, false);
    }

    bool Clear(Vector2 p, float room) => Free(p, room) && plan.ways.All(w => w.line.Off(p) > w.half + room * 0.6f) && plan.squares.All(s => !CastleLine.Holds(s.ring, p));

    float? Hit(Vector2 from, Vector2 way, float most)
    {
        for (float t = 0.6f; t < most; t += 0.2f)
            foreach (var plot in plan.plots)
                if (plot.passage == null && plot.Holds(from + way * t)) return t;
        return null;
    }

    public static IEnumerable<Vector2> Gaps(CastlePlan plan)
    {
        for (float x = -130f; x < 316f; x += 6.4f)
            for (float y = -130f; y < 132f; y += 6.4f)
            {
                var p = new Vector2(x + (Seeded.Unit(11, (int)x, (int)y) - 0.5f) * 3f, y + (Seeded.Unit(12, (int)x, (int)y) - 0.5f) * 3f);
                if (!plan.InTown(p) || plan.townWall.Off(p) < 9f || plan.holdWall.Off(p) < 22f || plan.land.stream.Off(p) < 4.6f) continue;
                if (plan.plots.Any(q => q.Holds(p, 2.2f)) || plan.ways.Any(w => w.line.Off(p) < w.half + 1.9f) || plan.squares.Any(s => CastleLine.Holds(s.ring, p))) continue;
                if (plan.gates.Any(g => (g.at - p).magnitude < 17f)) continue;
                yield return p;
            }
    }

    void Yards()
    {
        Color32[] greens = { new(98, 128, 58, 255), new(124, 142, 70, 255), new(82, 112, 74, 255) };
        foreach (var p in Gaps(plan))
        {
            int i = (int)(p.x * 3f), j = (int)(p.y * 3f);
            float dice = Seeded.Unit(9, i, j);
            if (dice < 0.42f) continue;
            things.At(p.x, p.y, 360f * Seeded.Unit(13, i, j));
            if (dice < 0.78f) Bed(greens[(i & 3) % 3], i, j);
            else if (dice < 0.84f) things.Hayrick(1f, 1.9f);
            else if (dice < 0.92f) things.Woodpile(1.4f);
        }
    }

    void Bed(Color32 green, int i, int j)
    {
        m.Use(CastleStuff.Earth, new Color32(104, 82, 60, 255), CastleSeen.Close);
        m.Box(-1.7f, 1.7f, -0.5f, 0.12f, -1.3f, 1.3f, CastleMason.Side.Under);
        m.solid = false;
        m.Use(CastleStuff.Leaf, green, CastleSeen.Close);
        for (int r = 0; r < 4; r++)
            for (float u = -1f; u < 1.1f; u += 0.5f) m.Drum(-1.2f + r * 0.8f, u, 0.22f, 0.06f, 0.1f, 0.34f + 0.3f * Seeded.Unit(i, j, r, (int)(u * 9f)), 5);
        m.solid = true;
    }

    void Guards()
    {
        foreach (var g in plan.gates)
        {
            float turn = Mathf.Atan2(g.outward.x, g.outward.y) * Mathf.Rad2Deg;
            Vector2 side = CastleLine.Left(g.outward);
            for (int s = -1; s <= 1; s += 2) folk.One(g.at - g.outward * 5f + side * s * 3.2f, turn + 180f, true);
        }
        foreach (var (x, z, t) in new[] { (-316f, 5.4f, 90f), (-316f, -5.4f, 90f), (-171.2f, -80.5f, -90f), (-171.2f, -65.6f, -90f), (-219f, 74f, 40f), (-233f, 80f, 200f), (-184f, 45f, -60f), (-280f, 108f, 180f) }) folk.One(new Vector2(x, z), t, x < -300f || z > 100f);
        foreach (var (x, z, t) in new[] { (480f, -37f, 100f), (481f, -52f, 60f), (478f, -60f, 200f), (446f, 9f, 180f), (440f, 63.4f, 180f), (455f, 63.6f, 170f), (505f, -40.8f, 200f), (512f, -71f, 10f), (468f, -9f, 190f) }) folk.One(new Vector2(x, z), t, false, x > 489f ? CastleGround.QuayTop : null);
    }

    void Fields()
    {
        for (int i = 0; i < 12; i++)
            for (int j = 0; j < 5; j++)
            {
                var p = new Vector2(-120f + i * 40f + 16f * Seeded.Unit(21, i, j), -190f - j * 40f - 14f * Seeded.Unit(22, i, j));
                if (CastleTrees.Cleared(plan, p) < 20f || Seeded.Unit(23, i, j) > 0.3f || CastleGrounds.Field(plan, p) < 1f) continue;
                things.At(p.x, p.y);
                things.Hayrick(1.8f, 3.6f);
            }
        foreach (var w in plan.ways.Where(w => w.track && w.name != "the Timber Track"))
            for (float t = 14f; t < w.line.Length - 8f; t += 8f) Hurdles(w, t);
        foreach (var (x, z, t) in new[] { (103f, -226f, 200f), (91f, -240f, 40f), (330f, -181f, 280f), (402f, -146f, 90f) }) folk.One(new Vector2(x, z), t);
        things.At(93.6f, -248f, 170f);
        things.Cart(true);
    }

    void Hurdles(CastlePlan.Way w, float t)
    {
        for (int s = -1; s <= 1; s += 2)
        {
            Vector2 a = w.line.At(t) + CastleLine.Left(w.line.WayAbout(t, 3f)) * s * (w.half + 1.4f), b = w.line.At(t + 8f) + CastleLine.Left(w.line.WayAbout(t + 8f, 3f)) * s * (w.half + 1.4f);
            if (Seeded.Unit(24, (int)t, s + 1) < 0.72f && Clear(a, 0.8f) && Clear(b, 0.8f) && a.y < -172f && b.y < -172f && plan.plots.All(p => (p.at - a).magnitude > 9f)) things.Fence(a, b);
        }
    }

    void Forest()
    {
        foreach (var tree in CastleTrees.Of(plan))
        {
            if (tree.step != 5 || CastleTrees.Cleared(plan, tree.at) > 30f || CastleGrounds.Field(plan, tree.at) > -1f || Seeded.Unit(25, (int)tree.at.x, (int)tree.at.y) > 0.55f) continue;
            things.At(tree.at.x, tree.at.y);
            float r = 0.2f + tree.high * 0.011f;
            m.Use(CastleStuff.Timber, new Color32(98, 76, 58, 255), CastleSeen.Close);
            m.Drum(0f, 0f, r * 1.5f, r, -0.3f, 0.45f, 7, 0f, false);
            m.Use(CastleStuff.Straw, new Color32(196, 164, 116, 255), CastleSeen.Close);
            m.Drum(0f, 0f, r, r, 0.44f, 0.46f, 7);
        }
        foreach (var (x, z, t) in new[] { (40f, 184f, 70f), (36f, 180f, 75f), (-44f, 213f, 60f), (-60f, 232f, 110f), (110f, 162f, 30f), (-20f, 206f, 66f) })
        {
            things.At(x, z, t);
            m.Use(CastleStuff.Timber, new Color32(116, 88, 66, 255), CastleSeen.Close);
            m.Beam(new Vector3(0f, 0.3f, -5f), new Vector3(0f, 0.22f, 5f), 0.55f, 0.55f);
            m.Beam(new Vector3(0.7f, 0.26f, -4.4f), new Vector3(0.62f, 0.2f, 4f), 0.46f, 0.46f);
        }
        Sawpit(new Vector2(12f, 207f));
        foreach (var (x, z) in new[] { (-84f, 250f), (-98f, 226f), (-74f, 262f) })
        {
            things.At(x, z);
            m.Use(CastleStuff.Earth, new Color32(66, 56, 50, 255), CastleSeen.Wide);
            m.Drum(0f, 0f, 3.2f, 2.2f, -0.4f, 1.6f, 10, 0f, false);
            m.Drum(0f, 0f, 2.2f, 0.4f, 1.6f, 2.5f, 10);
        }
        folk.One(new Vector2(-88f, 243f), 20f);
        folk.One(new Vector2(17f, 203f), 300f);
    }

    void Sawpit(Vector2 at)
    {
        things.At(at.x, at.y, 24f);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
            for (int e = -1; e <= 1; e += 2) m.Beam(new Vector3(s * 0.9f, 0f, e * 2.2f), new Vector3(0f, 1.9f, e * 2.2f), 0.18f, 0.18f);
        m.Use(CastleStuff.Timber, new Color32(136, 104, 76, 255), CastleSeen.Close);
        m.Beam(new Vector3(0f, 1.95f, -4f), new Vector3(0f, 1.95f, 4f), 0.5f, 0.5f);
        m.solid = false;
        m.Use(CastleStuff.Iron, new Color32(140, 140, 140, 255), CastleSeen.Close);
        m.Box(-0.02f, 0.02f, 0.6f, 3.2f, 0.8f, 0.98f);
        m.solid = true;
        m.Use(CastleStuff.Planks, CastleThings.Pale, CastleSeen.Close);
        for (int k = 0; k < 6; k++) m.Box(2.4f, 3.6f, k * 0.14f, k * 0.14f + 0.08f, -2.6f, 2.6f);
        folk.One(at + new Vector2(1.6f, 1.2f), 250f);
    }
}
