using UnityEngine;
using static IslandPlantPalette;

// The colours an ordinary island's ground takes in patches (#202), by the same drifts its plants stand in (PlantFields, PlantRules): hay and close turf and thin chalk on the downs, gold grass and cracked earth in the scrub, fed green and burrow earth on the bird mountain, needles and moss and heather ground on the fells; and the earth its footpath is worn to.
public static class IslandGroundCovers
{
    public static Color Cover(string biome, int seed, IslandGround look, Color colour, Vector2 p)
    {
        if (look != IslandGround.Low && look != IslandGround.Mid && look != IslandGround.High) return colour;
        return biome switch
        {
            "downs" => Downs(seed, look, colour, p),
            "thorn" => Thorn(seed, look, colour, p),
            "birdmount" => BirdMountain(seed, look, colour, p),
            "pines" => Pines(seed, look, colour, p),
            _ => colour,
        };
    }

    public static Color? Trodden(string biome) => biome switch
    {
        "thorn" => RedTrack,
        _ => null,
    };

    static float S(float from, float to, float x) => PlantFields.Step(from, to, x);

    static float Field(int seed, int salt, Vector2 p, float wide) => PlantFields.At(seed, salt, p, wide);

    static Color Downs(int seed, IslandGround look, Color c, Vector2 p)
    {
        float wide = Field(seed, 1, p, PlantFields.Wide), glade = Field(seed, 2, p, PlantFields.Glade), bed = Field(seed, 3, p, PlantFields.Bed);
        if (look == IslandGround.Low) return Color.Lerp(c, MeadowGold, 0.75f * S(0.4f, 0.6f, wide) * S(0.3f, 0.55f, bed));
        c = Color.Lerp(c, CloseTurf, 0.6f * S(0.55f, 0.4f, wide));
        return Color.Lerp(c, ThinChalk, (look == IslandGround.High ? 0.8f : 0.4f) * S(0.62f, 0.74f, glade) * S(0.45f, 0.65f, bed));
    }

    static Color Thorn(int seed, IslandGround look, Color c, Vector2 p)
    {
        float wide = Field(seed, 1, p, PlantFields.Wide), glade = Field(seed, 2, p, PlantFields.Glade), bed = Field(seed, 3, p, PlantFields.Bed);
        float bare = S(0.46f, 0.6f, wide);
        c = Color.Lerp(c, GoldGrass, 0.85f * (1f - bare) * (look == IslandGround.High ? 0.4f : 1f));
        c = Color.Lerp(c, CrackedEarth, 0.8f * bare);
        c = Color.Lerp(c, PalePan, 0.75f * bare * S(0.4f, 0.28f, glade));
        return Color.Lerp(c, DarkEarth, 0.45f * S(0.6f, 0.75f, bed));
    }

    static Color BirdMountain(int seed, IslandGround look, Color c, Vector2 p)
    {
        float wide = Field(seed, 1, p, PlantFields.Wide), glade = Field(seed, 2, p, PlantFields.Glade), bed = Field(seed, 3, p, PlantFields.Bed);
        c = Color.Lerp(c, SaltTurf, 0.7f);
        c = Color.Lerp(c, FedGreen, 0.9f * S(0.34f, 0.5f, wide));
        c = Color.Lerp(c, BurrowGround, 0.7f * S(0.5f, 0.62f, glade) * S(0.35f, 0.55f, bed));
        return Color.Lerp(c, Splashed, (look == IslandGround.High ? 0.8f : 0.35f) * S(0.6f, 0.72f, bed));
    }

    static Color Pines(int seed, IslandGround look, Color c, Vector2 p)
    {
        float wide = Field(seed, 1, p, PlantFields.Wide), glade = Field(seed, 2, p, PlantFields.Glade), bed = Field(seed, 3, p, PlantFields.Bed);
        float wood = S(0.4f, 0.5f, wide - 0.5f * S(0.62f, 0.72f, glade)) * (look == IslandGround.High ? 0.3f : 1f);
        c = Color.Lerp(c, FellGrass, (1f - wood) * 0.7f);
        c = Color.Lerp(c, HeatherGround, (1f - wood) * 0.6f * S(0.42f, 0.55f, glade));
        c = Color.Lerp(c, NeedleFloor, wood * 0.85f);
        return Color.Lerp(c, DeepMoss, wood * 0.9f * S(0.42f, 0.56f, bed));
    }
}
