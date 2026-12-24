using UnityEngine;

// The bone city's door leaves (C62, the owner: "We need doors on the houses that opens if you interact and it's unlocked"), in its guide's stuff: a house's, a shop's and the inn's a rib frame faced with baleen plates edge to edge, the plates' tops a little uneven, as its ends are; a kelp hut's a rib frame with a rye mat lashed over it, as its porch's mat; a store's driftwood planks (the shared worn plank, bought as the yard's are) on two rib ledges and a brace; each hung at one jamb of its doorway (KitLeaf): in a framed doorway behind the mat beside it, so it folds back flat against the mat (Folded: the room starts that much further in), in a walled one at the wall's inner face, and a kelp hut's at the front of its jambs, swinging out under its porch (OntoItsPorch), as the hut has no room inside to swing it; with a rope latch cord hung out through it by its free edge while it is unlocked and, locked with nobody in, a rib bar laid across the doorway outside in rope loops at either jamb. InAFrame and InAWall are called where a recipe makes an entered doorway (in place of the rye mat rolled over the lintel it replaces), Store where a store's door is drawn.
public static class BoneDoors
{
    public enum Stuff { Plates, Mat, Planks }

    public const float Thick = 0.035f, Frame = 0.05f, Face = 0.012f, PlateWide = 0.2f, PlateGap = 0.008f, PlateRagged = 0.05f, MidRail = 0.45f;
    public const int Shaves = 4, Planes = 12;
    public static readonly float[] Splits = { 0f, 0.2f, -0.2f, 0.4f, -0.4f };
    public const float OutEnough = 60f, Shave = 0.06f, PlaneStep = 0.03f, Beside = 1f, MatNear = 0.5f, Folded = Thick * 2f + 0.015f;
    public const float FootOver = 0.02f, BehindJamb = 0.01f, BeforeRoom = 0.01f, BeforeOpening = 0.005f;
    public const float CordLong = 0.3f, CordThick = 0.025f, CordIn = 0.12f, CordHigh = 1.05f;
    public const float BarHigh = 0.9f, BarThick = 0.08f, BarPast = 0.16f, Loop = 0.03f;
    public const float PlankWide = 0.22f, PlankGap = 0.006f, PlankFace = 0.02f, LedgeHigh = 0.25f;
    const int Salt = 6201, Ragged = 6211;
    const string Rib = "bone.rib", Baleen = "bone.baleen", Rye = "bone.rye";

    public static Stuff StuffOf(KitRecipe r) => r.type == "kelp hut" ? Stuff.Mat : r.type == "oil store" || r.type == "bone store" ? Stuff.Planks : Stuff.Plates;

    public static string WordOf(KitRecipe r) => StuffOf(r) switch
    {
        Stuff.Mat => "mat",
        Stuff.Planks => "planks",
        _ => "baleen",
    };

    public static string NameOf(Stuff s) => s switch
    {
        Stuff.Mat => "rye mat door leaf",
        Stuff.Planks => "driftwood door leaf",
        _ => "baleen door leaf",
    };

    public static KitRecipe Leaf(Stuff stuff, float wide, float high, int seed)
    {
        var r = new KitRecipe("bone", NameOf(stuff), BuildingRole.Furniture, false, wide, Thick, seed);
        if (stuff == Stuff.Planks)
        {
            r.Begin(KitPart.Plank, CityLooks.WornPlank);
            int n = Mathf.Max(2, Mathf.RoundToInt(wide / PlankWide));
            float each = wide / n;
            for (int i = 0; i < n; i++)
                r.Box(CityLooks.WornPlank, new Vector3(i * each + PlankGap * 0.5f, 0f, -Thick), new Vector3((i + 1) * each - PlankGap * 0.5f, high, -Thick + PlankFace));
            r.Begin(KitPart.Beam, Rib);
            foreach (float y in new[] { LedgeHigh, high - LedgeHigh - Frame })
                r.Box(Rib, new Vector3(Frame * 0.5f, y, -Thick + PlankFace), new Vector3(wide - Frame * 0.5f, y + Frame, 0f));
            float rise = high - LedgeHigh * 2f - Frame * 2f, run = wide - Frame * 2f, length = Mathf.Sqrt(rise * rise + run * run);
            r.Add(SolidShape.Box, Rib, new Vector3(wide * 0.5f, high * 0.5f, -Thick + PlankFace + (Thick - PlankFace) * 0.5f), new Vector3(length, Frame, Thick - PlankFace), Quaternion.Euler(0f, 0f, Mathf.Atan2(rise, run) * Mathf.Rad2Deg));
            return r;
        }
        r.Begin(KitPart.Beam, Rib);
        r.Box(Rib, new Vector3(0f, 0f, -Thick + Face), new Vector3(Frame, high, 0f));
        r.Box(Rib, new Vector3(wide - Frame, 0f, -Thick + Face), new Vector3(wide, high, 0f));
        foreach (float y in new[] { 0f, high * MidRail, high - Frame })
            r.Box(Rib, new Vector3(Frame, y, -Thick + Face), new Vector3(wide - Frame, y + Frame, 0f));
        if (stuff == Stuff.Mat)
        {
            r.Begin(KitPart.Panel, Rye);
            r.Box(Rye, new Vector3(0f, 0f, -Thick), new Vector3(wide, high, -Thick + Face));
            r.Begin(KitPart.Lashing, CityLooks.Rope);
            foreach (float x in new[] { Loop, wide - Loop })
                foreach (float y in new[] { Loop, high * MidRail + Frame * 0.5f, high - Loop })
                    r.Box(CityLooks.Rope, new Vector3(x - Loop, y - Loop, -Thick), new Vector3(x + Loop, y + Loop, -Thick + Face + Loop * 0.3f));
            return r;
        }
        r.Begin(KitPart.Screen, Baleen);
        int plates = Mathf.Max(2, Mathf.RoundToInt(wide / PlateWide));
        float w = wide / plates;
        for (int i = 0; i < plates; i++)
        {
            float top = high - PlateRagged * Seeded.Unit(seed, Ragged + i);
            r.Box(Baleen, new Vector3(i * w + PlateGap * 0.5f, 0f, -Thick), new Vector3((i + 1) * w - PlateGap * 0.5f, top, -Thick + Face));
        }
        return r;
    }

    public static void Hung(KitRecipe r, Stuff stuff, float door, float plane, float wide, float high, float foot, float face, bool store, int swing = 1, int planes = 1)
    {
        float half = wide * 0.5f;
        int seed = r.seed * 31 + r.Hung;
        bool leftFirst = Seeded.Unit(r.seed, Salt + r.Hung) < 0.5f;
        KitLeaf Make(int side, float from, float to, float shave, float at, bool signs)
        {
            float w = to - from - KitLeaf.Gap * 2f, h = high - foot - FootOver - shave;
            var hinge = new Vector3(side > 0 ? door + from + KitLeaf.Gap : door + to - KitLeaf.Gap, foot, at);
            var l = new KitLeaf(Leaf(stuff, w, h, seed), hinge, side, swing, w, h, Thick, swing > 0 ? face : at, store);
            if (!signs) return l;
            if (!store) Cord(l);
            Bar(l, door, half, foot, swing > 0 ? face : at);
            return l;
        }
        var choice = new KitLeaf.Choice { enough = swing > 0 ? KitLeaf.Most : OutEnough };
        for (int p = 0; p < planes; p++)
        {
            float at = plane - swing * p * PlaneStep;
            for (int k = 0; k < (store ? 1 : Shaves); k++)
            {
                float shave = k * Shave;
                var single = new[] { new[] { Make(leftFirst ? 1 : -1, -half, half, shave, at, true) }, new[] { Make(leftFirst ? -1 : 1, -half, half, shave, at, true) } };
                if (store)
                {
                    choice.ways.Add(single[0]);
                    break;
                }
                if (swing > 0) choice.ways.AddRange(single);
                foreach (float split in Splits)
                    if (ReachedPastTheJamb(half, split)) choice.ways.Add(new[] { Make(1, -half, split * half, shave, at, true), Make(-1, split * half, half, shave, at, false) });
                if (swing < 0) choice.ways.AddRange(single);
            }
        }
        r.Hang(choice);
    }

    public static bool ReachedPastTheJamb(float half, float split) => (1f - Mathf.Abs(split)) * half * 0.5f > KitRecipe.AtTheDoor + KitLeaf.Gap;

    static void Cord(KitLeaf l)
    {
        float x = l.wide - CordIn;
        l.cord.Add(new KitSolid(SolidShape.Box, CityLooks.Rope, -1, new Vector3(x, CordHigh - CordLong * 0.5f, -Thick - CordThick * 0.5f), new Vector3(CordThick, CordLong, CordThick), Quaternion.identity, 0));
    }

    static void Bar(KitLeaf l, float door, float half, float foot, float face)
    {
        float y = foot + BarHigh, z = face - BarThick * 0.5f - Loop;
        l.bar.Add(new KitSolid(SolidShape.Box, Rib, -1, new Vector3(door, y, z), new Vector3((half + BarPast) * 2f, BarThick, BarThick), Quaternion.identity, 0));
        foreach (float s in new[] { -1f, 1f })
            l.bar.Add(new KitSolid(SolidShape.Box, CityLooks.Rope, -1, new Vector3(door + s * (half + BarPast * 0.5f), y, z), new Vector3(Loop * 2f, BarThick + Loop * 2f, BarThick + Loop * 2f), Quaternion.identity, 0));
    }

    public static void InAFrame(KitRecipe r, float door, float z, float wide, float high, float jambs)
    {
        float foot = BoneCityParts.SillHigh + FootOver;
        if (OntoItsPorch(r))
        {
            Hung(r, StuffOf(r), door, z - jambs * 0.5f - BehindJamb - Thick, wide, high, foot, z - jambs * 0.5f, false, -1, Planes);
            return;
        }
        float inner = z + jambs * 0.5f;
        foreach (var s in r.near)
        {
            if (s.look != Rye) continue;
            s.Bounds(out var a, out var b);
            bool beside = b.x > door - wide * 0.5f - Beside && a.x < door + wide * 0.5f + Beside && a.y < high;
            if (beside && b.z > z && a.z < z + MatNear) inner = Mathf.Max(inner, b.z);
        }
        Hung(r, StuffOf(r), door, inner + Thick + BehindJamb, wide, high, foot, z - jambs * 0.5f, false);
    }

    public static bool OntoItsPorch(KitRecipe r) => r.type == "kelp hut";

    public static void InAWall(KitRecipe r, float door, float face, float wide, float high, float roomFront) =>
        Hung(r, StuffOf(r), door, roomFront - KitRecipe.Body - Thick - BeforeRoom, wide, high, BoneCityParts.FloorTop + FootOver, face, false);

    public static void Store(KitRecipe r, float door, float z, float wide, float high)
    {
        float lo = z, top = high, x0 = door - wide * 0.5f, x1 = door + wide * 0.5f;
        bool found = false;
        foreach (var s in r.near)
        {
            if (s.look != CityLooks.Opening) continue;
            s.Bounds(out var a, out var b);
            if (a.y > 0.5f || b.x < door - 0.05f || a.x > door + 0.05f) continue;
            if (!found || a.z < lo)
            {
                lo = a.z;
                top = b.y;
                x0 = a.x;
                x1 = b.x;
                found = true;
            }
        }
        float plane = lo - BeforeOpening;
        Hung(r, Stuff.Planks, (x0 + x1) * 0.5f, plane, x1 - x0 + KitLeaf.Gap * 2f, top, 0f, plane - Thick, true);
    }
}
