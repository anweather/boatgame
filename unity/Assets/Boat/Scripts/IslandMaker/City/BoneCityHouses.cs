using UnityEngine;
using static BoneCityParts;

// The bone city's rib house in its four blueprints: low with its end to the street, tall with a loft, its side to the street under a lifted eave, and two houses side by side; each rib arches on vertebra feet under kelp laid to the ground.
public static class BoneCityHouses
{
    public static void House(KitRecipe r)
    {
        var v = r.variant;
        int blueprint = v.tall * 2 + v.extra;
        if (!HouseFits(blueprint, r.frontage, r.depth)) blueprint = LowEndOn;
        float full = r.frontage - Inset * 2f, grown = Seeded.Unit(r.seed, HouseGrowth), other = Seeded.Unit(r.seed, HouseGrowth + 10);
        switch (blueprint)
        {
            case Loft:
            {
                float w = full * Mathf.Lerp(0.92f, 1f, grown), side = Inset + (full - w) * 0.5f, d = Mathf.Min(r.depth - Inset * 2f, 8.4f);
                float rise = Mathf.Lerp(LoftLowest, LoftHighest, other), mid = side + w * 0.5f;
                float door = v.door == 2 ? side + w - 1.25f : side + 1.25f;
                ArchHouse(r, side, w, d, rise, 3, door, 2 + v.age % 3, v.age >= 2, false);
                LoftDoor(r, mid, Inset + EndArchIn + 0.2f, rise);
                LoftFloor(r, side, w, d, rise);
                break;
            }
            case SideOn:
                SideOnHouse(r, grown, other);
                break;
            case Double:
            {
                float half = (full + 0.6f) * 0.5f, d = Mathf.Min(r.depth - Inset * 2f, Mathf.Lerp(6.6f, 7.8f, grown));
                float riseA = Mathf.Lerp(3f, 3.4f, other), riseB = Mathf.Lerp(3.4f, 3f, grown);
                float doorA = Inset + half * (v.door == 2 ? 0.62f : 0.38f), doorB = Inset + half - 0.6f + half * (v.door == 0 ? 0.38f : 0.62f);
                ArchHouse(r, Inset, half, d, riseA, 2, doorA, 2 + v.age % 2, v.age == 3, false);
                ArchHouse(r, Inset + half - 0.6f, half, d, riseB, 2, doorB, 2 + (v.age + 1) % 2, false, false);
                break;
            }
            default:
            {
                bool backRoom = Seeded.Unit(r.seed, BackRoomFrom) < BackRoomShare && r.depth - Inset * 2f >= BackRoomMain + BackRoomDeep;
                float w = full * Mathf.Lerp(LowNarrowest, LowWidest, grown), side = Inset + (full - w) * 0.5f;
                float d = Mathf.Min(Mathf.Min(r.depth - Inset * 2f - (backRoom ? BackRoomDeep : 0f), 6.8f), Mathf.Lerp(LowShortest, 6.8f, other));
                ArchHouse(r, side, w, d, 3f, 2, side + v.DoorAt(0.4f, w - 0.4f, 0.9f), 2 + v.age % 3, v.age >= 2, backRoom);
                break;
            }
        }
    }

    public const int LowEndOn = 0, Loft = 1, SideOn = 2, Double = 3;

    public static bool HouseFits(int blueprint, float frontage, float depth) => blueprint switch
    {
        Loft => depth - Inset * 2f >= 8.4f,
        SideOn => frontage - Inset * 2f >= SideOnShortest && depth - Inset * 2f >= 4f,
        Double => frontage - Inset * 2f >= DoubleNarrowest && depth - Inset * 2f >= 6.6f,
        _ => true,
    };

    static void ArchHouse(KitRecipe r, float side, float w, float d, float rise, int ribs, float door, int courses, bool renewed, bool backRoom)
    {
        float front = Inset + EndArchIn, back = Inset + d - EndArchIn, spring = 0.4f, crown = rise - 0.4f, member = 0.28f;
        float x0 = side + 0.3f, x1 = side + w - 0.3f;
        for (int i = 0; i < ribs; i++)
        {
            float z = front + (back - front) * i / (ribs - 1);
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side, 0f, z - 0.3f), new Vector3(side + 0.6f, spring, z + 0.3f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(side + w - 0.6f, 0f, z - 0.3f), new Vector3(side + w, spring, z + 0.3f));
            bool end = i == 0 || i == ribs - 1;
            KitParts.Arch(r, Rib, null, x0 + (end ? 0f : UnderKelp), x1 - (end ? 0f : UnderKelp), z, 0.3f, spring, 0f, crown - (end ? 0f : UnderKelp), member);
        }
        float roofFrom = front + 0.05f, roofDeep = back - front - 0.1f;
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(side + 0.05f, 0f, roofFrom), w - 0.1f, roofDeep, rise + 0.2f, true, 1f, 6);
        KelpCourses(r, side + 0.05f, w - 0.1f, roofFrom, roofDeep, rise + 0.2f, courses, renewed);
        SidesLit(r, new Vector3(side + 0.05f, 0f, roofFrom), w - 0.1f, roofDeep, rise + 0.2f, 6, true);
        float inner = (x1 - x0) * 0.5f - member * 0.5f;
        EndPlates(r, side + w * 0.5f, inner, front + 0.2f, spring, crown, door, -1f, (w - 0.1f) * 0.5f, rise + 0.2f);
        EndPlates(r, side + w * 0.5f, inner, back - 0.2f, spring, crown, float.NaN, 1f, (w - 0.1f) * 0.5f, rise + 0.2f);
        float roomFront = front + 0.2f + MatBehind + 0.02f + BoneDoors.Folded + KitRecipe.Body, roomBack = back - 0.2f - MatBehind - 0.04f - KitRecipe.Body;
        float roomHalf = UnderTheArches(w, rise, x1 - x0, spring, crown, member, ribs > 2);
        float mid = side + w * 0.5f;
        InnerFloor(r, x0 + 0.1f, front + 0.25f, x1 - 0.1f, back - 0.25f);
        if (!float.IsNaN(door))
        {
            Entry(r, door, front + 0.2f, 0.9f, 1.9f, roomFront);
            r.Door(door, 0.9f, 1.9f, Inset);
            RoomsUnder(r, mid, roomFront, roomBack, roomHalf, ribs > 2 ? UnderTheArches(w, rise, x1 - x0, spring, crown, member, false) : roomHalf, (front + back) * 0.5f, member);
        }
        if (backRoom)
        {
            float z0 = Inset + d + 0.1f, z1 = Inset + d + BackRoomDeep - 0.15f, bw = w * BackRoomWide, bx = side + (w - bw) * 0.5f;
            KitParts.Arch(r, Rib, null, bx, bx + bw, z0 + 0.1f, 0.15f, 0f, 0f, BackRoomHigh, 0.12f);
            KitParts.Arch(r, Rib, null, bx, bx + bw, z1, 0.15f, 0f, 0f, BackRoomHigh, 0.12f);
            KitParts.ShingleRoof(r, Kelp, null, new Vector3(bx - 0.05f, 0f, z0), bw + 0.1f, z1 - z0, BackRoomHigh + 0.1f, true, 1f, 4);
            EndPlates(r, bx + bw * 0.5f, bw * 0.5f - 0.1f, z1 - 0.12f, 0f, BackRoomHigh - 0.05f, float.NaN, 1f);
        }
        r.Block(SolidShape.Prism, Kelp, new Vector3(side, 0f, Inset), new Vector3(side + w, rise + 0.2f, Inset + d + (backRoom ? BackRoomDeep : 0f)));
    }

    static void LoftDoor(KitRecipe r, float mid, float z, float rise)
    {
        float sill = rise * LoftSill, top = sill + 1f;
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(mid - 0.4f, sill, z - 0.1f), new Vector3(mid + 0.4f, top, z - 0.06f));
        r.Window(new Vector3(mid - 0.4f, sill, z - 0.1f - KitParts.WindowProud), new Vector3(mid + 0.4f, top, z - 0.1f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, sill - 0.15f, z - 0.25f), new Vector3(mid + 0.6f, sill, z - 0.06f));
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.6f, top, z - 0.2f), new Vector3(mid + 0.6f, top + 0.12f, z - 0.06f));
        for (int s = -1; s <= 1; s += 2)
            KitBuildings.Slab(r, KitPart.Post, Rib, new Vector3(mid + s * 0.46f - 0.05f, sill, z - 0.2f), new Vector3(mid + s * 0.46f + 0.05f, top, z - 0.06f));
        float foot = Mathf.Max(z - 1.1f, LadderFootIn);
        for (int s = -1; s <= 1; s += 2)
            KitParts.Beam(r, Rib, new Vector3(mid + s * 0.28f, 0f, foot), new Vector3(mid + s * 0.28f, sill, z - 0.2f), 0.08f);
        for (float y = 0.35f; y < sill - 0.1f; y += 0.35f)
        {
            float at = Mathf.Lerp(foot, z - 0.2f, y / sill);
            KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(mid - 0.28f, y, at - 0.03f), new Vector3(mid + 0.28f, y + 0.05f, at + 0.03f));
        }
    }

    static void LoftFloor(KitRecipe r, float side, float w, float d, float rise)
    {
        float sill = rise * LoftSill - 0.02f, roofHalf = (w - 0.1f) * 0.5f, roof = rise + 0.2f;
        float reach = roofHalf * (1f - 2f / Mathf.PI * Mathf.Asin(Mathf.Min(1f, (sill + 0.1f) / roof))) - 0.05f, mid = side + w * 0.5f;
        float z0 = Inset + EndArchIn + 0.3f, z1 = Inset + d - EndArchIn - 0.3f;
        r.Within = true;
        r.Begin(KitPart.Floor, Rib);
        r.Bones = BoneForm.Plain;
        for (float x = mid - reach + LoftSlat * 0.5f; x < mid + reach - LoftSlat * 0.5f; x += LoftSlat + LoftSlatGap)
            r.Box(Rib, new Vector3(x - LoftSlat * 0.5f, sill - 0.06f, z0), new Vector3(x + LoftSlat * 0.5f, sill, z1));
        r.Box(Rib, new Vector3(mid - reach, sill - 0.16f, z0 + 0.4f), new Vector3(mid + reach, sill - 0.06f, z0 + 0.52f));
        r.Box(Rib, new Vector3(mid - reach, sill - 0.16f, z1 - 0.52f), new Vector3(mid + reach, sill - 0.06f, z1 - 0.4f));
        r.Bones = BoneForm.Fitted;
        r.Within = false;
    }

    const float LoftSlat = 0.14f, LoftSlatGap = 0.05f;

    static void SideOnHouse(KitRecipe r, float grown, float other)
    {
        var v = r.variant;
        float full = r.frontage - Inset * 2f, len = Mathf.Max(SideOnShortest, full * Mathf.Lerp(0.78f, 1f, grown)), x0 = Inset + (full - len) * (v.door == 0 ? 0f : v.door == 2 ? 1f : 0.5f);
        float deep = Mathf.Min(r.depth - Inset * 2f, Mathf.Lerp(4.2f, 4.6f, other)), rise = Mathf.Lerp(2.9f, 3.2f, other), z0 = Inset;
        float spring = 0.4f, crown = rise - 0.4f, member = 0.28f;
        int ribs = len > 7.5f ? 4 : 3;
        for (int i = 0; i < ribs; i++)
        {
            float x = x0 + EndArchIn + (len - EndArchIn * 2f) * i / (ribs - 1);
            bool end = i == 0 || i == ribs - 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, z0), new Vector3(x + 0.3f, spring, z0 + 0.6f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x - 0.3f, 0f, z0 + deep - 0.6f), new Vector3(x + 0.3f, spring, z0 + deep));
            KitParts.Arch(r, Rib, null, z0 + 0.3f + (end ? 0f : UnderKelp), z0 + deep - 0.3f - (end ? 0f : UnderKelp), x, 0.3f, spring, 0f, crown - (end ? 0f : UnderKelp), member, false);
        }
        float zMid = z0 + deep * 0.5f, inner = (deep - 0.6f) * 0.5f - member * 0.5f;
        float doorAt = x0 + len * Mathf.Lerp(0.28f, 0.72f, Seeded.Unit(r.seed, SideDoorFrom));
        float second = Seeded.Unit(r.seed, SideSecondFrom);
        float otherAt = doorAt < x0 + len * 0.5f ? Mathf.Max(x0 + len * 0.8f, doorAt + SecondDoorApart) : Mathf.Min(x0 + len * 0.2f, doorAt - SecondDoorApart);
        doorAt = ClearOfArches(doorAt, x0, len, ribs);
        otherAt = ClearOfArches(otherAt, x0, len, ribs);
        bool two = second < 0.4f && Mathf.Abs(otherAt - doorAt) >= SecondDoorApart;
        GappedRoof(r, new Vector3(x0 + EndArchIn, 0f, z0 + 0.05f), len - EndArchIn * 2f, deep - 0.1f, rise + 0.2f, 6, GapBelow, two ? new[] { doorAt, otherAt } : new[] { doorAt });
        SidesLit(r, new Vector3(x0 + EndArchIn, 0f, z0 + 0.05f), deep - 0.1f, len - EndArchIn * 2f, rise + 0.2f, 6, false, two ? new[] { doorAt, otherAt } : new[] { doorAt });
        SidePlates(r, x0 + EndArchIn + 0.2f, zMid, inner, spring, crown, 1f, (deep - 0.1f) * 0.5f, rise + 0.2f);
        SidePlates(r, x0 + len - EndArchIn - 0.2f, zMid, inner, spring, crown, -1f, (deep - 0.1f) * 0.5f, rise + 0.2f);
        float roomX0 = x0 + EndArchIn + 0.2f + PlateThick + KitRecipe.Body + 0.05f, roomX1 = x0 + len - EndArchIn - 0.2f - PlateThick - KitRecipe.Body - 0.05f;
        float roomHalf = UnderTheArches(deep, rise, deep - 0.6f, spring, crown, member, ribs > 2);
        InnerFloor(r, x0 + EndArchIn + 0.25f, z0 + 0.3f, x0 + len - EndArchIn - 0.25f, z0 + deep - 0.3f);
        float roomFront = Mathf.Max(zMid - roomHalf, z0 + 0.1f + HoodDeep + KitRecipe.Body + 0.05f);
        r.Room(new Vector3(roomX0, FloorTop, roomFront), new Vector3(roomX1, FloorTop + KitRecipe.HeadRoom, zMid + roomHalf));
        LiftedEave(r, doorAt, z0, roomFront);
        r.Door(doorAt, 0.9f, 1.9f, Inset);
        if (two)
        {
            LiftedEave(r, otherAt, z0, roomFront);
            r.Door(otherAt, 0.9f, 1.9f, Inset);
        }
        else if (second < 0.8f) SmokeGap(r, otherAt, zMid, rise);
        r.Block(SolidShape.Box, Kelp, new Vector3(x0, 0f, z0), new Vector3(x0 + len, rise + 0.2f, z0 + deep));
    }

    static float ClearOfArches(float at, float x0, float len, int ribs)
    {
        for (int i = 0; i < ribs; i++)
        {
            float x = x0 + EndArchIn + (len - EndArchIn * 2f) * i / (ribs - 1);
            if (Mathf.Abs(at - x) < DoorFromArch) at = x + (at >= x ? DoorFromArch : -DoorFromArch);
        }
        return Mathf.Clamp(at, x0 + EndArchIn + DoorFromArch, x0 + len - EndArchIn - DoorFromArch);
    }

    const float DoorFromArch = 1.15f;

    static void LiftedEave(KitRecipe r, float x, float z0, float roomFront)
    {
        KitParts.Arch(r, Rib, Vertebra, x - GapHalf, x + GapHalf, z0 + 0.15f, 0.2f, 0f, 0.3f, HoodHigh + 0.15f, 0.16f);
        r.Begin(KitPart.Panel, Kelp);
        for (int s = -1; s <= 1; s += 2)
            r.Box(Kelp, new Vector3(x + s * GapHalf - 0.05f, 0f, z0 + 0.1f), new Vector3(x + s * GapHalf + 0.05f, HoodHigh, z0 + 0.1f + HoodDeep));
        r.Begin(KitPart.ShingleRoof, Kelp);
        r.Add(SolidShape.Box, Kelp, new Vector3(x, HoodHigh + 0.05f + HoodDeep * 0.07f, z0 + 0.1f + HoodDeep * 0.5f), new Vector3(GapHalf * 2f + 0.2f, 0.1f, HoodDeep + 0.15f), Quaternion.Euler(-8f, 0f, 0f));
        Entry(r, x, z0 + 0.35f, 0.9f, 1.9f, roomFront);
    }

    const float HoodHigh = 2.15f, HoodDeep = 1.2f, GapBelow = 2.2f;

    static void GappedRoof(KitRecipe r, Vector3 lo, float run, float deep, float rise, int bends, float below, float[] gaps)
    {
        r.Begin(KitPart.ShingleRoof, Kelp);
        float half = deep * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int b = 0; b < bends; b++)
            {
                float t0 = (float)b / bends, t1 = (b + 1f) / bends;
                float x0 = half - half * t0, x1 = half - half * t1;
                float y0 = rise * Mathf.Sin(t0 * Mathf.PI * 0.5f), y1 = rise * Mathf.Sin(t1 * Mathf.PI * 0.5f);
                float dx = x1 - x0, dy = y1 - y0, len0 = Mathf.Sqrt(dx * dx + dy * dy), len = len0 + KitParts.RoofThick * 2f;
                float angle = Mathf.Atan2(dy, -dx) * Mathf.Rad2Deg, up = len0 > 1e-5f ? KitParts.RoofThick / len0 : 0f;
                float mz = half + side * ((x0 + x1) * 0.5f + dx * up), my = (y0 + y1) * 0.5f + dy * up + KitParts.RoofThick * 0.5f;
                var turn = Quaternion.Euler(side < 0 ? -angle : angle, 0f, 0f);
                var spans = new System.Collections.Generic.List<(float, float)> { (0f, run) };
                if (side < 0 && y0 < below)
                    foreach (float g in gaps)
                    {
                        float a = g - lo.x - GapHalf, c = g - lo.x + GapHalf;
                        var next = new System.Collections.Generic.List<(float, float)>();
                        foreach (var (p, q) in spans)
                        {
                            if (a > p) next.Add((p, Mathf.Min(q, a)));
                            if (c < q) next.Add((Mathf.Max(p, c), q));
                        }
                        spans = next;
                    }
                foreach (var (p, q) in spans)
                {
                    if (q - p < 0.05f) continue;
                    int tris = Mathf.Max(1, Mathf.CeilToInt(len / KitParts.ShingleCourse)) * Mathf.Max(1, Mathf.CeilToInt((q - p) / KitParts.ShingleTab)) * 2 + 4;
                    r.Add(SolidShape.Box, Kelp, lo + new Vector3((p + q) * 0.5f, my, mz), new Vector3(q - p, KitParts.RoofThick, len), turn, tris, KitParts.ShingleCourse);
                }
            }
    }

    const float GapHalf = 0.6f;

    static void SidesLit(KitRecipe r, Vector3 lo, float span, float run, float rise, int bends, bool ridgeAlongZ, float[] gaps = null)
    {
        float half = span * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int b = 0; b < bends; b++)
            {
                float t0 = (float)b / bends, t1 = (b + 1f) / bends;
                float x0 = half - half * t0, x1 = half - half * t1;
                float y0 = rise * Mathf.Sin(t0 * Mathf.PI * 0.5f), y1 = rise * Mathf.Sin(t1 * Mathf.PI * 0.5f);
                if (y1 <= SidesLow || y0 >= SidesTop) continue;
                float u0 = Mathf.InverseLerp(y0, y1, Mathf.Max(y0, SidesLow)), u1 = Mathf.InverseLerp(y0, y1, Mathf.Min(y1, SidesTop));
                float xa = Mathf.Lerp(x0, x1, u0), xb = Mathf.Lerp(x0, x1, u1), ya = Mathf.Lerp(y0, y1, u0), yb = Mathf.Lerp(y0, y1, u1);
                float dx = xb - xa, dy = yb - ya, len = Mathf.Sqrt(dx * dx + dy * dy);
                if (len < SidesLeast) continue;
                float across = half + side * (xa + xb) * 0.5f + side * dy / len * SidesOut, y = (ya + yb) * 0.5f - dx / len * SidesOut;
                float angle = Mathf.Atan2(dy, -dx) * Mathf.Rad2Deg;
                var spans = new System.Collections.Generic.List<(float, float)> { (SidesEndIn, run - SidesEndIn) };
                if (side < 0 && gaps != null)
                    foreach (float g in gaps)
                    {
                        float a = g - lo.x - GapHalf - SidesClear, c = g - lo.x + GapHalf + SidesClear;
                        var next = new System.Collections.Generic.List<(float, float)>();
                        foreach (var (p, q) in spans)
                        {
                            if (a > p) next.Add((p, Mathf.Min(q, a)));
                            if (c < q) next.Add((Mathf.Max(p, c), q));
                        }
                        spans = next;
                    }
                foreach (var (p, q) in spans)
                {
                    if (q - p < SidesLeast) continue;
                    if (ridgeAlongZ) r.Glow(SolidShape.Box, CityLooks.Glow, lo + new Vector3(across, y, (p + q) * 0.5f), new Vector3(len, SidesThick, q - p), Quaternion.Euler(0f, 0f, side < 0 ? angle : -angle));
                    else r.Glow(SolidShape.Box, CityLooks.Glow, lo + new Vector3((p + q) * 0.5f, y, across), new Vector3(q - p, SidesThick, len), Quaternion.Euler(side < 0 ? -angle : angle, 0f, 0f));
                }
            }
    }

    public const float SidesLow = 0.45f, SidesTop = 2f, SidesOut = KitParts.RoofThick + 0.03f, SidesThick = 0.02f, SidesEndIn = 0.15f, SidesClear = 0.15f, SidesLeast = 0.2f;

    static void SmokeGap(KitRecipe r, float x, float z, float rise)
    {
        float top = rise + 0.2f;
        for (int s = -1; s <= 1; s += 2)
            KitParts.Beam(r, Rib, new Vector3(x + s * 0.45f, top - 0.2f, z), new Vector3(x + s * 0.45f, top + 0.2f, z), 0.08f);
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(x - 0.45f, top - 0.05f, z - 0.55f), new Vector3(x + 0.45f, top + 0.18f, z + 0.55f));
        r.Begin(KitPart.ShingleRoof, Kelp);
        r.Add(SolidShape.Prism, Kelp, new Vector3(x, top + 0.3f, z), new Vector3(1.3f, 0.3f, 1.5f), Quaternion.identity);
    }

    static void SidePlates(KitRecipe r, float x, float mid, float half, float spring, float crown, float inward = float.NaN, float roofHalf = 1f, float roofRise = 0f)
    {
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((half * 2f + PlateGap) / (PlateWide + PlateGap));
        float from = mid - (n * (PlateWide + PlateGap) - PlateGap) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + PlateGap), b = a + PlateWide;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - (i % 2 == 1 ? PlateRagged : 0f);
            if (top > 0.3f) r.Box(Baleen, new Vector3(x - PlateThick, 0f, a), new Vector3(x + PlateThick, top, b));
        }
        if (float.IsNaN(inward)) return;
        r.Begin(KitPart.Panel, Rye);
        float matX = x + inward * (PlateThick + 0.005f);
        for (int i = 0; i < GableMatStrips; i++)
        {
            float a = mid - half * 0.92f + half * 1.84f * i / GableMatStrips, b = a + half * 1.84f / GableMatStrips;
            float top = Mathf.Max(Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - 0.12f, roofRise * Mathf.Sin(Mathf.Clamp01(1f - Mathf.Abs((a + b) * 0.5f - mid) / roofHalf) * Mathf.PI * 0.5f) - 0.06f);
            if (top > SideMatFrom + 0.1f) r.Box(Rye, new Vector3(Mathf.Min(matX, matX + inward * 0.03f), SideMatFrom, a), new Vector3(Mathf.Max(matX, matX + inward * 0.03f), top, b));
        }
    }

    const int HouseGrowth = 81, BackRoomFrom = 89, SideDoorFrom = 91, SideSecondFrom = 92;
    const float LoftLowest = 4.5f, LoftHighest = 5.1f, LoftSill = 0.52f, SideOnShortest = 6.6f, DoubleNarrowest = 6.6f, BackRoomShare = 0.4f, SecondDoorApart = 2.2f, LadderFootIn = 0.1f;
    const float LowNarrowest = 0.78f, LowWidest = 0.95f, LowShortest = 5.4f;
    const float BackRoomMain = 6.2f, BackRoomDeep = 2.2f, BackRoomWide = 0.75f, BackRoomHigh = 1.5f;
    const float SideMatFrom = 1.95f;
}
