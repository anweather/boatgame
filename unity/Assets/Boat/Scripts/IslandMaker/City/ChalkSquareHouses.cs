using System;
using UnityEngine;
using static SquareForms;

// What closes the chalk city's squares into rooms (#1790): the row houses, a market's over a covered walk on oak posts, the arch over a lane between two rows, and the market hall.
public static partial class ChalkSquares
{
    static void Arch(SquarePiece p)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth, open = w - 1.7f, x0 = (w - open) * 0.5f, x1 = w - x0;
        const float spring = 2.2f;
        float rise = Mathf.Min(1.1f, open * 0.5f), top = spring + rise + 0.8f;
        foreach (float x in new[] { 0f, x1 })
        {
            r.Box(Sarsen, new Vector3(x - 0.04f, -0.3f, -0.05f), new Vector3(x + x0 + 0.04f, 0.5f, d + 0.05f));
            r.Box(Flint, new Vector3(x, 0.5f, 0f), new Vector3(x + x0, top, d));
        }
        const int parts = 9;
        for (int k = 0; k < parts; k++)
        {
            float a = Mathf.PI * (k + 0.5f) / parts, c = Mathf.Cos(a), s = Mathf.Sin(a);
            var at = new Vector3(w * 0.5f - c * (open * 0.5f + 0.16f), spring + s * (rise + 0.16f), d * 0.5f);
            r.Add(SolidShape.Box, k == parts / 2 ? Sarsen : k % 2 == 0 ? White : OldChalk, at, new Vector3(0.36f, Mathf.PI * (open * 0.5f + rise) * 0.5f / parts + 0.12f, d + 0.12f), Quaternion.Euler(0f, 0f, Mathf.Atan2(s * open * 0.5f, -c * rise) * Mathf.Rad2Deg * -1f + 90f));
        }
        int cols = 8;
        for (int k = 0; k < cols; k++)
        {
            float a = Mathf.Lerp(x0, x1, k / (float)cols), b = Mathf.Lerp(x0, x1, (k + 1f) / cols), mid = ((a + b) * 0.5f - w * 0.5f) / (open * 0.5f + 0.2f);
            r.Box(Flint, new Vector3(a, spring + (rise + 0.2f) * Mathf.Sqrt(Mathf.Max(0f, 1f - mid * mid)), 0.02f), new Vector3(b, top, d - 0.02f));
        }
        r.Box(White, new Vector3(-0.05f, top - 0.32f, -0.04f), new Vector3(w + 0.05f, top - 0.14f, d + 0.04f));
        r.Add(SolidShape.Prism, Straw, new Vector3(w * 0.5f, top + 0.32f, d * 0.5f), new Vector3(d + 0.7f, 0.72f, w + 0.3f), Quaternion.Euler(0f, 90f, 0f));
        p.Solid(0f, 0f, 0f, x0, top, d).Solid(x1, 0f, 0f, w, top, d).Solid(x0, spring + rise, 0f, x1, top, d);
    }

    static void Hall(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        const float up = 3.05f, edge = 0.75f;
        for (int i = 0; i < 4; i++)
            foreach (float z in new[] { edge, d - edge })
            {
                float x = Mathf.Lerp(edge, w - edge, i / 3f);
                r.Box(Sarsen, new Vector3(x - 0.34f, -0.3f, z - 0.34f), new Vector3(x + 0.34f, 0.42f, z + 0.34f));
                r.Box(Oak, new Vector3(x - 0.15f, 0.42f, z - 0.15f), new Vector3(x + 0.15f, up, z + 0.15f));
                foreach (int e in new[] { -1, 1 })
                    if (x + e * 0.9f > 0.2f && x + e * 0.9f < w - 0.2f) ChalkParts.Slat(r, Dark, new Vector3(x, up - 1.05f, z), new Vector3(x + e * 0.9f, up - 0.12f, z), 0.12f, 0.17f, Vector3.forward);
                p.Solid(x - 0.34f, 0f, z - 0.34f, x + 0.34f, up, z + 0.34f);
            }
        foreach (float z in new[] { edge, d - edge }) r.Box(Dark, new Vector3(0.2f, up - 0.12f, z - 0.17f), new Vector3(w - 0.2f, up + 0.16f, z + 0.17f));
        for (int i = 0; i < 4; i++)
        {
            float x = Mathf.Lerp(edge, w - edge, i / 3f);
            r.Box(Dark, new Vector3(x - 0.14f, up - 0.1f, 0.3f), new Vector3(x + 0.14f, up + 0.16f, d - 0.3f));
        }
        var t = new ChalkParts.Thatch { alongZ = false, a0 = 0.4f, a1 = d - 0.4f, l0 = 0.4f, l1 = w - 0.4f, y = up + 0.1f, rise = 3.6f, over = 0.7f, before = 0.7f, after = 0.7f, hipBefore = 0.85f, hipAfter = 0.85f, hipRun = 2.8f, thick = 0.4f, age = 0.3f };
        t.Lay(r, seed, false, 0.8f);
        ChalkParts.Lamp(r, new Vector3(w * 0.5f, up, d * 0.5f), 0.5f, 1.4f);
        for (int k = 0; k < 2; k++)
        {
            float x = 2.2f + 4.6f * k;
            r.Box(Oak, new Vector3(x, 0.78f, d * 0.5f - 0.45f), new Vector3(x + 3f, 0.86f, d * 0.5f + 0.45f));
            foreach (float a in new[] { x + 0.3f, x + 2.6f }) r.Box(Ash, new Vector3(a, 0f, d * 0.5f - 0.35f), new Vector3(a + 0.1f, 0.78f, d * 0.5f + 0.35f));
            Wares(p, k == 0 ? "wool" : "cheese", x + 0.1f, x + 2.9f, 0.86f, d * 0.5f, seed + k);
            p.Solid(x, 0f, d * 0.5f - 0.45f, x + 3f, 0.86f, d * 0.5f + 0.45f);
        }
        r.Place(ChalkThings.Bales(seed, 2, 2), 0.9f, d - 2.2f, 0f, 0f);
        r.Place(ChalkThings.Heap(seed, "scales"), 5.4f, 1.3f, 0f, 0f);
    }

    static readonly string[] Skins = { Flint, CityLooks.LimeFresh, Flint, CityLooks.LimeRose, CityLooks.LimeFresh, Flint, CityLooks.OldLimewash, CityLooks.LimeWeld, Flint, CityLooks.LimeFresh, CityLooks.LimeWoad };

    static void Row(SquarePiece p, bool walk, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth, shop = walk ? 2.5f : 0f;
        const float up = 2.75f;
        float eaves = walk ? 5.15f : 4.6f;
        const float thick = 0.3f;
        bool jettied = U(seed, 1) < 0.35f, sideOn = U(seed, 2) < 0.68f;
        string skin = Skins[Of(seed, 3, Skins.Length)], trim = skin == Flint ? White : Oak;
        r.Box(Sarsen, new Vector3(0f, -0.6f, shop - 0.05f), new Vector3(w, 0.3f, d));
        r.Box(Flint, new Vector3(0f, 0.3f, d - thick), new Vector3(w, eaves, d));
        foreach (float x in new[] { 0f, w - thick }) r.Box(Flint, new Vector3(x, 0.3f, shop + thick), new Vector3(x + thick, eaves, d - thick));
        float face = walk ? (jettied ? -0.18f : 0.12f) : 0f, from = walk ? up + 0.02f : up;
        Upstairs(r, w, face, from, eaves, skin, trim, seed);
        Shopfront(p, w, shop, up, walk ? White : skin, seed);
        InTheEvening(r, seed);
        if (walk)
        {
            float bay = w / 2f;
            for (int k = 0; k <= 2; k++)
            {
                float x = Mathf.Clamp(k * bay, 0.17f, w - 0.17f);
                r.Box(Sarsen, new Vector3(x - 0.24f, -0.4f, 0.04f), new Vector3(x + 0.24f, 0.34f, 0.52f));
                r.Box(Oak, new Vector3(x - 0.14f, 0.34f, 0.14f), new Vector3(x + 0.14f, up - 0.2f, 0.42f));
                foreach (int e in new[] { -1, 1 })
                    if (x + e * 0.7f > 0f && x + e * 0.7f < w) ChalkParts.Slat(r, Dark, new Vector3(x, up - 0.85f, 0.28f), new Vector3(x + e * 0.7f, up - 0.18f, 0.28f), 0.1f, 0.15f, Vector3.forward);
                p.Solid(x - 0.24f, 0f, 0.04f, x + 0.24f, up, 0.52f);
            }
            r.Box(Dark, new Vector3(0f, up - 0.24f, 0.08f), new Vector3(w, up + 0.02f, 0.48f));
            for (int k = 0; k < 5; k++) r.Box(Oak, new Vector3(w * (k + 0.5f) / 5f - 0.06f, up - 0.14f, 0.48f), new Vector3(w * (k + 0.5f) / 5f + 0.06f, up, shop + 0.05f));
            r.Box(Grey, new Vector3(0f, up, 0.1f), new Vector3(w, up + 0.06f, shop + 0.1f));
            if (seed % 2 == 0) p.Lamp(ChalkParts.Lamp(r, new Vector3(w * 0.5f, up - 0.24f, 0.28f), 0.36f, 0.9f));
        }
        else if (seed % 2 == 0)
        {
            float x = DoorX(w, seed) < w * 0.5f ? 0.3f : w - 0.3f;
            ChalkParts.Slat(r, Iron, new Vector3(x, 2.5f, 0.02f), new Vector3(x, 2.5f, -0.5f), 0.05f, 0.05f, Vector3.up);
            p.Lamp(ChalkParts.Lamp(r, new Vector3(x, 2.5f, -0.46f), 0.3f, 0.9f));
        }
        BackDoor(r, w, d, seed);
        foreach (float x in new[] { 0f, w - thick }) r.Box(skin, new Vector3(x + 0.004f, from, face + thick), new Vector3(x + thick - 0.004f, eaves, shop + thick));
        RowRoof(r, w, d, face, eaves, sideOn, skin, seed);
        if (U(seed, 4) < 0.7f) ChalkParts.Stack(r, new Vector3(U(seed, 5) < 0.5f ? 0.1f : w - 0.9f, eaves - 0.4f, d * 0.62f), 0.8f, 0.6f, eaves + 4.1f + 0.5f * U(seed, 6), seed, White);
        p.Solid(0f, 0f, shop, w, eaves, d).Solid(0f, up, face, w, eaves, shop);
        r.Door(DoorX(w, seed), 1.1f, 2f, shop, 0f);
        r.Block(SolidShape.Box, skin, new Vector3(0f, 0f, walk ? 0.2f : 0f), new Vector3(w, eaves, d));
        r.Block(SolidShape.Prism, ChalkCityParts.RoofStraw, new Vector3(0f, eaves, 0f), new Vector3(w, eaves + 3f, d), sideOn ? 90f : 0f);
    }

    static void Shopfront(SquarePiece p, float w, float z, float up, string look, int seed)
    {
        var r = p.recipe;
        float door = DoorX(w, seed), side = door < w * 0.5f ? 1f : -1f, x0 = side > 0f ? door + 0.95f : 0.45f, x1 = side > 0f ? w - 0.45f : door - 0.95f;
        const float thick = 0.3f, sill = 0.95f, head = 2.1f;
        void Wall(float a, float b, float y0, float y1)
        {
            if (b - a > 0.02f && y1 - y0 > 0.02f) r.Box(look, new Vector3(a, y0, z), new Vector3(b, y1, z + thick));
        }
        float l = Mathf.Min(door - 0.55f, x0), h = Mathf.Max(door + 0.55f, x1);
        Wall(0f, l, 0.3f, up);
        Wall(h, w, 0.3f, up);
        Wall(side > 0f ? door + 0.55f : x1, side > 0f ? x0 : door - 0.55f, 0.3f, up);
        Wall(door - 0.55f, door + 0.55f, 2f, up);
        Wall(x0, x1, 0.3f, sill);
        Wall(x0, x1, head, up);
        string paint = new[] { CityLooks.BlueBoard, CityLooks.RustBoard, Oak, CityLooks.GreenBoard, Dark }[Of(seed, 8, 5)];
        r.Box(paint, new Vector3(door - 0.55f, 0.02f, z + 0.12f), new Vector3(door + 0.55f, 2f, z + 0.19f));
        foreach (float a in new[] { door - 0.62f, door + 0.52f }) r.Box(Dark, new Vector3(a, 0f, z - 0.05f), new Vector3(a + 0.1f, 2.1f, z + 0.1f));
        r.Box(Dark, new Vector3(door - 0.7f, 2f, z - 0.06f), new Vector3(door + 0.7f, 2.16f, z + 0.1f));
        r.Box(Iron, new Vector3(door + side * 0.36f - 0.03f, 1f, z + 0.09f), new Vector3(door + side * 0.36f + 0.03f, 1.14f, z + 0.12f));
        r.Box(CityLooks.Opening, new Vector3(x0, sill, z + 0.24f), new Vector3(x1, head, z + 0.27f));
        r.Glow(SolidShape.Box, CityLooks.Glow, new Vector3((x0 + x1) * 0.5f, (sill + head) * 0.5f, z + 0.225f), new Vector3(x1 - x0, head - sill, 0.02f), Quaternion.identity);
        r.Window(new Vector3(x0, sill, z + 0.2f), new Vector3(x1, head, z + 0.215f));
        r.Box(Oak, new Vector3(x0 - 0.08f, sill - 0.08f, z - 0.42f), new Vector3(x1 + 0.08f, sill, z + 0.2f));
        r.Box(paint, new Vector3(x0 - 0.05f, head + 0.02f, z - 0.05f), new Vector3(x1 + 0.05f, head + 0.12f, z + 0.08f));
        foreach (float t in new[] { 0.33f, 0.66f }) r.Box(Dark, new Vector3(Mathf.Lerp(x0, x1, t) - 0.035f, sill, z + 0.12f), new Vector3(Mathf.Lerp(x0, x1, t) + 0.035f, head, z + 0.19f));
        string trade = Shops[Of(seed, 9, Shops.Length)];
        if (U(seed, 10) < 0.75f) p.Goods(sill, () => ChalkThings.Wares(r, trade, x0 + 0.1f, x1 - 0.1f, sill, z - 0.16f, seed));
        ChalkThings.Sign(r, new Vector3(Mathf.Clamp(door + side * 0.8f, 0.3f, w - 0.3f), 2.22f, z), trade, 0.6f);
        if (U(seed, 11) < 0.4f) ChalkParts.Barrel(r, new Vector3(door - side * 0.72f, 0f, z - 0.36f), 0.5f, 0.75f);
    }

    static void InTheEvening(KitRecipe r, int seed)
    {
        int shop = r.windows.Count - 1;
        if (shop < 1) return;
        int lit = seed % 2 == 0 ? shop : Of(seed, 13, shop);
        if (seed % 2 != 0) r.windows.RemoveAt(shop);
        (r.windows[0], r.windows[lit]) = (r.windows[lit], r.windows[0]);
    }

    static void Upstairs(KitRecipe r, float w, float z, float y0, float y1, string skin, string trim, int seed)
    {
        const float thick = 0.28f;
        int many = w > 5.4f ? 3 : 2;
        float sill = y0 + 0.75f, head = sill + 1.05f, wide = 0.78f;
        float x = 0f;
        var shutter = U(seed, 20) < 0.6f ? new[] { CityLooks.BlueBoard, CityLooks.RustBoard, CityLooks.GreenBoard, CityLooks.OchreBoard }[Of(seed, 21, 4)] : null;
        var f = new ChalkFace(true, z, -1);
        for (int k = 0; k < many; k++)
        {
            float mid = w * (k + 0.5f) / many;
            r.Box(skin, new Vector3(x, y0, z), new Vector3(mid - wide * 0.5f, y1, z + thick));
            r.Box(skin, new Vector3(mid - wide * 0.5f, y0, z), new Vector3(mid + wide * 0.5f, sill, z + thick));
            r.Box(skin, new Vector3(mid - wide * 0.5f, head, z), new Vector3(mid + wide * 0.5f, y1, z + thick));
            r.Box(CityLooks.LeadedPane, new Vector3(mid - wide * 0.5f, sill, z + 0.2f), new Vector3(mid + wide * 0.5f, head, z + 0.23f));
            bool shut = shutter != null && U(seed, 27 + k) < 0.22f;
            ChalkParts.Window(r, f, new ChalkHole(mid, sill, wide, head - sill), seed + k, shut ? null : shutter, !shut, 0.26f);
            if (shut) foreach (int s in new[] { -1, 1 }) r.Box(shutter, new Vector3(mid + (s < 0 ? -wide * 0.5f : 0.006f), sill, z + 0.02f), new Vector3(mid + (s < 0 ? -0.006f : wide * 0.5f), head, z + 0.07f));
            else r.Window(new Vector3(mid - wide * 0.5f, sill, z + 0.18f), new Vector3(mid + wide * 0.5f, head, z + 0.195f));
            if (U(seed, 30 + k) < 0.35f)
            {
                r.Box(Oak, new Vector3(mid - 0.42f, sill - 0.3f, z - 0.26f), new Vector3(mid + 0.42f, sill - 0.1f, z - 0.03f));
                for (int q = 0; q < 5; q++) r.Add(SolidShape.Dome, q % 2 == 0 ? CityLooks.LeafLight : CityLooks.Leaf, new Vector3(mid - 0.32f + 0.16f * q, sill - 0.03f, z - 0.15f), new Vector3(0.24f, 0.22f, 0.22f), Quaternion.identity);
                for (int q = 0; q < 3; q++) r.Add(SolidShape.Dome, q == 1 ? CityLooks.Linen : CityLooks.FlameDeep, new Vector3(mid - 0.22f + 0.22f * q, sill + 0.06f, z - 0.19f), new Vector3(0.1f, 0.09f, 0.1f), Quaternion.identity);
            }
            x = mid + wide * 0.5f;
        }
        r.Box(skin, new Vector3(x, y0, z), new Vector3(w, y1, z + thick));
        foreach (float a in new[] { 0f, w - 0.22f }) r.Box(trim, new Vector3(a, y0, z - 0.03f), new Vector3(a + 0.22f, y1, z + 0.02f));
        r.Box(trim, new Vector3(0f, y1 - 0.24f, z - 0.035f), new Vector3(w, y1 - 0.06f, z + 0.02f));
    }

    static void RowRoof(KitRecipe r, float w, float d, float z, float eaves, bool sideOn, string skin, int seed)
    {
        float rise = sideOn ? 2.9f + 0.4f * U(seed, 40) : 3.1f + 0.3f * U(seed, 40);
        if (sideOn)
        {
            var t = new ChalkParts.Thatch { alongZ = false, a0 = z + 0.1f, a1 = d, l0 = 0f, l1 = w, y = eaves, rise = rise, over = 0.42f, before = 0.02f, after = 0.02f, hipBefore = 0f, hipAfter = 0f, thick = 0.32f, sag = 0.05f, age = 0.15f + 0.5f * U(seed, 41) };
            t.Lay(r, seed, false, 0.8f);
            foreach (float x in new[] { 0.12f, w - 0.12f }) r.Add(SolidShape.Prism, Flint, new Vector3(x, eaves + rise * 0.47f, (z + d) * 0.5f), new Vector3(d - z - 0.3f, rise * 0.94f, 0.2f), Quaternion.Euler(0f, 90f, 0f));
            return;
        }
        var g = new ChalkParts.Thatch { a0 = 0.12f, a1 = w - 0.12f, l0 = z, l1 = d, y = eaves, rise = rise, over = 0.12f, before = 0.3f, after = 0.2f, hipBefore = 0.22f, hipAfter = 0.1f, hipRun = 0.8f, thick = 0.32f, sag = 0.05f, age = 0.15f + 0.5f * U(seed, 41) };
        g.Lay(r, seed, false, 0.8f);
        foreach (float a in new[] { z + 0.14f, d - 0.14f }) r.Add(SolidShape.Prism, skin, new Vector3(w * 0.5f, eaves + rise * 0.45f, a), new Vector3(w - 0.24f, rise * 0.9f, 0.27f), Quaternion.identity);
        r.Box(CityLooks.Opening, new Vector3(w * 0.5f - 0.32f, eaves + 0.5f, z - 0.02f), new Vector3(w * 0.5f + 0.32f, eaves + 1.2f, z + 0.03f));
        r.Box(Oak, new Vector3(w * 0.5f - 0.4f, eaves + 0.42f, z - 0.06f), new Vector3(w * 0.5f + 0.4f, eaves + 0.5f, z + 0.05f));
        r.Box(Oak, new Vector3(w * 0.5f - 0.03f, eaves + 0.5f, z - 0.04f), new Vector3(w * 0.5f + 0.03f, eaves + 1.2f, z));
    }

    static void BackDoor(KitRecipe r, float w, float d, int seed)
    {
        float x = U(seed, 50) < 0.5f ? w * 0.3f : w * 0.7f, other = w - x;
        r.Box(Dark, new Vector3(x - 0.55f, 0.02f, d - 0.05f), new Vector3(x + 0.55f, 2.12f, d + 0.03f));
        r.Box(U(seed, 51) < 0.5f ? CityLooks.GreenBoard : Oak, new Vector3(x - 0.45f, 0.02f, d), new Vector3(x + 0.45f, 2.02f, d + 0.05f));
        r.Box(Sarsen, new Vector3(x - 0.6f, -0.2f, d), new Vector3(x + 0.6f, 0.1f, d + 0.35f));
        foreach (var (at, sill) in new[] { (other, 1.05f), (x, 3.1f), (other, 3.1f) })
        {
            r.Box(White, new Vector3(at - 0.5f, sill - 0.12f, d - 0.05f), new Vector3(at + 0.5f, sill + 0.98f, d + 0.04f));
            r.Box(CityLooks.LeadedPane, new Vector3(at - 0.36f, sill, d), new Vector3(at + 0.36f, sill + 0.86f, d + 0.05f));
            r.Box(Oak, new Vector3(at - 0.03f, sill, d), new Vector3(at + 0.03f, sill + 0.86f, d + 0.07f));
        }
    }

    static float DoorX(float w, int seed) => U(seed, 7) < 0.5f ? 0.95f : w - 0.95f;

    static readonly string[] Shops = { "baker", "tailor", "candle maker", "glover", "cider maker", "cheesemonger", "cooper", "herb woman" };
}
