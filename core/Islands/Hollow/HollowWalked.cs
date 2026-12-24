using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The kept hollow (HollowKept) walked on nothing but the shapes a body meets in the game, by the game's feet in a town (TownFeet): from the last of the dark way out on the ledge, over all that can be reached, and up a ladder when its foot is; then every way of the plan, every house in at its door, every hung house, the stair to the lamp house, every place its people stand; and whether anywhere in the hall there is nothing under one to fall on.
public sealed class HollowWalked
{
    public const float Every = 0.75f, Beside = 0.35f, Up = 0.6f, Inside = 1.15f, Under = 90f;

    public readonly TownFeet feet;
    public readonly SortedDictionary<string, (int tried, int wrong)> counted = new();
    public readonly List<string> faults = new();
    public int climbed;

    public HollowWalked(HollowKept kept, IEnumerable<WaysPiece> ways = null)
    {
        var solid = new List<(int, List<Vector3>)>();
        foreach (var p in kept.rock)
        {
            var (at, tris) = p.Stood();
            solid.Add((-2, tris.Select(t => at[t] + p.foot).ToList()));
        }
        foreach (var p in ways ?? Array.Empty<WaysPiece>())
        {
            var (corners, triangles) = p.Stood();
            solid.Add((-2, triangles.Select(t => corners[t] + p.foot).ToList()));
        }
        for (int i = 0; i < kept.cells.Count; i++)
        {
            var c = kept.cells[i].town;
            solid.Add((i, c.solidTriangles.Select(t => c.solid[t] + c.foot).ToList()));
        }
        feet = new TownFeet(solid, Array.Empty<(Vector2, Vector2)>(), (_, _) => -1000f, HollowPlan.Lake) { part = 1 };
        var begins = ways != null ? HollowLaying.OnTheLedge : HollowLaying.Begins;
        Tell("one begins in the dark way", !feet.SetDown(begins, 0.3f, 0.5f), begins, "");
        feet.Walk();
        Climb(kept.ladders);
        foreach (var w in HollowPlan.Ways) Way(w);
        foreach (var s in HollowSites.All) Home(s);
        LampHouse();
        People(kept.folk);
        Holes();
    }

    void Tell(string kind, bool wrong, Vector3 at, string what)
    {
        counted.TryGetValue(kind, out var c);
        counted[kind] = (c.tried + 1, c.wrong + (wrong ? 1 : 0));
        if (wrong) faults.Add(FormattableString.Invariant($"{kind} | {what} | {at.x:0.0} {at.y:0.0} {at.z:0.0} | {feet.Stopped(at)}"));
    }

    void Climb(List<ClimbLine> ladders)
    {
        var left = new List<ClimbLine>(ladders);
        for (bool more = true; more;)
        {
            more = false;
            foreach (var l in left.ToArray())
            {
                bool foot = feet.Been(l.before, 0.5f, Up), head = feet.Been(l.past, 0.5f, Up);
                if (!foot && !head) continue;
                left.Remove(l);
                more = true;
                climbed++;
                bool stood = foot && head || feet.SetDown(foot ? l.past : l.before, 0.45f, Up);
                Tell("a ladder", !stood, foot ? l.past : l.before, "its other end");
                feet.Walk();
            }
        }
        foreach (var l in left) Tell("a ladder", true, l.before, "neither end is reached");
    }

    void Way(HollowWay w)
    {
        for (int k = 1; k < w.at.Length; k++)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((w.at[k] - w.at[k - 1]).magnitude / Every));
            for (int i = 0; i <= n; i++)
            {
                var p = Vector3.Lerp(w.at[k - 1], w.at[k], (float)i / n);
                Tell("a way's metres", !feet.Been(p, Mathf.Max(Beside, w.wide * 0.4f), 1f), p, w.name);
            }
        }
    }

    void Home(HollowSite s)
    {
        if (s.kind == "smithy") return;
        bool came = false;
        foreach (float door in new[] { 0f, -0.24f, 0.22f }) came |= feet.Been(s.at + s.Right * (door * s.wide) + s.Into * Inside + Vector3.up * 0.1f, 0.3f, 0.45f);
        Tell(s.kind == "hung" ? "a hung house" : "a house by its door", !came, s.at + s.Into * Inside, s.name);
    }

    void LampHouse()
    {
        for (float t = 0.004f; t < 0.995f; t += 0.01f)
        {
            float a = (150f + 1530f * t) * Mathf.Deg2Rad;
            var p = new Vector3(33f + Mathf.Cos(a) * 9.6f, 7f + 34f * t, 45f + Mathf.Sin(a) * 9.6f);
            Tell("the stair to the lamp house", !feet.Been(p, 0.6f, 0.4f), p, "");
        }
    }

    void People(IReadOnlyList<TownPerson>[] folk)
    {
        foreach (var p in folk.SelectMany(h => h).Where(p => p.path == null).GroupBy(p => p.who.at).Select(g => g.First()))
            Tell("somebody's place", !feet.Near(p.who.at, 0.9f, 1.3f, 0.5f).Any(s => s.reached), p.who.at, p.who.pose.ToString());
    }

    void Holes()
    {
        var solid = HollowTown.solid;
        for (float x = -134f; x < 130f; x += 1.5f)
            for (float z = -112f; z < 146f; z += 1.5f)
            {
                var c = solid.At(x, z);
                if (c.wall < 2f || c.pillar > -1f || solid.Rock(c, x, c.floor + 1.5f, z) > -0.8f) continue;
                Tell("something underfoot", feet.Over(new Vector3(x, 0f, z), -14f, Under) == null, new Vector3(x, c.floor, z), "");
            }
    }
}
