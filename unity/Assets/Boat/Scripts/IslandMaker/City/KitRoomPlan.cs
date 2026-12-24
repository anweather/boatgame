using System.Collections.Generic;
using UnityEngine;

// A walled room furnished (C63): who lives or works there (KitHousehold), the pieces they want and where each wants to stand (KitWant: a zone of the room, against a wall or not), and the laying of them on a Cell grid of the recipe's floor, in the plot's frame: each piece where the drawn building leaves it room overhead (the kelp slopes to the ground, so a bed goes low by the wall and a lamp or a shelf where a figure stands), never in a threshold or the door's swing (the threshold and Swing past its inner end, the door's width), with a person's way from the door to the place where they use it (KitUse.from, within UseReach of a floor cell a Walker's half width clear of every piece) and at least WalkShare of the bare room's walking floor still reached; the nearest place to its zone that keeps all of that, else left out and said. The recipe's own pieces placed indoors (KitRecipe.placedInside) are left for the furnishing to lay, but those it keeps (Kept). The same recipe, wants and seed lay the same room.
public static partial class KitRoomPlan
{
    public const float Cell = 0.1f, Walker = 0.24f, UseReach = 0.25f, LeafReach = 1.1f, DoorSide = 0.2f, Gap = 0.04f, OverHead = 0.03f, FloorReach = 1.1f, WalkShare = 0.4f, BackedBy = 0.15f, OpenBehind = 0.6f, InRoomCost = 0.6f, LowestFloor = 0.06f, Highest = 2.1f;
    public const int Tries = 200, Cut = 4;

    public static readonly string[] Kept = { "try-pot hearth" };

    public static KitFurnished Furnish(KitRecipe r, KitHousehold h, string layout, IList<KitWant> wants, bool mirrored)
    {
        var f = new KitFurnished { room = r, household = h, layout = layout, mirrored = mirrored };
        foreach (var (type, from, count) in r.placedInside)
            if (System.Array.IndexOf(Kept, type) < 0)
                for (int k = 0; k < count; k++) f.dropped.Add(from + k);
        var g = GridOf(r, f.dropped);
        if (g == null)
        {
            foreach (var w in wants) f.left.Add(w.piece);
            return f;
        }
        Reached(g, out int bare);
        f.walkBare = bare;
        f.walkCells = bare;
        var froms = new List<Vector3>();
        var frame = Frame(r, g, mirrored);
        var order = new List<KitWant>();
        foreach (var w in wants) if (w.must) order.Add(w);
        foreach (var w in wants) if (!w.must) order.Add(w);
        foreach (var w in order)
        {
            var piece = BoneFurniture.Make(w.piece, w.form, h?.seed ?? r.seed);
            var info = BoneFurniture.Of(w.piece);
            if (piece == null || info == null)
            {
                f.left.Add(w.piece);
                continue;
            }
            var target = Target(frame, w.zone, f);
            if (Lay(g, f, piece, info, w, target, froms, bare)) continue;
            if (w.zone == KitZone.ByDoor && Lay(g, f, piece, info, w, Target(frame, KitZone.ByHearth, f), froms, bare)) continue;
            if (w.must && Anywhere(g, f, frame, piece, info, w, froms, bare)) continue;
            var other = w.instead != null ? BoneFurniture.Of(w.instead) : null;
            int altForm = w.piece == BoneFurniture.BedForTwo || w.piece == BoneFurniture.Platform ? 1 : 0;
            var alt = other != null ? new KitWant(w.instead, altForm, w.zone, w.must) : w;
            if (other != null && (Lay(g, f, BoneFurniture.Make(w.instead, altForm, h?.seed ?? r.seed), other, alt, target, froms, bare) || Anywhere(g, f, frame, BoneFurniture.Make(w.instead, altForm, h?.seed ?? r.seed), other, alt, froms, bare))) f.instead.Add($"{w.instead} for {w.piece}");
            else f.left.Add(w.piece);
        }
        Reached(g, out f.walkCells);
        return f;
    }

    public static string Map(KitRecipe r, KitFurnished f = null)
    {
        var g = GridOf(r, f?.dropped ?? new List<int>());
        if (g == null) return "";
        if (f != null)
            foreach (var p in f.placed)
                for (int j = 0; j < g.nz; j++)
                    for (int i = 0; i < g.nx; i++)
                        if (g.X(i) >= p.lo.x && g.X(i) <= p.hi.x && g.Z(j) >= p.lo.y && g.Z(j) <= p.hi.y) Take(g, g.Index(i, j), true);
        var seen = Reached(g, out _);
        var sb = new System.Text.StringBuilder();
        for (int j = g.nz - 1; j >= 0; j--)
        {
            for (int i = 0; i < g.nx; i++)
            {
                int k = g.Index(i, j);
                char c = !g.floor[k] ? ' ' : g.taken[k] ? '#' : g.keep[k] ? 'k' : seen[k] ? 'o' : g.room[k] ? 'r' : g.clear[k] < 0.5f ? '.' : g.clear[k] < 1f ? ':' : g.clear[k] < 1.5f ? '+' : '*';
                sb.Append(c);
            }
            sb.Append('\n');
        }
        return sb.ToString();
    }

    static bool Anywhere(Grid g, KitFurnished f, RoomFrame frame, KitRecipe piece, IndoorPiece info, KitWant w, List<Vector3> froms, int bare)
    {
        foreach (KitZone z in System.Enum.GetValues(typeof(KitZone)))
            if (z != w.zone && Lay(g, f, piece, info, w, Target(frame, z, f), froms, bare)) return true;
        return false;
    }

    public static List<string> Faults(KitFurnished f)
    {
        var faults = new List<string>();
        var g = GridOf(f.room, f.dropped);
        if (g == null) return faults;
        for (int a = 0; a < f.placed.Count; a++)
        {
            var p = f.placed[a];
            for (int b = a + 1; b < f.placed.Count; b++)
            {
                var q = f.placed[b];
                if (Mathf.Min(p.hi.x, q.hi.x) - Mathf.Max(p.lo.x, q.lo.x) > 0.01f && Mathf.Min(p.hi.y, q.hi.y) - Mathf.Max(p.lo.y, q.lo.y) > 0.01f) faults.Add($"{p.piece} overlaps {q.piece}");
            }
            var info = BoneFurniture.Of(p.piece);
            for (int j = 0; j < g.nz; j++)
                for (int i = 0; i < g.nx; i++)
                {
                    float x = g.X(i), z = g.Z(j);
                    if (x < p.lo.x || x > p.hi.x || z < p.lo.y || z > p.hi.y) continue;
                    int k = g.Index(i, j);
                    if (g.keep[k]) { faults.Add($"{p.piece} in a doorway or its door's swing at {x:0.00}, {z:0.00}"); i = g.nx; j = g.nz; continue; }
                    if (info != null && g.clear[k] < info.High(p.form)) { faults.Add($"{p.piece} into the building over it at {x:0.00}, {z:0.00} ({g.clear[k]:0.00} m clear, {info.High(p.form):0.00} m high)"); i = g.nx; j = g.nz; continue; }
                    Take(g, k, true);
                }
        }
        var seen = Reached(g, out _);
        foreach (var u in f.uses)
            if (!ReachedNear(g, seen, u.from)) faults.Add($"no way from the door to the {u.piece} ({u.pose} from {u.from.x:0.00}, {u.from.z:0.00})");
        return faults;
    }

    public static int Sleeps(KitFurnished f)
    {
        int n = 0;
        foreach (var p in f.placed)
            n += p.piece switch
            {
                BoneFurniture.Bed => 1,
                BoneFurniture.BedForTwo => 2,
                BoneFurniture.Platform => 3,
                BoneFurniture.Mat => p.form == 1 ? 2 : 1,
                _ => 0,
            };
        return n;
    }

    sealed class RoomFrame
    {
        public Vector2 lo, hi, roomLo, roomHi, door;
        public bool mirrored;
    }

    static RoomFrame Frame(KitRecipe r, Grid g, bool mirrored)
    {
        var fr = new RoomFrame { mirrored = mirrored, lo = new Vector2(float.MaxValue, float.MaxValue), hi = new Vector2(float.MinValue, float.MinValue), roomLo = new Vector2(float.MaxValue, float.MaxValue), roomHi = new Vector2(float.MinValue, float.MinValue) };
        for (int j = 0; j < g.nz; j++)
            for (int i = 0; i < g.nx; i++)
            {
                if (!g.floor[g.Index(i, j)]) continue;
                fr.lo = Vector2.Min(fr.lo, new Vector2(g.X(i), g.Z(j)));
                fr.hi = Vector2.Max(fr.hi, new Vector2(g.X(i), g.Z(j)));
            }
        foreach (var q in Walled(r))
        {
            fr.roomLo = Vector2.Min(fr.roomLo, new Vector2(q.lo.x, q.lo.z));
            fr.roomHi = Vector2.Max(fr.roomHi, new Vector2(q.hi.x, q.hi.z));
        }
        var t = MainThreshold(r);
        fr.door = new Vector2((t.lo.x + t.hi.x) * 0.5f, t.hi.z);
        return fr;
    }

    public static KitRoom MainThreshold(KitRecipe r)
    {
        var walled = Walled(r);
        foreach (var t in r.thresholds)
            foreach (var q in walled)
                if (t.hi.z >= q.lo.z - 0.1f && t.lo.x <= q.hi.x && t.hi.x >= q.lo.x) return t;
        return r.thresholds[0];
    }

    static Vector2 Target(RoomFrame fr, KitZone zone, KitFurnished f)
    {
        float l = fr.mirrored ? fr.hi.x : fr.lo.x, rt = fr.mirrored ? fr.lo.x : fr.hi.x, mx = (fr.lo.x + fr.hi.x) * 0.5f, mz = (fr.roomLo.y + fr.roomHi.y) * 0.5f;
        float side = fr.mirrored ? -1f : 1f;
        Vector2 Near(string kind, Vector2 otherwise)
        {
            for (int k = f.placed.Count - 1; k >= 0; k--)
                if (f.placed[k].piece == kind || (kind == "bench" && (f.placed[k].piece.Contains("bench") || f.placed[k].piece == BoneFurniture.SplittingHorse)))
                {
                    var c = new Vector2(f.placed[k].at.x, f.placed[k].at.z);
                    var toMid = new Vector2(mx, mz) - c;
                    return c + (toMid.sqrMagnitude > 1e-4f ? toMid.normalized : Vector2.up) * 0.8f;
                }
            return otherwise;
        }
        return zone switch
        {
            KitZone.Middle => new Vector2(mx, mz),
            KitZone.Back => new Vector2(mx, fr.hi.y),
            KitZone.Left => new Vector2(l, mz),
            KitZone.Right => new Vector2(rt, mz),
            KitZone.BackLeft => new Vector2(l, fr.hi.y),
            KitZone.BackRight => new Vector2(rt, fr.hi.y),
            KitZone.FrontLeft => new Vector2(l, fr.lo.y),
            KitZone.FrontRight => new Vector2(rt, fr.lo.y),
            KitZone.ByDoor => fr.door + new Vector2(side * 1f, 0.2f),
            KitZone.ByHearth => Near(BoneFurniture.Hearth, new Vector2(mx, mz)),
            KitZone.ByTable => Near(f.placed.Exists(p => p.piece == BoneFurniture.LongTable) ? BoneFurniture.LongTable : BoneFurniture.Table, new Vector2(mx, mz)),
            KitZone.ByBench => Near("bench", new Vector2(mx, mz)),
            _ => new Vector2(mx, mz),
        };
    }

    static void MarkFloor(KitRecipe r, List<KitRoom> walled, Grid g, List<KitSolid> floors)
    {
        for (int j = 0; j < g.nz; j++)
            for (int i = 0; i < g.nx; i++)
            {
                int k = g.Index(i, j);
                float x = g.X(i), z = g.Z(j);
                g.clear[k] = Highest;
                bool onFloor = floors.Count == 0;
                foreach (var s in floors)
                {
                    s.Bounds(out var lo, out var hi);
                    if (x >= lo.x && x <= hi.x && z >= lo.z && z <= hi.z) { onFloor = true; break; }
                }
                bool near = false;
                foreach (var q in walled)
                    if (q.Holds(x, z, FloorReach)) { near = true; break; }
                g.floor[k] = onFloor && near;
                foreach (var q in walled)
                    if (q.Holds(x, z)) { g.room[k] = true; break; }
                foreach (var t in r.thresholds)
                {
                    if (t.Holds(x, z)) g.room[k] = true;
                    if (x >= t.lo.x - DoorSide && x <= t.hi.x + DoorSide && z >= Mathf.Min(t.lo.z, t.Face) && z <= Mathf.Max(t.hi.z, t.Face + LeafReach)) g.keep[k] = true;
                }
            }
    }

    static void MarkClear(KitRecipe r, float floorY, Grid g, HashSet<int> gone, List<KitSolid> over)
    {
        var keptInside = new HashSet<KitSolid>();
        for (int k = 0; k < r.inside.Count; k++) if (!gone.Contains(k)) keptInside.Add(r.inside[k]);
        foreach (var s in over)
        {
            s.Bounds(out var lo, out var hi);
            if (keptInside.Contains(s) && lo.y < floorY + 1f)
                for (int j = Mathf.Max(0, g.J(lo.z)); j <= Mathf.Min(g.nz - 1, g.J(hi.z)); j++)
                    for (int i = Mathf.Max(0, g.I(lo.x)); i <= Mathf.Min(g.nx - 1, g.I(hi.x)); i++) Take(g, g.Index(i, j), true);
            int i0 = Mathf.Max(0, g.I(lo.x)), i1 = Mathf.Min(g.nx - 1, g.I(hi.x)), j0 = Mathf.Max(0, g.J(lo.z)), j1 = Mathf.Min(g.nz - 1, g.J(hi.z));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    int k = g.Index(i, j);
                    for (float y = floorY + LowestFloor + 0.02f; y < g.clear[k] + floorY; y += Cell)
                        if (InSolid(s, new Vector3(g.X(i), y, g.Z(j))))
                        {
                            g.clear[k] = y - floorY;
                            break;
                        }
                }
        }
    }

    static bool Lay(Grid g, KitFurnished f, KitRecipe piece, IndoorPiece info, KitWant w, Vector2 target, List<Vector3> froms, int bare)
    {
        float need = info.Clear(w.form) + OverHead;
        var tried = new List<(float score, int i, int j, int turn)>();
        for (int turn = 0; turn < 4; turn++)
        {
            bool across = turn % 2 == 1;
            float fw = across ? piece.depth : piece.frontage, fd = across ? piece.frontage : piece.depth;
            int ni = Mathf.CeilToInt((fw + Gap) / Cell), nj = Mathf.CeilToInt((fd + Gap) / Cell);
            for (int j = 0; j + nj <= g.nz; j++)
                for (int i = 0; i + ni <= g.nx; i++)
                {
                    if (!Fits(g, i, j, ni, nj, need, out int inRoom)) continue;
                    var c = new Vector2(g.x0 + (i + ni * 0.5f) * Cell, g.z0 + (j + nj * 0.5f) * Cell);
                    float score = (c - target).magnitude + InRoomCost * inRoom * Cell * Cell;
                    if (info.backed && !Backed(g, c, turn, piece, info.High(w.form))) score += OpenBehind;
                    tried.Add((score, i, j, turn));
                }
        }
        tried.Sort((a, b) => a.score != b.score ? a.score.CompareTo(b.score) : a.turn != b.turn ? a.turn.CompareTo(b.turn) : a.j != b.j ? a.j.CompareTo(b.j) : a.i.CompareTo(b.i));
        int tries = 0;
        Reached(g, out int before, out int walkBefore);
        foreach (var (_, i, j, turn) in tried)
        {
            if (tries++ >= Tries) break;
            bool across = turn % 2 == 1;
            float fw = across ? piece.depth : piece.frontage, fd = across ? piece.frontage : piece.depth;
            int ni = Mathf.CeilToInt((fw + Gap) / Cell), nj = Mathf.CeilToInt((fd + Gap) / Cell);
            var c = new Vector3(g.x0 + (i + ni * 0.5f) * Cell, g.floorY, g.z0 + (j + nj * 0.5f) * Cell);
            var by = Quaternion.Euler(0f, turn * 90f, 0f);
            var to = c - by * new Vector3(piece.frontage * 0.5f, 0f, piece.depth * 0.5f);
            var uses = new List<KitUse>();
            foreach (var u in BoneFurniture.UsesOf(piece, info)) uses.Add(new KitUse(to + by * u.at, to + by * u.from, u.facing + turn * 90f, u.pose, u.piece));
            KitRoomPlan.Mark(g, i, j, ni, nj, true);
            var seen = Reached(g, out int count, out int walkAfter);
            bool ok = count >= WalkShare * bare && walkAfter - count <= walkBefore - before + Cut;
            foreach (var p in froms) ok &= ReachedNear(g, seen, p);
            foreach (var u in uses) ok &= ReachedNear(g, seen, u.from);
            if (!ok)
            {
                KitRoomPlan.Mark(g, i, j, ni, nj, false);
                continue;
            }
            foreach (var u in uses)
            {
                froms.Add(u.from);
                f.uses.Add(u);
            }
            f.placed.Add(new KitPlaced { piece = w.piece, form = w.form, zone = w.zone, at = c, turn = turn * 90f, lo = new Vector2(c.x - fw * 0.5f, c.z - fd * 0.5f), hi = new Vector2(c.x + fw * 0.5f, c.z + fd * 0.5f), recipe = piece });
            foreach (var s in piece.near) f.solids.Add(s.Moved(by, to, -1));
            return true;
        }
        return false;
    }

    static bool Backed(Grid g, Vector2 c, int turn, KitRecipe piece, float high)
    {
        var by = Quaternion.Euler(0f, turn * 90f, 0f);
        var back = by * new Vector3(0f, 0f, piece.depth * 0.5f + BackedBy);
        var side = by * new Vector3(piece.frontage * 0.3f, 0f, 0f);
        int open = 0;
        foreach (var s in new[] { -1f, 0f, 1f })
        {
            var p = new Vector3(c.x, 0f, c.y) + back + side * s;
            int i = g.I(p.x), j = g.J(p.z);
            if (g.In(i, j) && g.floor[g.Index(i, j)] && g.clear[g.Index(i, j)] > high + 0.3f) open++;
        }
        return open <= 1;
    }
}
