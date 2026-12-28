using System.Collections.Generic;
using UnityEngine;

// How a great city of -city-houses-whole dresses its buildings (#1785), a record each city fills (SevenCitiesDress): the stuff each of a recipe's parts is drawn in, by its street's tone and moved one by some houses and by its roof's age, so streets differ and houses a little; and how its openings are closed. A doorway has a boarded door in a frame, or a mat or a hide hung in it; a window has its pane, with leaves beside it or a flap propped over it; a niche or a nest hole is only shade. What it adds is fine (KitRecipe.Fine), left out past the near line, where the opening's own box still shows what closes it. It is put on last, on a recipe that already stands on its ground, so its steps, its causeway and what was carried down under it are in the same stuff.
public sealed class CityDress
{
    public const int Tones = 3;
    public const float Frame = 0.09f, Leaf = 1.15f, SillHigh = 0.06f, SillOut = 0.2f;
    const float Reveal = 0.04f, Proud = 0.02f, Bar = 0.045f, BarOut = 0.03f, Thick = 0.04f, OneShut = 0.16f, Propped = 48f;
    const int StreetSalt = 6111, HouseSalt = 6112, WindowSalt = 6113;

    public readonly struct Asked
    {
        public readonly KitSolid solid;
        public readonly KitPart part;
        public readonly KitRecipe recipe;
        public readonly int tone, age, house;

        public Asked(KitSolid solid, KitPart part, KitRecipe recipe, int tone, int age, int house) => (this.solid, this.part, this.recipe, this.tone, this.age, this.house) = (solid, part, recipe, tone, age, house);
    }

    public System.Func<Asked, string> look = a => a.solid.look;
    public string[] doors = { CityLooks.AgedOak };
    public string frame = CityLooks.RoughOak, strap = CityLooks.Soot, sill, pane = CityLooks.ScrapedSkin, shutter, recess = CityLooks.Soot;
    public bool hung, flaps;
    public float shuttered = 0.6f;
    public System.Action<KitRecipe, Asked> before, also;

    public static int ToneOf(int street, int house)
    {
        float own = Seeded.Unit(house, HouseSalt);
        return Mathf.Clamp(Mathf.FloorToInt(Seeded.Unit(street, StreetSalt) * Tones) + (own < 0.2f ? -1 : own > 0.8f ? 1 : 0), 0, Tones - 1);
    }

    public KitRecipe Of(KitRecipe from, int street, int house)
    {
        int tone = ToneOf(street, house), age = Mathf.Clamp(from.variant.age, 0, KitVariant.Ages - 1);
        var r = from.Restyled(l => l);
        Asked For(KitSolid s, KitPart part) => new(s, part, from, tone, age, house);
        void All(List<KitSolid> solids)
        {
            for (int i = 0; i < solids.Count; i++)
            {
                var s = solids[i];
                solids[i] = s.Looked(look(For(s, s.part >= 0 && s.part < r.parts.Count ? r.parts[s.part] : KitPart.Wall)));
            }
        }
        All(r.near);
        All(r.inside);
        All(r.within);
        All(r.block);
        All(r.plain);
        r.dressed = true;
        r.tone = tone;
        if (from.role == BuildingRole.Furniture && !r.near.Exists(s => s.look == CityLooks.Opening)) return r;
        before?.Invoke(r, For(default, KitPart.Wall));
        var holes = new List<KitHole>();
        for (int i = 0; i < r.near.Count; i++)
            if (r.near[i].look == CityLooks.Opening) holes.Add(KitHole.Of(r, i, true).Value);
        string boards = doors[Mathf.FloorToInt(Seeded.Unit(house, HouseSalt + 1) * doors.Length) % doors.Length];
        r.Begin(KitPart.Panel, frame);
        r.Fine();
        foreach (var h in holes)
            if (h.Recess) h.Filled(r, recess, 0f);
            else if (h.door || h.loft) Door(r, h, boards);
            else Window(r, h, holes, house);
        r.FineTo();
        also?.Invoke(r, For(default, KitPart.Wall));
        return r;
    }

    void Door(KitRecipe r, KitHole h, string boards)
    {
        int leaves = Mathf.Max(1, Mathf.RoundToInt((h.wide - Frame * 2f) / Leaf));
        float from = sill != null && h.lo.y < KitHole.FootTo ? SillHigh : 0f, front = h.Front;
        h.Leaved(r, boards, from, leaves);
        if (from > 0f) h.Box(r, sill, -0.08f, h.wide + 0.08f, 0f, SillHigh, front - 0.1f, SillOut);
        float back = h.faced ? Reveal : -front - 0.05f;
        h.Box(r, frame, 0f, Frame, from, h.high - Frame, front, -back);
        h.Box(r, frame, h.wide - Frame, h.wide, from, h.high - Frame, front, -back);
        h.Box(r, frame, 0f, h.wide, h.high - Frame, h.high, front, -back);
        float each = (h.wide - Frame * 2f) / leaves, tall = h.high - Frame - from;
        for (int i = 0; i < leaves; i++)
        {
            float a = Frame + each * i;
            if (i > 0) h.Box(r, frame, a - 0.025f, a + 0.025f, from, from + tall, front, front + 0.03f);
            if (hung) Hung(r, h, a, each, from, tall, front);
            else Boarded(r, h, a, each, from, tall, front, i % 2 == 0);
        }
    }

    void Hung(KitRecipe r, KitHole h, float a, float each, float from, float tall, float front)
    {
        h.Box(r, frame, a, a + each, from + tall - 0.07f, from + tall, front, front + 0.06f);
        h.Box(r, frame, a + 0.03f, a + each - 0.03f, from + 0.05f, from + 0.1f, front, front + 0.045f);
        h.Box(r, strap, a + each * 0.5f - 0.02f, a + each * 0.5f + 0.02f, from + tall * 0.62f, from + tall, front, front + 0.02f);
    }

    void Boarded(KitRecipe r, KitHole h, float a, float each, float from, float tall, float front, bool left)
    {
        float hinge = left ? a + 0.02f : a + each * 0.22f, reach = each * 0.76f, ring = left ? a + each * 0.84f : a + each * 0.12f, y = from + Mathf.Min(1.02f, tall * 0.55f);
        foreach (float at in new[] { 0.16f, 0.8f }) h.Box(r, strap, hinge, hinge + reach, from + tall * at, from + tall * at + 0.065f, front, front + 0.02f);
        h.Box(r, strap, ring - 0.03f, ring + 0.03f, y - 0.09f, y + 0.07f, front, front + 0.035f);
    }

    void Window(KitRecipe r, KitHole h, List<KitHole> all, int house)
    {
        float front = h.Front;
        h.Filled(r, pane, 0f);
        float back = h.faced ? 0f : -front - 0.05f;
        int bars = Mathf.Max(1, Mathf.RoundToInt(h.wide / 0.5f) - 1);
        for (int i = 1; i <= bars; i++) h.Box(r, frame, h.wide * i / (bars + 1) - Bar * 0.5f, h.wide * i / (bars + 1) + Bar * 0.5f, 0f, h.high, front, front + BarOut);
        h.Box(r, frame, 0f, h.wide, h.high * 0.5f - Bar * 0.5f, h.high * 0.5f + Bar * 0.5f, front, front + BarOut);
        h.Box(r, sill ?? frame, -0.08f, h.wide + 0.08f, -0.08f, 0.02f, front, Proud * 3f - back);
        h.Box(r, frame, -0.1f, h.wide + 0.1f, h.high, h.high + 0.11f, front, Proud * 1.5f - back);
        if (shutter == null || h.wide > KitHole.LoftWide * 2f || Seeded.Unit(house, WindowSalt) > shuttered) return;
        int own = Mathf.RoundToInt(h.From * 20f) * 7 + Mathf.RoundToInt(h.lo.y * 20f) * 31 + house;
        if (flaps) Flap(r, h, back);
        else if (h.wide < KitHole.LoftWide) Leaves(r, h, all, Seeded.Unit(own, WindowSalt + 1) < OneShut);
    }

    void Flap(KitRecipe r, KitHole h, float back)
    {
        float lean = Propped * Mathf.Deg2Rad, high = h.high * 0.95f;
        Vector3 way = h.outward * Mathf.Sin(lean) + Vector3.down * Mathf.Cos(lean), top = h.At(h.wide * 0.5f, h.high + 0.06f, Proud * 2f - back);
        var size = new Vector3(Mathf.Abs(h.along.x) * h.wide + Mathf.Abs(h.outward.x) * Thick, high, Mathf.Abs(h.along.z) * h.wide + Mathf.Abs(h.outward.z) * Thick);
        r.Add(SolidShape.Box, shutter, top + way * (high * 0.5f), size, Quaternion.FromToRotation(Vector3.down, way));
        KitParts.Beam(r, frame, h.At(h.wide * 0.5f, 0.02f, Proud * 2f - back), top + way * (high * 0.94f), 0.035f, false);
    }

    void Leaves(KitRecipe r, KitHole h, List<KitHole> all, bool shut)
    {
        float leaf = h.wide * 0.5f;
        for (int hand = -1; hand <= 1; hand += 2)
        {
            float a0 = shut ? (hand < 0 ? 0.01f : leaf + 0.01f) : hand < 0 ? -leaf - 0.01f : h.wide + 0.01f, a1 = a0 + leaf - (shut ? 0.02f : 0f), out_ = shut ? -Reveal - Thick : Proud * 0.5f;
            if (!shut && !h.Free(all, a0, a1)) continue;
            h.Box(r, shutter, a0, a1, 0.01f, h.high - 0.01f, out_, out_ + Thick);
            foreach (float at in new[] { 0.14f, 0.78f }) h.Box(r, frame, a0 + 0.03f, a1 - 0.03f, h.high * at, h.high * at + 0.07f, out_ + Thick, out_ + Thick + 0.018f);
        }
    }

    public static bool Closed(KitRecipe r) => !r.near.Exists(s => s.look == CityLooks.Opening);
}
