using System.Collections.Generic;
using UnityEngine;
using static ChalkCityParts;

// The chalk city's buildings dressed for the great city (#1785): a wall's flint as knapped flint in its lime, darker or paler by street and a little by house, its corners and chimneys as dressed blocks, its foot as boulders, its roof's straw honey when new and grey-brown when old by the house's own age; and every opening of a recipe closed: a doorway with a boarded door shut in its frame, its straps, its ring and a stone sill, a window with its panes behind a cross of oak, its sill, its lintel and often its shutters. What it adds is fine (KitRecipe.Fine), left out past the near line, where the opening's own box still shows the door's or the pane's colour.
public static class ChalkCityDress
{
    public const float SillHigh = 0.07f, SillOut = 0.24f, Frame = 0.09f, Leaf = 1.15f, ShutterThick = 0.04f, LoftWide = 1.15f, LoftOver = 1.7f, DoorLeast = 0.8f, FootTo = 0.12f, Proud = 0.02f;
    const float Reveal = 0.05f, Bar = 0.045f, BarOut = 0.03f, Clear = 0.05f, OneShut = 0.16f, Shuttered = 0.62f;
    const int StreetSalt = 6101, HouseSalt = 6102, WindowSalt = 6103;

    static readonly string[] Walls = { CityLooks.KnappedDark, CityLooks.Knapped, CityLooks.KnappedPale };
    static readonly string[] Roofs = { CityLooks.CombedNew, CityLooks.Combed, CityLooks.Combed, CityLooks.CombedOld };

    public static int WallOf(int street, int house)
    {
        int by = Mathf.FloorToInt(Seeded.Unit(street, StreetSalt) * Walls.Length);
        float own = Seeded.Unit(house, HouseSalt);
        return Mathf.Clamp(by + (own < 0.18f ? -1 : own > 0.82f ? 1 : 0), 0, Walls.Length - 1);
    }

    public static KitRecipe Of(KitRecipe from, int street, int house)
    {
        int wall = WallOf(street, house);
        string roof = Roofs[Mathf.Clamp(from.variant.age, 0, Roofs.Length - 1)];
        var r = from.Restyled(look => look switch
        {
            Flint => Walls[wall],
            Chalk => CityLooks.ChalkBlocks,
            Sarsen => CityLooks.SarsenFoot,
            RoofStraw => roof,
            Oak => CityLooks.RoughOak,
            _ => look,
        });
        if (from.role == BuildingRole.Furniture) return r;
        r.dressed = true;
        r.tone = wall;
        var holes = new List<Hole>();
        for (int i = 0; i < r.near.Count; i++)
            if (r.near[i].look == CityLooks.Opening && Hole.Of(r, i) is { } h) holes.Add(h);
        string boards = Seeded.Unit(house, HouseSalt + 1) < 0.5f ? CityLooks.RoughOak : CityLooks.AgedOak;
        r.Begin(KitPart.Panel, CityLooks.RoughOak);
        r.Fine();
        foreach (var h in holes)
            if (h.door) Door(r, h, boards);
            else if (h.loft) Loft(r, h, boards);
            else Window(r, h, holes, boards, house);
        r.FineTo();
        return r;
    }

    public static bool Closed(KitRecipe r) => !r.near.Exists(s => s.look == CityLooks.Opening);

    readonly struct Hole
    {
        public readonly int solid;
        public readonly Vector3 lo, hi, along, outward;
        public readonly float face, wide;
        public readonly bool door, loft, faced;

        Hole(int solid, Vector3 lo, Vector3 hi, Vector3 along, Vector3 outward, float face, bool faced, bool door)
        {
            (this.solid, this.lo, this.hi, this.along, this.outward, this.face, this.faced, this.door) = (solid, lo, hi, along, outward, face, faced, door);
            wide = Mathf.Abs(Vector3.Dot(hi - lo, along));
            loft = !door && wide > LoftWide && lo.y > LoftOver;
        }

        public float From => Vector3.Dot(lo, along);

        public Vector3 At(float a, float y, float over) => along * (From + a) + Vector3.up * (lo.y + y) + outward * (face + over);

        public static Hole? Of(KitRecipe r, int i)
        {
            r.near[i].Bounds(out var lo, out var hi);
            var size = hi - lo;
            bool alongX = size.x >= size.z;
            Vector3 along = alongX ? Vector3.right : Vector3.forward, across = alongX ? Vector3.forward : Vector3.right, middle = (lo + hi) * 0.5f;
            float thick = 0f, own = Vector3.Dot(middle, across);
            for (int k = 0; k < r.near.Count; k++)
            {
                var s = r.near[k];
                if (s.shape != SolidShape.Box || Mathf.Abs(Vector3.Dot(s.at, across) - own) > 0.01f || Mathf.Abs(Vector3.Dot(s.size, across)) is var t && t is < 0.12f or > 0.8f) continue;
                if (Mathf.Abs(Vector3.Dot(s.at - middle, along)) < Vector3.Dot(s.size + size, along) * 0.5f + 0.05f) thick = Mathf.Max(thick, t);
            }
            bool Inside(Vector3 p) => r.block.Exists(b =>
            {
                b.Bounds(out var a, out var c);
                return b.shape == SolidShape.Box && p.x > a.x && p.x < c.x && p.z > a.z && p.z < c.z;
            });
            float beyond = thick * 0.5f + 0.35f;
            bool before = Inside(middle - across * beyond), behind = Inside(middle + across * beyond);
            var outward = before && !behind ? across : -across;
            bool door = lo.y < FootTo && size.y > DoorLeast || r.doors.Exists(d => Mathf.Abs(d.at.x - middle.x) < 0.4f && Mathf.Abs(d.at.y - lo.y) < 0.3f && size.y > DoorLeast);
            return new Hole(i, lo, hi, along, outward, Vector3.Dot(middle, outward) + thick * 0.5f, thick > 0f && before != behind, door);
        }
    }

    static void Box(KitRecipe r, string look, Hole h, float a0, float a1, float y0, float y1, float in_, float out_)
    {
        Vector3 p = h.At(a0, y0, in_), q = h.At(a1, y1, out_);
        r.Box(look, Vector3.Min(p, q), Vector3.Max(p, q));
    }

    static void Filled(KitRecipe r, Hole h, string look, float from)
    {
        var s = r.near[h.solid];
        Vector3 lo = h.lo + Vector3.up * from, hi = h.hi;
        r.near[h.solid] = new KitSolid(s.shape, look, s.part, (lo + hi) * 0.5f, hi - lo, s.turn, s.tris, s.course, s.bone);
        r.PlainBox(look, lo, hi);
    }

    static int Leaves(Hole h) => Mathf.Max(1, Mathf.RoundToInt((h.wide - Frame * 2f) / Leaf));

    static void Leaved(KitRecipe r, Hole h, string look, float from)
    {
        int leaves = Leaves(h);
        Filled(r, h, look, from);
        if (leaves == 1) return;
        var s = r.near[h.solid];
        float each = h.wide / leaves;
        for (int i = 0; i < leaves; i++)
        {
            Vector3 at = s.at + h.along * (each * (i + 0.5f) - h.wide * 0.5f), size = s.size - h.along * (h.wide - each);
            if (i == 0) r.near[h.solid] = new KitSolid(s.shape, look, s.part, at, size, s.turn, s.tris, s.course, s.bone);
            else r.Box(look, at - size * 0.5f, at + size * 0.5f);
        }
    }

    static float Depth(Hole h) => Vector3.Dot(h.outward, h.outward.x + h.outward.z > 0f ? h.hi : h.lo) - h.face;

    static void Door(KitRecipe r, Hole h, string boards)
    {
        float high = h.hi.y - h.lo.y, from = h.lo.y < FootTo ? SillHigh : 0f, front = Depth(h);
        Leaved(r, h, boards, from);
        if (from > 0f)
        {
            Vector3 p = h.At(-0.1f, 0f, front - 0.1f), q = h.At(h.wide + 0.1f, SillHigh, h.faced ? SillOut : 0f);
            r.Box(CityLooks.SarsenFoot, Vector3.Min(p, q), Vector3.Max(p, q));
            r.PlainBox(CityLooks.SarsenFoot, Vector3.Min(p, q), Vector3.Max(p, q));
        }
        if (!h.faced) return;
        Box(r, CityLooks.RoughOak, h, 0f, Frame, from, high - Frame, front, -Reveal);
        Box(r, CityLooks.RoughOak, h, h.wide - Frame, h.wide, from, high - Frame, front, -Reveal);
        Box(r, CityLooks.RoughOak, h, 0f, h.wide, high - Frame, high, front, -Reveal);
        Boarded(r, h, from, high - Frame, front);
    }

    static void Boarded(KitRecipe r, Hole h, float from, float to, float front)
    {
        int leaves = Leaves(h);
        float each = (h.wide - Frame * 2f) / leaves, tall = to - from;
        for (int i = 0; i < leaves; i++)
        {
            float a = Frame + each * i, hinge = i % 2 == 0 ? a + 0.02f : a + each * 0.22f, reach = each * 0.76f;
            foreach (float at in new[] { 0.16f, 0.8f }) Box(r, CityLooks.Soot, h, hinge, hinge + reach, from + tall * at, from + tall * at + 0.06f, front, front + 0.016f);
            if (i > 0) Box(r, CityLooks.RoughOak, h, a - 0.02f, a + 0.02f, from, to, front, front + 0.02f);
        }
        float ring = leaves == 1 ? Frame + each * 0.84f : Frame + each * 0.88f, y = from + Mathf.Min(1.02f, tall * 0.55f);
        Ring(r, h, ring, y, front);
        if (leaves > 1) Ring(r, h, Frame + each * 1.12f, y, front);
    }

    static void Ring(KitRecipe r, Hole h, float a, float y, float front)
    {
        Box(r, CityLooks.Soot, h, a - 0.035f, a + 0.035f, y - 0.05f, y + 0.07f, front, front + 0.02f);
        Box(r, CityLooks.Soot, h, a - 0.055f, a + 0.055f, y - 0.09f, y - 0.07f, front + 0.02f, front + 0.04f);
        Box(r, CityLooks.Soot, h, a - 0.055f, a - 0.037f, y - 0.07f, y + 0.03f, front + 0.02f, front + 0.04f);
        Box(r, CityLooks.Soot, h, a + 0.037f, a + 0.055f, y - 0.07f, y + 0.03f, front + 0.02f, front + 0.04f);
    }

    static void Loft(KitRecipe r, Hole h, string boards)
    {
        float high = h.hi.y - h.lo.y, front = Depth(h);
        Leaved(r, h, boards, 0f);
        if (!h.faced) return;
        Box(r, CityLooks.RoughOak, h, -0.08f, h.wide + 0.08f, high, high + 0.16f, front, Proud);
        Boarded(r, h, 0f, high, front);
    }

    static void Window(KitRecipe r, Hole h, List<Hole> all, string boards, int house)
    {
        float high = h.hi.y - h.lo.y, front = Depth(h);
        Filled(r, h, CityLooks.LeadedPane, 0f);
        if (!h.faced) return;
        int bars = Mathf.Max(1, Mathf.RoundToInt(h.wide / 0.5f) - 1);
        for (int i = 1; i <= bars; i++) Box(r, CityLooks.RoughOak, h, h.wide * i / (bars + 1) - Bar * 0.5f, h.wide * i / (bars + 1) + Bar * 0.5f, 0f, high, front, front + BarOut);
        Box(r, CityLooks.RoughOak, h, 0f, h.wide, high * 0.55f - Bar * 0.5f, high * 0.55f + Bar * 0.5f, front, front + BarOut);
        Box(r, CityLooks.ChalkBlocks, h, -0.08f, h.wide + 0.08f, -0.1f, 0.02f, front, Proud * 3f);
        Box(r, CityLooks.RoughOak, h, -0.12f, h.wide + 0.12f, high, high + 0.15f, front, Proud);
        int own = Mathf.RoundToInt(h.From * 20f) * 7 + Mathf.RoundToInt(h.lo.y * 20f) * 31 + house;
        if (h.wide > LoftWide || Seeded.Unit(house, WindowSalt) > Shuttered) return;
        float leaf = h.wide * 0.5f;
        if (Seeded.Unit(own, WindowSalt + 1) < OneShut)
        {
            Box(r, boards, h, 0.01f, leaf - 0.008f, 0.01f, high - 0.01f, -Reveal - ShutterThick, -Reveal);
            Box(r, boards, h, leaf + 0.008f, h.wide - 0.01f, 0.01f, high - 0.01f, -Reveal - ShutterThick, -Reveal);
            return;
        }
        for (int hand = -1; hand <= 1; hand += 2)
        {
            float a0 = hand < 0 ? -leaf - 0.01f : h.wide + 0.01f, a1 = a0 + leaf;
            if (!Free(h, all, a0, a1)) continue;
            Box(r, boards, h, a0, a1, 0f, high, Proud * 0.5f, Proud * 0.5f + ShutterThick);
            foreach (float at in new[] { 0.14f, 0.8f }) Box(r, CityLooks.RoughOak, h, a0 + 0.03f, a1 - 0.03f, high * at, high * at + 0.07f, Proud * 0.5f + ShutterThick, Proud * 0.5f + ShutterThick + 0.018f);
        }
    }

    static bool Free(Hole h, List<Hole> all, float a0, float a1)
    {
        foreach (var o in all)
        {
            if (o.solid == h.solid || Mathf.Abs(o.face - h.face) > 0.3f || Mathf.Abs(Vector3.Dot(o.outward, h.outward)) < 0.5f) continue;
            float from = o.From - h.From - 0.12f - Clear, to = from + o.wide + 0.24f + Clear * 2f;
            if (a0 < to && a1 > from && o.lo.y - 0.12f < h.hi.y && o.hi.y + 0.2f > h.lo.y) return false;
        }
        return true;
    }
}
