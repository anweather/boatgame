using System.Collections.Generic;
using UnityEngine;

// Whether a thing fits in a cottage as it is being laid out: against its wall and inside its room, before no window, clear of the door and of the other things, and with every place one uses still walked to from the door.
public static class InteriorFit
{
    public const float WalkCell = 0.1f, Body = 0.2f, UseReach = 0.4f, KeepIn = 1.1f, PartitionThick = 0.08f, GapWide = 0.8f;
    public const float Seat = 0.45f;

    public static InteriorThing Against(InteriorWork w, int room, int wall, float s, float a, float b, ThingKind k, float high, string why)
    {
        var (u0, u1, v0, v1) = w.Room(room);
        var t = new InteriorThing { kind = k, room = room, size = new Vector2(a, b), high = high, wall = true, why = why };
        switch (wall)
        {
            case 0: t.at = new Vector2(s, v0 + b * 0.5f); t.facing = 0f; break;
            case 1: t.at = new Vector2(s, v1 - b * 0.5f); t.facing = 180f; break;
            case 2: t.at = new Vector2(u0 + b * 0.5f, s); t.facing = 90f; break;
            default: t.at = new Vector2(u1 - b * 0.5f, s); t.facing = 270f; break;
        }
        return t;
    }

    public static InteriorThing Free(InteriorWork w, int room, Vector2 at, float facing, float a, float b, ThingKind k, float high, string why) => new() { kind = k, room = room, at = at, facing = facing, size = new Vector2(a, b), high = high, why = why };

    public static void Used(InteriorThing t, float push, float twist)
    {
        t.at += t.Front * push;
        t.pushed = Mathf.Abs(push);
        t.facing += twist;
    }

    static void Settle(InteriorWork w, InteriorThing t)
    {
        var (u0, u1, v0, v1) = w.Room(t.room);
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in t.Corners()) { lo = Vector2.Min(lo, p); hi = Vector2.Max(hi, p); }
        var shift = Vector2.zero;
        if (lo.x < u0) shift.x = u0 - lo.x + 0.005f;
        if (hi.x > u1) shift.x = u1 - hi.x - 0.005f;
        if (lo.y < v0) shift.y = v0 - lo.y + 0.005f;
        if (hi.y > v1) shift.y = v1 - hi.y - 0.005f;
        if (shift.magnitude < 0.35f) t.at += shift;
    }

    public static bool Inside((float u0, float u1, float v0, float v1) r, InteriorThing t)
    {
        foreach (var p in t.Corners())
            if (p.x < r.u0 - 0.01f || p.x > r.u1 + 0.01f || p.y < r.v0 - 0.01f || p.y > r.v1 + 0.01f) return false;
        return true;
    }

    static InteriorThing Keep(InteriorWork w) => new() { at = new Vector2((w.d0 + w.d1) * 0.5f, KeepIn * 0.5f), size = new Vector2(w.d1 - w.d0 + 0.2f, KeepIn) };

    static bool Blinds(InteriorWork w, InteriorThing t)
    {
        float bottom = t.lift, top = t.lift + t.high * Mathf.Cos(t.tipped * Mathf.Deg2Rad);
        foreach (var win in w.windows)
        {
            if (top <= win.sill + 0.02f || bottom >= win.top) continue;
            foreach (var p in t.Corners())
            {
                float off, along;
                if (win.wall == 0) { off = p.y; along = p.x; }
                else if (win.wall == 1) { off = w.D - p.y; along = p.x; }
                else if (win.wall == 2) { off = p.x; along = p.y; }
                else { off = w.L - p.x; along = p.y; }
                if (off > 0.25f) continue;
                var lo = new Vector2(float.MaxValue, float.MaxValue);
                var hi = new Vector2(float.MinValue, float.MinValue);
                foreach (var q in t.Corners()) { lo = Vector2.Min(lo, q); hi = Vector2.Max(hi, q); }
                float a0 = win.wall < 2 ? lo.x : lo.y, a1 = win.wall < 2 ? hi.x : hi.y;
                if (a1 > win.from + 0.02f && a0 < win.to - 0.02f) return true;
                break;
            }
        }
        return false;
    }

    public static bool Fit(InteriorWork w, InteriorThing t, string reachAs = null)
    {
        Settle(w, t);
        if (!Inside(w.Room(t.room), t)) return false;
        if (Blinds(w, t)) return false;
        if (t.lift <= 0f && t.room == w.doorRoom && t.Overlaps(Keep(w))) return false;
        foreach (var o in w.things)
        {
            if (o.on || t.on) continue;
            if (t.kind == ThingKind.Stool && o.kind == ThingKind.Table && t.why == Tucked) continue;
            bool clash = t.lift > 0f || o.lift > 0f ? Stacked(t, o) : true;
            if (clash && t.Overlaps(o)) return false;
        }
        w.things.Add(t);
        if (reachAs != null) w.reach.Add((t.use, reachAs));
        if (t.blocks && t.lift <= 0f && !Walkable(w))
        {
            w.things.Remove(t);
            if (reachAs != null) w.reach.RemoveAt(w.reach.Count - 1);
            return false;
        }
        return true;
    }

    static bool Stacked(InteriorThing a, InteriorThing b)
    {
        float a0 = a.lift, a1 = a.lift + a.high, b0 = b.lift, b1 = b.lift + b.high;
        return a1 > b0 && b1 > a0;
    }

    public static InteriorThing UseAt(InteriorThing t, float out_ = 0.35f)
    {
        t.use = t.at + t.Front * (t.size.y * 0.5f + out_);
        return t;
    }

    public static bool[,] Walked(InteriorLayout lay, IList<InteriorThing> things, out int nu, out int nv, out float L, out float D)
    {
        var c = lay.cottage;
        L = c.InsideWide;
        D = c.InsideDeep;
        nu = Mathf.CeilToInt(L / WalkCell);
        nv = Mathf.CeilToInt(D / WalkCell);
        var open = new bool[nu, nv];
        float P = lay.twoRooms ? lay.partitionFrom : L;
        for (int i = 0; i < nu; i++)
            for (int j = 0; j < nv; j++)
            {
                var p = new Vector2((i + 0.5f) * WalkCell, (j + 0.5f) * WalkCell);
                bool inRoom = p.y > Body - 0.02f && p.y < D - Body + 0.02f && p.x > Body - 0.02f && p.x < L - Body + 0.02f;
                if (inRoom && lay.twoRooms && p.x > P - Body && p.x < P + PartitionThick + Body)
                    inRoom = p.y > lay.gap.x + Body - 0.05f && p.y < lay.gap.y - Body + 0.05f;
                if (!inRoom) continue;
                bool free = true;
                foreach (var t in things)
                    if (t.blocks && t.lift <= 0f && !t.on && t.high > 0.15f && t.Past(p) < Body) { free = false; break; }
                open[i, j] = free;
            }
        var seen = new bool[nu, nv];
        int si = Mathf.Clamp(Mathf.FloorToInt((lay.door.from + lay.door.to) * 0.5f / WalkCell), 0, nu - 1);
        int sj = Mathf.Clamp(Mathf.FloorToInt((Body + 0.05f) / WalkCell), 0, nv - 1);
        if (!open[si, sj]) return seen;
        int wu = nu, wv = nv;
        var q = new Queue<(int, int)>();
        q.Enqueue((si, sj));
        seen[si, sj] = true;
        while (q.Count > 0)
        {
            var (i, j) = q.Dequeue();
            void Go(int a, int b)
            {
                if (a < 0 || b < 0 || a >= wu || b >= wv || seen[a, b] || !open[a, b]) return;
                seen[a, b] = true;
                q.Enqueue((a, b));
            }
            Go(i + 1, j);
            Go(i - 1, j);
            Go(i, j + 1);
            Go(i, j - 1);
        }
        return seen;
    }

    public static bool Reached(bool[,] seen, int nu, int nv, Vector2 p)
    {
        int r = Mathf.CeilToInt(UseReach / WalkCell);
        int ci = Mathf.FloorToInt(p.x / WalkCell), cj = Mathf.FloorToInt(p.y / WalkCell);
        for (int i = Mathf.Max(0, ci - r); i <= Mathf.Min(nu - 1, ci + r); i++)
            for (int j = Mathf.Max(0, cj - r); j <= Mathf.Min(nv - 1, cj + r); j++)
                if (seen[i, j] && Vector2.Distance(new Vector2((i + 0.5f) * WalkCell, (j + 0.5f) * WalkCell), p) <= UseReach) return true;
        return false;
    }

    static bool Walkable(InteriorWork w)
    {
        Sync(w);
        var seen = Walked(w.lay, w.things, out int nu, out int nv, out _, out _);
        foreach (var (at, _) in w.reach)
            if (!Reached(seen, nu, nv, at)) return false;
        return true;
    }

    public static void Sync(InteriorWork w)
    {
        w.lay.twoRooms = w.two;
        w.lay.doorRoom = w.doorRoom;
        w.lay.partitionFrom = w.P;
        w.lay.partitionTo = w.P + PartitionThick;
        w.lay.gap = new Vector2(0.2f, 0.2f + GapWide);
        w.lay.door = (w.d0, w.d1);
    }

    public static void Must(InteriorWork w, bool placed, string what)
    {
        if (!placed) w.lay.missing.Add(what);
    }

    public static IEnumerable<(int wall, float s)> Walls(InteriorWork w, int room, float a, float step = 0.2f)
    {
        var (u0, u1, v0, v1) = w.Room(room);
        int phase = Mathf.FloorToInt(w.U(31) * 4f);
        for (int n = 0; n < 4; n++)
        {
            int wall = (n + phase) % 4;
            float lo = wall < 2 ? u0 : v0, hi = wall < 2 ? u1 : v1;
            for (float s = lo + a * 0.5f + 0.05f; s <= hi - a * 0.5f - 0.05f; s += step) yield return (wall, s);
        }
    }

    public const string Tucked = "tucked under the table";
}
