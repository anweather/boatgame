using UnityEngine;
using static GiantCityParts;
using static GiantKit;

// The homes and common places of the city on the giant's back: the house and its watch mast, the brow and flank huts, the well house, the market, the inn and the burial stair.
public static class GiantCityHouses
{
    public static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f - 0.2f, d = Mathf.Min(r.depth - Inset * 2f, v.tall == 1 ? 6.4f : 5.2f), high = v.tall == 1 ? 2.3f : 2f;
        float x0 = Inset + 0.1f, z0 = Inset;
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z0, z0 + d })
                Pole(r, new Vector3(x, 0f, z), high);
        float door = v.DoorAt(0.2f, w - 0.2f, 0.9f);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.2f, z0), new Vector3(x0 + door - 0.45f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + door + 0.45f, 0.2f, z0), new Vector3(x0 + w - 0.06f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + door - 0.45f, 1.85f, z0), new Vector3(x0 + door + 0.45f, high, z0 + 0.08f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(x0 + door - 0.45f, 0.2f, z0 + 0.02f), new Vector3(x0 + door + 0.45f, 1.85f, z0 + 0.06f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.2f, z0 + d - 0.08f), new Vector3(x0 + w - 0.06f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z0 + 0.08f), new Vector3(x0 + 0.08f, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z0 + 0.08f), new Vector3(x0 + w, high, z0 + d - 0.08f));
        r.Door(x0 + door, 0.9f, 1.65f, z0, 0.2f);
        float rise = 1.2f + 0.15f * v.age;
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.1f, high, z0 - 0.1f), w + 0.2f, d + 0.2f, rise, false, 1f, 3);
        KitParts.Beam(r, Rope, new Vector3(0.05f, high + rise + 0.1f, z0 + d * 0.5f), new Vector3(r.frontage - 0.05f, high + rise + 0.1f, z0 + d * 0.5f), 0.06f);
        foreach (float x in new[] { x0 + 0.3f, x0 + w - 0.3f })
            KitParts.Lashing(r, new Vector3(x, high + rise * 0.6f, z0 + d * 0.5f), 0.3f, false);
        if (v.extra == 1 && r.depth - z0 - d > 1.6f)
        {
            float z1 = z0 + d + 0.2f;
            Pole(r, new Vector3(x0 + 0.4f, 0f, z1 + 1.2f), 1.6f);
            Pole(r, new Vector3(x0 + w - 0.4f, 0f, z1 + 1.2f), 1.6f);
            KitParts.Panel(r, Weed, new Vector3(x0 + 0.3f, 1.5f, z1), new Vector3(x0 + w - 0.3f, 1.6f, z1 + 1.3f));
        }
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Scale, new Vector3(x0 - 0.1f, high - 0.2f, z0 - 0.1f), new Vector3(x0 + w + 0.1f, high + rise, z0 + d + 0.1f));
    }

    const float MastHigh = 13.6f, MastSpread = 2.4f, HoodWide = 3.2f, HoodRise = 1.6f, NestHigh = 1.1f;

    static void WatchMast(KitRecipe r, float x0, float w, float eaves, float mid)
    {
        float c = x0 + w * 0.5f, nest = MastHigh - 1.8f;
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
            foreach (float z in new[] { -MastSpread, MastSpread })
                KitParts.Beam(r, Thicket, new Vector3(x, eaves - 0.2f, mid + z), new Vector3(c + (x < c ? -0.7f : 0.7f), MastHigh, mid + (z < 0f ? -0.7f : 0.7f)), 0.16f);
        KitParts.Lashing(r, new Vector3(c, nest - 0.2f, mid), 0.9f);
        KitBuildings.Slab(r, KitPart.Decking, Thicket, new Vector3(c - 1.1f, nest, mid - 1.1f), new Vector3(c + 1.1f, nest + 0.12f, mid + 1.1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.1f, nest + 0.12f, mid - 1.1f), new Vector3(c + 1.1f, nest + NestHigh, mid - 1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.1f, nest + 0.12f, mid + 1f), new Vector3(c + 1.1f, nest + NestHigh, mid + 1.1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.1f, nest + 0.12f, mid - 1f), new Vector3(c - 1f, nest + NestHigh, mid + 1f));
        KitParts.Panel(r, Weed, new Vector3(c + 1f, nest + 0.12f, mid - 1f), new Vector3(c + 1.1f, nest + NestHigh, mid + 1f));
        r.Begin(KitPart.Pitch, Scale);
        r.Add(SolidShape.Cone, Scale, new Vector3(c, MastHigh + HoodRise * 0.5f, mid), new Vector3(HoodWide, HoodRise, HoodWide), Quaternion.identity);
        r.Block(SolidShape.Box, Thicket, new Vector3(c - 1.1f, eaves + 2f, mid - 1.1f), new Vector3(c + 1.1f, MastHigh, mid + 1.1f));
        r.Block(SolidShape.Cone, Scale, new Vector3(c - HoodWide * 0.5f, MastHigh, mid - HoodWide * 0.5f), new Vector3(c + HoodWide * 0.5f, MastHigh + HoodRise, mid + HoodWide * 0.5f));
    }

    public static void BrowHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, x0 = Inset, z0 = 1.9f, d = r.depth - z0 - Inset, high = 2.8f, c = x0 + w * 0.5f;
        int bays = Mathf.Max(4, Mathf.RoundToInt(d / 3.5f));
        for (int i = 0; i <= bays; i++)
        {
            float z = z0 + d * i / bays;
            Pole(r, new Vector3(x0, 0f, z), high);
            Pole(r, new Vector3(x0 + w, 0f, z), high);
        }
        Pole(r, new Vector3(c - 1.1f, 0f, z0), high);
        Pole(r, new Vector3(c + 1.1f, 0f, z0), high);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.1f, 0.25f, z0), new Vector3(c - 1.2f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(c + 1.2f, 0.25f, z0), new Vector3(x0 + w - 0.1f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(c - 1.2f, 2.4f, z0), new Vector3(c + 1.2f, high, z0 + 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.25f, z0 + 0.1f), new Vector3(x0 + 0.1f, high, z0 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.1f, 0.25f, z0 + 0.1f), new Vector3(x0 + w, high, z0 + d - 0.1f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.1f, 0.25f, z0 + d - 0.1f), new Vector3(c - 1.6f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(c + 1.6f, 0.25f, z0 + d - 0.1f), new Vector3(x0 + w - 0.1f, high, z0 + d));
        KitParts.Panel(r, Weed, new Vector3(c - 1.6f, 0.25f, z0 + d - 0.1f), new Vector3(c + 1.6f, 0.7f, z0 + d));
        KitParts.Screen(r, Thicket, Scale, new Vector3(c - 1.6f, 0.7f, z0 + d - 0.12f), true, 3.2f, 2.1f, 4, 3, 0.12f);
        r.Door(c, 2f, 2.2f, z0, 0f);
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.3f, high, z0 - 0.3f), w + 0.6f, d + 0.6f, 3f, true, 1f, 4);
        KitParts.Beam(r, Rope, new Vector3(c, high + 3.15f, z0 - 0.25f), new Vector3(c, high + 3.15f, z0 + d + 0.25f), 0.08f);
        WatchMast(r, x0, w, high, z0 + d * 0.5f);
        r.Place(KitBuildings.Furniture(Id, "turning drum"), c + 2.6f, 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lashing frame"), c - 3f, 0.9f, 0f);
        r.Inside = true;
        var hammock = KitBuildings.Furniture(Id, "hammock");
        for (float z = z0 + 10f; z < z0 + d - 1.2f; z += 1.7f)
        {
            r.Place(hammock, x0 + 1.75f, z, 0f);
            r.Place(hammock, x0 + w - 1.75f, z, 180f);
        }
        r.Place(KitBuildings.Furniture(Id, "fire basket"), c, z0 + 6.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + 1.6f, z0 + 2.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + 2.8f, z0 + 2.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), x0 + w - 1.6f, z0 + 2.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), x0 + w - 2.8f, z0 + 2.5f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lashed chest"), x0 + 1.2f, z0 + 6.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "pearl lamp"), x0 + w - 1f, z0 + 6.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Dome, Scale, new Vector3(x0 - 0.3f, high - 0.3f, z0 - 0.3f), new Vector3(x0 + w + 0.3f, high + 3f, z0 + d + 0.3f));
    }

    public static void Market(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, high = 3.2f;
        foreach (float z in new[] { z0 + 1.6f, z0 + d - 1.6f })
        {
            for (float x = x0; x <= x0 + w + 0.01f; x += w / 3f) Pole(r, new Vector3(x, 0f, z), high);
            KitParts.Beam(r, Rope, new Vector3(x0, high - 0.1f, z), new Vector3(x0 + w, high - 0.1f, z), 0.06f);
        }
        r.Door(x0 + w * 0.5f, 4f, 3f, z0, 0f);
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "hung stall");
        for (float x = x0 + 2.4f; x < x0 + w - 2f; x += 3.4f)
        {
            r.Place(stall, x, z0 + 0.9f, 180f);
            r.Place(stall, x, z0 + d - 0.9f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "water skin"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "girth post"), x0 + 0.6f, z0 + d * 0.5f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 2.2f, z0 + d));
    }

    public static void WellHouse(KitRecipe r)
    {
        float c = r.frontage * 0.5f, cz = r.depth * 0.5f, reach = Mathf.Min(c, cz) - 0.6f;
        for (int i = 0; i < 8; i++)
        {
            float a = Mathf.PI * 2f * i / 8f + Mathf.PI / 8f;
            if (i == 5 || i == 6) continue;
            Pole(r, new Vector3(c + Mathf.Cos(a) * reach, 0f, cz + Mathf.Sin(a) * reach), 2.4f);
        }
        Pole(r, new Vector3(c - 1f, 0f, cz - reach), 2.4f);
        Pole(r, new Vector3(c + 1f, 0f, cz - reach), 2.4f);
        KitParts.Pitch(r, Weed, new Vector3(c, 2.4f, cz), reach * 2f + 0.6f, reach * 2f + 0.6f, 1.4f, true);
        foreach (float x in new[] { c - 0.95f, c + 0.95f })
            foreach (float z in new[] { cz - 0.95f, cz + 0.95f })
                r.Box(Thicket, new Vector3(x - 0.05f, 2.6f, z - 0.05f), new Vector3(x + 0.05f, 3.62f, z + 0.05f));
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(c - 1.2f, 3.6f, cz - 1.2f), 2.4f, 2.4f, 0.6f, true, 1f, 2);
        r.Door(c, 1.8f, 2.2f, cz - reach, 0f);
        r.Inside = true;
        KitParts.Footing(r, Barnacle, new Vector3(c, 0f, cz), 0.9f, 0.3f, 3, 10);
        r.Place(KitBuildings.Furniture(Id, "water skin"), c + reach - 0.9f, cz + 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), c - reach + 0.7f, cz + 0.4f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Cone, Weed, new Vector3(c - reach, 0f, cz - reach), new Vector3(c + reach, 3.8f, cz + reach));
    }

    public static void FlankHut(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - 0.7f, x0 = 0.35f, z0 = 0.4f, d = Mathf.Min(r.depth - 0.8f, v.tall == 1 ? 3.9f : 3.3f), high = 2.1f, low = 0.6f;
        Pole(r, new Vector3(x0, 0f, z0), high);
        Pole(r, new Vector3(x0 + w, 0f, z0), high);
        Pole(r, new Vector3(x0, 0f, z0 + d), low);
        Pole(r, new Vector3(x0 + w, 0f, z0 + d), low);
        float door = v.DoorAt(0.2f, w - 0.2f, 0.8f);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.15f, z0), new Vector3(Mathf.Max(x0 + 0.1f, x0 + door - 0.42f), high - 0.1f, z0 + 0.07f));
        KitParts.Panel(r, Weed, new Vector3(Mathf.Min(x0 + w - 0.1f, x0 + door + 0.42f), 0.15f, z0), new Vector3(x0 + w - 0.06f, high - 0.1f, z0 + 0.07f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(x0 + door - 0.4f, 0.15f, z0 + 0.01f), new Vector3(x0 + door + 0.4f, 1.75f, z0 + 0.06f));
        foreach (float x in new[] { x0, x0 + w - 0.07f })
        {
            KitParts.Panel(r, Weed, new Vector3(x, 0.15f, z0 + 0.1f), new Vector3(x + 0.07f, low, z0 + d - 0.05f));
            KitParts.Panel(r, Weed, new Vector3(x, low, z0 + 0.1f), new Vector3(x + 0.07f, (high + low) * 0.5f, z0 + d * 0.5f));
        }
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.06f, 0.15f, z0 + d - 0.07f), new Vector3(x0 + w - 0.06f, low, z0 + d));
        Slope(r, Weed, x0 - 0.15f, x0 + w + 0.15f, z0 - 0.3f, high + 0.08f, z0 + d + 0.35f, low - 0.12f, 0.1f);
        float slope = Mathf.Atan2(high - low, d) * Mathf.Rad2Deg;
        for (int i = 0; i < 2 + v.age; i++)
        {
            float t = 0.2f + 0.6f * Seeded.Unit(r.seed, i, 7), x = x0 + 0.3f + (w - 0.6f) * Seeded.Unit(r.seed, i, 8);
            ScaleOn(r, new Vector3(x, high + 0.18f - (high - low) * t, z0 + d * t), slope, 0.4f);
        }
        r.Door(x0 + door, 0.8f, 1.6f, z0, 0f);
        if (v.extra == 1 && r.depth - z0 - d > 1.2f)
        {
            Pole(r, new Vector3(x0 + 0.3f, 0f, z0 + d + 0.9f), 1.2f);
            KitParts.Beam(r, Rope, new Vector3(x0 + 0.3f, 1.1f, z0 + d + 0.9f), new Vector3(x0 + w, low - 0.1f, z0 + d), 0.03f);
        }
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, low, z0 + d));
        r.Block(SolidShape.Prism, Weed, new Vector3(x0, low, z0), new Vector3(x0 + w, high, z0 + d * 0.6f));
    }

    public static void Inn(KitRecipe r)
    {
        float w = r.frontage - 0.8f, x0 = 0.4f, porch = Mathf.Min(2.4f, r.depth * 0.24f), z0 = 0.4f + porch, d = r.depth - z0 - 0.55f, high = 2.4f, c = x0 + w * 0.5f;
        for (int i = 0; i <= 3; i++)
        {
            float z = z0 + d * i / 3f;
            Pole(r, new Vector3(x0, 0f, z), high);
            Pole(r, new Vector3(x0 + w, 0f, z), high);
        }
        Pole(r, new Vector3(x0 + 0.2f, 0f, 0.5f), 1.9f);
        Pole(r, new Vector3(x0 + w - 0.2f, 0f, 0.5f), 1.9f);
        Slope(r, Weed, x0, x0 + w, 0.3f, 1.95f, z0 + 0.1f, high - 0.05f, 0.08f);
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z0), new Vector3(c - 0.6f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(c + 0.6f, 0.2f, z0), new Vector3(x0 + w - 0.08f, high, z0 + 0.08f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(c - 0.6f, 0.2f, z0 + 0.01f), new Vector3(c + 0.6f, 1.95f, z0 + 0.07f));
        KitParts.Panel(r, Weed, new Vector3(c - 0.6f, 1.95f, z0), new Vector3(c + 0.6f, high, z0 + 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0, 0.2f, z0 + 0.08f), new Vector3(x0 + 0.08f, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + w - 0.08f, 0.2f, z0 + 0.08f), new Vector3(x0 + w, high, z0 + d - 0.08f));
        KitParts.Panel(r, Weed, new Vector3(x0 + 0.08f, 0.2f, z0 + d - 0.08f), new Vector3(x0 + w - 0.08f, high, z0 + d));
        KitParts.ShingleRoof(r, Scale, Weed, new Vector3(x0 - 0.15f, high, z0 - 0.1f), w + 0.3f, d + 0.2f, 2.2f, true, 1f, 3);
        r.Door(c, 1.2f, 1.75f, 0.4f, 0f);
        KitBuildings.Sign(r, Thicket, Weed, Scale, new Vector3(x0 + 0.25f, 1.85f, 0.25f), 1f, SolidShape.Dome, new Vector3(0.3f, 0.25f, 0.3f));
        r.sign = "a cup";
        KitBuildings.Inner(r, Weed, null, x0, z0, w, d, 0.1f, high);
        var hammock = KitBuildings.Furniture(Id, "hammock");
        var post = KitBuildings.Furniture(Id, "girth post");
        for (float z = z0 + 3.2f; z < z0 + d - 0.6f; z += 1.5f)
        {
            r.Place(hammock, x0 + 1.65f, z, 0f);
            r.Place(post, x0 + 3.55f, z, 270f);
        }
        r.Place(KitBuildings.Furniture(Id, "fire basket"), x0 + w - 1.2f, z0 + 1.4f, 90f);
        r.Place(KitBuildings.Furniture(Id, "hanging table"), c - 0.3f, z0 + 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "weed stool"), c - 0.3f, z0 + 2.2f, 180f);
        r.Place(KitBuildings.Furniture(Id, "pearl lamp"), x0 + w - 0.6f, z0 + 3.1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Prism, Scale, new Vector3(x0 - 0.15f, high, z0 - 0.1f), new Vector3(x0 + w + 0.15f, high + 2.2f, z0 + d + 0.1f), 90f);
        r.Block(SolidShape.Box, Weed, new Vector3(x0, 1.8f, 0.3f), new Vector3(x0 + w, high, z0));
    }

    public static void BurialStair(KitRecipe r)
    {
        float c = r.frontage * 0.5f, z0 = 1.6f, zp = r.depth - 4.6f, half = 1.1f;
        var post = KitBuildings.Furniture(Id, "girth post");
        r.Place(post, c - 1.2f, 0.6f, 0f);
        r.Place(post, c + 1.2f, 0.6f, 0f);
        KitParts.Beam(r, Rope, new Vector3(c - 1.2f, 0.85f, 0.6f), new Vector3(c - half, 0.3f, z0), 0.04f);
        KitParts.Beam(r, Rope, new Vector3(c + 1.2f, 0.85f, 0.6f), new Vector3(c + half, 0.3f, z0), 0.04f);
        for (float z = z0; z < zp; z += 3f)
        {
            Pad(r, new Vector3(c - half, 0f, z));
            Pad(r, new Vector3(c + half, 0f, z));
        }
        KitParts.Beam(r, Thicket, new Vector3(c - half, 0.2f, z0), new Vector3(c - half, 0.2f, zp + 0.2f), 0.14f);
        KitParts.Beam(r, Thicket, new Vector3(c + half, 0.2f, z0), new Vector3(c + half, 0.2f, zp + 0.2f), 0.14f);
        for (float z = z0 + 0.4f; z < zp; z += 0.75f)
            KitParts.Beam(r, Thicket, new Vector3(c - half - 0.1f, 0.3f, z), new Vector3(c + half + 0.1f, 0.3f, z), 0.1f);
        for (float z = z0 + 0.4f; z < zp; z += 3f)
        {
            KitParts.Lashing(r, new Vector3(c - half, 0.3f, z), 0.16f, false);
            KitParts.Lashing(r, new Vector3(c + half, 0.3f, z), 0.16f, false);
        }
        float pw = Mathf.Min(3.4f, c - 1f);
        foreach (float x in new[] { c - pw, c - pw * 0.33f, c + pw * 0.33f, c + pw })
            foreach (float z in new[] { zp + 0.3f, r.depth - 0.6f })
                Pole(r, new Vector3(x, 0f, z), 0.55f);
        KitParts.Decking(r, Thicket, new Vector3(c - pw - 0.2f, 0.55f, zp + 0.1f), pw * 2f + 0.4f, r.depth - 0.4f - zp, 0.08f, 0.4f, false);
        foreach (float x in new[] { c - 1.6f, c + 1.6f })
            Pole(r, new Vector3(x, 0.63f, r.depth - 0.5f), 3.6f);
        KitParts.Beam(r, Thicket, new Vector3(c - 1.7f, 4.1f, r.depth - 0.5f), new Vector3(c + 1.7f, 4.1f, r.depth - 0.5f), 0.12f);
        KitParts.Beam(r, Rope, new Vector3(c, 4.05f, r.depth - 0.5f), new Vector3(c, 1.6f, r.depth - 0.5f), 0.03f);
        var lamp = KitBuildings.Furniture(Id, "pearl lamp");
        for (float z = z0 + 3f; z < zp; z += 6f)
        {
            r.Place(lamp, c - half - 0.9f, z, 0f);
            r.Place(lamp, c + half + 0.9f, z, 0f);
        }
        foreach (float side in new[] { -1f, 1f })
            foreach (float off in new[] { 4.5f, 7.5f })
            {
                float x = c + side * Mathf.Min(off, c - 0.6f), za = z0 + 1f, zb = zp - 1f;
                int n = 5;
                for (int i = 0; i <= n; i++) Pole(r, new Vector3(x, 0f, za + (zb - za) * i / n), 1.3f);
                KitParts.Beam(r, Rope, new Vector3(x, 1.2f, za), new Vector3(x, 1.2f, zb), 0.04f);
                for (int i = 0; i < n * 2; i++)
                {
                    float z = za + (zb - za) * (i + 0.5f) / (n * 2), hang = 0.35f + 0.3f * Seeded.Unit(r.seed, i, (int)(side * 3f + off));
                    KitParts.Beam(r, Rope, new Vector3(x, 1.18f, z), new Vector3(x, 1.18f - hang, z), 0.025f);
                    KitParts.Lashing(r, new Vector3(x, 1.18f - hang, z), 0.03f);
                }
            }
        r.Door(c, 1.4f, 1.9f, 0.6f, 0f);
        r.Block(SolidShape.Box, Thicket, new Vector3(c - half, 0f, z0), new Vector3(c + half, 0.4f, zp));
        r.Block(SolidShape.Box, Thicket, new Vector3(c - pw, 0f, zp), new Vector3(c + pw, 0.65f, r.depth - 0.4f));
        r.Block(SolidShape.Box, Thicket, new Vector3(c - 1.7f, 0.6f, r.depth - 0.6f), new Vector3(c + 1.7f, 4.2f, r.depth - 0.4f));
    }
}
