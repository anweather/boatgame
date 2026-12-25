using UnityEngine;
using static SaltCityParts;
using static SaltKit;

// The white grid's homes, stores and works: the salt house, the row house, the store, the market, the salting house, the kiln, the boiler, the gatehouse, the windcatcher, the cistern tower, the mending slip, the salt barn, the burial ground, the fish landing and the workshop.
public static class SaltCityBuildings
{
    public static void House(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = v.tall == 1 ? 3.6f : 3f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        var front = new[] { new KitOpening(door - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh) };
        KitBuildings.Shell(r, Block, Pillar, null, Inset, Inset, w, d, high, Thick, 0f, front);
        r.Door(Inset + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, Inset);
        float court = Mathf.Min(w, d) * 0.4f, cx = Inset + w * 0.5f - court * 0.5f, cz = Inset + d * 0.5f - court * 0.5f;
        float ring = (w - court) * 0.5f - Thick;
        KitParts.FlatRoof(r, Sand, Block, new Vector3(Inset, high, Inset), w, cz - Inset, 0.25f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(Inset, high, cz + court), w, Inset + d - cz - court, 0.25f, 0.6f, 0.2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(Inset, high, cz), cx - Inset, court, 0.25f, 0f, 0f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(cx + court, high, cz), Inset + w - cx - court, court, 0.25f, 0f, 0f);
        KitParts.Screen(r, Palm, Gypsum, new Vector3(cx, 0f, cz - 0.1f), true, court, 2.2f, 3, 2);
        KitParts.Screen(r, Palm, Gypsum, new Vector3(cx, 0f, cz + court), true, court, 2.2f, 3, 2);
        float wx = v.door == 2 ? Inset + 1.6f : Inset + w - 1.6f;
        float tower = v.tall == 1 ? 6f : 4.5f;
        KitParts.Tower(r, Block, Palm, new Vector3(wx, high, Inset + d - 1.6f), 2.4f, 2.4f, tower, TowerHead.Slats, 1.5f);
        if (v.extra == 1) KitParts.Screen(r, Palm, Bush, new Vector3(Inset + 0.4f, high + 0.25f, Inset + 0.4f), true, 3f, 1.4f, 4, 1);
        r.Block(SolidShape.Box, Block, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.85f, Inset + d));
        r.Block(SolidShape.Box, Block, new Vector3(wx - 1.2f, high, Inset + d - 2.8f), new Vector3(wx + 1.2f, high + tower, Inset + d - 0.4f));
    }

    public static void Store(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, step = 3f;
        int courses = 5;
        for (int k = 0; k < courses; k++)
        {
            float o = 0.3f + k * 2.6f;
            if (k == 0)
            {
                float hw = w - o * 2f;
                var front = new[] { new KitOpening(hw * 0.5f - 2f, 4f, 3.2f) };
                KitBuildings.Shell(r, Block, Pillar, null, o, o, hw, d - o * 2f, step, 0.8f, 0f, front);
                KitParts.FlatRoof(r, Sand, null, new Vector3(o, step, o), hw, d - o * 2f, 0.3f, 0f, 0f);
            }
            else KitBuildings.Slab(r, KitPart.Wall, Block, new Vector3(o, k * step, o), new Vector3(w - o, (k + 1) * step, d - o));
        }
        KitParts.Stair(r, Block, Pillar, new Vector3(w - 2.2f, step, 3f), 1.6f, 6f, step, step * 2f, true);
        r.Door(w * 0.5f, 4f, 3.2f, 0.3f);
        KitBuildings.Inner(r, Sand, Block, 0.3f, 0.3f, w - 0.6f, d - 0.6f, 0.8f, step);
        for (float x = 4f; x < w - 4f; x += 4.5f)
            for (float z = 6f; z < d - 3f; z += 6f)
                KitParts.Tower(r, Pillar, null, new Vector3(x, 0f, z), 0.7f, 0.7f, step, TowerHead.None, 0f);
        var crock = KitBuildings.Furniture(Id, "salt crock");
        for (float z = 4f; z < d - 3f; z += 1.2f)
        {
            r.Place(crock, 2f, z, 0f);
            r.Place(crock, w - 2f, z, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "palm table"), w * 0.5f, 3.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), w * 0.5f, d - 1.8f, 180f);
        r.Place(KitBuildings.Furniture(Id, "gypsum lantern"), w * 0.5f + 1.4f, d - 1.8f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Pyramid, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(w - 0.3f, courses * step * 1.3f, d - 0.3f));
    }

    public static void Market(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, high = 3f;
        KitParts.Floor(r, Sand, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        r.Door(x0 + w * 0.5f, 3f, high, z0);
        for (float x = x0; x <= x0 + w + 0.01f; x += w / 4f)
            for (float z = z0; z <= z0 + d + 0.01f; z += d / 4f)
            {
                if (Mathf.Abs(x - (x0 + w * 0.5f)) < 0.5f && z < z0 + 0.5f) continue;
                KitParts.Post(r, Palm, new Vector3(x, 0.08f, z), high, 0.25f);
            }
        for (float z = z0; z <= z0 + d + 0.01f; z += d / 4f) KitParts.Beam(r, Palm, new Vector3(x0, high, z), new Vector3(x0 + w, high, z), 0.18f);
        KitParts.Screen(r, null, Bush, new Vector3(x0, high + 0.1f, z0), true, w, 0.08f, 6, 1, d);
        r.Inside = true;
        var stall = KitBuildings.Furniture(Id, "pink stall");
        for (float x = x0 + 2f; x < x0 + w - 1.5f; x += 4f)
        {
            r.Place(stall, x, z0 + 2f, 180f);
            r.Place(stall, x, z0 + d - 2f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "well sweep"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Bush, new Vector3(x0, high, z0), new Vector3(x0 + w, high + 0.2f, z0 + d));
        r.Block(SolidShape.Box, Sand, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
    }

    public static void SaltingHouse(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 3.4f;
        var front = new[] { new KitOpening(w * 0.5f - 1.2f, 2.4f, 2.6f), new KitOpening(0.7f, 0.8f, 0.8f, 1.4f) };
        var side = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1.5f; z < d - 2f; z += 3f) side.Add(new KitOpening(z, 1.2f, 0.6f, 2.2f));
        KitBuildings.Shell(r, Block, Pillar, null, Inset, Inset, w, d, high, Thick, 0f, front, null, side.ToArray(), side.ToArray());
        r.Door(Inset + w * 0.5f, 2.4f, 2.6f, Inset);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(Inset, high, Inset), w, d, 0.25f, 0.5f, 0.2f);
        KitBuildings.Sign(r, Palm, Palm, Sand, new Vector3(Inset + 0.1f, 3f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.6f, 0.2f, 0.06f));
        r.sign = "a salted fish";
        KitBuildings.Inner(r, Sand, Block, Inset, Inset, w, d, Thick, high);
        var barrel = KitBuildings.Furniture(Id, "barrel");
        for (float z = 4f; z < d - 1f; z += 1.4f)
        {
            r.Place(barrel, Inset + 1f, Inset + z, 0f);
            r.Place(barrel, Inset + w - 1f, Inset + z, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "palm table"), Inset + w * 0.5f, Inset + d * 0.55f, 90f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), Inset + w * 0.5f, Inset + d - 1f, 180f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high + 0.75f, Inset + d));
    }

    public static void Kiln(KitRecipe r)
    {
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.6f;
        KitBuildings.Shell(r, Block, Pillar, null, Inset, Inset, w, d, high, Thick, 0f, new[] { new KitOpening(w * 0.5f - 0.7f, 1.4f, 2.2f) });
        r.Door(Inset + w * 0.5f, 1.4f, 2.2f, Inset);
        KitParts.Tower(r, Block, Block, new Vector3(Inset + w * 0.5f, high, Inset + d * 0.5f), w, d, w * 0.45f, TowerHead.Dome, w * 0.45f);
        KitParts.Tower(r, Pillar, null, new Vector3(Inset + w * 0.5f, high + w * 0.4f, Inset + d * 0.5f), 0.6f, 0.6f, 1.4f, TowerHead.None, 0f);
        KitBuildings.Inner(r, Sand, Block, Inset, Inset, w, d, Thick, high);
        r.Place(KitBuildings.Furniture(Id, "salt oven"), Inset + w * 0.5f, Inset + d - 1.3f, 180f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), Inset + 1.4f, Inset + d * 0.45f, 90f);
        r.Place(KitBuildings.Furniture(Id, "salt crock"), Inset + w - 0.9f, Inset + 1.4f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Block, new Vector3(Inset, 0f, Inset), new Vector3(Inset + w, high, Inset + d));
        r.Block(SolidShape.Dome, Block, new Vector3(Inset, high, Inset), new Vector3(Inset + w, high + w * 0.45f, Inset + d));
    }

    public static void Boiler(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f;
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0 + 1f, 0f, z0 + 1f), true, w - 2f, 0.9f, 0.4f, 0f, new KitOpening(1f, 0.8f, 0.6f));
        KitParts.Wall(r, Block, Pillar, null, new Vector3(x0 + 1f, 0f, z0 + d - 1.4f), true, w - 2f, 0.9f, 0.4f, 0f);
        KitParts.Tub(r, Block, new Vector3(x0 + w * 0.5f, 0.9f, z0 + d * 0.5f), Mathf.Min(w, d) - 2.4f, 0.2f);
        foreach (float x in new[] { x0, x0 + w })
            foreach (float z in new[] { z0, z0 + d })
                KitParts.Post(r, Palm, new Vector3(x, 0f, z), 3.6f, 0.2f);
        KitParts.Beam(r, Palm, new Vector3(x0, 3.6f, z0), new Vector3(x0 + w, 3.6f, z0), 0.18f);
        KitParts.Beam(r, Palm, new Vector3(x0, 3.6f, z0 + d), new Vector3(x0 + w, 3.6f, z0 + d), 0.18f);
        KitParts.Screen(r, null, Bush, new Vector3(x0, 3.7f, z0), true, w, 0.06f, 4, 1, d);
        r.Door(x0 + w * 0.5f, w - 2f, 3.5f, z0);
        r.Block(SolidShape.Box, Bush, new Vector3(x0, 3.6f, z0), new Vector3(x0 + w, 3.8f, z0 + d));
        r.Block(SolidShape.Box, Block, new Vector3(x0 + 1f, 0f, z0 + 1f), new Vector3(x0 + w - 1f, 1.1f, z0 + d - 1f));
    }

    public static void Gatehouse(KitRecipe r)
    {
        float top = GateArch(r, 0f, r.frontage, r.depth);
        r.Block(SolidShape.Box, Block, new Vector3(0.2f, 0f, 0.3f), new Vector3(r.frontage - 0.2f, top, r.depth - 0.3f));
    }

    static float GateArch(KitRecipe r, float x0, float w, float d)
    {
        float rise = (w - 1.2f) * 0.4f, roof = 2.2f + rise + 0.4f;
        KitParts.Arch(r, Block, Pillar, x0 + 0.6f, x0 + w - 0.6f, d * 0.5f, d - 0.6f, 0f, 2.2f, rise, 0.8f);
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0 + 0.2f, roof, 0.3f), w - 0.4f, d - 0.6f, 0.3f, 0.8f, 0.3f);
        return roof + 1.1f;
    }

    public static void Windcatcher(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitParts.Tower(r, Block, Palm, new Vector3(c, 0f, c), 2.6f, 2.6f, 10f, TowerHead.Slats, 2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(c - 1.4f, 10f, c - 1.4f), 2.8f, 2.8f, 0.25f, 0f, 0f);
        r.Block(SolidShape.Box, Block, new Vector3(c - 1.3f, 0f, c - 1.3f), new Vector3(c + 1.3f, 10.25f, c + 1.3f));
    }

    public static void CisternTower(KitRecipe r)
    {
        float c = r.frontage * 0.5f, z = r.depth - 2.8f, wide = 3.4f, high = 17f;
        KitBuildings.Slab(r, KitPart.Footing, Sand, new Vector3(c - 2.6f, 0f, z - 2.6f), new Vector3(c + 2.6f, 0.6f, z + 2.6f));
        KitParts.Stair(r, Block, null, new Vector3(c - 0.7f, 0f, z - 3.8f), 1.4f, 1.2f, 0f, 0.6f, true);
        KitParts.Tower(r, Block, Palm, new Vector3(c, 0.6f, z), wide, wide, high, TowerHead.Slats, 3f);
        foreach (float y in new[] { 5f, 9.5f })
            KitBuildings.Slab(r, KitPart.Wall, Pink, new Vector3(c - wide * 0.5f - 0.06f, y, z - wide * 0.5f - 0.06f), new Vector3(c + wide * 0.5f + 0.06f, y + 0.6f, z + wide * 0.5f + 0.06f));
        KitBuildings.Slab(r, KitPart.Panel, CityLooks.Opening, new Vector3(c - 0.45f, 0.6f, z - wide * 0.5f - 0.04f), new Vector3(c + 0.45f, 2.6f, z - wide * 0.5f));
        r.Door(c, 0.9f, 2f, 0.2f);
        KitParts.FlatRoof(r, Sand, null, new Vector3(c - wide * 0.5f - 0.2f, 0.6f + high, z - wide * 0.5f - 0.2f), wide + 0.4f, wide + 0.4f, 0.3f, 0f, 0f);
        r.Block(SolidShape.Box, Block, new Vector3(c - wide * 0.5f, 0f, z - wide * 0.5f), new Vector3(c + wide * 0.5f, high + 0.9f, z + wide * 0.5f));
    }

    public static void MendingSlip(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, mid = w * 0.5f;
        var needs = ShipBerth.Needs;
        float beam = needs.x + 0.4f, lift = 0.6f;
        float z0 = Mathf.Max(6f, d * 0.15f), length = Mathf.Min(d - z0 - 0.5f, Mathf.Max(needs.z + 0.4f, d * 0.7f));
        var lo = new Vector3(mid - beam * 0.5f, lift, z0);
        var hi = new Vector3(mid + beam * 0.5f, lift + needs.y + 0.1f, z0 + length);
        r.ShipOn(lo, hi);
        KitParts.Floor(r, Sand, new Vector3(lo.x - 0.6f, 0f, 0.4f), new Vector3(hi.x + 0.6f, 0.05f, d));
        foreach (float x in new[] { mid - 1.6f, mid + 1.6f }) KitParts.Plank(r, CityLooks.WornPlank, new Vector3(x - 0.15f, 0.05f, 1f), new Vector3(x + 0.15f, 0.15f, d - 0.05f));
        for (float z = z0 + 1f; z < hi.z - 0.6f; z += 3f)
            KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(mid - 0.4f, 0.15f, z), new Vector3(mid + 0.4f, lift, z + 0.6f));
        for (float z = z0 + 4f; z < hi.z - 3f; z += 5f)
            foreach (int side in new[] { -1, 1 })
            {
                float edge = side < 0 ? lo.x - 0.15f : hi.x + 0.15f;
                var foot = new Vector3(edge + side * 1.3f, 0.2f, z);
                KitBuildings.Slab(r, KitPart.Footing, Block, foot - new Vector3(0.25f, 0.2f, 0.25f), foot + new Vector3(0.25f, 0f, 0.25f));
                KitParts.Beam(r, Palm, foot, new Vector3(edge + side * 0.1f, 3.2f, z), 0.14f);
            }
        float roof = hi.y + 0.5f, left = lo.x - 1.9f, right = hi.x + 1.9f;
        int bays = Mathf.Max(3, Mathf.RoundToInt(length / 6f));
        for (int i = 0; i <= bays; i++)
        {
            float z = z0 + length * i / bays;
            KitParts.Post(r, Palm, new Vector3(left, 0f, z), roof, 0.25f);
            KitParts.Post(r, Palm, new Vector3(right, 0f, z), roof, 0.25f);
            KitParts.Beam(r, Palm, new Vector3(left, roof, z), new Vector3(right, roof, z), 0.18f);
        }
        KitParts.Beam(r, Palm, new Vector3(left, roof, z0), new Vector3(left, roof, z0 + length), 0.18f);
        KitParts.Beam(r, Palm, new Vector3(right, roof, z0), new Vector3(right, roof, z0 + length), 0.18f);
        KitParts.Screen(r, null, Bush, new Vector3(left - 0.2f, roof + 0.1f, z0), true, right - left + 0.4f, 0.06f, bays, 1, length);
        for (int k = 0; k < 5; k++)
        {
            float x = 0.6f + (k < 3 ? k * 0.4f : 0.2f + (k - 3) * 0.4f), y = k < 3 ? 0.18f : 0.5f;
            KitParts.Beam(r, Palm, new Vector3(x, y, z0 + 1f), new Vector3(x, y, z0 + 9f), 0.35f);
        }
        for (int k = 0; k < 6; k++)
        {
            float y = k * 0.12f;
            KitParts.Plank(r, k % 2 == 0 ? CityLooks.WornPlank : CityLooks.Tarred, new Vector3(right + 0.4f, y, z0 + 2f), new Vector3(w - 0.3f, y + 0.1f, z0 + 8f));
        }
        for (int k = 0; k < 3; k++)
        {
            float z = z0 + 10f + k * 1.2f;
            KitParts.Beam(r, CityLooks.Tarred, new Vector3(right + 0.4f, 0.1f, z), new Vector3(w - 0.4f, 1.4f, z + 0.4f), 0.16f);
        }
        float hut = lo.x - 0.6f;
        KitBuildings.Shell(r, Block, Pillar, null, 0.3f, 0.3f, hut - 0.3f, 4.5f, 2.6f, 0.4f, 0f, new[] { new KitOpening((hut - 0.3f) * 0.5f - 0.5f, 1f, 2f) });
        KitParts.FlatRoof(r, Sand, null, new Vector3(0.3f, 2.6f, 0.3f), hut - 0.3f, 4.5f, 0.2f, 0f, 0f);
        var capstan = new Vector3(hi.x + 1.5f, 0f, 2.5f);
        KitParts.Tub(r, Palm, capstan, 0.8f, 1f);
        KitParts.Beam(r, Palm, capstan + new Vector3(-0.9f, 0.9f, 0f), capstan + new Vector3(0.9f, 0.9f, 0f), 0.08f, false);
        KitParts.Beam(r, Palm, capstan + new Vector3(0f, 0.9f, -0.9f), capstan + new Vector3(0f, 0.9f, 0.9f), 0.08f, false);
        KitParts.Beam(r, CityLooks.Rope, capstan + new Vector3(-0.4f, 0.5f, 0.2f), new Vector3(mid + 0.3f, 0.3f, z0 - 0.1f), 0.04f);
        r.Door(mid, 4f, 3f, 0f, 0f);
        r.Block(SolidShape.Box, Bush, new Vector3(left - 0.2f, roof - 0.1f, z0), new Vector3(right + 0.2f, roof + 0.2f, z0 + length));
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 0.3f), new Vector3(hut, 2.8f, 4.8f));
    }

    public static void RowHouse(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - 0.2f, d = r.depth, porch = 1.6f, high = v.tall == 1 ? 2.8f : 2.5f;
        float door = v.DoorAt(0f, w, KitBuildings.DoorWide);
        float window = door < w * 0.5f ? w - 1.5f : 0.7f;
        var front = new[] { new KitOpening(door - KitBuildings.DoorWide * 0.5f, KitBuildings.DoorWide, KitBuildings.DoorHigh), new KitOpening(window, 0.6f, 0.5f, 1.6f) };
        KitBuildings.Shell(r, Block, null, null, 0.1f, porch, w, d - porch - 0.1f, high, 0.4f, 0f, front);
        r.Door(0.1f + door, KitBuildings.DoorWide, KitBuildings.DoorHigh, porch);
        KitParts.FlatRoof(r, Sand, null, new Vector3(0.1f, high, porch), w, d - porch - 0.1f, 0.2f, 0f, 0f);
        foreach (float x in new[] { 0.35f, w - 0.15f }) KitParts.Post(r, Palm, new Vector3(x, 0f, 0.3f), 2.2f, 0.14f);
        KitParts.Beam(r, Palm, new Vector3(0.35f, 2.2f, 0.3f), new Vector3(w - 0.15f, 2.2f, 0.3f), 0.1f);
        KitParts.Screen(r, null, Bush, new Vector3(0.2f, 2.25f, 0.2f), true, w - 0.2f, 0.05f, 2, 1, porch - 0.2f);
        r.Place(KitBuildings.Furniture(Id, "salt bench"), door < w * 0.5f ? w - 1.1f : 1.2f, porch - 0.5f, 180f, 0f);
        r.Place(KitBuildings.Furniture(Id, "salt crock"), door < w * 0.5f ? 0.1f + door + 1f : 0.1f + door - 1f, porch - 0.4f, 0f, 0f);
        if (v.extra == 1) r.Place(KitBuildings.Furniture(Id, "string bed"), 0.1f + w * 0.5f, porch + (d - porch) * 0.6f, 90f, high + 0.2f);
        r.Block(SolidShape.Box, Block, new Vector3(0.1f, 0f, porch), new Vector3(0.1f + w, high + 0.2f, d - 0.1f));
        r.Block(SolidShape.Box, Bush, new Vector3(0.2f, 2.2f, 0.2f), new Vector3(w, 2.3f, porch));
    }

    public static void SaltBarn(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, high = 6.4f, x0 = 0.9f, z0 = 1.2f, ww = w - 1.8f, dd = d - 1.5f, mid = w * 0.5f;
        var front = new[] { new KitOpening(mid - x0 - 1.2f, 2.4f, 2.6f), new KitOpening(mid - x0 - 0.8f, 1.6f, 1.6f, 3.6f) };
        var side = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1.5f; z < dd - 2.5f; z += 3f) side.Add(new KitOpening(z, 0.5f, 0.3f, 5.6f));
        KitBuildings.Shell(r, Block, Pillar, Pillar, x0, z0, ww, dd, high, 0.6f, 0.6f, front, null, side.ToArray(), side.ToArray());
        KitParts.FlatRoof(r, Sand, Block, new Vector3(x0, high, z0), ww, dd, 0.3f, 0.4f, 0.25f);
        r.Door(mid, 2.4f, 2.6f, z0);
        for (float z = z0 + 1.5f; z < z0 + dd - 1f; z += Mathf.Max(3f, dd / 4f))
        {
            KitParts.Tower(r, Pillar, null, new Vector3(0.6f, 0f, z), 0.6f, 0.9f, high - 1f, TowerHead.None, 0f);
            KitParts.Tower(r, Pillar, null, new Vector3(w - 0.6f, 0f, z), 0.6f, 0.9f, high - 1f, TowerHead.None, 0f);
        }
        KitParts.Beam(r, Palm, new Vector3(mid, 5.8f, z0 + 0.8f), new Vector3(mid, 5.8f, 0.3f), 0.2f, false);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(mid, 5.7f, 0.45f), new Vector3(mid, 3.2f, 0.45f), 0.03f);
        KitParts.Tub(r, Bush, new Vector3(mid, 2.6f, 0.55f), 0.5f, 0.6f);
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, z0), new Vector3(w - 0.3f, high + 0.7f, z0 + dd));
    }

    public static void BurialGround(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, mid = w * 0.5f, wall = 1.2f, gate = 6f, gateDeep = 4f;
        float g0 = mid - gate * 0.5f;
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.3f, 0f, 1.6f), true, g0 - 0.3f, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(g0 + gate, 0f, 1.6f), true, w - 0.3f - g0 - gate, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, Pillar, null, new Vector3(0.3f, 0f, d - 0.7f), true, w - 0.6f, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(0.3f, 0f, 2f), false, d - 2.7f, wall, 0.4f, 0f);
        KitParts.Wall(r, Block, null, null, new Vector3(w - 0.7f, 0f, 2f), false, d - 2.7f, wall, 0.4f, 0f);
        float top = GateArch(r, g0, gate, gateDeep);
        r.Door(mid, gate - 2.4f, 2.2f, 0.3f, 0f);
        float pc = d * 0.55f, half = Mathf.Min(w, d) * 0.14f;
        KitBuildings.Slab(r, KitPart.Floor, Block, new Vector3(mid - half, 0f, pc - half), new Vector3(mid + half, 0.5f, pc + half));
        KitParts.Stair(r, Block, null, new Vector3(mid - 0.8f, 0f, pc - half - 0.9f), 1.6f, 0.9f, 0f, 0.5f, true);
        r.Place(KitBuildings.Furniture(Id, "brine trough"), mid, pc + 0.4f, 0f, 0.5f);
        r.Begin(KitPart.Floor, Sand);
        r.Box(Sand, new Vector3(mid - 0.6f, 0.5f, pc - 0.6f), new Vector3(mid + 0.6f, 0.58f, pc - 0.2f));
        for (float x = 2f; x < w - 2.4f; x += 2f)
        {
            if (Mathf.Abs(x + 0.45f - mid) < 1.8f) continue;
            for (float z = gateDeep + 1.6f; z < d - 3.2f; z += 3.2f)
            {
                if (Mathf.Abs(x + 0.45f - mid) < half + 1f && Mathf.Abs(z + 1.1f - pc) < half + 1.6f) continue;
                KitBuildings.Slab(r, KitPart.Footing, Block, new Vector3(x, 0f, z), new Vector3(x + 0.9f, 0.4f, z + 2.2f));
                KitBuildings.Slab(r, KitPart.Panel, Pillar, new Vector3(x + 0.25f, 0f, z + 2.2f), new Vector3(x + 0.65f, 1.1f, z + 2.45f));
            }
        }
        foreach (var at in new[] { new Vector3(1.4f, 0f, d - 1.6f), new Vector3(w - 1.4f, 0f, d - 1.6f), new Vector3(1.4f, 0f, 3.2f), new Vector3(w - 1.4f, 0f, 3.2f) })
        {
            KitParts.Post(r, Palm, at, 5.5f, 0.3f);
            r.Begin(KitPart.Panel, Bush);
            r.Add(SolidShape.Dome, Bush, at + new Vector3(0f, 5.6f, 0f), new Vector3(2.2f, 0.9f, 2.2f), Quaternion.identity);
        }
        r.Block(SolidShape.Box, Block, new Vector3(0.3f, 0f, 1.6f), new Vector3(w - 0.3f, wall, d - 0.3f));
        r.Block(SolidShape.Box, Block, new Vector3(g0 + 0.2f, 0f, 0.3f), new Vector3(g0 + gate - 0.2f, top, gateDeep - 0.3f));
    }

    public static void FishLanding(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, deck = 0.6f, x0 = 0.4f, x1 = w - 0.4f, z0 = 1f;
        KitParts.Stair(r, Palm, null, new Vector3(w * 0.5f - 1f, 0f, 0f), 2f, z0, 0f, deck, true);
        for (float z = z0 + 0.3f; z < d - 0.2f; z += 2.5f)
            foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f })
                KitParts.Post(r, Palm, new Vector3(x, 0f, z), deck - 0.06f, 0.2f);
        KitParts.Decking(r, Palm, new Vector3(x0, deck - 0.06f, z0), x1 - x0, d - z0 - 0.2f, 0.06f, 0.45f, true);
        r.floor = deck;
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f }) KitParts.Post(r, Palm, new Vector3(x, 0f, d - 0.4f), deck + 1.4f, 0.24f);
        KitBuildings.Legs(r, Palm, x0 + 0.3f, z0 + 2.2f, x0 + 0.3f + 0.7f, z0 + 2.2f + 1.6f, deck + 0.85f, 0.08f);
        KitParts.Plank(r, CityLooks.WornPlank, new Vector3(x0 + 0.2f, deck + 0.85f, z0 + 2.1f), new Vector3(x0 + 1.1f, deck + 0.92f, z0 + 3.9f));
        r.Place(KitBuildings.Furniture(Id, "brine trough"), x1 - 0.4f, z0 + 3f, 90f);
        float rz = d * 0.65f;
        foreach (float x in new[] { x0 + 0.3f, x1 - 0.3f }) KitParts.Post(r, Palm, new Vector3(x, deck, rz), 2f, 0.12f);
        KitParts.Beam(r, Palm, new Vector3(x0 + 0.3f, deck + 1.95f, rz), new Vector3(x1 - 0.3f, deck + 1.95f, rz), 0.07f);
        r.Begin(KitPart.Panel, Sand);
        for (float x = x0 + 0.7f; x < x1 - 0.5f; x += 0.45f)
            r.Add(SolidShape.Prism, Sand, new Vector3(x, deck + 1.6f, rz), new Vector3(0.18f, 0.55f, 0.05f), Quaternion.identity);
        foreach (float x in new[] { x0 + 0.2f, x1 - 0.2f })
            foreach (float z in new[] { z0 + 1.5f, z0 + 4.5f })
                KitParts.Post(r, Palm, new Vector3(x, deck, z), 2.3f, 0.12f);
        KitParts.Screen(r, null, Bush, new Vector3(x0, deck + 2.3f, z0 + 1.3f), true, x1 - x0, 0.05f, 2, 1, 3.4f);
        KitParts.Tub(r, Bush, new Vector3(w * 0.5f + 0.5f, deck, d - 1.6f), 0.6f, 0.5f);
        r.Door(w * 0.5f, 2f, 2.2f, 0f, 0f);
        r.Block(SolidShape.Box, Palm, new Vector3(x0, 0f, z0), new Vector3(x1, deck, d - 0.2f));
        r.Block(SolidShape.Box, Bush, new Vector3(x0, deck + 2.3f, z0 + 1.3f), new Vector3(x1, deck + 2.4f, z0 + 4.7f));
    }

    public static void Workshop(KitRecipe r) => KitWorkshop.Make(r, new WorkshopOf { wall = Block, corner = Pillar, plinth = null, roof = Sand, frame = Palm, bench = Palm, stock = Bush, trade = Pink, kind = WorkshopRoof.Flat, high = 3.2f, awning = 2.2f, tradeShape = SolidShape.Round, tradeSize = new Vector3(1.2f, 0.9f, 1.2f) });
}
