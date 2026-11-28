using UnityEngine;

// The bone city's landward edge as its kit's recipes (C52, proposed for the owner): the rib wall, a stretch of three courses of vertebrae with a rib stood in it every two metres bowed outward like the city's own ribcage and baleen screens between them against the wind, the great jaw gate where a road leaves, whale jaws stood tip to tip as arches between vertebra piers, one bay to every six metres of road, and (C58, the owner: "small turrets") the turret where an inner end of a wall in several runs meets the shore, a short drum of great vertebrae half the tower's height capped with a round of shoulder blade and a broken coping of vertebrae, no look-out; and (C55, the owner: "run to the water and end in a coastal tower") the coastal tower where a run meets the shore, a drum of great vertebrae stacked in courses round a core of shingle, a look-out's platform of shoulder blades on it in a ring of rib stakes, two great jaws crossed over it as its crown and a whale-oil lamp in a vertebra's cup hung where they cross, a rib ladder up its landward side; the wall's line, heights, gates and towers are the plan's (CityWall), each stretch laid along it at its run's foot.
public static class BoneWall
{
    const string City = "bone", Rib = "bone.rib", Vertebra = "bone.vertebra", Baleen = "bone.baleen", Soot = "bone.soot", Shingle = "bone.shingle";
    public const float Stretch = 6f, Deep = 1f, Course = 0.4f, RibEvery = 2f, RibTop = 3.2f, RibBow = 0.45f, ScreenTop = 2.4f;
    public const float PierWide = 1.6f, PierHigh = 3.6f, MidPier = 1f, BayMost = 6f, JawRise = 5.6f, JawMember = 0.45f;
    public const int Courses = 3;

    public static readonly KitType[] Parts =
    {
        KitType.Piece("", "rib wall", Stretch, Deep, Wall, "three courses of vertebrae, a rib stood in them every two metres bowed outward, baleen screens between the ribs",
            "round the city's landward side, from shore to shore", "lean on it out of the wind; look through the baleen's strips to the downs"),
        KitType.Piece("", "great jaw gate", 12f + PierWide * 2f, Deep, Gate, "whale jaws stood tip to tip as arches between two vertebra piers, a bay to every six metres of road",
            "where a road leaves the city through the rib wall", "walk under it; touch the jaw with a hand for the whalers' luck going out"),
        KitType.Piece("", TowerName, TowerWide, TowerWide, Tower, "a drum of great vertebrae stacked in courses, a look-out's platform of shoulder blades ringed with rib stakes, two great jaws crossed over it as its crown and a whale-oil lamp hung where they cross",
            "at the water's edge where the rib wall meets the shore, at the city's two flanks", "climb its rib ladder to the platform and watch the sea for spouts and sails; light its lamp at dusk"),
        KitType.Piece("", EndPierName, PierWide, Deep, EndPier, "a vertebra pier as high as the gate's, coursed and capped with a round vertebra",
            "where a run of the rib wall comes down to the water with no tower", "sit on its foot with the sea at your back"),
        KitType.Piece("", TurretName, TurretWide, TurretWide, Turret, "a short drum of great vertebrae stacked in courses round a core of shingle, capped with a round of shoulder blade and a coping of vertebrae stood in a broken ring",
            "at the water's edge where an inner end of the rib wall meets the shore, between the city's two coastal towers", "sit on its foot out of the wind; read the tide on its courses"),
    };

    public const string EndPierName = "wall's end pier";

    public const string TowerName = CityWalls.Coastal, TurretName = CityWalls.Turret;
    public const float TurretWide = 3.4f, TurretRadius = 1.25f, CopingHigh = 0.5f, CopingDeep = 0.6f;
    public const int TurretLeast = 6, TurretMost = 7, Copings = 12;
    public static float TurretHigh => TurretMost * GreatCourse + PlatformThick + CopingHigh;
    public const float TowerWide = 4.4f, DrumRadius = 1.75f, GreatCourse = 0.6f, GreatLong = 1.02f, GreatDeep = 0.85f, PlatformThick = 0.3f, PlatformOver = 0.35f;
    public const float StakeHigh = 1.1f, CrownRise = 2.6f, CrownMember = 0.32f, LampHang = 0.9f, LadderWide = 0.6f;
    public const int CoursesLeast = 8, CoursesMost = 10, Stakes = 12;
    public static float TowerHigh => CoursesMost * GreatCourse + PlatformThick + CrownRise + CrownMember;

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

    public static int DrumCourses(int seed) => CoursesLeast + Mathf.FloorToInt(Seeded.Unit(seed, Growth + 900) * (CoursesMost - CoursesLeast + 1) - 1e-4f);

    static void Tower(KitRecipe r)
    {
        float c = TowerWide * 0.5f;
        var mid = new Vector3(c, 0f, c);
        int courses = DrumCourses(r.seed);
        float turn0 = Seeded.Unit(r.seed, Growth + 901) * 360f;
        float top = Drum(r, mid, DrumRadius, courses, turn0, 0);
        r.Begin(KitPart.Floor, Vertebra);
        r.Add(SolidShape.Round, Vertebra, mid + Vector3.up * (top + PlatformThick * 0.5f), new Vector3((DrumRadius + PlatformOver) * 2f, PlatformThick, (DrumRadius + PlatformOver) * 2f), Quaternion.identity);
        r.Bones = BoneForm.Fitted;
        float deck = top + PlatformThick, ring = DrumRadius + PlatformOver - 0.12f;
        for (int i = 0; i < Stakes; i++)
        {
            float a = turn0 + (i + 0.5f) * 360f / Stakes;
            if (Mathf.Abs(Mathf.DeltaAngle(a, 180f)) < 360f / Stakes * 0.5f) continue;
            var foot = mid + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, ring) + Vector3.up * (deck - 0.1f);
            float lean = Mathf.Lerp(0.08f, 0.16f, Seeded.Unit(r.seed, Growth + 1500 + i));
            var tip = foot + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, StakeHigh, lean);
            KitParts.Beam(r, Rib, foot, tip, 0.11f);
        }
        float span = (DrumRadius + PlatformOver) * 2f - CrownMember, crownTurn = 45f + (Seeded.Unit(r.seed, Growth + 902) - 0.5f) * 20f;
        var crown = new KitRecipe(City, TowerName, BuildingRole.Furniture, true, span, span, r.seed);
        KitParts.Arch(crown, Rib, null, 0f, span, span * 0.5f, CrownMember, 0f, 0f, CrownRise, CrownMember);
        KitParts.Arch(crown, Rib, null, 0f, span, span * 0.5f, CrownMember, 0f, 0f, CrownRise - CrownMember * 0.6f, CrownMember, false);
        r.Place(crown, c, c, crownTurn, deck);
        float hang = deck + CrownRise - CrownMember * 0.5f;
        KitParts.Beam(r, CityLooks.Rope, mid + Vector3.up * hang, mid + Vector3.up * (hang - LampHang), 0.025f);
        r.Begin(KitPart.Tub, Vertebra);
        r.Add(SolidShape.Dome, Vertebra, mid + Vector3.up * (hang - LampHang - 0.08f), new Vector3(0.42f, 0.18f, 0.42f), Quaternion.Euler(180f, 0f, 0f));
        r.Begin(KitPart.Tub, Soot);
        r.Add(SolidShape.Round, Soot, mid + Vector3.up * (hang - LampHang - 0.02f), new Vector3(0.3f, 0.04f, 0.3f), Quaternion.identity);
        float lz = c - DrumRadius - GreatDeep * 0.5f - 0.12f;
        foreach (float side in new[] { -1f, 1f })
            KitParts.Beam(r, Rib, new Vector3(c + side * LadderWide * 0.5f, 0f, lz), new Vector3(c + side * LadderWide * 0.5f, deck + 0.9f, lz + 0.05f), 0.08f);
        for (float y = 0.4f; y < deck; y += 0.45f)
            KitParts.Beam(r, Rib, new Vector3(c - LadderWide * 0.5f, y, lz), new Vector3(c + LadderWide * 0.5f, y, lz), 0.05f);
    }

    static void EndPier(KitRecipe r) => Pier(r, 0f, r.frontage);

    static float Drum(KitRecipe r, Vector3 mid, float drumRadius, int courses, float turn0, int salt)
    {
        int each = Mathf.Max(6, Mathf.RoundToInt(2f * Mathf.PI * drumRadius / GreatLong));
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongX;
        int k = 0;
        for (int course = 0; course < courses; course++)
        {
            float lean = course * 0.012f, radius = drumRadius * (1f - lean), half = course % 2 == 0 ? 0f : 0.5f;
            for (int i = 0; i < each; i++)
            {
                float u = Seeded.Unit(r.seed, Growth + salt + 1000 + k++);
                if (course == courses - 1 && u < 0.06f) continue;
                float a = turn0 + (i + half + (u - 0.5f) * 0.15f) * 360f / each;
                var round = Quaternion.Euler(0f, a, 0f);
                float dia = GreatCourse * Mathf.Lerp(0.95f, 1.1f, Seeded.Unit(r.seed, Growth + salt + 2000 + k));
                var at = mid + round * new Vector3(0f, 0f, radius) + Vector3.up * (course * GreatCourse + dia * 0.5f);
                float len = 2f * Mathf.PI * radius / each * Mathf.Lerp(0.9f, 1.02f, u);
                r.Add(SolidShape.Box, Vertebra, at, new Vector3(len, dia, GreatDeep), round * Quaternion.Euler(0f, 0f, (u - 0.5f) * 4f));
            }
        }
        float top = courses * GreatCourse;
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Footing, Shingle);
        r.Add(SolidShape.Round, Shingle, mid + Vector3.up * (top * 0.5f), new Vector3((drumRadius - GreatDeep * 0.3f) * 2f, top, (drumRadius - GreatDeep * 0.3f) * 2f), Quaternion.identity);
        return top;
    }

    public static int TurretCourses(int seed) => TurretLeast + Mathf.FloorToInt(Seeded.Unit(seed, Growth + 903) * (TurretMost - TurretLeast + 1) - 1e-4f);

    static void Turret(KitRecipe r)
    {
        float c = TurretWide * 0.5f;
        var mid = new Vector3(c, 0f, c);
        int courses = TurretCourses(r.seed);
        float turn0 = Seeded.Unit(r.seed, Growth + 904) * 360f;
        float top = Drum(r, mid, TurretRadius, courses, turn0, 5000);
        float capRadius = TurretRadius * (1f - (courses - 1) * 0.012f) + GreatDeep * 0.5f;
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Round, Vertebra, mid + Vector3.up * (top + PlatformThick * 0.5f), new Vector3(capRadius * 2f, PlatformThick, capRadius * 2f), Quaternion.identity);
        float cap = top + PlatformThick;
        r.Bones = BoneForm.AlongX;
        for (int i = 0; i < Copings; i++)
        {
            if (i % 2 == 1) continue;
            float u = Seeded.Unit(r.seed, Growth + 4000 + i);
            float a = turn0 + i * 360f / Copings;
            var round = Quaternion.Euler(0f, a, 0f);
            var at = mid + round * new Vector3(0f, 0f, capRadius - CopingDeep * 0.5f) + Vector3.up * (cap + CopingHigh * 0.5f);
            r.Add(SolidShape.Box, Vertebra, at, new Vector3(2f * Mathf.PI * capRadius / Copings * Mathf.Lerp(0.85f, 1f, u), CopingHigh, CopingDeep), round * Quaternion.Euler(0f, 0f, (u - 0.5f) * 5f));
        }
        r.Bones = BoneForm.Plain;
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
