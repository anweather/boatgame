using UnityEngine;
using static BoneCityParts;

// The bone city's walls: faces of coursed vertebrae and of stacked drums with their openings left dark, a room walled in bone, a wall of baleen plates with its mats, and the plates and mats that close a gable.
public static class BoneCityWalls
{
    public static void DrumFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, params Vector4[] gaps) => DrumFace(r, lo, alongX, length, high, outward, seed, 1f, gaps);

    public static void DrumFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, float scale, params Vector4[] gaps)
    {
        r.Begin(KitPart.Wall, Vertebra);
        float course = CourseHigh * scale, apart = DrumApart * scale;
        Dark(r, lo, alongX, outward, gaps);
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.AlongY;
        int rows = Mathf.RoundToInt(high / course), k = 0;
        var turn = alongX ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.Euler(0f, 0f, 90f);
        for (int j = 0; j < rows; j++)
        {
            float y = (j + 0.5f) * high / rows, shift = j % 2 == 0 ? 0.25f : 0.5f;
            for (float a = shift * apart; a < length - 0.2f * scale; a += apart, k++)
            {
                float half = 0.2f * scale;
                if (System.Array.Exists(gaps, g => a + half > g.x && a - half < g.y && y + half > g.z && y - half < g.w)) continue;
                float size = Mathf.Lerp(0.34f, 0.46f, Seeded.Unit(seed, DrumFrom + k)) * scale, off = outward * 0.05f;
                var at = alongX ? new Vector3(lo.x + a, y, lo.z + off) : new Vector3(lo.x + off, y, lo.z + a);
                r.Add(SolidShape.Round, Vertebra, at, new Vector3(size, 0.14f, size), turn);
            }
        }
        r.Bones = BoneForm.Fitted;
    }

    public static void ParapetDrum(KitRecipe r, Vector3 at, int seed)
    {
        float u = Seeded.Unit(seed, ParapetFrom);
        if (u < 0.12f) return;
        float size = Mathf.Lerp(0.34f, 0.5f, u);
        r.Add(SolidShape.Round, Vertebra, at + Vector3.up * (size * 0.38f + 0.12f), new Vector3(size, size * 0.75f, size), Quaternion.identity);
    }

    public static void BoneWalled(KitRecipe r, float x0, float z0, float w, float d, float high, int seed, float door = float.NaN, float doorHalf = 0f)
    {
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongY;
        int k = 0;
        foreach (var (cx, cz) in new[] { (x0 + QuoinIn, z0 + QuoinIn), (x0 + w - QuoinIn, z0 + QuoinIn) })
            for (float y = 0f; y < high - 0.2f; y += CourseHigh, k++)
            {
                float size = Mathf.Lerp(0.5f, 0.74f, Seeded.Unit(seed, QuoinFrom + k));
                r.Add(SolidShape.Round, Vertebra, new Vector3(cx, y + CourseHigh * 0.5f, cz), new Vector3(size, CourseHigh - 0.04f, size), Quaternion.identity);
            }
        r.Bones = BoneForm.Fitted;
        float ribY = Mathf.Lerp(0.9f, high - 0.6f, Seeded.Unit(seed, QuoinFrom + 99));
        if (float.IsNaN(door)) KitParts.Beam(r, Rib, new Vector3(x0 + 0.5f, ribY, z0 - 0.04f), new Vector3(x0 + w - 0.5f, ribY + 0.12f, z0 - 0.04f), 0.13f);
        else
        {
            if (door - doorHalf - x0 > 1f) KitParts.Beam(r, Rib, new Vector3(x0 + 0.5f, ribY, z0 - 0.04f), new Vector3(door - doorHalf, ribY + 0.05f, z0 - 0.04f), 0.13f);
            if (x0 + w - door - doorHalf > 1f) KitParts.Beam(r, Rib, new Vector3(door + doorHalf, ribY + 0.07f, z0 - 0.04f), new Vector3(x0 + w - 0.5f, ribY + 0.12f, z0 - 0.04f), 0.13f);
        }
        KitParts.Beam(r, Rib, new Vector3(x0 - 0.04f, ribY + 0.3f, z0 + 0.6f), new Vector3(x0 - 0.04f, ribY + 0.15f, z0 + d - 0.6f), 0.13f);
        r.Begin(KitPart.Footing, Shingle);
        foreach (var (a, b, alongX, sgn) in new[] { (new Vector3(x0 + w * 0.5f, 0f, z0), w, true, -1f), (new Vector3(x0 + w * 0.5f, 0f, z0 + d), w, true, 1f), (new Vector3(x0, 0f, z0 + d * 0.5f), d, false, -1f), (new Vector3(x0 + w, 0f, z0 + d * 0.5f), d, false, 1f) })
        {
            var at = a + (alongX ? new Vector3(0f, 0.1f, sgn * 0.08f) : new Vector3(sgn * 0.08f, 0.1f, 0f));
            var size = alongX ? new Vector3(b - 0.1f, 0.12f, 0.36f) : new Vector3(0.36f, 0.12f, b - 0.1f);
            var turn = alongX ? Quaternion.Euler(sgn * -28f, 0f, 0f) : Quaternion.Euler(0f, 0f, sgn * 28f);
            if (!alongX || sgn > 0f || float.IsNaN(door))
            {
                r.Add(SolidShape.Box, Shingle, at, size, turn);
                continue;
            }
            float l0 = x0 + 0.05f, l1 = door - doorHalf, r0 = door + doorHalf, r1 = x0 + w - 0.05f;
            if (l1 - l0 > 0.2f) r.Add(SolidShape.Box, Shingle, new Vector3((l0 + l1) * 0.5f, at.y, at.z), new Vector3(l1 - l0, size.y, size.z), turn);
            if (r1 - r0 > 0.2f) r.Add(SolidShape.Box, Shingle, new Vector3((r0 + r1) * 0.5f, at.y, at.z), new Vector3(r1 - r0, size.y, size.z), turn);
        }
    }

    static void CoursedFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, params Vector4[] gaps) => CoursedFace(r, lo, alongX, length, high, outward, seed, CourseLong, gaps);

    public static void CoursedFace(KitRecipe r, Vector3 lo, bool alongX, float length, float high, float outward, int seed, float block, params Vector4[] gaps)
    {
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.Plain;
        int rows = Mathf.RoundToInt(high / CourseHigh);
        for (int j = 0; j < rows; j++)
        {
            float y0 = j * CourseHigh, y1 = y0 + CourseHigh - CourseJoint;
            float shift = j % 2 == 0 ? 0f : block * 0.5f, runFrom = -1f, runTo = -1f;
            for (float a = -shift; a < length; a += block)
            {
                float s = Mathf.Max(a, 0.02f), e = Mathf.Min(a + block - CourseJoint, length - 0.02f);
                if (e - s < 0.1f) continue;
                if (System.Array.Exists(gaps, g => e > g.x && s < g.y && y1 > g.z && y0 < g.w))
                {
                    BedJoint(r, lo, alongX, outward, y0, runFrom, runTo);
                    runFrom = -1f;
                    continue;
                }
                float proud = CourseProud * (0.6f + 0.8f * Seeded.Unit(seed, j * 97 + Mathf.RoundToInt(a * 10f)));
                float deep = proud + CourseBed, off = outward * (proud - deep * 0.5f), m = (s + e) * 0.5f;
                var at = alongX ? new Vector3(lo.x + m, (y0 + y1) * 0.5f, lo.z + off) : new Vector3(lo.x + off, (y0 + y1) * 0.5f, lo.z + m);
                var size = alongX ? new Vector3(e - s, y1 - y0, deep) : new Vector3(deep, y1 - y0, e - s);
                r.Add(SolidShape.Box, Vertebra, at, size, Quaternion.identity);
                if (runFrom < 0f) runFrom = Mathf.Max(s - CourseJoint, 0f);
                runTo = Mathf.Min(e + CourseJoint, length);
            }
            BedJoint(r, lo, alongX, outward, y0, runFrom, runTo);
        }
        Dark(r, lo, alongX, outward, gaps);
        r.Bones = BoneForm.Fitted;
    }

    static void Dark(KitRecipe r, Vector3 lo, bool alongX, float outward, Vector4[] gaps)
    {
        r.Begin(KitPart.Wall, CityLooks.Opening);
        foreach (var g in gaps)
        {
            if (g.z < 0.05f) continue;
            float mid = (g.x + g.y) * 0.5f, back = -outward * OpeningIn;
            var at = alongX ? new Vector3(lo.x + mid, (g.z + g.w) * 0.5f, lo.z + back) : new Vector3(lo.x + back, (g.z + g.w) * 0.5f, lo.z + mid);
            var size = alongX ? new Vector3(g.y - g.x, g.w - g.z, 0.02f) : new Vector3(0.02f, g.w - g.z, g.y - g.x);
            r.Add(SolidShape.Box, CityLooks.Opening, at, size, Quaternion.identity);
        }
    }

    static void BedJoint(KitRecipe r, Vector3 lo, bool alongX, float outward, float y0, float from, float to)
    {
        if (from < 0f || to - from < 0.05f) return;
        float back = -outward * CourseBed * 0.5f, mid = (from + to) * 0.5f;
        var at = alongX ? new Vector3(lo.x + mid, y0 + CourseHigh * 0.5f, lo.z + back) : new Vector3(lo.x + back, y0 + CourseHigh * 0.5f, lo.z + mid);
        var size = alongX ? new Vector3(to - from, CourseHigh, CourseBed) : new Vector3(CourseBed, CourseHigh, to - from);
        r.Add(SolidShape.Box, Shingle, at, size, Quaternion.identity);
    }

    const float OpeningIn = 0.04f;
    const int ParapetFrom = 120, QuoinFrom = 121, DrumFrom = 122;
    const float DrumApart = 0.47f;
    const float QuoinIn = 0.18f, CourseHigh = 0.43f, CourseLong = 0.62f, CourseJoint = 0.09f, CourseProud = 0.1f, CourseBed = 0.2f;
    const float GableRail = 0.4f, GableRailWide = 0.68f;

    public static void PlateWall(KitRecipe r, Vector3 lo, bool alongX, float length, float y0, float high, float outward, float gapFrom, float gapTo, float plateGap = PlateGap, float matTo = float.NaN)
    {
        Vector3 P(float along, float y, float off) => alongX ? new Vector3(lo.x + along, y, lo.z + off) : new Vector3(lo.x + off, y, lo.z + along);
        Vector3 S(float along, float y, float off) => alongX ? new Vector3(along, y, off) : new Vector3(off, y, along);
        float gapLo = gapFrom - (alongX ? lo.x : lo.z), gapHi = gapTo - (alongX ? lo.x : lo.z);
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((length + plateGap) / (PlateWide + plateGap));
        float from = (length - (n * (PlateWide + plateGap) - plateGap)) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + plateGap), b = a + PlateWide;
            if (gapHi > gapLo && b > gapLo && a < gapHi) continue;
            float top = y0 + high - (i % 2 == 1 ? PlateRagged : 0f) - (plateGap > PlateGap && i % 3 == 2 ? PlateRagged * 2f : 0f);
            r.Add(SolidShape.Box, Baleen, P((a + b) * 0.5f, (y0 + top) * 0.5f, 0f), S(PlateWide, top - y0, PlateThick * 2f), Quaternion.identity);
        }
        float mat = -outward * MatBehind, rail = outward * (PlateThick + 0.035f);
        r.Begin(KitPart.Panel, Rye);
        float matLo = float.IsNaN(matTo) ? y0 + high * 0.055f : y0 - 0.02f, matHi = float.IsNaN(matTo) ? y0 + high * 0.905f : matTo;
        foreach (var (a, b) in Spans(length, gapLo, gapHi))
            r.Add(SolidShape.Box, Rye, P((a + b) * 0.5f, (matLo + matHi) * 0.5f, mat), S(b - a, matHi - matLo, 0.04f), Quaternion.identity);
        r.Begin(KitPart.Beam, Rib);
        foreach (var (a, b) in Spans(length, gapLo, gapHi))
            r.Add(SolidShape.Box, Rib, P((a + b) * 0.5f, y0 + RailHigh, rail), S(b - a, 0.09f, 0.07f), Quaternion.identity);
    }

    public static float RoofUnder(float x0, float wide, float rise, int bends, float x)
    {
        float half = wide * 0.5f, t = Mathf.Clamp01(1f - Mathf.Abs(x - x0 - half) / half) * bends;
        int b = Mathf.Min(bends - 1, Mathf.FloorToInt(t));
        float y0 = rise * Mathf.Sin((float)b / bends * Mathf.PI * 0.5f), y1 = rise * Mathf.Sin((b + 1f) / bends * Mathf.PI * 0.5f);
        return Mathf.Lerp(y0, y1, t - b);
    }

    public static void RoofGable(KitRecipe r, float x0, float wide, float rise, int bends, float eave, float z, float from, float to, bool acrossZ = false)
    {
        r.Begin(KitPart.Panel, Rye);
        float half = wide * 0.5f, mid = x0 + half;
        Vector3 P(float along, float y, float plane) => acrossZ ? new Vector3(plane, y, along) : new Vector3(along, y, plane);
        for (int side = -1; side <= 1; side += 2)
            for (int b = 0; b < bends; b++)
            {
                float xa = mid + side * half * (1f - (float)b / bends), xb = mid + side * half * (1f - (b + 1f) / bends);
                float lo = Mathf.Max(Mathf.Min(xa, xb) - FillOverlap, from), hi = Mathf.Min(Mathf.Max(xa, xb) + FillOverlap, to);
                if (hi - lo < 0.02f) continue;
                float ya = eave + RoofUnder(x0, wide, rise, bends, lo), yb = eave + RoofUnder(x0, wide, rise, bends, hi);
                r.Box(Rye, Vector3.Min(P(lo, eave - GableFillUnder, z - 0.02f), P(hi, Mathf.Min(ya, yb), z + 0.02f)), Vector3.Max(P(lo, eave - GableFillUnder, z - 0.02f), P(hi, Mathf.Min(ya, yb), z + 0.02f)));
                float dx = hi - lo, dy = yb - ya, len = Mathf.Sqrt(dx * dx + dy * dy), deep = Mathf.Abs(dy) + 0.06f;
                var down = new Vector3(dy, -dx, 0f) / Mathf.Max(len, 1e-4f) * (deep * 0.5f);
                if (down.y > 0f) down = -down;
                var centre = P((lo + hi) * 0.5f + down.x, (ya + yb) * 0.5f + down.y, z);
                if (acrossZ) r.Add(SolidShape.Box, Rye, centre, new Vector3(0.04f, deep, len + 0.02f), Quaternion.Euler(-Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, 0f, 0f));
                else r.Add(SolidShape.Box, Rye, centre, new Vector3(len + 0.02f, deep, 0.04f), Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg));
            }
    }

    const float GableFillUnder = 0.02f, FillOverlap = 0.06f;

    static (float, float)[] Spans(float length, float gapLo, float gapHi) =>
        gapHi > gapLo ? new[] { (0.05f, gapLo), (gapHi, length - 0.05f) } : new[] { (0.05f, length - 0.05f) };

    public static void GablePlates(KitRecipe r, float mid, float half, float z, float spring, float crown, bool alongX = true, float matBehind = 0f, float plateGap = PlateGap)
    {
        if (matBehind != 0f) GableMat(r, mid, half, z + matBehind, spring, crown, alongX);
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((half * 2f + plateGap) / (PlateWide + plateGap));
        float from = mid - (n * (PlateWide + plateGap) - PlateGap) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float a = from + i * (PlateWide + plateGap), b = a + PlateWide;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - (i % 2 == 1 ? PlateRagged : 0f);
            if (top <= spring + 0.2f) continue;
            if (alongX) r.Box(Baleen, new Vector3(a, spring, z - PlateThick), new Vector3(b, top, z + PlateThick));
            else r.Box(Baleen, new Vector3(z - PlateThick, spring, a), new Vector3(z + PlateThick, top, b));
        }
        if (matBehind == 0f) return;
        r.Begin(KitPart.Beam, Rib);
        float railY = spring + crown * GableRail, railHalf = half * GableRailWide, railZ = z - Mathf.Sign(matBehind) * (PlateThick + 0.05f);
        if (alongX) r.Box(Rib, new Vector3(mid - railHalf, railY, railZ - 0.04f), new Vector3(mid + railHalf, railY + 0.1f, railZ + 0.04f));
        else r.Box(Rib, new Vector3(railZ - 0.04f, railY, mid - railHalf), new Vector3(railZ + 0.04f, railY + 0.1f, mid + railHalf));
    }

    static void GableMat(KitRecipe r, float mid, float half, float z, float spring, float crown, bool alongX)
    {
        r.Begin(KitPart.Panel, Rye);
        for (int i = 0; i < GableMatStrips; i++)
        {
            float a = mid - half * 0.9f + half * 1.8f * i / GableMatStrips, b = a + half * 1.8f / GableMatStrips;
            float top = Mathf.Min(ArchHigh(mid, half, spring, crown, a), ArchHigh(mid, half, spring, crown, b)) - 0.1f;
            if (top <= spring + 0.2f) continue;
            if (alongX) r.Box(Rye, new Vector3(a, spring, z - 0.02f), new Vector3(b, top, z + 0.02f));
            else r.Box(Rye, new Vector3(z - 0.02f, spring, a), new Vector3(z + 0.02f, top, b));
        }
    }
}
