using UnityEngine;
using static StrangePalette;

// The strange islands' ground in patches (#202), by the same drifts their plants stand in (PlantRulesWhite, Heat, Alive, Shade): the hard white plates and the pink crust, blown snow and bare lichen fell, the ash coloured by its warmth, the giant's bare skin round each breath, violet toward the geode's heart; and what their footpaths are worn to.
public static partial class IslandGroundCovers
{
    static Color Strange(string biome, int seed, IslandGround look, Color c, Vector2 p) => biome switch
    {
        PlantFields.SaltBiome => Salt(seed, look, c, p),
        "ice" => Patches(seed, p, c, (BlownSnow, 0.7f), (LichenFell, 0.75f), (look == IslandGround.High ? BlueIce : BareFrost, 0.45f)),
        "glass" => Patches(seed, p, c, (PaleDune, 0.7f), (GreenGlass, 0.6f), (look == IslandGround.Low ? FusedTan : BlackDrift, 0.55f)),
        "ashgarden" => Ash(seed, c, p),
        "rust" => Patches(seed, p, c, (IronGold, 0.65f), (IronDust, 0.8f), (look == IslandGround.Low ? IronPurple : IronBlack, 0.6f)),
        "whalefall" => look == IslandGround.Low ? Patches(seed, p, c, (RyeGround, 0.8f), (WrackGround, 0.75f), (BoneDust, 0.8f)) : Patches(seed, p, c, (RyeGround, 0.6f), (BoneDust, 0.7f), (CrustGround, 0.4f)),
        PlantFields.GiantBiome => Hide(seed, look, c, p),
        "dryreef" => Patches(seed, p, c, (ReefHeath, 0.6f), (ReefRosy, 0.6f), (ReefGrey, 0.6f)),
        "fungus" => Patches(seed, p, c, (SporeFloor, 0.75f), (look == IslandGround.High ? SporeCream : SporeMoss, 0.7f), (GlowFloor, 0.35f)),
        "glowmoss" => Patches(seed, p, c, (TealMoss, 0.6f), (PaleMoss, 0.45f), (DarkMould, 0.6f)),
        "bamboo" => Patches(seed, p, c, (BambooMoss, 0.7f), (BambooStraw, 0.4f), (BambooEarth, 0.45f)),
        "geode" => Geode(seed, c, p),
        _ => c,
    };

    static Color Salt(int seed, IslandGround look, Color c, Vector2 p)
    {
        float wide = Field(seed, 1, p, PlantFields.Wide), bed = Field(seed, 3, p, PlantFields.Bed);
        c = Color.Lerp(c, HardSalt, 0.8f * S(0.36f, 0.48f, wide));
        c = Color.Lerp(c, BrineShine, 0.75f * S(0.4f, 0.32f, wide));
        c = Color.Lerp(c, WortGround, 0.5f * S(0.38f, 0.28f, wide) * S(0.42f, 0.54f, bed));
        return Color.Lerp(c, PinkCrust, (look == IslandGround.Low ? 0.7f : 0.35f) * S(0.52f, 0.66f, Field(seed, 2, p, PlantFields.Glade)));
    }

    static Color Ash(int seed, Color c, Vector2 p)
    {
        float warm = Field(seed, PlantFields.HeatSalt, p, PlantFields.HeatWide), bed = Field(seed, 3, p, PlantFields.Bed);
        c = Color.Lerp(c, CoolAsh, 0.75f);
        c = Color.Lerp(c, GreenAsh, 0.6f * S(0.5f, 0.4f, warm) * S(0.36f, 0.52f, bed));
        c = Color.Lerp(c, HotAsh, 0.75f * S(0.54f, 0.64f, warm));
        return Color.Lerp(c, SulphurAsh, 0.9f * S(0.675f, 0.71f, warm));
    }

    static Color Hide(int seed, IslandGround look, Color c, Vector2 p)
    {
        float breath = Field(seed, PlantFields.BreathSalt, p, PlantFields.BreathWide), glade = Field(seed, 2, p, PlantFields.Glade), bed = Field(seed, 3, p, PlantFields.Bed);
        c = Color.Lerp(c, look == IslandGround.High ? PaleHide : DarkHide, 0.4f);
        c = Color.Lerp(c, WeedHide, 0.75f * S(0.36f, 0.5f, glade));
        c = Color.Lerp(c, PaleHide, 0.5f * S(0.56f, 0.7f, bed));
        return Color.Lerp(c, WarmHide, 0.9f * S(0.57f, 0.63f, breath));
    }

    static Color Geode(int seed, Color c, Vector2 p)
    {
        float wide = Field(seed, 1, p, PlantFields.Wide), bed = Field(seed, 3, p, PlantFields.Bed);
        c = Color.Lerp(c, LilacDust, 0.7f * S(0.42f, 0.54f, wide));
        c = Color.Lerp(c, EggGrey, 0.8f * S(0.5f, 0.38f, wide));
        c = Color.Lerp(c, VioletCrust, 0.55f * S(0.52f, 0.66f, bed));
        return Color.Lerp(c, FrostPale, 0.45f * S(0.58f, 0.7f, Field(seed, 2, p, PlantFields.Glade)));
    }

    static Color? TroddenStrange(string biome) => biome switch
    {
        PlantFields.SaltBiome => BrineShine,
        "ice" => BareFrost,
        "glass" => FusedTan,
        "ashgarden" => HotAsh,
        "rust" => IronGold,
        "whalefall" => BoneDust,
        PlantFields.GiantBiome => WarmHide,
        "dryreef" => ReefSand,
        "fungus" => SporeCream,
        "glowmoss" => DarkMould,
        "bamboo" => BambooStraw,
        "geode" => FrostPale,
        _ => null,
    };
}
