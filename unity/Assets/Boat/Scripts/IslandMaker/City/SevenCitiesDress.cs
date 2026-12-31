using UnityEngine;

// The dress of each great city of -city-houses-whole (CityDress, #1785): what its design guide says it is made of (docs/design/cities/<city>/materials.md), and what the first pictures lacked: fern roofs and eaves on the cone's black houses, windows on the bird cliffs' blind sides and turf on their tops, shed scale over the giant's market.
public static class SevenCitiesDress
{
    static string By(int i, params string[] of) => of[i < 0 ? 0 : i >= of.Length ? of.Length - 1 : i];

    static bool Some(CityDress.Asked a, float share, int salt) => Seeded.Unit(a.house, salt) < share;

    static bool Roof(KitPart p) => p is KitPart.ShingleRoof or KitPart.Pitch or KitPart.FlatRoof or KitPart.Tower or KitPart.Beam;

    public static readonly CityDress Caps = new()
    {
        look = a => a.solid.look switch
        {
            CapKit.Flesh => By(a.tone, CityLooks.DaubWarm, CityLooks.Daub, CityLooks.DaubPale),
            CapKit.Skin or CapKit.YoungSkin or CapKit.OldSkin => By(a.age, CityLooks.RindYoung, CityLooks.Rind, CityLooks.Rind, CityLooks.RindOld),
            CapKit.Tuff => CityLooks.TuffCourse,
            CapKit.Shelf => CityLooks.ShelfBoard,
            CapKit.Lilac => CityLooks.SporeEarth,
            CapKit.Puff => CityLooks.PuffSkin,
            CapKit.Dye => CityLooks.DyedCloth,
            CityLooks.Rope => CityLooks.HempCord,
            _ => a.solid.look,
        },
        doors = new[] { CityLooks.ShelfBoard, CityLooks.DoorMat, CityLooks.ShelfBoard },
        frame = CityLooks.ShelfDark, strap = CityLooks.HempCord, sill = CityLooks.TuffCourse, shutter = CityLooks.ShelfBoard, flaps = true,
        also = (r, a) => { if (a.recipe.role == BuildingRole.Market) CapKit.WornBank(r, CityLooks.SporeEarth); },
    };

    static string Fern(int age) => By(age, CityLooks.FernNew, CityLooks.FernNew, CityLooks.FernOld, CityLooks.FernGrey);

    public static readonly CityDress Cone = new()
    {
        look = a => a.solid.look switch
        {
            ConeKit.Lava => By(a.tone, CityLooks.BlackCourse, CityLooks.RustCourse, CityLooks.AshCourse),
            ConeKit.Pumice => CityLooks.PumiceCourse,
            ConeKit.Clinker => a.part == KitPart.Wall && a.solid.shape == SolidShape.Box && Mathf.Max(a.solid.size.x, a.solid.size.z) < 1.2f ? CityLooks.ClinkerBlocks : CityLooks.RustCourse,
            ConeKit.Fern => Fern(a.age),
            CityLooks.Rope => CityLooks.HempCord,
            _ => a.solid.look,
        },
        doors = new[] { ConeKit.Ohia, CityLooks.AgedOak },
        frame = CityLooks.PumiceCourse, strap = CityLooks.Soot, sill = CityLooks.PumiceCourse, shutter = ConeKit.Ohia,
        also = (r, a) =>
        {
            if (a.recipe.role is not (BuildingRole.House or BuildingRole.PoorHouse or BuildingRole.Shop or BuildingRole.Store) && r.type != "workshop") return;
            if (!CityDressParts.Body(r, out var lo, out var hi)) return;
            if (a.recipe.role == BuildingRole.PoorHouse && a.recipe.near.Exists(s => s.look == ConeKit.Fern && Mathf.Max(s.size.x, s.size.z) > (hi.x - lo.x) * 0.8f)) return;
            float top = CityDressParts.TopIn(r, lo, hi);
            if (top < hi.y + CityDressParts.StandsOver) CityDressParts.Gabled(r, Fern(a.age), CityLooks.PumiceCourse, ConeKit.Ohia, lo, new Vector3(hi.x, Mathf.Max(hi.y, top), hi.z), 0.62f);
            else if (a.recipe.role is BuildingRole.House or BuildingRole.Shop) CityDressParts.Skirt(r, Fern(a.age), lo, hi, hi.y - 0.7f, 0.75f, 0.42f);
        },
    };

    static string Turf(int age) => By(age, CityLooks.TussockNew, CityLooks.TussockNew, CityLooks.TussockOld, CityLooks.TussockOld);

    public static readonly CityDress Cliff = new()
    {
        look = a => a.solid.look switch
        {
            RookeryKit.Guano => By(a.tone, CityLooks.LimedCream, CityLooks.LimedWhite, CityLooks.LimedGrey),
            RookeryKit.Basalt => a.part is KitPart.Wall or KitPart.FlatRoof or KitPart.Plank or KitPart.Stair && a.solid.shape == SolidShape.Box ? a.recipe.role == BuildingRole.PoorHouse && a.part == KitPart.Wall ? CityLooks.BlackCourse : CityLooks.BasaltBlocks : a.solid.look,
            RookeryKit.Tussock => Turf(a.age),
            CityLooks.Tarred => CityLooks.TarBrown,
            CityLooks.Rope => CityLooks.HempCord,
            _ => a.solid.look,
        },
        doors = new[] { RookeryKit.Scrub, CityLooks.AgedOak },
        frame = CityLooks.BasaltBlocks, strap = CityLooks.HempCord, sill = CityLooks.BasaltBlocks, shutter = RookeryKit.Scrub,
        before = (r, a) =>
        {
            if (a.recipe.role is BuildingRole.PoorHouse or BuildingRole.Sacred or BuildingRole.Market or BuildingRole.Shipyard or BuildingRole.Furniture || !CityDressParts.Body(r, out var lo, out var hi) || hi.y - lo.y < 3f || hi.z - lo.z < 1.5f) return;
            CityDressParts.Seen(r, lo, hi, a.house);
        },
        also = (r, a) =>
        {
            HillHouses.Dress(r, a);
            if (a.recipe.role is BuildingRole.PoorHouse or BuildingRole.Great or BuildingRole.Sacred or BuildingRole.Market or BuildingRole.Shipyard || !CityDressParts.Body(r, out var lo, out var hi) || hi.y - lo.y < 3f || CityDressParts.TopIn(r, lo, hi) > hi.y + 0.1f) return;
            r.Begin(KitPart.Pitch, Turf(a.age));
            r.Box(Turf(a.age), new Vector3(lo.x - 0.18f, hi.y - 0.05f, lo.z - 0.12f), new Vector3(hi.x + 0.18f, hi.y + 0.22f, hi.z + 0.18f));
            r.Block(SolidShape.Box, Turf(a.age), new Vector3(lo.x - 0.18f, hi.y - 0.05f, lo.z - 0.12f), new Vector3(hi.x + 0.18f, hi.y + 0.22f, hi.z + 0.18f));
        },
    };

    static void Lived(KitRecipe r, CityDress.Asked a)
    {
        if (a.recipe.role == BuildingRole.House && a.recipe.windows.Count == 0 && CityDressParts.Wall(r, out var lo, out var hi)) CityDressParts.Seen(r, lo, hi, a.house, false);
    }

    static string Hide(int tone) => By(tone, CityLooks.HideGreen, CityLooks.HideGrey, CityLooks.HideBrown);

    public static readonly CityDress Giant = new()
    {
        look = a => a.solid.look switch
        {
            GiantCityParts.Weed => Hide(a.tone),
            GiantCityParts.Scale => a.age == KitVariant.Ages - 1 ? CityLooks.ShellOld : CityLooks.ShellNew,
            CityLooks.Rope => CityLooks.HempCord,
            _ => a.solid.look,
        },
        doors = new[] { CityLooks.HideBrown, CityLooks.DoorMat, CityLooks.HideGrey },
        frame = GiantCityParts.Thicket, strap = CityLooks.HempCord, hung = true, shutter = CityLooks.HideBrown, flaps = true, shuttered = 0.85f,
        before = (r, a) => Lived(r, a),
        also = (r, a) => { if (a.recipe.role == BuildingRole.Market) Shaded(r); },
    };

    static void Shaded(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, foot = 3.1f, rise = 1.5f, half = d * 0.5f, a = Mathf.Atan2(rise, half) * Mathf.Rad2Deg, slope = Mathf.Sqrt(rise * rise + half * half) + 0.35f;
        int bays = Mathf.Max(2, Mathf.RoundToInt(w / 3.6f));
        float each = w / bays;
        r.Begin(KitPart.ShingleRoof, CityLooks.ShellNew);
        for (int i = 0; i < bays; i++)
            foreach (int hand in new[] { -1, 1 })
            {
                float up = i % 2 == 0 ? 0f : 0.14f;
                r.Add(SolidShape.Box, i % 3 == 2 ? CityLooks.ShellOld : CityLooks.ShellNew, new Vector3(each * (i + 0.5f), foot + rise * 0.5f + up, half + hand * half * 0.5f), new Vector3(each + 0.12f, 0.08f, slope), Quaternion.Euler(hand * a, 0f, 0f));
            }
        for (int i = 0; i <= bays; i++)
        {
            float x = Mathf.Clamp(each * i, 0.15f, w - 0.15f);
            KitParts.Beam(r, GiantCityParts.Thicket, new Vector3(x, foot - 0.1f, 0.1f), new Vector3(x, foot + rise - 0.1f, half), 0.12f);
            KitParts.Beam(r, GiantCityParts.Thicket, new Vector3(x, foot - 0.1f, d - 0.1f), new Vector3(x, foot + rise - 0.1f, half), 0.12f);
            foreach (float z in new[] { 0.35f, d - 0.35f })
            {
                KitParts.Post(r, GiantCityParts.Thicket, new Vector3(x, -1.5f, z), foot + 1.55f, 0.16f);
                KitParts.Beam(r, CityLooks.HempCord, new Vector3(x, foot - 0.35f, z), new Vector3(x, foot - 0.12f, z), 0.22f);
            }
        }
        r.Block(SolidShape.Prism, CityLooks.ShellNew, new Vector3(0f, foot, 0f), new Vector3(w, foot + rise, d), 90f);
    }

    static string Leaf(int age) => By(age, CityLooks.LeafNew, CityLooks.LeafNew, CityLooks.LeafGrey, CityLooks.LeafOld);

    static string Palm(int tone) => By(tone, CityLooks.PalmTan, CityLooks.PalmRed, CityLooks.PalmGrey);

    public static readonly CityDress Stilt = new()
    {
        look = a => a.solid.look switch
        {
            StiltParts.Nipa => a.part == KitPart.Panel && a.solid.shape == SolidShape.Box ? Palm(a.tone) : Leaf(a.age),
            StiltParts.Mud => a.recipe.type != "smokehouse" && a.part is KitPart.Panel or KitPart.ShingleRoof or KitPart.Wall ? Palm(a.tone) : a.solid.look,
            StiltParts.Mangrove => CityLooks.RedPost,
            StiltParts.Shell => CityLooks.ShellLime,
            CityLooks.Rope => CityLooks.HempCord,
            _ => a.solid.look,
        },
        doors = new[] { CityLooks.DoorMat },
        frame = CityLooks.RedPost, strap = CityLooks.HempCord, hung = true, shutter = CityLooks.PalmTan, flaps = true, shuttered = 0.85f,
        before = (r, a) => Lived(r, a),
    };

    public static readonly CityDress Salt = new()
    {
        look = a => a.solid.look switch
        {
            SaltCityParts.Block => a.part is KitPart.FlatRoof or KitPart.Tower || Some(a, 0.4f, 6131) && a.part == KitPart.Wall ? CityLooks.SaltPlastered : By(a.tone, CityLooks.SaltCourse, CityLooks.SaltRose, CityLooks.SaltGrey),
            SaltCityParts.Pillar => a.solid.shape == SolidShape.Box ? CityLooks.SaltPillar : a.solid.look,
            SaltCityParts.Sand => a.part == KitPart.Floor ? CityLooks.SaltFloor : CityLooks.SaltPlastered,
            SaltCityParts.Bush => CityLooks.BushMat,
            CityLooks.WornPlank => CityLooks.BarePale,
            CityLooks.Tarred => CityLooks.TarBrown,
            CityLooks.Rope => CityLooks.HempCord,
            _ => a.solid.look,
        },
        doors = new[] { SaltCityParts.Palm, CityLooks.BarePale },
        frame = SaltCityParts.Palm, sill = CityLooks.SaltPillar, pane = CityLooks.LeadedPane, shutter = SaltCityParts.Palm,
    };

    public static readonly CityDress Hulks = new()
    {
        look = a => a.solid.look switch
        {
            CityLooks.HullTar => Some(a, 0.34f, 6132) ? CityLooks.TarBrown : CityLooks.TarBlack,
            CityLooks.WornPlank => a.part is KitPart.Decking or KitPart.Stair ? CityLooks.BareGrey : By(a.tone, CityLooks.BareGrey, CityLooks.BareWarm, CityLooks.BarePale),
            CityLooks.OldSail => Some(a, 0.3f, 6133) ? CityLooks.SailRed : CityLooks.SailPatched,
            CityLooks.Stone => CityLooks.TuffCourse,
            CityLooks.Rope => CityLooks.HempCord,
            _ => a.solid.look,
        },
        doors = new[] { CityLooks.TarBrown, CityLooks.BareWarm },
        frame = CityLooks.BareWarm, pane = CityLooks.ScrapedSkin, shutter = CityLooks.TarBrown,
        also = (r, a) => HulkCityRigs.Rigged(r, a.recipe.role, a.house),
    };
}
