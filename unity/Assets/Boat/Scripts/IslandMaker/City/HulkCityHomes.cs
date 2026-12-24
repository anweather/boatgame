using UnityEngine;
using static HulkCityHulls;

// The hulls the city of lashed hulks lives and gathers in: the flagship, the great, middling and small hulls, the half-sunk one, the inn, the breaking yard, the drowned bell and the fish market.
public static class HulkCityHomes
{
    public const float YardHead = 7f, YardRoom = 30f, DockFloor = 0.25f, KeelBlock = 0.65f;

    public static void Flagship(KitRecipe r)
    {
        var h = Ship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth * 0.8f, 0f);
        float hw = h.HalfWidth(1) - 0.4f, cw = hw * 2f, x0 = xc - hw, c0 = zs + 1.2f, c1 = zs + 7.5f, high = 2.4f;
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0), true, cw, high, 0.12f, 0f, new KitOpening(hw - 0.6f, 1.2f, 2f), new KitOpening(0.5f, 0.7f, 0.6f, 1.1f), new KitOpening(cw - 1.2f, 0.7f, 0.6f, 1.1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c1 - 0.12f), true, cw, high, 0.12f, 0f, new KitOpening(hw - 0.6f, 1.2f, 2f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0 + 0.12f), false, c1 - c0 - 0.24f, high, 0.12f, 0f, new KitOpening(1f, 0.8f, 0.8f, 1f), new KitOpening(3.6f, 0.8f, 0.8f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0 + cw - 0.12f, deck, c0 + 0.12f), false, c1 - c0 - 0.24f, high, 0.12f, 0f, new KitOpening(1f, 0.8f, 0.8f, 1f), new KitOpening(3.6f, 0.8f, 0.8f, 1f));
        KitParts.FlatRoof(r, Tar, Worn, new Vector3(x0 - 0.1f, deck + high, c0 - 0.1f), cw + 0.2f, c1 - c0 + 0.2f, 0.12f, 0.9f, 0.08f);
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Worn, new Vector3(xc + s * 1.7f, deck, zs + 0.5f), 3.2f, 0.12f);
            Lantern(r, new Vector3(xc + s * 1.7f, deck + 3.1f, zs + 0.75f));
        }
        float main = zs + 15f, fore = zs + 22f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, main), 9f, 0.5f);
        KitParts.Beam(r, Worn, new Vector3(xc - 4.5f, deck + 8.2f, main), new Vector3(xc + 4.5f, deck + 8.2f, main), 0.2f);
        KitParts.Post(r, Worn, new Vector3(xc, deck, fore), 5.5f, 0.4f);
        KitParts.Beam(r, Worn, new Vector3(xc - 3f, deck + 5f, fore), new Vector3(xc + 3f, deck + 5f, fore), 0.16f);
        foreach (float s in new[] { -1f, 1f })
        {
            Lantern(r, new Vector3(xc + s * 4.3f, deck + 8.1f, main));
            Lantern(r, new Vector3(xc + s * 2.8f, deck + 4.9f, fore));
        }
        float bow = zs + h.length;
        KitParts.Beam(r, Worn, new Vector3(xc, deck + 0.5f, bow - 1f), new Vector3(xc, deck + 2.4f, bow + 5f), 0.3f);
        float piles = bow + 10f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Tar, new Vector3(xc + s * 3.2f, 0f, piles), 4.6f, 0.45f);
            KitParts.Lashing(r, new Vector3(xc + s * 3.2f, 4.1f, piles), 0.45f);
            KitParts.Beam(r, Rope, new Vector3(xc + s * 0.9f, deck + 0.3f, bow - 2.5f), new Vector3(xc + s * 3.2f, 4.1f, piles), 0.06f);
        }
        KitBuildings.Inner(r, Worn, null, x0, c0, cw, c1 - c0, 0.12f, 0f);
        float mid = (c0 + c1) * 0.5f;
        r.Place(KitBuildings.Furniture(HulkKit.Id, "capstan table"), xc, mid + 0.6f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "thwart bench"), xc, mid - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "sea chest"), x0 + 0.5f, c0 + 1.6f, 90f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "sea chest"), x0 + cw - 0.5f, c0 + 1.6f, 270f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "galley stove"), x0 + 0.85f, c1 - 0.65f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "lantern hook"), x0 + cw - 0.7f, c1 - 0.4f, 0f);
        var stall = KitBuildings.Furniture(HulkKit.Id, "hatch stall");
        for (float z = c1 + 2.2f; z < fore + 1f; z += 3f)
        {
            if (Mathf.Abs(z - main) < 1.6f || Mathf.Abs(z - fore) < 1.6f) continue;
            r.Place(stall, xc - 1.9f, z, 90f);
            r.Place(stall, xc + 1.9f, z, 270f);
        }
        r.Place(KitBuildings.Furniture(HulkKit.Id, "water cask"), xc, fore + 2.2f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, bow));
        r.Block(SolidShape.Box, Worn, new Vector3(x0, deck, c0), new Vector3(x0 + cw, deck + high + 1f, c1));
        r.Block(SolidShape.Round, Worn, new Vector3(xc - 0.25f, deck, main - 0.25f), new Vector3(xc + 0.25f, deck + 9f, main + 0.25f));
    }

    public static void BreakingYard(KitRecipe r)
    {
        var h = Longship;
        var need = ShipBerth.Needs;
        float w = r.frontage, xc = w * 0.5f, x0 = xc - need.x * 0.5f, x1 = xc + need.x * 0.5f;
        float z0 = YardHead, z1 = z0 + YardRoom, keel = DockFloor + KeelBlock;
        r.waterline = h.depth * WaterShare;
        float street = r.waterline + StreetAbove;
        float hulkX = x0 - 0.9f - h.HalfWidth(4);
        HullsBeside(r, h, need, xc, z0, hulkX);
        KitParts.Decking(r, Worn, new Vector3(x0 - 0.8f, 0f, z0), need.x + 1.6f, YardRoom, DockFloor, 0.6f, true);
        KeelBlocks(r, need, xc, z0, z1, keel);
        r.ShipOn(new Vector3(x0, keel, z0), new Vector3(x1, keel + need.y, z1));
        float headTo = z0 - 0.6f;
        YardHeadDeck(r, w, xc, z1, street, headTo);
        r.Block(SolidShape.Box, Tar, new Vector3(hulkX - h.HalfWidth(4), 0f, z0 + 0.5f), new Vector3(hulkX + h.HalfWidth(4), h.depth, z0 + 0.5f + 2f * h.length + 0.6f));
        r.Block(SolidShape.Box, Tar, new Vector3(w - hulkX - h.HalfWidth(4), 0f, z0 + 0.5f), new Vector3(w - hulkX + h.HalfWidth(4), h.depth, z0 + 0.5f + 2f * h.length + 0.6f));
        r.Block(SolidShape.Box, Worn, new Vector3(0.2f, 0f, 0.05f), new Vector3(w - 0.2f, street + 0.6f, headTo));
    }

    static void YardHeadDeck(KitRecipe r, float w, float xc, float z1, float street, float headTo)
    {
        KitParts.Decking(r, Worn, new Vector3(0.2f, street - 0.08f, 0.05f), w - 0.4f, headTo - 0.05f, 0.08f, 0.35f, false);
        foreach (float x in new[] { 0.4f, w - 0.4f })
            foreach (float z in new[] { 0.4f, headTo - 0.3f })
                KitParts.Post(r, Tar, new Vector3(x, 0f, z), street - 0.08f, 0.3f);
        r.floor = street;
        r.Door(xc, 1.4f, 2.2f, 0.3f, street);
        for (int layer = 0; layer < 4; layer++)
            KitParts.Decking(r, layer % 2 == 0 ? Worn : Fresh, new Vector3(0.6f, street + layer * 0.14f, 1.4f), 2.8f, 3.2f, 0.12f, 0.4f, layer % 2 == 0);
        r.Begin(KitPart.Beam, Worn);
        for (int k = 0; k < 5; k++)
        {
            float y = street + 0.12f + (k % 3) * 0.24f, x = w - 0.9f - (k % 2) * 0.35f - (k / 3) * 0.7f;
            r.Add(SolidShape.Round, k % 2 == 0 ? Worn : Tar, new Vector3(x, y, 3.4f), new Vector3(0.24f, 4.6f, 0.24f), Quaternion.Euler(90f, 0f, 0f));
        }
        r.Place(KitBuildings.Furniture(HulkKit.Id, "rope coil"), xc - 2.2f, 1.6f, 0f, street);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "rope coil"), xc + 2.3f, 1.4f, 0f, street);
        KitParts.Footing(r, HulkCityHulls.Stone, new Vector3(xc + 2.4f, street, 4.8f), 0.4f, 0.3f, r.seed);
        float legs = headTo - 0.3f, apex = street + 7f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Beam(r, Worn, new Vector3(xc + s * 2.6f, street, legs - 0.6f), new Vector3(xc, apex, legs), 0.26f);
            KitParts.Beam(r, Rope, new Vector3(xc, apex, legs), new Vector3(xc + s * 3.2f, street, 1.2f), 0.03f);
        }
        KitParts.Lashing(r, new Vector3(xc, apex - 0.1f, legs), 0.3f);
        KitParts.Beam(r, Rope, new Vector3(xc, apex - 0.2f, legs), new Vector3(xc, street + 2.4f, legs), 0.04f);
        r.Begin(KitPart.Beam, Tar);
        for (float x = 0.5f; x < w - 0.5f; x += 0.55f)
            r.Add(SolidShape.Round, Tar, new Vector3(x, 0.3f, z1 + 1.2f), new Vector3(0.45f, 2f, 0.45f), Quaternion.Euler(90f, 0f, 0f));
        KitParts.Beam(r, Rope, new Vector3(0.4f, 0.55f, z1 + 1.2f), new Vector3(w - 0.4f, 0.55f, z1 + 1.2f), 0.04f);
        r.floor = 0f;
    }

    static void HullsBeside(KitRecipe r, KitHullLines h, Vector3 need, float xc, float z0, float hulkX)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            float hx = xc + s * (xc - hulkX);
            for (int n = 0; n < 2; n++)
            {
                float hz = z0 + 0.5f + n * (h.length + 0.6f);
                float deck = HulkCityHulls.Hull(r, h, hx, hz, h.depth, false, 0f, -1, 0, 3, -1);
                float inner = xc + s * (need.x * 0.5f + 0.12f);
                for (int k = 1; k <= 3; k++)
                {
                    float z = hz + h.length * k / 4f;
                    Shore(r, new Vector3(hx + (inner - hx) * 0.45f, deck, z), new Vector3(inner, 3.2f, z));
                }
                KitParts.Lashing(r, new Vector3(hx, deck + 0.3f, hz + h.length + 0.3f), 0.25f, false);
            }
        }
    }

    static void KeelBlocks(KitRecipe r, Vector3 need, float xc, float z0, float z1, float keel)
    {
        r.Begin(KitPart.Footing, Fresh);
        for (float z = z0 + 1f; z < z1 - 0.5f; z += 2f)
        {
            r.Box(Tar, new Vector3(xc - 0.45f, DockFloor, z - 0.35f), new Vector3(xc + 0.45f, DockFloor + KeelBlock * 0.5f, z + 0.35f));
            r.Box(Fresh, new Vector3(xc - 0.35f, DockFloor + KeelBlock * 0.5f, z - 0.3f), new Vector3(xc + 0.35f, keel, z + 0.3f));
        }
        for (float z = z0 + 4f; z < z1 - 3f; z += 6f)
            foreach (float s in new[] { -1f, 1f })
                Shore(r, new Vector3(xc + s * (need.x * 0.5f + 0.7f), DockFloor, z), new Vector3(xc + s * (need.x * 0.5f + 0.12f), 1.8f, z));
    }

    public static void GreatHull(KitRecipe r)
    {
        var h = Ship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth * 0.62f, 0f);
        float hw = h.HalfWidth(2) - 0.5f, sw = hw * 2f, x0 = xc - hw, s0 = zs + 2.5f, s1 = zs + 20.5f, high = 2.6f;
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, s0), true, sw, high, 0.12f, 0f, new KitOpening(hw - 1f, 2f, 2.3f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, s1 - 0.12f), true, sw, high, 0.12f, 0f);
        foreach (float wx in new[] { x0, x0 + sw - 0.12f })
            KitParts.Wall(r, Worn, null, null, new Vector3(wx, deck, s0 + 0.12f), false, s1 - s0 - 0.24f, high, 0.12f, 0f, new KitOpening(3f, 1.2f, 0.9f, 1.2f), new KitOpening(8.5f, 1.2f, 0.9f, 1.2f), new KitOpening(14f, 1.2f, 0.9f, 1.2f));
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(x0 - 0.15f, deck + high, s0 - 0.15f), sw + 0.3f, s1 - s0 + 0.3f, 1.3f, true);
        float hatch = s1 + 2.2f;
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(xc - 1.2f, deck, hatch - 1.1f), new Vector3(xc + 1.2f, deck + 0.45f, hatch + 1.1f));
        float mast = hatch + 2.6f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, mast), 8f, 0.4f);
        KitParts.Beam(r, Fresh, new Vector3(xc, deck + 1.5f, mast - 0.2f), new Vector3(xc + 0.4f, deck + 5.6f, hatch), 0.18f);
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 7.8f, mast), new Vector3(xc + 0.4f, deck + 5.6f, hatch), 0.03f);
        KitParts.Beam(r, Rope, new Vector3(xc + 0.4f, deck + 5.6f, hatch), new Vector3(xc + 0.4f, deck + 1.6f, hatch), 0.03f);
        foreach (float s in new[] { -1f, 1f })
        {
            for (int k = 0; k < 2; k++) KitParts.Tub(r, Worn, new Vector3(xc + s * 1.9f, deck, hatch - 0.8f + k * 1.1f), 0.8f, 1f);
            KitParts.Tub(r, Tar, new Vector3(xc + s * 1.9f, deck + 1f, hatch - 0.25f), 0.7f, 0.9f);
        }
        float lx = xc - h.beam * 0.5f - 0.2f - MotorCanoe.HalfWidth(4);
        if (lx - MotorCanoe.HalfWidth(4) > 0.05f)
        {
            HulkCityHulls.Hull(r, MotorCanoe, lx, zs + 8f, MotorCanoe.depth, false, 0f, -1, 0, 2);
            KitParts.Beam(r, Rope, new Vector3(lx + 0.4f, 0.5f, zs + 9f), new Vector3(xc - h.beam * 0.5f + 0.2f, deck, zs + 9.5f), 0.03f);
        }
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(x0, deck, s0), new Vector3(x0 + sw, deck + high, s1));
        r.Block(SolidShape.Prism, Tar, new Vector3(x0 - 0.15f, deck + high, s0 - 0.15f), new Vector3(x0 + sw + 0.15f, deck + high + 1.3f, s1 + 0.15f));
    }

    public static void MiddlingHull(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float xc = r.frontage * 0.5f, zs = SternAt, lift = 0.6f;
        float deck = Afloat(r, h, xc, zs, h.depth, lift);
        r.floor = 0f;
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + 3f), lift, 0.3f);
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + h.length - 3f), lift, 0.3f);
        float c0 = zs + 3.4f, c1 = zs + h.length - 3.4f, cw = 2f * h.HalfWidth(2) - 0.3f, x0 = xc - cw * 0.5f, high = v.tall == 1 ? 2.4f : 2f;
        float at = (c1 - c0) * (0.25f + 0.25f * v.door);
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0), true, cw, high, 0.1f, 0f, new KitOpening(cw * 0.5f - 0.45f, 0.9f, Mathf.Min(1.9f, high - 0.1f)));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c1 - 0.1f), true, cw, high, 0.1f, 0f);
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, high, 0.1f, 0f, new KitOpening(at, 0.7f, 0.6f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0 + cw - 0.1f, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, high, 0.1f, 0f, new KitOpening(c1 - c0 - 1.4f - at * 0.5f, 0.7f, 0.6f, 1f));
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(x0 - 0.1f, deck + high, c0 - 0.1f), cw + 0.2f, c1 - c0 + 0.2f, 0.7f + 0.1f * v.age, true, 0.5f, 2);
        KitParts.Lashing(r, new Vector3(xc - h.HalfWidth(1), deck - 0.3f, zs + 1f), 0.2f);
        if (v.extra == 1)
        {
            r.Begin(KitPart.Panel, HulkCityHulls.Canvas);
            r.Add(SolidShape.Box, HulkCityHulls.Canvas, new Vector3(xc, deck + 1.6f, c1 + 0.8f), new Vector3(1.6f, 0.03f, 1.6f), Quaternion.Euler(12f, 0f, 0f));
            KitParts.Post(r, Worn, new Vector3(xc - 0.6f, deck, c1 + 1.4f), 1.4f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(xc + 0.6f, deck, c1 + 1.4f), 1.4f, 0.08f);
        }
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, lift, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(x0, deck, c0), new Vector3(x0 + cw, deck + high, c1));
        r.Block(SolidShape.Prism, Tar, new Vector3(x0, deck + high, c0), new Vector3(x0 + cw, deck + high + 0.8f, c1));
    }

    public static void HalfSunk(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float xc = r.frontage * 0.5f, zs = SternAt;
        int broken = 2 + v.extra;
        float deck = HulkCityHulls.Hull(r, h, xc, zs, h.depth, false, 0f, broken);
        r.waterline = -1f;
        float on = zs + h.Z(broken) - h.Z(0) + 0.2f;
        Gangplank(r, xc, 0.8f, 0.1f, on, 0.35f, deck);
        r.Door(xc, 0.8f, 1.6f, Mathf.Min(on - 0.15f, r.depth * 0.38f), deck);
        float c0 = on + 0.8f + 0.4f * v.door, c1 = zs + h.length - 2.5f;
        foreach (float z in new[] { c0, c1 })
        {
            KitParts.Post(r, Worn, new Vector3(xc - 0.9f, deck, z), 1.8f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(xc + 0.9f, deck, z), 1.8f, 0.08f);
        }
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 1.8f, c0), new Vector3(xc, deck + 1.8f, c1), 0.03f);
        KitParts.ShingleRoof(r, HulkCityHulls.Canvas, null, new Vector3(xc - 1.2f, deck, c0), 2.4f, c1 - c0, 1.8f, true);
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Prism, HulkCityHulls.Canvas, new Vector3(xc - 1.2f, deck, c0), new Vector3(xc + 1.2f, deck + 1.8f, c1));
    }

    public static void SmallHull(KitRecipe r)
    {
        var h = MotorCanoe;
        var v = r.variant;
        float x0 = (r.frontage - h.length) * 0.5f, zc = r.depth * 0.5f, lift = v.tall == 1 ? 1.4f : 1.1f;
        foreach (float x in new[] { x0 + 1f, x0 + h.length - 1f })
        {
            KitParts.Beam(r, Worn, new Vector3(x, 0f, zc - 0.7f), new Vector3(x, lift, zc), 0.08f);
            KitParts.Beam(r, Worn, new Vector3(x, 0f, zc + 0.7f), new Vector3(x, lift, zc), 0.08f);
            KitParts.Lashing(r, new Vector3(x, lift - 0.05f, zc), 0.1f, false);
        }
        HulkCityHulls.Hull(r, h, zc, x0, h.depth, true, lift, alongZ: false);
        float door = x0 + h.length * (0.3f + 0.2f * v.door);
        KitParts.Panel(r, HulkCityHulls.Canvas, new Vector3(x0 + h.length * 0.15f, 0f, zc - 0.63f), new Vector3(door - 0.45f, lift, zc - 0.6f));
        KitParts.Panel(r, HulkCityHulls.Canvas, new Vector3(door + 0.45f, 0f, zc - 0.63f), new Vector3(x0 + h.length * 0.85f, lift, zc - 0.6f));
        r.Begin(KitPart.Floor, HulkCityHulls.Cloth);
        r.Box(HulkCityHulls.Cloth, new Vector3(x0 + 1.2f, 0f, zc - 0.45f), new Vector3(x0 + h.length - 1.2f, 0.12f, zc + 0.45f));
        r.Door(door, 0.9f, lift, zc - 0.62f, 0f);
        if (v.extra == 1) r.Place(KitBuildings.Furniture(HulkKit.Id, "net rack"), x0 + h.length * 0.5f, 0.35f, 0f, 0f);
        r.Block(SolidShape.Prism, Tar, new Vector3(x0, 0f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, lift + h.depth, zc + h.beam * 0.5f), 90f);
    }

    public static void Inn(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float on = zs + Boarded(h, 0), hw = h.HalfWidth(2) - 0.15f, c0 = on + 0.3f, c1 = zs + 6.5f, low = 2.3f;
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - hw, deck, c0), true, hw * 2f, low, 0.1f, 0f, new KitOpening(hw - 0.5f, 1f, 2f));
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - hw, deck, c1 - 0.1f), true, hw * 2f, low, 0.1f, 0f, new KitOpening(hw - 0.5f, 1f, 2f));
        foreach (float wx in new[] { xc - hw, xc + hw - 0.1f })
            KitParts.Wall(r, Worn, null, null, new Vector3(wx, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, low, 0.1f, 0f, new KitOpening(1.2f, 0.7f, 0.6f, 1f));
        float up = deck + low, uw = Mathf.Min(4.6f, r.frontage - 0.6f), u0 = on - 0.2f, u1 = c1 + 0.6f, uhigh = 2.1f;
        KitBuildings.Slab(r, KitPart.FlatRoof, Worn, new Vector3(xc - uw * 0.5f, up, u0), new Vector3(xc + uw * 0.5f, up + 0.12f, u1));
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - uw * 0.5f, up + 0.12f, u0), true, uw, uhigh, 0.1f, 0f, new KitOpening(0.6f, 0.8f, 0.8f, 0.9f), new KitOpening(uw - 1.4f, 0.8f, 0.8f, 0.9f));
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - uw * 0.5f, up + 0.12f, u1 - 0.1f), true, uw, uhigh, 0.1f, 0f, new KitOpening(uw * 0.5f - 0.4f, 0.8f, 0.8f, 0.9f));
        foreach (float wx in new[] { xc - uw * 0.5f, xc + uw * 0.5f - 0.1f })
            KitParts.Wall(r, Worn, null, null, new Vector3(wx, up + 0.12f, u0 + 0.1f), false, u1 - u0 - 0.2f, uhigh, 0.1f, 0f, new KitOpening(1.5f, 0.8f, 0.8f, 0.9f));
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(xc - uw * 0.5f - 0.15f, up + 0.12f + uhigh, u0 - 0.15f), uw + 0.3f, u1 - u0 + 0.3f, 1.4f, false);
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { c0 + 0.6f, c1 - 0.4f })
                KitParts.Beam(r, Worn, new Vector3(xc + s * (h.HalfWidth(2) - 0.05f), deck - 0.2f, z), new Vector3(xc + s * (uw * 0.5f - 0.15f), up - 0.05f, z), 0.12f);
        float mast = c1 + 1.2f, a0 = mast + 0.8f, a1 = zs + h.length - 3.2f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, mast), 7f, 0.3f);
        KitParts.Beam(r, Worn, new Vector3(xc - 2.4f, deck + 6.5f, mast), new Vector3(xc + 2.4f, deck + 6.5f, mast), 0.12f);
        foreach (float s in new[] { -1f, 1f }) Lantern(r, new Vector3(xc + s * 2.2f, deck + 6.4f, mast));
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 6.8f, mast), new Vector3(xc, deck + 2f, zs + h.length - 0.4f), 0.02f);
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { a0, a1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * 0.95f, deck, z), 2.3f, 0.08f);
        r.Begin(KitPart.Panel, HulkCityHulls.Canvas);
        r.Add(SolidShape.Box, HulkCityHulls.Canvas, new Vector3(xc, deck + 2.35f, (a0 + a1) * 0.5f), new Vector3(2.4f, 0.03f, a1 - a0 + 0.6f), Quaternion.identity);
        ShopSign(r, xc, deck, zs + 1.2f, HulkCityHulls.Canvas, SolidShape.Round, new Vector3(0.3f, 0.45f, 0.3f), "a lantern");
        KitBuildings.Inner(r, Worn, null, xc - hw, c0, hw * 2f, a1 + 0.6f - c0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "sea chest"), xc - hw + 0.45f, c0 + 1.6f, 90f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "lantern hook"), xc - hw + 0.6f, c1 - 0.35f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "capstan table"), xc, (a0 + a1) * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "thwart bench"), xc, (a0 + a1) * 0.5f - 1.3f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(xc - uw * 0.5f, deck, u0), new Vector3(xc + uw * 0.5f, up + uhigh, u1));
        r.Block(SolidShape.Round, Worn, new Vector3(xc - 0.15f, deck, mast - 0.15f), new Vector3(xc + 0.15f, deck + 7f, mast + 0.15f));
    }

    public static void DrownedBell(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, xc = w * 0.5f, gz = 0.5f, gate = 3.4f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Tar, new Vector3(xc + s * 1.3f, 0f, gz), gate + 0.2f, 0.36f);
            KitParts.Lashing(r, new Vector3(xc + s * 1.3f, gate, gz), 0.36f);
        }
        KitParts.Beam(r, Worn, new Vector3(xc - 1.7f, gate, gz), new Vector3(xc + 1.7f, gate, gz), 0.2f);
        KitParts.Beam(r, Rope, new Vector3(xc, gate, gz), new Vector3(xc, gate - 0.35f, gz), 0.03f);
        r.Begin(KitPart.Tub, HulkCityHulls.Stone);
        r.Add(SolidShape.Dome, HulkCityHulls.Stone, new Vector3(xc, gate - 0.7f, gz), new Vector3(0.7f, 0.7f, 0.7f), Quaternion.identity);
        r.Add(SolidShape.Round, HulkCityHulls.Stone, new Vector3(xc, gate - 1.05f, gz), new Vector3(0.8f, 0.08f, 0.8f), Quaternion.identity);
        r.Add(SolidShape.Round, Rope, new Vector3(xc, gate - 1.25f, gz), new Vector3(0.1f, 0.3f, 0.1f), Quaternion.identity);
        r.Door(xc, 1.4f, gate - 1.4f, 0.3f, 0f);
        float ring = Mathf.Min(w, d) * 0.36f, cz = d * 0.6f, walk = 0.25f;
        KitParts.Decking(r, Worn, new Vector3(xc - 0.6f, walk - 0.06f, gz + 0.4f), 1.2f, cz - ring - gz - 0.2f, 0.06f, 0.35f, true);
        KitBuildings.Slab(r, KitPart.Plank, Fresh, new Vector3(xc - 1.2f, walk - 0.06f, cz - ring - 0.1f), new Vector3(xc + 1.2f, walk, cz - ring + 0.7f));
        const int piles = 7;
        var last = Vector3.zero;
        for (int k = 0; k <= piles; k++)
        {
            float a = Mathf.PI * 2f * (k + 0.5f) / piles - Mathf.PI * 0.5f;
            var p = new Vector3(xc + Mathf.Cos(a) * ring, 0f, cz + Mathf.Sin(a) * ring);
            if (k < piles) KitParts.Post(r, Tar, p, 2.2f, 0.3f);
            if (k > 0) KitParts.Beam(r, Rope, last + Vector3.up * 1.9f, p + Vector3.up * 1.9f, 0.05f);
            last = p;
        }
        var l = Longship;
        float bz = cz - l.length * 0.375f * 0.5f;
        HulkCityHulls.Hull(r, l, xc, bz, 0.45f, false, 0f, -1, 5, 2, -1, false);
        KitParts.Beam(r, Worn, new Vector3(xc, 0.45f, bz + 1.4f), new Vector3(xc + 0.8f, 2.9f, bz + 2.4f), 0.2f);
        r.waterline = -1f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - 1.7f, 0f, gz - 0.2f), new Vector3(xc + 1.7f, gate + 0.2f, gz + 0.2f));
        r.Block(SolidShape.Round, Tar, new Vector3(xc - ring, 0f, cz - ring), new Vector3(xc + ring, 2.2f, cz + ring));
    }

    public static void FishMarket(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt, apart = Mathf.Min(2.4f, xc - h.HalfWidth(4) - 0.1f);
        float deck = 0f;
        foreach (float s in new[] { -1f, 1f }) deck = HulkCityHulls.Hull(r, h, xc + s * apart, zs, h.depth, false, 0f, -1, 0, 4, -1, false);
        r.waterline = h.depth * WaterShare;
        float street = r.waterline + StreetAbove, half = apart + 0.6f, st0 = zs + 0.4f, st1 = zs + h.length - 1.6f;
        KitParts.Decking(r, Worn, new Vector3(xc - half, deck, st0), half * 2f, st1 - st0, 0.08f, 0.4f, false);
        Landing(r, xc, 1.4f, street);
        Gangplank(r, xc, 1.2f, LandingDeep, st0, street, deck + 0.08f);
        r.floor = deck + 0.08f;
        r.Door(xc, 1.2f, 2.2f, st0 + 0.1f, r.floor);
        float a0 = st0 + 1.4f, a1 = st1 - 0.3f;
        foreach (float s in new[] { -1f, 1f })
        {
            foreach (float z in new[] { a0, (a0 + a1) * 0.5f, a1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * (half - 0.1f), r.floor, z), 2.8f, 0.12f);
            r.Begin(KitPart.Panel, HulkCityHulls.Canvas);
            r.Add(SolidShape.Box, HulkCityHulls.Canvas, new Vector3(xc + s * (half - 0.9f), r.floor + 2.7f, (a0 + a1) * 0.5f), new Vector3(1.9f, 0.03f, a1 - a0 + 0.4f), Quaternion.Euler(0f, 0f, s * 10f));
        }
        KitBuildings.Inner(r, Worn, null, xc - half, st0, half * 2f, st1 - st0, 0.1f, 0f);
        var stall = KitBuildings.Furniture(HulkKit.Id, "hatch stall");
        for (float z = a0 + 0.6f; z < a1 - 0.8f; z += 2.6f)
        {
            r.Place(stall, xc - half + 0.75f, z, 90f);
            r.Place(stall, xc + half - 0.75f, z, 270f);
        }
        r.Place(KitBuildings.Furniture(HulkKit.Id, "net rack"), xc, st1 - 0.45f, 180f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - apart - h.HalfWidth(4), 0f, zs), new Vector3(xc + apart + h.HalfWidth(4), deck, zs + h.length));
        r.Block(SolidShape.Box, HulkCityHulls.Canvas, new Vector3(xc - half, deck, a0), new Vector3(xc + half, deck + 2.9f, a1));
    }
}
