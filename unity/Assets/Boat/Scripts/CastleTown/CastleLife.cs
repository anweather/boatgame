using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the castle town's life leaves about (#1824): stalls in the market, lamps along the streets, washing over the alleys, woodpiles and gardens behind the houses, people at the side of every way, hay in the fields, and at the forest's edge stumps, a sawpit and the charcoal burners' mounds.
public sealed partial class CastleLife
{
    static readonly Color32[] Awnings = { new(158, 60, 46, 255), new(66, 90, 124, 255), new(106, 120, 74, 255), new(190, 142, 64, 255) };
    static readonly Color32[] Wares = { new(178, 60, 44, 255), new(200, 150, 70, 255), new(112, 132, 62, 255), new(206, 188, 150, 255), new(142, 108, 80, 255) };

    readonly CastlePlan plan;
    readonly CastleMason m;
    readonly CastleThings things;
    readonly CastleFolk folk;
    readonly CastleBeasts beasts;
    public readonly CastleFields fields;

    public CastleLife(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
        things = new CastleThings(plan, mason);
        folk = new CastleFolk(plan);
        beasts = new CastleBeasts(plan, mason);
        fields = new CastleFields(plan, mason);
    }

    public void Lay()
    {
        m.step = 3;
        Market();
        Streets();
        Alleys();
        Yards();
        new CastleBacks(plan, m, beasts).Lay();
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
        int n = 0;
        foreach (var (x, z, turn) in new[] { (152f, 1.2f, 8f), (158.4f, 0.4f, 8f), (164.8f, -0.4f, 4f), (171.2f, 0f, -4f), (177.6f, 0.6f, -6f), (153.4f, -4.6f, 186f), (165f, -5.6f, 184f), (171.4f, -5.2f, 178f), (147.4f, 9.6f, 98f), (147f, 15.4f, 92f), (186f, 8f, -78f), (187f, 14f, -84f), (156f, 12.6f, 188f), (162.6f, 12f, 184f), (175.8f, 12f, 174f) }) Stall(new Vector2(x, z), turn, n++);
        foreach (var (x, z) in new[] { (160.2f, 6.2f), (173.5f, 6.6f), (151.6f, 6f), (181f, 5.2f), (166.8f, 5.4f), (178.4f, 16.4f), (156.4f, 7.4f) })
        {
            float t = 360f * Seeded.Unit(31, (int)(x * 5f), (int)(z * 5f));
            folk.One(new Vector2(x, z), t);
            if (n++ % 2 == 0) folk.One(new Vector2(x, z) + CastleMason.Round(0.95f, 90f - t), t + 180f);
        }
        foreach (var (x, z, t) in new[] { (168.6f, 7.8f, 40f), (154.2f, 14.6f, 200f) }) beasts.Dog(new Vector2(x, z), t, (int)x, z > 10f);
        for (int k = 0; k < 7; k++) beasts.Hen(new Vector2(183.6f + 2.4f * Seeded.Unit(32, k), 18f + 2.4f * Seeded.Unit(33, k)), 360f * Seeded.Unit(34, k), k, k % 2 == 0);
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
        things.Lantern(new Vector3(0.9f * (seed % 2 * 2 - 1), 1.98f, 0.5f));
        var goods = new CastleGoods(m, seed * 7 + 400);
        var trade = (CastleTrade)(seed * 4 % 9);
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < 7; k++) goods.One(trade, new Vector3(-1.4f + k * 0.46f, 0.9f, 0.62f - row * 0.42f), Vector3.right, row * 9 + k);
        if (seed % 2 == 0)
            for (int k = 0; k < 6; k++) goods.Hung(trade, new Vector3(-1.4f + k * 0.55f, 2.02f, 1f), k);
        m.solid = true;
        if (seed % 3 == 0) things.Barrel(-2.2f, -0.6f);
        else goods.Basket(new Vector3(-2.1f, 0f, 0.3f), 0.26f, 0.34f);
        Vector2 back = m.OnGround(0.2f, -0.75f), fore = m.OnGround(0.7f * (seed % 2 * 2 - 1), 1.75f);
        folk.Doing(back, turn, seed % 3 == 0 ? CastleRole.Man : CastleRole.Woman, seed % 2 == 0 ? "talking, standing" : "hands on the hips, standing");
        if (seed % 4 != 1) folk.One(fore, turn + 180f);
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
        foreach (var (x, z, t) in new[] { (-316f, 5.4f, 90f), (-316f, -5.4f, 90f), (-219f, 74f, 40f), (-233f, 80f, 200f), (-184f, 45f, -60f), (-280f, 108f, 180f) }) folk.One(new Vector2(x, z), t, x < -300f || z > 100f);
        Archers();
        WallGuards();
        foreach (var (x, z, t) in new[] { (485.4f, -36.6f, 260f), (484.6f, -58.4f, 60f), (485.2f, -57.6f, 230f), (446f, 9f, 180f), (440f, 63.4f, 180f), (455f, 63.6f, 170f), (505f, -40.8f, 200f), (512f, -71f, 10f), (468f, -9f, 190f), (485f, -31.5f, 30f), (485.6f, -30.4f, 210f), (486.6f, -50.5f, 300f), (485f, -71f, 250f), (486.2f, -77.6f, 160f), (485.6f, -88f, 20f), (501f, -39f, 90f), (520f, -41.4f, 270f), (508f, -69.4f, 90f) }) folk.One(new Vector2(x, z), t, false, x > 489f ? CastleGround.QuayTop : null);
    }

    void Archers()
    {
        for (int k = 0; k < CastleWard.Butts.Length; k++)
        {
            Vector2 at = CastleWard.RangeLine + new Vector2(0.1f, 13f - k * 13f), butt = new(CastleWard.RangeLine.x - CastleWard.Butts[k], at.y);
            float ground = plan.recipe.castle.ground;
            folk.Doing(at, -90f, CastleRole.Archer, CastleFolk.Loosing);
            plan.folk[^1].phase = k * 0.31f;
            Vector3 from = new(at.x - 0.9f, ground + 1.45f, at.y), to = new(butt.x + 0.5f, ground + 1.3f + 0.2f * k - 0.2f, butt.y + 0.1f);
            var arrow = new CastleTurning { part = CastlePart.Flies, at = from, axis = Vector3.up, travel = to - from, every = 6f, phase = k * 0.31f, first = m.faces.Count };
            m.Set(CastleMason.Flat);
            m.solid = false;
            m.Use(CastleStuff.Timber, new Color32(206, 180, 132, 255), CastleSeen.Close);
            m.Beam(from + new Vector3(0.38f, 0f, 0f), from - new Vector3(0.38f, 0f, 0f), 0.018f, 0.018f);
            m.Use(CastleStuff.Cloth, new Color32(226, 220, 204, 255), CastleSeen.Close);
            m.Beam(from + new Vector3(0.38f, 0f, 0f), from + new Vector3(0.24f, 0f, 0f), 0.07f, 0.012f);
            m.solid = true;
            arrow.last = m.faces.Count;
            plan.turning.Add(arrow);
        }
        folk.Doing(CastleWard.RangeLine + new Vector2(3f, 6f), -80f, CastleRole.Archer, "talking, standing");
        folk.Doing(CastleWard.RangeLine + new Vector2(3f, 7f), 200f, CastleRole.Man, "nodding, standing");
    }

    void WallGuards()
    {
        foreach (bool castle in new[] { true, false })
        {
            var wall = castle ? plan.holdWall : plan.townWall;
            for (int k = 1; k + 1 < wall.points.Length; k += 2)
            {
                if (castle && k == plan.recipe.castle.gate) continue;
                Vector2 out_ = CastlePlan.Outward(wall, k);
                folk.One(wall.points[k] + out_ * 1.6f, Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg, true, CastleWalls.WalkHigh(plan, castle, k));
            }
        }
    }

    void Fields()
    {
        fields.Lay();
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
