using System.Collections.Generic;
using UnityEngine;
using static BoneFurnitureCrafts;
using static BoneFurnitureHome;
using static BoneFurnitureParts;
using static BoneFurnitureTrades;

// The bone city's furniture indoors (C63, the owner: "interior furniture ... variety in interior layout and choice furniture"), each piece in three forms of the guide's own stuff (bone, baleen, kelp, beach rye, grey shingle, bone sand, soot and the kit's shared rope; the guide has no wood and no hide): a home's hearth, beds and the children's sleeping platform, rolled rye sleeping mats, a table, stools, chests, shelves, a hanging store and a lamp; each home craft's thing (the net frame, the basket heap, the band loom, the treenail block, the cord twister, the quern, the carving block); and each trade's things (the bone carver's bench and bone heap, the oil seller's jars, the baleen maker's comb bench and plate rack, the workshop's tool rack and work block, the inn's long tables, benches and casks, the screen-house's splitting horse and plate stack). A piece is laid on a plot's floor by its front (z 0, toward who uses it) with its back at z its depth; its uses say where a person stands, sits, kneels or lies at it and from where on the floor they come to it.
public static class BoneFurniture
{
    public const string Hearth = "hearth", Bed = "bed", BedForTwo = "bed for two", Platform = "sleeping platform", Mat = "sleeping mats", Table = "table", Stool = "stool";
    public const string BasketHeap = "basket heap", TreenailBlock = "treenail block", Quern = "quern", CarvingBlock = "carving block";
    public const string BoneHeap = "bone heap", OilJars = "oil jars", LongTable = "long table", SplittingHorse = "splitting horse";
    public const string HomeKind = "home", CraftKind = "home craft", TradeKind = "trade";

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
}
