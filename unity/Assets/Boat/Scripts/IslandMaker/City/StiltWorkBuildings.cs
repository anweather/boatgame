using UnityEngine;
using static StiltParts;

// Where the stilt city works and stores (StiltKit): the smokehouse, the bark tannery, the honey store, the stilt store, the fish landing, the canoe yards.
public static class StiltWorkBuildings
{
    const string Id = "stilt";
    const float Inset = 0.4f;

    internal static void Smokehouse(KitRecipe r)
    {
        float x0 = Inset, z0 = Inset, w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f;
        KitParts.Floor(r, Shell, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.12f, z0 + d));
        r.floor = 0.12f;
        StiltKit.Walls(r, x0, z0, w, d, 2.4f, w * 0.5f, 1.2f);
        r.Door(x0 + w * 0.5f, 1.2f, 2f, z0);
        KitParts.Pitch(r, Nipa, new Vector3(x0 + w * 0.5f, 2.5f, z0 + d * 0.5f), w + 0.6f, d + 0.6f, w * 0.7f, false);
        KitParts.Tower(r, Black, Nipa, new Vector3(x0 + w * 0.5f, 2.5f + w * 0.55f, z0 + d * 0.5f), 0.9f, 0.9f, 1.1f, TowerHead.Slats, 0.8f);
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "mud hearth"), x0 + w * 0.5f, z0 + d * 0.6f, 0f);
        for (float x = x0 + 0.5f; x < x0 + w - 0.4f; x += 0.8f) KitParts.Beam(r, Mangrove, new Vector3(x, 2f, z0 + d * 0.35f), new Vector3(x, 2f, z0 + d - 0.3f), 0.05f);
        r.Place(KitBuildings.Furniture(Id, "crab pot"), x0 + 0.95f, z0 + d - 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "root stool"), x0 + w - 0.6f, z0 + d * 0.5f, 270f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 2.5f, z0 + d));
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(x0 - 0.3f, 2.5f, z0 - 0.3f), new Vector3(x0 + w + 0.3f, 2.5f + w * 0.7f, z0 + d + 0.3f));
    }

    internal static void BarkTannery(KitRecipe r)
    {
        float x0 = 0.5f, z0 = 0.5f, w = r.frontage - 1f, d = r.depth - 1f;
        foreach (float x in new[] { x0, x0 + w })
            for (float z = z0; z <= z0 + d + 0.01f; z += d / 2f) KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), 2.8f, 0.16f);
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(x0 - 0.2f, 2.8f, z0), w + 0.4f, d, 1.8f, true);
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 2; j++)
                KitParts.Tub(r, Black, new Vector3(x0 + 1.4f + i * (w - 2.8f) / 2f, 0f, z0 + 2.5f + j * (d - 5f)), 1.4f, 0.8f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(x0, 2.2f, z0 + d * 0.5f), new Vector3(x0 + w, 2.2f, z0 + d * 0.5f), 0.02f);
        KitParts.Panel(r, Tannin, new Vector3(x0 + 0.8f, 0.9f, z0 + d * 0.5f), new Vector3(x0 + w - 0.8f, 2.2f, z0 + d * 0.5f + 0.02f));
        r.Door(x0 + w * 0.5f, w - 1f, 2.6f, z0);
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0, 2.8f, z0), new Vector3(x0 + w, 4.6f, z0 + d));
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 2.8f, z0 + d));
    }

    internal static void HoneyStore(KitRecipe r)
    {
        float x0 = 0.4f, z0 = Mathf.Min(1.3f, r.depth * 0.32f), w = r.frontage * 0.62f, d = r.depth - z0 - 0.35f, deck = 2.4f;
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
            foreach (float z in new[] { z0 + 0.1f, z0 + d - 0.1f })
            {
                KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), deck, 0.16f);
                r.Begin(KitPart.Footing, Shell);
                r.Add(SolidShape.Cone, Shell, new Vector3(x, 1.2f, z), new Vector3(0.5f, 0.3f, 0.5f), Quaternion.Euler(180f, 0f, 0f));
            }
        KitParts.Decking(r, Black, new Vector3(x0 - 0.1f, deck, z0 - 0.1f), w + 0.2f, d + 0.2f, 0.08f, 0.25f, false);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Black, null, new Vector3(x0 + w * 0.5f - 0.4f, 0f, 0.15f), 0.8f, z0 - 0.2f, 0f, r.floor, true);
        float hz = z0 + 0.5f, hd = d - 0.5f, high = 1.7f, door = x0 + w * 0.5f;
        KitParts.Panel(r, Wax, new Vector3(x0, r.floor, hz), new Vector3(door - 0.45f, r.floor + high, hz + 0.1f));
        KitParts.Panel(r, Wax, new Vector3(door + 0.45f, r.floor, hz), new Vector3(x0 + w, r.floor + high, hz + 0.1f));
        KitParts.Panel(r, Wax, new Vector3(x0, r.floor, hz + hd - 0.1f), new Vector3(x0 + w, r.floor + high, hz + hd));
        KitParts.Panel(r, Wax, new Vector3(x0, r.floor, hz + 0.1f), new Vector3(x0 + 0.1f, r.floor + high, hz + hd - 0.1f));
        KitParts.Panel(r, Wax, new Vector3(x0 + w - 0.1f, r.floor, hz + 0.1f), new Vector3(x0 + w, r.floor + high, hz + hd - 0.1f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(door - 0.45f, r.floor, hz + 0.02f), new Vector3(door + 0.45f, r.floor + 1.5f, hz + 0.08f));
        foreach (float x in new[] { x0 + 0.3f, x0 + w - 0.3f }) KitParts.Tub(r, Wax, new Vector3(x, r.floor, z0 + 0.15f), 0.3f, 0.4f);
        r.Door(door, 0.9f, 1.5f, z0);
        r.Begin(KitPart.Pitch, Nipa);
        r.Add(SolidShape.Pyramid, Nipa, new Vector3(x0 + w * 0.5f, r.floor + high + 1.1f, z0 + d * 0.5f), new Vector3(w + 0.5f, 2.2f, d + 0.5f), Quaternion.identity);
        r.floor = 0f;
        r.Place(KitBuildings.Furniture(Id, "hive log"), r.frontage - 0.4f, z0 + d * 0.5f, 90f, 0f);
        r.Block(SolidShape.Box, Wax, new Vector3(x0, deck, z0), new Vector3(x0 + w, deck + 1.8f, z0 + d));
        r.Block(SolidShape.Pyramid, Nipa, new Vector3(x0 - 0.25f, deck + 1.8f, z0 - 0.25f), new Vector3(x0 + w + 0.25f, deck + 4f, z0 + d + 0.25f));
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck, z0 + d));
    }

    internal static void StiltStore(KitRecipe r)
    {
        float x0 = 0.5f, w = r.frontage - 1f, stair = Mathf.Min(2.4f, r.depth * 0.15f), z0 = stair + 0.2f, d = r.depth - z0 - 0.7f, deck = 2.8f, storey = 2.3f;
        float sx = w / Mathf.Max(1, Mathf.RoundToInt(w / 2.6f)), sz = d / Mathf.Max(1, Mathf.RoundToInt(d / 2.6f));
        for (float x = x0; x <= x0 + w + 0.01f; x += sx)
            for (float z = z0; z <= z0 + d + 0.01f; z += sz)
            {
                KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), deck, 0.24f);
                r.Begin(KitPart.Footing, Shell);
                r.Add(SolidShape.Cone, Shell, new Vector3(x, 1.5f, z), new Vector3(0.7f, 0.35f, 0.7f), Quaternion.Euler(180f, 0f, 0f));
            }
        KitParts.Decking(r, Black, new Vector3(x0 - 0.12f, deck, z0 - 0.12f), w + 0.24f, d + 0.24f, 0.1f, 0.4f, false);
        r.floor = deck + 0.1f;
        float door = x0 + w * 0.5f;
        KitParts.Stair(r, Black, Mangrove, new Vector3(door - 0.8f, 0f, 0.2f), 1.6f, stair - 0.05f, 0f, r.floor, true);
        StiltKit.Walls(r, x0, z0, w, d, storey, w * 0.5f, 1.4f);
        r.Door(door, 1.4f, 2f, z0);
        KitParts.Decking(r, Black, new Vector3(x0, r.floor + storey, z0), w, d, 0.1f, 0.4f, true);
        r.floor += storey + 0.1f;
        StiltKit.Walls(r, x0, z0, w, d, storey, w * 0.5f, 1.2f);
        float top = r.floor + storey, rise = w * 0.6f;
        KitParts.ShingleRoof(r, Nipa, Mud, new Vector3(x0 - 0.3f, top, z0 - 0.3f), w + 0.6f, d + 0.6f, rise, true);
        KitParts.Beam(r, Mangrove, new Vector3(door, top - 0.2f, z0 + d - 1.2f), new Vector3(door, top - 0.2f, r.depth - 0.1f), 0.2f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(door, top - 0.3f, r.depth - 0.3f), new Vector3(door, 0.6f, r.depth - 0.3f), 0.03f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Mud, new Vector3(x0, deck, z0), new Vector3(x0 + w, top, z0 + d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(x0 - 0.3f, top, z0 - 0.3f), new Vector3(x0 + w + 0.3f, top + rise, z0 + d + 0.3f));
        r.Block(SolidShape.Box, Mangrove, new Vector3(x0, 0f, z0), new Vector3(x0 + w, deck, z0 + d));
    }

    internal static void FishLanding(KitRecipe r)
    {
        float cx = r.frontage * 0.5f, jw = 2.2f, deck = 1.2f, head = Mathf.Min(3.2f, r.depth * 0.28f), hz = r.depth - 0.3f - head, hw = r.frontage - 0.6f, stair = 1.3f;
        StiltKit.Stilts(r, cx - jw * 0.5f, stair + 0.1f, jw, hz - stair - 0.1f, deck, 2.4f);
        StiltKit.Stilts(r, 0.3f, hz, hw, head, deck, 2.2f);
        r.floor = deck + 0.08f;
        KitParts.Stair(r, Black, null, new Vector3(cx - 0.8f, 0f, 0.2f), 1.6f, stair - 0.1f, 0f, r.floor, true);
        r.Door(cx, 1.6f, 2.2f, stair);
        foreach (float x in new[] { cx - jw * 0.5f - 0.05f, cx + jw * 0.5f + 0.05f })
        {
            KitParts.Beam(r, Mangrove, new Vector3(x, r.floor + 0.9f, stair + 0.1f), new Vector3(x, r.floor + 0.9f, hz), 0.06f);
            for (float z = stair + 0.1f; z < hz; z += 2.4f) KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z), 0.95f, 0.08f);
        }
        foreach (float x in new[] { 0.45f, 0.15f + hw })
            foreach (float z in new[] { hz + 0.15f, hz + head - 0.15f }) KitParts.Post(r, Mangrove, new Vector3(x, r.floor, z), 2.2f, 0.12f);
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(0.3f, r.floor + 2.2f, hz), hw, head, 1f, false);
        r.Place(KitBuildings.Furniture(Id, "plank table"), cx, hz + head * 0.6f, 0f);
        foreach (float x in new[] { 0.9f, r.frontage - 0.9f }) KitParts.Tub(r, Nipa, new Vector3(x, r.floor, hz + head - 0.5f), 0.5f, 0.4f);
        r.Begin(KitPart.Tub, Black);
        r.Add(SolidShape.Round, Black, new Vector3(0.5f, 0.3f, (stair + hz) * 0.5f + 0.4f), new Vector3(0.55f, Mathf.Min(4.2f, hz - stair - 0.6f), 0.5f), Quaternion.Euler(90f, 0f, 0f));
        r.Place(KitBuildings.Furniture(Id, "mooring post"), cx - jw * 0.5f - 0.5f, hz - 0.4f, 0f, 0f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Black, new Vector3(cx - jw * 0.5f, 0f, stair), new Vector3(cx + jw * 0.5f, deck, hz));
        r.Block(SolidShape.Box, Black, new Vector3(0.3f, 0f, hz), new Vector3(0.3f + hw, deck + 2.2f, hz + head));
        r.Block(SolidShape.Prism, Nipa, new Vector3(0.3f, deck + 2.2f, hz), new Vector3(0.3f + hw, deck + 3.2f, hz + head), 90f);
    }

    internal static void CanoeYards(KitRecipe r)
    {
        var needs = ShipBerth.Needs;
        float w = r.frontage, d = r.depth, cx = w * 0.5f, b = needs.x * 0.5f + 0.1f, keel = 0.8f, zs = d - needs.z - 1.4f, ze = zs + needs.z + 0.2f, top = keel + needs.y + 0.1f;
        r.ShipOn(new Vector3(cx - b, keel, zs), new Vector3(cx + b, top, ze));
        KitParts.Floor(r, Mud, new Vector3(cx - b - 1.2f, 0f, zs - 3f), new Vector3(cx + b + 1.2f, 0.1f, d - 0.05f));
        KeelBlocks(r, d, cx, b, keel, zs, ze);
        float frameHigh = FramesOverTheShip(r, cx, b, zs, top);
        TimberStack(r, cx, b, zs);
        float sx0 = cx + b + 1.3f, sw = w - 0.3f - sx0, sz0 = zs + 2f, sd = Mathf.Min(14f, ze - sz0 - 4f), deck = 1.2f;
        StiltKit.Stilts(r, sx0, sz0, sw, sd, deck, 2.6f);
        foreach (float x in new[] { sx0 + 0.1f, sx0 + sw - 0.1f })
            for (float z = sz0 + 0.1f; z <= sz0 + sd; z += (sd - 0.2f) / 3f) KitParts.Post(r, Mangrove, new Vector3(x, deck + 0.08f, z), 2.2f, 0.14f);
        KitParts.ShingleRoof(r, Nipa, null, new Vector3(sx0 - 0.2f, deck + 2.3f, sz0 - 0.2f), sw + 0.4f, sd + 0.4f, 1.6f, true);
        for (float z = sz0 + 2f; z < sz0 + sd - 1.5f; z += 4f)
        {
            KitParts.Beam(r, Mangrove, new Vector3(sx0 + sw * 0.5f - 0.7f, deck + 0.7f, z), new Vector3(sx0 + sw * 0.5f + 0.7f, deck + 0.7f, z), 0.1f);
            KitParts.Lashing(r, new Vector3(sx0 + sw * 0.5f, deck + 0.7f, z), 0.1f, false);
        }
        r.Begin(KitPart.Tub, Black);
        r.Add(SolidShape.Round, Black, new Vector3(sx0 + sw * 0.5f, deck + 1.05f, sz0 + sd * 0.5f), new Vector3(0.6f, Mathf.Min(7f, sd - 2f), 0.6f), Quaternion.Euler(90f, 0f, 0f));
        r.Place(KitBuildings.Furniture(Id, "hive log"), w - 0.35f, sz0 + sd + 1.5f, 90f, 0f);
        foreach (float x in new[] { cx - 2f, cx + 2f }) KitParts.Post(r, Mangrove, new Vector3(x, 0f, 0.5f), 3.4f, 0.24f);
        KitParts.Beam(r, Mangrove, new Vector3(cx - 2.3f, 3.3f, 0.5f), new Vector3(cx + 2.3f, 3.3f, 0.5f), 0.2f, false);
        KitParts.Panel(r, Shell, new Vector3(cx - 1.2f, 2.7f, 0.42f), new Vector3(cx + 1.2f, 3.1f, 0.46f));
        r.Door(cx, 3f, 2.6f, 0.5f, 0f);
        r.Block(SolidShape.Box, Mud, new Vector3(cx - b - 1.2f, 0f, zs - 3f), new Vector3(cx + b + 1.2f, keel, d));
        r.Block(SolidShape.Prism, Nipa, new Vector3(sx0 - 0.2f, deck + 2.3f, sz0 - 0.2f), new Vector3(sx0 + sw + 0.2f, deck + 3.9f, sz0 + sd + 0.2f));
        r.Block(SolidShape.Box, Mangrove, new Vector3(cx - b - 0.8f, 0f, zs + 6.3f), new Vector3(cx + b + 0.8f, frameHigh, zs + 6.7f));
    }

    static void KeelBlocks(KitRecipe r, float d, float cx, float b, float keel, float zs, float ze)
    {
        foreach (float x in new[] { cx - 1.7f, cx + 1.1f }) KitParts.Plank(r, Mangrove, new Vector3(x, 0.1f, zs - 3f), new Vector3(x + 0.6f, 0.35f, d - 0.1f));
        for (float z = zs + 1f; z < ze - 0.5f; z += 2.6f)
        {
            KitParts.Plank(r, Black, new Vector3(cx - 0.45f, 0.35f, z - 0.3f), new Vector3(cx + 0.45f, 0.58f, z + 0.3f));
            KitParts.Plank(r, Black, new Vector3(cx - 0.35f, 0.58f, z - 0.25f), new Vector3(cx + 0.35f, keel, z + 0.25f));
        }
        foreach (float side in new[] { -1f, 1f })
            for (float z = zs + 4f; z < ze - 3f; z += 6f)
            {
                KitParts.Post(r, Mangrove, new Vector3(cx + side * (b + 0.15f), 0f, z), keel + 2.4f, 0.18f);
                KitParts.Beam(r, Mangrove, new Vector3(cx + side * (b + 1.5f), 0.05f, z + 0.5f), new Vector3(cx + side * (b + 0.35f), keel + 1.6f, z + 0.5f), 0.12f);
            }
    }

    static float FramesOverTheShip(KitRecipe r, float cx, float b, float zs, float top)
    {
        float frameHigh = top + 1.1f;
        foreach (float z in new[] { zs + 6.5f, zs + 20f })
        {
            foreach (float side in new[] { -1f, 1f }) KitParts.Post(r, Mangrove, new Vector3(cx + side * (b + 0.65f), 0f, z), frameHigh, 0.3f);
            KitParts.Beam(r, Mangrove, new Vector3(cx - b - 0.8f, frameHigh - 0.2f, z), new Vector3(cx + b + 0.8f, frameHigh - 0.2f, z), 0.26f);
            KitParts.Beam(r, CityLooks.Rope, new Vector3(cx, frameHigh - 0.35f, z), new Vector3(cx, top + 0.15f, z), 0.03f);
            KitParts.Lashing(r, new Vector3(cx - b - 0.65f, frameHigh - 0.2f, z), 0.3f);
            KitParts.Lashing(r, new Vector3(cx + b + 0.65f, frameHigh - 0.2f, z), 0.3f);
        }
        return frameHigh;
    }

    static void TimberStack(KitRecipe r, float cx, float b, float zs)
    {
        float lx = 0.4f, lw = cx - b - 1.3f - lx;
        for (int i = 0; i < 4; i++)
        {
            float x = lx + 0.3f + i * Mathf.Min(0.5f, (lw - 0.6f) / 3f);
            KitParts.Beam(r, Mangrove, new Vector3(x, 0.22f, zs + 1f), new Vector3(x, 0.22f, zs + 11f), 0.44f);
        }
        KitParts.Beam(r, Mangrove, new Vector3(lx + 0.55f, 0.6f, zs + 1f), new Vector3(lx + 0.55f, 0.6f, zs + 11f), 0.4f);
        for (int layer = 0; layer < 4; layer++)
        {
            float y = layer * 0.2f;
            KitParts.Plank(r, Black, new Vector3(lx, y, zs + 13f), new Vector3(lx + lw, y + 0.08f, zs + 19f));
            if (layer < 3)
                foreach (float z in new[] { zs + 13.5f, zs + 16f, zs + 18.5f }) KitParts.Plank(r, Mangrove, new Vector3(lx, y + 0.08f, z - 0.05f), new Vector3(lx + lw, y + 0.2f, z + 0.05f));
        }
    }
}
