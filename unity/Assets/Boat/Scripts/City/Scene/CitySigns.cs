using System.Collections.Generic;
using UnityEngine;

// Where a city's street signs stand and the names on each (C39, #1794): a post beside a named street a little way in from each of its ends, clear of every street. In a city made land first the post stands past the edge of any square its street opens on, never in one or in a house, and streets that meet share one post with a board for each. CityHouses draws them.
public sealed class SignPost
{
    public readonly Vector2 at;
    public readonly float foot;
    public readonly List<(string name, Vector2 along)> boards = new();

    public SignPost(Vector2 at, float foot, string name, Vector2 along)
    {
        this.at = at;
        this.foot = foot;
        boards.Add((name, along));
    }

    public static SignPost Shared(List<SignPost> posts, Vector2 at, string name)
    {
        foreach (var p in posts)
            if ((p.at - at).magnitude < CitySigns.SharedWithin && (p.boards.Count < CitySigns.BoardsMost || p.boards.Exists(b => b.name == name))) return p;
        return null;
    }

    public void Board(string name, Vector2 along)
    {
        if (!boards.Exists(b => b.name == name)) boards.Add((name, along));
    }
}

public static class CitySigns
{
    public const float SharedWithin = 7f, OffASquare = 0.5f, OffAHouse = 0.25f, FarthestOut = 30f;
    public const int BoardsMost = 4;

    public const float SignBeside = 0.6f, SignIn = 2f, SignClear = 0.4f, SignFarthestIn = 12f;

    public static int SignsMoved, SignsLeftOut;

    public static (Vector2 low, Vector2 high)[] StreetBounds(CityPlan plan)
    {
        var b = new (Vector2 low, Vector2 high)[plan.streets.Count];
        for (int i = 0; i < b.Length; i++)
        {
            var w = plan.streets[i].way;
            float lx = float.MaxValue, lz = float.MaxValue, hx = float.MinValue, hz = float.MinValue;
            foreach (var q in w.points)
            {
                lx = Mathf.Min(lx, q.x);
                lz = Mathf.Min(lz, q.z);
                hx = Mathf.Max(hx, q.x);
                hz = Mathf.Max(hz, q.z);
            }
            float pad = w.halfWidth + SignClear;
            b[i] = (new Vector2(lx - pad, lz - pad), new Vector2(hx + pad, hz + pad));
        }
        return b;
    }

    public static bool SignSpot(CityPlan plan, (Vector2 low, Vector2 high)[] bounds, Vector2 end, Vector2 along, Vector2 side, float beside, out Vector2 at)
    {
        for (float back = SignIn; back <= SignFarthestIn; back += SignIn)
            foreach (float hand in new[] { 1f, -1f })
            {
                at = end + along * back + side * (beside * hand);
                if (!OnAStreet(plan, bounds, at)) return true;
                if (back == SignIn && hand > 0f) SignsMoved++;
            }
        at = default;
        return false;
    }

    public static bool OnAStreet(CityPlan plan, (Vector2 low, Vector2 high)[] bounds, Vector2 at)
    {
        for (int i = 0; i < plan.streets.Count; i++)
        {
            if (at.x < bounds[i].low.x || at.y < bounds[i].low.y || at.x >= bounds[i].high.x || at.y >= bounds[i].high.y) continue;
            var w = plan.streets[i].way;
            if (w.Nearest(at, out _) < w.halfWidth + SignClear) return true;
        }
        return false;
    }

    public static List<SignPost> SignSpots(CityPlan plan, System.Func<Vector2, float> ground)
    {
        if (LandFirst.Takes(plan.theme)) return OutOfTheSquares(plan, ground);
        SignsMoved = SignsLeftOut = 0;
        var spots = new List<SignPost>();
        var bounds = StreetBounds(plan);
        var byName = new Dictionary<string, CityStreet>();
        foreach (var s in plan.streets)
            if (s.name != null && !byName.ContainsKey(s.name)) byName[s.name] = s;
        foreach (var sign in plan.signs)
        {
            if (sign.on != "street corner" || !byName.TryGetValue(sign.words, out var street)) continue;
            var pts = street.way.points;
            if (pts.Count < 2) continue;
            bool first = (new Vector2(pts[0].x, pts[0].z) - sign.at).sqrMagnitude < (new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z) - sign.at).sqrMagnitude;
            var end = first ? pts[0] : pts[pts.Count - 1];
            var next = first ? pts[1] : pts[pts.Count - 2];
            var along = new Vector2(next.x - end.x, next.z - end.z);
            if (along.sqrMagnitude < 1e-6f) continue;
            along.Normalize();
            var side = new Vector2(along.y, -along.x);
            if (!SignSpot(plan, bounds, new Vector2(end.x, end.z), along, side, Mathf.Max(0.6f, street.way.halfWidth) + SignBeside, out var at))
            {
                SignsLeftOut++;
                continue;
            }
            if (ground(at) < 0f && CityDecks.Afloat(plan))
            {
                SignsLeftOut++;
                continue;
            }
            spots.Add(new SignPost(at, ground(at), street.name, along));
        }
        return spots;
    }

    static List<SignPost> OutOfTheSquares(CityPlan plan, System.Func<Vector2, float> ground)
    {
        SignsMoved = SignsLeftOut = 0;
        var posts = new List<SignPost>();
        var bounds = StreetBounds(plan);
        var said = new HashSet<(CityStreet, bool)>();
        foreach (var sign in plan.signs)
        {
            if (sign.on != "street corner" || plan.streets.Find(s => s.name == sign.words && s.way.points.Count > 1) is not { } street) continue;
            var pts = street.way.points;
            bool first = (new Vector2(pts[0].x, pts[0].z) - sign.at).sqrMagnitude < (new Vector2(pts[^1].x, pts[^1].z) - sign.at).sqrMagnitude;
            if (!said.Add((street, first))) continue;
            if (!Outside(plan, bounds, posts, street, first, ground)) SignsLeftOut++;
        }
        return posts;
    }

    static bool Outside(CityPlan plan, (Vector2 low, Vector2 high)[] bounds, List<SignPost> posts, CityStreet street, bool first, System.Func<Vector2, float> ground)
    {
        float beside = Mathf.Max(0.6f, street.way.halfWidth) + SignBeside;
        for (float t = SignIn; t < Mathf.Min(FarthestOut, Mathf.Max(street.Length * 0.5f, SignIn + 0.1f)); t += SignIn)
        {
            var on = CityLines.Along(street.way, first ? t : street.Length - t, out var way);
            if (!first) way = -way;
            foreach (float hand in new[] { 1f, -1f })
            {
                var at = on + new Vector2(way.y, -way.x) * (hand * beside);
                if (InASquare(plan, at) || OnAStreet(plan, bounds, at) || InAHouse(plan, at) || ground(at) < 0f && CityDecks.Afloat(plan)) continue;
                if (SignPost.Shared(posts, at, street.name) is { } shared) shared.Board(street.name, way);
                else if (posts.Exists(p => (p.at - at).magnitude < SharedWithin)) continue;
                else posts.Add(new SignPost(at, ground(at), street.name, way));
                if (t > SignIn) SignsMoved++;
                return true;
            }
        }
        return false;
    }

    public static bool InASquare(CityPlan plan, Vector2 at) => plan.OffTheMarket(at) < OffASquare || plan.areas.Exists(a => a.radius > 0f && a.kind == CityYard.Square && a.Off(at) < OffASquare);

    static bool InAHouse(CityPlan plan, Vector2 at) => plan.plots.Exists(p =>
    {
        var d = at - p.Building;
        return Mathf.Abs(Vector2.Dot(d, p.front)) < p.BuildingDepth * 0.5f + OffAHouse && Mathf.Abs(Vector2.Dot(d, p.Side)) < p.BuildingWidth * 0.5f + OffAHouse;
    });
}
