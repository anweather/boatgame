using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static PersonThings;

// What a great city's people work at (#566): a hammer comes down on a plank on a trestle, a scraper goes over a hide on its beam, a rope runs between two hands from the block it hangs in to the coil it falls on, fish go onto a line, a basket is packed on a table, a stick digs in a bed, a rake draws in a heap of what the city rakes. One stands before whoever works, in the measure of their own body, at the very place the act's hands and tools come to (WorkStandsTests), and none has more than Most triangles. Who has no room before them does something else (CityActs.NoRoom).
public enum WorkStand { None, Trestle, Beam, Hoist, Line, Table, Bed, Heap }

public static class WorkStands
{
    public const int Most = 96;
    public const float Reach = 0.95f, Strikes = 0.865f;

    static readonly Dictionary<PersonAct, WorkStand> of = new()
    {
        [PersonActs.Of("hammering")] = WorkStand.Trestle, [PersonActs.Of("scraping a hull")] = WorkStand.Beam, [PersonActs.Of("paying out a rope, standing")] = WorkStand.Hoist, [PersonActs.Of("hanging fish, standing")] = WorkStand.Line,
        [PersonActs.Of("packing a basket, standing")] = WorkStand.Table, [PersonActs.Of("digging, on the heels")] = WorkStand.Bed, [ActsInTown.On(TownHold.Raking, PersonThing.HayRake)] = WorkStand.Heap,
    };

    static readonly Dictionary<(WorkStand, int), HeldShape> made = new();

    public static WorkStand Of(PersonAct act) => of.TryGetValue(act, out var s) ? s : WorkStand.None;

    public static HeldShape Shape(WorkStand s, CityCloaks city)
    {
        var of = s switch { WorkStand.Heap => city.raked, WorkStand.Bed => city.dug, _ => wood };
        var key = (s, of.r << 16 | of.g << 8 | of.b);
        lock (made)
        {
            if (!made.TryGetValue(key, out var shape)) made[key] = shape = Make(new HeldShape(), s, of);
            return shape;
        }
    }

    static HeldShape Make(HeldShape s, WorkStand what, Color32 of)
    {
        Vector3 V(float x, float y, float z) => new(x, y, z);
        switch (what)
        {
            case WorkStand.Trestle:
                ThingsInTown.Box(s, V(0f, Strikes - 0.02f, 0.68f), V(0.06f, 0.02f, 0.25f), pale);
                ThingsInTown.Box(s, V(0f, Strikes - 0.085f, 0.72f), V(0.36f, 0.045f, 0.07f), wood);
                foreach (float x in new[] { -0.28f, 0.28f })
                    foreach (float z in new[] { -0.2f, 0.2f }) s.Tube(V(x, Strikes - 0.1f, 0.72f), V(x * 1.12f, 0f, 0.72f + z), 0.026f, 0.026f, 4, wood, false, false);
                return s;
            case WorkStand.Beam:
                Slab(s, V(0f, 0.96f, 0.44f), V(0f, 0.36f, 1.04f), 0.2f, 0.035f, straw, wood);
                foreach (float x in new[] { -0.16f, 0.16f })
                {
                    s.Tube(V(x, 0.86f, 0.5f), V(x * 1.3f, 0f, 0.62f), 0.026f, 0.026f, 4, wood, false, false);
                    s.Tube(V(x, 0.38f, 0.98f), V(x * 1.3f, 0f, 1f), 0.026f, 0.026f, 4, wood, false, false);
                }
                return s;
            case WorkStand.Hoist:
                s.Tube(V(-0.5f, 0f, 0.5f), V(-0.5f, 2.34f, 0.5f), 0.045f, 0.038f, 5, wood, false).Tube(V(-0.56f, 2.28f, 0.49f), V(0.1f, 2.28f, 0.41f), 0.03f, 0.03f, 4, wood).Tube(V(-0.5f, 1.98f, 0.5f), V(-0.2f, 2.26f, 0.45f), 0.022f, 0.022f, 3, wood, false, false);
                s.Tube(V(0.015f, 2.19f, 0.42f), V(0.015f, 2.19f, 0.48f), 0.06f, 0.06f, 6, dark).Tube(V(0.015f, 0.03f, 0.41f), V(0.015f, 2.2f, 0.41f), 0.012f, 0.012f, 3, hemp, false, false);
                return s.Tube(V(0.015f, 0f, 0.44f), V(0.015f, 0.07f, 0.44f), 0.2f, 0.17f, 7, hemp, false);
            case WorkStand.Line:
                foreach (float x in new[] { -0.7f, 0.7f }) s.Tube(V(x, 0f, 0.47f), V(x, 1.72f, 0.47f), 0.03f, 0.025f, 4, wood, false);
                s.Tube(V(-0.7f, 1.56f, 0.47f), V(0.7f, 1.56f, 0.47f), 0.008f, 0.008f, 3, hemp, false, false);
                foreach (float x in new[] { -0.55f, -0.38f, 0.36f, 0.53f }) s.Tube(V(x, 1.55f, 0.47f), V(x, 1.38f, 0.47f), 0.006f, 0.045f, 4, fish, false, false).Tube(V(x, 1.38f, 0.47f), V(x, 1.22f, 0.47f), 0.045f, 0.012f, 4, fish, false, false);
                return s;
            case WorkStand.Table:
                ThingsInTown.Box(s, V(0f, 0.82f, 0.56f), V(0.48f, 0.022f, 0.24f), pale);
                foreach (float x in new[] { -0.4f, 0.4f }) s.Tube(V(x, 0f, 0.56f), V(x, 0.8f, 0.56f), 0.035f, 0.035f, 4, wood, false, false);
                s.Tube(V(0f, 0.842f, 0.46f), V(0f, 0.99f, 0.46f), 0.13f, 0.18f, 7, straw, false, false).Tube(V(0f, 0.93f, 0.46f), V(0f, 1f, 0.46f), 0.155f, 0.05f, 5, fruit, false);
                return s.Tube(V(0.33f, 0.842f, 0.6f), V(0.33f, 0.95f, 0.6f), 0.09f, 0.1f, 6, clay, false);
            case WorkStand.Bed:
                s.Tube(V(0f, -0.02f, 0.7f), V(0f, 0.045f, 0.7f), 0.36f, 0.24f, 8, of, false);
                return s.Tube(V(-0.42f, 0f, 0.5f), V(-0.42f, 0.16f, 0.5f), 0.12f, 0.17f, 7, straw, false, false).Tube(V(-0.42f, 0.11f, 0.5f), V(-0.42f, 0.19f, 0.5f), 0.15f, 0.04f, 6, of, false);
            default:
                s.Tube(V(-0.68f, -0.02f, 0.82f), V(-0.68f, 0.17f, 0.82f), 0.36f, 0.2f, 8, of, false, false).Tube(V(-0.68f, 0.17f, 0.82f), V(-0.68f, 0.3f, 0.84f), 0.2f, 0.03f, 8, of, false);
                return s.Tube(V(0.08f, -0.03f, 0.86f), V(0.08f, 0.035f, 0.86f), 0.27f, 0.13f, 7, of, false);
        }
    }

    static void Slab(HeldShape s, Vector3 top, Vector3 foot, float half, float thick, Color32 face, Color32 side)
    {
        var way = (foot - top).normalized;
        var up = Vector3.Cross(way, Vector3.right).normalized;
        if (up.y < 0f) up = -up;
        Vector3 a = top - Vector3.right * half, b = top + Vector3.right * half, c = foot + Vector3.right * half, d = foot - Vector3.right * half, under = -up * thick;
        s.Face(a, b, c, face);
        s.Face(a, c, d, face);
        s.Face(a + under, c + under, b + under, side);
        s.Face(a + under, d + under, c + under, side);
        foreach (var (p, q) in new[] { (b, a), (c, b), (d, c), (a, d) })
        {
            s.Face(p, q, q + under, side);
            s.Face(p, q + under, p + under, side);
        }
    }
}
