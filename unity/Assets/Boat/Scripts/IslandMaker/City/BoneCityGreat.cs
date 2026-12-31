using UnityEngine;
using static BoneCityParts;
using static BoneCityWalls;
using static BoneKit;

// The bone city's great and common places: the rib hall under its paired ribs, the market in a rib bay, and the bone garden of rib graves round a skull behind its jaw gate.
public static class BoneCityGreat
{
    public static void Hall(KitRecipe r)
    {
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, rise = 17f;
        float pair = Mathf.Lerp(0.7f, 1f, Seeded.Unit(r.seed, HallGrowth));
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.1f, z0 + d));
        r.floor = 0.1f;
        float last = z0 + 1f;
        for (float z = z0 + 1f; z < z0 + d; z += 5f)
        {
            last = z;
            r.Begin(KitPart.Footing, Vertebra);
            foreach (float x in new[] { x0 + 0.65f, x0 + w - 0.65f })
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.5f, z), new Vector3(1.3f, 1f, pair + 1f), Quaternion.Euler(0f, z * 23f, 0f));
            foreach (float s in new[] { -0.5f, 0.5f })
                KitParts.Arch(r, Rib, null, x0 + 0.6f, x0 + w - 0.6f, z + s * pair, HallRibDeep, 1f, 0f, rise, HallRib);
        }
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int k = 0;
        for (float z = z0 + 1f; z < last + 0.1f; z += 1.25f, k++)
        {
            float size = 0.9f + 0.25f * Seeded.Unit(r.seed, HallGrowth + 1 + k);
            r.Add(SolidShape.Round, Vertebra, new Vector3(x0 + w * 0.5f, rise + 1.2f + size * 0.35f, z), new Vector3(size, size * 0.7f, 0.95f), Quaternion.Euler(0f, 0f, k % 2 == 0 ? 0f : 90f));
        }
        r.Bones = BoneForm.Fitted;
        float half = w * 0.5f - 1.1f, back = last + pair * 0.5f + 0.35f;
        GablePlates(r, x0 + w * 0.5f, half, back, 1f, rise - 0.6f, true, HallMatBehind);
        r.Door(x0 + w * 0.5f, w - 4f, 8f, z0);
        float hb = KitRecipe.Body + 0.05f;
        r.Room(new Vector3(x0 + HallFeet + hb, r.floor, z0 + 0.4f + hb), new Vector3(x0 + w - HallFeet - hb, r.floor + KitRecipe.HeadRoom, back - 0.4f - hb), false);
        r.Threshold(new Vector3(x0 + w * 0.5f - 1.5f, r.floor, z0 - ThresholdOut), new Vector3(x0 + w * 0.5f + 1.5f, r.floor + KitRecipe.HeadRoom, z0 + 0.45f + hb), z0);
        r.Inside = true;
        var bench = KitBuildings.Furniture(Id, "jawbone bench");
        for (float z = z0 + 8f; z < z0 + d - 8f; z += 3f)
        {
            r.Place(bench, x0 + w * 0.5f - 3.5f, z, 0f);
            r.Place(bench, x0 + w * 0.5f + 3.5f, z, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "try-pot hearth"), x0 + w * 0.5f, z0 + d - 4f, 0f);
        var lamp = KitBuildings.Furniture(Id, "oil lamp");
        for (float z = z0 + 6f; z < z0 + d - 3f; z += 5f)
        {
            r.Place(lamp, x0 + 2f, z, 0f);
            r.Place(lamp, x0 + w - 2f, z, 0f);
        }
        r.Inside = false;
        r.Block(SolidShape.Prism, Rib, new Vector3(x0, 0f, z0), new Vector3(x0 + w, rise + 1f, z0 + d));
    }

    const int HallGrowth = 99;
    public const float HallRib = 0.9f, HallRibDeep = 0.75f;
    const float HallMatBehind = 0.3f, HallFeet = 2.1f;

    public static void Market(KitRecipe r)
    {
        var v = r.variant;
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f;
        float bay = Mathf.Lerp(2.2f, 3f, Seeded.Unit(r.seed, MarketGrowth)), rise = Mathf.Lerp(2.7f, 3.1f, Seeded.Unit(r.seed, MarketGrowth + 1));
        float gapAt = Seeded.Unit(r.seed, MarketGrowth + 2), shortBy = Mathf.Lerp(0f, 4f, Seeded.Unit(r.seed, MarketGrowth + 3));
        bool shortLeft = Seeded.Unit(r.seed, MarketGrowth + 4) < 0.5f;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        r.Door(x0 + w * 0.5f, 4f, 3f, z0);
        float rowDeep = MarketRowDeep;
        var stall = KitBuildings.Furniture(Id, "kelp stall");
        for (int row = 0; row < 2; row++)
        {
            float zLo = row == 0 ? z0 + 0.6f : z0 + d - 0.6f - rowDeep, zHi = zLo + rowDeep;
            float from = x0 + 0.6f, to = x0 + w - 0.6f;
            if (row == 0) { if (shortLeft) from += shortBy; else to -= shortBy; }
            float gapMid = Mathf.Lerp(from + 3f, to - 3f, gapAt), gapHalf = row == 1 ? MarketAisle * 0.5f : 0f;
            foreach (var (a, b) in new[] { (from, gapMid - gapHalf), (gapMid + gapHalf, to) })
            {
                if (b - a < bay) continue;
                MarketRow(r, a, b, zLo, zHi, bay, rise, v.age);
                for (float x = a + 1.4f; x < b - 1f; x += 3.2f) r.Place(stall, x, (zLo + zHi) * 0.5f, row == 0 ? 180f : 0f);
            }
        }
        float aisle0 = z0 + 0.6f + rowDeep + MarketHang + KitRecipe.Body, aisle1 = z0 + d - 0.6f - rowDeep - MarketHang - KitRecipe.Body;
        r.Room(new Vector3(x0 + 0.6f, r.floor, aisle0), new Vector3(x0 + w - 0.6f, r.floor + KitRecipe.HeadRoom, aisle1), false);
        float endX = shortLeft ? x0 + w - 0.6f : x0 + 0.6f;
        r.Threshold(new Vector3(endX - 1.2f, r.floor, aisle0), new Vector3(endX + 1.2f, r.floor + KitRecipe.HeadRoom, aisle1));
        r.Inside = true;
        r.Place(KitBuildings.Furniture(Id, "bone bollard"), shortLeft ? x0 + 0.8f : x0 + w - 0.8f, z0 + d * 0.5f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Box, Kelp, new Vector3(x0, 1.8f, z0), new Vector3(x0 + w, rise + 0.4f, z0 + d));
        r.Block(SolidShape.Box, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
    }

    static void MarketRow(KitRecipe r, float from, float to, float zLo, float zHi, float bay, float rise, int age)
    {
        int arches = Mathf.Max(2, Mathf.RoundToInt((to - from) / bay) + 1);
        float step = (to - from) / (arches - 1), foot = 0.3f;
        for (int i = 0; i < arches; i++)
        {
            float x = from + step * i;
            r.Bones = BoneForm.AlongY;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.25f, 0f, zLo - 0.25f), new Vector3(x + 0.25f, foot, zLo + 0.25f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.25f, 0f, zHi - 0.25f), new Vector3(x + 0.25f, foot, zHi + 0.25f));
            r.Bones = BoneForm.Fitted;
            KitParts.Arch(r, Rib, null, zLo, zHi, x, MarketRib, foot, 0f, rise - foot, MarketRib, false, MarketArchSegments);
        }
        float eave = MarketEave, half = LegsReach((zHi - zLo) * 0.5f, foot, rise, eave - FringeLong), mid = (zLo + zHi) * 0.5f;
        MarketThatch(r, from - MarketVerge, to + MarketVerge, mid, half, eave, rise - eave + 0.1f, 1 + age % 3);
        r.Begin(KitPart.Panel, Kelp);
        foreach (float side in new[] { -1f, 1f }) MarketFringe(r, from - MarketVerge, to + MarketVerge, mid, side, half, eave);
    }

    static float LegsReach(float half, float foot, float rise, float y)
    {
        float turn = Mathf.PI * 0.5f * (1f + KitParts.ArchCross) / MarketArchSegments, bend = foot + (rise - foot) * Mathf.Sin(turn);
        return half * Mathf.Lerp(1f, Mathf.Cos(turn), (y - foot) / (bend - foot)) + MarketRib * 0.5f + LegsClear;
    }

    static void MarketThatch(KitRecipe r, float from, float to, float mid, float half, float eave, float hump, int courses)
    {
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(from, eave, mid - half), to - from, half * 2f, hump, false, 1f, 3);
        r.Begin(KitPart.ShingleRoof, Kelp);
        for (int k = 0; k < courses; k++)
            foreach (float side in new[] { -1f, 1f })
            {
                float u = (k + 0.6f) / (courses + 0.6f), y = eave + hump * Mathf.Sin(u * Mathf.PI * 0.5f) + KitParts.RoofThick + 0.04f;
                float slope = Mathf.Atan2(hump * Mathf.PI * 0.5f * Mathf.Cos(u * Mathf.PI * 0.5f), half) * Mathf.Rad2Deg;
                r.Add(SolidShape.Box, Kelp, new Vector3((from + to) * 0.5f, y, mid + side * half * (1f - u)), new Vector3(to - from + 0.1f, 0.1f, 0.3f), Quaternion.Euler(side * slope, 0f, 0f));
            }
    }

    static void MarketFringe(KitRecipe r, float from, float to, float mid, float side, float half, float eave)
    {
        float inner = mid + side * (half - 0.04f), outer = mid + side * (half + 0.03f);
        r.Box(Kelp, new Vector3(from, eave - FringeWhole, Mathf.Min(inner, outer)), new Vector3(to, eave + 0.05f, Mathf.Max(inner, outer)));
        int strips = Mathf.Max(1, Mathf.RoundToInt((to - from) / FringeEach));
        float each = (to - from) / strips;
        for (int k = 0; k < strips; k++)
        {
            float hang = (k % 3) switch { 0 => FringeLong, 1 => 0.35f, _ => 0.45f };
            r.Add(SolidShape.Box, Kelp, new Vector3(from + (k + 0.5f) * each, eave + 0.02f - hang * 0.5f, outer), new Vector3(each * 0.81f, hang, 0.03f), Quaternion.identity);
        }
    }

    const int MarketGrowth = 130, MarketArchSegments = 3;
    const float MarketRowDeep = 3.4f, MarketAisle = 2.4f, MarketEave = 2f, MarketHang = 0.32f, MarketRib = 0.16f, MarketVerge = 0.3f, LegsClear = 0.02f, FringeLong = 0.55f, FringeWhole = 0.2f, FringeEach = 0.42f;

    public static void BoneGarden(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, edge = 0.5f, gate = 1.6f;
        float turn = (Seeded.Unit(r.seed, GardenGrowth) - 0.5f) * 16f, tall = Mathf.Lerp(4.8f, 5.8f, Seeded.Unit(r.seed, GardenGrowth + 1));
        r.Place(KitBuildings.Furniture(Id, "jaw gate"), cx, 0.35f, 0f, 0f);
        r.Door(cx, 2f, 3f, 0.35f, 0f);
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int n = 0;
        void Ring(float x, float z)
        {
            float size = GardenRing * (0.85f + 0.3f * Seeded.Unit(r.seed, GardenGrowth + 10 + n));
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, size * 0.3f, z), new Vector3(size, size * 0.6f, size), Quaternion.identity);
            if (Seeded.Unit(r.seed, GardenGrowth + 300 + n) < GardenStacked)
            {
                float upper = size * (0.7f + 0.2f * Seeded.Unit(r.seed, GardenGrowth + 400 + n));
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, size * 0.6f + upper * 0.3f, z), new Vector3(upper, upper * 0.6f, upper), Quaternion.Euler(0f, n * 41f, 0f));
            }
            n++;
        }
        for (float x = edge; x < w - edge + 0.01f; x += GardenStep)
        {
            if (x + 0.4f < cx - gate || x - 0.4f > cx + gate) Ring(x, 0.55f);
            Ring(x, d - 0.55f);
        }
        for (float z = edge + GardenStep; z < d - edge - 0.3f; z += GardenStep)
        {
            Ring(0.55f, z);
            Ring(w - 0.55f, z);
        }
        SkullAndGraves(r, w, d, cx, turn, tall);
    }

    static void SkullAndGraves(KitRecipe r, float w, float d, float cx, float turn, float tall)
    {
        r.Bones = BoneForm.Fitted;
        float skullZ = d * 0.68f, sw = Mathf.Min(6f, w * 0.26f), sd = sw * 0.75f;
        KitParts.Floor(r, Shingle, new Vector3(cx - 1f, 0f, 0.7f), new Vector3(cx + 1f, 0.04f, skullZ - sd * 0.5f));
        KitParts.RoundFloor(r, Shingle, new Vector3(cx, 0f, skullZ), sw * 0.85f, 0.04f);
        var q = Quaternion.Euler(0f, turn, 0f);
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Dome, Vertebra, new Vector3(cx, 0.9f, skullZ + sd * 0.1f), new Vector3(sw, 1.8f, sd * 0.8f), q);
        r.Add(SolidShape.Pyramid, Vertebra, new Vector3(cx, 0.35f, skullZ) + q * new Vector3(0f, 0f, -sd * 0.7f), new Vector3(sw * 0.45f, sd * 0.9f, 0.7f), q * Quaternion.Euler(-90f, 0f, 0f));
        foreach (float s in new[] { -1f, 1f })
            KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(cx + s * sw * 0.32f - 0.25f, 0.55f, skullZ - sd * 0.32f), new Vector3(cx + s * sw * 0.32f + 0.25f, 0.95f, skullZ - sd * 0.28f));
        foreach (float s in new[] { -1f, 1f })
        {
            var foot = new Vector3(cx + s * (sw * 0.5f + 1.2f), 0f, skullZ);
            var bend = foot + new Vector3(-s * 0.15f, tall * 0.62f, 0f);
            var tip = foot + new Vector3(-s * (1f + sw * 0.2f), tall * 0.92f, 0f);
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, foot - new Vector3(0.35f, 0f, 0.35f), foot + new Vector3(0.35f, 0.4f, 0.35f));
            KitParts.Beam(r, Rib, foot + Vector3.up * 0.3f, bend, 0.38f);
            KitParts.Beam(r, Rib, bend, tip, 0.3f);
        }
        float gx0 = 1.6f, gx1 = cx - 2f, gz0 = 2.6f, gz1 = d - 2f;
        int cols = Mathf.Max(2, Mathf.FloorToInt((gx1 - gx0) / 2.2f)), rows = Mathf.Max(2, Mathf.FloorToInt((gz1 - gz0) / 3.2f));
        int g = 0;
        for (int i = 0; i < cols; i++)
            for (int j = 0; j < rows; j++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float gx = gx0 + (gx1 - gx0) * (i + 0.5f) / cols, gz = gz0 + (gz1 - gz0) * (j + 0.5f) / rows;
                    float x = s < 0 ? gx : w - gx;
                    if (Mathf.Abs(gz - skullZ) < sd * 0.5f + 1.2f && Mathf.Abs(x - cx) < sw * 0.5f + 3.2f) continue;
                    float age = Seeded.Unit(r.seed, GardenGrowth + 500 + g);
                    KitParts.Footing(r, Shingle, new Vector3(x, 0f, gz), 0.35f, 0.3f, r.seed + g++, 5);
                    KitParts.Arch(r, Rib, null, x - 0.55f, x + 0.55f, gz - 0.7f, 0.12f, 0f, 0f, Mathf.Lerp(1.1f, 1.9f, age), 0.11f, true, GraveSegments);
                }
        r.Block(SolidShape.Box, Shingle, new Vector3(0.1f, 0f, 0.1f), new Vector3(w - 0.1f, 0.45f, d - 0.1f));
        r.Block(SolidShape.Dome, Vertebra, new Vector3(cx - sw * 0.5f, 0f, skullZ - sd * 0.5f), new Vector3(cx + sw * 0.5f, 1.8f, skullZ + sd * 0.5f));
        r.Shut("the keepers' ground in the open, walked into under its jaw gate, with no roof");
    }

    const int GardenGrowth = 105;
    const float GardenRing = 0.8f, GardenStep = 1.15f, GardenStacked = 0.55f;
    const int GraveSegments = 3;
}
