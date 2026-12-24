using UnityEngine;
using static HulkCityHulls;

// The hulls the city of lashed hulks works and sells from: the chandler, the salvage seller, the rope maker, the fishmonger, the tar boiler, the smokehouse, the net loft, the fish landing and the workshop hull.
public static class HulkCityTrades
{
    public static void Chandler(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float m0 = zs + 3f, m1 = zs + h.length - 2.6f, ridge = deck + 4f, half = Mathf.Min(2.7f, xc - 0.2f), eave = deck + 1.3f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, m0), 4.3f, 0.22f);
        KitParts.Post(r, Worn, new Vector3(xc, deck, m1), 4.3f, 0.22f);
        KitParts.Beam(r, Rope, new Vector3(xc, ridge, m0), new Vector3(xc, ridge, m1), 0.04f);
        KitParts.ShingleRoof(r, HulkCityHulls.Canvas, null, new Vector3(xc - half, eave, m0 - 0.4f), half * 2f, m1 - m0 + 0.8f, ridge - eave, true);
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Beam(r, Rope, new Vector3(xc + s * half, eave, m0), new Vector3(xc + s * (h.HalfWidth(2) - 0.1f), deck + 0.9f, m0 + 0.6f), 0.02f);
            KitParts.Beam(r, Rope, new Vector3(xc + s * half, eave, m1), new Vector3(xc + s * (h.HalfWidth(6) - 0.1f), deck + 0.9f, m1 - 0.6f), 0.02f);
        }
        for (float z = m0 + 1.5f; z < m1 - 0.5f; z += 1.8f) Lantern(r, new Vector3(xc, ridge - 0.3f, z));
        ShopSign(r, xc, deck, zs + 0.9f, HulkCityHulls.Canvas, SolidShape.Box, new Vector3(0.5f, 0.6f, 0.04f), "a sail");
        float f0 = zs + 3.5f, f1 = zs + 10.5f, fw = 2f * h.HalfWidth(2) - 0.3f;
        KitBuildings.Inner(r, Worn, null, xc - fw * 0.5f, f0, fw, f1 - f0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "net rack"), xc + fw * 0.5f - 0.35f, (f0 + f1) * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "sea chest"), xc - fw * 0.5f + 0.4f, f0 + 0.9f, 90f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "sea chest"), xc - fw * 0.5f + 0.4f, f1 - 1.2f, 90f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Prism, HulkCityHulls.Canvas, new Vector3(xc - half, eave, m0 - 0.4f), new Vector3(xc + half, ridge, m1 + 0.4f));
    }

    static void Anchor(KitRecipe r, Vector3 crown, float high, float lean)
    {
        var ring = crown + new Vector3(lean, high, 0f);
        KitParts.Beam(r, HulkCityHulls.Stone, crown, ring, 0.1f, false);
        KitParts.Beam(r, HulkCityHulls.Stone, ring + new Vector3(0f, -0.25f, -0.5f), ring + new Vector3(0f, -0.25f, 0.5f), 0.08f);
        KitParts.Beam(r, HulkCityHulls.Stone, crown, crown + new Vector3(-0.4f, 0.35f, 0f), 0.09f, false);
        KitParts.Beam(r, HulkCityHulls.Stone, crown, crown + new Vector3(0.4f, 0.35f, 0f), 0.09f, false);
    }

    public static void SalvageSeller(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float c0 = zs + 2.4f, c1 = zs + 5.6f, cw = 2f * h.HalfWidth(2) - 0.4f, high = 1.9f;
        KitParts.Wall(r, Tar, null, null, new Vector3(xc - cw * 0.5f, deck, c0), true, cw, high, 0.1f, 0f, new KitOpening(cw * 0.5f - 0.5f, 1f, 1.8f));
        KitParts.Wall(r, Tar, null, null, new Vector3(xc - cw * 0.5f, deck, c1 - 0.1f), true, cw, high, 0.1f, 0f, new KitOpening(cw * 0.5f - 0.5f, 1f, 1.8f));
        foreach (float wx in new[] { xc - cw * 0.5f, xc + cw * 0.5f - 0.1f })
            KitParts.Wall(r, Tar, null, null, new Vector3(wx, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, high, 0.1f, 0f, new KitOpening(0.4f, 2.2f, 0.7f, 0.9f));
        KitParts.FlatRoof(r, Worn, null, new Vector3(xc - cw * 0.5f - 0.2f, deck + high, c0 - 0.2f), cw + 0.4f, c1 - c0 + 0.4f, 0.1f, 0f, 0f);
        float foot = zs + h.length - 4.2f, apex = zs + h.length + 0.4f, top = deck + 5.4f;
        foreach (float s in new[] { -1f, 1f })
            KitParts.Beam(r, Worn, new Vector3(xc + s * (h.HalfWidth(6) - 0.2f), deck, foot), new Vector3(xc, top, apex - 0.2f), 0.2f);
        KitParts.Lashing(r, new Vector3(xc, top - 0.1f, apex - 0.2f), 0.25f);
        KitParts.Beam(r, Rope, new Vector3(xc, top - 0.2f, apex - 0.2f), new Vector3(xc, deck + 2.6f, apex - 0.2f), 0.03f);
        Anchor(r, new Vector3(xc, deck + 1.2f, apex - 0.2f), 1.3f, 0f);
        Anchor(r, new Vector3(xc - 0.6f, deck, zs + 7.4f), 1.4f, -0.3f);
        Anchor(r, new Vector3(xc + 0.6f, deck, zs + 9f), 1.2f, 0.3f);
        KitParts.Footing(r, HulkCityHulls.Stone, new Vector3(xc + 0.5f, deck, zs + 11f), 0.35f, 0.28f, r.seed, 7);
        float wx2 = xc + h.HalfWidth(4) + 0.1f + MotorCanoe.HalfWidth(4);
        if (wx2 + MotorCanoe.HalfWidth(4) < r.frontage - 0.05f) Hull(r, MotorCanoe, wx2, zs + 4f, MotorCanoe.depth * 0.6f, false, 0f, 4, 0, 2);
        ShopSign(r, xc, deck, zs + 0.9f, HulkCityHulls.Stone, SolidShape.Prism, new Vector3(0.4f, 0.5f, 0.1f), "an anchor");
        KitBuildings.Inner(r, Worn, null, xc - cw * 0.5f, c0, cw, c1 - c0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "sea chest"), xc - cw * 0.5f + 0.4f, c0 + 1.6f, 90f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "lantern hook"), xc + cw * 0.5f - 0.6f, c1 - 0.35f, 180f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Tar, new Vector3(xc - cw * 0.5f, deck, c0), new Vector3(xc + cw * 0.5f, deck + high, c1));
        r.Block(SolidShape.Pyramid, Worn, new Vector3(xc - h.HalfWidth(6), deck, foot), new Vector3(xc + h.HalfWidth(6), top, apex));
    }

    public static void RopeMaker(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float w0 = zs + 2.6f, w1 = zs + h.length - 2.4f, over = deck + 2.65f;
        for (float z = w0; z <= w1 + 0.01f; z += (w1 - w0) / 4f)
        {
            float hw = Mathf.Min(1f, h.HalfWidth(Mathf.Clamp(Mathf.RoundToInt((z - zs) / h.length * 8f), 1, 7)) - 0.3f);
            KitParts.Post(r, Worn, new Vector3(xc - hw, deck, z), 2.9f, 0.1f);
            KitParts.Post(r, Worn, new Vector3(xc + hw, deck, z), 2.9f, 0.1f);
            KitParts.Beam(r, Worn, new Vector3(xc - hw, deck + 2.8f, z), new Vector3(xc + hw, deck + 2.8f, z), 0.08f);
        }
        foreach (float dx in new[] { -0.35f, 0f, 0.35f })
            KitParts.Beam(r, Rope, new Vector3(xc + dx, over, w0), new Vector3(xc + dx, over, w1 + 0.6f), 0.03f);
        r.Begin(KitPart.Tub, Fresh);
        r.Add(SolidShape.Round, Fresh, new Vector3(xc, deck + 1.6f, w1 + 0.8f), new Vector3(1.3f, 0.12f, 1.3f), Quaternion.Euler(90f, 0f, 0f));
        KitParts.Post(r, Worn, new Vector3(xc, deck, w1 + 1f), 1.6f, 0.16f);
        var coil = KitBuildings.Furniture(HulkKit.Id, "rope coil");
        r.Place(coil, xc + 0.6f, w0 + 1.2f, 0f, deck);
        r.Place(coil, xc + 0.6f, w0 + 3.4f, 0f, deck);
        float pile = r.depth - 0.35f;
        KitParts.Post(r, Tar, new Vector3(xc, 0f, pile), deck + 2.6f, 0.4f);
        KitParts.Lashing(r, new Vector3(xc, deck + 2.3f, pile), 0.4f);
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 2.3f, pile), new Vector3(xc, over, w1 + 0.6f), 0.05f);
        ShopSign(r, xc, deck, zs + 0.9f, Rope, SolidShape.Round, new Vector3(0.4f, 0.4f, 0.15f), "a knot");
        float f0 = zs + 3.5f, f1 = zs + 10.5f, fw = 2f * h.HalfWidth(2) - 0.3f;
        KitBuildings.Inner(r, Worn, null, xc - fw * 0.5f, f0, fw, f1 - f0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "lantern hook"), xc - fw * 0.5f + 0.55f, f0 + 0.3f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(xc - 1f, deck, w0), new Vector3(xc + 1f, deck + 2.9f, w1));
    }

    public static void Fishmonger(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float on = zs + Boarded(h, 0), k0 = on + 0.5f, k1 = on + 2.1f;
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(xc + 0.2f, deck, k0), new Vector3(xc + 1f, deck + 0.9f, k1));
        foreach (float z in new[] { k0, k1 })
        {
            KitParts.Post(r, Worn, new Vector3(xc - 1f, deck, z), 2.4f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(xc + 1f, deck, z), 2.4f, 0.08f);
        }
        r.Begin(KitPart.Panel, HulkCityHulls.Canvas);
        r.Add(SolidShape.Box, HulkCityHulls.Canvas, new Vector3(xc, deck + 2.45f, (k0 + k1) * 0.5f), new Vector3(2.4f, 0.03f, k1 - k0 + 0.6f), Quaternion.Euler(6f, 0f, 0f));
        float r0 = k1 + 1f, r1 = zs + h.length - 2.6f, reach = Mathf.Min(2.8f, xc - 0.1f);
        foreach (float s in new[] { -1f, 1f })
            KitParts.Screen(r, Worn, HulkCityHulls.Cloth, new Vector3(xc + s * 1.05f - 0.05f, deck + 0.8f, r0), false, r1 - r0, 1.3f, 5, 2, 0.1f);
        for (float z = r0 + 0.5f; z < r1; z += 1.6f)
        {
            KitParts.Beam(r, Worn, new Vector3(xc - reach, deck + 2.1f, z), new Vector3(xc + reach, deck + 2.1f, z), 0.07f);
            r.Begin(KitPart.Panel, Fresh);
            foreach (float s in new[] { -1f, 1f })
                for (int k = 0; k < 2; k++)
                    r.Add(SolidShape.Dome, Fresh, new Vector3(xc + s * (reach - 0.25f - k * 0.45f), deck + 1.7f, z), new Vector3(0.18f, 0.55f, 0.08f), Quaternion.Euler(180f, 0f, 0f));
        }
        r.Place(KitBuildings.Furniture(HulkKit.Id, "water cask"), xc - 0.4f, r1 + 0.9f, 0f);
        ShopSign(r, xc, deck, zs + 0.9f, Fresh, SolidShape.Dome, new Vector3(0.2f, 0.55f, 0.1f), "a fish");
        float f0 = k1 + 0.2f, f1 = r1, fw = 2f * h.HalfWidth(2) - 0.3f;
        KitBuildings.Inner(r, Worn, null, xc - fw * 0.5f, on, fw, f1 - on, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "thwart bench"), xc - 0.55f, (k0 + k1) * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "lantern hook"), xc - 0.4f, f0 + 0.3f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Fresh, new Vector3(xc - reach, deck + 0.8f, r0), new Vector3(xc + reach, deck + 2.2f, r1));
    }

    public static void TarBoiler(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = 1f;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f, 4);
        float fire = zs + 3.4f;
        KitBuildings.Slab(r, KitPart.Footing, HulkCityHulls.Stone, new Vector3(xc - 0.8f, deck, fire - 0.8f), new Vector3(xc + 0.8f, deck + 0.6f, fire + 0.8f));
        KitParts.Tub(r, Tar, new Vector3(xc, deck + 0.6f, fire), 1.4f, 0.9f);
        KitParts.Post(r, Tar, new Vector3(xc, deck, fire + 1f), 4.2f, 0.32f);
        KitParts.Post(r, Worn, new Vector3(xc - 1.1f, deck, zs + 1.6f), 1.8f, 0.12f);
        KitParts.Beam(r, Fresh, new Vector3(xc - 1.2f, deck + 1.5f, zs + 1.2f), new Vector3(xc - 0.1f, deck + 2.1f, fire - 0.2f), 0.08f);
        KitParts.Beam(r, Rope, new Vector3(xc - 0.1f, deck + 2.1f, fire - 0.2f), new Vector3(xc - 0.1f, deck + 1.6f, fire - 0.2f), 0.02f);
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { zs + 5.2f, zs + 6f })
                KitParts.Tub(r, Tar, new Vector3(xc + s * 0.5f, deck, z), 0.55f, 0.8f);
        float cx = xc + h.HalfWidth(4) + 0.45f;
        if (cx + 0.35f < r.frontage - 0.02f)
        {
            r.Begin(KitPart.Tub, Tar);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, k == 1 ? Worn : Tar, new Vector3(cx, 0.32f, zs + 1.2f + k * 1f), new Vector3(0.6f, 0.9f, 0.6f), Quaternion.Euler(90f, 0f, 0f));
            KitParts.Beam(r, Rope, new Vector3(cx, 0.62f, zs + 0.6f), new Vector3(cx, 0.62f, zs + 3.8f), 0.03f);
        }
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length * 0.5f));
        r.Block(SolidShape.Box, HulkCityHulls.Stone, new Vector3(xc - 0.8f, deck, fire - 0.8f), new Vector3(xc + 0.8f, deck + 1.5f, fire + 0.8f));
        r.Block(SolidShape.Round, Tar, new Vector3(xc - 0.16f, deck, fire + 0.84f), new Vector3(xc + 0.16f, deck + 4.2f, fire + 1.16f));
    }

    public static void Smokehouse(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = 1f;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f, 4);
        float tz = zs + 3.4f, tw = 2.4f, td = 2.6f, th = 4.6f;
        KitParts.Tower(r, Tar, Worn, new Vector3(xc, deck, tz), tw, td, th, TowerHead.Slats, 1.1f);
        KitBuildings.Slab(r, KitPart.Footing, HulkCityHulls.Stone, new Vector3(xc - 0.5f, deck, tz - td * 0.5f - 0.5f), new Vector3(xc + 0.5f, deck + 0.4f, tz - td * 0.5f));
        r.Begin(KitPart.Beam, Worn);
        for (int k = 0; k < 6; k++)
            r.Add(SolidShape.Round, Worn, new Vector3(xc + 0.7f + (k % 3) * 0.12f, deck + 0.1f + (k / 3) * 0.18f, zs + 1.2f), new Vector3(0.16f, 1f, 0.16f), Quaternion.Euler(0f, 0f, 90f));
        KitParts.Screen(r, Worn, Fresh, new Vector3(xc - 0.9f, deck, zs + 5.6f), true, 1.8f, 1.5f, 4, 2, 0.1f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length * 0.5f));
        r.Block(SolidShape.Box, Tar, new Vector3(xc - tw * 0.5f, deck, tz - td * 0.5f), new Vector3(xc + tw * 0.5f, deck + th, tz + td * 0.5f));
    }

    public static void NetLoft(KitRecipe r)
    {
        var c = MotorCanoe;
        float xc = r.frontage * 0.5f, zs = 1f, apart = Mathf.Min(1.6f, xc - c.HalfWidth(4) - 0.05f);
        foreach (float s in new[] { -1f, 1f }) Hull(r, c, xc + s * apart, zs, c.depth, false, 0f, -1, 0, 3, -1, false);
        r.waterline = c.depth * WaterShare;
        float raft = c.depth + 0.06f, street = r.waterline + StreetAbove, half = apart + c.HalfWidth(4);
        KitParts.Decking(r, Worn, new Vector3(xc - half, c.depth, zs + 0.3f), half * 2f, c.length - 0.6f, 0.06f, 0.35f, false);
        Landing(r, xc, 1.4f, street);
        Gangplank(r, xc, 0.9f, LandingDeep, zs + 0.3f, street, raft);
        r.floor = raft;
        r.Door(xc, 0.9f, 2f, zs + 0.5f, raft);
        float loft = raft + 2.3f, p0 = zs + 0.6f, p1 = zs + c.length - 0.9f, px = half - 0.2f;
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { p0, p1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * px, raft, z), 2.3f + 1.6f, 0.14f);
        KitParts.Decking(r, Worn, new Vector3(xc - px - 0.1f, loft, p0 - 0.1f), px * 2f + 0.2f, p1 - p0 + 0.2f, 0.06f, 0.35f, true);
        float eaves = loft + 1.6f;
        var l = Longship;
        float roofZ = Mathf.Min(zs, r.depth - l.length * 0.5f - 0.05f);
        Hull(r, l, xc, roofZ, l.depth, true, eaves, -1, 4, 3);
        foreach (float s in new[] { -1f, 1f })
            KitParts.Screen(r, null, Rope, new Vector3(xc + s * (px + 0.15f) - 0.05f, raft + 0.5f, p0 + 0.2f), false, p1 - p0 - 0.4f, loft - raft - 0.55f, 6, 3, 0.06f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Worn, new Vector3(xc - half, 0f, zs), new Vector3(xc + half, loft, zs + c.length));
        r.Block(SolidShape.Prism, Tar, new Vector3(xc - l.HalfWidth(4), eaves, roofZ), new Vector3(xc + l.HalfWidth(4), eaves + l.depth, roofZ + l.length * 0.5f));
    }

    public static void FishLanding(KitRecipe r)
    {
        var c = MotorCanoe;
        float w = r.frontage, stage = 0.5f, s1 = Mathf.Min(4.6f, r.depth * 0.38f);
        KitParts.Decking(r, Worn, new Vector3(0.2f, stage - 0.06f, 0.05f), w - 0.4f, s1 - 0.05f, 0.06f, 0.35f, false);
        foreach (float x in new[] { 0.35f, w - 0.35f })
            foreach (float z in new[] { 0.3f, s1 - 0.3f })
                KitParts.Post(r, Tar, new Vector3(x, 0f, z), stage + 0.4f, 0.2f);
        r.floor = stage;
        r.Door(w * 0.5f, 1.2f, 2f, 0.3f, stage);
        float ramp = 2.6f, slope = Mathf.Atan2(stage, ramp) * Mathf.Rad2Deg;
        r.Begin(KitPart.Decking, Worn);
        for (float x = 0.6f; x < w - 0.6f; x += 0.45f)
            r.Add(SolidShape.Box, Worn, new Vector3(x + 0.2f, stage * 0.5f, s1 + ramp * 0.5f), new Vector3(0.4f, 0.06f, Mathf.Sqrt(ramp * ramp + stage * stage)), Quaternion.Euler(slope, 0f, 0f));
        float cz = Mathf.Min(s1 + ramp + 0.2f, r.depth - c.length - 0.05f);
        foreach (float s in new[] { 0.28f, 0.72f })
            Hull(r, c, w * s, cz, c.depth, false, 0f, -1, 0, 3);
        r.waterline = -1f;
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(0.6f, stage + 0.8f, 1.6f), new Vector3(2.4f, stage + 0.88f, 2.4f));
        foreach (float x in new[] { 0.7f, 2.3f })
            foreach (float z in new[] { 1.7f, 2.3f })
                KitParts.Post(r, Worn, new Vector3(x, stage, z), 0.8f, 0.08f);
        for (int k = 0; k < 3; k++) KitParts.Tub(r, HulkCityHulls.Cloth, new Vector3(w - 0.8f - k * 0.6f, stage, 1.4f), 0.5f, 0.45f);
        r.Place(KitBuildings.Furniture(HulkKit.Id, "net rack"), w * 0.5f + 0.6f, s1 - 0.45f, 180f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Worn, new Vector3(0.2f, 0f, 0.05f), new Vector3(w - 0.2f, stage + 1.6f, s1));
        r.Block(SolidShape.Box, Tar, new Vector3(w * 0.28f - c.HalfWidth(4), 0f, cz), new Vector3(w * 0.72f + c.HalfWidth(4), c.depth + 0.5f, cz + c.length));
    }

    public static void WorkshopHull(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float xc = r.frontage * 0.5f, zs = SternAt, lift = 0.6f;
        float deck = Afloat(r, h, xc, zs, h.depth, lift);
        r.floor = 0f;
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + 3f), lift, 0.3f);
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + h.length - 3f), lift, 0.3f);
        float half = h.HalfWidth(2) - 0.3f, a0 = zs + h.length * 0.3f, a1 = zs + h.length * (v.extra == 1 ? 0.75f : 0.68f), high = v.tall == 1 ? 2.6f : 2.3f;
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { a0, (a0 + a1) * 0.5f, a1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * half, deck, z), high, 0.12f);
        r.Begin(KitPart.Panel, HulkCityHulls.Canvas);
        r.Add(SolidShape.Prism, HulkCityHulls.Canvas, new Vector3(xc, deck + high + 0.35f, (a0 + a1) * 0.5f), new Vector3(half * 2f + 0.4f, 0.7f, a1 - a0 + 0.4f), Quaternion.identity);
        KitParts.Plank(r, Worn, new Vector3(xc + half - 0.7f, deck + 0.8f, a0 + 0.4f), new Vector3(xc + half - 0.1f, deck + 0.88f, a1 - 0.4f));
        for (int i = 0; i < 3; i++)
        {
            float y = deck + 0.3f + i * 0.25f;
            KitParts.Beam(r, Fresh, new Vector3(xc - half + 0.4f, y, a0 + 0.5f), new Vector3(xc - half + 0.4f, y, a1 - 0.5f), 0.2f, false);
        }
        KitParts.Post(r, HulkCityHulls.Stone, new Vector3(xc, deck, a1 + 1.4f), 0.4f, 1f);
        KitParts.Tub(r, Tar, new Vector3(xc, deck + 0.4f, a1 + 1.4f), 0.7f, 0.6f);
        KitParts.Lashing(r, new Vector3(xc - h.HalfWidth(1), deck - 0.3f, zs + 1f), 0.2f);
        float bow = zs + h.length - 2.5f, legs = 6.5f;
        var head = new Vector3(xc, deck + legs, bow + 1.2f);
        foreach (float s in new[] { -1f, 1f }) KitParts.Beam(r, Fresh, new Vector3(xc + s * (h.HalfWidth(KitHullLines.Stations - 2) - 0.2f), deck, bow), head, 0.18f);
        KitParts.Beam(r, Rope, head, head - new Vector3(0f, legs - 1.2f, 0f), 0.03f);
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, lift, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Prism, HulkCityHulls.Canvas, new Vector3(xc - half, deck + high, a0), new Vector3(xc + half, deck + high + 0.7f, a1));
    }
}
