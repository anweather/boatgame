using UnityEngine;
using static BoneCityParts;
using static BoneCityWalls;
using static BoneKit;

// The bone city's shops and its inn: the bone carver's awninged yard, the oil seller's vault with its pots, the baleen maker's tall vertebra house, the fishmonger's open awning, and the long inn of four arches round its hearth.
public static class BoneCityShops
{
    public static void BoneCarver(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, CarverGrowth), other = Seeded.Unit(r.seed, CarverGrowth + 1);
        bool leanLeft = Seeded.Unit(r.seed, CarverGrowth + 2) < 0.5f;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset;
        float yard = Mathf.Min(Mathf.Lerp(3f, 3.6f, grown), d * 0.42f), zb = z0 + yard, awning = 2.3f, rise = Mathf.Lerp(CarverLowest, CarverHighest, other);
        float hw = w - 0.5f, hx = x0 + 0.25f, mid = x0 + w * 0.5f;
        foreach (float x in new[] { x0 + 0.1f, x0 + w - 0.1f })
            foreach (float z in new[] { z0 + 0.25f, zb - 0.2f })
                KitParts.Post(r, Rib, new Vector3(x, 0f, z), awning, 0.16f);
        KelpAwning(r, x0, x0 + w, z0 + 0.1f, zb - 0.1f, awning);
        r.Begin(KitPart.Footing, Vertebra);
        foreach (var (a, b) in new[] { (x0 + 0.3f, mid - 0.8f), (mid + 0.8f, x0 + w - 0.3f) })
            for (float x = a + 0.2f; x < b; x += 0.45f)
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.17f, z0 + 0.2f), new Vector3(0.42f, 0.34f, 0.4f), Quaternion.Euler(0f, x * 40f, 0f));
        Hump(r, hx, zb, hw, z0 + d - zb, rise, 3, mid, 0f, CarverUnderKelp, true);
        float cb = KitRecipe.Body + 0.05f;
        InnerFloor(r, x0 + 0.3f, z0 + 0.45f, x0 + w - 0.3f, zb - 0.1f);
        r.Room(new Vector3(x0 + 0.4f + cb, FloorTop, z0 + 0.45f + cb), new Vector3(x0 + w - 0.4f - cb, FloorTop + KitRecipe.HeadRoom, zb - 0.3f - cb), false);
        r.Threshold(new Vector3(mid - 0.55f, FloorTop, z0 - ThresholdOut), new Vector3(mid + 0.55f, FloorTop + KitRecipe.HeadRoom, z0 + 0.5f + cb), z0);
        KelpCourses(r, hx + 0.05f, hw - 0.1f, zb + EndArchIn + 0.05f, z0 + d - zb - EndArchIn * 2f - 0.1f, rise + 0.2f, 2 + v.age % 2, v.age == 3);
        float leanX = leanLeft ? hx - 0.05f : hx + hw + 0.05f, out1 = leanLeft ? -1f : 1f;
        int leaning = 3 + Mathf.FloorToInt(other * 2.999f);
        for (int k = 0; k < leaning; k++)
        {
            float z = zb + 0.9f + k * 0.42f;
            KitParts.Beam(r, Rib, new Vector3(leanX + out1 * 0.4f, 0f, z), new Vector3(leanX + out1 * 0.05f, 1.9f + 0.15f * (k % 2), z + 0.15f), 0.09f);
        }
        KitBuildings.Sign(r, Rib, Rib, Rib, new Vector3(x0 + 0.1f, 2.2f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.12f, 0.6f, 0.06f));
        r.sign = "a carved rib";
        r.Door(mid, 1.4f, 2.2f, z0);
        KitBuildings.Inner(r, Sand, null, x0, z0, w, d, 0.1f, 0f);
        float benchX = mid + (leanLeft ? 0.6f : -0.6f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), benchX, z0 + yard * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), benchX, z0 + yard * 0.55f + 0.9f, 0f);
        KitParts.Beam(r, Rib, new Vector3(benchX - 0.5f, 0.86f, z0 + yard * 0.55f - 0.1f), new Vector3(benchX + 0.45f, 0.9f, z0 + yard * 0.55f + 0.15f), 0.08f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), mid, z0 + d - 0.75f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + w - 0.9f, zb - 0.4f, 270f);
        r.Inside = false;
        r.Block(SolidShape.Box, Kelp, new Vector3(x0, awning - 0.1f, z0), new Vector3(x0 + w, awning + 0.3f, zb));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0, 0f, zb), new Vector3(x0 + w, rise + 0.2f, z0 + d));
    }

    const int CarverGrowth = 97;
    const float CarverLowest = 2.8f, CarverHighest = 3.1f, CarverUnderKelp = 0.2f;

    public static void OilSeller(KitRecipe r)
    {
        var v = r.variant;
        bool leftBay = Seeded.Unit(r.seed, SellerGrowth) < 0.5f;
        float grown = Seeded.Unit(r.seed, SellerGrowth + 1), pots = Seeded.Unit(r.seed, SellerGrowth + 2);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, bay = 1.1f, ws = w - bay, high = 2.6f, thick = 0.5f;
        float x0 = leftBay ? Inset + bay : Inset, z0 = Inset, bx = leftBay ? Inset : x0 + ws, out1 = leftBay ? -1f : 1f;
        float door = ws * Mathf.Lerp(0.4f, 0.6f, grown);
        var opening = new KitOpening(door - 0.55f, 1.1f, 2.1f);
        var slit = new KitOpening(d * 0.5f - 0.4f, 0.8f, 0.6f, 1.4f);
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, x0, z0, ws, d, high, thick, 0f, new[] { opening }, null, leftBay ? null : new[] { slit }, leftBay ? new[] { slit } : null);
        r.Bones = BoneForm.Fitted;
        DrumFace(r, new Vector3(x0, 0f, z0), true, ws, high, -1f, r.seed, new Vector4(opening.at, opening.at + opening.wide, 0f, 2.1f));
        CoursedFace(r, new Vector3(x0, 0f, z0 + d), true, ws, high, 1f, r.seed + 1, StoreBlock);
        CoursedFace(r, new Vector3(leftBay ? x0 + ws : x0, 0f, z0), false, d, high, leftBay ? 1f : -1f, r.seed + 2, StoreBlock, new Vector4(thick + slit.at, thick + slit.at + slit.wide, slit.sill, slit.sill + slit.high));
        float dx = x0 + door;
        OilSellersDoor(r, d, ws, high, x0, z0, dx);
        BoneWalled(r, x0, z0, ws, d, high, r.seed, x0 + door, 0.75f);
        float postX = bx + (leftBay ? 0.15f : bay - 0.15f), wallX = leftBay ? x0 : x0 + ws;
        LeanTo(r, d, bay, z0, out1, postX, wallX);
        int potCount = Mathf.FloorToInt((d - 0.8f) / 0.85f * Mathf.Lerp(0.6f, 1f, pots));
        for (int k = 0; k < potCount; k++)
            KitParts.Tub(r, Vertebra, new Vector3(bx + bay * 0.5f, 0f, z0 + 0.8f + k * 0.85f), 0.7f, 0.75f + 0.1f * ((k + v.age) % 2));
        r.Door(dx, 1.1f, 2.1f, z0);
        WalledRoom(r, x0, z0, x0 + ws, z0 + d, thick + 0.05f);
        EnterBy(r, dx, z0, 1.1f, 2.1f, z0 + thick + 0.05f + KitRecipe.Body + 0.05f);
        KitBuildings.Sign(r, Rib, Rib, Vertebra, new Vector3(door < ws * 0.5f ? x0 + ws - 1.3f : x0 + 0.1f, 2.3f, 0.15f), 1f, SolidShape.Dome, new Vector3(0.3f, 0.25f, 0.3f));
        OilSellersRoom(r, d, ws, high, thick, x0, z0);
        r.Block(SolidShape.Box, Kelp, new Vector3(bx, 0f, z0), new Vector3(bx + bay, 2.3f, z0 + d));
    }

    static void OilSellersDoor(KitRecipe r, float d, float ws, float high, float x0, float z0, float dx)
    {
        KitParts.Post(r, Rib, new Vector3(dx - 0.62f, 0f, z0 - 0.05f), 2.1f, 0.14f);
        KitParts.Post(r, Rib, new Vector3(dx + 0.62f, 0f, z0 - 0.05f), 2.1f, 0.14f);
        r.Begin(KitPart.Beam, Rib);
        r.Add(SolidShape.Pyramid, Rib, new Vector3(dx, 2.22f, z0 - 0.05f), new Vector3(1.6f, 0.26f, 0.2f), Quaternion.identity);
        r.Begin(KitPart.Plank, Rib);
        int across = 2, along = Mathf.Max(3, Mathf.RoundToInt(d / 1.5f));
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
            {
                float cx = x0 + ws * (i + 0.5f) / across, cz = z0 + d * (j + 0.5f) / along;
                r.Add(SolidShape.Pyramid, Rib, new Vector3(cx, high + 0.07f + (i + j) % 2 * 0.04f, cz), new Vector3(ws / across + 0.2f, 0.12f, d / along + 0.25f), Quaternion.Euler(0f, (i + j) % 2 == 0 ? 0f : 180f, 0f));
            }
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int p = 0;
        for (float x = x0 + 0.25f; x < x0 + ws - 0.1f; x += SellerParapet)
            foreach (float z in new[] { z0 + 0.2f, z0 + d - 0.2f })
                ParapetDrum(r, new Vector3(x, high, z), r.seed + p++);
        for (float z = z0 + 0.2f + SellerParapet; z < z0 + d - 0.3f; z += SellerParapet)
            foreach (float x in new[] { x0 + 0.2f, x0 + ws - 0.2f })
                ParapetDrum(r, new Vector3(x, high, z), r.seed + p++);
        r.Bones = BoneForm.Fitted;
    }

    static void LeanTo(KitRecipe r, float d, float bay, float z0, float out1, float postX, float wallX)
    {
        foreach (float z in new[] { z0 + 0.25f, z0 + d - 0.25f })
            KitParts.Beam(r, Rib, new Vector3(postX + out1 * 0.1f, 0f, z), new Vector3(postX, 1.75f, z), 0.13f);
        int strips = Mathf.CeilToInt(d / 0.6f);
        r.Begin(KitPart.ShingleRoof, Kelp);
        float fall = 2.3f - 1.7f, slope = Mathf.Atan2(fall, bay) * Mathf.Rad2Deg, len = Mathf.Sqrt(bay * bay + fall * fall) + 0.25f;
        for (int k = 0; k < strips; k++)
        {
            float z = z0 + (k + 0.5f) * d / strips;
            r.Add(SolidShape.Box, Kelp, new Vector3((wallX + postX) * 0.5f + out1 * 0.1f, 2f + 0.03f * (k % 2), z), new Vector3(len, 0.07f, d / strips + 0.12f), Quaternion.Euler(0f, 0f, -out1 * slope));
        }
        r.Begin(KitPart.Panel, Kelp);
        for (float z = z0 + 0.1f; z < z0 + d - 0.1f; z += 0.26f)
        {
            float hang = (Mathf.RoundToInt((z - z0) / 0.26f) % 3) switch { 0 => 0.4f, 1 => 0.26f, _ => 0.33f };
            r.Add(SolidShape.Box, Kelp, new Vector3(postX + out1 * 0.22f, 1.72f - hang * 0.5f, z), new Vector3(0.02f, hang, 0.12f), Quaternion.identity);
        }
    }

    static void OilSellersRoom(KitRecipe r, float d, float ws, float high, float thick, float x0, float z0)
    {
        r.sign = "a lamp";
        KitBuildings.Inner(r, Shingle, Vertebra, x0, z0, ws, d, thick, high);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), x0 + ws * 0.5f, z0 + 2.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + ws * 0.5f, z0 + 3.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + ws * 0.5f, z0 + d - thick - 0.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), x0 + thick + 0.5f, z0 + d - thick - 0.9f, 90f);
        KitParts.Tub(r, Vertebra, new Vector3(x0 + ws - thick - 0.4f, r.floor, z0 + d - thick - 0.5f), 0.6f, 0.7f);
        KitParts.Tub(r, Vertebra, new Vector3(x0 + ws - thick - 0.4f, r.floor, z0 + d - thick - 1.2f), 0.6f, 0.7f);
        r.Inside = false;
        r.Block(SolidShape.Box, Vertebra, new Vector3(x0, 0f, z0), new Vector3(x0 + ws, high + 0.45f, z0 + d));
    }

    const int SellerGrowth = 96;
    const float SellerParapet = 0.68f;

    public static void BaleenMaker(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, MakerGrowth), other = Seeded.Unit(r.seed, MakerGrowth + 1);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset, eave = 2.6f, thick = 0.4f, rise = Mathf.Lerp(3.2f, 3.6f, grown);
        float door = w * Mathf.Lerp(0.38f, 0.62f, other);
        float slitApart = Mathf.Lerp(1.6f, 2.2f, grown);
        var side = new System.Collections.Generic.List<KitOpening>();
        for (float z = 1f; z < d - thick * 2f - 1f; z += slitApart) side.Add(new KitOpening(z, 0.5f, 0.7f, 1.3f));
        var opening = new KitOpening(door - 0.55f, 1.1f, 2.1f);
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, x0, z0, w, d, eave, thick, 0f, new[] { opening }, null, side.ToArray(), side.ToArray());
        r.Bones = BoneForm.Fitted;
        var slits = side.ConvertAll(o => new Vector4(thick + o.at, thick + o.at + o.wide, o.sill, o.sill + o.high)).ToArray();
        DrumFace(r, new Vector3(x0, 0f, z0), true, w, eave, -1f, r.seed, new Vector4(opening.at, opening.at + opening.wide, 0f, 2.1f));
        CoursedFace(r, new Vector3(x0, 0f, z0 + d), true, w, eave, 1f, r.seed + 1, StoreBlock);
        CoursedFace(r, new Vector3(x0, 0f, z0), false, d, eave, -1f, r.seed + 2, StoreBlock, slits);
        CoursedFace(r, new Vector3(x0 + w, 0f, z0), false, d, eave, 1f, r.seed + 3, StoreBlock, slits);
        BoneWalled(r, x0, z0, w, d, eave, r.seed, x0 + door, 0.75f);
        float half = d * 0.5f - 0.2f, zm = z0 + d * 0.5f;
        for (int i = 0; i < 3; i++)
        {
            float x = x0 + 0.3f + (w - 0.6f) * i / 2f;
            bool end = i != 1;
            KitParts.Arch(r, Rib, null, z0 + 0.2f + (end ? 0f : UnderKelp), z0 + d - 0.2f - (end ? 0f : UnderKelp), x, 0.24f, eave, 0f, rise - (end ? 0f : UnderKelp), 0.24f, false);
        }
        float rx0 = x0 + 0.45f, rw = w - 0.9f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(rx0, eave, z0 - 0.1f), rw, d + 0.2f, rise + 0.25f, false, 1f, 6);
        r.Begin(KitPart.ShingleRoof, Kelp);
        r.Box(Kelp, new Vector3(rx0, eave + rise + 0.25f - RidgeUnder, zm - RidgeHalf), new Vector3(rx0 + rw, eave + rise + 0.25f + KitParts.RoofThick + 0.04f, zm + RidgeHalf));
        int courses = 3 + v.age % 2;
        for (int s = -1; s <= 1; s += 2)
            for (int k = 0; k < courses; k++)
            {
                float t = (k + 0.5f) / (courses + 0.5f), hz = (d * 0.5f + 0.1f) * (1f - t), y = (rise + 0.25f) * Mathf.Sin(t * Mathf.PI * 0.5f);
                float slope = Mathf.Atan2((rise + 0.25f) * Mathf.PI * 0.5f * Mathf.Cos(t * Mathf.PI * 0.5f), d * 0.5f + 0.1f) * Mathf.Rad2Deg;
                r.Add(SolidShape.Box, Kelp, new Vector3(rx0 + rw * 0.5f, eave + y + KitParts.RoofThick + 0.04f, zm + s * hz), new Vector3(rw + 0.1f, 0.1f, 0.35f), Quaternion.Euler(s < 0 ? -slope : slope, 0f, 0f));
            }
        GablePlates(r, zm, half - 0.15f, x0 + 0.42f, eave, rise - 0.25f, false, MatBehind);
        GablePlates(r, zm, half - 0.15f, x0 + w - 0.42f, eave, rise - 0.25f, false, -MatBehind);
        RoofGable(r, z0 - 0.1f, d + 0.2f, rise + 0.25f, 6, eave, x0 + 0.42f + MatBehind + 0.04f, z0 + FillIn, z0 + d - FillIn, true);
        RoofGable(r, z0 - 0.1f, d + 0.2f, rise + 0.25f, 6, eave, x0 + w - 0.42f - MatBehind - 0.04f, z0 + FillIn, z0 + d - FillIn, true);
        BaleenMakersDoor(r, w, d, x0, z0, thick, door);
        r.Block(SolidShape.Box, Vertebra, new Vector3(x0, 0f, z0), new Vector3(x0 + w, eave, z0 + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0, eave, z0), new Vector3(x0 + w, eave + rise, z0 + d), 90f);
    }

    static void BaleenMakersDoor(KitRecipe r, float w, float d, float x0, float z0, float thick, float door)
    {
        float dx = x0 + door;
        KitParts.Post(r, Rib, new Vector3(dx - 0.62f, 0f, z0 - 0.05f), 2.1f + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(dx + 0.62f, 0f, z0 - 0.05f), 2.1f + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.8f, 2.1f, z0 - 0.13f), new Vector3(dx + 0.8f, 2.1f + Lintel, z0 + 0.03f));
        float rackX = door < w * 0.5f ? x0 + w - 1.6f : x0 + 0.3f;
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(rackX, 0f, z0 - 0.02f), new Vector3(rackX + 1.3f, 0.2f, z0 + 0.0f));
        r.Begin(KitPart.Panel, Baleen);
        for (int k = 0; k < 4; k++)
            r.Add(SolidShape.Box, Baleen, new Vector3(rackX + 0.2f + k * 0.3f, 0.95f, z0 - 0.12f), new Vector3(0.24f, 1.6f - 0.15f * (k % 2), 0.04f), Quaternion.Euler(-10f, 0f, 0f));
        r.Door(dx, 1.1f, 2.1f, z0);
        WalledRoom(r, x0, z0, x0 + w, z0 + d, thick + 0.05f);
        EnterBy(r, dx, z0, 1.1f, 2.1f, z0 + thick + 0.05f + KitRecipe.Body + 0.05f);
        KitBuildings.Sign(r, Rib, Rib, Baleen, new Vector3(x0 + 0.1f, 2.1f, 0.15f), 1f, SolidShape.Box, new Vector3(0.5f, 0.2f, 0.04f));
        r.sign = "a comb";
        KitBuildings.Inner(r, Sand, null, x0, z0, w, d, thick, 0f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), x0 + w * 0.5f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + w * 0.5f, z0 + d * 0.5f + 0.95f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), x0 + w - 0.9f, z0 + d - 0.8f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + 0.9f, z0 + d - 0.6f, 0f);
        KitParts.Screen(r, null, Baleen, new Vector3(x0 + 0.5f, r.floor, z0 + d * 0.25f), false, 1.4f, 1.6f, 5, 1, 0.08f);
        r.Inside = false;
    }

    const int MakerGrowth = 98;
    const float RidgeHalf = 0.3f, RidgeUnder = 0.25f;

    public static void Fishmonger(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, MongerGrowth), hung = Seeded.Unit(r.seed, MongerGrowth + 1);
        bool doorRight = Seeded.Unit(r.seed, MongerGrowth + 2) < 0.5f;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset, high = 2.6f;
        float roofed = d * Mathf.Lerp(0.6f, 0.68f, grown), zr = z0 + roofed;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.06f, z0 + d));
        r.floor = 0.06f;
        foreach (float z in new[] { z0 + 0.15f, z0 + roofed * 0.5f, zr - 0.15f })
            KitParts.Arch(r, Rib, Vertebra, x0 + 0.1f, x0 + w - 0.1f, z, 0.16f, 0f, 0.3f, high - 0.2f, 0.16f);
        KelpAwning(r, x0, x0 + w, z0, zr, high);
        float door = doorRight ? x0 + w - 1.1f : x0 + 1.1f, c0 = doorRight ? x0 + 0.2f : door + 0.7f, c1 = doorRight ? door - 0.7f : x0 + w - 0.2f;
        r.Begin(KitPart.Footing, Vertebra);
        foreach (float x in new[] { c0 + 0.3f, (c0 + c1) * 0.5f, c1 - 0.3f })
        {
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.25f, z0 + 0.65f), new Vector3(0.5f, 0.42f, 0.5f), Quaternion.identity);
            r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.62f, z0 + 0.65f), new Vector3(0.44f, 0.38f, 0.44f), Quaternion.Euler(0f, 40f, 0f));
        }
        KitBuildings.Slab(r, KitPart.Plank, Rib, new Vector3(c0, 0.82f, z0 + 0.3f), new Vector3(c1, 0.95f, z0 + 1f));
        float f0 = zr + 0.6f, f1 = z0 + d - 0.7f;
        foreach (float z in new[] { f0, f1 })
            KitParts.Arch(r, Rib, Vertebra, x0 + 0.3f, x0 + w - 0.3f, z, 0.15f, 0f, 0.3f, 2.1f, 0.15f);
        int fish = Mathf.FloorToInt((w - 1.4f) / LandingFishApart * Mathf.Lerp(0.55f, 1f, hung));
        foreach (float z in new[] { f0, f1 })
            HungCatch(r, x0 + 0.7f, x0 + w - 0.7f, 1.85f, z, fish);
        PlateWall(r, new Vector3(x0 + 0.2f, 0f, z0 + d - 0.3f), true, w - 0.4f, 0f, 2.1f, -1f, 0f, 0f);
        r.Door(door, 1.2f, 2.2f, z0);
        float mb = KitRecipe.Body + 0.05f, archHalf = (w - 0.2f) * 0.5f, t = Mathf.Clamp01((KitRecipe.HeadRoom + 0.1f - 0.3f) / (high - 0.2f));
        float under = archHalf * Mathf.Sqrt(1f - t * t) - 0.08f - mb, mmid = x0 + w * 0.5f;
        r.Room(new Vector3(mmid - under, r.floor, z0 + 1f + mb), new Vector3(mmid + under, r.floor + KitRecipe.HeadRoom, zr - 0.08f - mb), false);
        r.Threshold(new Vector3(door - 0.3f, r.floor, z0 - ThresholdOut), new Vector3(door + 0.3f, r.floor + KitRecipe.HeadRoom, z0 + 1.05f + mb), z0);
        KitBuildings.Sign(r, Rib, Rib, Rib, new Vector3(doorRight ? x0 + 0.1f : x0 + w - 1.4f, 2.4f, 0.15f), 1f, SolidShape.Prism, new Vector3(0.6f, 0.25f, 0.06f));
        r.sign = "a fish";
        KitBuildings.Inner(r, Shingle, null, x0, z0, w, d, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), (c0 + c1) * 0.5f, z0 + 1.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), doorRight ? x0 + 0.8f : x0 + w - 0.8f, zr - 0.7f, 0f);
        float potX = doorRight ? x0 + 0.6f : x0 + w - 0.6f;
        for (int k = 0; k < 2 + v.age % 2; k++)
            KitParts.Tub(r, Vertebra, new Vector3(potX, r.floor, z0 + 2.2f + k * 0.9f), 0.6f, 0.6f);
        r.Inside = false;
        r.Block(SolidShape.Box, Kelp, new Vector3(x0 - 0.2f, high - 0.2f, z0 - 0.2f), new Vector3(x0 + w + 0.2f, high + 0.3f, zr + 0.2f));
    }

    static void KelpAwning(KitRecipe r, float xLo, float xHi, float zLo, float zHi, float high)
    {
        float span = zHi - zLo + 0.3f, wide = xHi - xLo;
        int courses = Mathf.CeilToInt(span / MongerCourse);
        float step = span / courses;
        r.Begin(KitPart.ShingleRoof, Kelp);
        for (int k = 0; k < courses; k++)
            r.Add(SolidShape.Box, Kelp, new Vector3(xLo + wide * 0.5f, high + 0.08f + 0.03f * k, zLo - 0.1f + (k + 0.5f) * step), new Vector3(wide + 0.4f, 0.07f, step + 0.25f), Quaternion.Euler(7f, 0f, 0f));
        r.Begin(KitPart.Panel, Kelp);
        for (float x = xLo - 0.1f; x < xHi + 0.1f; x += 0.26f)
        {
            float hang = (Mathf.RoundToInt((x - xLo) / 0.26f) % 3) switch { 0 => 0.42f, 1 => 0.28f, _ => 0.34f };
            r.Add(SolidShape.Box, Kelp, new Vector3(x + 0.06f, high + 0.05f - hang * 0.5f, zLo - 0.07f), new Vector3(0.12f, hang, 0.02f), Quaternion.identity);
        }
    }

    const int MongerGrowth = 95;
    const float MongerCourse = 0.75f;

    public static void Inn(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, InnGrowth), other = Seeded.Unit(r.seed, InnGrowth + 1), moved = Seeded.Unit(r.seed, InnGrowth + 2);
        float narrow = Seeded.Unit(r.seed, InnGrowth + 3), shorter = Seeded.Unit(r.seed, InnGrowth + 4);
        bool right = Seeded.Unit(r.seed, InnGrowth + 5) < 0.5f;
        bool hump = Seeded.Unit(r.seed, InnGrowth + 6) < InnHumpShare;
        float full = r.frontage - Inset * 2f, w = hump ? full * InnBesideHump : full * Mathf.Lerp(InnNarrowest, 1f, narrow), x0 = Inset + (right ? full - w : 0f), porch = 1.4f, z0 = Inset + porch;
        float d = (r.depth - Inset - z0) * Mathf.Lerp(InnShortest, 1f, shorter), plinth = 0.5f, wall = 1.6f, eave = plinth + wall, rise = Mathf.Lerp(3f, 3.4f, grown);
        HumpOrScreenBeside(r, v, right, hump, full, w, z0, d);
        float door = w * 0.5f + (Mathf.FloorToInt(other * 2.999f) - 1) * InnDoorOff, doorHalf = 0.7f, mid = x0 + w * 0.5f;
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0, 0f, z0), true, w, plinth, 0.45f, 0f, new KitOpening(door - doorHalf, doorHalf * 2f, 2.1f));
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0, 0f, z0 + d - 0.45f), true, w, plinth, 0.45f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0, 0f, z0 + 0.45f), false, d - 0.9f, plinth, 0.45f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x0 + w - 0.45f, 0f, z0 + 0.45f), false, d - 0.9f, plinth, 0.45f, 0f);
        float roofX = x0 - 0.1f, roofW = w + 0.2f, roofRise = rise + 0.3f, sideMat = eave + RoofUnder(roofX, roofW, roofRise, RoofBends, x0 + 0.15f + MatBehind) + 0.04f;
        PlateWall(r, new Vector3(x0, 0f, z0 + 0.15f), true, w, plinth, wall, -1f, x0 + door - doorHalf - DoorJamb, x0 + door + doorHalf + DoorJamb, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(x0, 0f, z0 + d - 0.15f), true, w, plinth, wall, 1f, 0f, 0f, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(x0 + 0.15f, 0f, z0 + 0.45f), false, d - 0.9f, plinth, wall, -1f, 0f, 0f, LightGap, sideMat);
        PlateWall(r, new Vector3(x0 + w - 0.15f, 0f, z0 + 0.45f), false, d - 0.9f, plinth, wall, 1f, 0f, 0f, LightGap, sideMat);
        float half = w * 0.5f - 0.35f, front = z0 + 0.3f, back = z0 + d - 0.3f;
        for (int i = 0; i < 4; i++)
        {
            float z = front + (back - front) * i / 3f;
            bool end = i == 0 || i == 3;
            KitParts.Arch(r, Rib, null, x0 + 0.2f + (end ? 0f : UnderKelp), x0 + w - 0.2f - (end ? 0f : UnderKelp), z, 0.3f, eave, 0f, rise - (end ? 0f : UnderKelp), 0.3f);
        }
        float roofFrom = front + 0.2f, roofDeep = back - front - 0.4f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(roofX, eave, roofFrom), roofW, roofDeep, roofRise, true, 1f, RoofBends);
        KelpCourses(r, x0 - 0.1f, w + 0.2f, roofFrom, roofDeep, rise + 0.3f, 2 + v.age % 3, false, eave);
        GablePlates(r, mid, half, front + 0.2f, eave, rise - 0.2f, true, MatBehind, LightGap);
        GablePlates(r, mid, half, back - 0.2f, eave, rise - 0.2f, true, -MatBehind, LightGap);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, front + 0.2f + MatBehind + 0.04f, x0 + FillIn, x0 + w - FillIn);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, back - 0.2f - MatBehind - 0.04f, x0 + FillIn, x0 + w - FillIn);
        float cz = z0 + d * 0.5f + (moved - 0.5f) * InnHearthMoves, top = eave + rise + 0.3f;
        r.Begin(KitPart.Footing, Vertebra);
        for (int k = 0; k < InnStack; k++)
            r.Add(SolidShape.Round, Vertebra, new Vector3(mid, top - 0.5f + k * 0.4f, cz), new Vector3(0.95f - k * 0.05f, 0.42f, 0.95f - k * 0.06f), Quaternion.Euler(0f, k * 35f, 0f));
        float px = x0 + door, ph = Mathf.Lerp(1f, 1.3f, other);
        KitParts.Arch(r, Rib, Vertebra, px - ph, px + ph, Inset + 0.2f, 0.22f, 0f, 0.4f, 2.2f, 0.2f);
        KitParts.Arch(r, Rib, Vertebra, px - ph, px + ph, z0 - 0.1f, 0.22f, 0f, 0.4f, 2.2f, 0.2f);
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(px - ph - 0.2f, 1.6f, Inset), ph * 2f + 0.4f, z0 - Inset + 0.05f, 1.15f, true, 1f, 4);
        KitParts.Post(r, Rib, new Vector3(px - doorHalf - DoorJamb * 0.5f, 0f, z0 + 0.15f), 2.1f + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(px + doorHalf + DoorJamb * 0.5f, 0f, z0 + 0.15f), 2.1f + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(px - doorHalf - DoorJamb - 0.1f, 2.1f, z0 + 0.07f), new Vector3(px + doorHalf + DoorJamb + 0.1f, 2.1f + Lintel, z0 + 0.23f));
        r.Door(px, doorHalf * 2f, 2.1f, Inset);
        WalledRoom(r, x0, z0, x0 + w, z0 + d, InnWall);
        EnterBy(r, px, z0, doorHalf * 2f, 2.1f, z0 + InnWall + KitRecipe.Body + 0.05f);
        float signX = door < w * 0.5f ? x0 + w - 1.4f : x0 + 0.3f;
        KitBuildings.Sign(r, Rib, Rib, Vertebra, new Vector3(signX, 2.4f, 0.15f), 1f, SolidShape.Round, new Vector3(0.22f, 0.3f, 0.22f));
        InnRoom(r, w, x0, z0, d, mid, cz);
        r.Block(SolidShape.Box, Baleen, new Vector3(x0, 0f, z0), new Vector3(x0 + w, eave, z0 + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0, eave, z0), new Vector3(x0 + w, eave + rise + 0.3f, z0 + d));
    }

    static void HumpOrScreenBeside(KitRecipe r, KitVariant v, bool right, bool hump, float full, float w, float z0, float d)
    {
        if (hump)
        {
            float hw = full - w - 0.2f, hx = right ? Inset : Inset + w + 0.2f;
            Hump(r, hx, z0 + 0.8f, hw, Mathf.Min(InnHumpDeep, d - 1f), InnHumpHigh, 2, float.NaN);
            KelpCourses(r, hx + 0.05f, hw - 0.1f, z0 + 0.8f + EndArchIn + 0.05f, Mathf.Min(InnHumpDeep, d - 1f) - EndArchIn * 2f - 0.1f, InnHumpHigh + 0.2f, 2, v.age == 3);
            r.StandsBeside(new Vector3(hx, 0f, z0 + 0.8f), new Vector3(hx + hw, InnHumpHigh, z0 + 0.8f + Mathf.Min(InnHumpDeep, d - 1f)));
        }
        else if (full - w > InnScreenRoom)
        {
            float sx = right ? Inset + 0.15f : Inset + full - 0.15f;
            PlateWall(r, new Vector3(sx, 0f, z0), false, Mathf.Min(InnScreenLong, d), 0f, 1.7f, right ? -1f : 1f, 0f, 0f);
        }
    }

    static void InnRoom(KitRecipe r, float w, float x0, float z0, float d, float mid, float cz)
    {
        r.sign = "a tankard";
        KitBuildings.Inner(r, Shingle, null, x0, Inset, w, z0 + d - Inset, 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "try-pot hearth"), mid, cz, 0f);
        var bench = KitBuildings.Furniture(Id, "jawbone bench");
        r.Place(bench, mid, cz - 1.7f, 0f);
        r.Place(bench, mid, cz + 1.7f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), x0 + 1.6f, z0 + 2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + 1.6f, z0 + 3f, 0f);
        var bed = KitBuildings.Furniture(Id, "rib cradle bed");
        r.Place(bed, x0 + 1.7f, z0 + d - 1.2f, 0f);
        r.Place(bed, x0 + w - 1.7f, z0 + d - 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x0 + w - 1.2f, z0 + 1.2f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), mid, z0 + d - 0.9f, 0f);
        r.Inside = false;
    }

    const float InnWall = 0.5f;
    const int InnGrowth = 94, InnStack = 6;
    const float InnHumpShare = 0.45f, InnBesideHump = 0.68f, InnHumpDeep = 5f, InnHumpHigh = 2.4f, InnNarrowest = 0.84f, InnShortest = 0.8f, InnScreenRoom = 0.7f, InnScreenLong = 4.5f;
    const float InnDoorOff = 1.6f, InnHearthMoves = 2f;
}
