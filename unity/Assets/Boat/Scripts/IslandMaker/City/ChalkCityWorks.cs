using UnityEngine;
using static ChalkCityParts;
using static ChalkKit;

// Where the chalk city works: the loom hall, the cider house, the tithe barn, the windmill, the tannery and its pits, the tar shed, the warehouse, the shipyard's slip, the fish landing and the workshop; and its burial ground.
public static class ChalkCityWorks
{
    public static void LoomHall(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 3.6f;
        var north = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1f; z < d - 2f; z += 2.2f) north.Add(new KitOpening(z, 1f, 2.4f, 0.9f));
        var front = KitBuildings.Front(r, w, w * 0.5f, 2);
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front, null, north.ToArray());
        r.Door(Inset + w * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        int bays = Mathf.Max(3, Mathf.RoundToInt(d / 4f));
        float bay = (d + 0.4f) / bays, rise = bay * 0.6f;
        for (int i = 0; i < bays; i++)
            StrawRoof(r, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f + i * bay), w + 0.4f, bay, rise, false, 0f, 0.2f);
        foreach (float z in new[] { Inset, Inset + d - GableThick }) KitBuildings.Slab(r, KitPart.Wall, Flint, new Vector3(Inset, high, z), new Vector3(Inset + w, high + 0.24f, z + GableThick));
        KitBuildings.Sign(r, Oak, Chalk, CityLooks.Cloth, new Vector3(Inset + 0.3f, 2.9f, 0.2f), 1f, SolidShape.Box, new Vector3(0.45f, 0.6f, 0.04f));
        r.sign = "a length of woven cloth";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, Thick, high);
        var loom = KitBuildings.Furniture(Id, "oak loom");
        for (float z = 3f; z < d - 2.5f; z += 3.2f) r.Place(loom, Inset + 1.6f, Inset + z, 90f);
        r.Place(KitBuildings.Furniture(Id, "oak chest"), Inset + w - 0.8f, Inset + d - 1f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Box, RoofStraw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise * 0.5f, Inset + d + 0.2f));
    }

    public static void CiderHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = (r.depth - Inset * 2f) * 0.66f, high = KitBuildings.Storey + 0.9f;
        float shop = Mathf.Min(3.2f, w - 2f);
        var front = new[] { new KitOpening((w - shop) * 0.5f, shop, 2.4f) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front);
        r.Door(Inset + w * 0.5f, shop, 2.4f, Inset);
        float rise = w * 0.75f;
        StrawRoof(r, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true, 0.2f, 0.2f);
        KitBuildings.Sign(r, Oak, Chalk, Oak, new Vector3(Inset + 0.2f, 2.9f, 0.2f), 1f, SolidShape.Round, new Vector3(0.32f, 0.3f, 0.32f));
        r.sign = "an apple";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + w * 0.5f, Inset + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "cider press"), Inset + 1.4f, Inset + d - 1.4f, 90f);
        r.Place(KitBuildings.Furniture(Id, "cheese shelves"), Inset + w - 0.8f, Inset + d * 0.6f, 270f);
        r.Place(KitBuildings.Furniture(Id, "oak settle"), Inset + w * 0.5f + 0.4f, Inset + d - 0.8f, 180f);
        r.Inside = false;
        float yard = Inset + d + 0.7f;
        for (float z = yard; z + 0.45f < r.depth - 0.3f; z += 1.1f)
        {
            foreach (float rail in new[] { z - 0.3f, z + 0.3f })
                KitParts.Beam(r, Oak, new Vector3(Inset + 0.4f, 0.2f, rail), new Vector3(Inset + w - 0.4f, 0.2f, rail), 0.15f, false);
            for (float x = Inset + 0.5f; x + 0.9f < Inset + w - 0.4f; x += 1.05f)
                KitParts.Beam(r, Oak, new Vector3(x, 0.62f, z), new Vector3(x + 0.9f, 0.62f, z), 0.75f);
        }
        r.Block(SolidShape.Box, Oak, new Vector3(Inset, 0f, Inset + d), new Vector3(Inset + w, 1f, r.depth - Inset));
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    public static void TitheBarn(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 1.8f;
        var front = new[] { new KitOpening(w * 0.5f - 2f, 4f, high) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, 0.6f, Plinth, front);
        KitParts.Wall(r, Oak, null, null, new Vector3(Inset + w * 0.5f - 2f, high, Inset), true, 4f, 2.4f, 0.2f, 0f, new KitOpening(0.1f, 3.8f, 2.3f));
        r.Door(Inset + w * 0.5f, 4f, 4f, Inset);
        for (float z = 3f; z < d - 1f; z += 4f)
        {
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.25f, 0f, Inset + z), 5.2f, 0.4f);
            KitParts.Post(r, Oak, new Vector3(Inset + w * 0.75f, 0f, Inset + z), 5.2f, 0.4f);
        }
        float rise = w * 0.75f;
        StrawRoof(r, Oak, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, true, 0.2f, 0.2f, 4f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, Inset + d + 0.2f));
    }

    public static void Windmill(KitRecipe r)
    {
        float cx = r.frontage * 0.5f, cz = r.depth * 0.5f, lift = 0.8f * r.variant.tall;
        float post = 4.2f + lift, bw = 3.2f, bd = 4.6f, y0 = 5f + lift, bh = 4.8f, rise = 1.4f;
        for (int i = 0; i < 4; i++)
        {
            float a = Mathf.PI * 0.5f * i + Mathf.PI * 0.25f;
            var p = new Vector3(cx + Mathf.Cos(a) * 2.4f, 0f, cz + Mathf.Sin(a) * 2.4f);
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, p - new Vector3(0.45f, 0f, 0.45f), p + new Vector3(0.45f, 1f, 0.45f));
            KitParts.Beam(r, Oak, p + Vector3.up * 1f, new Vector3(cx, post, cz), 0.3f, false);
        }
        KitParts.Beam(r, Oak, new Vector3(cx - 1.7f, 1.1f, cz - 1.7f), new Vector3(cx + 1.7f, 1.1f, cz + 1.7f), 0.35f, false);
        KitParts.Beam(r, Oak, new Vector3(cx - 1.7f, 1.1f, cz + 1.7f), new Vector3(cx + 1.7f, 1.1f, cz - 1.7f), 0.35f, false);
        KitParts.Post(r, Oak, new Vector3(cx, 1f, cz), y0 - 1f, 0.6f);
        float front = cz - bd * 0.5f, back = cz + bd * 0.5f;
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, front), true, bw, bh, 0.15f, 0f, new KitOpening(bw * 0.5f - 0.4f, 0.8f, 1.8f));
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, back - 0.15f), true, bw, bh, 0.15f, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(cx - bw * 0.5f, y0, front + 0.15f), false, bd - 0.3f, bh, 0.15f, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(cx + bw * 0.5f - 0.15f, y0, front + 0.15f), false, bd - 0.3f, bh, 0.15f, 0f);
        KitParts.ShingleRoof(r, Oak, Oak, new Vector3(cx - bw * 0.5f - 0.15f, y0 + bh, front - 0.15f), bw + 0.3f, bd + 0.3f, rise, true, 1f, 3);
        KitParts.Stair(r, Oak, null, new Vector3(cx - 0.45f, 0f, 0.1f), 0.9f, front - 0.1f, 0f, y0, true);
        r.Door(cx, 0.8f, 1.8f, front, y0);
        var hub = new Vector3(cx, y0 + bh * 0.72f, back + 0.5f);
        KitParts.Beam(r, Oak, new Vector3(cx, hub.y, back - 0.3f), hub + Vector3.forward * 0.2f, 0.4f);
        float reach = Mathf.Min(5.6f, Mathf.Min(cx, hub.y - 1.2f) - 0.3f), turn = 10f + 25f * r.variant.age;
        r.Begin(KitPart.Beam, CityLooks.SailLook);
        for (int i = 0; i < 4; i++)
        {
            float a = 90f * i + turn;
            var spin = Quaternion.Euler(0f, 0f, a);
            var dir = spin * Vector3.right;
            r.Add(SolidShape.Box, Ash, hub + dir * (reach * 0.5f), new Vector3(reach, 0.22f, 0.22f), spin);
            bool spread = r.variant.extra == 0 || i % 2 == 0;
            var cloth = spread ? CityLooks.SailLook : Ash;
            float wide = spread ? 1.6f : 0.5f;
            r.Add(SolidShape.Box, cloth, hub + dir * (reach * 0.6f) + Vector3.forward * 0.12f, new Vector3(reach * 0.75f, wide, spread ? 0.05f : 0.12f), spin);
            for (int k = 0; k < 3; k++)
                r.Add(SolidShape.Box, Ash, hub + dir * (reach * (0.3f + 0.3f * k)) + Vector3.forward * 0.16f, new Vector3(0.08f, 1.7f, 0.08f), spin);
        }
        r.Block(SolidShape.Box, Oak, new Vector3(cx - bw * 0.5f, y0, front), new Vector3(cx + bw * 0.5f, y0 + bh, back));
        r.Block(SolidShape.Prism, Oak, new Vector3(cx - bw * 0.5f, y0 + bh, front), new Vector3(cx + bw * 0.5f, y0 + bh + rise, back));
        r.Block(SolidShape.Box, CityLooks.SailLook, new Vector3(cx - reach, hub.y - reach, back + 0.3f), new Vector3(cx + reach, hub.y + reach, back + 0.9f));
    }

    public static void ShipyardSlip(KitRecipe r)
    {
        var needs = ShipBerth.Needs;
        float cx = r.frontage * 0.5f, blocks = 0.9f, stern = r.depth - 2.2f, bow = stern - needs.z - 0.4f;
        var lo = new Vector3(cx - needs.x * 0.5f - 0.2f, blocks, bow);
        var hi = new Vector3(cx + needs.x * 0.5f + 0.2f, blocks + needs.y + 0.2f, stern);
        r.ShipOn(lo, hi);
        KitParts.Floor(r, Chalk, new Vector3(cx - 3f, 0f, 0.3f), new Vector3(cx + 3f, 0.05f, r.depth));
        foreach (float x in new[] { cx - 1.1f, cx + 1.1f })
            KitParts.Plank(r, Oak, new Vector3(x - 0.2f, 0.05f, 0.8f), new Vector3(x + 0.2f, 0.22f, r.depth - 0.05f));
        for (float z = bow + 0.8f; z < stern - 0.4f; z += 2.4f)
        {
            KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(cx - 1.4f, 0.22f, z - 0.25f), new Vector3(cx + 1.4f, 0.5f, z + 0.25f));
            KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(cx - 0.4f, 0.5f, z - 0.3f), new Vector3(cx + 0.4f, blocks, z + 0.3f));
        }
        FrameOverTheShip(r, cx, stern, bow, lo, hi);
    }

    static void FrameOverTheShip(KitRecipe r, float cx, float stern, float bow, Vector3 lo, Vector3 hi)
    {
        for (float z = bow + 2f; z < stern - 1.5f; z += 4f)
            foreach (int side in new[] { -1, 1 })
            {
                float edge = side < 0 ? lo.x - 0.15f : hi.x + 0.15f;
                KitParts.Beam(r, Oak, new Vector3(edge + side * 1.5f, 0f, z), new Vector3(edge, 2.6f, z), 0.16f, false);
                KitParts.Beam(r, Oak, new Vector3(edge + side * 2.4f, 0f, z + 1f), new Vector3(edge, 4.6f, z + 1f), 0.16f, false);
            }
        float x0 = 0.6f, x1 = r.frontage - 0.6f, z0 = 0.6f, top = hi.y + 0.5f;
        int bays = Mathf.Max(4, Mathf.RoundToInt((stern - z0) / 4.5f));
        for (int i = 0; i <= bays; i++)
        {
            float z = z0 + (stern - z0) * i / bays;
            foreach (float x in new[] { x0, x1 })
            {
                KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x - 0.3f, 0f, z - 0.3f), new Vector3(x + 0.3f, 0.3f, z + 0.3f));
                KitParts.Post(r, Oak, new Vector3(x, 0.3f, z), top - 0.3f, 0.35f);
            }
            KitParts.Beam(r, Oak, new Vector3(x0, top, z), new Vector3(x1, top, z), 0.3f, false);
        }
        foreach (float x in new[] { x0, x1 }) KitParts.Beam(r, Oak, new Vector3(x, top, z0), new Vector3(x, top, stern), 0.25f, false);
        float rise = (x1 - x0) * 0.42f;
        StrawRoof(r, null, new Vector3(x0 - 0.4f, top + 0.15f, z0 - 0.3f), x1 - x0 + 0.8f, stern - z0 + 0.6f, rise, true, 0.4f, 0.3f);
        float sz0 = 1.4f, sz1 = Mathf.Max(sz0 + 2f, bow - 0.8f);
        float a = x0 + 0.5f, b = lo.x - 0.5f;
        foreach (float z in new[] { sz0 + 0.3f, sz1 - 0.7f })
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(a, 0f, z), new Vector3(b, 0.1f, z + 0.4f));
        for (int k = 0; k < 3; k++)
            for (int n = 0; n < 3; n++)
            {
                float y = 0.1f + k * 0.45f;
                KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(a + n * (b - a) / 3f + 0.05f, y, sz0), new Vector3(a + (n + 1) * (b - a) / 3f - 0.05f, y + 0.4f, sz1));
            }
        a = hi.x + 0.5f;
        b = x1 - 0.5f;
        for (int k = 0; k < 6; k++)
        {
            float y = k * 0.18f;
            foreach (float z in new[] { sz0 + 0.3f, sz1 - 0.4f })
                KitBuildings.Slab(r, KitPart.Plank, Ash, new Vector3(a, y, z), new Vector3(b, y + 0.06f, z + 0.1f));
            KitBuildings.Slab(r, KitPart.Plank, Oak, new Vector3(a, y + 0.06f, sz0), new Vector3(b, y + 0.16f, sz1));
        }
        r.Door(cx, 3f, 4f, 0.3f);
        float zl = r.depth - 1.1f, legs = Mathf.Min(5.5f, cx - 0.8f), peak = 15f;
        foreach (int side in new[] { -1, 1 })
        {
            var foot = new Vector3(cx + side * legs, 0f, zl);
            KitBuildings.Slab(r, KitPart.Footing, Sarsen, foot - new Vector3(0.45f, 0f, 0.45f), foot + new Vector3(0.45f, 0.35f, 0.45f));
            KitParts.Beam(r, Ash, foot + Vector3.up * 0.35f, new Vector3(cx, peak, zl), 0.35f);
        }
        KitParts.Lashing(r, new Vector3(cx, peak - 0.4f, zl), 0.4f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, peak - 0.5f, zl + 0.1f), new Vector3(cx, 0.4f, r.depth - 0.1f), 0.05f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, peak - 0.6f, zl), new Vector3(cx, top + 1f, zl), 0.05f);
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x1, top, stern));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(x0 - 0.4f, top, z0 - 0.3f), new Vector3(x1 + 0.4f, top + rise, stern + 0.3f));
        r.Block(SolidShape.Prism, Ash, new Vector3(cx - legs, 0f, zl - 0.2f), new Vector3(cx + legs, peak, zl + 0.2f));
    }

    public static void Tannery(KitRecipe r)
    {
        float w = r.frontage - 0.4f, d = r.depth - 0.4f, wall = 1.4f, cx = r.frontage * 0.5f;
        KitBuildings.Shell(r, Flint, Chalk, null, 0.2f, 0.2f, w, d, wall, 0.4f, 0f, new[] { new KitOpening(w * 0.5f - 1.1f, 2.2f, wall) });
        r.Door(cx, 2.2f, 2.2f, 0.2f);
        float sd = Mathf.Min(5f, d * 0.36f), zs = r.depth - 0.2f - sd, eave = 2.6f, back = r.depth - 0.75f;
        int posts = Mathf.Max(3, Mathf.RoundToInt(w / 3f));
        for (int i = 0; i <= posts; i++)
        {
            float x = 0.65f + (r.frontage - 1.3f) * i / posts;
            KitParts.Post(r, Oak, new Vector3(x, 0f, zs), eave, 0.25f);
            KitParts.Post(r, Oak, new Vector3(x, 0f, back), eave, 0.25f);
        }
        foreach (float z in new[] { zs, back }) KitParts.Beam(r, Oak, new Vector3(0.6f, eave, z), new Vector3(r.frontage - 0.6f, eave, z), 0.22f, false);
        float rise = sd * 0.42f;
        StrawRoof(r, null, new Vector3(0.3f, eave + 0.1f, zs - 0.4f), r.frontage - 0.6f, r.depth - 0.25f - (zs - 0.4f), rise, false, 0.4f, 0f);
        foreach (float z in new[] { zs + sd * 0.35f, zs + sd * 0.7f })
        {
            KitParts.Beam(r, Ash, new Vector3(0.7f, 2.3f, z), new Vector3(r.frontage - 0.7f, 2.3f, z), 0.08f);
            for (float x = 1f; x < r.frontage - 1.9f; x += 1.5f)
                KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(x, 1f, z - 0.03f), new Vector3(x + 1f, 2.25f, z + 0.03f));
        }
        float pz1 = zs - 0.6f, pw = (cx - 2.2f) * 0.5f, pd = 1.3f;
        for (float z = 1.4f; z + pd <= pz1; z += pd + 0.3f)
            foreach (float bank in new[] { 0.8f, cx + 1.2f })
                for (int n = 0; n < 2; n++)
                    Pit(r, bank + n * (pw + 0.2f), z, pw, pd);
        r.Block(SolidShape.Box, Flint, new Vector3(0.2f, 0f, 0.2f), new Vector3(r.frontage - 0.2f, wall, r.depth - 0.2f));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(0.3f, eave, zs - 0.4f), new Vector3(r.frontage - 0.3f, eave + rise, r.depth - 0.25f), 90f);
    }

    static void Pit(KitRecipe r, float x, float z, float w, float d)
    {
        const float rim = 0.15f, high = 0.35f;
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x, 0f, z), new Vector3(x + w, high, z + rim));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x, 0f, z + d - rim), new Vector3(x + w, high, z + d));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x, 0f, z + rim), new Vector3(x + rim, high, z + d - rim));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(x + w - rim, 0f, z + rim), new Vector3(x + w, high, z + d - rim));
        KitParts.Floor(r, Oak, new Vector3(x + rim, 0f, z + rim), new Vector3(x + w - rim, 0.25f, z + d - rim));
    }

    public static void TarShed(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, zs = r.depth * 0.45f, sd = r.depth - Inset - zs, high = 2.6f, cx = r.frontage * 0.5f;
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, zs, w, sd, high, 0.5f, 0.4f, new[] { new KitOpening(0.7f, w - 1.4f, 2.3f) });
        float rise = sd * 0.4f;
        KitParts.ShingleRoof(r, Oak, Oak, new Vector3(Inset - 0.15f, high, zs - 0.15f), w + 0.3f, sd + 0.3f, rise, false);
        float back = zs + sd - 0.5f;
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(Inset + 0.5f, 0f, back - 0.6f), new Vector3(Inset + 1.7f, high + rise + 1.6f, back));
        KitParts.Post(r, Sarsen, new Vector3(Inset + 1.1f, 0f, back - 1.3f), 0.6f, 1.2f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(Inset + 1.1f, 0.6f, back - 1.3f), 0.9f, 0.6f);
        float kr = Mathf.Min(1.4f, zs * 0.3f), kx = Inset + 0.3f + kr, kz = zs * 0.5f;
        KitParts.Post(r, Flint, new Vector3(kx, 0f, kz), 1.4f, kr * 2f);
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Dome, Chalk, new Vector3(kx, 1.9f, kz), new Vector3(kr * 2f, 1f, kr * 2f), Quaternion.identity);
        KitParts.Plank(r, Oak, new Vector3(kx + kr - 0.1f, 0f, kz - 0.15f), new Vector3(kx + kr + 0.8f, 0.25f, kz + 0.15f));
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(kx + kr + 1.05f, 0f, kz), 0.5f, 0.5f);
        float bx = Inset + w - 0.6f;
        for (int i = 0; i < 3; i++) KitParts.Tub(r, CityLooks.Tarred, new Vector3(bx, 0f, 1f + i * 0.9f), 0.8f, 0.9f);
        for (int i = 0; i < 2; i++) KitParts.Tub(r, CityLooks.Tarred, new Vector3(bx, 0.9f, 1.45f + i * 0.9f), 0.8f, 0.9f);
        for (int k = 0; k < 2; k++)
            for (int n = 0; n < 3 - k; n++)
            {
                float z = zs - 0.95f + n * 0.32f + k * 0.16f, y = 0.16f + k * 0.28f;
                KitParts.Beam(r, Oak, new Vector3(Inset + 0.3f, y, z), new Vector3(Inset + 3f, y, z), 0.3f);
            }
        r.Door(cx, 1.2f, 2.2f, 0.3f);
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, zs), new Vector3(Inset + w, high, zs + sd));
        r.Block(SolidShape.Prism, Oak, new Vector3(Inset - 0.15f, high, zs - 0.15f), new Vector3(Inset + w + 0.15f, high + rise, zs + sd + 0.15f), 90f);
        r.Block(SolidShape.Round, Flint, new Vector3(kx - kr, 0f, kz - kr), new Vector3(kx + kr, 2.4f, kz + kr));
    }

    public static void Warehouse(KitRecipe r)
    {
        float x0 = 0.4f, x1 = r.frontage - 0.4f, z0 = 1.3f, z1 = r.depth - 0.4f, lift = 0.9f, high = 4.6f, cx = r.frontage * 0.5f, t = 0.15f;
        int nx = Mathf.Max(3, Mathf.RoundToInt((x1 - x0) / 2.6f)), nz = Mathf.Max(3, Mathf.RoundToInt((z1 - z0) / 2.6f));
        for (int i = 0; i <= nx; i++)
            for (int j = 0; j <= nz; j++)
            {
                var p = new Vector3(x0 + 0.35f + (x1 - x0 - 0.7f) * i / nx, 0f, z0 + 0.35f + (z1 - z0 - 0.7f) * j / nz);
                KitParts.Post(r, Sarsen, p, lift - 0.15f, 0.3f);
                KitParts.Post(r, Sarsen, p + Vector3.up * (lift - 0.15f), 0.15f, 0.7f);
            }
        KitParts.Floor(r, Oak, new Vector3(x0, lift, z0), new Vector3(x1, lift + 0.12f, z1));
        float y = lift + 0.12f, w = x1 - x0;
        var front = new[] { new KitOpening(w * 0.5f - 1f, 2f, 2.4f), new KitOpening(w * 0.5f - 0.7f, 1.4f, 1.3f, 2.9f) };
        KitParts.Wall(r, Oak, null, null, new Vector3(x0, y, z0), true, w, high, t, 0f, front);
        KitParts.Wall(r, Oak, null, null, new Vector3(x0, y, z1 - t), true, w, high, t, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(x0, y, z0 + t), false, z1 - z0 - 2f * t, high, t, 0f);
        KitParts.Wall(r, Oak, null, null, new Vector3(x1 - t, y, z0 + t), false, z1 - z0 - 2f * t, high, t, 0f);
        float rise = w * 0.5f;
        StrawRoof(r, Oak, new Vector3(x0 - 0.3f, y + high, z0 - 0.3f), w + 0.6f, z1 - z0 + 0.6f, rise, true, 0.3f, 0.3f);
        KitParts.Stair(r, Sarsen, null, new Vector3(cx - 1f, 0f, 0.1f), 2f, z0 - 0.1f, 0f, y, true);
        r.Door(cx, 2f, 2.4f, z0, y);
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x1, y + high, z1));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(x0 - 0.3f, y + high, z0 - 0.3f), new Vector3(x1 + 0.3f, y + high + rise, z1 + 0.3f));
    }

    public static void BurialGround(KitRecipe r)
    {
        float cx = r.frontage * 0.5f, x0 = 0.4f, z0 = 0.4f, w = r.frontage - 0.8f, d = r.depth - 0.8f, wall = 1.1f, gate = 4.6f;
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, x0, z0, w, d, wall, 0.5f, 0.3f, new[] { new KitOpening(w * 0.5f - gate * 0.5f, gate, wall) });
        r.Place(KitBuildings.Make(Id, "market house", 3.4f, 5f, r.seed), cx, 1.9f, 90f);
        r.Door(cx, 2.4f, 2.4f, z0);
        float rows = r.depth - 9.5f;
        for (float z = 5f; z + 2.2f < rows; z += 3f)
            for (float x = 2f; x < cx - 2f; x += 1.8f)
            {
                Grave(r, x + 0.45f, z);
                Grave(r, r.frontage - x - 0.45f, z);
            }
        float zc = r.depth - 8f;
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(cx - 1f, 0f, zc - 1f), new Vector3(cx + 1f, 0.3f, zc + 1f));
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(cx - 0.6f, 0.3f, zc - 0.6f), new Vector3(cx + 0.6f, 0.6f, zc + 0.6f));
        KitBuildings.Slab(r, KitPart.Post, Chalk, new Vector3(cx - 0.18f, 0.6f, zc - 0.18f), new Vector3(cx + 0.18f, 3.8f, zc + 0.18f));
        KitBuildings.Slab(r, KitPart.Beam, Chalk, new Vector3(cx - 0.65f, 2.9f, zc - 0.14f), new Vector3(cx + 0.65f, 3.2f, zc + 0.14f));
        float br = Mathf.Min(3f, w * 0.15f);
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Dome, Chalk, new Vector3(cx, 0.9f, r.depth - 4.2f), new Vector3(br * 2f, 1.8f, 5.6f), Quaternion.identity);
        r.Block(SolidShape.Box, Flint, new Vector3(x0, 0f, z0), new Vector3(x0 + w, wall, z0 + d));
        r.Block(SolidShape.Dome, Chalk, new Vector3(cx - br, 0f, r.depth - 7f), new Vector3(cx + br, 1.8f, r.depth - 1.4f));
        r.Block(SolidShape.Pyramid, RoofStraw, new Vector3(cx - 2.4f, 3.2f, 0.3f), new Vector3(cx + 2.4f, 4.2f, 3.5f));
    }

    static void Grave(KitRecipe r, float x, float z)
    {
        KitBuildings.Slab(r, KitPart.Panel, Chalk, new Vector3(x - 0.3f, 0f, z), new Vector3(x + 0.3f, 0.75f, z + 0.12f));
        r.Begin(KitPart.Footing, Flint);
        r.Add(SolidShape.Prism, Flint, new Vector3(x, 0.15f, z + 1.2f), new Vector3(0.8f, 0.3f, 1.9f), Quaternion.identity);
    }

    public static void FishLanding(KitRecipe r)
    {
        float x0 = 0.4f, dw = r.frontage * 0.6f, x1 = x0 + dw, z0 = 1.2f, z1 = r.depth - 0.1f, deck = 0.9f, mid = x0 + dw * 0.5f;
        for (float z = z0 + 0.2f; z < z1; z += 2f)
            foreach (float x in new[] { x0 + 0.15f, x1 - 0.15f })
                KitParts.Post(r, Oak, new Vector3(x, 0f, z), deck - 0.24f, 0.22f);
        foreach (float x in new[] { x0 + 0.15f, x1 - 0.15f })
            KitParts.Beam(r, Oak, new Vector3(x, deck - 0.18f, z0), new Vector3(x, deck - 0.18f, z1), 0.12f, false);
        KitParts.Decking(r, Oak, new Vector3(x0, deck - 0.12f, z0), dw, z1 - z0, 0.12f, 0.5f, true);
        KitParts.Stair(r, Oak, null, new Vector3(mid - 0.6f, 0f, 0.1f), 1.2f, z0 - 0.1f, 0f, deck, true);
        r.Door(mid, 1.2f, 2.2f, z0, deck);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), x0 + 0.6f, z0 + (z1 - z0) * 0.55f, 90f, deck);
        for (int i = 0; i < 3; i++) KitParts.Tub(r, Straw, new Vector3(x1 - 0.45f, deck, z0 + 2f + i * 0.8f), 0.6f, 0.45f);
        float bx = x1 + 0.4f, bw = r.frontage - 0.3f - bx, rx = bx + bw * 0.5f, ra = r.depth * 0.3f, rb = r.depth * 0.8f;
        foreach (float z in new[] { ra, rb }) KitParts.Post(r, Ash, new Vector3(rx, 0f, z), 2.2f, 0.12f);
        KitParts.Beam(r, Ash, new Vector3(rx, 2.1f, ra), new Vector3(rx, 2.1f, rb), 0.08f);
        KitParts.Screen(r, null, CityLooks.Rope, new Vector3(rx - 0.03f, 0.6f, ra + 0.1f), false, rb - ra - 0.2f, 1.45f, 4, 2, 0.06f);
        var cap = new Vector3(rx, 0f, 1.2f);
        float bar = Mathf.Min(0.7f, bw * 0.5f);
        KitParts.Post(r, Oak, cap, 0.9f, 0.55f);
        KitParts.Beam(r, Ash, cap + new Vector3(-bar, 0.75f, 0f), cap + new Vector3(bar, 0.75f, 0f), 0.08f);
        KitParts.Beam(r, Ash, cap + new Vector3(0f, 0.75f, -bar), cap + new Vector3(0f, 0.75f, bar), 0.08f);
        r.Block(SolidShape.Box, Oak, new Vector3(x0, 0f, z0), new Vector3(x1, deck, z1));
        r.Block(SolidShape.Box, Ash, new Vector3(bx, 0f, ra), new Vector3(bx + bw, 2.2f, rb));
    }

    public static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Flint, corner = Chalk, plinth = Sarsen, roof = RoofStraw, frame = Oak, bench = Oak, stock = Ash, trade = Wool, kind = WorkshopRoof.Thatch, plinthHigh = 0.4f, rise = 2.2f, tradeShape = SolidShape.Box, tradeSize = new Vector3(1.1f, 0.8f, 0.8f) });
}
