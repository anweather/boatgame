using System.Collections.Generic;
using UnityEngine;

// The walls and cut faces that hold a city's levelled ground (#1783, brief 491), stood on the ground as it was cut and filled: round every square's shelf (SquareShelf) its retaining wall and those of the terraces under it, its cut faces and those of the benches over it, each wherever the ground on the two sides of the shelf's line stands WallFrom or FaceFrom apart, so it ends where a street comes through or the hill rises to it; and along each side of a street that stands SideFrom over the ground beside it, its edge's own wall (to TallestSide down a cliff, the rock itself under that). Each is cut into stretches of about Stretch metres (EarthworkWall and EarthworkFace, a kit recipe each, so they are drawn by distance, solid and seen from afar as the buildings are), as old and as kept as the paving there (StreetUpkeep).
public sealed class EarthworksLaid
{
    public const float Stretch = 3f, Shortest = 0.6f, SampleEvery = 0.5f, WallFrom = 0.5f, FaceFrom = 0.55f, SideFrom = 0.45f, ParapetFrom = 1.1f, Near = 0.35f, InsideBy = 0.25f, OutsideBy = 1f, SideOut = 1.1f, DryOver = -0.6f, ComesThrough = 1.6f, TallestSide = 5.2f, SideFaceOut = 1.5f, FaceTapers = 0.8f;
    public const int SeedFrom = 491;

    public sealed class Piece
    {
        public Vector2 mid, front;
        public float length, high, y, foot;
        public bool face, street;
        public string what;
    }

    public readonly List<Piece> pieces = new();
    readonly CityPlan plan;
    readonly CityBlocks blocks;
    readonly System.Func<Vector2, float> ground;
    readonly StreetUpkeep upkeep;
    readonly string kit;
    readonly EarthworkLooks looks;

    public float Metres(bool face, bool street)
    {
        float sum = 0f;
        foreach (var p in pieces)
            if (p.face == face && p.street == street) sum += p.length;
        return sum;
    }

    public float Highest(bool face)
    {
        float most = 0f;
        foreach (var p in pieces)
            if (p.face == face) most = Mathf.Max(most, p.high);
        return most;
    }

    public string Said() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "earthworks: {0} pieces; round the squares {1:0} m of wall and {2:0} m of cut face, {3:0} m of street sides; the highest wall {4:0.0} m, the highest face {5:0.0} m", pieces.Count, Metres(false, false), Metres(true, false), Metres(false, true), Highest(false), Highest(true));

    EarthworksLaid(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        (this.plan, this.blocks, this.ground) = (plan, blocks, ground);
        upkeep = new StreetUpkeep(plan);
        var city = CityThemes.KitOf(plan.theme);
        (kit, looks) = (city?.id, city?.earthwork ?? EarthworkLooks.Plain);
    }

    public static EarthworksLaid Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        var e = new EarthworksLaid(plan, blocks, ground);
        if (plan.theme.afloat) return e;
        foreach (var a in plan.areas)
            if (a.shelf != null) e.Round(a);
        foreach (var s in plan.streets)
            if (s.level && s.way.points.Count > 1) e.Along(s);
        return e;
    }

    struct Spot
    {
        public Vector2 at;
        public float level, other;
        public bool stands;
    }

    void Round(CityArea a)
    {
        var s = a.shelf;
        for (int k = 0; k < SquareShelf.Terraces; k++) Ring(a, s, k * SquareShelf.TerraceWide, k, false);
        for (int k = 0; k < SquareShelf.Faces; k++) Ring(a, s, k * SquareShelf.Period, k, true);
    }

    void Ring(CityArea a, SquareShelf s, float off, int k, bool face)
    {
        int n = Mathf.CeilToInt(2f * Mathf.PI * (s.widest + off) / SampleEvery);
        float level = face ? s.y + k * SquareShelf.FaceHigh : s.y - k * SquareShelf.WallHigh;
        var ring = new Spot[n];
        bool any = false;
        for (int i = 0; i < n; i++)
        {
            float t = i * Mathf.PI * 2f / n;
            var way = new Vector2(Mathf.Cos(t), Mathf.Sin(t));
            float r = s.Reach(way) + off;
            var at = s.at + way * r;
            float inside = ground(s.at + way * (r - InsideBy)), outside = ground(s.at + way * (r + (face ? SquareShelf.FaceHigh * SquareShelf.Lean + 0.45f : OutsideBy)));
            bool stands = Mathf.Abs(inside - level) < Near && !Covered(a, at) && !AStreetComesThrough(at + way * 0.3f, level) && (face ? outside - level > FaceFrom : level - outside > WallFrom && level > 0.3f);
            ring[i] = new Spot { at = at, level = level, other = face ? Mathf.Min(outside, level + SquareShelf.FaceHigh + SquareShelf.Leftover) : Mathf.Max(outside, level - TallestSide), stands = stands };
            any |= stands;
        }
        if (!any) return;
        int from = System.Array.FindIndex(ring, x => !x.stands);
        var run = new List<Spot>();
        for (int i = 0; i <= n; i++)
        {
            var spot = ring[(from + 1 + i + n) % n];
            if (spot.stands && i < n) run.Add(spot);
            if (spot.stands && i < n && (run.Count < 2 || i < n - 1)) continue;
            bool closed = from < 0 && run.Count > 1;
            if (closed) run.Add(run[0]);
            Stood(run, face, !face && k == 0, false, a.name, p => upkeep.Square(a, p), closed);
            run.Clear();
        }
    }

    bool AStreetComesThrough(Vector2 at, float level)
    {
        foreach (var s in plan.streets)
            if (s.level && s.way.Near(at) && s.way.Nearest(at, out float y) < s.way.halfWidth && Mathf.Abs(y - level) < ComesThrough) return true;
        return false;
    }

    bool Covered(CityArea a, Vector2 at)
    {
        foreach (var o in plan.areas)
            if (o != a && o.shelf != null && o.shelf.Off(at) < -0.2f && Mathf.Abs(o.top - a.top) < 0.01f) return true;
        return false;
    }

    void Along(CityStreet s)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            Side(s, side, false);
            Side(s, side, true);
        }
    }

    void Side(CityStreet s, float side, bool face)
    {
        var pts = s.way.points;
        float half = Mathf.Max(0.6f, s.way.halfWidth);
        var run = new List<Spot>();
        for (int i = 1; i < pts.Count; i++)
        {
            Vector2 a = new(pts[i - 1].x, pts[i - 1].z), b = new(pts[i].x, pts[i].z);
            int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / SampleEvery));
            for (int j = i == 1 ? 0 : 1; j <= steps; j++)
            {
                float t = j / (float)steps;
                var way = Heading(pts, i, t);
                var outward = new Vector2(way.y, -way.x) * side;
                var mid = Vector2.Lerp(a, b, t);
                float y = Mathf.Lerp(pts[i - 1].y, pts[i].y, t);
                if (Stands(s, mid, outward, half, y, face, out var spot)) run.Add(spot);
                else Ended();
            }
        }
        Ended();

        void Ended()
        {
            if (side < 0f) run.Reverse();
            Stood(run, face, true, true, s.name, p => upkeep.At(s, p));
            run.Clear();
        }
    }

    bool Stands(CityStreet s, Vector2 mid, Vector2 outward, float half, float y, bool face, out Spot spot)
    {
        spot = default;
        if (face)
        {
            if (!ByAShelf(mid)) return false;
            float foot = half + StreetBeds.Shoulder, over = ground(mid + outward * (foot + SideFaceOut));
            if (over - y < FaceFrom || Mathf.Abs(ground(mid + outward * half) - y) > Near || OnAnother(s, mid + outward * (foot + 0.4f), y)) return false;
            spot = new Spot { at = mid + outward * foot, level = y, other = Mathf.Min(over, y + SideFaceOut / SquareShelf.Lean), stands = true };
            return true;
        }
        float beside = ground(mid + outward * (half + SideOut));
        if (y - beside <= SideFrom || beside <= DryOver || Mathf.Abs(ground(mid + outward * (half - InsideBy)) - y) >= Near || OnAnother(s, mid + outward * (half + 0.4f), y)) return false;
        beside = Mathf.Max(beside, y - TallestSide);
        spot = new Spot { at = mid + outward * half, level = y, other = beside, stands = true };
        return true;
    }

    static Vector2 Heading(List<Vector3> pts, int i, float t)
    {
        Vector2 Of(int k) => k < 1 || k >= pts.Count ? Vector2.zero : new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).normalized;
        var own = Of(i);
        var way = t < 0.5f ? Vector2.Lerp((Of(i - 1) + own) * 0.5f, own, t * 2f) : Vector2.Lerp(own, (own + Of(i + 1)) * 0.5f, t * 2f - 1f);
        return way.sqrMagnitude > 1e-4f ? way.normalized : own;
    }

    bool ByAShelf(Vector2 at)
    {
        foreach (var a in plan.areas)
            if (a.shelf != null && a.shelf.Off(at) <= StreetBeds.ShelfReaches) return true;
        return false;
    }

    bool OnAnother(CityStreet s, Vector2 at, float y)
    {
        foreach (var o in plan.streets)
            if (o != s && o.level && o.way.Near(at) && o.way.Nearest(at, out float theirs) < o.way.halfWidth && Mathf.Abs(theirs - y) < 1f) return true;
        foreach (var a in plan.areas)
            if (LevelPlaces.Set(a) && LevelPlaces.Off(a, at) < 0f && Mathf.Abs(a.top - y) < 1f) return true;
        return false;
    }

    void Stood(List<Spot> run, bool face, bool walked, bool street, string what, System.Func<Vector2, (float age, float upkeep)> kept, bool closed = false)
    {
        if (run.Count < 2) return;
        var along = new float[run.Count];
        for (int i = 1; i < run.Count; i++) along[i] = along[i - 1] + (run[i].at - run[i - 1].at).magnitude;
        float length = along[run.Count - 1];
        if (length < Shortest) return;
        int count = Mathf.Max(1, Mathf.RoundToInt(length / Stretch));
        for (int k = 0; k < count; k++)
        {
            Spot a = At(run, along, length * k / count), b = At(run, along, length * (k + 1) / count);
            var chord = b.at - a.at;
            float wide = chord.magnitude;
            if (wide < 0.2f) continue;
            var dir = chord / wide;
            var heights = new List<float>();
            float highest = 0f;
            for (int j = 0; j <= 4; j++)
            {
                var m = At(run, along, length * (k + j / 4f) / count);
                float into = length * (k + j / 4f) / count, tapers = face ? Mathf.Clamp01(0.15f + Mathf.Min(into, length - into) / FaceTapers) : 1f;
                heights.Add(Mathf.Max(0.05f, Mathf.Abs(m.level - m.other) * (closed ? 1f : tapers)));
                highest = Mathf.Max(highest, heights[j]);
            }
            var mid = (a.at + b.at) * 0.5f;
            var (age, keep) = kept(mid);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(mid.x * 4f), Mathf.RoundToInt(mid.y * 4f)) * 1e6f);
            Set(a, b, dir, wide, heights, highest, along[0] + length * k / count, face, walked, street, what, new EarthworkWear(age, keep), seed);
        }
    }

    void Set(Spot a, Spot b, Vector2 dir, float wide, List<float> heights, float highest, float from, bool face, bool walked, bool street, string what, EarthworkWear wear, int seed)
    {
        Vector2 outward = new(dir.y, -dir.x), front = face ? -outward : outward;
        Spot left = face ? b : a;
        if (face) heights.Reverse();
        KitRecipe recipe;
        float y;
        Vector2 corner;
        if (face)
        {
            y = left.level;
            corner = left.at;
            recipe = EarthworkFace.Make(kit, looks, wide, heights, y, from, wear, seed);
        }
        else
        {
            y = left.level + CityPaving.Above;
            corner = left.at + outward * EarthworkWall.WallThick;
            recipe = EarthworkWall.Make(kit, looks, wide, heights, (b.level - a.level) / wide, y, walked && highest > ParapetFrom, wear, seed);
        }
        var turn = CityBlocks.Facing(front);
        blocks.kits.Add(new CityBlocks.Laid(recipe, new Vector3(corner.x, y, corner.y), turn, false));
        pieces.Add(new Piece { mid = (a.at + b.at) * 0.5f, front = front, length = wide, high = highest, y = y, foot = (a.level + b.level) * 0.5f - (face ? 0f : heights[2]), face = face, street = street, what = what });
    }

    static Spot At(List<Spot> run, float[] along, float t)
    {
        int k = 1;
        while (k < run.Count - 1 && along[k] < t) k++;
        float u = Mathf.Clamp01((t - along[k - 1]) / Mathf.Max(1e-4f, along[k] - along[k - 1]));
        Spot a = run[k - 1], b = run[k];
        return new Spot { at = Vector2.Lerp(a.at, b.at, u), level = Mathf.Lerp(a.level, b.level, u), other = Mathf.Lerp(a.other, b.other, u), stands = true };
    }
}
