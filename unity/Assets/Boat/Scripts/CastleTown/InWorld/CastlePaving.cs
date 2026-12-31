using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What the castle town's people laid on their ground, as shapes for the game (#1824): setts, flags, trodden earth and ploughed strips lying a finger's breadth over the island's own ground on its own grid, cut along their edges; and the stream's and the moat's water. The game's ground knows nothing of them.
public sealed class CastlePaving
{
    public const float Over = 0.03f, OverMid = 0.06f, OverFar = 0.3f, Narrow = 0.05f, Beside = 0.6f, Clear = -1.5f;
    public const int Finer = 2;

    enum Laid { Flags, Setts, Earth, Field }

    readonly struct Spot
    {
        public readonly Vector3 at;
        public readonly float flags, setts, earth, field, strips;
        public readonly int furlong;

        public Spot(Vector3 at, float flags, float setts, float earth, float field, float strips = 0f, int furlong = 0) => (this.at, this.flags, this.setts, this.earth, this.field, this.strips, this.furlong) = (at, flags, setts, earth, field, strips, furlong);

        public float Of(Laid what) => what == Laid.Flags ? flags : what == Laid.Setts ? setts : what == Laid.Earth ? earth : field;

        public Laid? Top => flags > 0f ? Laid.Flags : setts > 0f ? Laid.Setts : earth > 0f ? Laid.Earth : field > 0f ? Laid.Field : null;

        public static Spot Between(in Spot a, in Spot b, float t) => new(Vector3.Lerp(a.at, b.at, t), Mathf.Lerp(a.flags, b.flags, t), Mathf.Lerp(a.setts, b.setts, t), Mathf.Lerp(a.earth, b.earth, t), Mathf.Lerp(a.field, b.field, t), Mathf.Lerp(a.strips, b.strips, t), a.furlong == b.furlong ? a.furlong : 0);
    }

    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastlePaving(CastlePlan plan, CastleMason mason) => (this.plan, m) = (plan, mason);

    public void Lay()
    {
        m.Set(CastleMason.Flat);
        m.solid = false;
        m.step = 5;
        var (spots, cut) = Spots(plan);
        Grid(spots, cut, 1, CastleSeen.Near, Over);
        Grid(spots, cut, 1, CastleSeen.Mid, OverMid);
        Grid(spots, null, 2, CastleSeen.Far, OverFar);
        Waters();
        m.solid = true;
    }

    static (Spot[] spots, Spot[][] cut) Spots(CastlePlan plan)
    {
        var spots = new Spot[CastleGround.Wide * CastleGround.Deep];
        var cut = new Spot[spots.Length][];
        Parallel.For(0, CastleGround.Deep, j =>
        {
            for (int i = 0; i < CastleGround.Wide; i++) spots[j * CastleGround.Wide + i] = Asked(plan, new Vector2(CastleGround.West + i * CastleGround.Cell, CastleGround.South + j * CastleGround.Cell), plan.ground.At(i, j));
        });
        Parallel.For(0, CastleGround.Deep - 1, j =>
        {
            for (int i = 0; i + 1 < CastleGround.Wide; i++)
                if (Edged(Corners(spots, i, j, 1))) cut[j * CastleGround.Wide + i] = Parted(plan, Corners(spots, i, j, 1));
        });
        return (spots, cut);
    }

    static (Spot a, Spot b, Spot c, Spot d) Corners(Spot[] spots, int i, int j, int by) =>
        (spots[j * CastleGround.Wide + i], spots[j * CastleGround.Wide + i + by], spots[(j + by) * CastleGround.Wide + i], spots[(j + by) * CastleGround.Wide + i + by]);

    static bool Edged((Spot a, Spot b, Spot c, Spot d) of)
    {
        for (var what = Laid.Flags; what <= Laid.Field; what++)
        {
            float least = Mathf.Min(Mathf.Min(of.a.Of(what), of.b.Of(what)), Mathf.Min(of.c.Of(what), of.d.Of(what))), most = Mathf.Max(Mathf.Max(of.a.Of(what), of.b.Of(what)), Mathf.Max(of.c.Of(what), of.d.Of(what)));
            if (least > 0f) return false;
            if (most > Clear) return true;
        }
        return false;
    }

    static Spot[] Parted(CastlePlan plan, (Spot a, Spot b, Spot c, Spot d) of)
    {
        const int side = Finer + 1;
        var parts = new Spot[side * side];
        bool same = true;
        for (int k = 0; k < parts.Length; k++)
        {
            float u = k % side / (float)Finer, v = k / side / (float)Finer;
            Vector3 a = of.a.at, b = of.b.at, c = of.c.at, d = of.d.at, at = u + v <= 1f ? a + (b - a) * u + (c - a) * v : d + (c - d) * (1f - u) + (b - d) * (1f - v);
            parts[k] = Asked(plan, new Vector2(at.x, at.z), at.y);
            same &= parts[k].Top == Within(of, u, v).Top;
        }
        return same ? null : parts;
    }

    static Spot Within((Spot a, Spot b, Spot c, Spot d) of, float u, float v) =>
        u + v <= 1f ? Spot.Between(of.a, Spot.Between(of.b, of.c, v / Mathf.Max(1e-6f, u + v)), u + v) : Spot.Between(of.d, Spot.Between(of.c, of.b, (1f - v) / (2f - u - v)), 2f - u - v);

    public static KeptGround Bare(CastlePlan plan)
    {
        var (spots, cut) = Spots(plan);
        const float cell = CastleGround.Cell / Finer;
        var kept = new KeptGround(new Vector2(CastleGround.West, CastleGround.South), new Vector2(CastleGround.East, CastleGround.North), cell);
        Parallel.For(0, CastleGround.Deep - 1, j =>
        {
            for (int i = 0; i + 1 < CastleGround.Wide; i++)
            {
                var (a, b, c, d) = Corners(spots, i, j, 1);
                var parts = cut[j * CastleGround.Wide + i];
                for (int k = 0; k < Finer * Finer; k++)
                {
                    int x = k % Finer, z = k / Finer;
                    var spot = parts != null ? parts[z * (Finer + 1) + x] : Spot.Between(Spot.Between(a, b, x / (float)Finer), Spot.Between(c, d, x / (float)Finer), z / (float)Finer);
                    float off = Mathf.Max(spot.flags, Mathf.Max(spot.setts, spot.earth)) + Beside;
                    if (Stuff(plan, Laid.Field, new Vector2(spot.at.x, spot.at.z)).Item1 != CastleStuff.Grass) off = Mathf.Max(off, spot.field);
                    kept.cells[(j * Finer + z + 2) * kept.wide + i * Finer + x + 2] = (byte)(255f * Mathf.Clamp01(0.5f + off * 0.5f / cell));
                }
            }
        });
        return kept;
    }

    static Spot Asked(CastlePlan plan, Vector2 p, float high)
    {
        float setts = -4f, flags = -4f, earth = -4f, field;
        foreach (var w in plan.ways)
        {
            float off = w.half - w.line.Off(p);
            if (w.alley || w.track) earth = Mathf.Max(earth, off);
            else setts = Mathf.Max(setts, off);
        }
        foreach (var s in plan.squares)
        {
            float off = Inside(s.ring, p);
            if (s.paving == "flags") flags = Mathf.Max(flags, off);
            else setts = Mathf.Max(setts, off);
        }
        (setts, flags, earth, field) = CastleGrounds.Laid(plan, p, setts, flags, earth, -4f);
        if (high < 0.1f) return new Spot(new Vector3(p.x, high, p.y), -4f, -4f, -4f, -4f);
        var strip = field > -4f ? CastleFields.At(plan, p) : default;
        return new Spot(new Vector3(p.x, high, p.y), flags, setts, earth, field, strip.strips, strip.furlong);
    }

    static float Inside(Vector2[] ring, Vector2 p)
    {
        float least = 99f;
        for (int k = 0; k < ring.Length; k++)
        {
            Vector2 a = ring[k], d = ring[(k + 1) % ring.Length] - a;
            least = Mathf.Min(least, (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude)).magnitude);
        }
        return CastleLine.Holds(ring, p) ? least : -least;
    }

    void Grid(Spot[] spots, Spot[][] cut, int by, CastleSeen seen, float over)
    {
        for (int j = 0; j + by < CastleGround.Deep; j += by)
            for (int i = 0; i + by < CastleGround.Wide; i += by)
            {
                var parts = cut?[j * CastleGround.Wide + i];
                var corners = Corners(spots, i, j, by);
                if (seen == CastleSeen.Mid && Paved(corners) > 1) parts = null;
                if (parts == null) Square(corners, seen, over);
                for (int k = 0; parts != null && k < Finer * Finer; k++)
                {
                    int first = k / Finer * (Finer + 1) + k % Finer;
                    Square((parts[first], parts[first + 1], parts[first + Finer + 1], parts[first + Finer + 2]), seen, over);
                }
            }
    }

    static int Paved((Spot a, Spot b, Spot c, Spot d) of) => (of.a.Top != null ? 1 : 0) + (of.b.Top != null ? 1 : 0) + (of.c.Top != null ? 1 : 0) + (of.d.Top != null ? 1 : 0);

    void Square((Spot a, Spot b, Spot c, Spot d) of, CastleSeen seen, float over)
    {
        Cut(new List<Spot> { of.a, of.b, of.c }, seen, over);
        Cut(new List<Spot> { of.b, of.d, of.c }, seen, over);
    }

    void Cut(List<Spot> left, CastleSeen seen, float over)
    {
        for (var what = Laid.Flags; what <= Laid.Field && left.Count > 2; what++)
        {
            if (left.TrueForAll(s => s.Of(what) <= 0f)) continue;
            var held = Side(left, what, true);
            if (held.Count > 2 && what == Laid.Field) Stripes(held, seen, over);
            else if (held.Count > 2) Face(held, what, seen, over);
            left = Side(left, what, false);
        }
    }

    void Stripes(List<Spot> left, CastleSeen seen, float over)
    {
        float least = float.MaxValue, most = float.MinValue;
        foreach (var s in left) (least, most) = (Mathf.Min(least, s.strips), Mathf.Max(most, s.strips));
        bool one = left[0].furlong != 0 && left.TrueForAll(s => s.furlong == left[0].furlong);
        for (int line = Mathf.CeilToInt(least); one && line < most && left.Count > 2; line++)
        {
            var before = Side(left, s => line - s.strips, true);
            if (before.Count > 2) Face(before, Laid.Field, seen, over);
            left = Side(left, s => line - s.strips, false);
        }
        if (left.Count > 2) Face(left, Laid.Field, seen, over);
    }

    static List<Spot> Side(List<Spot> of, Laid what, bool within) => Side(of, s => s.Of(what), within);

    static List<Spot> Side(List<Spot> of, System.Func<Spot, float> how, bool within)
    {
        var kept = new List<Spot>();
        for (int k = 0; k < of.Count; k++)
        {
            Spot a = of[k], b = of[(k + 1) % of.Count];
            float u = how(a), v = how(b);
            if (u > 0f == within) kept.Add(a);
            if (u > 0f != v > 0f) kept.Add(Spot.Between(a, b, u / (u - v)));
        }
        return kept;
    }

    void Face(List<Spot> of, Laid what, CastleSeen seen, float over)
    {
        var middle = Vector3.zero;
        foreach (var s in of) middle += s.at / of.Count;
        var (stuff, tint) = Stuff(plan, what, new Vector2(middle.x, middle.z));
        m.Use(stuff, tint, seen);
        Vector3 up = Vector3.up * over, first = of[0].at + up;
        for (int k = 1; k + 1 < of.Count; k++)
        {
            Vector3 p = of[k].at + up, q = of[k + 1].at + up;
            if (Vector3.Cross(p - first, q - first).magnitude > Narrow * Narrow) m.World(first, q, p, p, true, false);
        }
    }

    static (CastleStuff, Color32) Stuff(CastlePlan plan, Laid what, Vector2 p)
    {
        if (what == Laid.Flags) return (CastleStuff.Flags, new Color32(150, 144, 130, 255));
        if (what == Laid.Setts) return (CastleStuff.Setts, new Color32(124, 118, 108, 255));
        if (what == Laid.Earth) return (CastleStuff.Earth, new Color32(122, 100, 74, 255));
        return CastleFields.At(plan, p).crop switch
        {
            CastleCrop.Wheat or CastleCrop.Barley => (CastleStuff.Earth, new Color32(150, 126, 72, 255)),
            CastleCrop.Stubble => (CastleStuff.Straw, new Color32(178, 152, 92, 255)),
            CastleCrop.Beans => (CastleStuff.Grass, new Color32(88, 104, 54, 255)),
            CastleCrop.Ploughed => (CastleStuff.Earth, new Color32(104, 80, 58, 255)),
            _ => (CastleStuff.Grass, new Color32(112, 122, 66, 255)),
        };
    }

    void Waters()
    {
        m.Use(CastleStuff.Water, new Color32(58, 84, 88, 255), CastleSeen.Wide);
        var stream = plan.land.stream;
        var line = new List<(Vector3 left, Vector3 right)>();
        for (float t = 0f; t < stream.Length; t += 4f)
        {
            Vector2 at = stream.At(t), side = CastleLine.Left(stream.WayAbout(t, 4f)) * 2.6f;
            float y = plan.ground.StreamTop(t);
            line.Add((new Vector3(at.x + side.x, y, at.y + side.y), new Vector3(at.x - side.x, y, at.y - side.y)));
        }
        Strip(line);
        line.Clear();
        var wall = plan.townWall;
        float near = plan.recipe.town.thick * 0.5f + 0.6f, far = near + plan.recipe.town.ditch + 1.6f, high = plan.recipe.town.water;
        for (float t = 0f; t < wall.Length; t += 2f)
        {
            Vector2 at = wall.At(t);
            if (!CastleGround.WetSide(plan.recipe, at)) continue;
            Vector2 outward = CastleLine.Left(wall.WayAbout(t, 9f));
            if (plan.InTown(at + outward * 4f)) outward = -outward;
            line.Add((new Vector3(at.x + outward.x * near, high, at.y + outward.y * near), new Vector3(at.x + outward.x * far, high, at.y + outward.y * far)));
        }
        Strip(line);
    }

    void Strip(List<(Vector3 left, Vector3 right)> line)
    {
        for (int k = 0; k + 1 < line.Count; k++)
        {
            if ((line[k + 1].left - line[k].left).sqrMagnitude > 64f) continue;
            Upward(line[k].left, line[k].right, line[k + 1].right);
            Upward(line[k].left, line[k + 1].right, line[k + 1].left);
        }
    }

    void Upward(Vector3 a, Vector3 b, Vector3 c)
    {
        bool under = Vector3.Cross(b - a, c - a).y < 0f;
        m.World(a, under ? c : b, under ? b : c, under ? b : c, true, false);
    }
}
