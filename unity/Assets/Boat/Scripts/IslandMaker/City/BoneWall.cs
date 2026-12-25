using UnityEngine;

// The bone city's landward edge as its kit's recipes (C52, proposed for the owner): the rib wall, a stretch of three courses of vertebrae with a rib stood in it every two metres bowed outward like the city's own ribcage and baleen screens between them against the wind, the great jaw gate where a road leaves, whale jaws stood tip to tip as arches between vertebra piers, one bay to every six metres of road, and (C58, the owner: "small turrets") the turret where an inner end of a wall in several runs meets the shore, a short drum of great vertebrae half the tower's height capped with a round of shoulder blade and a broken coping of vertebrae, no look-out; and (C55, the owner: "run to the water and end in a coastal tower") the coastal tower where a run meets the shore, a drum of great vertebrae stacked in courses round a core of shingle, a look-out's platform of shoulder blades on it in a ring of rib stakes, two great jaws crossed over it as its crown and a whale-oil lamp in a vertebra's cup hung where they cross, a rib ladder up its landward side; the wall's line, heights, gates and towers are the plan's (CityWall), each stretch laid along it at its run's foot.
public static class BoneWall
{
    const string City = "bone", Rib = "bone.rib", Vertebra = "bone.vertebra", Baleen = "bone.baleen", Soot = "bone.soot", Shingle = "bone.shingle", Kelp = "bone.kelp";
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
        KitType.Piece("", WatchtowerName, WatchWide, WatchWide, Watchtower, "a square pier of coursed vertebrae astride the wall, four great ribs stood from its corners to a look-out's deck of shoulder blades with a breastwork of baleen plates, under a hood of kelp on two rib arches or open under one jaw with a lamp, a rib ladder up its inner side",
            "on the rib wall's line along its landward side, between its gates and towers", "climb its ladder and watch the downs and the sea out of the wind"),
        KitType.Piece("", TurretName, TurretWide, TurretWide, Turret, "a short drum of great vertebrae stacked in courses round a core of shingle, capped with a round of shoulder blade and a coping of vertebrae stood in a broken ring",
            "at the water's edge where an inner end of the rib wall meets the shore, between the city's two coastal towers", "sit on its foot out of the wind; read the tide on its courses"),
    };

    public const string EndPierName = "wall's end pier";

    public const string TowerName = CityWalls.Coastal, TurretName = CityWalls.Turret;
    public const float TurretWide = 3.4f, TurretRadius = 1.25f, CopingHigh = 0.5f, CopingDeep = 0.6f;
    public const int TurretLeast = 7, TurretMost = 8, Copings = 12;
    public static float TurretHigh => TurretMost * GreatCourse + PlatformThick + CopingHigh;
    public const float TowerWide = 5.5f, DrumRadius = 2.25f, GreatCourse = 0.6f, GreatLong = 1.02f, GreatDeep = 0.85f, PlatformThick = 0.3f, PlatformOver = 0.4f;
    public const float StakeHigh = 1.2f, CrownRise = 3.2f, CrownMember = 0.38f, LampHang = 1.1f, LadderWide = 0.6f;
    public const int CoursesLeast = 10, CoursesMost = 12, Stakes = 14;
    public static float TowerHigh => CoursesMost * GreatCourse + PlatformThick + CrownRise + CrownMember;

    public const string WatchtowerName = "watchtower";
    public const float WatchWide = 3.4f, WatchBase = 2.6f, WatchBaseHigh = 3.6f, WatchDeckLeast = 6.2f, WatchDeckMost = 7.4f, WatchDeck = 3.2f, WatchRib = 0.3f, BreastHigh = 1f, HoodRise = 1.9f;
    public static float WatchHigh => WatchDeckMost + PlatformThick + HoodRise + 0.4f;
    public static float WatchDeckHigh(int seed) => Mathf.Lerp(WatchDeckLeast, WatchDeckMost, Seeded.Unit(seed, Growth + 8000));
    public static bool WatchHooded(int seed) => seed % 2 == 1;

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

    static void Watchtower(KitRecipe r)
    {
        float c = WatchWide * 0.5f, b0 = c - WatchBase * 0.5f, b1 = c + WatchBase * 0.5f;
        float deck = WatchDeckHigh(r.seed);
        WatchPier(r, c);
        r.Box(Shingle, new Vector3(b0 + 0.3f, 0f, b0 + 0.3f), new Vector3(b1 - 0.3f, WatchBaseHigh - 0.05f, b1 - 0.3f));
        r.Begin(KitPart.Floor, Vertebra);
        r.Box(Vertebra, new Vector3(b0 - 0.05f, WatchBaseHigh - 0.02f, b0 - 0.05f), new Vector3(b1 + 0.05f, WatchBaseHigh + 0.2f, b1 + 0.05f));
        r.Bones = BoneForm.Fitted;
        float d0 = c - WatchDeck * 0.5f, d1 = c + WatchDeck * 0.5f, top = deck + PlatformThick;
        WatchRibsAndDeck(r, c, b0, b1, deck, d0, top);
        LookOut(r, c, d0, d1, top);
        float lz = b0 - 0.25f;
        foreach (float side in new[] { -1f, 1f })
            KitParts.Beam(r, Rib, new Vector3(c + side * LadderWide * 0.5f, 0f, lz), new Vector3(c + side * LadderWide * 0.5f, top + 0.9f, d0 + 0.02f), 0.08f);
        for (float y = 0.4f; y < top; y += 0.45f)
        {
            float z = Mathf.Lerp(lz, d0 + 0.02f, y / (top + 0.9f));
            KitParts.Beam(r, Rib, new Vector3(c - LadderWide * 0.5f, y, z), new Vector3(c + LadderWide * 0.5f, y, z), 0.05f);
        }
    }

    static void LookOut(KitRecipe r, float c, float d0, float d1, float top)
    {
        r.Begin(KitPart.Screen, Baleen);
        int p = 0;
        for (int side = 0; side < 4; side++)
        {
            var turn = Quaternion.Euler(0f, side * 90f, 0f);
            for (float a = 0.1f; a + PlateWide <= WatchDeck - 0.1f; a += PlateWide + PlateGap)
            {
                float u = Seeded.Unit(r.seed, Growth + 9000 + p++), mid = a + PlateWide * 0.5f - WatchDeck * 0.5f;
                if (side == 0 && Mathf.Abs(mid) < LadderWide * 0.6f) continue;
                float high = BreastHigh - PlateRagged * 0.5f * u;
                var at = new Vector3(c, top + high * 0.5f, c) + turn * new Vector3(mid, 0f, -WatchDeck * 0.5f + 0.06f);
                r.Add(SolidShape.Box, Baleen, at, new Vector3(PlateWide, high, PlateThick * 2f), turn);
            }
        }
        r.Bones = BoneForm.Fitted;
        float rail = top + BreastHigh * 0.6f;
        foreach (float side in new[] { -1f, 1f })
        {
            float e = c + side * (WatchDeck * 0.5f - 0.02f);
            KitParts.Beam(r, Rib, new Vector3(e, rail, d0), new Vector3(e, rail, d1), 0.08f);
            KitParts.Beam(r, Rib, new Vector3(d0, rail, e), new Vector3(d1, rail, e), 0.08f);
        }
        if (WatchHooded(r.seed))
        {
            foreach (float z in new[] { d0 + 0.15f, d1 - 0.15f })
                KitParts.Arch(r, Rib, null, d0 + 0.1f, d1 - 0.1f, z, 0.22f, top, 0f, HoodRise, 0.22f);
            r.Begin(KitPart.ShingleRoof, Kelp);
            r.Bones = BoneForm.Plain;
            float half = (WatchDeck - 0.2f) * 0.5f;
            const int Rows = 4;
            for (int side = -1; side <= 1; side += 2)
                for (int row = 0; row <= Rows; row++)
                {
                    float t = (row + 0.5f) / (Rows + 1.5f), along = half * (1f - t), y = HoodRise * 0.62f + HoodRise * 0.38f * Mathf.Sin(t * Mathf.PI * 0.5f);
                    float slope = Mathf.Atan2(HoodRise * 0.38f * Mathf.PI * 0.5f * Mathf.Cos(t * Mathf.PI * 0.5f), half) * Mathf.Rad2Deg + 18f;
                    r.Add(SolidShape.Box, Kelp, new Vector3(c + side * along, top + y, c), new Vector3(0.55f, 0.1f, WatchDeck + 0.2f), Quaternion.Euler(0f, 0f, side < 0 ? slope : -slope));
                }
            r.Bones = BoneForm.Fitted;
        }
        else
        {
            float span = WatchDeck - CrownMember;
            var crown = new KitRecipe(City, WatchtowerName, BuildingRole.Furniture, true, span, span, r.seed);
            KitParts.Arch(crown, Rib, null, 0f, span, span * 0.5f, CrownMember, 0f, 0f, HoodRise + 0.3f, CrownMember);
            r.Place(crown, c, c, 90f, top);
            float hang = top + HoodRise + 0.3f - CrownMember * 0.5f;
            KitParts.Beam(r, CityLooks.Rope, new Vector3(c, hang, c), new Vector3(c, hang - LampHang, c), 0.025f);
            r.Begin(KitPart.Tub, Vertebra);
            r.Add(SolidShape.Dome, Vertebra, new Vector3(c, hang - LampHang - 0.08f, c), new Vector3(0.36f, 0.16f, 0.36f), Quaternion.Euler(180f, 0f, 0f));
            r.Begin(KitPart.Tub, Soot);
            r.Add(SolidShape.Round, Soot, new Vector3(c, hang - LampHang - 0.02f, c), new Vector3(0.26f, 0.04f, 0.26f), Quaternion.identity);
        }
    }

    static void WatchPier(KitRecipe r, float c)
    {
        int courses = Mathf.RoundToInt(WatchBaseHigh / GreatCourse);
        r.Begin(KitPart.Footing, Vertebra);
        r.Bones = BoneForm.AlongX;
        int k = 0;
        for (int course = 0; course < courses; course++)
        {
            float inset = course * 0.02f, run = WatchBase - inset * 2f;
            int each = Mathf.Max(2, Mathf.RoundToInt(run / GreatLong));
            float len0 = run / each;
            for (int side = 0; side < 4; side++)
            {
                var turn = Quaternion.Euler(0f, side * 90f + (course % 2) * 90f, 0f);
                for (int i = 0; i < each; i++)
                {
                    float u = Seeded.Unit(r.seed, Growth + 8100 + k++), dia = GreatCourse * Mathf.Lerp(0.95f, 1.1f, Seeded.Unit(r.seed, Growth + 8600 + k));
                    var local = new Vector3(-run * 0.5f + len0 * (i + 0.5f) + GreatDeep * 0.25f, course * GreatCourse + dia * 0.5f, -run * 0.5f + GreatDeep * 0.4f);
                    r.Add(SolidShape.Box, Vertebra, new Vector3(c, 0f, c) + turn * local, new Vector3(len0 * Mathf.Lerp(0.9f, 1.02f, u), dia, GreatDeep * 0.8f), turn * Quaternion.Euler(0f, 0f, (u - 0.5f) * 4f));
                }
            }
        }
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Footing, Shingle);
    }

    static void WatchRibsAndDeck(KitRecipe r, float c, float b0, float b1, float deck, float d0, float top)
    {
        foreach (float x in new[] { b0 + 0.25f, b1 - 0.25f })
            foreach (float z in new[] { b0 + 0.25f, b1 - 0.25f })
            {
                var foot = new Vector3(x, WatchBaseHigh, z);
                var head = new Vector3(Mathf.Lerp(x, c, -0.12f), top + BreastHigh + 0.1f, Mathf.Lerp(z, c, -0.12f));
                KitParts.Beam(r, Rib, foot, Vector3.Lerp(foot, head, 0.5f), WatchRib);
                KitParts.Beam(r, Rib, Vector3.Lerp(foot, head, 0.5f), head, WatchRib * 0.8f);
            }
        float brace = Mathf.Lerp(WatchBaseHigh, deck, 0.5f);
        foreach (float z in new[] { b0 + 0.25f, b1 - 0.25f })
        {
            KitParts.Beam(r, Rib, new Vector3(b0 + 0.25f, WatchBaseHigh + 0.2f, z), new Vector3(b1 - 0.1f, deck - 0.1f, z), 0.12f);
            KitParts.Beam(r, Rib, new Vector3(b1 - 0.25f, WatchBaseHigh + 0.2f, z), new Vector3(b0 + 0.1f, deck - 0.1f, z), 0.12f);
        }
        foreach (float x in new[] { b0 + 0.25f, b1 - 0.25f })
            KitParts.Beam(r, Rib, new Vector3(x, brace, b0 + 0.2f), new Vector3(x, brace, b1 - 0.2f), 0.1f);
        r.Begin(KitPart.Floor, Vertebra);
        r.Bones = BoneForm.Plain;
        int blades = 4;
        float bladeLong = WatchDeck / blades;
        for (int i = 0; i < blades; i++)
        {
            float u = Seeded.Unit(r.seed, Growth + 8900 + i);
            r.Add(SolidShape.Round, Vertebra, new Vector3(d0 + bladeLong * (i + 0.5f), deck + PlatformThick * 0.5f, c), new Vector3(bladeLong + 0.12f, PlatformThick, WatchDeck * Mathf.Lerp(0.94f, 1.02f, u)), Quaternion.Euler(0f, (u - 0.5f) * 6f, 0f));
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
