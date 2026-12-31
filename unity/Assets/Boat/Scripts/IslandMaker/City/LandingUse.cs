using System;
using System.Collections.Generic;
using UnityEngine;

// What the square at a lashed city's landing is for (#1794, brief 570), read from the plan alone, so that whoever draws it and whoever stands its people get the same: what is landed lies heaped by the way up from the ships, is hung and gutted to one side, weighed on the great beam at the head of the way and sold from the stalls round it; a boat is mended at the edge. Each stand has its own places for those who work, keep, buy and talk there (Post). Nothing of it lies on a street, against a wall or before a door. In metres from the square's middle, to the right and inland. Drawn by City/Look/SleeperShown, its people told by City/Game/LandingWorkTold.
public sealed class LandingUse
{
    public const float QuayNear = 25f, OffAStreet = 0.4f, OffAWall = 0.8f, OffADoor = 2f, Elbow = 0.7f;

    public enum Kind { Beam, Stall, FishLine, Trestle, Heap, Baskets, Boat, Scales, Mat, Coils }

    public enum Does { Works, Keeps, Buys, Talks, Sits }

    public readonly struct Stand
    {
        public readonly Kind kind;
        public readonly Vector2 at;
        public readonly float turn;
        public readonly int number;

        public Stand(Kind kind, Vector2 at, float turn, int number) => (this.kind, this.at, this.turn, this.number) = (kind, at, turn, number);
    }

    public readonly struct Post
    {
        public readonly Vector2 at, toward;
        public readonly Does does;

        public Post(Vector2 at, Vector2 toward, Does does) => (this.at, this.toward, this.does) = (at, toward, does);
    }

    readonly struct Asked
    {
        public readonly Kind kind;
        public readonly Vector2 at;
        public readonly float turn, reach;

        public Asked(Kind kind, float x, float y, float turn, float reach) => (this.kind, at, this.turn, this.reach) = (kind, new Vector2(x, y), turn, reach);
    }

    static readonly Asked[] Wanted =
    {
        new(Kind.Beam, 0.4f, 6.2f, 6f, 1.6f),
        new(Kind.Stall, -7.8f, 7.2f, 44f, 1.7f), new(Kind.Stall, -3.2f, 11f, 14f, 1.7f), new(Kind.Stall, 3.4f, 10.9f, -12f, 1.7f), new(Kind.Stall, 8.6f, 7.6f, -48f, 1.7f),
        new(Kind.FishLine, -10.2f, -0.6f, 8f, 1.4f), new(Kind.FishLine, -9.8f, -3.6f, 5f, 1.4f),
        new(Kind.Trestle, -6.2f, 2.2f, 6f, 1f),
        new(Kind.Heap, -6.1f, -7.6f, 20f, 0.9f), new(Kind.Heap, -7.9f, -6.2f, 75f, 0.9f), new(Kind.Baskets, -5.9f, -4.7f, 10f, 0.7f), new(Kind.Baskets, 5.6f, 1.6f, 130f, 0.7f),
        new(Kind.Boat, 10.6f, 0.6f, 62f, 1.8f), new(Kind.Scales, 7.2f, 3.5f, 30f, 0.7f), new(Kind.Mat, -4.9f, 5.6f, 25f, 1.1f), new(Kind.Mat, 5.2f, 5.7f, -30f, 1.1f), new(Kind.Coils, -9.6f, -7.4f, 0f, 0.7f),
    };

    static readonly Dictionary<Kind, (float x, float y, float tx, float ty, Does does)[]> Places = new()
    {
        [Kind.Beam] = new[] { (-2.3f, -1.1f, -1.7f, 0f, Does.Works), (2.4f, -0.9f, 1.7f, 0f, Does.Works), (0.1f, -2.1f, 0f, 0f, Does.Keeps), (-1f, -3f, 0f, 0f, Does.Buys), (1.3f, -2.9f, -1f, -3f, Does.Talks), (3.4f, -1.9f, 1.7f, 0f, Does.Buys) },
        [Kind.Stall] = new[] { (0.1f, 0.95f, 0f, -1f, Does.Keeps), (-0.6f, -1.35f, -0.4f, 0f, Does.Buys), (0.75f, -1.7f, 0.3f, 0f, Does.Buys) },
        [Kind.FishLine] = new[] { (-1.3f, -0.75f, -1.2f, 0f, Does.Works), (1.1f, 0.8f, 1f, 0f, Does.Works) },
        [Kind.Trestle] = new[] { (-0.7f, -0.8f, -0.6f, 0f, Does.Works), (0.6f, -0.85f, 0.6f, 0f, Does.Works), (0.1f, 0.85f, 0f, 0f, Does.Works) },
        [Kind.Heap] = new[] { (0.9f, -0.9f, 0f, 0f, Does.Works), (-1.1f, 0.5f, 0f, 0f, Does.Works) },
        [Kind.Baskets] = new[] { (0.2f, -0.9f, 0.2f, 0f, Does.Works), (1.3f, 0.4f, 0.2f, 0f, Does.Talks) },
        [Kind.Boat] = new[] { (-1.6f, 0.9f, 0f, 0.6f, Does.Works), (1.5f, -1f, 0f, -0.8f, Does.Works) },
        [Kind.Scales] = new[] { (-0.95f, 0.2f, 0f, 0f, Does.Works) },
        [Kind.Mat] = new[] { (0.1f, 1.25f, 0f, -2f, Does.Sits), (-0.3f, -1.5f, 0f, 0f, Does.Buys) },
        [Kind.Coils] = new[] { (-0.9f, -0.5f, 0f, 0f, Does.Sits) },
    };

    public readonly List<Stand> stands = new();
    public readonly List<Post> posts = new();
    public CityArea square;

    public static LandingUse Of(CityPlan plan, IslandShape shape)
    {
        var use = new LandingUse();
        if (!plan.lashed || shape == null || shape.lived == null || !SleepingBody.Is(shape.recipe)) return use;
        use.square = plan.areas.Find(a => a.radius > 0f && a.kind != "market" && IsThe(plan, a));
        if (use.square == null) return use;
        Vector2 inland = -plan.seaward, right = new(inland.y, -inland.x);
        for (int k = 0; k < Wanted.Length; k++) use.Try(plan, Wanted[k], right, inland, k);
        return use;
    }

    public static bool IsThe(CityPlan plan, CityArea a) => (a.at - plan.quay).magnitude < a.radius + QuayNear;

    void Try(CityPlan plan, Asked w, Vector2 right, Vector2 inland, int number)
    {
        float size = square.radius / 14f, c = Mathf.Cos(w.turn * Mathf.Deg2Rad), s = Mathf.Sin(w.turn * Mathf.Deg2Rad);
        var at = square.at + (right * w.at.x + inland * w.at.y) * size;
        if (!Clear(plan, at, w.reach)) return;
        Vector2 x = right * c + inland * s, y = inland * c - right * s;
        stands.Add(new Stand(w.kind, at, Mathf.Atan2(-x.y, x.x) * Mathf.Rad2Deg, number));
        foreach (var p in Places[w.kind])
        {
            var on = at + x * p.x + y * p.y;
            if (Clear(plan, on, 0f) && !posts.Exists(o => (o.at - on).magnitude < Elbow)) posts.Add(new Post(on, at + x * p.tx + y * p.ty, p.does));
        }
    }

    static bool Clear(CityPlan plan, Vector2 p, float reach)
    {
        foreach (var s in plan.streets)
            if (s.way.Near(p) && s.way.Nearest(p, out _) < s.way.halfWidth + reach + (reach > 0f ? OffAStreet : -s.way.halfWidth * 0.45f)) return false;
        foreach (var l in plan.plots)
            if (new SquareOblong(l.at, l.front, l.width, l.depth).Off(p) < reach + OffAWall || (l.Door - p).magnitude < reach + OffADoor) return false;
        return true;
    }
}
