using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What the castle town's people laid on their ground, as shapes for the game (#1824): setts, flags, trodden earth and ploughed strips lying a finger's breadth over the island's own ground on its own grid, cut along their edges; and the stream's and the moat's water. The game's ground knows nothing of them.
public sealed class CastlePaving
{
    public const float Over = 0.03f, OverMid = 0.06f, OverFar = 0.3f, Narrow = 0.05f;

    enum Laid { Flags, Setts, Earth, Field }

    readonly struct Spot
    {
        public readonly Vector3 at;
        public readonly float flags, setts, earth, field;

        public Spot(Vector3 at, float flags, float setts, float earth, float field) => (this.at, this.flags, this.setts, this.earth, this.field) = (at, flags, setts, earth, field);

        public float Of(Laid what) => what == Laid.Flags ? flags : what == Laid.Setts ? setts : what == Laid.Earth ? earth : field;

        public static Spot Between(in Spot a, in Spot b, float t) => new(Vector3.Lerp(a.at, b.at, t), Mathf.Lerp(a.flags, b.flags, t), Mathf.Lerp(a.setts, b.setts, t), Mathf.Lerp(a.earth, b.earth, t), Mathf.Lerp(a.field, b.field, t));
    }

    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastlePaving(CastlePlan plan, CastleMason mason) => (this.plan, m) = (plan, mason);

    public void Lay()
    {
        m.Set(CastleMason.Flat);
        m.solid = false;
        m.step = 5;
        var spots = new Spot[CastleGround.Wide * CastleGround.Deep];
        Parallel.For(0, CastleGround.Deep, j =>
        {
            for (int i = 0; i < CastleGround.Wide; i++) spots[j * CastleGround.Wide + i] = Asked(i, j);
        });
        Grid(spots, 1, CastleSeen.Near, Over);
        Grid(spots, 1, CastleSeen.Mid, OverMid);
        Grid(spots, 2, CastleSeen.Far, OverFar);
        Waters();
        m.solid = true;
    }

    Spot Asked(int i, int j)
    {
        var p = new Vector2(CastleGround.West + i * CastleGround.Cell, CastleGround.South + j * CastleGround.Cell);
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
        float high = plan.ground.At(i, j);
        return high < 0.1f ? new Spot(new Vector3(p.x, high, p.y), -4f, -4f, -4f, -4f) : new Spot(new Vector3(p.x, high, p.y), flags, setts, earth, field);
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

    void Grid(Spot[] spots, int by, CastleSeen seen, float over)
    {
        for (int j = 0; j + by < CastleGround.Deep; j += by)
            for (int i = 0; i + by < CastleGround.Wide; i += by)
            {
                Spot a = spots[j * CastleGround.Wide + i], b = spots[j * CastleGround.Wide + i + by], c = spots[(j + by) * CastleGround.Wide + i], d = spots[(j + by) * CastleGround.Wide + i + by];
                Cut(new List<Spot> { a, b, c }, seen, over);
                Cut(new List<Spot> { b, d, c }, seen, over);
            }
    }

    void Cut(List<Spot> left, CastleSeen seen, float over)
    {
        for (var what = Laid.Flags; what <= Laid.Field && left.Count > 2; what++)
        {
            if (left.TrueForAll(s => s.Of(what) <= 0f)) continue;
            var held = Side(left, what, true);
            if (held.Count > 2) Face(held, what, seen, over);
            left = Side(left, what, false);
        }
    }

    static List<Spot> Side(List<Spot> of, Laid what, bool within)
    {
        var kept = new List<Spot>();
        for (int k = 0; k < of.Count; k++)
        {
            Spot a = of[k], b = of[(k + 1) % of.Count];
            float u = a.Of(what), v = b.Of(what);
            if (u > 0f == within) kept.Add(a);
            if (u > 0f != v > 0f) kept.Add(Spot.Between(a, b, u / (u - v)));
        }
        return kept;
    }

    void Face(List<Spot> of, Laid what, CastleSeen seen, float over)
    {
        var middle = Vector3.zero;
        foreach (var s in of) middle += s.at / of.Count;
        var (stuff, tint) = Stuff(what, new Vector2(middle.x, middle.z));
        m.Use(stuff, tint, seen);
        Vector3 up = Vector3.up * over, first = of[0].at + up;
        for (int k = 1; k + 1 < of.Count; k++)
        {
            Vector3 p = of[k].at + up, q = of[k + 1].at + up;
            if (Vector3.Cross(p - first, q - first).magnitude > Narrow * Narrow) m.World(first, q, p, p, true, false);
        }
    }

    (CastleStuff, Color32) Stuff(Laid what, Vector2 p)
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
