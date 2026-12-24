using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The great wool hall of the chalk quarter (docs/design/cities/chalk/architecture.md, "The core buildings"), made half as large again as the guide's: 21 by 54 m and 27 m to its ridge. Buttressed walls of flint and chalk with a tall window in every bay, one huge thatch over all, an oak louvre with the market's bell astride the ridge and a gilt fleece over it; within, two rows of oak posts bearing the roof, the grading tables and the scales down the nave, the bales stacked in the aisles, the cloths of the town's weavers hung from the ties, a fire under the louvre, and a stair to a gallery over the door from whose window one looks down the whole street to the harbour.
public static class ChalkHall
{
    const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak;
    public const float Leaf = 0.55f, GalleryUp = 6.5f, GalleryTo = 6.4f, StairFrom = 17f, Nave = 4.9f;
    public const int Bays = 8;

    public static void Of(KitRecipe r, SettlementBuilding h, float foot)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, top = h.eaves, mid = w * 0.5f, inner = Leaf + 0.06f;
        var door = new ChalkHole(mid, 0f, 4.4f, 5.4f, true);
        var front = new ChalkFace(true, 0f, -1);
        var back = new ChalkFace(true, d, 1);
        var over = Enumerable.Range(-1, 3).Select(k => new ChalkHole(mid + k * 2.5f, GalleryUp + 0.8f, 1.7f, k == 0 ? 5.4f : 4.2f)).ToList();
        var frontHoles = new List<ChalkHole> { door };
        frontHoles.AddRange(over);
        ChalkParts.Plinth(r, 0f, 0f, w, d, foot, 0.9f, seed, door);
        void Walled(ChalkFace f, float from, float to, float y0, float y1, List<ChalkHole> holes, ChalkDress dress, int k) => ChalkParts.Wall(r, f, from, to, y0, y1, holes, dress, seed + k, ChalkParts.Lime, White, Leaf - 0.1f);
        Walled(front, 0f, w, 0f, GalleryUp, frontHoles.Where(p => p.door).ToList(), ChalkDress.Chequer, 1);
        Walled(front, 0f, w, GalleryUp, top, over, ChalkDress.Chequer, 2);
        var rear = new List<ChalkHole> { new(mid - 3f, 2.6f, 1.6f, 5f), new(mid, 2.6f, 1.8f, 6f), new(mid + 3f, 2.6f, 1.6f, 5f) };
        Walled(back, 0f, w, 0f, top, rear, ChalkDress.Bands, 3);
        foreach (var p in rear) Tall(r, back, p);
        var side = Enumerable.Range(0, Bays).Select(k => new ChalkHole(d * (k + 0.5f) / Bays, 2.7f, 1.7f, 5.2f)).ToList();
        for (int s = 0; s < 2; s++)
        {
            var f = new ChalkFace(false, s == 0 ? 0f : w, s == 0 ? -1 : 1);
            var holes = side.Where(p => s == 0 || p.middle > StairFrom + 0.5f || p.middle < 4f).ToList();
            Walled(f, 0f, d, 0f, top, holes, ChalkDress.Bands, 5 + s);
            foreach (var p in holes) Tall(r, f, p);
            Buttresses(r, foot, d, f);
        }
        GreatFront(r, foot, w, mid, door, front, over);

        var t = new ChalkParts.Thatch { alongZ = true, a0 = 0f, a1 = w, l0 = 0f, l1 = d, y = top, rise = h.rise, age = 0.3f, over = 1.5f, before = 1.4f, after = 1.2f, thick = 0.75f, hipBefore = 0.3f, hipAfter = 0.55f, hipRun = 4.2f, sag = 0.5f };
        for (int k = 0; k < Bays; k++) foreach (int s in new[] { -1, 1 }) t.brows.Add(new ChalkParts.Eyebrow(d * (k + 0.5f) / Bays, s, 2.6f, 1f));
        t.Lay(r, seed, true, 1.1f);
        var eye = new ChalkHole(mid, top + 9.4f, 1.5f, 2.6f);
        ChalkParts.Gable(r, t, front, White, over.Append(eye).ToList(), Leaf - 0.1f, ChalkParts.Lime);
        ChalkParts.Dressed(r, front, mid - 7.6f, mid + 7.6f, top, top + 3.6f, over, ChalkDress.Diaper, seed + 11);
        ChalkParts.Gable(r, t, back, White, null, Leaf - 0.1f, ChalkParts.Lime);
        Tall(r, front, eye);
        Horse(r, new Vector3(mid, top + 6f, -0.03f), 8.6f);
        Louvre(r, t, d * 0.5f, seed);
        r.Block(SolidShape.Box, White, new Vector3(0f, foot, 0f), new Vector3(w, top, d));
        r.Block(SolidShape.Prism, ChalkParts.Straw, new Vector3(-1.4f, top - 1f, -1f), new Vector3(w + 1.4f, top + h.rise + 0.6f, d + 1f));
        r.Door(mid, door.wide, door.high, 0f, 0f);
        r.Threshold(new Vector3(door.Lo + 0.2f, 0f, 0f), new Vector3(door.Hi - 0.2f, 3f, 1.6f), 0f);
        r.Room(new Vector3(mid - Nave + 0.8f, 0f, 1.6f), new Vector3(mid + Nave - 0.8f, 2.4f, d - 2f), false);
        r.sign = "white horse";

        r.Box(Sarsen, new Vector3(door.Lo, -0.2f, 0f), new Vector3(door.Hi, -0.004f, inner + 0.02f));
        ChalkFloors.Floored(r, Sarsen, inner, inner, w - inner, d - inner, 0f, 0.14f, null, false);
        Inside(r, w, d, top, h.rise, t, seed, side, over);
        for (int k = 0; k < 4; k++)
        {
            var lit = new KitStorey { lo = new Vector3(inner, 0f, d * k / 4f + (k == 0 ? inner : 0f)), hi = new Vector3(w - inner, top + h.rise, d * (k + 1f) / 4f - (k == 3 ? inner : 0f)), faces = true };
            lit.doors.Add(k == 0 ? new Vector3(mid, 2.5f, -0.6f) : new Vector3(-0.8f, 5.4f, side[k * 2].middle));
            lit.doors.Add(k == 3 ? new Vector3(mid, 5.5f, d + 0.8f) : new Vector3(w + 0.8f, 5.4f, side[k * 2 + 1].middle));
            foreach (int s in new[] { 0, 1 }) foreach (int q in new[] { 0, 1 }) lit.Open((new Vector3(s == 0 ? -0.2f : w + 0.2f, 5.2f, side[k * 2 + q].middle), 6f));
            if (k == 1 || k == 2) lit.fire = new Vector3(mid, 0.9f, d * 0.5f);
            lit.fireMost = 1f;
            lit.lamp = new Vector3(mid, 5.2f, d * (k + 0.5f) / 4f);
            r.storeys.Add(lit);
        }
    }

    static void GreatFront(KitRecipe r, float foot, float w, float mid, ChalkHole door, ChalkFace front, List<ChalkHole> over)
    {
        foreach (var p in over) Tall(r, front, p);
        foreach (float x in new[] { 0.6f, mid - 5f, mid + 5f, w - 0.6f })
        {
            front.Box(r, Sarsen, x - 0.6f, x + 0.6f, foot, 1f, 0f, 1.4f);
            front.Box(r, White, x - 0.48f, x + 0.48f, 1f, 7f, 0f, 1.1f);
            front.Box(r, Flint, x - 0.44f, x + 0.44f, 3.6f, 4.2f, 0f, 1.12f);
            front.Box(r, Sarsen, x - 0.55f, x + 0.55f, 7f, 7.2f, 0f, 1.2f);
        }
        Portal(r, front, door);
    }

    static void Buttresses(KitRecipe r, float foot, float d, ChalkFace f)
    {
        r.Begin(KitPart.Wall, White);
        for (int k = 0; k <= Bays; k++)
        {
            float z = Mathf.Clamp(d * k / Bays, 0.5f, d - 0.5f);
            f.Box(r, Sarsen, z - 0.65f, z + 0.65f, foot, 1f, 0f, 1.5f);
            f.Box(r, White, z - 0.5f, z + 0.5f, 1f, 4.6f, 0f, 1.25f);
            f.Box(r, Flint, z - 0.46f, z + 0.46f, 2.4f, 3f, 0f, 1.27f);
            f.Box(r, White, z - 0.45f, z + 0.45f, 4.6f, 8f, 0f, 0.75f);
            f.Box(r, Sarsen, z - 0.52f, z + 0.52f, 4.6f, 4.78f, 0f, 1.32f);
            f.Box(r, Sarsen, z - 0.47f, z + 0.47f, 8f, 8.18f, 0f, 0.8f);
        }
    }

    static void Tall(KitRecipe r, ChalkFace f, ChalkHole p)
    {
        r.Begin(KitPart.Panel, Oak);
        foreach (int s in new[] { -1, 1 })
        {
            float a = s < 0 ? p.Lo - 0.2f : p.Hi;
            f.Box(r, White, a, a + 0.2f, p.y, p.y + p.high, -0.1f, 0.1f);
        }
        f.Box(r, Sarsen, p.Lo - 0.3f, p.Hi + 0.3f, p.y - 0.2f, p.y, -0.3f, 0.22f);
        f.Box(r, Sarsen, p.Lo - 0.3f, p.Hi + 0.3f, p.y + p.high, p.y + p.high + 0.24f, -0.1f, 0.16f);
        f.Box(r, Oak, p.middle - 0.06f, p.middle + 0.06f, p.y, p.y + p.high, -0.3f, -0.18f);
        int rows = Mathf.RoundToInt(p.high / 1.1f);
        for (int k = 1; k < rows; k++) f.Box(r, Oak, p.Lo, p.Hi, p.y + p.high * k / rows - 0.04f, p.y + p.high * k / rows + 0.04f, -0.29f, -0.19f);
        r.Glow(SolidShape.Box, CityLooks.Glow, f.At(p.middle, p.y + p.high * 0.5f, -0.24f), f.alongX ? new Vector3(p.wide, p.high, 0.02f) : new Vector3(0.02f, p.high, p.wide), Quaternion.identity);
    }

    static void Portal(KitRecipe r, ChalkFace f, ChalkHole door)
    {
        r.Begin(KitPart.Arch, White);
        for (int ring = 0; ring < 3; ring++)
        {
            float by = 0.28f * ring, out_ = 0.42f - 0.12f * ring;
            foreach (int s in new[] { -1, 1 })
            {
                float a = s < 0 ? door.Lo - by - 0.28f : door.Hi + by;
                f.Box(r, ring == 1 ? Flint : White, a, a + 0.28f, 0f, door.high + by, 0f, out_ + 0.1f);
            }
            f.Box(r, ring == 1 ? Flint : White, door.Lo - by - 0.28f, door.Hi + by + 0.28f, door.high + by, door.high + by + 0.28f, 0f, out_ + 0.1f);
        }
        foreach (int s in new[] { -1, 1 })
        {
            float hinge = s < 0 ? door.Lo : door.Hi;
            var by = Quaternion.Euler(0f, s * 100f, 0f);
            var out_ = by * new Vector3(-s, 0f, 0f);
            for (int k = 0; k < 5; k++)
            {
                var p = new Vector3(hinge, 0f, Leaf + 0.12f) + out_ * (0.22f + 0.43f * k);
                r.Add(SolidShape.Box, k % 2 == 0 ? Oak : Dark, p + Vector3.up * door.high * 0.49f, new Vector3(0.42f, door.high * 0.97f, 0.12f), by);
            }
            foreach (float y in new[] { 0.9f, 2.6f, 4.4f }) r.Add(SolidShape.Box, ChalkParts.Iron, new Vector3(hinge, y, Leaf + 0.12f) + out_ * 1.05f, new Vector3(2f, 0.14f, 0.17f), by);
            var hook = new Vector3(s < 0 ? door.Lo - 1.35f : door.Hi + 1.35f, 4.3f, -0.95f);
            ChalkParts.Bar(r, ChalkParts.Iron, new Vector3(hook.x, 4.3f, 0f), hook, 0.07f);
            ChalkParts.Lamp(r, hook, 0.5f, 1.9f);
        }
    }

    static void Horse(KitRecipe r, Vector3 at, float wide)
    {
        r.Begin(KitPart.Panel, Flint);
        r.Box(Flint, at + new Vector3(-wide * 0.5f, -wide * 0.24f, -0.02f), at + new Vector3(wide * 0.5f, wide * 0.27f, 0.04f));
        r.Box(Sarsen, at + new Vector3(-wide * 0.5f - 0.2f, -wide * 0.24f - 0.24f, -0.16f), at + new Vector3(wide * 0.5f + 0.2f, -wide * 0.24f, 0.04f));
        ChalkThings.HorseMark(r, at + new Vector3(0f, 0.02f, -0.045f), wide * 0.0076f, Vector3.right, White);
    }

    static void Louvre(KitRecipe r, ChalkParts.Thatch t, float z, int seed)
    {
        const float wide = 2.6f, deep = 5f, high = 3.6f;
        float y = t.Under(t.Mid, z) - 0.4f, x = t.Mid;
        r.Begin(KitPart.Tower, Oak);
        foreach (float a in new[] { -wide * 0.5f, wide * 0.5f }) foreach (float b in new[] { -deep * 0.5f, 0f, deep * 0.5f }) r.Box(Dark, new Vector3(x + a - 0.14f, y - 1.6f, z + b - 0.14f), new Vector3(x + a + 0.14f, y + high, z + b + 0.14f));
        for (int k = 0; k < 6; k++)
        {
            float b = y + 0.9f + k * 0.42f;
            foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Box, Oak, new Vector3(x + s * wide * 0.5f, b, z), new Vector3(0.36f, 0.05f, deep), Quaternion.Euler(0f, 0f, s * -35f));
            foreach (int s in new[] { -1, 1 }) r.Add(SolidShape.Box, Oak, new Vector3(x, b, z + s * deep * 0.5f), new Vector3(wide, 0.05f, 0.36f), Quaternion.Euler(s * 35f, 0f, 0f));
        }
        var cap = new ChalkParts.Thatch { alongZ = true, a0 = x - wide * 0.5f, a1 = x + wide * 0.5f, l0 = z - deep * 0.5f, l1 = z + deep * 0.5f, y = y + high, rise = 2.9f, over = 0.5f, before = 0.5f, after = 0.5f, thick = 0.34f, hipBefore = 0.7f, hipAfter = 0.7f, hipRun = 1.6f, sag = 0f };
        cap.Lay(r, seed + 7, false);
        float ridge = y + high + 3.1f;
        ChalkParts.Bar(r, ChalkParts.Iron, new Vector3(x, ridge - 0.4f, z), new Vector3(x, ridge + 2.1f, z), 0.09f);
        ChalkThings.Ram(r, new Vector3(x, ridge + 2.2f, z), 1.5f, ChalkParts.Gold);
        r.Add(SolidShape.Dome, CityLooks.HomeFlameHigh, new Vector3(x, y + 1.5f, z), new Vector3(1f, 0.9f, 1f), Quaternion.identity);
        r.Glow(SolidShape.Round, CityLooks.Glow, new Vector3(x, y + 2.4f, z), new Vector3(0.9f, 1.1f, 0.9f), Quaternion.identity);
    }

    static void Inside(KitRecipe r, float w, float d, float top, float rise, ChalkParts.Thatch t, int seed, List<ChalkHole> side, List<ChalkHole> over)
    {
        float mid = w * 0.5f, x0 = Leaf, x1 = w - Leaf;
        r.Within = true;
        r.Begin(KitPart.Post, Oak);
        for (int k = 1; k < Bays; k++)
        {
            float z = d * k / Bays;
            foreach (int s in new[] { -1, 1 })
            {
                float x = mid + s * Nave, head = t.Under(x, z) - 0.35f;
                r.Box(Sarsen, new Vector3(x - 0.42f, 0f, z - 0.42f), new Vector3(x + 0.42f, 0.5f, z + 0.42f));
                r.Box(Oak, new Vector3(x - 0.24f, 0.5f, z - 0.24f), new Vector3(x + 0.24f, head, z + 0.24f));
                ChalkParts.Slat(r, Dark, new Vector3(x, 8.1f, z), new Vector3(x - s * 2.3f, 10.9f, z), 0.24f, 0.34f, Vector3.forward);
                ChalkParts.Slat(r, Dark, new Vector3(x, 8.1f, z), new Vector3(x + s * 2.4f, 10.2f, z), 0.2f, 0.28f, Vector3.forward);
                if (k < Bays - 1)
                {
                    ChalkParts.Slat(r, Dark, new Vector3(x, 11.6f, z), new Vector3(x, 13f, z + 1.6f), 0.2f, 0.26f, Vector3.right);
                    r.Box(Dark, new Vector3(x - 0.14f, 13f, z), new Vector3(x + 0.14f, 13.35f, z + d / Bays));
                }
                var a = t.At(s < 0 ? 0.2f : w - 0.2f, z, -0.3f);
                var b = t.At(mid + s * 0.1f, z, -0.45f);
                ChalkParts.Slat(r, Dark, a, b, 0.24f, 0.32f, Vector3.forward);
            }
            r.Box(Dark, new Vector3(mid - Nave - 1.6f, 10.9f, z - 0.17f), new Vector3(mid + Nave + 1.6f, 11.35f, z + 0.17f));
            r.Box(Oak, new Vector3(mid - 0.16f, 11.35f, z - 0.16f), new Vector3(mid + 0.16f, t.Under(mid, z) - 0.4f, z + 0.16f));
            foreach (int s in new[] { -1, 1 }) ChalkParts.Slat(r, Dark, new Vector3(mid, 13.5f, z), new Vector3(mid + s * 2.2f, t.Under(mid + s * 2.2f, z) - 0.5f, z), 0.16f, 0.22f, Vector3.forward);
        }
        r.Within = false;
        ChalkFloors.Floored(r, Oak, x0, 0.6f, x1, GalleryTo, GalleryUp, 0.18f, null, true, true);
        r.Within = true;
        r.Box(Dark, new Vector3(x0, GalleryUp - 0.5f, GalleryTo - 0.24f), new Vector3(x1, GalleryUp - 0.18f, GalleryTo));
        foreach (float x in new[] { mid - Nave, mid + Nave }) r.Box(Oak, new Vector3(x - 0.2f, 0f, GalleryTo - 0.36f), new Vector3(x + 0.2f, GalleryUp - 0.4f, GalleryTo + 0.04f));
        float sx = x1 - 0.85f;
        ChalkParts.Flight(r, new Vector3(sx, 0f, StairFrom), new Vector3(sx, GalleryUp, GalleryTo - 0.02f), 1.4f, Oak, Dark);
        ChalkParts.Rail(r, new Vector3(sx - 0.78f, 0f, StairFrom), new Vector3(sx - 0.78f, GalleryUp, GalleryTo), 0.98f, Oak, 1.1f);
        ChalkParts.Rail(r, new Vector3(x0, GalleryUp, GalleryTo - 0.08f), new Vector3(sx - 0.82f, GalleryUp, GalleryTo - 0.08f), 1f, Oak, 0.55f);
        r.Within = false;
        ChalkRooms.Hall(r, w, d, seed);
    }
}
