using System.Collections.Generic;
using UnityEngine;

// The bone city's furniture indoors (C63, the owner: "interior furniture ... variety in interior layout and choice furniture"), each piece in three forms of the guide's own stuff (bone, baleen, kelp, beach rye, grey shingle, bone sand, soot and the kit's shared rope; the guide has no wood and no hide): a home's hearth, beds and the children's sleeping platform, rolled rye sleeping mats, a table, stools, chests, shelves, a hanging store and a lamp; each home craft's thing (the net frame, the basket heap, the band loom, the treenail block, the cord twister, the quern, the carving block); and each trade's things (the bone carver's bench and bone heap, the oil seller's jars, the baleen maker's comb bench and plate rack, the workshop's tool rack and work block, the inn's long tables, benches and casks, the screen-house's splitting horse and plate stack). A piece is laid on a plot's floor by its front (z 0, toward who uses it) with its back at z its depth; its uses say where a person stands, sits, kneels or lies at it and from where on the floor they come to it.
public enum KitUsePose { Stand, Sit, Kneel, Lie }

public readonly struct KitUse
{
    public readonly Vector3 at, from;
    public readonly float facing;
    public readonly KitUsePose pose;
    public readonly string piece;

    public KitUse(Vector3 at, Vector3 from, float facing, KitUsePose pose, string piece)
    {
        this.at = at;
        this.from = from;
        this.facing = facing;
        this.pose = pose;
        this.piece = piece;
    }
}

public sealed class IndoorPiece
{
    public readonly string name, kind, tells;
    public readonly KitUsePose pose;
    public readonly bool backed;
    public readonly float above;
    public readonly Vector3[] forms;
    public readonly string[] formTells;
    public readonly System.Action<KitRecipe, int> make;

    public IndoorPiece(string name, string kind, KitUsePose pose, bool backed, float above, Vector3[] forms, string[] formTells, System.Action<KitRecipe, int> make, string tells)
    {
        this.name = name;
        this.kind = kind;
        this.pose = pose;
        this.backed = backed;
        this.above = above;
        this.forms = forms;
        this.formTells = formTells;
        this.make = make;
        this.tells = tells;
    }

    public int Forms => forms.Length;

    readonly Dictionary<int, float> high = new();

    public float High(int form)
    {
        form = ((form % forms.Length) + forms.Length) % forms.Length;
        lock (high)
        {
            if (high.TryGetValue(form, out float h)) return h;
            BoneFurniture.Make(name, form).Footprint(out _, out var hi);
            return high[form] = hi.y;
        }
    }

    public float Clear(int form) => Mathf.Max(High(form), above);
}

public static class BoneFurniture
{
    const string Rib = "bone.rib", Vertebra = "bone.vertebra", Sand = "bone.bonesand", Shingle = "bone.shingle", Baleen = "bone.baleen", Kelp = "bone.kelp", Rye = "bone.rye", SplitFish = "bone.fish", Soot = "bone.soot", Rope = CityLooks.Rope;

    public const string Hearth = "hearth", Bed = "bed", BedForTwo = "bed for two", Platform = "sleeping platform", Mat = "sleeping mats", Table = "table", Stool = "stool",
        Chest = "chest", Shelf = "shelf", Hanging = "hanging store", Lamp = "lamp";
    public const string NetFrame = "net frame", BasketHeap = "basket heap", BandLoom = "band loom", TreenailBlock = "treenail block", CordTwister = "cord twister", Quern = "quern", CarvingBlock = "carving block";
    public const string CarverBench = "carver's bench", BoneHeap = "bone heap", OilJars = "oil jars", CombBench = "comb bench", PlateRack = "plate rack", ToolRack = "tool rack", WorkBlock = "work block",
        LongTable = "long table", InnBench = "inn bench", Cask = "cask", SplittingHorse = "splitting horse", PlateStack = "plate stack";

    public const string HomeKind = "home", CraftKind = "home craft", TradeKind = "trade";

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    public static readonly IndoorPiece[] All =
    {
        new IndoorPiece(Hearth, HomeKind, KitUsePose.Kneel, false, 1f, new[] { V(0.75f, 0.4f, 0.75f), V(1f, 0.5f, 0.7f), V(0.85f, 1.1f, 0.85f) },
            new[] { "a ring of grey shingle round a vertebra pot", "a long shingle pit kerbed in vertebrae, a rib spit across it on two drums", "a raised box of shingle in a vertebra kerb, a pot hung from a rib tripod" }, MakeHearth,
            "the household's fire, under the smoke gap, never against the kelp"),
        new IndoorPiece(Bed, HomeKind, KitUsePose.Lie, true, 0f, new[] { V(1.9f, 0.45f, 0.85f), V(1.9f, 0.38f, 0.85f), V(1.95f, 0.5f, 0.9f) },
            new[] { "a rib cradle: two short ribs, baleen slats, a rye mattress", "a rye mattress on a low shingle bank kerbed in vertebrae", "a box bed: rye on slats between baleen sides, a rib at its head" }, MakeBed,
            "one sleeper's bed, its long side to the wall"),
        new IndoorPiece(BedForTwo, HomeKind, KitUsePose.Lie, true, 0f, new[] { V(1.95f, 0.45f, 1.3f), V(1.95f, 0.38f, 1.3f), V(2f, 0.5f, 1.35f) },
            new[] { "a wide rib cradle of three short ribs", "a wide rye mattress on a shingle bank", "a wide box bed between baleen sides" }, MakeBed,
            "the couple's bed"),
        new IndoorPiece(Platform, HomeKind, KitUsePose.Lie, true, 0f, new[] { V(1.8f, 0.35f, 1.2f), V(1.7f, 0.3f, 1.1f), V(1.8f, 0.45f, 1.2f) },
            new[] { "rib slats on four vertebrae, rye mats along it", "a shingle bank heaped with dried kelp and rye mats", "slats on vertebrae fenced by low baleen plates" }, MakePlatform,
            "where the children sleep together"),
        new IndoorPiece(Mat, HomeKind, KitUsePose.Lie, true, 0f, new[] { V(0.8f, 0.22f, 0.4f), V(1.1f, 0.24f, 0.45f), V(0.9f, 0.3f, 0.6f) },
            new[] { "a rye mat rolled against the wall", "two rye mats rolled side by side", "a rye mat rolled on a heap of dried kelp" }, MakeMats,
            "a poor household's sleeping place: unrolled on the floor at night"),
        new IndoorPiece(Table, HomeKind, KitUsePose.Stand, false, 0f, new[] { V(1.1f, 0.68f, 0.8f), V(0.75f, 0.62f, 0.75f), V(1.15f, 0.7f, 0.6f) },
            new[] { "a shoulder blade on two rib arches crossed under it", "a great vertebra disc on a stack of two", "a baleen board on two vertebra trestles" }, MakeTable,
            "eaten at and worked at"),
        new IndoorPiece(Stool, HomeKind, KitUsePose.Sit, false, 0f, new[] { V(0.45f, 0.62f, 0.4f), V(0.6f, 0.42f, 0.3f), V(0.42f, 0.4f, 0.42f) },
            new[] { "a vertebra chair, its spine left standing for a back", "a short rib saddle on two vertebrae", "a rye cushion on a baleen drum filled with shingle" }, MakeStool,
            "sat on at the table or the hearth"),
        new IndoorPiece(Chest, HomeKind, KitUsePose.Stand, true, 0f, new[] { V(0.8f, 0.5f, 0.5f), V(0.7f, 0.45f, 0.55f), V(0.9f, 0.55f, 0.55f) },
            new[] { "a box of baleen plates on rib runners", "a hollow vertebra lidded with a shoulder blade", "a baleen box bound in rope with a rib lid" }, MakeChest,
            "the household's goods"),
        new IndoorPiece(Shelf, HomeKind, KitUsePose.Stand, true, 0f, new[] { V(1f, 1.3f, 0.35f), V(0.8f, 1f, 0.35f), V(1.1f, 1.4f, 0.3f) },
            new[] { "two rib rails on three vertebrae stacked", "shoulder blades on a stack of vertebrae either side", "baleen boards between two rib uprights" }, MakeShelf,
            "pots, cups and combs"),
        new IndoorPiece(Hanging, HomeKind, KitUsePose.Stand, true, 0f, new[] { V(0.6f, 1.6f, 0.4f), V(1f, 1.4f, 0.3f), V(0.6f, 1.5f, 0.5f) },
            new[] { "split fish hung from a rib pole in a vertebra foot", "kelp bundles hung on a baleen rail", "a rope net of dried fish on a rib hook" }, MakeHanging,
            "the food kept dry and off the floor"),
        new IndoorPiece(Lamp, HomeKind, KitUsePose.Stand, false, 0f, new[] { V(0.35f, 1.1f, 0.35f), V(0.6f, 1.25f, 0.25f), V(0.4f, 0.55f, 0.4f) },
            new[] { "a vertebra cup of oil on a rib stand", "a small rib hoop with its cup hung from the crown", "a cup on a stack of two vertebrae" }, MakeLamp,
            "whale oil burning in a vertebra's cup"),

        new IndoorPiece(NetFrame, CraftKind, KitUsePose.Sit, true, 0f, new[] { V(1.2f, 1.4f, 0.3f), V(0.9f, 1.2f, 0.5f), V(1.4f, 1.1f, 0.4f) },
            new[] { "a net hung on a rib frame", "a net over a rib tripod", "a net stretched on two rib posts" }, MakeNet,
            "a fisher's net, mended at the door or by the fire"),
        new IndoorPiece(BasketHeap, CraftKind, KitUsePose.Sit, false, 0f, new[] { V(0.7f, 0.5f, 0.5f), V(0.9f, 0.4f, 0.4f), V(0.6f, 0.7f, 0.6f) },
            new[] { "rye baskets stacked, one half made", "a row of baskets and a bundle of rye", "a tall basket and rye soaking in a vertebra tub" }, MakeBaskets,
            "a grower's baskets of plaited rye"),
        new IndoorPiece(BandLoom, CraftKind, KitUsePose.Sit, false, 0f, new[] { V(0.5f, 1f, 1f), V(0.4f, 0.6f, 1.1f), V(0.6f, 0.9f, 0.9f) },
            new[] { "a rib frame with its warp of cord to a vertebra weight", "a warp from a rib peg to a backstrap", "a rib frame with a band wound on a rib beam" }, MakeLoom,
            "a weaver's band loom"),
        new IndoorPiece(TreenailBlock, CraftKind, KitUsePose.Sit, false, 0f, new[] { V(0.5f, 0.45f, 0.5f), V(0.7f, 0.4f, 0.4f), V(0.5f, 0.5f, 0.6f) },
            new[] { "a vertebra block with its shavings and pegs", "a shoulder blade on a drum, pegs in a cup", "a block with a rib vice and a heap of pegs" }, MakeTreenail,
            "a boatwright's pegs of bone, whittled"),
        new IndoorPiece(CordTwister, CraftKind, KitUsePose.Sit, true, 0f, new[] { V(0.4f, 1f, 0.4f), V(0.8f, 0.8f, 0.3f), V(0.5f, 1.1f, 0.5f) },
            new[] { "a rib hook on a vertebra post, cord wound below", "two rib hooks on a rail, a hank between", "a tripod of short ribs, a coil at its foot" }, MakeCord,
            "a gatherer's cord twisted from kelp and rye"),
        new IndoorPiece(Quern, CraftKind, KitUsePose.Kneel, false, 0f, new[] { V(0.5f, 0.3f, 0.5f), V(0.6f, 0.35f, 0.6f), V(0.7f, 0.3f, 0.45f) },
            new[] { "two vertebra discs, a rib handle", "a disc on a shingle ring, a pot beside", "a saddle stone of a shoulder blade and its rubber" }, MakeQuern,
            "a cook's quern for dried fish and seed"),
        new IndoorPiece(CarvingBlock, CraftKind, KitUsePose.Sit, false, 0f, new[] { V(0.5f, 0.5f, 0.5f), V(0.7f, 0.45f, 0.4f), V(0.6f, 0.6f, 0.5f) },
            new[] { "a vertebra block, a carving on it", "a shoulder blade bench, carvings in a row", "a block and a little rack of finished pieces" }, MakeCarving,
            "an elder's carving"),

        new IndoorPiece(CarverBench, TradeKind, KitUsePose.Stand, true, 0f, new[] { V(1.3f, 0.8f, 0.6f), V(1.1f, 0.75f, 0.55f), V(1.4f, 0.85f, 0.5f) },
            new[] { "a shoulder blade on vertebra legs, a rib vice", "a baleen top on two drums, tools in a cup", "a long bench of two blades on three drums" }, MakeCarverBench,
            "the bone carver's bench"),
        new IndoorPiece(BoneHeap, TradeKind, KitUsePose.Stand, true, 0f, new[] { V(0.9f, 0.6f, 0.6f), V(0.7f, 0.5f, 0.5f), V(1f, 0.45f, 0.5f) },
            new[] { "ribs and a vertebra heaped", "short bones in a baleen bin", "sawn rib lengths stacked on two drums" }, MakeBoneHeap,
            "the carver's stock"),
        new IndoorPiece(OilJars, TradeKind, KitUsePose.Stand, true, 0f, new[] { V(0.9f, 0.7f, 0.45f), V(0.6f, 0.75f, 0.6f), V(1f, 0.55f, 0.4f) },
            new[] { "three vertebra jars in a row, stopped with rye", "two great jars and a ladle", "four small jars on a rib rack" }, MakeOilJars,
            "the oil seller's jars"),
        new IndoorPiece(CombBench, TradeKind, KitUsePose.Sit, true, 0f, new[] { V(1.2f, 0.75f, 0.5f), V(1f, 0.7f, 0.55f), V(1.3f, 0.8f, 0.45f) },
            new[] { "a baleen board on drums, combs laid out", "a blade on a drum with a rib clamp", "a long board on vertebrae, plates under it" }, MakeCombBench,
            "the baleen maker's bench where combs are cut"),
        new IndoorPiece(PlateRack, TradeKind, KitUsePose.Stand, true, 0f, new[] { V(1.2f, 1.5f, 0.4f), V(0.9f, 1.3f, 0.5f), V(1.3f, 1.2f, 0.35f) },
            new[] { "baleen plates stood in a rib rack", "plates leaned on a rib rail", "plates hung on cords from a rib bar" }, MakePlateRack,
            "baleen drying and waiting to be split"),
        new IndoorPiece(ToolRack, TradeKind, KitUsePose.Stand, true, 0f, new[] { V(0.9f, 1.3f, 0.25f), V(0.7f, 1.1f, 0.3f), V(1f, 1f, 0.3f) },
            new[] { "a rib rail on two posts, bone tools hung", "a baleen board with rib pegs", "a vertebra stack with tools stood in it" }, MakeToolRack,
            "the workshop's tools"),
        new IndoorPiece(WorkBlock, TradeKind, KitUsePose.Stand, false, 0f, new[] { V(0.6f, 0.55f, 0.6f), V(0.8f, 0.5f, 0.5f), V(0.55f, 0.6f, 0.55f) },
            new[] { "a great vertebra to work on", "a shoulder blade on two drums", "a drum with a rib held in a cord" }, MakeWorkBlock,
            "the workshop's block"),
        new IndoorPiece(LongTable, TradeKind, KitUsePose.Stand, false, 0f, new[] { V(2.2f, 0.72f, 0.8f), V(1.8f, 0.7f, 0.7f), V(2.4f, 0.75f, 0.75f) },
            new[] { "two shoulder blades end to end on rib trestles", "a baleen board on three drums", "planks of rib slats on vertebra stacks" }, MakeLongTable,
            "the inn's tables"),
        new IndoorPiece(InnBench, TradeKind, KitUsePose.Sit, false, 0f, new[] { V(2f, 0.45f, 0.35f), V(1.6f, 0.42f, 0.4f), V(2.2f, 0.5f, 0.35f) },
            new[] { "a rib bowed low between two vertebrae", "a baleen board on two drums", "two ribs side by side on three vertebrae" }, MakeInnBench,
            "the inn's benches"),
        new IndoorPiece(Cask, TradeKind, KitUsePose.Stand, true, 0f, new[] { V(0.6f, 0.8f, 0.6f), V(0.5f, 0.7f, 0.5f), V(0.9f, 0.6f, 0.45f) },
            new[] { "a hollowed vertebra lidded with a blade", "a drum of baleen staves bound in rope", "two small drums on a rib cradle" }, MakeCask,
            "the inn's drink"),
        new IndoorPiece(SplittingHorse, TradeKind, KitUsePose.Stand, false, 0f, new[] { V(1.4f, 0.8f, 0.5f), V(1.2f, 0.75f, 0.6f), V(1.5f, 0.7f, 0.45f) },
            new[] { "a rib beam on two pairs of splayed ribs, a plate in it", "a blade on two drums with a rib wedge", "a long drum-footed beam with a plate clamped" }, MakeHorse,
            "where the screen-house splits baleen"),
        new IndoorPiece(PlateStack, TradeKind, KitUsePose.Stand, true, 0f, new[] { V(1.1f, 0.6f, 0.5f), V(0.9f, 0.45f, 0.6f), V(1.2f, 0.5f, 0.45f) },
            new[] { "split plates stacked on two rib sills", "plates crossed in a heap on vertebrae", "plates bound in rope bundles" }, MakePlateStack,
            "split plates waiting to be stood into screens"),
    };

    public static IndoorPiece Of(string name) => System.Array.Find(All, p => p.name == name);

    public static KitRecipe Make(string name, int form, int seed = 0)
    {
        var p = Of(name);
        if (p == null) return null;
        form = ((form % p.Forms) + p.Forms) % p.Forms;
        var size = p.forms[form];
        var r = new KitRecipe("bone", name, BuildingRole.Furniture, false, size.x, size.z, seed);
        p.make(r, form);
        Uses(r, p, size);
        return r;
    }

    public const float FromOut = 0.4f;

    static void Uses(KitRecipe r, IndoorPiece p, Vector3 size)
    {
        float mid = size.x * 0.5f;
        switch (p.pose)
        {
            case KitUsePose.Lie:
                if (p.name == BedForTwo)
                {
                    r.Rest(V(size.x * 0.5f, size.y, size.z * 0.3f), 90f, RestPose.Lying);
                    r.Rest(V(size.x * 0.5f, size.y, size.z * 0.7f), 90f, RestPose.Lying);
                }
                else r.Rest(V(size.x * 0.5f, size.y, size.z * 0.5f), 90f, RestPose.Lying, p.name == Platform ? 3 : p.name == Mat ? 2 : 1);
                break;
            case KitUsePose.Sit when p.name == Stool || p.name == InnBench:
                r.Rest(V(mid, Mathf.Min(size.y, 0.45f), size.z * 0.5f), 0f, RestPose.Seat, p.name == InnBench ? 3 : 1);
                break;
        }
    }

    public static IEnumerable<KitUse> UsesOf(KitRecipe piece, IndoorPiece p)
    {
        var from = V(piece.frontage * 0.5f, 0f, -FromOut);
        if (piece.rests.Count > 0)
        {
            foreach (var rest in piece.rests) yield return new KitUse(rest.at, rest.pose == RestPose.Lying ? from : V(rest.at.x, 0f, -FromOut), rest.facing, p.pose, p.name);
            yield break;
        }
        yield return new KitUse(p.pose == KitUsePose.Stand ? from : V(piece.frontage * 0.5f, 0f, -FromOut * 0.75f), from, 0f, p.pose, p.name);
    }

    static void Box(KitRecipe r, KitPart part, string look, Vector3 lo, Vector3 hi) => KitBuildings.Slab(r, part, look, lo, hi);

    static void Dressed(KitRecipe r, KitPart part, string look, Vector3 lo, Vector3 hi)
    {
        r.Bones = BoneForm.Plain;
        KitBuildings.Slab(r, part, look, lo, hi);
        r.Bones = BoneForm.Fitted;
    }

    static void Drum(KitRecipe r, Vector3 foot, float wide, float high, string look = Vertebra)
    {
        r.Bones = BoneForm.AlongY;
        r.Begin(KitPart.Footing, look);
        r.Add(SolidShape.Round, look, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity);
        r.Bones = BoneForm.Fitted;
    }

    static void Disc(KitRecipe r, Vector3 foot, float wide, float high, string look)
    {
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Round, look, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity);
    }

    static void Blade(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        r.Begin(KitPart.Plank, Rib);
        r.Add(SolidShape.Pyramid, Rib, (lo + hi) * 0.5f, hi - lo, Quaternion.identity);
    }

    static void Slats(KitRecipe r, string look, float x0, float x1, float z0, float z1, float y, float thick, float slat, float gap)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Decking, look);
        for (float z = z0; z + slat <= z1 + 1e-3f; z += slat + gap) r.Box(look, V(x0, y - thick, z), V(x1, y, z + slat));
        r.Bones = BoneForm.Fitted;
    }

    static void MakeHearth(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                KitParts.Footing(r, Shingle, V(f * 0.5f, 0f, d * 0.5f), f * 0.36f, 0.16f, 3 + r.seed, 8);
                KitParts.Tub(r, Vertebra, V(f * 0.5f, 0.02f, d * 0.5f), 0.36f, 0.3f);
                Disc(r, V(f * 0.5f, 0.28f, d * 0.5f), 0.26f, 0.04f, Soot);
                break;
            case 1:
                Box(r, KitPart.Floor, Shingle, V(0.12f, 0f, 0.12f), V(f - 0.12f, 0.05f, d - 0.12f));
                Box(r, KitPart.Floor, Soot, V(0.25f, 0.05f, 0.22f), V(f - 0.25f, 0.07f, d - 0.22f));
                r.Bones = BoneForm.AlongX;
                r.Begin(KitPart.Footing, Vertebra);
                r.Box(Vertebra, V(0f, 0f, 0f), V(f, 0.14f, 0.12f));
                r.Box(Vertebra, V(0f, 0f, d - 0.12f), V(f, 0.14f, d));
                r.Bones = BoneForm.Fitted;
                Drum(r, V(0.08f, 0f, d * 0.5f), 0.14f, 0.42f);
                Drum(r, V(f - 0.08f, 0f, d * 0.5f), 0.14f, 0.42f);
                KitParts.Beam(r, Rib, V(0.02f, 0.46f, d * 0.5f), V(f - 0.02f, 0.46f, d * 0.5f), 0.05f);
                break;
            default:
                r.Bones = BoneForm.AlongX;
                r.Begin(KitPart.Footing, Vertebra);
                r.Box(Vertebra, V(0f, 0f, 0f), V(f, 0.25f, 0.16f));
                r.Box(Vertebra, V(0f, 0f, d - 0.16f), V(f, 0.25f, d));
                r.Bones = BoneForm.AlongZ;
                r.Box(Vertebra, V(0f, 0f, 0.16f), V(0.16f, 0.25f, d - 0.16f));
                r.Box(Vertebra, V(f - 0.16f, 0f, 0.16f), V(f, 0.25f, d - 0.16f));
                r.Bones = BoneForm.Fitted;
                Box(r, KitPart.Floor, Shingle, V(0.16f, 0f, 0.16f), V(f - 0.16f, 0.22f, d - 0.16f));
                foreach (var foot in new[] { V(0.08f, 0f, 0.1f), V(f - 0.08f, 0f, 0.1f), V(f * 0.5f, 0f, d - 0.08f) })
                    KitParts.Beam(r, Rib, foot, V(f * 0.5f, 1.1f, d * 0.45f), 0.05f);
                KitParts.Beam(r, Rope, V(f * 0.5f, 1.08f, d * 0.45f), V(f * 0.5f, 0.6f, d * 0.45f), 0.015f);
                KitParts.Tub(r, Vertebra, V(f * 0.5f, 0.36f, d * 0.45f), 0.32f, 0.24f);
                break;
        }
    }

    static void MakeBed(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(r.type).forms[form].y;
        switch (form)
        {
            case 0:
            {
                int ribs = d > 1.1f ? 3 : 2;
                for (int i = 0; i < ribs; i++)
                {
                    float x = 0.15f + (f - 0.3f) * i / (ribs - 1);
                    KitParts.Arch(r, Rib, null, 0.05f, d - 0.05f, x, 0.09f, 0.4f, 0f, -0.32f, 0.08f, false);
                }
                Slats(r, Baleen, 0.1f, f - 0.1f, 0.08f, d - 0.08f, top - 0.12f, 0.03f, 0.12f, 0.04f);
                Box(r, KitPart.Floor, Rye, V(0.12f, top - 0.12f, 0.1f), V(f - 0.12f, top, d - 0.1f));
                break;
            }
            case 1:
                Box(r, KitPart.Floor, Shingle, V(0.05f, 0f, 0.05f), V(f - 0.05f, top - 0.2f, d - 0.05f));
                r.Bones = BoneForm.AlongX;
                r.Begin(KitPart.Footing, Vertebra);
                r.Box(Vertebra, V(0f, 0f, 0f), V(f, top - 0.16f, 0.12f));
                r.Bones = BoneForm.Fitted;
                Box(r, KitPart.Floor, Rye, V(0.08f, top - 0.2f, 0.12f), V(f - 0.08f, top - 0.08f, d - 0.06f));
                Box(r, KitPart.Floor, Rye, V(0.08f, top - 0.08f, 0.15f), V(0.45f, top, d - 0.12f));
                break;
            default:
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0f), V(f, top - 0.05f, 0.05f));
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, d - 0.05f), V(f, top + 0.25f, d));
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0.05f), V(0.05f, top + 0.15f, d - 0.05f));
                Dressed(r, KitPart.Panel, Baleen, V(f - 0.05f, 0f, 0.05f), V(f, top + 0.1f, d - 0.05f));
                Slats(r, Rib, 0.05f, f - 0.05f, 0.08f, d - 0.08f, top - 0.12f, 0.03f, 0.1f, 0.05f);
                Box(r, KitPart.Floor, Rye, V(0.07f, top - 0.12f, 0.07f), V(f - 0.07f, top, d - 0.07f));
                KitParts.Beam(r, Rib, V(0.02f, top + 0.2f, 0.02f), V(0.02f, top + 0.2f, d - 0.02f), 0.06f);
                break;
        }
    }

    static void MakePlatform(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(Platform).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (var c in new[] { V(0.15f, 0f, 0.15f), V(f - 0.15f, 0f, 0.15f), V(0.15f, 0f, d - 0.15f), V(f - 0.15f, 0f, d - 0.15f) }) Drum(r, c, 0.26f, top - 0.1f);
                Slats(r, Rib, 0.02f, f - 0.02f, 0.02f, d - 0.02f, top - 0.06f, 0.04f, 0.13f, 0.03f);
                for (int k = 0; k < 3; k++) Box(r, KitPart.Floor, Rye, V(0.08f + k * (f - 0.16f) / 3f, top - 0.06f, 0.1f), V(0.08f + (k + 1) * (f - 0.16f) / 3f - 0.04f, top, d - 0.1f));
                break;
            case 1:
                Box(r, KitPart.Floor, Shingle, V(0f, 0f, 0f), V(f, top - 0.15f, d));
                r.Begin(KitPart.Pitch, Kelp);
                r.Add(SolidShape.Box, Kelp, V(f * 0.5f, top - 0.1f, d * 0.5f), V(f - 0.1f, 0.1f, d - 0.1f), Quaternion.identity);
                for (int k = 0; k < 2; k++) Box(r, KitPart.Floor, Rye, V(0.1f + k * (f - 0.2f) * 0.5f, top - 0.05f, 0.15f), V(0.1f + (k + 1) * (f - 0.2f) * 0.5f - 0.05f, top, d - 0.15f));
                break;
            default:
                foreach (var c in new[] { V(0.15f, 0f, 0.15f), V(f - 0.15f, 0f, 0.15f), V(0.15f, 0f, d - 0.15f), V(f - 0.15f, 0f, d - 0.15f) }) Drum(r, c, 0.24f, top - 0.25f);
                Slats(r, Rib, 0.02f, f - 0.02f, 0.02f, d - 0.02f, top - 0.2f, 0.04f, 0.13f, 0.03f);
                Box(r, KitPart.Floor, Rye, V(0.06f, top - 0.2f, 0.06f), V(f - 0.06f, top - 0.1f, d - 0.06f));
                for (int k = 0; k < 4; k++) Dressed(r, KitPart.Panel, Baleen, V(0.05f + k * (f - 0.1f) / 4f, 0f, d - 0.05f), V(0.05f + (k + 1) * (f - 0.1f) / 4f - 0.03f, top + 0.05f + 0.05f * (k % 2), d));
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0.05f), V(0.05f, top, d - 0.05f));
                Dressed(r, KitPart.Panel, Baleen, V(f - 0.05f, 0f, 0.05f), V(f, top, d - 0.05f));
                break;
        }
    }

    static void Roll(KitRecipe r, float x0, float x1, float z, float y, float thick)
    {
        r.Begin(KitPart.Panel, Rye);
        r.Add(SolidShape.Round, Rye, V((x0 + x1) * 0.5f, y + thick * 0.5f, z), V(thick, x1 - x0, thick), Quaternion.Euler(0f, 0f, 90f));
        KitParts.Lashing(r, V(x0 + (x1 - x0) * 0.25f, y + thick * 0.5f, z), thick, false);
        KitParts.Lashing(r, V(x0 + (x1 - x0) * 0.75f, y + thick * 0.5f, z), thick, false);
    }

    static void MakeMats(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Roll(r, 0.02f, f - 0.02f, d * 0.5f, 0f, 0.22f);
                break;
            case 1:
                Roll(r, 0.02f, f - 0.02f, d * 0.28f, 0f, 0.2f);
                Roll(r, 0.06f, f - 0.06f, d * 0.72f, 0f, 0.2f);
                break;
            default:
                r.Begin(KitPart.Pitch, Kelp);
                r.Add(SolidShape.Box, Kelp, V(f * 0.5f, 0.05f, d * 0.5f), V(f, 0.1f, d), Quaternion.identity);
                Roll(r, 0.05f, f - 0.05f, d * 0.5f, 0.1f, 0.2f);
                break;
        }
    }

    static void MakeTable(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(Table).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Arch(r, Rib, null, 0.12f, f - 0.12f, d * 0.4f, 0.08f, 0f, 0f, top - 0.1f, 0.07f);
                KitParts.Arch(r, Rib, null, 0.1f, d - 0.1f, f * 0.5f, 0.08f, 0f, 0f, top - 0.1f, 0.07f, false);
                Blade(r, V(0f, top - 0.1f, 0f), V(f, top, d));
                break;
            case 1:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.4f, 0.28f);
                Drum(r, V(f * 0.5f, 0.28f, d * 0.5f), 0.34f, 0.24f);
                Disc(r, V(f * 0.5f, top - 0.1f, d * 0.5f), f, 0.1f, Vertebra);
                break;
            default:
                foreach (float x in new[] { 0.12f, f - 0.12f })
                {
                    Drum(r, V(x, 0f, d * 0.5f), 0.2f, top - 0.05f);
                    KitParts.Beam(r, Rib, V(x, 0.05f, 0.05f), V(x, 0.05f, d - 0.05f), 0.06f);
                }
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                break;
        }
    }

    static void MakeStool(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, 0.2f, d * 0.45f), V(0.34f, 0.4f, 0.32f), Quaternion.identity);
                r.Begin(KitPart.Post, Vertebra);
                r.Add(SolidShape.Pyramid, Vertebra, V(f * 0.5f, 0.52f, d * 0.85f), V(0.12f, 0.24f, 0.08f), Quaternion.Euler(-8f, 0f, 0f));
                break;
            case 1:
                Drum(r, V(0.1f, 0f, d * 0.5f), 0.18f, 0.28f);
                Drum(r, V(f - 0.1f, 0f, d * 0.5f), 0.18f, 0.28f);
                KitParts.Arch(r, Rib, null, 0.06f, f - 0.06f, d * 0.5f, 0.12f, 0.28f, 0f, 0.12f, 0.1f);
                break;
            default:
                r.Begin(KitPart.Tub, Baleen);
                r.Add(SolidShape.Round, Baleen, V(f * 0.5f, 0.15f, d * 0.5f), V(f - 0.04f, 0.3f, d - 0.04f), Quaternion.identity);
                KitParts.Lashing(r, V(f * 0.5f, 0.2f, d * 0.5f), f - 0.04f);
                Disc(r, V(f * 0.5f, 0.3f, d * 0.5f), f - 0.02f, 0.1f, Rye);
                break;
        }
    }

    static void MakeChest(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Chest).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Beam(r, Rib, V(0f, 0.04f, 0.08f), V(f, 0.04f, 0.08f), 0.07f);
                KitParts.Beam(r, Rib, V(0f, 0.04f, d - 0.08f), V(f, 0.04f, d - 0.08f), 0.07f);
                KitParts.Screen(r, null, Baleen, V(0.04f, 0.08f, 0.02f), true, f - 0.08f, h - 0.08f, 4, 1, d - 0.04f);
                Dressed(r, KitPart.Panel, Baleen, V(0.03f, h - 0.03f, 0.02f), V(f - 0.03f, h, d - 0.02f));
                break;
            case 1:
                r.Begin(KitPart.Tub, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, (h - 0.06f) * 0.5f, d * 0.5f), V(f, h - 0.06f, d), Quaternion.identity, KitCost.Of(SolidShape.Round) * 2);
                Blade(r, V(0.02f, h - 0.06f, 0.02f), V(f - 0.02f, h, d - 0.02f));
                break;
            default:
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0f), V(f, h - 0.08f, d));
                foreach (float x in new[] { 0.18f, f - 0.18f }) KitParts.Lashing(r, V(x, (h - 0.08f) * 0.5f, d * 0.5f), d, false);
                KitParts.Beam(r, Rib, V(0f, h - 0.04f, d * 0.5f), V(f, h - 0.04f, d * 0.5f), 0.08f);
                break;
        }
    }

    static void MakeShelf(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Shelf).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (float x in new[] { 0.1f, f * 0.5f, f - 0.1f })
                    for (int k = 0; k < 3; k++) Drum(r, V(x, k * h / 3f, d * 0.5f), 0.18f, h / 3f - 0.02f);
                KitParts.Beam(r, Rib, V(0f, h * 0.48f, d * 0.5f), V(f, h * 0.48f, d * 0.5f), 0.1f);
                KitParts.Beam(r, Rib, V(0f, h - 0.02f, d * 0.5f), V(f, h - 0.02f, d * 0.5f), 0.1f);
                Pots(r, f, d, h * 0.48f + 0.05f, 3);
                break;
            case 1:
                foreach (float x in new[] { 0.1f, f - 0.1f })
                    for (int k = 0; k < 3; k++) Drum(r, V(x, k * h / 3f, d * 0.5f), 0.18f, h / 3f - 0.02f);
                Blade(r, V(0f, h * 0.33f, 0f), V(f, h * 0.33f + 0.06f, d));
                Blade(r, V(0f, h - 0.06f, 0f), V(f, h, d));
                Pots(r, f, d, h * 0.33f + 0.06f, 2);
                break;
            default:
                KitParts.Post(r, Rib, V(0.04f, 0f, d * 0.5f), h, 0.08f);
                KitParts.Post(r, Rib, V(f - 0.04f, 0f, d * 0.5f), h, 0.08f);
                for (int k = 1; k <= 3; k++) Dressed(r, KitPart.Plank, Baleen, V(0.08f, k * h / 3f - 0.04f, 0f), V(f - 0.08f, k * h / 3f, d));
                Pots(r, f, d, h / 3f, 4);
                break;
        }
    }

    static void Pots(KitRecipe r, float f, float d, float y, int n)
    {
        for (int k = 0; k < n; k++) Disc(r, V((k + 0.5f) * f / n, y, d * 0.5f), 0.12f, 0.14f, Vertebra);
    }

    static void HungFish(KitRecipe r, float x0, float x1, float y, float z, int n)
    {
        r.Begin(KitPart.Panel, SplitFish);
        for (int k = 0; k < n; k++)
        {
            float x = x0 + (x1 - x0) * (k + 0.5f) / n;
            r.Add(SolidShape.Prism, SplitFish, V(x, y - 0.2f, z), V(0.12f, 0.36f, 0.02f), Quaternion.Euler(0f, 0f, 180f));
        }
    }

    static void MakeHanging(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Hanging).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.3f, 0.22f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.22f, d * 0.5f), h - 0.22f, 0.07f);
                KitParts.Beam(r, Rib, V(0.02f, h - 0.1f, d * 0.5f), V(f - 0.02f, h - 0.1f, d * 0.5f), 0.05f);
                HungFish(r, 0.05f, f - 0.05f, h - 0.12f, d * 0.5f, 4);
                break;
            case 1:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.6f), h, 0.07f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.6f), h, 0.07f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, h - 0.08f, d * 0.4f), V(f, h, d * 0.8f));
                r.Begin(KitPart.Pitch, Kelp);
                for (int k = 0; k < 3; k++) r.Add(SolidShape.Cone, Kelp, V(0.2f + k * (f - 0.4f) * 0.5f, h - 0.4f, d * 0.6f), V(0.18f, 0.6f, 0.14f), Quaternion.Euler(180f, 0f, 0f));
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.6f), 0.26f, 0.2f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.2f, d * 0.6f), h - 0.2f, 0.07f);
                KitParts.Beam(r, Rib, V(f * 0.5f, h - 0.05f, d * 0.6f), V(f * 0.5f, h - 0.2f, d * 0.3f), 0.05f);
                r.Begin(KitPart.Panel, Rope);
                r.Add(SolidShape.Round, Rope, V(f * 0.5f, h - 0.6f, d * 0.35f), V(0.32f, 0.6f, 0.28f), Quaternion.identity);
                HungFish(r, f * 0.5f - 0.12f, f * 0.5f + 0.12f, h - 0.45f, d * 0.35f, 2);
                break;
        }
    }

    static void Flame(KitRecipe r, Vector3 cup)
    {
        Disc(r, cup, 0.16f, 0.07f, Vertebra);
        r.Begin(KitPart.Tub, Soot);
        r.Add(SolidShape.Cone, Soot, cup + V(0f, 0.1f, 0f), V(0.04f, 0.06f, 0.04f), Quaternion.identity);
    }

    static void MakeLamp(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Lamp).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.28f, 0.16f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.16f, d * 0.5f), h - 0.24f, 0.05f);
                Flame(r, V(f * 0.5f, h - 0.08f, d * 0.5f));
                break;
            case 1:
                KitParts.Arch(r, Rib, Vertebra, 0.06f, f - 0.06f, d * 0.5f, 0.06f, 0f, 0.12f, h - 0.16f, 0.05f);
                KitParts.Beam(r, Rope, V(f * 0.5f, h - 0.06f, d * 0.5f), V(f * 0.5f, h - 0.4f, d * 0.5f), 0.012f);
                Flame(r, V(f * 0.5f, h - 0.47f, d * 0.5f));
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.34f, 0.24f);
                Drum(r, V(f * 0.5f, 0.24f, d * 0.5f), 0.28f, 0.22f);
                Flame(r, V(f * 0.5f, 0.46f, d * 0.5f));
                break;
        }
    }

    static void Net(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Screen, Rope);
        int cols = Mathf.Max(2, Mathf.RoundToInt((hi.x - lo.x) / 0.12f)), rows = Mathf.Max(2, Mathf.RoundToInt((hi.y - lo.y) / 0.12f));
        for (int i = 0; i <= cols; i++)
        {
            float x = Mathf.Lerp(lo.x, hi.x, i / (float)cols);
            r.Box(Rope, V(x - 0.006f, lo.y, lo.z), V(x + 0.006f, hi.y, hi.z));
        }
        for (int j = 0; j <= rows; j++)
        {
            float y = Mathf.Lerp(lo.y, hi.y, j / (float)rows);
            r.Box(Rope, V(lo.x, y - 0.006f, lo.z), V(hi.x, y + 0.006f, hi.z));
        }
        r.Bones = BoneForm.Fitted;
    }

    static void MakeNet(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(NetFrame).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Arch(r, Rib, Vertebra, 0.06f, f - 0.06f, d * 0.6f, 0.07f, 0f, 0.2f, h - 0.25f, 0.06f);
                Net(r, V(0.2f, 0.25f, d * 0.6f - 0.01f), V(f - 0.2f, h - 0.3f, d * 0.6f + 0.01f));
                break;
            case 1:
                foreach (var foot in new[] { V(0.05f, 0f, 0.05f), V(f - 0.05f, 0f, 0.05f), V(f * 0.5f, 0f, d - 0.05f) })
                    KitParts.Beam(r, Rib, foot, V(f * 0.5f, h, d * 0.4f), 0.05f);
                r.Begin(KitPart.Panel, Rope);
                r.Add(SolidShape.Cone, Rope, V(f * 0.5f, h * 0.45f, d * 0.4f), V(f * 0.6f, h * 0.8f, d * 0.55f), Quaternion.identity);
                break;
            default:
                Drum(r, V(0.08f, 0f, d * 0.5f), 0.16f, 0.2f);
                Drum(r, V(f - 0.08f, 0f, d * 0.5f), 0.16f, 0.2f);
                KitParts.Post(r, Rib, V(0.08f, 0.2f, d * 0.5f), h - 0.2f, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.08f, 0.2f, d * 0.5f), h - 0.2f, 0.06f);
                Net(r, V(0.12f, 0.35f, d * 0.5f - 0.01f), V(f - 0.12f, h - 0.1f, d * 0.5f + 0.01f));
                KitParts.Tub(r, Baleen, V(f * 0.5f, 0f, d * 0.2f), 0.24f, 0.16f);
                break;
        }
    }

    static void Basket(KitRecipe r, Vector3 foot, float wide, float high)
    {
        r.Begin(KitPart.Tub, Rye);
        r.Add(SolidShape.Round, Rye, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity);
    }

    static void MakeBaskets(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Basket(r, V(0.2f, 0f, d * 0.5f), 0.36f, 0.26f);
                Basket(r, V(0.2f, 0.26f, d * 0.5f), 0.3f, 0.22f);
                Basket(r, V(f - 0.18f, 0f, d * 0.5f), 0.32f, 0.12f);
                break;
            case 1:
                for (int k = 0; k < 3; k++) Basket(r, V(0.15f + k * 0.28f, 0f, d * 0.5f), 0.24f, 0.2f + 0.06f * (k % 2));
                Roll(r, 0.05f, f - 0.05f, d * 0.85f, 0f, 0.1f);
                break;
            default:
                Basket(r, V(0.2f, 0f, d * 0.5f), 0.36f, f > 0.5f ? 0.7f : 0.5f);
                KitParts.Tub(r, Vertebra, V(f - 0.14f, 0f, d * 0.4f), 0.26f, 0.2f);
                r.Begin(KitPart.Pitch, Rye);
                r.Add(SolidShape.Cone, Rye, V(f - 0.14f, 0.3f, d * 0.4f), V(0.14f, 0.3f, 0.14f), Quaternion.identity);
                break;
        }
    }

    static void MakeLoom(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(BandLoom).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Arch(r, Rib, Vertebra, 0.05f, f - 0.05f, d - 0.1f, 0.06f, 0f, 0.12f, h - 0.2f, 0.05f);
                Drum(r, V(f * 0.5f, 0f, 0.12f), 0.16f, 0.14f);
                Warp(r, V(f * 0.5f, h - 0.15f, d - 0.1f), V(f * 0.5f, 0.14f, 0.12f), 0.08f);
                break;
            case 1:
                KitParts.Post(r, Rib, V(f * 0.5f, 0f, d - 0.06f), h, 0.05f);
                Warp(r, V(f * 0.5f, h - 0.1f, d - 0.06f), V(f * 0.5f, 0.35f, 0.1f), 0.07f);
                KitParts.Beam(r, Rib, V(f * 0.5f - 0.12f, 0.35f, 0.1f), V(f * 0.5f + 0.12f, 0.35f, 0.1f), 0.04f);
                Disc(r, V(f * 0.5f, 0f, 0.15f), 0.36f, 0.04f, Rye);
                break;
            default:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.85f), h, 0.05f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.85f), h, 0.05f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.05f, d * 0.85f), V(f - 0.05f, h - 0.05f, d * 0.85f), 0.05f);
                KitParts.Beam(r, Rib, V(0.05f, 0.3f, 0.15f), V(f - 0.05f, 0.3f, 0.15f), 0.07f);
                Drum(r, V(0.05f, 0f, 0.15f), 0.12f, 0.27f);
                Drum(r, V(f - 0.05f, 0f, 0.15f), 0.12f, 0.27f);
                Warp(r, V(f * 0.5f, h - 0.07f, d * 0.85f), V(f * 0.5f, 0.32f, 0.15f), 0.1f);
                break;
        }
    }

    static void Warp(KitRecipe r, Vector3 top, Vector3 foot, float wide)
    {
        r.Bones = BoneForm.Plain;
        var along = foot - top;
        r.Begin(KitPart.Screen, Rope);
        for (int k = 0; k < 5; k++)
        {
            float x = (k / 4f - 0.5f) * wide;
            KitParts.Beam(r, Rope, top + V(x, 0f, 0f), foot + V(x * 0.6f, 0f, 0f), 0.006f, false);
        }
        r.Begin(KitPart.Panel, Kelp);
        r.Add(SolidShape.Box, Kelp, top + along * 0.75f, V(wide * 0.7f, along.magnitude * 0.3f, 0.01f), Quaternion.FromToRotation(Vector3.up, -along.normalized));
        r.Bones = BoneForm.Fitted;
    }

    static void Pegs(KitRecipe r, Vector3 at, int n)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Post, Rib);
        for (int k = 0; k < n; k++) r.Add(SolidShape.Box, Rib, at + V(0.03f * (k % 4) - 0.05f, 0.015f, 0.03f * (k / 4)), V(0.015f, 0.015f, 0.12f), Quaternion.Euler(0f, 20f * k, 0f));
        r.Bones = BoneForm.Fitted;
    }

    static void MakeTreenail(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.42f, 0.4f);
                Pegs(r, V(f * 0.5f, 0.4f, d * 0.45f), 6);
                Disc(r, V(0.1f, 0f, 0.1f), 0.16f, 0.02f, Sand);
                break;
            case 1:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.3f, 0.32f);
                Blade(r, V(0.02f, 0.32f, 0.02f), V(f - 0.02f, 0.38f, d - 0.02f));
                Disc(r, V(f - 0.12f, 0.38f, d * 0.5f), 0.12f, 0.1f, Vertebra);
                Pegs(r, V(0.2f, 0.38f, d * 0.4f), 5);
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.4f), 0.4f, 0.36f);
                KitParts.Beam(r, Rib, V(f * 0.3f, 0.36f, d * 0.3f), V(f * 0.3f, 0.5f, d * 0.3f), 0.05f);
                KitParts.Beam(r, Rib, V(f * 0.7f, 0.36f, d * 0.3f), V(f * 0.7f, 0.5f, d * 0.3f), 0.05f);
                Pegs(r, V(f * 0.5f, 0f, d * 0.85f), 8);
                break;
        }
    }

    static void MakeCord(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(CordTwister).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.26f, 0.24f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.24f, d * 0.5f), h - 0.24f, 0.05f);
                KitParts.Beam(r, Rib, V(f * 0.5f, h - 0.02f, d * 0.5f), V(f * 0.5f, h - 0.1f, d * 0.1f), 0.04f);
                KitParts.Beam(r, Rope, V(f * 0.5f, h - 0.1f, d * 0.1f), V(f * 0.5f, 0.3f, 0.02f), 0.015f);
                Disc(r, V(f * 0.5f, 0.24f, d * 0.5f), 0.2f, 0.06f, Rope);
                break;
            case 1:
                KitParts.Post(r, Rib, V(0.06f, 0f, d * 0.6f), h, 0.05f);
                KitParts.Post(r, Rib, V(f - 0.06f, 0f, d * 0.6f), h, 0.05f);
                KitParts.Beam(r, Rope, V(0.06f, h * 0.8f, d * 0.6f), V(f - 0.06f, h * 0.8f, d * 0.6f), 0.02f);
                KitParts.Beam(r, Rope, V(0.06f, h * 0.7f, d * 0.6f), V(f - 0.06f, h * 0.72f, d * 0.6f), 0.02f);
                Disc(r, V(f * 0.5f, 0f, d * 0.4f), 0.24f, 0.08f, Kelp);
                break;
            default:
                foreach (var foot in new[] { V(0.05f, 0f, 0.05f), V(f - 0.05f, 0f, 0.05f), V(f * 0.5f, 0f, d - 0.05f) })
                    KitParts.Beam(r, Rib, foot, V(f * 0.5f, h, d * 0.45f), 0.04f);
                KitParts.Beam(r, Rope, V(f * 0.5f, h - 0.02f, d * 0.45f), V(f * 0.5f, 0.12f, d * 0.45f), 0.02f);
                Disc(r, V(f * 0.5f, 0f, d * 0.45f), 0.3f, 0.1f, Rope);
                break;
        }
    }

    static void MakeQuern(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Disc(r, V(f * 0.5f, 0f, d * 0.5f), 0.42f, 0.14f, Vertebra);
                Disc(r, V(f * 0.5f, 0.14f, d * 0.5f), 0.38f, 0.1f, Vertebra);
                KitParts.Post(r, Rib, V(f * 0.5f + 0.13f, 0.24f, d * 0.5f), 0.12f, 0.03f);
                break;
            case 1:
                KitParts.Footing(r, Shingle, V(f * 0.5f, 0f, d * 0.5f), 0.22f, 0.1f, 7, 6);
                Disc(r, V(f * 0.5f, 0f, d * 0.5f), 0.34f, 0.16f, Vertebra);
                Disc(r, V(f * 0.5f, 0.16f, d * 0.5f), 0.3f, 0.1f, Vertebra);
                KitParts.Tub(r, Vertebra, V(f - 0.08f, 0f, 0.08f), 0.14f, 0.12f);
                break;
            default:
                Blade(r, V(0f, 0f, 0f), V(f, 0.16f, d));
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, 0.21f, d * 0.5f), V(0.1f, f * 0.4f, 0.1f), Quaternion.Euler(0f, 0f, 90f));
                Disc(r, V(f * 0.15f, 0.16f, d * 0.5f), 0.12f, 0.03f, Sand);
                break;
        }
    }

    static void Carving(KitRecipe r, Vector3 at, float high)
    {
        r.Begin(KitPart.Panel, Rib);
        r.Add(SolidShape.Prism, Rib, at + V(0f, high * 0.5f, 0f), V(high * 1.4f, high, high * 0.4f), Quaternion.identity);
    }

    static void MakeCarving(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.4f, 0.4f);
                Carving(r, V(f * 0.5f, 0.4f, d * 0.5f), 0.1f);
                break;
            case 1:
                Drum(r, V(0.12f, 0f, d * 0.5f), 0.18f, 0.36f);
                Drum(r, V(f - 0.12f, 0f, d * 0.5f), 0.18f, 0.36f);
                Blade(r, V(0f, 0.36f, 0f), V(f, 0.42f, d));
                for (int k = 0; k < 3; k++) Carving(r, V(0.15f + k * (f - 0.3f) * 0.5f, 0.42f, d * 0.5f), 0.06f);
                break;
            default:
                Drum(r, V(0.2f, 0f, d * 0.5f), 0.36f, 0.4f);
                Carving(r, V(0.2f, 0.4f, d * 0.5f), 0.12f);
                KitParts.Post(r, Rib, V(f - 0.08f, 0f, d * 0.5f), 0.6f, 0.04f);
                KitParts.Beam(r, Rib, V(f - 0.2f, 0.45f, d * 0.5f), V(f - 0.02f, 0.45f, d * 0.5f), 0.03f);
                Carving(r, V(f - 0.12f, 0.46f, d * 0.5f), 0.05f);
                break;
        }
    }

    static void Legs(KitRecipe r, float f, float d, float top, int n, float wide)
    {
        for (int k = 0; k < n; k++) Drum(r, V(0.15f + (f - 0.3f) * k / Mathf.Max(1, n - 1), 0f, d * 0.5f), wide, top);
    }

    static void MakeCarverBench(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(CarverBench).forms[form].y;
        switch (form)
        {
            case 0:
                Legs(r, f, d, top - 0.08f, 2, 0.24f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f, top, d));
                KitParts.Post(r, Rib, V(f - 0.12f, top, d * 0.3f), 0.2f, 0.05f);
                Carving(r, V(f * 0.4f, top, d * 0.5f), 0.08f);
                break;
            case 1:
                Legs(r, f, d, top - 0.05f, 2, 0.3f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                KitParts.Tub(r, Vertebra, V(f - 0.15f, top, d * 0.6f), 0.14f, 0.14f);
                Pegs(r, V(f * 0.3f, top, d * 0.4f), 4);
                break;
            default:
                Legs(r, f, d, top - 0.08f, 3, 0.22f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f * 0.52f, top, d));
                Blade(r, V(f * 0.48f, top - 0.08f, 0f), V(f, top, d));
                Carving(r, V(f * 0.25f, top, d * 0.5f), 0.1f);
                Carving(r, V(f * 0.7f, top, d * 0.5f), 0.07f);
                break;
        }
    }

    static void Bones(KitRecipe r, Vector3 at, float len, int n, float rise)
    {
        for (int k = 0; k < n; k++)
        {
            float y = at.y + 0.05f + (k / 3) * rise, z = at.z + (k % 3 - 1) * 0.12f;
            KitParts.Beam(r, Rib, V(at.x - len * 0.5f, y, z), V(at.x + len * 0.5f, y + 0.03f * (k % 2), z), 0.07f);
        }
    }

    static void MakeBoneHeap(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Bones(r, V(f * 0.5f, 0f, d * 0.5f), f - 0.1f, 6, 0.1f);
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.8f, 0.25f, d * 0.5f), V(0.3f, 0.3f, 0.28f), Quaternion.identity);
                break;
            case 1:
                KitParts.Screen(r, null, Baleen, V(0.02f, 0f, 0.02f), true, f - 0.04f, 0.4f, 3, 1, d - 0.04f);
                Bones(r, V(f * 0.5f, 0.3f, d * 0.5f), f * 0.5f, 3, 0.06f);
                break;
            default:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.2f, 0.18f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.2f, 0.18f);
                Bones(r, V(f * 0.5f, 0.18f, d * 0.5f), f - 0.05f, 6, 0.08f);
                break;
        }
    }

    static void Jar(KitRecipe r, Vector3 foot, float wide, float high)
    {
        r.Begin(KitPart.Tub, Vertebra);
        r.Add(SolidShape.Round, Vertebra, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity, KitCost.Of(SolidShape.Round) * 2);
        r.Begin(KitPart.Tub, Rye);
        r.Add(SolidShape.Dome, Rye, foot + Vector3.up * high, V(wide * 0.45f, 0.06f, wide * 0.45f), Quaternion.identity);
    }

    static void MakeOilJars(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                for (int k = 0; k < 3; k++) Jar(r, V(0.15f + k * (f - 0.3f) * 0.5f, 0f, d * 0.5f), 0.28f, 0.6f + 0.08f * (k % 2));
                break;
            case 1:
                Jar(r, V(0.18f, 0f, d * 0.6f), 0.34f, 0.74f);
                Jar(r, V(f - 0.15f, 0f, d * 0.4f), 0.28f, 0.6f);
                KitParts.Beam(r, Rib, V(0.18f, 0.74f, d * 0.6f), V(0.05f, 0.35f, 0.05f), 0.03f);
                break;
            default:
                KitParts.Beam(r, Rib, V(0f, 0.18f, d * 0.2f), V(f, 0.18f, d * 0.2f), 0.06f);
                KitParts.Beam(r, Rib, V(0f, 0.18f, d * 0.8f), V(f, 0.18f, d * 0.8f), 0.06f);
                Drum(r, V(0.06f, 0f, d * 0.5f), 0.12f, 0.15f);
                Drum(r, V(f - 0.06f, 0f, d * 0.5f), 0.12f, 0.15f);
                for (int k = 0; k < 4; k++) Jar(r, V(0.14f + k * (f - 0.28f) / 3f, 0.2f, d * 0.5f), 0.2f, 0.32f);
                break;
        }
    }

    static void MakeCombBench(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(CombBench).forms[form].y;
        switch (form)
        {
            case 0:
                Legs(r, f, d, top - 0.05f, 2, 0.26f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                for (int k = 0; k < 4; k++) Dressed(r, KitPart.Panel, Baleen, V(0.15f + k * 0.2f, top, d * 0.3f), V(0.3f + k * 0.2f, top + 0.015f, d * 0.6f));
                break;
            case 1:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.34f, top - 0.07f);
                Blade(r, V(0f, top - 0.07f, 0f), V(f, top, d));
                KitParts.Arch(r, Rib, null, f - 0.3f, f - 0.05f, d * 0.5f, 0.04f, top, 0f, 0.12f, 0.03f);
                break;
            default:
                Legs(r, f, d, top - 0.05f, 3, 0.22f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                for (int k = 0; k < 5; k++) Dressed(r, KitPart.Panel, Baleen, V(0.1f + k * 0.22f, 0.02f, d * 0.85f), V(0.12f + k * 0.22f, top - 0.1f, d - 0.02f));
                break;
        }
    }

    static void Plates(KitRecipe r, float x0, float x1, float z, float y, float high, int n, float lean)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Panel, Baleen);
        for (int k = 0; k < n; k++)
        {
            float x = x0 + (x1 - x0) * (k + 0.5f) / n, h = high * (0.85f + 0.15f * ((k * 7) % 3) / 2f);
            r.Add(SolidShape.Box, Baleen, V(x, y + h * 0.5f, z), V((x1 - x0) / n - 0.02f, h, 0.02f), Quaternion.Euler(lean, 0f, 0f));
        }
        r.Bones = BoneForm.Fitted;
    }

    static void MakePlateRack(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(PlateRack).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Beam(r, Rib, V(0f, 0.05f, d * 0.5f), V(f, 0.05f, d * 0.5f), 0.08f);
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.1f, d * 0.5f), V(f - 0.05f, h - 0.1f, d * 0.5f), 0.05f);
                Plates(r, 0.1f, f - 0.1f, d * 0.5f, 0.1f, h - 0.25f, 6, 0f);
                break;
            case 1:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.85f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.85f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.05f, d * 0.85f), V(f - 0.05f, h - 0.05f, d * 0.85f), 0.05f);
                Plates(r, 0.08f, f - 0.08f, d * 0.5f, 0f, h - 0.15f, 5, -14f);
                break;
            default:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.05f, d * 0.5f), V(f - 0.05f, h - 0.05f, d * 0.5f), 0.05f);
                Plates(r, 0.1f, f - 0.1f, d * 0.5f, 0.35f, h - 0.5f, 6, 0f);
                for (int k = 0; k < 6; k++) KitParts.Beam(r, Rope, V(0.1f + (f - 0.2f) * (k + 0.5f) / 6f, h - 0.08f, d * 0.5f), V(0.1f + (f - 0.2f) * (k + 0.5f) / 6f, h - 0.15f - 0.02f * k, d * 0.5f), 0.01f);
                break;
        }
    }

    static void MakeToolRack(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(ToolRack).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.6f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.6f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.15f, d * 0.6f), V(f - 0.05f, h - 0.15f, d * 0.6f), 0.06f);
                for (int k = 0; k < 4; k++) KitParts.Beam(r, Rib, V(0.2f + k * 0.17f, h - 0.17f, d * 0.4f), V(0.2f + k * 0.17f, h - 0.6f - 0.08f * (k % 2), d * 0.4f), 0.03f);
                break;
            case 1:
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0.2f, d * 0.8f), V(f, h, d));
                for (int k = 0; k < 3; k++) KitParts.Beam(r, Rib, V(0.15f + k * 0.2f, h * 0.7f, d * 0.8f), V(0.15f + k * 0.2f, h * 0.7f, d * 0.4f), 0.03f);
                Drum(r, V(f * 0.5f, 0f, d * 0.6f), 0.2f, 0.2f);
                break;
            default:
                Drum(r, V(f * 0.3f, 0f, d * 0.5f), 0.28f, 0.3f);
                Drum(r, V(f * 0.7f, 0f, d * 0.5f), 0.28f, 0.3f);
                for (int k = 0; k < 5; k++) KitParts.Beam(r, Rib, V(f * (0.2f + 0.15f * k), 0.25f, d * 0.5f), V(f * (0.18f + 0.15f * k), h, d * (0.4f + 0.04f * k)), 0.03f);
                break;
        }
    }

    static void MakeWorkBlock(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(WorkBlock).forms[form].y;
        switch (form)
        {
            case 0:
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, top * 0.5f, d * 0.5f), V(f - 0.05f, top, d - 0.05f), Quaternion.identity);
                break;
            case 1:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.22f, top - 0.08f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.22f, top - 0.08f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f, top, d));
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), f - 0.05f, top - 0.1f);
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.5f), V(f, top - 0.05f, d * 0.5f), 0.08f);
                KitParts.Lashing(r, V(f * 0.5f, top - 0.05f, d * 0.5f), 0.1f, false);
                break;
        }
    }

    static void MakeLongTable(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(LongTable).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (float x in new[] { 0.2f, f - 0.2f }) KitParts.Arch(r, Rib, null, 0.08f, d - 0.08f, x, 0.08f, 0f, 0f, top - 0.1f, 0.07f, false);
                Blade(r, V(0f, top - 0.1f, 0f), V(f * 0.52f, top, d));
                Blade(r, V(f * 0.48f, top - 0.1f, 0f), V(f, top, d));
                break;
            case 1:
                Legs(r, f, d, top - 0.06f, 3, 0.28f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.06f, 0f), V(f, top, d));
                break;
            default:
                foreach (float x in new[] { 0.2f, f * 0.5f, f - 0.2f })
                {
                    Drum(r, V(x, 0f, d * 0.5f), 0.24f, (top - 0.06f) * 0.5f);
                    Drum(r, V(x, (top - 0.06f) * 0.5f, d * 0.5f), 0.2f, (top - 0.06f) * 0.5f);
                }
                Slats(r, Rib, 0f, f, 0f, d, top, 0.06f, 0.14f, 0.03f);
                break;
        }
        Disc(r, V(f * 0.3f, top, d * 0.5f), 0.12f, 0.1f, Vertebra);
        Disc(r, V(f * 0.65f, top, d * 0.4f), 0.12f, 0.1f, Vertebra);
    }

    static void MakeInnBench(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(InnBench).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.26f, top - 0.12f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.26f, top - 0.12f);
                KitParts.Arch(r, Rib, null, 0.1f, f - 0.1f, d * 0.5f, 0.14f, top - 0.12f, 0f, 0.1f, 0.12f);
                break;
            case 1:
                Legs(r, f, d, top - 0.05f, 2, 0.26f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                break;
            default:
                Legs(r, f, d, top - 0.1f, 3, 0.22f);
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.3f), V(f, top - 0.05f, d * 0.3f), 0.1f);
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.7f), V(f, top - 0.05f, d * 0.7f), 0.1f);
                break;
        }
    }

    static void MakeCask(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Cask).forms[form].y;
        switch (form)
        {
            case 0:
                Jar(r, V(f * 0.5f, 0f, d * 0.5f), f - 0.04f, h - 0.06f);
                Blade(r, V(0.05f, h - 0.06f, 0.05f), V(f - 0.05f, h, d - 0.05f));
                break;
            case 1:
                KitParts.Screen(r, null, Baleen, V(0.02f, 0f, 0.02f), true, f - 0.04f, h, 4, 1, d - 0.04f);
                KitParts.Lashing(r, V(f * 0.5f, h * 0.25f, d * 0.5f), f);
                KitParts.Lashing(r, V(f * 0.5f, h * 0.75f, d * 0.5f), f);
                Disc(r, V(f * 0.5f, h, d * 0.5f), f * 0.5f, 0.04f, Rye);
                break;
            default:
                KitParts.Arch(r, Rib, null, 0.02f, d - 0.02f, 0.1f, 0.06f, 0f, 0f, -0.2f, 0.06f, false);
                KitParts.Arch(r, Rib, null, 0.02f, d - 0.02f, f - 0.1f, 0.06f, 0f, 0f, -0.2f, 0.06f, false);
                for (int k = 0; k < 2; k++)
                {
                    r.Begin(KitPart.Tub, Vertebra);
                    r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, 0.16f + k * 0.28f, d * 0.5f), V(0.3f, f - 0.1f, 0.3f), Quaternion.Euler(0f, 0f, 90f), KitCost.Of(SolidShape.Round) * 2);
                }
                break;
        }
    }

    static void MakeHorse(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(SplittingHorse).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (float x in new[] { 0.15f, f - 0.15f })
                {
                    KitParts.Beam(r, Rib, V(x, 0f, 0.02f), V(x, top - 0.05f, d * 0.5f), 0.05f);
                    KitParts.Beam(r, Rib, V(x, 0f, d - 0.02f), V(x, top - 0.05f, d * 0.5f), 0.05f);
                }
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.5f), V(f, top - 0.05f, d * 0.5f), 0.08f);
                Plates(r, f * 0.3f, f * 0.7f, d * 0.5f, top - 0.05f, 0.5f, 1, 0f);
                break;
            case 1:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.24f, top - 0.08f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.24f, top - 0.08f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f, top, d));
                r.Begin(KitPart.Post, Rib);
                r.Add(SolidShape.Prism, Rib, V(f * 0.5f, top + 0.05f, d * 0.5f), V(0.08f, 0.1f, 0.12f), Quaternion.identity);
                break;
            default:
                Legs(r, f, d, top - 0.08f, 3, 0.2f);
                KitParts.Beam(r, Rib, V(0f, top - 0.04f, d * 0.5f), V(f, top - 0.04f, d * 0.5f), 0.08f);
                Plates(r, 0.1f, f * 0.6f, d * 0.5f, top, 0.03f, 2, 90f);
                KitParts.Lashing(r, V(f * 0.35f, top, d * 0.5f), 0.12f, false);
                break;
        }
    }

    static void MakePlateStack(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(PlateStack).forms[form].y;
        r.Bones = BoneForm.Plain;
        switch (form)
        {
            case 0:
                KitParts.Beam(r, Rib, V(0f, 0.04f, 0.1f), V(f, 0.04f, 0.1f), 0.07f, false);
                KitParts.Beam(r, Rib, V(0f, 0.04f, d - 0.1f), V(f, 0.04f, d - 0.1f), 0.07f, false);
                r.Begin(KitPart.Panel, Baleen);
                for (int k = 0; k < 6; k++) r.Box(Baleen, V(0.02f + 0.01f * (k % 2), 0.08f + k * (h - 0.1f) / 6f, 0.02f), V(f - 0.02f - 0.02f * (k % 3), 0.08f + (k + 1) * (h - 0.1f) / 6f - 0.01f, d - 0.02f));
                break;
            case 1:
                Drum(r, V(0.2f, 0f, d * 0.5f), 0.2f, 0.12f);
                Drum(r, V(f - 0.2f, 0f, d * 0.5f), 0.2f, 0.12f);
                r.Bones = BoneForm.Plain;
                r.Begin(KitPart.Panel, Baleen);
                for (int k = 0; k < 5; k++) r.Add(SolidShape.Box, Baleen, V(f * 0.5f, 0.15f + k * 0.06f, d * 0.5f), V(f * 0.8f, 0.03f, d * 0.4f), Quaternion.Euler(0f, k % 2 == 0 ? 20f : -20f, 0f));
                break;
            default:
                r.Begin(KitPart.Panel, Baleen);
                for (int k = 0; k < 3; k++) r.Box(Baleen, V(0.02f + k * (f - 0.04f) / 3f, 0f, 0.05f), V((k + 1) * (f - 0.04f) / 3f - 0.02f, h - 0.05f * k, d - 0.05f));
                r.Bones = BoneForm.Fitted;
                for (int k = 0; k < 3; k++) KitParts.Lashing(r, V(0.02f + (k + 0.5f) * (f - 0.04f) / 3f, h * 0.5f, d * 0.5f), d - 0.1f, false);
                break;
        }
        r.Bones = BoneForm.Fitted;
    }
}
