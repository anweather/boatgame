using UnityEngine;

// What the bone city's buildings share: the bones' looks, the baleen plates and lit strips of a hump's end, the kelp's courses, the doorway in its rib frame with its threshold, and the clear room under the arches.
public static class BoneCityParts
{
    public const string Rib = "bone.rib", Vertebra = "bone.vertebra", Sand = "bone.bonesand", Shingle = "bone.shingle", Baleen = "bone.baleen", Kelp = "bone.kelp", Rye = "bone.rye", SplitFish = "bone.fish", Soot = "bone.soot";
    public const float Inset = 0.3f;
    public const float UnderKelp = 0.45f;
    public const float LightGap = 0.2f, CourseKick = 14f;
    public const float EndArchIn = 0.15f, PlateWide = 0.28f, PlateGap = 0.1f, PlateThick = 0.06f, PlateRagged = 0.12f, MatBehind = 0.22f, RailHigh = 1.05f, DoorJamb = 0.12f, Lintel = 0.15f;

    public static float ArchHigh(float mid, float half, float spring, float crown, float x)
    {
        float t = (x - mid) / half;
        return t * t >= 1f ? spring : spring + crown * Mathf.Sqrt(1f - t * t);
    }

    public static void EndPlates(KitRecipe r, float mid, float half, float z, float spring, float crown, float door, float outward = -1f, float roofHalf = 0f, float roofRise = 0f)
    {
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((half * 2f + PlateGap) / (PlateWide + PlateGap));
        float from = mid - (n * (PlateWide + PlateGap) - PlateGap) * 0.5f;
        float doorHalf = 0.45f + DoorJamb + 0.02f, over = 1.9f + Lintel;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + PlateGap), b = a + PlateWide;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b));
            if (top <= 0.3f) continue;
            bool atDoor = !float.IsNaN(door) && b > door - doorHalf && a < door + doorHalf;
            if (i % 2 == 1) top -= PlateRagged;
            if (!atDoor) r.Box(Baleen, new Vector3(a, 0f, z - PlateThick), new Vector3(b, top, z + PlateThick));
            else if (top > over + 0.2f) r.Box(Baleen, new Vector3(Mathf.Max(a, door - doorHalf), over, z - PlateThick), new Vector3(Mathf.Min(b, door + doorHalf), top, z + PlateThick));
        }
        float matLo = z - outward * MatBehind - 0.02f, railLo = z + outward * (PlateThick + 0.035f) - 0.035f;
        r.Begin(KitPart.Panel, Rye);
        for (int i = 0; i < GableMatStrips; i++)
        {
            float a = mid - half * 0.92f + half * 1.84f * i / GableMatStrips, b = a + half * 1.84f / GableMatStrips;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - 0.12f;
            if (roofRise > 0f) top = Mathf.Max(top, roofRise * Mathf.Sin(Mathf.Clamp01(1f - Mathf.Abs((a + b) * 0.5f - mid) / roofHalf) * Mathf.PI * 0.5f) - 0.06f);
            if (top <= 0.5f) continue;
            bool atDoor = !float.IsNaN(door) && b > door - doorHalf && a < door + doorHalf;
            if (!atDoor) r.Box(Rye, new Vector3(a, 0.2f, matLo), new Vector3(b, top, matLo + 0.04f));
            else
            {
                if (a < door - doorHalf) r.Box(Rye, new Vector3(a, 0.2f, matLo), new Vector3(door - doorHalf, top, matLo + 0.04f));
                if (b > door + doorHalf) r.Box(Rye, new Vector3(door + doorHalf, 0.2f, matLo), new Vector3(b, top, matLo + 0.04f));
                if (top > over + 0.05f) r.Box(Rye, new Vector3(Mathf.Max(a, door - doorHalf), over, matLo), new Vector3(Mathf.Min(b, door + doorHalf), top, matLo + 0.04f));
            }
        }
        if (roofRise > 0f) StripsLit(r, mid, half, z - outward * StripsIn, spring, crown, float.IsNaN(door) ? float.NaN : door, doorHalf);
        float railHalf = half * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((RailHigh - spring) / crown, 2f)));
        r.Begin(KitPart.Beam, Rib);
        if (float.IsNaN(door)) r.Box(Rib, new Vector3(mid - railHalf, RailHigh, railLo), new Vector3(mid + railHalf, RailHigh + 0.09f, railLo + 0.07f));
        else
        {
            r.Box(Rib, new Vector3(mid - railHalf, RailHigh, railLo), new Vector3(door - doorHalf, RailHigh + 0.09f, railLo + 0.07f));
            r.Box(Rib, new Vector3(door + doorHalf, RailHigh, railLo), new Vector3(mid + railHalf, RailHigh + 0.09f, railLo + 0.07f));
        }
    }

    static void StripsLit(KitRecipe r, float mid, float half, float z, float spring, float crown, float door, float doorHalf)
    {
        float from = mid - half * StripsAcross, to = mid + half * StripsAcross;
        int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / StripsPane));
        float each = (to - from) / n;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * each, b = a + each;
            if (!float.IsNaN(door))
            {
                if (b > door - doorHalf && a < door + doorHalf)
                {
                    if (a < door - doorHalf) b = door - doorHalf;
                    else if (b > door + doorHalf) a = door + doorHalf;
                    else continue;
                }
            }
            float top = Mathf.Min(StripsTop, Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - StripsUnderArch);
            if (top - StripsLow < StripsLeast || b - a < StripsLeast) continue;
            r.Window(new Vector3(a, StripsLow, z - StripsThick * 0.5f), new Vector3(b, top, z + StripsThick * 0.5f));
        }
    }

    const float StripsIn = 0.12f, StripsAcross = 0.86f, StripsPane = 0.6f, StripsLow = 0.45f, StripsTop = 2f, StripsUnderArch = 0.15f, StripsThick = 0.02f, StripsLeast = 0.2f;
    public const float UnderArchLeast = 0.3f, FloorTop = 0.02f, SillHigh = 0.07f, FootHalf = 0.3f;

    public static float UnderTheArches(float w, float rise, float span, float spring, float crown, float member, bool middleArch, float underKelp = UnderKelp)
    {
        float want = KitRecipe.HeadRoom + 0.05f, roofHalf = (w - 0.1f) * 0.5f, roof = rise + 0.2f;
        float under = roofHalf * (1f - 2f / Mathf.PI * Mathf.Asin(Mathf.Min(1f, want / roof))) - KitRecipe.Body - 0.05f;
        if (middleArch)
        {
            float ha = span * 0.5f - underKelp, c = crown - underKelp, t = Mathf.Clamp01((want + member * 0.5f - spring) / c);
            under = Mathf.Min(under, ha * Mathf.Sqrt(1f - t * t) - member * 0.5f - KitRecipe.Body - 0.05f);
        }
        return Mathf.Max(0f, under);
    }

    public static void RoomsUnder(KitRecipe r, float mid, float z0, float z1, float underArch, float wide, float archZ, float member, bool walled = true)
    {
        float high = FloorTop + KitRecipe.HeadRoom, a = archZ - FootHalf - KitRecipe.Body - 0.05f, b = archZ + FootHalf + KitRecipe.Body + 0.05f;
        if (underArch < UnderArchLeast && a - z0 >= 0.6f)
        {
            r.Room(new Vector3(mid - wide, FloorTop, z0), new Vector3(mid + wide, high, a), walled);
            return;
        }
        if (wide <= underArch + 0.05f || a - z0 < 0.6f || z1 - b < 0.6f)
        {
            r.Room(new Vector3(mid - underArch, FloorTop, z0), new Vector3(mid + underArch, high, z1), walled);
            return;
        }
        r.Room(new Vector3(mid - wide, FloorTop, z0), new Vector3(mid + wide, high, a), walled);
        r.Room(new Vector3(mid - underArch, FloorTop, a), new Vector3(mid + underArch, high, b), walled);
        r.Room(new Vector3(mid - wide, FloorTop, b), new Vector3(mid + wide, high, z1), walled);
    }

    public static void InnerFloor(KitRecipe r, float x0, float z0, float x1, float z1)
    {
        r.Within = true;
        KitParts.Floor(r, Shingle, new Vector3(x0, 0f, z0), new Vector3(x1, FloorTop, z1));
        r.Within = false;
    }

    public static void Entry(KitRecipe r, float door, float z, float wide, float high, float roomFront, float jambs = DoorJamb)
    {
        float half = wide * 0.5f;
        KitParts.Post(r, Rib, new Vector3(door - half - jambs * 0.5f, 0f, z), high + Lintel, jambs);
        KitParts.Post(r, Rib, new Vector3(door + half + jambs * 0.5f, 0f, z), high + Lintel, jambs);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(door - half - jambs - 0.1f, high, z - 0.08f), new Vector3(door + half + jambs + 0.1f, high + Lintel, z + 0.08f));
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongX;
        r.Box(Vertebra, new Vector3(door - half, 0f, z - 0.14f), new Vector3(door + half, SillHigh, z + 0.14f));
        r.Bones = BoneForm.Fitted;
        BoneDoors.InAFrame(r, door, z, wide, high, jambs);
        r.Threshold(new Vector3(door - half + KitRecipe.AtTheDoor, FloorTop, z - ThresholdOut), new Vector3(door + half - KitRecipe.AtTheDoor, FloorTop + high, roomFront + 0.05f), z - 0.14f);
    }

    public const float ThresholdOut = 0.9f;

    public static void EnterBy(KitRecipe r, float door, float face, float wide, float high, float roomFront, float lintel = Lintel)
    {
        float half = wide * 0.5f;
        r.near.RemoveAll(q =>
        {
            if (q.look != CityLooks.Opening) return false;
            q.Bounds(out var lo, out var hi);
            return hi.x > door - half - 0.05f && lo.x < door + half + 0.05f && hi.z > face - 0.6f && lo.z < face + 1.2f && lo.y < high;
        });
        BoneDoors.InAWall(r, door, face, wide, high, roomFront);
        r.Threshold(new Vector3(door - half + KitRecipe.AtTheDoor, FloorTop, face - ThresholdOut), new Vector3(door + half - KitRecipe.AtTheDoor, FloorTop + Mathf.Max(high, KitRecipe.HeadRoom), roomFront + 0.05f), face);
    }

    public static void WalledRoom(KitRecipe r, float x0, float z0, float x1, float z1, float wall)
    {
        InnerFloor(r, x0 + wall, z0 + wall, x1 - wall, z1 - wall);
        float b = KitRecipe.Body + 0.05f;
        r.Room(new Vector3(x0 + wall + b, FloorTop, z0 + wall + b), new Vector3(x1 - wall - b, FloorTop + KitRecipe.HeadRoom, z1 - wall - b));
    }

    public static void Doorway(KitRecipe r, float door, float z, float wide, float high)
    {
        float half = wide * 0.5f;
        KitParts.Post(r, Rib, new Vector3(door - half - DoorJamb * 0.5f, 0f, z), high + Lintel, DoorJamb);
        KitParts.Post(r, Rib, new Vector3(door + half + DoorJamb * 0.5f, 0f, z), high + Lintel, DoorJamb);
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(door - half - DoorJamb - 0.1f, high, z - 0.08f), new Vector3(door + half + DoorJamb + 0.1f, high + Lintel, z + 0.08f));
        KitBuildings.Slab(r, KitPart.Wall, CityLooks.Opening, new Vector3(door - half, 0f, z + 0.6f), new Vector3(door + half, high, z + 0.65f));
    }

    public static void KelpCourses(KitRecipe r, float x, float wide, float z, float deep, float rise, int courses, bool renewed, float y0 = 0f)
    {
        r.Begin(KitPart.ShingleRoof, Kelp);
        float half = wide * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int k = 0; k <= courses; k++)
            {
                float t = (courses - 0.5f) / (courses + 0.5f) * (k + 0.5f) / (courses + 0.5f);
                float along = half * (1f - t), y = rise * Mathf.Sin(t * Mathf.PI * 0.5f);
                float slope = Mathf.Atan2(rise * Mathf.PI * 0.5f * Mathf.Cos(t * Mathf.PI * 0.5f), half) * Mathf.Rad2Deg;
                var at = new Vector3(x + half + side * along, y0 + y + KitParts.RoofThick + 0.03f, z + deep * 0.5f);
                float kick = slope + CourseKick;
                r.Add(SolidShape.Box, Kelp, at, new Vector3(0.45f, 0.1f, deep + 0.1f), Quaternion.Euler(0f, 0f, side < 0 ? kick : -kick));
            }
        if (!renewed) return;
        for (int side = -1; side <= 1; side += 2)
            r.Box(Kelp, new Vector3(side < 0 ? x - 0.06f : x + wide - 0.1f, 0f, z), new Vector3(side < 0 ? x + 0.1f : x + wide + 0.06f, 0.4f, z + deep));
    }

    public const int FrontGrowth = 140;
    public const int RackGrowth = 104;
    public const float RackFrond = 0.42f;

    public static void Hump(KitRecipe r, float x0, float z0, float w, float d, float rise, int ribs, float door, float sunk = 0f, float under = UnderKelp, bool entered = false)
    {
        float front = z0 + EndArchIn, back = z0 + d - EndArchIn, spring = 0.4f - sunk, crown = rise - 0.4f, member = 0.28f;
        float ax0 = x0 + 0.3f, ax1 = x0 + w - 0.3f;
        for (int i = 0; i < ribs; i++)
        {
            float z = front + (back - front) * i / (ribs - 1);
            bool end = i == 0 || i == ribs - 1;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0, -sunk, z - 0.3f), new Vector3(x0 + 0.6f, spring, z + 0.3f));
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0 + w - 0.6f, -sunk, z - 0.3f), new Vector3(x0 + w, spring, z + 0.3f));
            KitParts.Arch(r, Rib, null, ax0 + (end ? 0f : under), ax1 - (end ? 0f : under), z, 0.3f, spring, 0f, crown - (end ? 0f : under), member);
        }
        KitParts.ShingleRoof(r, Kelp, null, new Vector3(x0 + 0.05f, -sunk, front + 0.05f), w - 0.1f, back - front - 0.1f, rise + 0.2f, true, 1f, 6);
        float inner = (ax1 - ax0) * 0.5f - member * 0.5f;
        if (sunk <= 0f)
        {
            EndPlates(r, x0 + w * 0.5f, inner, front + 0.2f, spring, crown, door, -1f, entered ? (w - 0.1f) * 0.5f : 0f, entered ? rise + 0.2f : 0f);
            if (!float.IsNaN(door) && !entered) Doorway(r, door, front + 0.2f, 0.9f, 1.9f);
            if (!float.IsNaN(door) && entered)
            {
                float roomFront = front + 0.2f + MatBehind + 0.02f + BoneDoors.Folded + KitRecipe.Body, roomBack = back - 0.2f - MatBehind - 0.04f - KitRecipe.Body, mid = x0 + w * 0.5f;
                InnerFloor(r, ax0 + 0.1f, front + 0.25f, ax1 - 0.1f, back - 0.25f);
                Entry(r, door, front + 0.2f, 0.9f, 1.9f, roomFront);
                float under0 = UnderTheArches(w, rise, ax1 - ax0, spring, crown, member, ribs > 2, under), wide = UnderTheArches(w, rise, ax1 - ax0, spring, crown, member, false);
                RoomsUnder(r, mid, roomFront, roomBack, under0, ribs > 2 ? wide : under0, (front + back) * 0.5f, member);
            }
        }
        else EndPlates(r, x0 + w * 0.5f, inner, front + 0.2f, spring, crown, float.NaN);
        EndPlates(r, x0 + w * 0.5f, inner, back - 0.2f, spring, crown, float.NaN, 1f, entered ? (w - 0.1f) * 0.5f : 0f, entered ? rise + 0.2f : 0f);
    }

    public const int HutRibs = 6;
    public const float RibTipsOver = 0.45f, HeapLayerFrom = 0.12f, HutDoorHigh = 1.9f, PorchDeep = 1.3f, PorchMat = 0.85f, DoorInFromFoot = 0.05f;
    public const int GableMatStrips = 7;
    public const float FishApart = 0.19f, FishTail = 0.08f, FishBody = 0.26f, FishHead = 0.09f, FishWide = 0.15f;

    public static void HungCatch(KitRecipe r, float x0, float x1, float y, float z, int fish)
    {
        KitParts.Beam(r, Rib, new Vector3(x0, y, z), new Vector3(x1, y, z), 0.06f);
        r.Begin(KitPart.Panel, SplitFish);
        int n = Mathf.RoundToInt(fish * LandingFishApart / FishApart);
        for (int i = 0; i < n; i++)
        {
            float x = x0 + 0.12f + i * FishApart;
            if (x > x1 - 0.1f) break;
            float u = Seeded.Unit(r.seed, FrontGrowth + 600 + i), size = Mathf.Lerp(0.8f, 1.15f, u), top = y - 0.05f;
            var sway = Quaternion.Euler(0f, (u - 0.5f) * 30f, (u - 0.5f) * 8f);
            float tail = FishTail * size, body = FishBody * size, head = FishHead * size, wide = FishWide * size;
            foreach (float lobe in new[] { -1f, 1f })
                r.Add(SolidShape.Box, SplitFish, new Vector3(x + lobe * wide * 0.2f, top - tail * 0.45f, z), new Vector3(wide * 0.22f, tail * 1.1f, 0.02f), sway * Quaternion.Euler(0f, 0f, -lobe * 28f));
            r.Add(SolidShape.Pyramid, SplitFish, new Vector3(x, top - tail - body * 0.5f + 0.01f, z), new Vector3(wide, body, 0.03f), sway);
            r.Add(SolidShape.Box, SplitFish, new Vector3(x, top - tail - body - head * 0.5f + 0.02f, z), new Vector3(wide * 0.85f, head, 0.035f), sway);
        }
    }

    public const float FillIn = 0.3f;
    public const int RoofBends = 6;
    public const float StoreBlock = 3.1f;
    public const float LandingFishApart = 0.28f;
}
