using UnityEngine;

// The bone city's landward edge as its kit's recipes (C52, proposed for the owner): the rib wall, a stretch of three courses of vertebrae with a rib stood in it every two metres bowed outward like the city's own ribcage and baleen screens between them against the wind, and the great jaw gate where a road leaves, whale jaws stood tip to tip as arches between vertebra piers, one bay to every six metres of road; the wall's line, heights and gates are the plan's (CityWall), each stretch laid along it at its run's foot.
public static class BoneWall
{
    const string City = "bone", Rib = "bone.rib", Vertebra = "bone.vertebra", Baleen = "bone.baleen";
    public const float Stretch = 6f, Deep = 1f, Course = 0.4f, RibEvery = 2f, RibTop = 3.2f, RibBow = 0.45f, ScreenTop = 2.4f;
    public const float PierWide = 1.6f, PierHigh = 3.6f, MidPier = 1f, BayMost = 6f, JawRise = 5.6f, JawMember = 0.35f;
    public const int Courses = 3, ScreenPlates = 6;

    public static readonly KitType[] Parts =
    {
        KitType.Piece("", "rib wall", Stretch, Deep, Wall, "three courses of vertebrae, a rib stood in them every two metres bowed outward, baleen screens between the ribs",
            "round the city's landward side, from shore to shore", "lean on it out of the wind; look through the baleen's strips to the downs"),
        KitType.Piece("", "great jaw gate", 12f + PierWide * 2f, Deep, Gate, "whale jaws stood tip to tip as arches between two vertebra piers, a bay to every six metres of road",
            "where a road leaves the city through the rib wall", "walk under it; touch the jaw with a hand for the whalers' luck going out"),
    };

    public static KitType Part(string name) => System.Array.Find(Parts, t => t.name == name);

    public static KitRecipe Make(string name, float frontage = 0f)
    {
        var t = Part(name);
        if (t == null) return null;
        var r = new KitRecipe(City, t.name, BuildingRole.Furniture, false, frontage > 0f ? frontage : t.frontage, t.depth, 0);
        t.make(r);
        return r;
    }

    public static float GateFrontage(float road) => road + PierWide * 2f + (Bays(road) - 1) * MidPier;

    public static int Bays(float road) => Mathf.Max(1, Mathf.CeilToInt(road / BayMost - 0.01f));

    static void Wall(KitRecipe r)
    {
        float l = r.frontage;
        for (int c = 0; c < Courses; c++)
        {
            float inset = c * 0.06f;
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(0f, c * Course, inset), new Vector3(l, (c + 1) * Course, Deep - inset));
        }
        float foot = Courses * Course, mid = Deep * 0.5f;
        int ribs = Mathf.Max(1, Mathf.RoundToInt(l / RibEvery));
        float every = l / ribs;
        for (int i = 0; i < ribs; i++)
        {
            float x = every * (i + 0.5f);
            var a = new Vector3(x, foot - 0.1f, mid);
            var b = new Vector3(x, (foot + RibTop) * 0.5f + 0.2f, mid + RibBow * 0.45f);
            var e = new Vector3(x, RibTop, mid + RibBow);
            KitParts.Beam(r, Rib, a, b, 0.16f);
            KitParts.Beam(r, Rib, b, e, 0.13f);
        }
        for (int i = 0; i < ribs; i++)
        {
            float x0 = every * (i + 0.5f) + 0.1f, x1 = i + 1 < ribs ? every * (i + 1.5f) - 0.1f : l;
            if (x1 - x0 < 0.4f) continue;
            KitParts.Screen(r, null, Baleen, new Vector3(x0, foot, mid - 0.05f), true, x1 - x0, ScreenTop - foot, ScreenPlates, 1, 0.08f);
        }
        if (ribs > 0)
            KitParts.Screen(r, null, Baleen, new Vector3(0f, foot, mid - 0.05f), true, every * 0.5f - 0.1f, ScreenTop - foot, ScreenPlates / 2, 1, 0.08f);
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
