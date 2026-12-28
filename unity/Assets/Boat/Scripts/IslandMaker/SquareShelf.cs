using System.Collections.Generic;
using UnityEngine;

// The shelf a city's square stands on (#1783, brief 491; the user, 2026-12-27: "If we are flattening a square we should really be flattening the earth around it ... raising with retaining walls or terraces ... cutting it into the earth"): the ground round an open place level with it out to Reach on each of Bearings bearings, at least Least past its rim (a way round it) and out to Most (a row of houses) as far as the hill lies within WallHigh of its height, so its edge follows the hill's line; it takes in whole any house that stands across its edge, stops short of a street at another height that does not come to it, and halves the room between two squares; where the hill falls away more than CliffUnder at the rim it is drawn in, and the square loses that side of its round (to LeastOfIt of it). Past its edge the ground is a bank of turf (TurfBank) up or down to the hill, but where EarthRuns found a drop worth a wall (walled, a ring of it for each terrace, and cut; 1 whole, 0 none, by bearing): there it falls a wall of WallHigh with a terrace of TerraceWide under it, up to Terraces of them, or rises in one clean face of FaceHigh leaning back by Lean with a bank over it. Found works a shelf out; StreetBeds cuts and fills the ground to it, and City/Look/EarthworksLaid stands the walls and faces on the runs.
public sealed class SquareShelf
{
    public const int Bearings = 96, SmoothPasses = 4;
    public const float Least = 4.5f, Most = 11f, WallHigh = 2.6f, TerraceWide = 3.8f, FaceHigh = 3.8f, Lean = 0.3f, BankUnder = 0.7f, HouseRoom = 1.8f, StreetOff = 1.2f, OnLand = 0.5f, LeastOfIt = 0.55f, CliffUnder = 7f, Between = 1f;
    public const int Terraces = 3;
    public const float Beyond = 26f;

    public Vector2 at;
    public float y, rim, widest;
    public readonly float[] reach = new float[Bearings];

    public static Vector2 Way(float bearing)
    {
        float a = bearing * Mathf.PI * 2f / Bearings;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    public float Reach(Vector2 d)
    {
        if (d.sqrMagnitude < 1e-6f) return reach[0];
        float t = Mathf.Repeat(Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f), 1f) * Bearings;
        int k = Mathf.FloorToInt(t);
        return Mathf.Lerp(reach[k % Bearings], reach[(k + 1) % Bearings], t - k);
    }

    public float Off(Vector2 p)
    {
        var d = p - at;
        float m = d.magnitude;
        return m > widest + Beyond ? m - widest : m - Reach(d);
    }

    public readonly float[][] walled = Weights(Terraces), cut = Weights(1);
    public readonly float[] shaved = new float[Bearings];

    static float[][] Weights(int rings)
    {
        var w = new float[rings][];
        for (int k = 0; k < rings; k++) w[k] = new float[Bearings];
        return w;
    }

    public static float On(float[] round, Vector2 d)
    {
        float t = Mathf.Repeat(Mathf.Atan2(d.y, d.x) / (Mathf.PI * 2f), 1f) * Bearings;
        int k = Mathf.FloorToInt(t);
        return Mathf.Lerp(round[k % Bearings], round[(k + 1) % Bearings], t - k);
    }

    public float Shaped(Vector2 p, float off, float hill)
    {
        if (off <= 0f) return y;
        return hill < y ? Mathf.Max(hill, y - Filled(p - at, off)) : Mathf.Min(hill, y + Cut(Mathf.Max(0f, off - On(shaved, p - at)), On(cut[0], p - at), behind));
    }

    float Filled(Vector2 d, float off)
    {
        float down = TurfBank.Past(off);
        for (int k = 0; k < Terraces && off > k * TerraceWide; k++)
        {
            float past = off - k * TerraceWide;
            down += Mathf.Lerp(Mathf.Min(WallHigh, past * TurfBank.Slope), WallHigh, On(walled[k], d));
        }
        return down;
    }

    public const float BehindTheFace = 0.55f;
    public float behind;

    public static float Cut(float off, float walled, float behind = 0f)
    {
        float turf = off * TurfBank.Slope + TurfBank.Past(off);
        return walled <= 0f ? turf : Mathf.Lerp(turf, Mathf.Min(FaceHigh, Mathf.Max(0f, off - behind) / Lean) + Mathf.Max(0f, off - FaceHigh * Lean) * TurfBank.Slope + TurfBank.Past(off), walled);
    }

    public static SquareShelf Found(System.Func<Vector2, float> hill, CityPlan plan, CityArea a, IReadOnlyList<CityStreet> streets, IReadOnlyList<SquareShelf> before)
    {
        var s = new SquareShelf { at = LevelPlaces.Middle(a), y = a.top, rim = LevelPlaces.Round(a) };
        var most = new float[Bearings];
        var least = new float[Bearings];
        for (int k = 0; k < Bearings; k++)
        {
            most[k] = s.Furthest(hill, plan, a, streets, before, Way(k), out least[k]);
            s.reach[k] = s.Laid(hill, Way(k), least[k], most[k]);
        }
        foreach (var p in plan.plots) s.Houses(p, most, least);
        for (int pass = 0; pass < SmoothPasses; pass++)
        {
            var was = (float[])s.reach.Clone();
            for (int k = 0; k < Bearings; k++) s.reach[k] = Mathf.Clamp((was[(k + Bearings - 1) % Bearings] + 2f * was[k] + was[(k + 1) % Bearings]) * 0.25f, least[k], Mathf.Max(least[k], most[k]));
        }
        foreach (float r in s.reach) s.widest = Mathf.Max(s.widest, r);
        return s;
    }

    float Furthest(System.Func<Vector2, float> hill, CityPlan plan, CityArea a, IReadOnlyList<CityStreet> streets, IReadOnlyList<SquareShelf> before, Vector2 way, out float least)
    {
        float most = rim + Most;
        least = rim + Least;
        foreach (var o in plan.areas)
        {
            if (o == a || LevelPlaces.Small(o) || !LevelPlaces.Is(o)) continue;
            float top = LevelPlaces.Set(o) ? o.top : hill(o.at), apart = Mathf.Abs(top - y) * (top > y ? 1f : TerraceWide / WallHigh);
            for (float r = rim; r < most; r += 0.5f)
            {
                float theirs = (at + way * r - LevelPlaces.Middle(o)).magnitude - LevelPlaces.Round(o);
                if (theirs - apart > r - rim) continue;
                most = Mathf.Max(rim + Between, r);
                break;
            }
        }
        foreach (var o in before)
            for (float r = rim; r < most; r += 0.5f)
                if (Mathf.Abs(o.y - y) > BankUnder && o.Off(at + way * r) <= Between + Mathf.Abs(o.y - y) / StreetTurns.EndsAt)
                {
                    most = Mathf.Max(rim, r - Between);
                    break;
                }
        foreach (var s in streets)
        {
            if (LevelPlaces.Reaches(s, a) || !s.way.Near(at)) continue;
            for (float r = rim + 1f; r < most; r += 0.5f)
            {
                if (s.way.Nearest(at + way * r, out float high) > s.way.halfWidth + StreetOff || Mathf.Abs(high - y) < BankUnder) continue;
                most = Mathf.Max(rim + Between, r);
                break;
            }
        }
        for (float r = rim + 1f; r < most; r += 0.5f)
            if (hill(at + way * r) < OnLand)
            {
                most = Mathf.Max(rim, r - 1f);
                break;
            }
        least = Mathf.Min(least, most);
        if (StreetEnds(streets, a, way)) return most;
        while (least > rim * LeastOfIt && y - hill(at + way * least) > CliffUnder) least -= 0.5f;
        if (least < rim) most = least;
        return most;
    }

    bool StreetEnds(IReadOnlyList<CityStreet> streets, CityArea a, Vector2 way)
    {
        foreach (var s in streets)
        {
            if (!LevelPlaces.Reaches(s, a)) continue;
            var pts = s.way.points;
            for (int k = 0; k < pts.Count; k++)
            {
                var d = new Vector2(pts[k].x, pts[k].z) - at;
                float along = Vector2.Dot(d, way);
                if (along > rim * LeastOfIt && along < rim + Most && Mathf.Abs(d.x * way.y - d.y * way.x) < s.way.halfWidth + StreetOff) return true;
            }
        }
        return false;
    }

    float Laid(System.Func<Vector2, float> hill, Vector2 way, float least, float most)
    {
        float r = least;
        while (r + 0.5f <= most && Mathf.Abs(hill(at + way * (r + 0.5f)) - y) <= WallHigh) r += 0.5f;
        return r;
    }

    void Houses(CityPlot p, float[] most, float[] least)
    {
        if (p.type.floating || (p.Building - at).magnitude > rim + Most + p.BuildingWidth + p.BuildingDepth) return;
        var f = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        var side = new Vector2(f.y, -f.x);
        float w = p.BuildingWidth * 0.5f + HouseRoom, d = p.BuildingDepth * 0.5f + HouseRoom, nearest = float.MaxValue, farthest = 0f;
        var spots = new List<Vector2>();
        for (int i = -4; i <= 4; i++)
            for (int j = -4; j <= 4; j++) spots.Add(p.Building + side * (w * i / 4f) + f * (d * j / 4f) - at);
        foreach (var q in spots) (nearest, farthest) = (Mathf.Min(nearest, q.magnitude), Mathf.Max(farthest, q.magnitude));
        bool room = nearest <= rim + Least;
        var with = new float[Bearings];
        foreach (var q in spots)
            for (int k = -1; k <= 2; k++)
            {
                int b = (Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(q.y, q.x) / (Mathf.PI * 2f), 1f) * Bearings) + k + Bearings) % Bearings;
                with[b] = Mathf.Max(with[b], q.magnitude);
                if (with[b] > most[b] + 0.5f) room = false;
            }
        for (int b = 0; b < Bearings; b++)
        {
            if (with[b] <= 0f) continue;
            if (room) least[b] = reach[b] = Mathf.Max(reach[b], with[b]);
            else if (nearest > rim) most[b] = reach[b] = Mathf.Max(rim, Mathf.Min(reach[b], nearest - 0.5f));
            least[b] = Mathf.Min(least[b], Mathf.Max(reach[b], rim));
        }
    }
}
