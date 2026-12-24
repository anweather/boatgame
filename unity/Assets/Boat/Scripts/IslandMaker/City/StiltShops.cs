using UnityEngine;
using static StiltParts;

// The stilt city's shops and its inn (StiltKit): the crab seller's, the tanner's, the honey seller's, the fishmonger's, each open to the water's edge.
public static class StiltShops
{
    const string Id = "stilt";
    const float DeckHeight = 2.2f;

    internal static void CrabSeller(KitRecipe r)
    {
        float x0 = 0.3f, w = r.frontage - 0.6f, z0 = 1.3f, pen = Mathf.Max(1.6f, r.depth * 0.22f), d = r.depth - z0 - pen - 0.3f, deck = 0.9f;
        StiltKit.Stilts(r, x0, z0, w, d, deck, 2f);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Black, null, new Vector3(x0 + w * 0.5f - 0.8f, 0f, 0.2f), 1.6f, z0 - 0.3f, 0f, r.floor, true);
        r.Door(x0 + w * 0.5f, 1.6f, 2f, z0);
        KitBuildings.Inner(r, Black, null, x0, z0, w, d, 0.1f, 0f);
        r.Inside = false;
        KitParts.Panel(r, Nipa, new Vector3(x0, r.floor, z0 + d - 0.1f), new Vector3(x0 + w, r.floor + 1.2f, z0 + d));
        KitParts.Panel(r, Nipa, new Vector3(x0, r.floor, z0 + 0.6f), new Vector3(x0 + 0.1f, r.floor + 1.2f, z0 + d - 0.1f));
        KitParts.Panel(r, Nipa, new Vector3(x0 + w - 0.1f, r.floor, z0 + 0.6f), new Vector3(x0 + w, r.floor + 1.2f, z0 + d - 0.1f));
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
            foreach (float z in new[] { z0 + 0.1f, z0 + d - 0.1f }) KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z), 2.1f, 0.14f);
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(x0 - 0.2f, r.floor + 2.1f, z0 - 0.5f), w + 0.4f, d + 0.7f, 1.3f, false);
        float pz = z0 + d + 0.15f;
        for (float x = x0; x <= x0 + w + 0.01f; x += w / 6f)
        {
            KitParts.Post(r, Mangrove, new Vector3(x, 0f, pz + 0.05f), 1.1f, 0.08f);
            KitParts.Post(r, Mangrove, new Vector3(x, 0f, pz + pen - 0.05f), 1.1f, 0.08f);
        }
        KitParts.Beam(r, Mangrove, new Vector3(x0, 1f, pz + 0.05f), new Vector3(x0 + w, 1f, pz + 0.05f), 0.06f);
        KitParts.Beam(r, Mangrove, new Vector3(x0, 1f, pz + pen - 0.05f), new Vector3(x0 + w, 1f, pz + pen - 0.05f), 0.06f);
        r.Place(KitBuildings.Furniture(Id, "crab pot"), x0 + w * 0.5f, pz + pen * 0.5f, 0f, 0f);
        KitBuildings.Sign(r, Mangrove, Black, Tannin, new Vector3(x0 + 0.1f, r.floor + 2f, z0 + 0.1f), 1f, SolidShape.Dome, new Vector3(0.45f, 0.18f, 0.35f));
        r.sign = "a crab";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + w * 0.3f, z0 + 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "crab pot"), x0 + w * 0.5f, z0 + d - 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "root stool"), x0 + w * 0.3f, z0 + 1.7f, 180f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck + 2.1f, z0 + d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0 - 0.2f, deck + 2.2f, z0 - 0.5f), new Vector3(x0 + w + 0.2f, deck + 3.5f, z0 + d + 0.2f), 90f);
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, pz), new Vector3(x0 + w, 1.1f, pz + pen));
    }

    internal static void Tanner(KitRecipe r)
    {
        float x0 = 0.4f, w = r.frontage - 0.8f, z0 = 1.6f, d = r.depth - z0 - 1.4f, deck = 0.5f, eave = 2.4f;
        StiltKit.Stilts(r, x0, z0, w, d, deck, 2.4f);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Black, null, new Vector3(x0 + w * 0.5f - 0.6f, 0f, z0 - 0.75f), 1.2f, 0.65f, 0f, r.floor, true);
        r.Door(x0 + w * 0.5f, 1.2f, 2.2f, z0);
        KitBuildings.Inner(r, Black, null, x0, z0, w, d, 0.1f, 0f);
        r.Inside = false;
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
            for (float z = z0 + 0.1f; z <= z0 + d - 0.09f; z += (d - 0.2f) / 2f) KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z), eave, 0.14f);
        KitParts.Panel(r, Tannin, new Vector3(x0, r.floor + 0.7f, z0 + 0.5f), new Vector3(x0 + 0.04f, r.floor + eave, z0 + d));
        KitParts.Panel(r, Tannin, new Vector3(x0 + w - 0.04f, r.floor + 0.7f, z0 + 0.5f), new Vector3(x0 + w, r.floor + eave, z0 + d));
        KitParts.Panel(r, Mud, new Vector3(x0, r.floor, z0 + d - 0.12f), new Vector3(x0 + w, r.floor + eave, z0 + d));
        float rise = w * 0.55f;
        KitParts.ShingleRoof(r, Nipa, Tannin, new Vector3(x0 - 0.3f, r.floor + eave, z0 - 0.2f), w + 0.6f, d + 0.4f, rise, true);
        for (int i = 0; i < 3; i++)
            KitParts.Beam(r, Tannin, new Vector3(0.25f + i * 0.32f, 0.14f, 0.2f), new Vector3(0.25f + i * 0.32f, 0.14f, z0 - 0.2f), 0.26f);
        KitParts.Beam(r, Tannin, new Vector3(0.41f, 0.4f, 0.2f), new Vector3(0.41f, 0.4f, z0 - 0.2f), 0.26f);
        float back = r.depth - 0.6f;
        KitParts.Post(r, Mangrove, new Vector3(x0 + 0.2f, 0f, back), 3.6f, 0.14f);
        KitParts.Post(r, Mangrove, new Vector3(x0 + w - 0.2f, 0f, back), 3.6f, 0.14f);
        KitParts.Beam(r, Mangrove, new Vector3(x0 + 0.1f, 3.5f, back), new Vector3(x0 + w - 0.1f, 3.5f, back), 0.08f);
        KitParts.Panel(r, Tannin, new Vector3(x0 + 0.4f, 1.6f, back - 0.01f), new Vector3(x0 + w - 0.4f, 3.45f, back + 0.01f));
        KitBuildings.Sign(r, Mangrove, Black, Tannin, new Vector3(x0 + w - 0.1f, r.floor + 2.3f, z0 + 0.1f), -1f, SolidShape.Round, new Vector3(0.22f, 0.5f, 0.22f));
        r.sign = "a bark roll";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + w * 0.5f, z0 + d * 0.45f, 90f);
        r.Place(KitBuildings.Furniture(Id, "hung shelf"), x0 + w * 0.5f, z0 + d - 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "root stool"), x0 + w * 0.25f, z0 + d * 0.45f, 90f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tannin, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck + eave, z0 + d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0 - 0.3f, deck + eave, z0 - 0.2f), new Vector3(x0 + w + 0.3f, deck + eave + rise, z0 + d + 0.2f));
        r.Block(SolidShape.Box, Tannin, new Vector3(x0 + 0.2f, 1.6f, back - 0.05f), new Vector3(x0 + w - 0.2f, 3.6f, back + 0.05f));
    }

    internal static void HoneySeller(KitRecipe r)
    {
        float x0 = 0.3f, w = r.frontage - 0.6f, porch = 1.1f, z0 = 1.6f, d = r.depth - z0 - 0.4f, deck = 1.6f, high = 2.6f;
        StiltKit.Stilts(r, x0, z0, w, d, deck, 2.2f);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Black, Mangrove, new Vector3(x0 + w * 0.5f - 0.5f, 0f, 0.25f), 1f, z0 - 0.3f, 0f, r.floor, true);
        float door = x0 + w * 0.5f;
        StiltKit.Walls(r, x0, z0 + porch, w, d - porch, high, w * 0.5f, 1f);
        r.Door(door, 1f, 2f, z0 + porch);
        KitBuildings.Inner(r, Black, Wax, x0, z0 + porch, w, d - porch, 0.12f, 1.2f);
        r.Inside = false;
        foreach (float x in new[] { x0 + 0.5f, x0 + w - 0.5f }) KitParts.Tub(r, Wax, new Vector3(x, r.floor, z0 + 0.45f), 0.45f, 0.55f);
        float rise = 4.2f;
        r.Begin(KitPart.Pitch, Nipa);
        r.Add(SolidShape.Pyramid, Nipa, new Vector3(x0 + w * 0.5f, r.floor + high + rise * 0.5f - 0.1f, z0 + d * 0.5f), new Vector3(w + 0.6f, rise, d + 0.4f), Quaternion.identity);
        KitBuildings.Sign(r, Mangrove, Black, Nipa, new Vector3(x0 + 0.15f, r.floor + 2.4f, z0 + 0.1f), 1f, SolidShape.Dome, new Vector3(0.4f, 0.45f, 0.4f));
        r.sign = "a hive";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "hung shelf"), x0 + w * 0.5f, z0 + d - 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shell candle"), x0 + 0.4f, z0 + porch + 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shell candle"), x0 + w - 0.4f, z0 + porch + 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "root stool"), x0 + w * 0.3f, z0 + porch + (d - porch) * 0.55f, 90f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, deck, z0 + porch), new Vector3(x0 + w, deck + high, z0 + d));
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(x0 - 0.3f, deck + high, z0 - 0.2f), new Vector3(x0 + w + 0.3f, deck + high + rise, z0 + d + 0.2f));
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck, z0 + d));
    }

    internal static void Fishmonger(KitRecipe r)
    {
        float x0 = 0.3f, w = r.frontage - 0.6f, z0 = 0.6f, d = r.depth - z0 - 0.3f, back = 3.4f, front = 2.3f;
        KitParts.Floor(r, Shell, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.1f, z0 + d));
        r.floor = 0.1f;
        r.Door(x0 + w * 0.5f, 1.6f, 2.1f, z0);
        KitBuildings.Inner(r, Shell, null, x0, z0, w, d, 0.05f, 0f);
        r.Inside = false;
        KitParts.Panel(r, Mud, new Vector3(x0, r.floor, z0 + d - 0.2f), new Vector3(x0 + w, r.floor + back, z0 + d));
        KitParts.Panel(r, Shell, new Vector3(x0, r.floor + back - 0.25f, z0 + d - 0.22f), new Vector3(x0 + w, r.floor + back, z0 + d - 0.2f));
        KitParts.Panel(r, Nipa, new Vector3(x0, r.floor, z0 + d * 0.5f), new Vector3(x0 + 0.08f, r.floor + 1f, z0 + d - 0.2f));
        KitParts.Panel(r, Nipa, new Vector3(x0 + w - 0.08f, r.floor, z0 + d * 0.5f), new Vector3(x0 + w, r.floor + 1f, z0 + d - 0.2f));
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f }) KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z0 + 0.1f), front, 0.14f);
        float run = d - 0.1f, drop = back - front, len = Mathf.Sqrt(run * run + drop * drop), tilt = Mathf.Atan2(drop, run) * Mathf.Rad2Deg;
        r.Begin(KitPart.Panel, Nipa);
        r.Add(SolidShape.Box, Nipa, new Vector3(x0 + w * 0.5f, r.floor + (front + back) * 0.5f + 0.05f, z0 + run * 0.5f), new Vector3(w, 0.08f, len), Quaternion.Euler(-tilt, 0f, 0f));
        KitParts.Beam(r, Mangrove, new Vector3(x0 + 0.1f, r.floor + front - 0.1f, z0 + 0.1f), new Vector3(x0 + w - 0.1f, r.floor + front - 0.1f, z0 + 0.1f), 0.07f);
        foreach (float x in new[] { x0 + 0.45f, x0 + 0.85f, x0 + w - 0.85f, x0 + w - 0.45f })
        {
            KitParts.Beam(r, CityLooks.Rope, new Vector3(x, r.floor + front - 0.12f, z0 + 0.1f), new Vector3(x, r.floor + 2.05f, z0 + 0.1f), 0.015f);
            r.Begin(KitPart.Panel, Black);
            r.Add(SolidShape.Dome, Black, new Vector3(x, r.floor + 1.98f, z0 + 0.1f), new Vector3(0.12f, 0.14f, 0.05f), Quaternion.identity);
        }
        KitBuildings.Sign(r, Mangrove, Black, Shell, new Vector3(x0 + 0.15f, r.floor + front - 0.1f, z0 + 0.15f), 1f, SolidShape.Dome, new Vector3(0.5f, 0.16f, 0.12f));
        r.sign = "a fish";
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + 0.7f, z0 + d * 0.6f, 90f);
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + w - 0.7f, z0 + d * 0.6f, 90f);
        r.Place(KitBuildings.Furniture(Id, "rain barrel"), x0 + w * 0.5f, z0 + d - 0.65f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, 0f, z0 + d - 0.2f), new Vector3(x0 + w, back + 0.1f, z0 + d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0, front, z0), new Vector3(x0 + w, back + 0.2f, z0 + d), 90f);
    }

    internal static void Inn(KitRecipe r)
    {
        float x0 = 0.3f, w = r.frontage - 0.6f, stair = 2.2f, z0 = stair + 0.2f, d = r.depth - z0 - 0.3f, deck = DeckHeight, porch = Mathf.Min(1.6f, d * 0.22f), high = 2.4f;
        StiltKit.Stilts(r, x0, z0, w, d, deck, 2.4f);
        r.floor = deck + 0.08f;
        float door = x0 + w * (r.variant.door == 0 ? 0.35f : r.variant.door == 2 ? 0.65f : 0.5f);
        KitParts.Stair(r, Black, Mangrove, new Vector3(door - 0.7f, 0f, 0.2f), 1.4f, stair - 0.05f, 0f, r.floor, true);
        StiltKit.Walls(r, x0, z0 + porch, w, d - porch, high, door - x0, 1.1f);
        r.Door(door, 1.1f, 2f, z0);
        for (float x = x0 + 0.1f; x <= x0 + w - 0.09f; x += (w - 0.2f) / 3f)
            if (Mathf.Abs(x - door) > 0.8f) KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z0 + 0.1f), high, 0.14f);
        KitParts.Beam(r, Mangrove, new Vector3(x0, r.floor + 0.9f, z0 + 0.1f), new Vector3(door - 0.75f, r.floor + 0.9f, z0 + 0.1f), 0.06f);
        KitParts.Beam(r, Mangrove, new Vector3(door + 0.75f, r.floor + 0.9f, z0 + 0.1f), new Vector3(x0 + w, r.floor + 0.9f, z0 + 0.1f), 0.06f);
        float rise = 2.6f;
        KitParts.ShingleRoof(r, Nipa, Mud, new Vector3(x0 - 0.3f, r.floor + high, z0 - 0.1f), w + 0.6f, d + 0.1f, rise, false, 0.3f, 2);
        KitBuildings.Sign(r, Mangrove, Black, Wax, new Vector3(x0 + 0.15f, r.floor + 2.3f, z0 + 0.1f), 1f, SolidShape.Round, new Vector3(0.25f, 0.3f, 0.25f));
        r.sign = "a cup";
        KitBuildings.Inner(r, Black, Mud, x0, z0 + porch, w, d - porch, 0.12f, 0f);
        float bz = z0 + d - 0.12f - 0.85f;
        r.Place(KitBuildings.Furniture(Id, "sleeping platform"), x0 + 0.12f + 1.15f, bz, 0f);
        r.Place(KitBuildings.Furniture(Id, "sleeping platform"), x0 + w - 0.12f - 1.15f, bz, 0f);
        r.Place(KitBuildings.Furniture(Id, "mud hearth"), x0 + w * 0.5f, z0 + porch + (d - porch) * 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "plank table"), x0 + 1f, z0 + porch + 1f, 90f);
        r.Place(KitBuildings.Furniture(Id, "root stool"), x0 + 1.7f, z0 + porch + 1f, 270f);
        r.Place(KitBuildings.Furniture(Id, "shell candle"), x0 + w - 0.4f, z0 + porch + 0.5f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, deck, z0 + porch), new Vector3(x0 + w, deck + high, z0 + d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0 - 0.3f, deck + high, z0 - 0.2f), new Vector3(x0 + w + 0.3f, deck + high + rise, z0 + d + 0.3f), 90f);
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck, z0 + d));
    }
}
