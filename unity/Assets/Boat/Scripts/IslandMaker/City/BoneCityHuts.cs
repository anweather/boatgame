using UnityEngine;
using static BoneCityParts;

// The bone city's kelp hut, the poor's house: short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low rib porch at its door; one alone or two sharing a porch.
public static class BoneCityHuts
{
    public static void KelpHut(KitRecipe r)
    {
        var v = r.variant;
        bool pair = v.extra == 1 && HutFits(PairOfHuts, r.frontage);
        float grown = Seeded.Unit(r.seed, HutGrowth), high = v.tall == 1 ? 2.8f : 2.4f;
        float deepest = (r.depth - 1.6f) * 0.5f - 0.2f;
        if (!pair)
        {
            float most = Mathf.Min(r.frontage * 0.5f - Inset - 0.1f, deepest), reach = most * Mathf.Lerp(HutSmallest, 1f, grown);
            float cx = r.frontage * 0.5f + (v.door - 1) * (r.frontage * 0.5f - Inset - 0.1f - reach), cz = r.depth - Inset - most - 0.1f;
            float faceAt = HutBody(r, cx, cz, reach, high, 1 + v.age % 3, r.seed);
            float pz = Mathf.Max(Inset + 0.15f, faceAt - PorchDeep);
            HutPorch(r, cx - PorchHalf, cx + PorchHalf, pz, faceAt, PorchMat);
            if (v.extra == 1)
            {
                r.Begin(KitPart.Panel, Rye);
                r.Box(Rye, new Vector3(cx - 0.62f, 0.5f, pz - 0.02f), new Vector3(cx - 0.3f, 1.6f, pz + 0.02f));
            }
            r.Door(cx, 0.9f, HutDoorHigh, Inset);
            r.Block(SolidShape.Cone, Kelp, new Vector3(cx - reach, 0f, cz - reach), new Vector3(cx + reach, high + HutApexOver, cz + reach));
            return;
        }
        float room = r.frontage - Inset * 2f - PairApart, mostPair = Mathf.Min(room * 0.25f - 0.1f, deepest);
        float reachA = mostPair * Mathf.Lerp(PairSmallest, 1f, grown), reachB = mostPair * Mathf.Lerp(PairSmallest, 1f, Seeded.Unit(r.seed, HutGrowth + 1));
        float highB = high + (Seeded.Unit(r.seed, HutGrowth + 2) < 0.5f ? -0.2f : 0.2f);
        float cxA = Inset + 0.1f + reachA, cxB = r.frontage - Inset - 0.1f - reachB;
        float back = r.depth - Inset - 0.1f, czA = back - mostPair, czB = back - mostPair - (mostPair - reachB) * Seeded.Unit(r.seed, HutGrowth + 3);
        float faceA = HutBody(r, cxA, czA, reachA, high, 1 + v.age % 3, r.seed), faceB = HutBody(r, cxB, czB, reachB, highB, 1 + (v.age + 1) % 3, r.seed + 1);
        float face = Mathf.Min(faceA, faceB), porchZ = Mathf.Max(Inset + 0.15f, face - PorchDeep);
        HutPorch(r, cxA - PorchHalf, cxA + PorchHalf, porchZ, face, 0f);
        HutPorch(r, cxB - PorchHalf, cxB + PorchHalf, porchZ, face, 0f);
        KitParts.Panel(r, Kelp, new Vector3(cxA - 0.85f, PorchHigh + 0.02f, porchZ - 0.1f), new Vector3(cxB + 0.85f, PorchHigh + 0.12f, face));
        MatFringe(r, cxA - 0.85f, cxB + 0.85f, porchZ - 0.1f, PorchHigh + 0.02f, r.seed);
        foreach (var (cx, f) in new[] { (cxA, faceA), (cxB, faceB) })
            if (f > face + 0.05f) KitParts.Panel(r, Kelp, new Vector3(cx - 0.55f, PorchHigh + 0.02f, face), new Vector3(cx + 0.55f, PorchHigh + 0.14f, f));
        if (v.door != 1)
        {
            r.Begin(KitPart.Panel, Rye);
            float x = v.door == 0 ? cxA + 0.9f : cxB - 0.9f;
            r.Box(Rye, new Vector3(x - 0.16f, 0.5f, porchZ - 0.02f), new Vector3(x + 0.16f, 1.6f, porchZ + 0.02f));
        }
        r.Door(cxA, 0.9f, HutDoorHigh, Inset);
        r.Door(cxB, 0.9f, HutDoorHigh, Inset);
        r.Block(SolidShape.Cone, Kelp, new Vector3(cxA - reachA, 0f, Mathf.Min(czA - reachA, czB - reachB)), new Vector3(cxB + reachB, Mathf.Max(high, highB) + HutApexOver, back));
    }

    public const int SingleHut = 0, PairOfHuts = 1;

    public static bool HutFits(int blueprint, float frontage) =>
        blueprint % 2 == SingleHut || frontage - Inset * 2f >= PairNarrowest;

    static float HutBody(KitRecipe r, float cx, float cz, float reach, float high, int layers, int seed)
    {
        float apex = high + HutApexOver;
        r.Begin(KitPart.Footing, Vertebra);
        for (int i = 0; i < HutStones; i++)
        {
            float a = -Mathf.PI * 0.5f + Mathf.PI * 2f * (i + 0.5f) / HutStones, ring = reach - 0.2f;
            if (Mathf.Min(i + 0.5f, HutStones - i - 0.5f) * Mathf.PI * 2f * ring / HutStones < HutGapHalf + 0.1f) continue;
            float size = 0.34f + 0.08f * Seeded.Unit(seed, HutGrowth + 10 + i);
            r.Add(SolidShape.Round, Vertebra, new Vector3(cx + Mathf.Cos(a) * ring, size * 0.4f, cz + Mathf.Sin(a) * ring), new Vector3(size, size * 0.8f, size), Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f));
        }
        var top = new Vector3(cx, apex - HutRibsUnder, cz);
        for (int i = 0; i < HutRibs; i++)
        {
            float a = Mathf.PI * 2f * i / HutRibs;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var foot = new Vector3(cx, 0.2f, cz) + way * (reach - HutLining - 0.05f);
            var bend = new Vector3(cx, HutShoulder, cz) + way * (HeapReach(reach, apex, HutShoulder) - HutLining);
            HutRib(r, foot, bend, 0.14f, HutRibWaist);
            HutRib(r, bend, top + (top - bend).normalized * RibTipsOver, 0.12f, RibTipShare);
        }
        float faceAt = cz - reach + DoorInFromFoot;
        float pointFrom = HutShoulder + HutPointAbove;
        HeapRing(r, cx, cz, reach, apex, 0f, HutDoorHigh + Lintel, 0f, HutBands);
        HeapRing(r, cx, cz, reach, apex, HutDoorHigh + Lintel, pointFrom, 0f, 1);
        for (int k = 0; k < layers; k++)
        {
            float from = HutShoulder * (HeapLayerFrom + HeapLayerApart * k);
            HeapRing(r, cx, cz, reach, apex, from, from + HutCourseHigh, HutCourseOut, 1);
        }
        r.Begin(KitPart.Panel, Kelp);
        float wide = HeapReach(reach, apex, pointFrom) * 2f + 0.1f;
        r.Add(SolidShape.Cone, Kelp, new Vector3(cx, (pointFrom + apex) * 0.5f, cz), new Vector3(wide, apex - pointFrom, wide), Quaternion.identity);
        float hole = Mathf.Min(HoleDeep, apex - pointFrom), holeWide = wide * hole / (apex - pointFrom) + HoleOut * 2f;
        r.Glow(SolidShape.Cone, CityLooks.SmokeHole, new Vector3(cx, apex - hole * 0.5f + HoleOut, cz), new Vector3(holeWide, hole, holeWide), Quaternion.identity);
        float head = HeapReach(reach, apex, KitRecipe.HeadRoom + 0.05f) - HutLining - 0.08f;
        float across = Mathf.Max(0.3f, Mathf.Min(head, reach - HutStonesIn) / Mathf.Sqrt(2f) - KitRecipe.Body);
        InnerFloor(r, cx - reach * 0.7f, cz - reach * 0.7f, cx + reach * 0.7f, cz + reach * 0.7f);
        r.Room(new Vector3(cx - across, FloorTop, cz - across), new Vector3(cx + across, FloorTop + KitRecipe.HeadRoom, cz + across));
        Entry(r, cx, faceAt + 0.12f, 0.9f, HutDoorHigh, cz - across);
        return faceAt;
    }

    static void HutRib(KitRecipe r, Vector3 from, Vector3 to, float thick, float tip)
    {
        r.Begin(KitPart.Beam, Rib);
        var d = to - from;
        r.Add(SolidShape.Round, Rib, (from + to) * 0.5f, new Vector3(thick, d.magnitude, thick), Quaternion.FromToRotation(Vector3.up, d.normalized), 0, tip);
    }

    static float HeapReach(float reach, float apex, float y)
    {
        float foot = reach * HutFootIn, shoulder = Mathf.Min(foot, HutShoulderReach);
        if (y <= HutShoulder)
        {
            float t = Mathf.Max(0f, y) / HutShoulder;
            return foot - (foot - shoulder) * t * t;
        }
        float u = Mathf.Clamp01((y - HutShoulder) / Mathf.Max(0.1f, apex - HutShoulder));
        return shoulder * (1f - u) * (1f + HutBelly * u);
    }

    static void HeapRing(KitRecipe r, float cx, float cz, float reach, float apex, float from, float to, float out_, int bands)
    {
        r.Begin(KitPart.Panel, Kelp);
        var bones = r.Bones;
        var laid = out_ > 0f ? BoneForm.OverARow : BoneForm.InARow;
        for (int b = 0; b < bands; b++)
        {
            float y0 = from + (to - from) * b / bands, y1 = from + (to - from) * (b + 1) / bands;
            float r0 = HeapReach(reach, apex, y0) - HeapThick + out_, r1 = HeapReach(reach, apex, y1) - HeapThick + out_, rm = (r0 + r1) * 0.5f;
            float slope = Mathf.Atan2(r0 - r1, y1 - y0) * Mathf.Rad2Deg, len = Mathf.Sqrt((r0 - r1) * (r0 - r1) + (y1 - y0) * (y1 - y0)) + 0.08f;
            float arc = Mathf.PI * 2f * rm / HutSectors;
            for (int i = 0; i < HutSectors; i++)
            {
                float fromDoor = Mathf.Min(i, HutSectors - 1 - i) * arc;
                if (y0 < HutDoorHigh + Lintel && fromDoor < HutGapHalf) continue;
                float a = -Mathf.PI * 0.5f + Mathf.PI * 2f * (i + 0.5f) / HutSectors;
                var at = new Vector3(cx + Mathf.Cos(a) * rm, (y0 + y1) * 0.5f, cz + Mathf.Sin(a) * rm);
                var turn = Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f) * Quaternion.Euler(-slope, 0f, 0f);
                bool atTheDoor = y0 < HutDoorHigh + Lintel + HeapThick && fromDoor - arc < HutGapHalf;
                r.Bones = atTheDoor ? BoneForm.Fitted : laid;
                r.Add(SolidShape.Box, Kelp, at, new Vector3(arc * HeapOverlap, len, HeapThick * 2f), turn);
            }
        }
        r.Bones = bones;
    }

    const int HutSectors = 12, HutBands = 2, HutStones = 9;
    const float HutStonesIn = 0.34f;
    public const float HoleDeep = 0.35f, HoleOut = 0.03f;
    const float PorchHigh = 2.05f, PorchHalf = 0.75f;
    const float HeapThick = 0.06f, HeapOverlap = 1.08f, HutShoulder = 1.95f, HutShoulderReach = 1.27f, HutBelly = 0.3f, HutPointAbove = 0.45f, HutApexOver = 0.9f, HutRibsUnder = 0.3f, HutCourseHigh = 0.45f, HutFootIn = 0.93f, HutCourseOut = 0.05f, HutRibWaist = 0.85f, RibTipShare = 0.6f, HutLining = 0.17f, HutGapHalf = 0.5f;

    static void HutPorch(KitRecipe r, float x0, float x1, float z0, float z1, float mat)
    {
        float mid = (x0 + x1) * 0.5f;
        KitParts.Arch(r, Rib, Vertebra, x0, x1, z0, 0.15f, 0f, 0.3f, PorchHigh - 0.3f, 0.12f);
        KitParts.Arch(r, Rib, Vertebra, x0, x1, z1, 0.15f, 0f, 0.3f, PorchHigh - 0.3f, 0.12f);
        if (mat <= 0f) return;
        r.Begin(KitPart.Panel, Kelp);
        float crown = PorchHigh + PorchHump, drop = crown - PorchMatFoot, half = mat + 0.02f, len = Mathf.Sqrt(half * half + drop * drop) + 0.06f;
        float tilt = Mathf.Atan2(drop, half) * Mathf.Rad2Deg;
        for (int side = -1; side <= 1; side += 2)
            r.Add(SolidShape.Box, Kelp, new Vector3(mid + side * half * 0.5f, (crown + PorchMatFoot) * 0.5f, (z0 - 0.1f + z1) * 0.5f), new Vector3(len, 0.1f, z1 - z0 + 0.1f), Quaternion.Euler(0f, 0f, -side * tilt));
    }

    const float PorchHump = 0.22f, PorchMatFoot = 1.6f;

    static void MatFringe(KitRecipe r, float x0, float x1, float z, float under, int seed)
    {
        r.Begin(KitPart.Panel, Kelp);
        int n = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / FringeWide));
        float each = (x1 - x0) / n;
        for (int i = 0; i < n; i++)
        {
            float hang = FringeShortest + (FringeLongest - FringeShortest) * Seeded.Unit(seed, HutGrowth + 40 + i);
            r.Box(Kelp, new Vector3(x0 + i * each, under - hang, z - 0.03f), new Vector3(x0 + (i + 1) * each - 0.03f, under + 0.04f, z + 0.03f));
        }
    }

    const float FringeWide = 0.35f, FringeShortest = 0.08f, FringeLongest = 0.22f;
    const int HutGrowth = 82;
    const float PairApart = 0.4f, PairNarrowest = 6.6f, HutSmallest = 1f, PairSmallest = 0.9f, HeapLayerApart = 0.24f;
}
