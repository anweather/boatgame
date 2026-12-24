using UnityEngine;
using static SaltCityParts;
using static SaltKit;

// The white grid's shops and its inn: the salter, the dyer, the glassblower, the date seller and the inn.
public static class SaltCityShops
{
    public static void Salter(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, spring = 1.6f, rise = Mathf.Min(3f, w * 0.3f), face = spring + rise + 0.6f, arcade = 0.9f;
        float a1 = w * 0.5f, a2 = w - 0.6f, door = w * 0.28f, back = d - 0.8f;
        KitParts.Arch(r, Block, Pillar, 0.5f, w - 0.5f, (arcade + back) * 0.5f, back - arcade, 0f, spring, rise, 0.6f);
        var front = new[] { new KitOpening(door - 0.2f - 0.7f, 1.4f, 2.2f), new KitOpening(a1 + 0.1f, w * 0.5f - 1.4f, 1.1f, 0.9f) };
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.2f, 0f, 0.3f), true, w - 0.4f, face, 0.6f, 0f, front);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.2f, 0f, back), true, w - 0.4f, spring + rise + 0.3f, 0.5f, 0f, new KitOpening(w * 0.5f - 0.5f, 0.6f, 0.6f, spring + 0.6f));
        r.Door(door, 1.4f, 2.2f, 0.3f);
        KitBuildings.Sign(r, Palm, Palm, Palm, new Vector3(w - 1.5f, 2.9f, 0.15f), 1f, SolidShape.Round, new Vector3(0.35f, 0.45f, 0.35f));
        r.sign = "a barrel";
        KitBuildings.Inner(r, Sand, null, 0.2f, 0.3f, w - 0.4f, d - 0.6f, 0.6f, spring);
        KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(0.9f, 0f, d - 1.6f), new Vector3(w - 0.9f, 0.5f, d - 0.8f));
        r.Begin(KitPart.Tub, Sand);
        for (float x = 1.5f; x < w - 1.2f; x += 1.4f)
            r.Add(SolidShape.Cone, Sand, new Vector3(x, 0.85f, d - 1.2f), new Vector3(1f, 0.7f, 0.7f), Quaternion.identity);
        KitBuildings.Slab(r, KitPart.Plank, Block, new Vector3(a1 + 0.3f, 0f, arcade + 0.7f), new Vector3(a2 - 0.6f, 0.9f, arcade + 1.2f));
        var beam = new Vector3(w * 0.68f, 0f, d * 0.6f);
        KitParts.Post(r, Palm, beam, 2.2f, 0.14f);
        KitParts.Beam(r, Palm, beam + new Vector3(-0.8f, 2.1f, 0f), beam + new Vector3(0.8f, 2.1f, 0f), 0.07f, false);
        foreach (float s in new[] { -0.7f, 0.7f })
        {
            KitParts.Beam(r, CityLooks.Rope, beam + new Vector3(s, 2.1f, 0f), beam + new Vector3(s, 2.1f - 0.9f, 0f), 0.02f);
            KitParts.Tub(r, Palm, beam + new Vector3(s, 1.15f, 0f), 0.4f, 0.06f);
        }
        var barrel = KitBuildings.Furniture(Id, "barrel");
        for (float z = arcade + 1.5f; z < d - 2.4f; z += 0.9f) r.Place(barrel, 1.2f, z, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w * 0.35f + 0.6f, d * 0.6f, 90f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.2f, 0f, 0.3f), new Vector3(w - 0.2f, spring, d - 0.3f));
        r.Block(SolidShape.Prism, Block, new Vector3(0.2f, spring, 0.3f), new Vector3(w - 0.2f, face, d - 0.3f));
    }

    public static void Dyer(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, shop = Mathf.Max(4f, d * 0.4f), high = 3f, yard = 1.6f;
        float door = w * 0.5f;
        var front = KitBuildings.Front(r, w - 0.6f, door - 0.3f, 2);
        var back = new[] { new KitOpening(door - 0.3f - 0.8f, 1.6f, 2.2f) };
        KitBuildings.Shell(r, Block, Pillar, null, 0.3f, 0.3f, w - 0.6f, shop, high, Thick, 0f, front, back);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(0.3f, high, 0.3f), w - 0.6f, shop, 0.2f, 0.4f, 0.2f);
        r.Door(door, KitBuildings.DoorWide, KitBuildings.DoorHigh, 0.3f);
        KitBuildings.Sign(r, Palm, Palm, Pink, new Vector3(0.5f, 2.7f, 0.15f), 1f, SolidShape.Box, new Vector3(0.4f, 0.6f, 0.04f));
        r.sign = "a pink cloth";
        KitParts.Wall(r, Block, null, null, new Vector3(0.3f, 0f, d - 0.7f), true, w - 0.6f, yard, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(0.3f, 0f, 0.3f + shop), false, d - shop - 1f, yard, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(w - 0.7f, 0f, 0.3f + shop), false, d - shop - 1f, yard, 0.4f, 0f);
        r.Inside = true;
        KitParts.Floor(r, Sand, new Vector3(0.8f, 0f, 0.8f), new Vector3(w - 0.8f, 0.05f, d - 0.7f));
        KitParts.Plank(r, Palm, new Vector3(0.8f, 1.2f, shop - 0.1f), new Vector3(door - 1.2f, 1.25f, shop + 0.2f));
        r.Begin(KitPart.Panel, Pink);
        for (float x = 1f; x < door - 1.3f; x += 0.5f) r.Add(SolidShape.Round, Pink, new Vector3(x + 0.2f, 1.4f, shop + 0.05f), new Vector3(0.3f, 0.3f, 0.3f), Quaternion.Euler(0f, 0f, 90f));
        r.Place(KitBuildings.Furniture(Id, "palm table"), w - 2f, 1.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w - 2f, shop - 0.4f, 180f);
        float vats = 0.3f + shop + 1.4f;
        foreach (float x in new[] { 1.6f, w - 1.6f })
        {
            KitParts.Tub(r, Block, new Vector3(x, 0f, vats), 1.1f, 0.8f);
            KitBuildings.Slab(r, KitPart.Panel, Pink, new Vector3(x - 0.4f, 0.8f, vats - 0.4f), new Vector3(x + 0.4f, 0.83f, vats + 0.4f));
        }
        float z1 = vats + 1.2f, z2 = d - 1.3f;
        foreach (float x in new[] { 1.2f, w - 1.2f })
            foreach (float z in new[] { z1, z2 })
                KitParts.Post(r, Palm, new Vector3(x, 0f, z), 6.2f, 0.16f);
        foreach (float z in new[] { z1, z2 })
        {
            KitParts.Beam(r, Palm, new Vector3(1.2f, 6.1f, z), new Vector3(w - 1.2f, 6.1f, z), 0.08f);
            for (float x = 1.6f; x < w - 1.6f; x += 1.5f)
                KitParts.Panel(r, Pink, new Vector3(x, 3.4f, z - 0.02f), new Vector3(x + 1.2f, 6.05f, z + 0.02f));
        }
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, high + 0.6f, 0.3f + shop));
        r.Block(SolidShape.Box, Pink, new Vector3(1.2f, 3.4f, z1), new Vector3(w - 1.2f, 6.2f, z2));
    }

    public static void Glassblower(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, set = 1.4f, high = 3.2f, inner = w - 0.6f;
        float door = 0.3f + 1.2f;
        var front = new[] { new KitOpening(door - 0.3f - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(2.4f, inner - 3f, 1.8f, 0.6f) };
        KitBuildings.Shell(r, Block, Pillar, null, 0.3f, set, inner, d - set - 0.3f, high, Thick, 0f, front);
        KitParts.Screen(r, Palm, Gypsum, new Vector3(0.3f + 2.4f, 0.6f, set + 0.2f), true, inner - 3f, 1.8f, 4, 2, 0.1f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(0.3f, high, set), inner, d - set - 0.3f, 0.2f, 0f, 0f);
        KitParts.Tub(r, Sand, new Vector3(w * 0.7f, high, d - 1.4f), 1f, 2.6f);
        foreach (float x in new[] { 0.4f, w - 0.4f }) KitParts.Post(r, Palm, new Vector3(x, 0f, 0.2f), 2.5f, 0.1f);
        r.Begin(KitPart.Panel, Pink);
        r.Add(SolidShape.Box, Pink, new Vector3(w * 0.5f, 2.65f, 0.8f), new Vector3(w - 0.6f, 0.03f, 1.3f), Quaternion.Euler(-12f, 0f, 0f));
        r.Door(door, KitBuildings.DoorWide, KitBuildings.DoorHigh, set);
        KitBuildings.Sign(r, Palm, Palm, Gypsum, new Vector3(w - 1.4f, 2.3f, 0.15f), 1f, SolidShape.Cone, new Vector3(0.2f, 0.3f, 0.2f));
        r.sign = "a glass";
        KitBuildings.Inner(r, Sand, Block, 0.3f, set, inner, d - set - 0.3f, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "salt oven"), w * 0.7f, d - 1.4f, 180f);
        for (int k = 0; k < 2; k++)
        {
            float y = 0.9f + k * 0.6f;
            KitParts.Plank(r, Palm, new Vector3(0.8f, y, set + 1.4f), new Vector3(1.2f, y + 0.04f, d - 1f));
            r.Begin(KitPart.Tub, Gypsum);
            for (float z = set + 1.6f; z < d - 1.2f; z += 0.4f) r.Add(SolidShape.Round, Gypsum, new Vector3(1f, y + 0.16f, z), new Vector3(0.14f, 0.28f, 0.14f), Quaternion.identity);
        }
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w * 0.5f, set + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt crock"), w - 1f, set + 1.2f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, set), new Vector3(w - 0.3f, high + 0.2f, d - 0.3f));
        r.Block(SolidShape.Round, Sand, new Vector3(w * 0.7f - 0.5f, high, d - 1.9f), new Vector3(w * 0.7f + 0.5f, high + 2.6f, d - 0.9f));
    }

    public static void DateSeller(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, wall = 1.1f, eaves = 3f, gap = 1.8f;
        var front = new[] { new KitOpening((w - 0.6f) * 0.5f - gap * 0.5f, gap, wall) };
        KitBuildings.Shell(r, Block, null, null, 0.3f, 0.3f, w - 0.6f, d - 0.6f, wall, 0.4f, 0f, front);
        foreach (float x in new[] { 0.5f, w - 0.5f })
            foreach (float z in new[] { 0.5f, d - 0.5f })
                KitParts.Post(r, Palm, new Vector3(x, wall, z), eaves - wall, 0.2f);
        KitParts.Beam(r, Palm, new Vector3(0.5f, eaves, 0.5f), new Vector3(w - 0.5f, eaves, 0.5f), 0.14f);
        KitParts.Beam(r, Palm, new Vector3(0.5f, eaves, d - 0.5f), new Vector3(w - 0.5f, eaves, d - 0.5f), 0.14f);
        KitParts.Pitch(r, Bush, new Vector3(w * 0.5f, eaves, d * 0.5f), w - 0.1f, d - 0.1f, 1.9f, false);
        r.Door(w * 0.5f, gap, 2.6f, 0.3f);
        KitBuildings.Sign(r, Palm, Palm, Palm, new Vector3(0.6f, 2.7f, 0.15f), 1f, SolidShape.Cone, new Vector3(0.4f, 0.5f, 0.1f));
        r.sign = "a palm";
        KitBuildings.Inner(r, Sand, null, 0.3f, 0.3f, w - 0.6f, d - 0.6f, 0.4f, wall);
        KitBuildings.Slab(r, KitPart.Floor, Bush, new Vector3(0.8f, 0.05f, d - 2.2f), new Vector3(w - 0.8f, 0.08f, d - 0.8f));
        foreach (float x in new[] { 1.4f, 2.6f, w - 2.6f, w - 1.4f })
        {
            KitParts.Tub(r, Bush, new Vector3(x, 0.08f, d - 1.4f), 0.7f, 0.45f);
            r.Begin(KitPart.Tub, Palm);
            r.Add(SolidShape.Dome, Palm, new Vector3(x, 0.63f, d - 1.4f), new Vector3(0.6f, 0.2f, 0.6f), Quaternion.identity);
        }
        KitParts.Beam(r, CityLooks.Rope, new Vector3(w * 0.5f, eaves, d * 0.5f), new Vector3(w * 0.5f, 2.3f, d * 0.5f), 0.02f);
        r.Begin(KitPart.Panel, Palm);
        r.Add(SolidShape.Cone, Palm, new Vector3(w * 0.5f, 2.05f, d * 0.5f), new Vector3(0.4f, 0.5f, 0.4f), Quaternion.Euler(180f, 0f, 0f));
        r.Place(KitBuildings.Furniture(Id, "palm table"), 1.6f, d * 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w - 1.6f, d * 0.45f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, eaves, d - 0.3f));
        r.Block(SolidShape.Pyramid, Bush, new Vector3(0.05f, eaves, 0.05f), new Vector3(w - 0.05f, eaves + 1.9f, d - 0.05f));
    }

    public static void Inn(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, high = 3.2f, upper = 2.6f, wing = Mathf.Max(3.5f, w * 0.3f), back = Mathf.Max(4f, d * 0.33f);
        float gate = 2f, mid = w * 0.5f, x0 = 0.3f, z0 = 0.3f, ww = w - 0.6f, dd = d - 0.6f;
        float wingIn = x0 + wing, wingOut = w - 0.3f - wing, backIn = d - 0.3f - back;
        var front = new[] { new KitOpening(mid - x0 - gate * 0.5f, gate, 2.6f), new KitOpening(1.2f, 0.6f, 0.5f, 1.8f), new KitOpening(ww - 1.8f, 0.6f, 0.5f, 1.8f) };
        KitBuildings.Shell(r, Block, Pillar, null, x0, z0, ww, dd, high, Thick, 0f, front);
        r.Door(mid, gate, 2.6f, z0);
        float run = backIn - z0 - Thick;
        var wingDoors = new[] { new KitOpening(run * 0.25f - 0.6f, 1.2f, 2.2f), new KitOpening(run * 0.7f - 0.6f, 1.2f, 2.2f) };
        KitParts.Wall(r, Block, null, null, new Vector3(wingIn - Thick, 0f, z0 + Thick), false, run, high, Thick, 0f, wingDoors);
        KitParts.Wall(r, Block, null, null, new Vector3(wingOut, 0f, z0 + Thick), false, run, high, Thick, 0f, wingDoors);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0, 0f, backIn), true, ww, high, Thick, 0f, new KitOpening(mid - x0 - 0.7f, 1.4f, 2.2f), new KitOpening(1.4f, 1f, 2.1f), new KitOpening(ww - 2.4f, 1f, 2.1f));
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0, high, z0), wing, backIn - z0, 0.2f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(wingOut, high, z0), wing, backIn - z0, 0.2f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(x0, high, backIn), ww, back, 0.2f, 0f, 0f);
        float up = high + 0.2f;
        var upperFront = new[] { new KitOpening(ww * 0.25f, 0.8f, 1f, 0.9f), new KitOpening(ww * 0.5f - 0.5f, 1f, 2f), new KitOpening(ww * 0.75f - 0.8f, 0.8f, 1f, 0.9f) };
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0, up, backIn), true, ww, upper, Thick, 0f, upperFront);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0, up, d - 0.3f - Thick), true, ww, upper, Thick, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(x0, up, backIn + Thick), false, back - Thick * 2f, upper, Thick, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(w - 0.3f - Thick, up, backIn + Thick), false, back - Thick * 2f, upper, Thick, 0f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0, up + upper, backIn), ww, back, 0.2f, 0.6f, 0.2f);
        KitBuildings.Sign(r, Palm, Palm, Palm, new Vector3(w - 1.8f, 2.9f, 0.15f), 1f, SolidShape.Round, new Vector3(0.25f, 0.3f, 0.25f));
        r.sign = "a tankard";
        KitBuildings.Inner(r, Sand, null, x0, z0, ww, dd, Thick, high);
        KitParts.Stair(r, Block, null, new Vector3(wingIn + 0.1f, 0f, z0 + Thick + 0.6f), 0.9f, Mathf.Min(run - 1.4f, 4.4f), 0f, high + 0.2f, true);
        var bed = KitBuildings.Furniture(Id, "string bed");
        foreach (float x in new[] { x0 + Thick + 0.7f, w - 0.3f - Thick - 0.7f })
        {
            r.Place(bed, x, z0 + Thick + run * 0.45f, 90f);
            if (run > 6f) r.Place(bed, x, z0 + Thick + run - 1.2f, 90f);
        }
        r.Place(KitBuildings.Furniture(Id, "well sweep"), mid + 0.4f, backIn - 1.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "palm table"), mid + 1f, z0 + Thick + 2.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), mid + 1f, z0 + Thick + 3.4f, 180f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), x0 + 2f, d - 1.6f, 180f);
        r.Place(KitBuildings.Furniture(Id, "salt oven"), w - 1.6f, d - 1.6f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(x0, 0f, z0), new Vector3(w - 0.3f, high + 0.8f, d - 0.3f));
        r.Block(SolidShape.Box, Block, new Vector3(x0, high, backIn), new Vector3(w - 0.3f, up + upper + 0.8f, d - 0.3f));
    }
}
