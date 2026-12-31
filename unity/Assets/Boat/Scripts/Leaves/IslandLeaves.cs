using System;
using UnityEngine;

// The other islands' leaves with a drawn edge (#1709, -cut-leaves): which sheet of eight pictures each kind of ordinary island uses (the high forest island has the Forest sheet, ForestLeafed; a volcano that had its life before its city the Lava sheet, with the ohia's leaf and flower, and the back that is lived on the Hide sheet, with its thicket and its mane), which picture lies in which of a sheet's cells, and how wide each picture is at its foot, its middle and its tip, so the piece it is laid on is cut close round it. The last two cells of a sheet are the ones Look/Shaders/CutLeaf.shader never thins edge on (a trunk's bark, a leaf or a frond that stands alone). A sheet may be laid out anew without touching a plant: the plants name a picture, never a cell.
public enum LeafSheet { Fells, Jungle, Mangrove, Downs, Warm, Dry, Reef, Forest, Lava, Hide }

public enum LeafPicture
{
    PineCloud, PineBough, Heather, Birch, Bilberry, Creeper, PineBark, Bracken, Canopy, CanopyDeep, Climber, TreeFern, Taro, JungleBark, Mangle, MangleDeep, Nipa, MangleBark, Oak, OakDeep, May, Gorse, OakBark, Hibiscus, HibiscusGold, Thorn, ThornFlat, Scrub, ScrubGrey, DryCreeper, DryBark, SeaLace, Pompom, Flower, SpruceBough, ForestPine, TallLeaf, TallLeafDeep, Aspen, Underwood, ForestBark, OhiaLeaf, ThicketLeaf, ThicketCore, ManeLock,
}

public static class IslandLeaves
{
    public const int Cells = CutLeaves.Each, AloneFrom = 6;

    static readonly LeafPicture[][] sheets =
    {
        new[] { LeafPicture.PineCloud, LeafPicture.PineBough, LeafPicture.Heather, LeafPicture.Birch, LeafPicture.Bilberry, LeafPicture.Creeper, LeafPicture.PineBark, LeafPicture.Bracken },
        new[] { LeafPicture.Canopy, LeafPicture.CanopyDeep, LeafPicture.Climber, LeafPicture.TreeFern, LeafPicture.Bracken, LeafPicture.Creeper, LeafPicture.Taro, LeafPicture.JungleBark },
        new[] { LeafPicture.Mangle, LeafPicture.MangleDeep, LeafPicture.Nipa, LeafPicture.Climber, LeafPicture.Bracken, LeafPicture.Creeper, LeafPicture.Taro, LeafPicture.MangleBark },
        new[] { LeafPicture.Oak, LeafPicture.OakDeep, LeafPicture.May, LeafPicture.Gorse, LeafPicture.Heather, LeafPicture.Creeper, LeafPicture.OakBark, LeafPicture.Bracken },
        new[] { LeafPicture.Hibiscus, LeafPicture.HibiscusGold, LeafPicture.Canopy, LeafPicture.TreeFern, LeafPicture.Bracken, LeafPicture.Creeper, LeafPicture.Taro, LeafPicture.JungleBark },
        new[] { LeafPicture.Thorn, LeafPicture.ThornFlat, LeafPicture.Scrub, LeafPicture.ScrubGrey, LeafPicture.Bilberry, LeafPicture.DryCreeper, LeafPicture.DryBark, LeafPicture.Bracken },
        new[] { LeafPicture.SeaLace, LeafPicture.Pompom, LeafPicture.Scrub, LeafPicture.ScrubGrey, LeafPicture.DryCreeper, LeafPicture.Thorn, LeafPicture.Flower, LeafPicture.DryBark },
        new[] { LeafPicture.SpruceBough, LeafPicture.ForestPine, LeafPicture.TallLeaf, LeafPicture.TallLeafDeep, LeafPicture.Aspen, LeafPicture.Underwood, LeafPicture.ForestBark, LeafPicture.Bracken },
        new[] { LeafPicture.Pompom, LeafPicture.OhiaLeaf, LeafPicture.TreeFern, LeafPicture.Bracken, LeafPicture.Creeper, LeafPicture.Hibiscus, LeafPicture.Taro, LeafPicture.JungleBark },
        new[] { LeafPicture.ThicketLeaf, LeafPicture.ThicketCore, LeafPicture.ManeLock, LeafPicture.Scrub, LeafPicture.ScrubGrey, LeafPicture.DryCreeper, LeafPicture.Flower, LeafPicture.DryBark },
    };

    public static LeafPicture[] On(LeafSheet sheet) => sheets[(int)sheet];

    public static LeafSheet? Of(string biome, bool lived) => !lived ? Of(biome) : biome == PlantFields.ConeBiome ? LeafSheet.Lava : biome == PlantFields.GiantBiome ? LeafSheet.Hide : Of(biome);

    public static LeafSheet? Of(string biome) => biome switch
    {
        "pines" => LeafSheet.Fells,
        "jungle" => LeafSheet.Jungle,
        "mangrove" => LeafSheet.Mangrove,
        "downs" or "moor" or "birdmount" => LeafSheet.Downs,
        "palms" or PlantFields.ConeBiome or "organ" or "bamboo" => LeafSheet.Warm,
        "thorn" or "rust" or PlantFields.SaltBiome => LeafSheet.Dry,
        "dryreef" or "ashgarden" => LeafSheet.Reef,
        _ => null,
    };

    public static int CellOf(LeafSheet sheet, LeafPicture picture) => Array.IndexOf(sheets[(int)sheet], picture);

    public static bool Has(LeafSheet sheet, LeafPicture picture) => CellOf(sheet, picture) >= 0;

    static readonly float[] spray = { 0.24f, 0.5f, 0.36f }, cloud = { 0.36f, 0.5f, 0.3f }, bush = { 0.42f, 0.5f, 0.42f }, frond = { 0.12f, 0.34f, 0.1f }, hung = { 0.2f, 0.24f, 0.2f }, whole = { 0.5f, 0.5f, 0.5f }, bough = { 0.36f, 0.5f, 0.14f }, mane = { 0.44f, 0.48f, 0.38f };

    public static float[] HalfWide(LeafPicture picture) => picture switch
    {
        LeafPicture.PineCloud or LeafPicture.ThornFlat => cloud,
        LeafPicture.Heather or LeafPicture.Bilberry or LeafPicture.Gorse or LeafPicture.Creeper or LeafPicture.DryCreeper or LeafPicture.Underwood => bush,
        LeafPicture.Bracken or LeafPicture.TreeFern or LeafPicture.Nipa => frond,
        LeafPicture.Climber => hung,
        LeafPicture.SpruceBough => bough,
        LeafPicture.ManeLock => mane,
        LeafPicture.PineBark or LeafPicture.JungleBark or LeafPicture.MangleBark or LeafPicture.OakBark or LeafPicture.DryBark or LeafPicture.ForestBark or LeafPicture.Flower or LeafPicture.Taro => whole,
        _ => spray,
    };

    public static float HalfAt(LeafPicture picture, float v)
    {
        var h = HalfWide(picture);
        return v < 0.5f ? Mathf.Lerp(h[0], h[1], v * 2f) : Mathf.Lerp(h[1], h[2], v * 2f - 1f);
    }

    public static Vector2 Corner(LeafSheet sheet, LeafPicture picture, float u, float v, float open, float loose) => CutLeaves.Corner((LeafSpray)CellOf(sheet, picture), u, v, open, loose);
}
