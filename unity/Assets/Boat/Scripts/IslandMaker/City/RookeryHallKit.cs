using System;
using System.Collections.Generic;
using UnityEngine;
using static RookeryParts;

// The rookery landing's hall of the gannets (RookeryLandingKit).
public static class RookeryHallKit
{
    internal static void Hall(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = RookeryLandingKit.Front(h, 1.5f);
        f.square = 6f;
        f.lean = 0.045f;
        f.thick = 0.7f;
        f.returns = 7f;
        float middle = h.wide * 0.5f, each = 4.5f;
        const float tall = 5.4f, wide = 2.3f;
        for (int k = -1; k <= 1; k++) f.holes.Add(new FrontHole(middle + each * k, 0f, wide, tall, true));
        var panes = new List<FrontHole>();
        for (int k = 0; k < 2; k++)
            foreach (float s in new[] { -1f, 1f }) panes.Add(new FrontHole(middle + s * (8.2f + 0.02f * k), 1.4f + 3.2f * k, 0.6f, 1.3f));
        f.holes.AddRange(panes);
        RookeryParts.Wall(r, g, f, RookeryLandingKit.Lowest(h, ground), (x, y) => y > 6.5f && y < 11.4f && Mathf.Abs(x - middle) < 8.4f - 0.24f * Mathf.Abs(y - 9f) ? U((int)(x * 7f), (int)(y * 7f), 8971) < 0.7f ? Black : RookeryParts.Deep : null);
        foreach (var p in panes) RookeryParts.Window(r, g, f, p);
        for (int k = -1; k <= 1; k++) RookeryParts.Jambs(r, f, new FrontHole(middle + each * k, 0f, wide, tall, true), 0.6f);
        foreach (float x in new[] { -10.3f, -6.75f, -2.25f, 2.25f, 6.75f, 10.3f })
        {
            float high = Mathf.Abs(x) > 6f ? h.eaves : 6.2f, w = Mathf.Abs(x) > 9f ? 1.5f : 0.95f;
            r.Begin(KitPart.Post, White);
            for (float y = RookeryLandingKit.Lowest(h, ground); y < high; y += 0.55f)
            {
                float step = 0.62f * (1f - y / (high * 1.7f)) + 0.1f, jog = 0.05f * (U(h.seed + (int)(x * 4f), (int)(y * 5f), 8972) - 0.5f);
                r.Box(U(h.seed + (int)(x * 4f), (int)(y * 5f), 8973) < 0.2f ? RookeryParts.Streak : White, new Vector3(middle + x - w * 0.5f + jog, y, f.Z(Mathf.Clamp(middle + x, f.from, f.to), y) - step), new Vector3(middle + x + w * 0.5f + jog, Mathf.Min(high, y + 0.535f), f.Z(Mathf.Clamp(middle + x, f.from, f.to), y) + 0.2f));
            }
        }
        RookeryParts.Slabs(r, f, f.from, f.to, 6.1f, 0.3f, 0.75f, h.seed + 41, Black, 1.6f);
        RookeryLandingKit.Perch(g, f, 6.4f, 0.45f, h.seed + 2, 0.4f);
        Gannet(g, f, middle, 9f, h.seed);
        RookeryParts.Slabs(r, f, f.from - 0.2f, f.to + 0.2f, 11.6f, 0.3f, 0.55f, h.seed + 43, Black, 1.6f);
        RookeryParts.Brow(r, g, f, 1.25f, 1.7f, h.seed + 11, 0.8f, 6f);
        RookeryLandingKit.Perch(g, f, f.high + 1.4f, 0.2f, h.seed + 3, 0.55f);
        foreach (float x in new[] { -6.75f, -2.25f, 2.25f, 6.75f }) RookeryParts.OilBowl(r, g, new Vector3(middle + x, 0f, f.Z(middle + x, 0f) - 1.15f), 1.35f, 1.9f);
        float back = h.deep - 0.4f, x0 = 2f, x1 = h.wide - 2f, face = f.Z(middle, 1f), start = face + f.thick + 0.45f;
        var nave = new RoomForm { x0 = x0, x1 = x1, z0 = face + f.thick - 0.02f, z1 = back, y = 0f, high = 7.6f };
        RookeryRooms.Cut(r, g, nave, h.seed);
        RookeryRooms.Floored(r, nave, RookeryParts.Deep, 0.1f);
        RookeryRooms.Nave(r, g, nave, h.seed);
        r.Door(middle, wide, 3.4f, face, RookeryLandingKit.FloorTop);
        for (int k = -1; k <= 1; k++) r.Threshold(new Vector3(middle + each * k - wide * 0.5f + 0.1f, RookeryLandingKit.FloorTop, f.Z(middle + each * k, 1f)), new Vector3(middle + each * k + wide * 0.5f - 0.1f, RookeryLandingKit.FloorTop + 3.3f, start), f.Z(middle + each * k, 1f));
        r.Room(new Vector3(middle - 3.2f, RookeryLandingKit.FloorTop, start), new Vector3(middle + 3.2f, RookeryLandingKit.FloorTop + 3.3f, back - 2.6f));
        r.Within = true;
        g.within = true;
        r.Begin(KitPart.Plank, Black);
        foreach (float s in new[] { -1f, 1f })
        {
            float x = s < 0f ? x0 : x1;
            r.Box(Black, new Vector3(Mathf.Min(x, x - s * 1.1f), 0.38f, start + 0.2f), new Vector3(Mathf.Max(x, x - s * 1.1f), 0.52f, back - 1f));
            for (int k = 0; k < 4; k++) RookeryParts.OilBowl(r, g, new Vector3(x - s * 0.35f, 0.5f, Mathf.Lerp(start + 1f, back - 1.6f, k / 3f)), 1.15f, 1.3f);
        }
        r.Box(Black, new Vector3(middle - 2.4f, 0f, back - 1.9f), new Vector3(middle + 2.4f, 0.5f, back - 0.4f));
        g.Tube(new[] { new Vector3(middle, 0.5f, back - 1.1f), new Vector3(middle + 0.1f, 1.2f, back - 1.1f), new Vector3(middle, 1.9f, back - 1.1f) }, t => 0.75f * (1f - 0.85f * t), 8, (_, _) => RookeryParts.Flame);
        r.Glow(SolidShape.Dome, RookeryParts.Flame, new Vector3(middle, 1.6f, back - 1.4f), Vector3.one * 2f, Quaternion.identity);
        g.within = false;
        r.Within = false;
        RookeryLandingKit.DoorSteps(r, f, f.holes[1], ground);
    }

    static void Gannet(Grown g, FrontForm f, float middle, float y, int seed)
    {
        Vector3 P(float x, float up, float proud) => f.At(middle + x, y + up, 0.08f + proud);
        void Raised(Vector2[] line, float proud, string look)
        {
            var c = Vector2.zero;
            foreach (var p in line) c += p / line.Length;
            for (int k = 0; k < line.Length; k++)
            {
                Vector2 a = line[k], b = line[(k + 1) % line.Length];
                bool turns = (a.x - c.x) * (b.y - c.y) - (a.y - c.y) * (b.x - c.x) > 0f;
                if (turns) (a, b) = (b, a);
                g.Facet(P(a.x, a.y, 0f), P(b.x, b.y, 0f), P(c.x, c.y, proud), look);
            }
        }
        foreach (float s in new[] { -1f, 1f })
        {
            Vector2 V(float a, float b) => new(a * s, b);
            Raised(new[] { V(0.2f, 0.75f), V(2.4f, 1.55f), V(2.5f, 0.45f), V(0.3f, -0.55f) }, 0.4f, White);
            Raised(new[] { V(2.4f, 1.55f), V(4.4f, 1.2f), V(4.1f, 0.2f), V(2.5f, 0.45f) }, 0.32f, White);
            Raised(new[] { V(4.4f, 1.2f), V(5.6f, 0.55f), V(5.1f, -0.35f), V(4.1f, 0.2f) }, 0.26f, White);
            for (int k = 0; k < 4; k++) Raised(new[] { V(4.5f + 0.3f * k, 1.05f - 0.22f * k), V(4.85f + 0.3f * k, 0.9f - 0.24f * k), V(6.5f - 0.35f * k, -0.75f - 0.35f * k), V(6.2f - 0.4f * k, -0.7f - 0.3f * k) }, 0.3f, CityLooks.Soot);
            for (int k = 0; k < 5; k++) Raised(new[] { V(0.5f + 0.75f * k, 0.1f + 0.1f * k), V(1.15f + 0.75f * k, 0.16f + 0.1f * k), V(1.05f + 0.78f * k, -0.75f + 0.06f * k), V(0.6f + 0.78f * k, -0.7f + 0.06f * k) }, 0.2f, RookeryParts.Streak);
        }
        Raised(new[] { new Vector2(-0.55f, 0.75f), new Vector2(0f, 1.05f), new Vector2(0.55f, 0.75f), new Vector2(0.42f, -1f), new Vector2(0f, -2.1f), new Vector2(-0.42f, -1f) }, 0.75f, White);
        Raised(new[] { new Vector2(-0.38f, 0.85f), new Vector2(-0.3f, 1.55f), new Vector2(0f, 1.8f), new Vector2(0.3f, 1.55f), new Vector2(0.38f, 0.85f) }, 0.85f, Yolk);
        Raised(new[] { new Vector2(-0.17f, 1.6f), new Vector2(0f, 2.45f), new Vector2(0.17f, 1.6f) }, 0.6f, RookeryParts.Streak);
        Raised(new[] { new Vector2(-0.22f, -1.7f), new Vector2(0.22f, -1.7f), new Vector2(0f, -2.5f) }, 0.4f, CityLooks.Soot);
    }
}
