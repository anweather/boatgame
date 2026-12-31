using System.Linq;
using UnityEngine;

// What stands along the streets and alleys of the castle town (#1824): lamps, baskets, barrels, sacks, dogs and hens at the walls, people talking, working and going by, yard walls and washing behind the houses, rooms built over an alley.
public sealed partial class CastleLife
{
    void Streets()
    {
        int n = 0;
        foreach (var w in plan.ways.Where(w => !w.alley && !w.track))
        {
            for (float t = 5f; t < w.line.Length - 4f; t += 3.3f)
                for (int side = -1; side <= 1; side += 2) Kerb(w, t + 0.8f * side, side, n++);
            int many = Mathf.RoundToInt(w.line.Length / (w.main ? 13f : 34f));
            for (int k = 0; k < many; k++) folk.Goes(w, (k % 2 * 2 - 1) * (0.5f + 0.4f * w.half * Seeded.Unit(35, n, k)), (k + 0.5f * Seeded.Unit(36, n, k)) / many);
        }
        foreach (var (x, z, t) in new[] { (72.5f, -93f, 10f), (189.6f, 19.6f, 200f), (110f, -4.6f, 78f) }) Loaded(new Vector2(x, z), t);
    }

    void Loaded(Vector2 at, float turn)
    {
        things.At(at.x, at.y, turn);
        things.Cart(true);
        m.Within(0f, 0f, 3.1f, 0f);
        beasts.Horse(null, 0f, (int)Mathf.Abs(at.x));
        Vector2 beside = m.OnGround(-0.9f, 1f);
        folk.Doing(beside, turn, CastleRole.Man, CastleFolk.Standing);
    }

    void Kerb(CastlePlan.Way w, float t, int side, int n)
    {
        Vector2 way = w.line.WayAbout(t, 3f), out_ = CastleLine.Left(way) * side, wall = w.line.At(t) + out_ * (w.half + 0.05f), p = wall - out_ * 0.12f;
        float turn = Mathf.Atan2(-out_.x, -out_.y) * Mathf.Rad2Deg, dice = Seeded.Unit(37, n), more = Seeded.Unit(38, n);
        if (plan.gates.Any(g => (g.at - p).magnitude < 13f) || plan.squares.Any(s => CastleLine.Holds(s.ring, p)) || !Free(p, 0.16f) || plan.ways.Any(o => o.alley && o.line.Off(p) < 1.9f)) return;
        bool shop = InFront(p, out_) || plan.plots.Any(o => o.use == CastlePlan.Use.Noble && o.Holds(p, 2.6f));
        if (n % 9 == 0 && !shop)
        {
            things.At(wall.x, wall.y, turn);
            things.Lamp();
            return;
        }
        things.At(p.x, p.y, turn);
        var goods = new CastleGoods(m, n + 900);
        if (shop && dice < 0.2f) folk.One(p - out_ * (0.75f + 0.3f * more), turn + 180f + 50f * (more - 0.5f));
        else if (dice < 0.09f && !shop) things.Bench();
        else if (dice < 0.2f && !shop) things.Barrel(0f, 0.05f);
        else if (dice < 0.27f && !shop) things.Crate(0f, 0.05f, 0f, 0.5f + 0.25f * more);
        else if (dice < 0.36f)
        {
            goods.Basket(new Vector3(-0.3f, 0f, 0.05f), 0.2f + 0.08f * more, 0.26f);
            goods.Basket(new Vector3(0.25f, 0f, 0.1f), 0.2f, 0.22f);
        }
        else if (dice < 0.42f && !shop) things.Woodpile(0.6f);
        else if (dice < 0.47f) Sacks();
        else if (dice < 0.52f) beasts.Dog(p - out_ * 0.35f, turn + 90f * more, n, more < 0.55f);
        else if (dice < 0.58f)
            for (int k = 0; k < 4; k++) beasts.Hen(p - out_ * (0.3f + 0.7f * Seeded.Unit(39, n, k)) + way * (1.6f * Seeded.Unit(40, n, k) - 0.8f), 360f * Seeded.Unit(41, n, k), n + k, k % 2 == 0);
        else if (dice < 0.72f) folk.One(p - out_ * 0.4f, turn + 60f * more - 30f);
        else if (dice < 0.8f)
        {
            Vector2 a = p - out_ * 0.45f - way * 0.45f, b = a + way * 0.95f;
            float along = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            folk.Doing(a, along, more < 0.5f ? CastleRole.Woman : CastleRole.Man, "talking, standing");
            folk.Doing(b, along + 180f, CastleRole.Woman, more < 0.5f ? "nodding, standing" : "hands on the hips, standing");
        }
        else if (dice < 0.86f) folk.Works(p - out_ * 0.35f, turn);
        else if (dice < 0.9f)
            for (int k = 0; k < 2; k++) folk.Doing(p - out_ * (0.5f + 0.25f * k) + way * (0.9f * k - 0.4f), turn + 160f * k + 40f, CastleRole.Child, k == 0 ? "hopping" : "hailing, standing");
    }

    bool InFront(Vector2 p, Vector2 out_)
    {
        foreach (var plot in plan.plots)
            if (plot.use is CastlePlan.Use.Shop or CastlePlan.Use.Bakery or CastlePlan.Use.Cooper or CastlePlan.Use.Inn && plot.Holds(p + out_ * 1.2f)) return true;
        return false;
    }

    void Sacks()
    {
        bool was = m.solid;
        m.solid = false;
        foreach (var (x, z, h) in new[] { (-0.28f, 0f, 0.6f), (0.22f, 0.04f, 0.55f), (0f, 0.3f, 0.42f) })
        {
            m.Use(CastleStuff.Cloth, new Color32(176, 156, 116, 255), CastleSeen.Close);
            m.Loft(new[] { new Vector3(x, 0.02f, z), new Vector3(x, h * 0.4f, z), new Vector3(x, h * 0.8f, z), new Vector3(x, h, z) }, new[] { new Vector2(0.18f, 0.16f), new Vector2(0.23f, 0.2f), new Vector2(0.17f, 0.15f), new Vector2(0.06f, 0.05f) }, 8);
        }
        m.solid = was;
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
        else if (dice < 0.47f) folk.Works(p, turn + 40f);
        else if (dice < 0.52f) folk.Doing(p, turn, CastleRole.Child, "hopping");
        else if (dice < 0.6f)
            for (int k = 0; k < 3; k++) beasts.Hen(p + CastleMason.Round(0.4f, k * 120f + n * 31f), 77f * k + n, n + k, k > 0);
        else if (dice < 0.64f) beasts.Pig(p, turn + 90f, n);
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
}
