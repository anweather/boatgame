using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands between the houses of a farmstead, a hamlet or a small village, as a people's hand lays it piece by piece (HomesHand.Lay): each piece a building kit recipe put where it is asked for (Put) or at the nearest spot that is clear of houses, doors, beds, paths and what is laid already (Loose), so nothing runs through anything whatever the island; a bench only where both who sit on it have the ground under them and before them (SitsLevel).
public sealed class HomesLaying
{
    public readonly HomesLaid laid;
    public readonly GroundWorks ground;
    public readonly List<(KitRecipe recipe, Vector3 corner, float turn)> pieces = new();
    public readonly List<(Vector2 at, float reach, string what, float turn)> taken = new();
    int count;

    public HomesLaying(HomesLaid laid, GroundWorks ground)
    {
        this.laid = laid;
        this.ground = ground;
        count = laid.home.Seed % 9973;
    }

    public float High(Vector2 p) => ground.Height(p.x, p.y);

    public static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    public bool Free(Vector2 p, float reach, bool besideWays = false, float least = 0.35f)
    {
        if (High(p) < least || laid.ground.Wet(p.x, p.y)) return false;
        if (laid.ToWays(p) < (besideWays ? 0.05f : reach)) return false;
        foreach (var h in laid.houses)
        {
            if (h.Outside(p) < reach + 0.15f) return false;
            var d = p - h.Door(laid.hand);
            if (Vector2.Dot(d, h.front) is > -0.5f and < 2.4f && Mathf.Abs(Vector2.Dot(d, h.Across)) < reach + 0.75f) return false;
        }
        foreach (var b in laid.beds)
            if (b.Outside(p) < reach + 0.2f) return false;
        foreach (var t in taken)
            if (Vector2.Distance(t.at, p) < reach + t.reach) return false;
        return true;
    }

    public KitRecipe Put(string type, Vector2 at, float turn, Action<KitRecipe, int> make, float up = 0f, float level = float.NaN, bool near = false)
    {
        var r = laid.hand.Piece(type, ++count);
        r.nearOnly = near;
        make(r, count * 131 + 7);
        if (type != HomesHand.SeaLamp) HomesHand.Dark(r);
        pieces.Add((r, new Vector3(at.x, (float.IsNaN(level) ? High(at) : level) + up, at.y), turn));
        return r;
    }

    public const float SeatOff = 0.5f, FeetBefore = 0.5f, SeatsLevel = 0.3f;

    bool SitsLevel(Vector2 at, float turn)
    {
        Vector2 along = IslandShape.Compass(turn + 90f), ahead = -IslandShape.Compass(turn);
        float middle = High(at);
        foreach (float side in new[] { -SeatOff, SeatOff })
            foreach (float before in new[] { 0f, FeetBefore })
                if (Mathf.Abs(High(at + along * side + ahead * before) - middle) > SeatsLevel) return false;
        return true;
    }

    public static readonly string[] Beasts = { "a goose", "a sheep", "a goat", "a snail", "a flamingo", "a duck" };

    public static bool BeastsGoAbout;

    public bool Loose(string type, Vector2 at, float turn, float reach, Action<KitRecipe, int> make, bool near = true, bool besideWays = false, int tries = 24, float least = 0.35f)
    {
        for (int k = 0; k < tries; k++)
        {
            float a = k * 2.399f, off = k == 0 ? 0f : 0.42f * Mathf.Sqrt(k) * (0.7f + reach * 0.5f);
            var p = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
            if (!Free(p, reach, besideWays, least) || type == HomesFolk.Bench && !SitsLevel(p, turn)) continue;
            taken.Add((p, reach * 0.85f, type, turn));
            if (!BeastsGoAbout || Array.IndexOf(Beasts, type) < 0) Put(type, p, turn, make, near: near);
            return true;
        }
        return false;
    }

    public bool Long(string type, Vector2 at, float turn, float length, float reach, Action<KitRecipe, int> make, bool near = false)
    {
        for (int k = 0; k < 40; k++)
        {
            float a = k * 2.399f, off = 0.7f * Mathf.Sqrt(k), by = turn + (k % 3) * 35f;
            var p = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
            var way = IslandShape.Compass(by);
            bool clear = true;
            float first = High(p);
            for (float s = 0f; clear && s <= length; s += 0.8f) clear = Free(p + way * s, reach) && Mathf.Abs(High(p + way * s) - first) < 0.5f;
            if (!clear) continue;
            for (float s = 0f; s <= length; s += 1.1f) taken.Add((p + way * s, reach, s == 0f ? type : "", by));
            Put(type, p, by, make, near: near);
            return true;
        }
        return false;
    }

    public void Run(string type, Vector2 a, Vector2 b, float each, Action<KitRecipe, int, Vector3> make, float reach = 0.18f)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(a, b) / each));
        for (int k = 0; k < n; k++)
        {
            Vector2 p = Vector2.Lerp(a, b, k / (float)n), q = Vector2.Lerp(a, b, (k + 1f) / n);
            if (!FenceFree(p, reach) || !FenceFree(q, reach) || !FenceFree((p + q) * 0.5f, reach)) continue;
            float end = High(q) - High(p);
            if (Mathf.Abs(end) > 0.9f) continue;
            Put(type, p, 0f, (r, seed) => make(r, seed, new Vector3(q.x - p.x, end, q.y - p.y)), near: true);
        }
    }

    bool FenceFree(Vector2 p, float reach)
    {
        if (High(p) < 0.6f || laid.ToWays(p) < reach + 0.25f) return false;
        foreach (var h in laid.houses)
            if (h.Outside(p) < reach + 0.1f) return false;
        foreach (var t in taken)
            if (Vector2.Distance(t.at, p) < reach + t.reach) return false;
        return true;
    }
}
