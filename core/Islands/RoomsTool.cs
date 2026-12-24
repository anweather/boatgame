// The island tool's `rooms [pieces|kinds|mawas|all] <folder>` (C63): the bone city's furniture indoors and its furnished rooms drawn by the kit's core drawer (KitRaster, as `kind` draws a kind): each piece in its three forms beside a red 1.8 m post (bone-pieces-<group>.png), four furnished rooms of each walled kind side by side from above with the roof and the kelp off and from just inside the door (bone-rooms-<kind>.png; the rib house a sheet for each of its four forms), the place a person comes to at each piece marked red; with the tables of what each room holds (rooms.md), the twenty rib houses of Mawas (seed 13) nearest its market with their households from its townsfolk (mawas.md), and the triangles a furnished room adds by kind and Mawas's whole if every room were drawn; `rooms map "<type>" <blueprint>` prints a room's floor as characters (headroom, rooms, the door's keep).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class RoomsTool
{
    public const int PieceWide = 300, PieceHigh = 220, RoomWide = 480, RoomHigh = 360, Margin = 8;
    public const float CutAbove = 1.3f, DoorEye = 1.55f, AboveFov = 50f, DoorFov = 80f;
    static readonly Color UseColour = new Color(0.85f, 0.12f, 0.1f), AtColour = new Color(0.15f, 0.35f, 0.85f);
    const int Seed = 13;

    public static int Run(string[] args)
    {
        string what = args.Length > 1 ? args[1] : "all";
        if (what == "map")
        {
            var r = Room(args[2], args.Length > 3 ? int.Parse(args[3]) : 0, args.Length > 4 ? int.Parse(args[4]) : 3);
            var f = BoneRooms.Furnish(r, Households(args[2])[args.Length > 5 ? int.Parse(args[5]) : 0], args.Length > 5 ? int.Parse(args[5]) : 0, false);
            Console.WriteLine(KitRoomPlan.Map(r, f));
            Console.WriteLine($"{f.Pieces} | left {string.Join(", ", f.left)}");
            return 0;
        }
        string folder = args.Length > 2 ? args[2] : "docs/design/studies/C63";
        Directory.CreateDirectory(folder);
        if (what == "pieces" || what == "all") Pieces(folder);
        if (what == "kinds" || what == "all") Kinds(folder);
        if (what == "mawas" || what == "all") Mawas(folder);
        return 0;
    }

    static string F(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public static KitRecipe Room(string type, int blueprint, int seed)
    {
        var city = BoneKit.City;
        var t = city.Type(type);
        if (KitBlueprints.Has(type))
        {
            var p = KitBlueprints.PlotFor(type, blueprint, t.frontage, t.depth);
            return KitBlueprints.Make(city.id, type, p.x, p.y, seed, blueprint);
        }
        return KitBuildings.Make(city, t, seed, KitBuildings.Variants(seed, 1)[0]);
    }

    public static List<KitHousehold> Households(string type)
    {
        bool hut = type == "kelp hut";
        return new List<KitHousehold>
        {
            new() { people = 2, seed = 11, standing = Standing.Middle, poor = hut, craft = "net" },
            new() { people = 4, children = 2, seed = 23, standing = Standing.Low, poor = hut, craft = "basket", craftAtDoor = true },
            new() { people = 3, children = 1, old = 1, seed = 37, standing = hut ? Standing.Low : Standing.High, poor = hut, craft = "carving", craftAtDoor = true },
            new() { people = 1, old = 1, seed = 41, standing = Standing.Middle, poor = hut, craft = "cord" },
        };
    }

    static readonly Vector3 PieceWay = new Vector3(-0.55f, 0.5f, -0.67f).normalized;
    public const float PostOff = 0.3f;

    static KitRaster Close(KitRecipe r, int wide, int tall)
    {
        r.Footprint(out var flo, out var fhi);
        var lo = new Vector3(Mathf.Min(flo.x, -PostOff - KindPicture.PostThick), 0f, Mathf.Min(flo.z, -0.1f));
        var hi = new Vector3(fhi.x, Mathf.Max(fhi.y, 0.6f), fhi.z);
        var mid = (lo + hi) * 0.5f;
        var k = new KitRaster(wide, tall);
        k.Look(mid + PieceWay * KindPicture.Fit(lo, hi, mid, PieceWay, wide, tall), mid, KindPicture.Fov);
        k.Box(new Vector3(lo.x - 2f, -0.2f, lo.z - 2f), new Vector3(hi.x + 2f, 0f, hi.z + 2f), KindPicture.PadColour, 2);
        k.Box(new Vector3(-PostOff - KindPicture.PostThick, 0f, 0f), new Vector3(-PostOff, KindPicture.PostHigh, KindPicture.PostThick), KindPicture.PostColour, 3);
        k.Draw(KitMesh.Of(r), KitMesh.ColourOf, 1);
        return k;
    }

    static void Pieces(string folder)
    {
        var md = new StringBuilder();
        md.AppendLine("| group | sheet row | piece | form a | form b | form c | triangles a, b, c | what it is |");
        md.AppendLine("|---|---|---|---|---|---|---|---|");
        foreach (var group in new[] { BoneFurniture.HomeKind, BoneFurniture.CraftKind, BoneFurniture.TradeKind })
        {
            var pieces = BoneFurniture.All.Where(p => p.kind == group).ToList();
            var sheet = new Picture(Margin + 3 * (PieceWide + Margin), Margin + pieces.Count * (PieceHigh + Margin));
            Fill(sheet);
            for (int row = 0; row < pieces.Count; row++)
            {
                var p = pieces[row];
                var tris = new List<int>();
                for (int form = 0; form < p.Forms; form++)
                {
                    var r = BoneFurniture.Make(p.name, form, 1);
                    tris.Add(KitMesh.Of(r).Triangles);
                    var k = Close(r, PieceWide, PieceHigh);
                    int ox = Margin + form * (PieceWide + Margin), oy = Margin + row * (PieceHigh + Margin);
                    k.Into(sheet, ox, oy, 1);
                    sheet.Number(ox + 6, oy + 6, row + 1, 3);
                }
                md.AppendLine($"| {group} | {row + 1} | {p.name} | {p.formTells[0]} | {p.formTells[1]} | {p.formTells[2]} | {string.Join(", ", tris)} | {p.tells} |");
            }
            sheet.Save(Path.Combine(folder, $"bone-pieces-{KindPicture.Safe(group)}.png"));
        }
        File.WriteAllText(Path.Combine(folder, "pieces.md"), md.ToString());
        Console.WriteLine(md);
    }

    static void Fill(Picture p)
    {
        for (int y = 0; y < p.height; y++)
            for (int x = 0; x < p.width; x++) p.Set(x, y, KindPicture.Rule.r, KindPicture.Rule.g, KindPicture.Rule.b);
    }

    static bool RoofOff(KitRecipe r, KitSolid s)
    {
        s.Bounds(out var lo, out var hi);
        if (s.look == "bone.kelp") return false;
        var part = s.part >= 0 && s.part < r.parts.Count ? r.parts[s.part] : KitPart.Panel;
        if (part == KitPart.Arch || part == KitPart.ShingleRoof || part == KitPart.Pitch || part == KitPart.FlatRoof) return false;
        return lo.y < CutAbove && hi.y - lo.y < 2.6f;
    }

    static KitMesh Cut(KitFurnished f)
    {
        var m = new KitMesh();
        var r = f.room;
        foreach (var s in r.near) if (RoofOff(r, s)) m.Add(s, Vector3.zero, Quaternion.identity);
        foreach (var s in r.within) if (s.Bounds2().hi.y < CutAbove) m.Add(s.Looked(s.look + KitMesh.Indoors), Vector3.zero, Quaternion.identity);
        var gone = new HashSet<int>(f.dropped);
        for (int k = 0; k < r.inside.Count; k++) if (!gone.Contains(k) && RoofOff(r, r.inside[k])) m.Add(r.inside[k], Vector3.zero, Quaternion.identity);
        foreach (var s in f.solids) m.Add(s, Vector3.zero, Quaternion.identity);
        return m;
    }

    static void Marks(KitRaster k, KitFurnished f, float y)
    {
        foreach (var u in f.uses)
        {
            k.Box(new Vector3(u.from.x - 0.07f, y, u.from.z - 0.07f), new Vector3(u.from.x + 0.07f, y + 0.04f, u.from.z + 0.07f), UseColour, 4);
            if ((u.at - u.from).sqrMagnitude > 0.01f) k.Box(new Vector3(u.at.x - 0.05f, u.at.y + 0.02f, u.at.z - 0.05f), new Vector3(u.at.x + 0.05f, u.at.y + 0.06f, u.at.z + 0.05f), AtColour, 5);
        }
    }

    static KitRaster Above(KitFurnished f, int wide, int tall)
    {
        var r = f.room;
        r.Footprint(out var lo, out var hi);
        var mid = new Vector3((lo.x + hi.x) * 0.5f, 0f, (lo.z + hi.z) * 0.5f);
        float span = Mathf.Max((hi.x - lo.x) * tall / (float)wide, hi.z - lo.z) * 0.55f + 0.4f;
        var eye = mid + new Vector3(0f, span / Mathf.Tan(AboveFov * 0.5f * Mathf.Deg2Rad) + 1.5f, -0.9f);
        var k = new KitRaster(wide, tall);
        k.Look(eye, mid, AboveFov);
        k.Box(new Vector3(lo.x - 1f, -0.2f, lo.z - 1f), new Vector3(hi.x + 1f, 0f, hi.z + 1f), KindPicture.PadColour, 2);
        k.Draw(Cut(f), KitMesh.ColourOf, 1);
        Marks(k, f, f.room.rooms[0].lo.y + 0.005f);
        return k;
    }

    static KitRaster FromDoor(KitFurnished f, int wide, int tall)
    {
        var r = f.room;
        var t = KitRoomPlan.MainThreshold(r);
        float x = (t.lo.x + t.hi.x) * 0.5f;
        var eye = new Vector3(x, r.rooms[0].lo.y + DoorEye, t.hi.z - 0.35f);
        r.Footprint(out var lo, out var hi);
        var at = new Vector3((lo.x + hi.x) * 0.5f * 0.5f + x * 0.5f, r.rooms[0].lo.y + 0.45f, Mathf.Max(t.hi.z + 2f, (lo.z + hi.z) * 0.5f + 0.5f));
        var k = new KitRaster(wide, tall);
        k.Look(eye, at, DoorFov);
        k.Box(new Vector3(lo.x - 3f, -0.2f, lo.z - 3f), new Vector3(hi.x + 3f, 0f, hi.z + 3f), KindPicture.PadColour, 2);
        k.Draw(f.Mesh(true), KitMesh.ColourOf, 1);
        Marks(k, f, f.room.rooms[0].lo.y + 0.005f);
        return k;
    }

    public static readonly (string type, int blueprint, string name)[] Sheets =
    {
        ("rib house", BoneCityHouses.LowEndOn, "rib-house-low"), ("rib house", BoneCityHouses.Loft, "rib-house-loft"), ("rib house", BoneCityHouses.SideOn, "rib-house-side-on"), ("rib house", BoneCityHouses.Double, "rib-house-double"),
        ("kelp hut", 0, "kelp-hut"), ("kelp hut", 1, "kelp-hut-pair"), ("workshop", 0, "workshop"), ("bone carver", 0, "bone-carver"), ("oil seller", 0, "oil-seller"), ("baleen maker", 0, "baleen-maker"),
        ("baleen screen-house", 0, "screen-house"), ("inn", 0, "inn"),
    };

    static void Kinds(string folder)
    {
        var md = new StringBuilder();
        md.AppendLine("| sheet | room | the building | layout | household | pieces | rolled mats in place of | left out | triangles added | walking floor kept |");
        md.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        foreach (var (type, blueprint, name) in Sheets)
        {
            var sheet = new Picture(Margin + 4 * (RoomWide + Margin), Margin + 2 * (RoomHigh + Margin));
            Fill(sheet);
            var hs = Households(type);
            for (int n = 0; n < 4; n++)
            {
                int seed = 3 + n * 5;
                var r = Room(type, blueprint, seed);
                var f = BoneRooms.Furnish(r, hs[n], n, n % 2 == 1);
                int ox = Margin + n * (RoomWide + Margin);
                Above(f, RoomWide, RoomHigh).Into(sheet, ox, Margin, 1);
                FromDoor(f, RoomWide, RoomHigh).Into(sheet, ox, Margin * 2 + RoomHigh, 1);
                sheet.Number(ox + 6, Margin + 6, n + 1, 3);
                md.AppendLine($"| {name} | {n + 1} | {r.variant}, {F(r.frontage)} x {F(r.depth)} | {f.layout}{(f.mirrored ? ", the other hand" : "")} | {(BoneRooms.Home(type) ? hs[n].ToString() : $"the trade's, {(hs[n].WellOff == 0 ? "poor" : hs[n].WellOff == 2 ? "well off" : "middling")}")} | {f.Pieces} | {(f.instead.Count == 0 ? "-" : string.Join("; ", f.instead))} | {(f.left.Count == 0 ? "-" : string.Join(", ", f.left))} | {f.Triangles:N0} | {100f * f.walkCells / Mathf.Max(1, f.walkBare):0}% |");
            }
            sheet.Save(Path.Combine(folder, $"bone-rooms-{name}.png"));
        }
        md.AppendLine();
        md.AppendLine("| kind | rooms sampled | triangles added: least, mean, most | pieces a room: mean |");
        md.AppendLine("|---|---|---|---|");
        foreach (var type in BoneKit.City.types.Select(t => t.name).Where(BoneRooms.Furnished))
        {
            var tris = new List<int>();
            var pieces = new List<int>();
            for (int b = 0; b < (KitBlueprints.Has(type) ? KitBlueprints.Count : 1); b++)
                for (int s = 0; s < 6; s++)
                    foreach (var h in Households(type))
                    {
                        var hh = new KitHousehold { people = h.people, children = h.children, old = h.old, craft = h.craft, craftAtDoor = h.craftAtDoor, standing = h.standing, poor = h.poor, seed = h.seed + 1000 * s + 100 * b };
                        var f = BoneRooms.Furnish(Room(type, b, 3 + s * 5), hh);
                        tris.Add(f.Triangles);
                        pieces.Add(f.placed.Count);
                    }
            md.AppendLine($"| {type} | {tris.Count} | {tris.Min():N0}, {tris.Average():N0}, {tris.Max():N0} | {pieces.Average():0.0} |");
        }
        File.WriteAllText(Path.Combine(folder, "rooms.md"), md.ToString());
        Console.WriteLine(md);
    }

    public const int PlotSeedFrom = 83, MirroredFrom = 87;
    static readonly string[] Forms = { "low end-on", "loft", "side-on", "double" };

    public static KitRecipe RecipeOf(CityPlot p, out bool mirrored)
    {
        mirrored = false;
        float w = p.BuildingWidth, d = p.BuildingDepth;
        var mid = p.Building;
        int seed = Mathf.FloorToInt(Seeded.Unit(PlotSeedFrom, Mathf.RoundToInt(mid.x * 4f), Mathf.RoundToInt(mid.y * 4f)) * 1e6f);
        if (p.type.kit == null || KitBuildings.City(p.type.kitCity) == null) return null;
        if (KitBlueprints.Has(p.type.kit) && p.form >= 0 && p.type.forms != null && p.form < p.type.forms.Length)
        {
            mirrored = p.mirrored;
            return KitBlueprints.Make(p.type.kitCity, p.type.kit, w, d, seed, p.form);
        }
        if (KitBlueprints.Has(p.type.kit))
        {
            int laid = KitBlueprints.Pick(p.type.kit, w, d, seed, new HashSet<int>());
            mirrored = laid % KitBlueprints.Hands == 1;
            return KitBlueprints.Make(p.type.kitCity, p.type.kit, w, d, seed, laid / KitBlueprints.Hands);
        }
        mirrored = Seeded.Unit(seed, MirroredFrom) >= 0.5f;
        return KitBuildings.Make(p.type.kitCity, p.type.kit, w, d, seed);
    }

    public static KitHousehold HouseholdOf(CityPlot p, KitRecipe r, IEnumerable<Person> folk, int flat = 0)
    {
        var them = folk.Where(x => x.home != null && (x.home.at - p.at).sqrMagnitude < 0.01f && x.home.flat == flat).ToList();
        var grown = them.Where(x => x.age != AgeBand.Child).OrderBy(x => x.index).FirstOrDefault();
        return new KitHousehold
        {
            people = Math.Max(1, them.Count > 0 ? them.Count : p.dwellers),
            children = them.Count(x => x.age == AgeBand.Child),
            old = them.Count(x => x.age == AgeBand.Old),
            craft = grown != null ? Townsfolk.HomeCraftOf(grown)?.thing : null,
            craftAtDoor = them.Any(x => x.atDoor),
            standing = p.standing,
            poor = p.type.role == BuildingRole.PoorHouse,
            seed = KitHousehold.SeedOf(r.seed, flat),
        };
    }

    static void Mawas(string folder)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var (_, _, sites, ws) = CityTool.Settled(Seed, "bone");
        var plan = sites.city;
        int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == plan.theme.id);
        var town = TalkTowns.From(Seed, key, plan);
        var folk = Townsfolk.Of(town);
        var md = new StringBuilder();
        md.AppendLine($"Mawas (bone, seed {Seed}): {plan.plots.Count} plots, {folk.Count} people. The twenty rib houses nearest the market, each as the city lays it (its form and hand from the plan, its seed from its place, `CityBlocks.Recipe`'s rule), its household from the townsfolk who live there (`Townsfolk.Of`), furnished by `BoneRooms.Furnish`.");
        md.AppendLine();
        md.AppendLine("| # | plot | the house | household | layout | pieces | rolled mats in place of | left out | triangles |");
        md.AppendLine("|---|---|---|---|---|---|---|---|---|");
        var houses = plan.plots.Where(p => p.type.kit == "rib house").OrderBy(p => (p.at - plan.market).sqrMagnitude).Take(20).ToList();
        var prints = new List<string>();
        for (int n = 0; n < houses.Count; n++)
        {
            var p = houses[n];
            var r = RecipeOf(p, out bool mirrored);
            var h = HouseholdOf(p, r, folk);
            var f = BoneRooms.Furnish(r, h);
            prints.Add(f.Fingerprint + "|" + string.Join(",", f.placed.Select(x => x.form)));
            md.AppendLine($"| {n + 1} | {F(p.at.x)}, {F(p.at.y)} | {Forms[Math.Max(0, p.form) % Forms.Length]}{(mirrored ? ", mirrored" : "")}, {F(r.frontage)} x {F(r.depth)} | {h} | {f.layout}{(f.mirrored ? ", the other hand" : "")} | {f.Pieces} | {(f.instead.Count == 0 ? "-" : string.Join("; ", f.instead))} | {(f.left.Count == 0 ? "-" : string.Join(", ", f.left))} | {f.Triangles:N0} |");
        }
        int same = 0;
        for (int a = 0; a < prints.Count; a++)
            for (int b = a + 1; b < prints.Count; b++)
                if (prints[a] == prints[b]) same++;
        md.AppendLine();
        md.AppendLine($"Pairs of the {houses.Count} that are the same room (layout, hand, every piece, its form and its place): **{same}** of {houses.Count * (houses.Count - 1) / 2}.");
        md.AppendLine();
        var byType = new SortedDictionary<string, (int rooms, long tris, int pieces)>();
        long all = 0;
        int rooms = 0;
        foreach (var p in plan.plots)
        {
            if (p.type.kit == null || !BoneRooms.Furnished(p.type.kit)) continue;
            var r = RecipeOf(p, out _);
            if (r == null || !r.Walled) continue;
            int flats = p.households != null && p.households.Length > 1 && BoneRooms.Home(p.type.kit) ? p.households.Length : 1;
            for (int flat = 0; flat < flats; flat++)
            {
                var h = BoneRooms.Home(p.type.kit) ? HouseholdOf(p, r, folk, flats > 1 ? flat + 1 : 0) : new KitHousehold { standing = p.standing, seed = KitHousehold.SeedOf(r.seed, 0) };
                var f = BoneRooms.Furnish(r, h);
                int t = f.Triangles;
                all += t;
                rooms++;
                var was = byType.TryGetValue(p.type.kit, out var v) ? v : (rooms: 0, tris: 0L, pieces: 0);
                byType[p.type.kit] = (was.rooms + 1, was.tris + t, was.pieces + f.placed.Count);
            }
        }
        md.AppendLine("| kind in Mawas | rooms | triangles, all | a room, mean | pieces a room, mean |");
        md.AppendLine("|---|---|---|---|---|");
        foreach (var kv in byType) md.AppendLine($"| {kv.Key} | {kv.Value.rooms} | {kv.Value.tris:N0} | {kv.Value.tris / Math.Max(1, kv.Value.rooms):N0} | {kv.Value.pieces / (float)Math.Max(1, kv.Value.rooms):0.0} |");
        md.AppendLine($"| all | {rooms} | {all:N0} | {all / Math.Max(1, rooms):N0} | |");
        md.AppendLine();
        md.AppendLine($"The homes' standing in the plan (how well off, `CityPlot.standing`): {string.Join(", ", plan.plots.Where(p => p.type.kit == "rib house" || p.type.kit == "kelp hut").GroupBy(p => $"{p.type.kit} {p.standing.ToString().ToLowerInvariant()}").OrderBy(g => g.Key).Select(g => $"{g.Count()} {g.Key}"))}; children in the city's homes: {folk.Count(x => x.age == AgeBand.Child)} of {folk.Count}.");
        md.AppendLine();
        md.AppendLine($"Worked in {watch.Elapsed.TotalSeconds:0.0} s.");
        File.WriteAllText(Path.Combine(folder, "mawas.md"), md.ToString());
        Console.WriteLine(md);
    }
}

static class KitSolidBounds
{
    public static (Vector3 lo, Vector3 hi) Bounds2(this KitSolid s)
    {
        s.Bounds(out var lo, out var hi);
        return (lo, hi);
    }
}
