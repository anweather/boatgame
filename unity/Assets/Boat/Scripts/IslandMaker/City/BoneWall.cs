using UnityEngine;

// The bone city's landward edge as its kit's recipes (C52, proposed for the owner): the rib wall, a stretch of three courses of vertebrae with a rib stood in it every two metres bowed outward like the city's own ribcage and baleen screens between them against the wind, and the great jaw gate where a road leaves, whale jaws stood tip to tip as arches between vertebra piers, one bay to every six metres of road; the wall's line, heights and gates are the plan's (CityWall), each stretch laid along it at its run's foot.
public static class BoneWall
{
    const string City = "bone", Rib = "bone.rib", Vertebra = "bone.vertebra", Baleen = "bone.baleen";
    public const float Stretch = 6f, Deep = 1f, Course = 0.4f, RibEvery = 2f, RibTop = 3.2f, RibBow = 0.45f, ScreenTop = 2.4f;
    public const float PierWide = 1.6f, PierHigh = 3.6f, MidPier = 1f, BayMost = 6f, JawRise = 5.6f, JawMember = 0.45f;
    public const int Courses = 3;

    public static readonly KitType[] Parts =
    {
        KitType.Piece("", "rib wall", Stretch, Deep, Wall, "three courses of vertebrae, a rib stood in them every two metres bowed outward, baleen screens between the ribs",
            "round the city's landward side, from shore to shore", "lean on it out of the wind; look through the baleen's strips to the downs"),
        KitType.Piece("", "great jaw gate", 12f + PierWide * 2f, Deep, Gate, "whale jaws stood tip to tip as arches between two vertebra piers, a bay to every six metres of road",
            "where a road leaves the city through the rib wall", "walk under it; touch the jaw with a hand for the whalers' luck going out"),
    };

    public static KitType Part(string name) => System.Array.Find(Parts, t => t.name == name);

    public static KitRecipe Make(string name, float frontage = 0f, int seed = 0)
    {
        var t = Part(name);
        if (t == null) return null;
        var r = new KitRecipe(City, t.name, BuildingRole.Furniture, true, frontage > 0f ? frontage : t.frontage, t.depth, seed);
        t.make(r);
        return r;
    }

    public static float GateFrontage(float road) => road + PierWide * 2f + (Bays(road) - 1) * MidPier;

    public static int Bays(float road) => Mathf.Max(1, Mathf.CeilToInt(road / BayMost - 0.01f));

    public const float DrumLong = 0.5f, DrumGap = 0.04f, PlateWide = 0.22f, PlateGap = 0.06f, PlateThick = 0.035f, PlateRagged = 0.3f, RailHigh = 2f;
    const int Growth = 700;

    static void Wall(KitRecipe r)
    {
        float l = r.frontage, mid = Deep * 0.5f, foot = Courses * Course;
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongX;
        int k = 0;
        for (int c = 0; c < Courses; c++)
        {
            float inset = c * 0.07f, x = 0.02f + (c % 2) * DrumLong * 0.5f;
            while (x < l - 0.25f)
            {
                float u = Seeded.Unit(r.seed, Growth + k++), len = Mathf.Min(DrumLong * Mathf.Lerp(0.8f, 1.2f, u), l - 0.02f - x), dia = Course * Mathf.Lerp(0.95f, 1.12f, Seeded.Unit(r.seed, Growth + 200 + k));
                if (c == Courses - 1 && u < 0.08f) { x += len + DrumGap; continue; }
                r.Add(SolidShape.Box, Vertebra, new Vector3(x + len * 0.5f, c * Course + dia * 0.5f, mid), new Vector3(len, dia, Deep - inset * 2f), Quaternion.Euler(0f, (u - 0.5f) * 6f, (u - 0.5f) * 5f));
                x += len + DrumGap;
            }
        }
        r.Bones = BoneForm.Fitted;
        int ribs = Mathf.Max(1, Mathf.RoundToInt(l / RibEvery));
        float every = l / ribs;
        var ribAt = new float[ribs];
        for (int i = 0; i < ribs; i++)
        {
            float u = Seeded.Unit(r.seed, Growth + 300 + i), x = every * (i + 0.5f) + (u - 0.5f) * 0.2f, top = RibTop * Mathf.Lerp(0.92f, 1.04f, u);
            ribAt[i] = x;
            var a = new Vector3(x, foot - 0.3f, mid);
            var b = new Vector3(x, foot + (top - foot) * 0.45f, mid + RibBow * 0.25f);
            var c2 = new Vector3(x, foot + (top - foot) * 0.8f, mid + RibBow * 0.65f);
            var e = new Vector3(x, top, mid + RibBow);
            KitParts.Beam(r, Rib, a, b, 0.24f);
            KitParts.Beam(r, Rib, b, c2, 0.2f);
            KitParts.Beam(r, Rib, c2, e, 0.15f);
        }
        r.Begin(KitPart.Screen, Baleen);
        int p = 0;
        for (float a = 0.05f; a + PlateWide <= l - 0.05f; a += PlateWide + PlateGap)
        {
            float b = a + PlateWide, centre = (a + b) * 0.5f;
            bool atRib = false;
            foreach (var x in ribAt) atRib |= Mathf.Abs(centre - x) < 0.2f;
            float u = Seeded.Unit(r.seed, Growth + 500 + p++);
            if (atRib || u < 0.05f) continue;
            float top = ScreenTop - (p % 2 == 0 ? PlateRagged * u : PlateRagged * 0.35f * u);
            float z = mid + RibBow * 0.12f;
            r.Box(Baleen, new Vector3(a, foot - 0.05f, z - PlateThick), new Vector3(b, top, z + PlateThick));
        }
        float rz = mid + RibBow * 0.12f - PlateThick - 0.05f;
        KitParts.Beam(r, Rib, new Vector3(0.02f, RailHigh, rz), new Vector3(l - 0.02f, RailHigh, rz), 0.07f);
    }

    static void Gate(KitRecipe r)
    {
        float l = r.frontage, road = l - PierWide * 2f;
        int bays = 1;
        while ((road - (bays - 1) * MidPier) / bays > BayMost + 0.01f) bays++;
        float open = (road - (bays - 1) * MidPier) / bays;
        Pier(r, 0f, PierWide);
        Pier(r, l - PierWide, PierWide);
        float x = PierWide;
        for (int i = 0; i < bays; i++)
        {
            KitParts.Arch(r, Rib, null, x, x + open, Deep * 0.5f, JawMember, 0f, 0f, JawRise, JawMember);
            x += open;
            if (i + 1 < bays)
            {
                Pier(r, x, MidPier);
                x += MidPier;
            }
        }
    }

    static void Pier(KitRecipe r, float x0, float wide)
    {
        int courses = Mathf.RoundToInt(PierHigh / Course);
        for (int c = 0; c < courses; c++)
        {
            float inset = c % 2 == 0 ? 0f : 0.05f;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(x0 + inset, c * Course, inset), new Vector3(x0 + wide - inset, (c + 1) * Course, Deep - inset));
        }
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, new Vector3(x0 + wide * 0.5f, PierHigh + 0.18f, Deep * 0.5f), new Vector3(wide * 0.8f, 0.36f, Deep * 0.8f), Quaternion.identity);
    }
}
