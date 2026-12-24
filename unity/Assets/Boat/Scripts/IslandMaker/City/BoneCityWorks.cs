using UnityEngine;
using static BoneCityParts;
using static BoneCityWalls;
using static BoneKit;

// Where the bone city works: the try-works, the baleen screen-house, the oil store under a jaw, the kelp drying racks, the two-floored bone store with its hoist, the fish landing on its vertebra piers and the workshop open to the street.
public static class BoneCityWorks
{
    public static void TryWorks(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, WorksGrowth), other = Seeded.Unit(r.seed, WorksGrowth + 1);
        float w = r.frontage - 1f, d = r.depth - 1f, x0 = 0.5f, z0 = 0.5f, rise = Mathf.Lerp(3.3f, 3.7f, grown), mid = x0 + w * 0.5f;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x0 + w, 0.08f, z0 + d));
        r.floor = 0.08f;
        float front = z0 + 0.4f, back = z0 + d - 0.4f;
        for (int i = 0; i < 3; i++)
        {
            float z = front + (back - front) * i / 2f;
            bool end = i != 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0, 0f, z - 0.35f), new Vector3(x0 + 0.7f, 0.45f, z + 0.35f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0 + w - 0.7f, 0f, z - 0.35f), new Vector3(x0 + w, 0.45f, z + 0.35f));
            KitParts.Arch(r, Rib, null, x0 + 0.35f + (end ? 0f : UnderKelp * 2f), x0 + w - 0.35f - (end ? 0f : UnderKelp * 2f), z, 0.32f, 0.45f, 0f, rise - 0.45f - (end ? 0f : UnderKelp * 2f), end ? 0.32f : 0.24f);
        }
        float roofFrom = front + 0.2f, roofDeep = back - front - 0.4f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(x0 + 0.1f, 0f, roofFrom), w - 0.2f, roofDeep, rise + 0.15f, true, 1f, 6);
        KelpCourses(r, x0 + 0.1f, w - 0.2f, roofFrom, roofDeep, rise + 0.15f, 2 + v.age % 2, false);
        float stackX = mid + (other < 0.5f ? -1f : 1f) * w * 0.18f, stackZ = z0 + d - 0.05f, high = Mathf.Lerp(5.2f, 5.8f, other);
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int drums = Mathf.RoundToInt(high / WorksDrum);
        float lean = (Seeded.Unit(r.seed, WorksGrowth + 2) - 0.5f) * 0.04f;
        for (int k = 0; k < drums; k++)
        {
            float size = (1.05f - 0.3f * k / drums) * (0.94f + 0.12f * Seeded.Unit(r.seed, WorksGrowth + 10 + k)), y = 0.08f + WorksDrum * (k + 0.5f);
            r.Add(SolidShape.Round, k >= drums - 2 ? Soot : Vertebra, new Vector3(stackX + lean * y, y, stackZ), new Vector3(size, WorksDrum + 0.04f, size), Quaternion.Euler(0f, k * 31f, 0f));
        }
        float topY = 0.08f + WorksDrum * drums, lipX = stackX + lean * topY;
        r.Add(SolidShape.Round, Soot, new Vector3(lipX, topY + 0.09f, stackZ), new Vector3(0.95f, 0.18f, 0.95f), Quaternion.identity);
        r.Bones = BoneForm.Fitted;
        r.Begin(KitPart.Footing, CityLooks.Opening);
        r.Add(SolidShape.Round, CityLooks.Opening, new Vector3(lipX, topY + 0.17f, stackZ), new Vector3(0.5f, 0.04f, 0.5f), Quaternion.identity);
        r.Door(mid, w - 1.6f, 3.5f, z0);
        float tb = KitRecipe.Body + 0.05f, tFront = front + 0.16f + tb, tBack = z0 + d - 1.3f - tb;
        float tWide = UnderTheArches(w - 0.1f, rise - 0.05f, w - 0.7f, 0.45f, rise - 0.45f, 0.32f, false), tUnder = UnderTheArches(w - 0.1f, rise - 0.05f, w - 0.7f, 0.45f, rise - 0.45f, 0.24f, true, UnderKelp * 2f);
        RoomsUnder(r, mid, tFront, tBack, tUnder, tWide, (front + back) * 0.5f, 0.24f, false);
        r.Threshold(new Vector3(mid - 0.8f, FloorTop, z0 - ThresholdOut), new Vector3(mid + 0.8f, FloorTop + KitRecipe.HeadRoom, tFront + 0.05f), z0);
        r.Place(KitBuildings.Furniture(Id, "harpoon rack"), other < 0.5f ? x0 + w - 1.4f : x0 + 1.4f, z0 + d - 0.8f, 180f);
        r.Inside = true;
        var pot = KitBuildings.Furniture(Id, "try-pot hearth");
        r.Place(pot, x0 + w * 0.3f, z0 + d * 0.5f, 0f);
        r.Place(pot, x0 + w * 0.7f, z0 + d * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), x0 + w * 0.5f, z0 + d * 0.5f + 1.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), x0 + 1f, z0 + d - 1f, 0f);
        r.Inside = false;
        r.Block(SolidShape.Prism, Rib, new Vector3(x0, 0f, z0), new Vector3(x0 + w, rise + 0.2f, z0 + d), 90f);
    }

    const int WorksGrowth = 103;
    const float WorksDrum = 0.5f;

    public static void ScreenHouse(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, ScreenGrowth), other = Seeded.Unit(r.seed, ScreenGrowth + 1);
        bool stackLeft = Seeded.Unit(r.seed, ScreenGrowth + 2) < 0.5f;
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, high = 2.4f, plinth = 0.4f, eave = high + plinth, rise = Mathf.Lerp(1.5f, 1.9f, grown);
        float door = Inset + w * Mathf.Lerp(0.35f, 0.65f, other), x1 = Inset + w;
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset), true, w, plinth, 0.4f, 0f, new KitOpening(door - Inset - 0.6f, 1.2f, 2.1f));
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset + d - 0.4f), true, w, plinth, 0.4f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(Inset, 0f, Inset + 0.4f), false, d - 0.8f, plinth, 0.4f, 0f);
        KitParts.Wall(r, Vertebra, null, null, new Vector3(x1 - 0.4f, 0f, Inset + 0.4f), false, d - 0.8f, plinth, 0.4f, 0f);
        float roofX = Inset - 0.1f, roofW = w + 0.2f, roofRise = rise + 0.2f, sideMat = eave + RoofUnder(roofX, roofW, roofRise, RoofBends, Inset + 0.15f + MatBehind) + 0.04f;
        PlateWall(r, new Vector3(Inset, 0f, Inset + 0.15f), true, w, plinth, high, -1f, door - 0.6f - DoorJamb, door + 0.6f + DoorJamb, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(Inset, 0f, Inset + d - 0.15f), true, w, plinth, high, 1f, 0f, 0f, LightGap, eave + 0.1f);
        PlateWall(r, new Vector3(Inset + 0.15f, 0f, Inset + 0.4f), false, d - 0.8f, plinth, high, -1f, 0f, 0f, LightGap, sideMat);
        PlateWall(r, new Vector3(x1 - 0.15f, 0f, Inset + 0.4f), false, d - 0.8f, plinth, high, 1f, 0f, 0f, LightGap, sideMat);
        float front = Inset + 0.3f, back = Inset + d - 0.3f, mid = Inset + w * 0.5f;
        for (int i = 0; i < 4; i++)
        {
            float z = front + (back - front) * i / 3f;
            bool end = i == 0 || i == 3;
            KitParts.Arch(r, Rib, null, Inset + 0.2f + (end ? 0f : UnderKelp), x1 - 0.2f - (end ? 0f : UnderKelp), z, 0.22f, eave, 0f, rise - (end ? 0f : UnderKelp * 0.5f), 0.22f);
        }
        float roofFrom = front + 0.15f, roofDeep = back - front - 0.3f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(roofX, eave, roofFrom), roofW, roofDeep, roofRise, true, 1f, RoofBends);
        KelpCourses(r, Inset - 0.1f, w + 0.2f, roofFrom, roofDeep, rise + 0.2f, 2 + v.age % 2, false, eave);
        GablePlates(r, mid, w * 0.5f - 0.35f, front + 0.15f, eave, rise - 0.15f, true, MatBehind, LightGap);
        GablePlates(r, mid, w * 0.5f - 0.35f, back - 0.15f, eave, rise - 0.15f, true, -MatBehind, LightGap);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, front + 0.15f + MatBehind + 0.04f, Inset + FillIn, x1 - FillIn);
        RoofGable(r, roofX, roofW, roofRise, RoofBends, eave, back - 0.15f - MatBehind - 0.04f, Inset + FillIn, x1 - FillIn);
        KitParts.Post(r, Rib, new Vector3(door - 0.6f - DoorJamb * 0.5f, 0f, Inset + 0.15f), 2.1f + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(door + 0.6f + DoorJamb * 0.5f, 0f, Inset + 0.15f), 2.1f + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(door - 0.85f, 2.1f, Inset + 0.07f), new Vector3(door + 0.85f, 2.1f + Lintel, Inset + 0.23f));
        float sx = stackLeft ? Inset - 0.05f : x1 + 0.05f, out1 = stackLeft ? -1f : 1f;
        int raw = 5 + Mathf.FloorToInt(grown * 3.999f);
        r.Begin(KitPart.Panel, Baleen);
        for (int k = 0; k < raw; k++)
        {
            float z = Inset + 1.2f + k * 0.34f;
            r.Add(SolidShape.Pyramid, Baleen, new Vector3(sx + out1 * 0.08f, 1.1f, z), new Vector3(0.05f, 2.2f - 0.2f * (k % 3), 0.3f), Quaternion.Euler(0f, 0f, out1 * -4f));
        }
        r.Door(door, 1.2f, 2.1f, Inset);
        WalledRoom(r, Inset, Inset, x1, Inset + d, ScreenWall);
        EnterBy(r, door, Inset, 1.2f, 2.1f, Inset + ScreenWall + KitRecipe.Body + 0.05f);
        KitBuildings.Inner(r, Sand, null, Inset, Inset, w, d, 0.4f, 0f);
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), mid, Inset + d * 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "vertebra stool"), mid, Inset + d * 0.55f + 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "baleen chest"), Inset + 1f, Inset + d - 1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "oil lamp"), x1 - 0.8f, Inset + d - 0.8f, 0f);
        for (float z = Inset + 1.5f; z < Inset + d * 0.45f; z += 1.2f)
            KitParts.Screen(r, null, Baleen, new Vector3(Inset + 0.5f, r.floor, z), true, 0.9f, 1.8f, 4, 1, 0.08f);
        r.Inside = false;
        r.Block(SolidShape.Box, Baleen, new Vector3(Inset, 0f, Inset), new Vector3(x1, eave, Inset + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, eave, Inset), new Vector3(x1, eave + rise + 0.2f, Inset + d));
    }

    const int ScreenGrowth = 101;
    const float ScreenWall = 0.65f;

    public static void OilStore(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, VaultGrowth), other = Seeded.Unit(r.seed, VaultGrowth + 1);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, wall = 1.2f, rise = Mathf.Lerp(1.3f, 1.6f, grown), x1 = Inset + w, z1 = Inset + d;
        float door = w * Mathf.Lerp(0.35f, 0.65f, other), dx = Inset + door;
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, Inset, Inset, w, d, wall, 0.5f, 0f, new[] { new KitOpening(door - 0.5f, 1f, 1.2f) });
        r.Bones = BoneForm.Fitted;
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.AlongY;
        int n = 0;
        for (int row = 0; row < 2; row++)
        {
            float y = 0.3f + row * 0.6f, step = VaultDrum;
            foreach (var (a, b, z, alongX) in new[] { (Inset, x1, Inset + VaultIn, true), (Inset, x1, z1 - VaultIn, true), (Inset + step, z1 - step * 0.5f, Inset + VaultIn, false), (Inset + step, z1 - step * 0.5f, x1 - VaultIn, false) })
                for (float t = a + (row % 2) * step * 0.5f + step * 0.5f; t < b - step * 0.3f; t += step, n++)
                {
                    if (alongX && z < Inset + 1f && t > dx - 0.75f && t < dx + 0.75f) continue;
                    float size = step * (0.9f + 0.25f * Seeded.Unit(r.seed, VaultGrowth + 10 + n));
                    var at = alongX ? new Vector3(t, y, z) : new Vector3(z, y, t);
                    r.Add(SolidShape.Round, Vertebra, at, new Vector3(size, 0.58f, size), Quaternion.Euler(0f, n * 37f, 0f));
                }
        }
        r.Bones = BoneForm.Fitted;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(Inset - 0.05f, wall, Inset + 0.1f), w + 0.1f, d - 0.2f, rise, true, 1f, 6);
        KelpCourses(r, Inset - 0.05f, w + 0.1f, Inset + 0.1f, d - 0.2f, rise, 2 + v.age % 2, false, wall);
        GablePlates(r, Inset + w * 0.5f, w * 0.5f - 0.1f, Inset + 0.15f, wall, rise - 0.1f, true, MatBehind);
        GablePlates(r, Inset + w * 0.5f, w * 0.5f - 0.1f, z1 - 0.15f, wall, rise - 0.1f, true, -MatBehind);
        float top = wall + rise + 0.12f, mid = Inset + w * 0.5f, tipZ = z1 - 0.3f, spread = Mathf.Min(1.4f, w * 0.2f);
        foreach (float s in new[] { -1f, 1f })
        {
            var a = new Vector3(mid + s * spread, wall + rise * 0.55f, Inset + 0.05f);
            float half = w * 0.5f + 0.05f, on = rise * Mathf.Sin((1f - spread * 0.55f / half) * Mathf.PI * 0.5f);
            var m = new Vector3(mid + s * spread * 0.55f, wall + on + 0.22f, Inset + d * 0.45f);
            var b = new Vector3(mid + s * 0.12f, top + 0.05f, tipZ);
            KitParts.Beam(r, Rib, a, m, 0.38f);
            KitParts.Beam(r, Rib, m, b, 0.32f);
        }
        KitParts.Post(r, Rib, new Vector3(dx - 0.58f, 0f, Inset - 0.05f), 1.3f, 0.14f);
        KitParts.Post(r, Rib, new Vector3(dx + 0.58f, 0f, Inset - 0.05f), 1.3f, 0.14f);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.75f, 1.2f, Inset - 0.13f), new Vector3(dx + 0.75f, 1.35f, Inset + 0.03f));
        int pots = 1 + Mathf.FloorToInt(grown * 2.999f);
        for (int k = 0; k < pots; k++)
            KitParts.Tub(r, Vertebra, new Vector3(dx + (door < w * 0.5f ? 1.3f : -1.3f) * (1f + k * 0.55f), 0f, Inset + 0.05f), 0.5f, 0.6f);
        r.Door(dx, 1f, 1.2f, Inset);
        BoneDoors.Store(r, dx, Inset, 1f, 1.2f);
        r.Block(SolidShape.Box, Vertebra, new Vector3(Inset, 0f, Inset), new Vector3(x1, wall, z1));
        r.Block(SolidShape.Prism, Kelp, new Vector3(Inset, wall, Inset), new Vector3(x1, wall + rise, z1));
        r.Shut("a store: half sunk to keep the oil cool, its door 1.2 m high and kept shut");
    }

    const int VaultGrowth = 102;
    const float VaultDrum = 0.78f, VaultIn = 0.15f;

    public static void Racks(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f, high = 2.2f, rail = 1.75f;
        for (float z = 0.4f; z < d - 0.2f; z += 2.8f)
            KitParts.Arch(r, Rib, Vertebra, 0.5f, w - 0.5f, z, 0.15f, 0f, 0.25f, high - 0.25f, 0.15f);
        KitParts.Beam(r, Rib, new Vector3(cx, high + 0.02f, 0.3f), new Vector3(cx, high + 0.02f, d - 0.3f), 0.1f);
        float half = (w - 1f) * 0.5f, railOff = half * Mathf.Sqrt(1f - Mathf.Pow((rail - 0.25f) / (high - 0.25f), 2f));
        foreach (float s in new[] { -1f, 1f })
            KitParts.Beam(r, Rib, new Vector3(cx + s * railOff, rail, 0.3f), new Vector3(cx + s * railOff, rail, d - 0.3f), 0.06f);
        r.Begin(KitPart.Panel, Kelp);
        int n = 0;
        foreach (float s in new[] { -1f, 1f })
            for (float z = 0.6f; z < d - 0.5f; z += RackFrond, n++)
            {
                float u = Seeded.Unit(r.seed, RackGrowth + n);
                if (u < 0.15f) continue;
                float hang = Mathf.Lerp(0.8f, 1.5f, u);
                r.Add(SolidShape.Box, Kelp, new Vector3(cx + s * (railOff + 0.04f), rail - hang * 0.5f, z), new Vector3(0.03f, hang, 0.3f), Quaternion.Euler(s * (u - 0.5f) * 10f, 0f, 0f));
            }
        for (float z = 0.6f; z < d - 0.5f; z += RackFrond * 1.5f, n++)
        {
            float u = Seeded.Unit(r.seed, RackGrowth + n);
            if (u < 0.3f) continue;
            r.Add(SolidShape.Box, Kelp, new Vector3(cx, high - 0.4f * u, z), new Vector3(0.03f, 0.8f * u + 0.2f, 0.32f), Quaternion.identity);
        }
        r.Door(cx, 1f, 1.2f, 0.4f);
        r.Block(SolidShape.Prism, Kelp, new Vector3(0.4f, 0f, 0.3f), new Vector3(w - 0.4f, 2.3f, d - 0.3f));
        r.Shut("trestles in the open, walked between, with no room under them");
    }

    public static void BoneStore(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, StoreGrowth), other = Seeded.Unit(r.seed, StoreGrowth + 1);
        float w = r.frontage - Inset * 2f, d = r.depth - Inset * 2f, x0 = Inset, z0 = Inset, high = 5.2f, thick = 0.6f, rise = Mathf.Min(Mathf.Lerp(2.9f, 3.4f, grown), w * 0.35f);
        float door = w * 0.5f, apart = Mathf.Lerp(2.6f, 3.4f, other);
        var front = new[] { new KitOpening(door - 1.1f, 2.2f, 2.6f), new KitOpening(door - 0.8f, 1.6f, 1.5f, 3.2f), new KitOpening(1.2f, 0.4f, 0.8f, 1.4f), new KitOpening(w - 1.6f, 0.4f, 0.8f, 1.4f) };
        var sides = new System.Collections.Generic.List<KitOpening>();
        for (float z = 2f; z < d - 2f; z += apart) sides.Add(new KitOpening(z, 0.4f, 0.8f, 3.6f));
        r.Bones = BoneForm.Plain;
        KitBuildings.Shell(r, Vertebra, null, null, x0, z0, w, d, high, thick, 0f, front, null, sides.ToArray(), sides.ToArray());
        r.Bones = BoneForm.Fitted;
        var frontGaps = System.Array.ConvertAll(front, o => new Vector4(o.at, o.at + o.wide, o.sill, o.sill + o.high));
        var sideGaps = sides.ConvertAll(o => new Vector4(thick + o.at, thick + o.at + o.wide, o.sill, o.sill + o.high)).ToArray();
        DrumFace(r, new Vector3(x0, 0f, z0), true, w, high, -1f, r.seed, StoreDrum, frontGaps);
        CoursedFace(r, new Vector3(x0, 0f, z0 + d), true, w, high, 1f, r.seed + 1, StoreBlock);
        CoursedFace(r, new Vector3(x0, 0f, z0), false, d, high, -1f, r.seed + 2, StoreBlock, sideGaps);
        CoursedFace(r, new Vector3(x0 + w, 0f, z0), false, d, high, 1f, r.seed + 3, StoreBlock, sideGaps);
        BoneWalled(r, x0, z0, w, d, high, r.seed);
        KitParts.Beam(r, Rib, new Vector3(x0 + 0.2f, 2.9f, z0 - 0.12f), new Vector3(x0 + w - 0.2f, 2.9f, z0 - 0.12f), 0.24f, false);
        float dx = x0 + door;
        KitParts.Post(r, Rib, new Vector3(dx - 1.18f, 0f, z0 - 0.1f), 2.6f + Lintel, 0.16f);
        KitParts.Post(r, Rib, new Vector3(dx + 1.18f, 0f, z0 - 0.1f), 2.6f + Lintel, 0.16f);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 1.4f, 2.6f, z0 - 0.2f), new Vector3(dx + 1.4f, 2.6f + Lintel, z0 + 0.02f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.95f, 3.05f, z0 - 0.3f), new Vector3(dx + 0.95f, 3.2f, z0 + 0.02f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(dx - 0.95f, 4.7f, z0 - 0.15f), new Vector3(dx + 0.95f, 4.82f, z0 + 0.02f));
        float front0 = z0 + 0.3f, back0 = z0 + d - 0.3f, half = w * 0.5f - 0.3f;
        for (int i = 0; i < 4; i++)
        {
            float z = front0 + (back0 - front0) * i / 3f;
            bool end = i == 0 || i == 3;
            KitParts.Arch(r, Rib, null, x0 + 0.3f + (end ? 0f : UnderKelp), x0 + w - 0.3f - (end ? 0f : UnderKelp), z, 0.3f, high, 0f, rise - 0.2f - (end ? 0f : UnderKelp), 0.3f);
        }
        float roofFrom = front0 + 0.2f, roofDeep = back0 - front0 - 0.4f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(x0 - 0.2f, high, roofFrom), w + 0.4f, roofDeep, rise, true, 1f, 6);
        KelpCourses(r, x0 - 0.2f, w + 0.4f, roofFrom, roofDeep, rise, 2 + v.age % 3, false, high);
        GablePlates(r, x0 + w * 0.5f, half - 0.15f, front0 + 0.2f, high, rise - 0.45f, true, MatBehind);
        GablePlates(r, x0 + w * 0.5f, half - 0.15f, back0 - 0.2f, high, rise - 0.45f, true, -MatBehind);
        float hy = high + rise * 0.45f;
        var hook = new Vector3(dx, hy, 0.15f);
        KitParts.Beam(r, Rib, new Vector3(dx, hy, front0 + 2.2f), hook, 0.3f, false);
        KitParts.Beam(r, Rib, new Vector3(dx, high - 0.6f, z0 - 0.05f), new Vector3(dx, hy - 0.05f, 0.5f), 0.18f);
        KitParts.Beam(r, CityLooks.Rope, hook, hook - Vector3.up * 2.6f, 0.04f);
        r.Begin(KitPart.Panel, Baleen);
        r.Add(SolidShape.Box, Baleen, hook - Vector3.up * 3f, new Vector3(0.7f, 0.8f, 0.12f), Quaternion.identity);
        r.Door(dx, 2.2f, 2.6f, z0);
        BoneDoors.Store(r, dx, z0, 2.2f, 2.6f);
        r.Block(SolidShape.Box, Vertebra, new Vector3(x0, 0f, z0), new Vector3(x0 + w, high, z0 + d));
        r.Block(SolidShape.Prism, Kelp, new Vector3(x0 - 0.2f, high, z0), new Vector3(x0 + w + 0.2f, high + rise, z0 + d));
        r.Shut("a store: its doors kept shut on the bones and baleen inside");
    }

    const int StoreGrowth = 100;
    const float StoreDrum = 1.6f;

    public static void FishLanding(KitRecipe r)
    {
        var v = r.variant;
        float grown = Seeded.Unit(r.seed, LandingGrowth), hung = Seeded.Unit(r.seed, LandingGrowth + 1);
        int stairSide = Mathf.FloorToInt(Seeded.Unit(r.seed, LandingGrowth + 2) * 2.999f);
        bool shade = Seeded.Unit(r.seed, LandingGrowth + 3) < 0.75f, twoFrames = Seeded.Unit(r.seed, LandingGrowth + 4) < 0.5f;
        float w = r.frontage, d = r.depth, cx = w * 0.5f, deck = 0.9f, dw = Mathf.Min(Mathf.Lerp(2.8f, 3.6f, grown), w - 1.2f), dx0 = cx - dw * 0.5f, start = 1.4f;
        float stairAt = cx + (stairSide - 1) * (dw * 0.5f - LandingStair * 0.5f);
        KitParts.Stair(r, Vertebra, null, new Vector3(stairAt - LandingStair * 0.5f, 0f, 0.4f), LandingStair, start - 0.4f, 0f, deck, true);
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        for (float z = start + 0.3f; z < d - 0.2f; z += 2.2f)
            foreach (float x in new[] { dx0 + 0.3f, dx0 + dw - 0.3f })
            {
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.21f, z), new Vector3(0.66f, 0.42f, 0.66f), Quaternion.identity);
                r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.6f, z), new Vector3(0.56f, 0.38f, 0.56f), Quaternion.Euler(0f, 40f, 0f));
            }
        r.Bones = BoneForm.Fitted;
        KitParts.Beam(r, Rib, new Vector3(dx0 + 0.3f, deck - 0.06f, start), new Vector3(dx0 + 0.3f, deck - 0.06f, d - 0.2f), 0.12f, false);
        KitParts.Beam(r, Rib, new Vector3(dx0 + dw - 0.3f, deck - 0.06f, start), new Vector3(dx0 + dw - 0.3f, deck - 0.06f, d - 0.2f), 0.12f, false);
        r.Bones = BoneForm.Plain;
        KitParts.Decking(r, Rib, new Vector3(dx0, deck, start), dw, d - 0.2f - start, 0.08f, 0.35f, true);
        r.Bones = BoneForm.Fitted;
        float top = deck + 0.08f, table = start + 2.5f;
        r.Place(KitBuildings.Furniture(Id, "shoulder-blade table"), cx, table, 90f, top);
        if (shade)
        {
            foreach (float z in new[] { table - 1f, table + 1f })
                KitParts.Arch(r, Rib, Vertebra, dx0 + 0.15f, dx0 + dw - 0.15f, z, 0.14f, top, 0.25f, 2.3f, 0.13f);
            KitParts.ShingleRoof(r, Kelp, null, new Vector3(dx0 - 0.1f, top + 1.75f, table - 1.25f), dw + 0.2f, 2.5f, 0.85f, true, 1f, 4);
        }
        var bollard = KitBuildings.Furniture(Id, "bone bollard");
        foreach (float z in new[] { d * 0.55f, d - 0.6f })
        {
            r.Place(bollard, dx0 + 0.3f, z, 0f, top);
            r.Place(bollard, dx0 + dw - 0.3f, z, 0f, top);
        }
        int frames = twoFrames ? 2 : 1;
        float f0 = d - 1.4f - (frames - 1) * 1.1f;
        for (int k = 0; k < frames; k++)
            KitParts.Arch(r, Rib, null, dx0 + 0.1f, dx0 + dw - 0.1f, f0 + k * 1.1f, 0.15f, top, 0f, 2.9f, 0.17f);
        int fish = Mathf.FloorToInt((dw - 1f) / LandingFishApart * Mathf.Lerp(0.5f, 1f, hung));
        for (int k = 0; k < frames; k++)
            foreach (float y in new[] { top + 2.3f, top + 1.6f })
                HungCatch(r, dx0 + 0.45f, dx0 + dw - 0.45f, y, f0 + k * 1.1f, fish);
        KitParts.Tub(r, Vertebra, new Vector3(dx0 + dw - 0.6f, top, start + 1.1f), 0.6f, 0.55f);
        if (v.age >= 2) KitParts.Tub(r, Vertebra, new Vector3(dx0 + 0.6f, top, start + 1.1f), 0.5f, 0.45f);
        r.Door(stairAt, LandingStair, 2.2f, 0.2f, 0f);
        r.Block(SolidShape.Box, Rib, new Vector3(dx0, 0f, start), new Vector3(dx0 + dw, deck + 0.1f, d - 0.2f));
        r.Shut("a deck in the open, walked onto up its steps, with no roof");
    }

    const int LandingGrowth = 93;
    const float LandingStair = 1.6f;

    public static void Workshop(KitRecipe r)
    {
        var v = r.variant;
        bool long3 = v.tall == 1, awning = v.extra == 1;
        float full = r.frontage - Inset * 2f, grown = Seeded.Unit(r.seed, WorkshopGrowth);
        float w = full * Mathf.Lerp(0.85f, 1f, grown), side = Inset + (full - w) * 0.5f, rise = 2.8f + 0.3f * grown;
        float z0 = Inset + (awning ? WorkAwningDeep : 0.6f), d = Mathf.Min(r.depth - Inset - z0, long3 ? 6.6f : 5f);
        float front = z0 + EndArchIn, back = z0 + d - EndArchIn, spring = 0.4f, crown = rise - 0.4f, member = 0.28f;
        float x0 = side + 0.3f, x1 = side + w - 0.3f, mid = side + w * 0.5f;
        int ribs = long3 ? 3 : 2;
        for (int i = 0; i < ribs; i++)
        {
            float z = front + (back - front) * i / (ribs - 1);
            bool end = i == 0 || i == ribs - 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side, 0f, z - 0.3f), new Vector3(side + 0.6f, spring, z + 0.3f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side + w - 0.6f, 0f, z - 0.3f), new Vector3(side + w, spring, z + 0.3f));
            KitParts.Arch(r, Rib, null, x0 + (end ? 0f : UnderKelp), x1 - (end ? 0f : UnderKelp), z, 0.3f, spring, 0f, crown - (end ? 0f : UnderKelp), member);
        }
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(side + 0.05f, 0f, front + 0.05f), w - 0.1f, back - front - 0.1f, rise + 0.2f, true, 1f, 6);
        KelpCourses(r, side + 0.05f, w - 0.1f, front + 0.05f, back - front - 0.1f, rise + 0.2f, 2 + v.age % 2, v.age == 3);
        EndPlates(r, mid, (x1 - x0) * 0.5f - member * 0.5f, back - 0.2f, spring, crown, float.NaN, 1f, (w - 0.1f) * 0.5f, rise + 0.2f);
        float benchX = v.door == 2 ? side + w - 1.35f : side + 0.15f;
        float workZ = awning ? Inset + 0.5f : front - 0.1f;
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(benchX, 0f, workZ), new Vector3(benchX + 0.25f, 0.7f, workZ + 0.5f));
        KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(benchX + 0.95f, 0f, workZ), new Vector3(benchX + 1.2f, 0.7f, workZ + 0.5f));
        KitBuildings.Slab(r, KitPart.Panel, Baleen, new Vector3(benchX - 0.05f, 0.7f, workZ - 0.05f), new Vector3(benchX + 1.25f, 0.78f, workZ + 0.55f));
        float blockX = v.door == 2 ? side + 0.75f : side + w - 0.75f;
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, new Vector3(blockX, 0.3f, workZ + 0.3f), new Vector3(0.9f, 0.6f, 0.9f), Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            float x = x0 + 0.5f + k * 0.35f;
            r.Begin(KitPart.Panel, Baleen);
            r.Add(SolidShape.Box, Baleen, new Vector3(x, 0.9f, back - 0.9f), new Vector3(0.28f, 1.8f, 0.05f), Quaternion.Euler(-12f, 0f, 0f));
        }
        if (awning)
        {
            float az0 = Inset + 0.1f, az1 = front + 0.2f;
            for (int s = -1; s <= 1; s += 2)
            {
                float px = mid + s * (w * 0.5f - 0.35f);
                KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(px - 0.2f, 0f, az0 - 0.2f), new Vector3(px + 0.2f, 0.25f, az0 + 0.2f));
                KitParts.Beam(r, Rib, new Vector3(px, 0.25f, az0), new Vector3(px, 2.1f, az0), 0.12f);
            }
            KitParts.Beam(r, Rib, new Vector3(mid - w * 0.5f + 0.35f, 2.1f, az0), new Vector3(mid + w * 0.5f - 0.35f, 2.1f, az0), 0.12f);
            float run = az1 - az0, fall = 2.45f - 2.15f, len = Mathf.Sqrt(run * run + fall * fall);
            r.Begin(KitPart.ShingleRoof, Kelp);
            r.Add(SolidShape.Box, Kelp, new Vector3(mid, (2.15f + 2.45f) * 0.5f, (az0 + az1) * 0.5f), new Vector3(w - 0.4f, 0.08f, len), Quaternion.Euler(Mathf.Atan2(fall, run) * Mathf.Rad2Deg * -1f, 0f, 0f));
        }
        r.Door(mid, WorkDoor, crown * 0.7f, z0);
        float wb = KitRecipe.Body + 0.05f, roomFront = (awning ? front + 0.25f : workZ + 0.8f) + wb, roomBack = back - WorkStockDeep - wb;
        InnerFloor(r, x0 + 0.1f, front + 0.1f, x1 - 0.1f, back - 0.25f);
        float under = UnderTheArches(w, rise, x1 - x0, spring, crown, member, long3), wide = UnderTheArches(w, rise, x1 - x0, spring, crown, member, false);
        RoomsUnder(r, mid, roomFront, roomBack, under, long3 ? wide : under, (front + back) * 0.5f, member);
        r.Threshold(new Vector3(mid - WorkWay, FloorTop, front - ThresholdOut), new Vector3(mid + WorkWay, FloorTop + KitRecipe.HeadRoom, roomFront + 0.05f), front);
        r.Block(SolidShape.Prism, Kelp, new Vector3(side, 0f, z0), new Vector3(side + w, rise + 0.2f, z0 + d));
    }

    const int WorkshopGrowth = 88;
    const float WorkAwningDeep = 1.8f, WorkDoor = 1.2f, WorkWay = 0.35f, WorkStockDeep = 1.15f;
}
