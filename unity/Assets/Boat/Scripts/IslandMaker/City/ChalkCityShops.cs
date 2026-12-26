using UnityEngine;
using static ChalkCityParts;
using static ChalkKit;

// The chalk city's shops: the bakery, the chandlery, the smithy and the fishmonger.
public static class ChalkCityShops
{
    public static void Bakery(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = (r.depth - Inset * 2f) * 0.5f, high = 3.8f, low = 2.4f;
        float wx = Inset + w * 0.35f, ww = Inset + w - wx, wz = Inset + d, wd = (r.depth - Inset - wz) * 0.52f, ox = wx + ww * 0.5f;
        var front = KitBuildings.Front(r, w, w * 0.4f, 2, 0.9f);
        var back = new[] { new KitOpening(wx - Inset + ww * 0.5f - 0.6f, 1.2f, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, Inset, w, d, high, Thick, Plinth, front, back);
        r.Door(Inset + w * 0.4f, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(wx, 0f, wz), false, wd - Thick, low, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(wx + ww - Thick, 0f, wz), false, wd - Thick, low, Thick, Plinth);
        KitParts.Wall(r, Flint, Chalk, Sarsen, new Vector3(wx, 0f, wz + wd - Thick), true, ww, low, Thick, Plinth, new KitOpening(ww * 0.5f - 0.45f, 0.9f, 0.8f, 0.9f));
        float rise = d * 0.6f, wrise = ww * 0.5f;
        KitParts.ShingleRoof(r, RoofStraw, Flint, new Vector3(Inset - 0.2f, high, Inset - 0.2f), w + 0.4f, d + 0.4f, rise, false);
        KitParts.ShingleRoof(r, RoofStraw, Flint, new Vector3(wx - 0.2f, low, wz), ww + 0.4f, wd + 0.2f, wrise, true);
        float zb = wz + wd, ob = Mathf.Min(2.8f, r.depth - zb - 0.3f);
        KitBuildings.Slab(r, KitPart.Footing, Flint, new Vector3(ox - 1.4f, 0f, zb), new Vector3(ox + 1.4f, 0.8f, zb + ob));
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Dome, Chalk, new Vector3(ox, 1.45f, zb + ob * 0.5f), new Vector3(2.6f, 1.3f, ob - 0.2f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(ox - 0.35f, 0.8f, zb), new Vector3(ox + 0.35f, high + rise + 1.2f, zb + 0.6f));
        for (int k = 0; k < 2; k++)
            for (int n = 0; n < 3 - k; n++)
            {
                float x = Inset + 0.35f + n * 0.45f + k * 0.22f, y = 0.22f + k * 0.4f;
                KitParts.Beam(r, Ash, new Vector3(x, y, wz + 0.3f), new Vector3(x, y, zb + ob - 0.2f), 0.42f);
            }
        KitBuildings.Sign(r, Oak, Chalk, Straw, new Vector3(Inset + 0.3f, 3.2f, 0.2f), 1f, SolidShape.Round, new Vector3(0.5f, 0.25f, 0.3f));
        r.sign = "a loaf";
        KitBuildings.Inner(r, Chalk, null, Inset, Inset, w, d, Thick, high);
        KitBuildings.Inner(r, Chalk, null, wx, wz - Thick, ww, wd + Thick, Thick, low);
        var chest = KitBuildings.Furniture(Id, "oak chest");
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + w - 1.6f, Inset + 1.8f, 0f);
        r.Place(chest, Inset + Thick + 0.7f, wz - Thick - 0.35f, 180f);
        r.Place(chest, ox - 1.2f, zb - Thick - 0.35f, 180f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + Thick + 0.4f, Inset + Thick + 0.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, wz));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, Inset - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, wz + 0.2f), 90f);
        r.Block(SolidShape.Dome, Chalk, new Vector3(ox - 1.4f, 0f, zb), new Vector3(ox + 1.4f, 2.1f, zb + ob));
    }

    public static void Chandlery(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, fz = 1.4f, d = r.depth - Inset - fz, high = 6.2f, cx = Inset + w * 0.5f;
        float ww = KitBuildings.WindowWide, right = w - 0.9f - ww;
        var front = new[]
        {
            new KitOpening(w * 0.5f - 0.8f, 1.6f, 2.4f), new KitOpening(w * 0.5f - 0.6f, 1.2f, 1.5f, 3.4f),
            new KitOpening(0.9f, ww, KitBuildings.WindowHigh, 0.9f), new KitOpening(right, ww, KitBuildings.WindowHigh, 0.9f),
            new KitOpening(0.9f, ww, 1f, 3.6f), new KitOpening(right, ww, 1f, 3.6f),
        };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, fz, w, d, high, Thick, Plinth, front);
        r.Door(cx, 1.6f, 2.4f, fz);
        float rise = w * 0.62f, hy = high + 1.1f;
        KitParts.ShingleRoof(r, RoofStraw, Flint, new Vector3(Inset - 0.2f, high, fz - 0.2f), w + 0.4f, d + 0.4f, rise, true);
        KitParts.Beam(r, Oak, new Vector3(cx, hy, fz + 0.8f), new Vector3(cx, hy, 0.15f), 0.25f, false);
        KitParts.Lashing(r, new Vector3(cx, hy - 0.15f, 0.35f), 0.08f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, hy - 0.2f, 0.35f), new Vector3(cx, 2.6f, 0.35f), 0.04f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + 0.6f, 0f, 0.7f), 0.9f, 0.35f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + 0.6f, 0.35f, 0.7f), 0.75f, 0.35f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(Inset + w - 0.6f, 0f, 0.7f), 0.75f, 0.9f);
        KitParts.Tub(r, CityLooks.Tarred, new Vector3(Inset + w - 1.45f, 0f, 0.7f), 0.75f, 0.9f);
        foreach (float x in new[] { Inset + w - 2.4f, Inset + w - 2.05f })
            KitParts.Beam(r, Ash, new Vector3(x, 0f, fz - 0.6f), new Vector3(x + 0.1f, 3f, fz - 0.08f), 0.09f);
        KitBuildings.Sign(r, Oak, Chalk, CityLooks.SailLook, new Vector3(Inset + 0.3f, 3f, fz - 0.1f), 1f, SolidShape.Box, new Vector3(0.45f, 0.6f, 0.04f));
        r.sign = "a sail";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, fz, w, d, Thick, KitBuildings.Storey);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), cx, fz + 2.4f, 0f);
        var chest = KitBuildings.Furniture(Id, "oak chest");
        for (float z = fz + 4f; z < fz + d - 1.5f; z += 2.2f) r.Place(chest, Inset + Thick + 0.35f, z, 90f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + w - Thick - 0.6f, 0f, fz + d - Thick - 0.6f), 0.9f, 0.4f);
        KitParts.Tub(r, CityLooks.Rope, new Vector3(Inset + w - Thick - 0.6f, 0f, fz + d - Thick - 1.6f), 0.9f, 0.4f);
        r.Place(KitBuildings.Furniture(Id, "chalk cresset"), Inset + w - Thick - 0.4f, fz + 3f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, fz), new Vector3(Inset + w, high, fz + d));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, fz - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, fz + d + 0.2f));
    }

    public static void Smithy(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.6f, cx = Inset + w * 0.5f, half = d * 0.5f, back = Inset + d - Thick;
        KitParts.Wall(r, Flint, Chalk, Sarsen, new Vector3(Inset, 0f, back), true, w, high, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset, 0f, Inset + half), false, half - Thick, high, Thick, Plinth);
        KitParts.Wall(r, Flint, null, Sarsen, new Vector3(Inset + w - Thick, 0f, Inset + half), false, half - Thick, high, Thick, Plinth);
        foreach (float x in new[] { Inset + 0.2f, Inset + w - 0.2f })
        {
            foreach (float z in new[] { Inset + 0.2f, Inset + half * 0.55f })
            {
                KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x - 0.2f, 0f, z - 0.2f), new Vector3(x + 0.2f, 0.25f, z + 0.2f));
                KitParts.Post(r, Oak, new Vector3(x, 0.25f, z), high - 0.25f, 0.28f);
            }
            KitParts.Beam(r, Oak, new Vector3(x, high, Inset + 0.2f), new Vector3(x, high, Inset + half), 0.25f, false);
        }
        KitParts.Beam(r, Oak, new Vector3(Inset, high, Inset + 0.2f), new Vector3(Inset + w, high, Inset + 0.2f), 0.25f, false);
        float rise = w * 0.5f;
        KitParts.ShingleRoof(r, RoofStraw, Oak, new Vector3(Inset - 0.25f, high, Inset - 0.3f), w + 0.5f, d + 0.6f, rise, true);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(cx - 1f, 0f, back - 1.2f), new Vector3(cx + 1f, 0.8f, back));
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Pyramid, Chalk, new Vector3(cx, 2.55f, back - 0.6f), new Vector3(2f, 1.1f, 1.2f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(cx - 0.4f, 3.1f, back - 0.8f), new Vector3(cx + 0.4f, high + rise + 1.2f, back - 0.1f));
        KitBuildings.Slab(r, KitPart.Panel, Wool, new Vector3(cx + 1.05f, 0.45f, back - 1f), new Vector3(cx + 1.85f, 0.8f, back - 0.35f));
        KitParts.Post(r, Oak, new Vector3(cx, 0f, back - 2.6f), 0.55f, 0.6f);
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(cx - 0.35f, 0.55f, back - 2.75f), new Vector3(cx + 0.35f, 0.85f, back - 2.45f));
        KitParts.Tub(r, Oak, new Vector3(cx - 1.8f, 0f, back - 1.2f), 0.8f, 0.6f);
        KitParts.RoundFloor(r, Sarsen, new Vector3(Inset + w - 1.4f, 0f, Inset + half * 0.5f), 0.8f, 0.12f);
        r.Door(cx, 2.4f, 2.4f, Inset);
        KitBuildings.Sign(r, Oak, Chalk, Oak, new Vector3(Inset + 0.5f, 2.4f, 0.2f), 1f, SolidShape.Box, new Vector3(0.14f, 0.45f, 0.08f));
        r.sign = "a hammer";
        KitBuildings.Inner(r, Chalk, null, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "oak chest"), Inset + Thick + 0.35f, back - 1.2f, 90f);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + w - Thick - 0.5f, Inset + half + 1.2f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, Inset + half), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.25f, high, Inset - 0.3f), new Vector3(Inset + w + 0.25f, high + rise, Inset + d + 0.3f));
        r.Block(SolidShape.Box, Chalk, new Vector3(cx - 0.4f, 0f, back - 0.8f), new Vector3(cx + 0.4f, high + rise + 1.2f, back - 0.1f));
    }

    public static void Fishmonger(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, z0 = r.depth * 0.36f, d = r.depth - Inset - z0, high = 2.5f;
        float hatch = Mathf.Min(2.4f, w - 2.8f), door = w - 1.8f;
        var front = new[] { new KitOpening(0.8f, hatch, 1.1f, 0.9f), new KitOpening(door, KitBuildings.DoorWide, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Flint, Chalk, Sarsen, Inset, z0, w, d, high, Thick, 0.4f, front);
        r.Door(Inset + door + KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh, z0);
        float rise = d * 0.45f;
        KitParts.ShingleRoof(r, RoofStraw, Flint, new Vector3(Inset - 0.2f, high, z0 - 0.2f), w + 0.4f, d + 0.4f, rise, false);
        float sx0 = Inset + 0.3f, sx1 = Inset + door - 0.3f;
        foreach (float x in new[] { sx0, sx1 }) KitParts.Post(r, Ash, new Vector3(x, 0f, 0.35f), 2f, 0.12f);
        Slope(r, RoofStraw, sx0 - 0.2f, sx1 + 0.2f, 2.45f, z0, 2f, 0.2f);
        foreach (float x in new[] { sx0 + 0.4f, sx1 - 0.7f }) KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(x, 0f, 0.9f), new Vector3(x + 0.3f, 0.8f, 1.5f));
        KitBuildings.Slab(r, KitPart.Plank, Chalk, new Vector3(sx0 + 0.2f, 0.8f, 0.8f), new Vector3(sx1 - 0.2f, 0.92f, 1.6f));
        r.Begin(KitPart.Panel, Flint);
        for (float x = sx0 + 0.6f; x < sx1 - 0.6f; x += 0.6f) r.Add(SolidShape.Round, Flint, new Vector3(x, 0.96f, 1.2f), new Vector3(0.16f, 0.08f, 0.5f), Quaternion.identity);
        KitParts.Tub(r, Oak, new Vector3(sx1 - 0.2f, 0f, z0 - 0.7f), 0.6f, 0.6f);
        KitBuildings.Sign(r, Oak, Chalk, Flint, new Vector3(Inset + w - 0.2f, 2.4f, z0 - 0.1f), -1f, SolidShape.Round, new Vector3(0.6f, 0.2f, 0.08f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Chalk, Chalk, Inset, z0, w, d, Thick, high);
        KitParts.Tub(r, Oak, new Vector3(Inset + Thick + 0.5f, 0f, z0 + d - Thick - 0.6f), 0.7f, 0.7f);
        r.Place(KitBuildings.Furniture(Id, "oak chest"), Inset + w * 0.5f, z0 + d - Thick - 0.35f, 180f);
        r.Place(KitBuildings.Furniture(Id, "trestle table"), Inset + 1.8f, z0 + Thick + 1.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Flint, new Vector3(Inset, 0f, z0), new Vector3(Inset + w, high, z0 + d));
        r.Block(SolidShape.Prism, RoofStraw, new Vector3(Inset - 0.2f, high, z0 - 0.2f), new Vector3(Inset + w + 0.2f, high + rise, z0 + d + 0.2f), 90f);
        r.Block(SolidShape.Box, RoofStraw, new Vector3(sx0 - 0.2f, 0f, 0.2f), new Vector3(sx1 + 0.2f, 2.45f, z0));
    }
}
