using System.Collections.Generic;
using UnityEngine;
using static InteriorFit;

// The furniture a cottage's household needs, where its use puts it: the hearth on the gable, the warm bed beside it and a chest at its foot, the table under a window, seats, a shelf of crocks, more beds and a cradle.
public static class InteriorFurniture
{
    public const float TableHigh = 0.75f, ShelfHigh = 1.3f;
    const string OthersBed = "a bed for the others";

    public static void Hearth(InteriorWork w)
    {
        float a = Mathf.Min(1.3f, w.D - 0.8f);
        var t = UseAt(Against(w, 0, 2, w.D * 0.5f, a, 0.75f, ThingKind.Hearth, 0.5f, "on the gable wall"));
        bool ok = Fit(w, t, "the hearth");
        Must(w, ok, "hearth");
        if (!ok) return;
        w.hearth = t;
        w.lay.worn.Add((t.use, 0.6f));
        var pot = Free(w, 0, t.at + t.Along * (0.25f * w.H(1)) + t.Front * 0.08f, 360f * w.U(2), 0.36f, 0.36f, ThingKind.Pot, 0.32f, "on the fire");
        pot.lift = t.high;
        pot.on = true;
        w.things.Add(pot);
        if (w.c.standing != Standing.Low || w.U(3) < 0.5f)
        {
            var kettle = Free(w, 0, t.at + t.Along * (a * 0.38f * Mathf.Sign(w.H(4) + 0.01f)) + t.Front * 0.22f, 360f * w.U(5), 0.26f, 0.26f, ThingKind.Kettle, 0.24f, "at the hearth's edge");
            kettle.lift = t.high;
            kettle.on = true;
            w.things.Add(kettle);
        }
    }

    static float HearthEnd(InteriorWork w) => w.hearth != null ? w.hearth.size.y + 0.05f : 0f;

    public static bool WarmBed(InteriorWork w)
    {
        const float a = 1.95f, b = 1.25f;
        var tries = new List<(int wall, float s)> { (1, a * 0.5f), (1, HearthEnd(w) + a * 0.5f), (2, w.D - a * 0.5f), (0, a * 0.5f), (0, HearthEnd(w) + a * 0.5f) };
        for (float s = HearthEnd(w) + a * 0.5f + 0.2f; s < w.L; s += 0.2f) tries.Add((1, s));
        for (float s = HearthEnd(w) + a * 0.5f + 0.2f; s < w.L; s += 0.2f) tries.Add((0, s));
        for (float s = a * 0.5f; s < w.D - a * 0.5f; s += 0.2f) tries.Add((3, s));
        foreach (var (wall, s) in tries)
        {
            var t = UseAt(Against(w, 0, wall, s, a, b, ThingKind.BoxBed, 1.6f, "the warm corner"));
            if (Fit(w, t, "the warm bed"))
            {
                w.warmBed = t;
                w.lay.worn.Add((t.use, 0.45f));
                return true;
            }
        }
        Must(w, false, "warm bed");
        return false;
    }

    public static void Chest(InteriorWork w, InteriorThing bed, int k)
    {
        if (bed == null) return;
        const float a = 0.9f, b = 0.5f;
        var tries = new List<InteriorThing>();
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1f : -1f;
            var at = bed.at + bed.Along * sign * (bed.size.x * 0.5f + a * 0.5f + 0.06f) - bed.Front * (bed.size.y - b) * 0.5f;
            tries.Add(Free(w, bed.room, at, bed.facing, a, b, ThingKind.Chest, 0.5f, "at the bed's foot"));
        }
        tries.Sort((p, q) => q.at.x.CompareTo(p.at.x));
        foreach (var t in tries)
        {
            t.wall = true;
            Used(t, 0.02f + 0.06f * w.U(k + 11), 3f * w.H(k + 12));
            if (w.U(k + 13) < 0.3f) t.open = 0.6f + 0.4f * w.U(k + 14);
            UseAt(t);
            if (Fit(w, t, "the chest")) return;
        }
        foreach (var (wall, s) in Walls(w, bed.room, a, 0.15f))
        {
            var t = Against(w, bed.room, wall, s, a, b, ThingKind.Chest, 0.5f, "near the bed");
            if (Vector2.Distance(t.at, bed.at) > 2.6f) continue;
            Used(t, 0.02f + 0.06f * w.U(k + 15), 3f * w.H(k + 16));
            UseAt(t);
            if (Fit(w, t, "the chest")) return;
        }
        if (k == 0) Must(w, false, "chest");
    }

    public static void Table(InteriorWork w)
    {
        var hh = w.lay.household;
        float wanted = hh.Sitters > 4 || w.c.standing == Standing.High ? 1.5f : hh.Alone ? 0.9f : 1.2f;
        foreach (var (a, b) in new[] { (wanted, 0.7f), (Mathf.Min(wanted, 0.95f), 0.6f) })
            if (Table(w, a, b)) return;
        Must(w, false, "table");
    }

    static bool Table(InteriorWork w, float a, float b)
    {
        var wins = w.windows.FindAll(x => x.wall != 2 && (x.wall == 3 ? !w.two : x.from < w.Room(0).u1 - 0.3f));
        wins.Sort((x, y) => Rank(x.wall).CompareTo(Rank(y.wall)));
        foreach (var win in wins)
        {
            float mid = (win.from + win.to) * 0.5f;
            for (int k = 0; k < 17; k++)
            {
                float s = mid + (k % 2 == 0 ? 1f : -1f) * 0.1f * ((k + 1) / 2);
                if (s + a * 0.5f < win.from + 0.3f || s - a * 0.5f > win.to - 0.3f) continue;
                var t = Against(w, 0, win.wall, s, a, b, ThingKind.Table, TableHigh, "under the window");
                Used(t, 0.03f + 0.12f * w.U(21), 4f * w.H(22));
                UseAt(t, 0.45f);
                if (Fit(w, t, "the table"))
                {
                    w.table = t;
                    w.lay.worn.Add((t.use, 0.7f));
                    return true;
                }
            }
        }
        for (int wall = 1; wall < 4; wall += 2)
            for (float s = a * 0.5f + 0.1f; s < (wall == 1 ? w.Room(0).u1 : w.D) - a * 0.5f; s += 0.2f)
            {
                var t = Against(w, 0, wall, s, a, b, ThingKind.Table, TableHigh, "against the wall, no window");
                Used(t, 0.05f + 0.1f * w.U(23), 4f * w.H(24));
                UseAt(t, 0.45f);
                if (Fit(w, t, "the table")) { w.table = t; return true; }
            }
        return false;
    }

    static int Rank(int wall) => wall == 0 ? 0 : wall == 1 ? 1 : 2;

    public static void Seats(InteriorWork w, CottageHousehold hh)
    {
        if (hh.Alone)
        {
            Must(w, Stools(w, 1) == 1, "the one stool");
            return;
        }
        int seats = 0;
        bool chair = w.c.standing == Standing.High || hh.old > 0 || (w.c.standing == Standing.Middle && w.U(41) < 0.5f);
        if (chair && w.hearth != null)
            for (int k = 0; k < 6; k++)
            {
                float side = (k % 2 == 0 ? 1f : -1f) * (w.H(42) > 0f ? 1f : -1f);
                var at = new Vector2(w.hearth.size.y + 0.55f + 0.1f * (k / 2), w.D * 0.5f + side * (0.45f + 0.15f * (k / 2)));
                var t = Free(w, 0, at, 270f + side * (25f + 20f * w.U(43)), 0.48f, 0.48f, ThingKind.Chair, 0.9f, "by the fire");
                t.sunk = 0.02f;
                if (Fit(w, t)) { seats++; break; }
            }
        if (hh.Sitters + hh.babies >= 3)
            foreach (var (wall, s) in Walls(w, 0, 1.4f, 0.25f))
            {
                var t = Against(w, 0, wall, s, 1.4f, 0.36f, ThingKind.Bench, Seat, "against the wall");
                Used(t, 0.03f + 0.1f * w.U(44), 5f * w.H(45));
                t.sunk = 0.02f;
                if (Fit(w, t))
                {
                    w.lay.worn.Add((t.at + t.Front * 0.5f, 0.55f));
                    seats += 2;
                    break;
                }
            }
        int want = Mathf.Max(1, hh.Sitters - seats);
        int got = Stools(w, want);
        Must(w, got >= want, $"{want - got} stool(s)");
    }

    static int Stools(InteriorWork w, int want)
    {
        int got = 0;
        var spots = new List<(Vector2 at, float facing, string why)>();
        if (w.table != null)
        {
            var tf = w.table;
            for (int k = 0; k < 5; k++)
            {
                float along = (k % 2 == 0 ? 1f : -1f) * 0.42f * ((k + 1) / 2);
                if (Mathf.Abs(along) > tf.size.x * 0.5f) continue;
                spots.Add((tf.at + tf.Front * (tf.size.y * 0.5f + 0.25f) + tf.Along * along, tf.facing + 180f, "pulled out from the table"));
            }
            spots.Add((tf.at + tf.Along * (tf.size.x * 0.5f + 0.3f), tf.facing - 90f, "at the table's end"));
            spots.Add((tf.at - tf.Along * (tf.size.x * 0.5f + 0.3f), tf.facing + 90f, "at the table's end"));
        }
        if (w.hearth != null)
            for (int k = 0; k < 4; k++)
                spots.Add((new Vector2(w.hearth.size.y + 0.4f + 0.3f * (k / 2), w.D * 0.5f + (k % 2 == 0 ? 0.9f : -0.9f)), 270f, "by the fire"));
        for (int room = 0; room < (w.two ? 2 : 1); room++)
            foreach (var (wall, s) in Walls(w, room, 0.4f, 0.35f))
            {
                var g = Against(w, room, wall, s, 0.36f, 0.36f, ThingKind.Stool, Seat, room == 0 ? "against the wall" : "in the chamber");
                spots.Add((g.at, g.facing, g.why));
            }
        if (w.table != null)
            for (int k = -1; k <= 1; k += 2)
                spots.Add((w.table.at + w.table.Front * (w.table.size.y * 0.5f - 0.05f) + w.table.Along * (0.25f * k), w.table.facing + 180f, Tucked));
        int n = 0;
        foreach (var (at, facing, why) in spots)
        {
            if (got >= want) break;
            n++;
            var t = Free(w, why == "in the chamber" ? 1 : 0, at, facing, 0.36f, 0.36f, ThingKind.Stool, Seat, why);
            bool tipped = w.lay.household.children > 0 && got == 1 && w.U(50 + n) < 0.35f;
            if (why == Tucked) Used(t, 0f, 8f * w.H(70 + n));
            else Used(t, -(0.05f + 0.35f * w.U(60 + n)), 35f * w.H(70 + n));
            t.sunk = 0.015f;
            if (tipped)
            {
                t.tipped = 90f;
                t.size = new Vector2(0.36f, Seat);
                t.high = 0.36f;
                t.why = "knocked over";
            }
            if (Fit(w, t)) got++;
        }
        return got;
    }

    public static void Shelf(InteriorWork w, CottageHousehold hh)
    {
        int crocks = 2 + Mathf.FloorToInt(w.U(81) * (w.c.standing == Standing.Low ? 2f : 3f));
        bool placed = false;
        var spots = new List<(int room, int wall, float s)>();
        for (int room = 0; room < (w.two ? 2 : 1); room++)
            foreach (var (wall, s) in Walls(w, room, 1.0f, 0.2f)) spots.Add((room, wall, s));
        foreach (var (room, wall, s) in spots)
        {
            if (room == 0 && wall == 2 && w.hearth != null && Mathf.Abs(s - w.hearth.at.y) < w.hearth.size.x * 0.5f + 0.6f) continue;
            if (room == 0 && wall == 0 && s + 0.5f > w.d0 - 0.1f && s - 0.5f < w.d1 + 0.1f) continue;
            var t = Against(w, room, wall, s, 1.0f, 0.28f, ThingKind.Shelf, 0.04f, "on the wall");
            t.lift = ShelfHigh;
            t.blocks = false;
            if (!Fit(w, t)) continue;
            placed = true;
            for (int k = 0; k < crocks; k++)
            {
                var cr = Free(w, room, t.at + t.Along * (-0.36f + 0.72f * (k + 0.5f) / crocks + 0.04f * w.H(82 + k)) + t.Front * (0.01f + 0.02f * w.U(90 + k)), t.facing + 40f * w.H(95 + k), 0.18f, 0.18f, ThingKind.Crock, 0.24f, "on the shelf");
                cr.lift = ShelfHigh + 0.04f;
                cr.on = true;
                w.things.Add(cr);
            }
            break;
        }
        Must(w, placed, "shelf");
        if (w.c.standing == Standing.High)
            foreach (var (wall, s) in Walls(w, 0, 1.2f, 0.25f))
            {
                var t = Against(w, 0, wall, s, 1.2f, 0.45f, ThingKind.Dresser, 1.8f, "against the wall");
                Used(t, 0.02f, 1.5f * w.H(99));
                UseAt(t);
                if (Fit(w, t)) break;
            }
    }

    public static void Beds(InteriorWork w, CottageHousehold hh)
    {
        int more = hh.BedsWanted - 1;
        const float a = 1.9f, b = 1.2f;
        for (int n = 0; n < more; n++)
        {
            bool done = false;
            for (int room = w.two ? 1 : 0; room >= 0 && !done; room--)
                foreach (var (wall, s) in Walls(w, room, a, 0.15f))
                {
                    var t = UseAt(Against(w, room, wall, s, a, b, ThingKind.BoxBed, 1.6f, room == 1 ? "in the chamber" : "at the room's far end"));
                    if (Fit(w, t, "a bed"))
                    {
                        done = true;
                        if (n == 0 && room == 1) Chest(w, t, 1);
                        break;
                    }
                }
            Must(w, done, OthersBed);
        }
    }

    public static void Cradle(InteriorWork w, CottageHousehold hh)
    {
        if (hh.babies > 0)
        {
            bool ok = false;
            var near = new List<Vector2>();
            if (w.warmBed != null) near.Add(w.warmBed.use + w.warmBed.Along * 0.6f);
            if (w.warmBed != null) near.Add(w.warmBed.use - w.warmBed.Along * 0.6f);
            if (w.hearth != null) near.Add(w.hearth.use + new Vector2(0.4f, 0.8f));
            if (w.hearth != null) near.Add(w.hearth.use + new Vector2(0.4f, -0.8f));
            int n = 0;
            foreach (var at in near)
            {
                if (ok) break;
                for (int k = 0; k < 6 && !ok; k++)
                {
                    var t = Free(w, 0, at + new Vector2(0.15f * w.H(220 + n), 0.15f * w.H(221 + n)), 90f + 50f * w.H(222 + n), 0.9f, 0.5f, ThingKind.Cradle, Seat, "by the bed, rocked");
                    n++;
                    ok = Fit(w, t);
                }
            }
            for (int room = 0; room < (w.two ? 2 : 1) && !ok; room++)
                foreach (var (wall, s) in Walls(w, room, 0.9f, 0.15f))
                {
                    var t = Against(w, room, wall, s, 0.9f, 0.5f, ThingKind.Cradle, Seat, "against the wall, rocked");
                    Used(t, 0.1f + 0.15f * w.U(225), 20f * w.H(226));
                    if (ok = Fit(w, t)) break;
                }
            Must(w, ok, "cradle");
        }
    }
}
