using UnityEngine;
using static IslandPlantPalette;
using static StrangePalette;

// The ground's colours on an island that had its life before its city (#1807), but for the green downs, which keep their own: each kind of ground takes the tone of what is said to grow there (LivingHere) and only a third of its drifts', so that from the hill one sees the green ring round old bones, the black tongues of young lava between the woods, the grass over a well. LivedTones keeps it worked out once a cell. Wood that was cut back shows the open ground's tone as far as it was cut.
public static partial class IslandGroundCovers
{
    public const float ByDrifts = 0.35f, ByDriftsOnSkin = 0.1f;

    public static Color Lived(string biome, int seed, IslandGround look, Color colour, Vector2 p, LivingHere here)
    {
        if (!Earthy(look) || !here.any) return colour;
        var c = Color.Lerp(colour, Cover(biome, seed, look, colour, p), biome == PlantFields.GiantBiome ? ByDriftsOnSkin : ByDrifts);
        var (tone, most) = Tone(biome, here.grows);
        if (here.grows is not (Grows.Wood or Grows.Scrub)) return Color.Lerp(c, tone, most);
        var (open, bare) = Tone(biome, Grows.Meadow);
        return Color.Lerp(Color.Lerp(c, open, bare), Color.Lerp(c, tone, most), here.left);
    }

    public static bool Earthy(IslandGround look) => look is IslandGround.Low or IslandGround.Mid or IslandGround.High;

    static (Color tone, float most) Tone(string biome, Grows grows) => biome switch
    {
        PlantFields.ConeBiome => grows switch { Grows.Wood => (FernGround, 0.75f), Grows.Scrub => (FernGround, 0.4f), Grows.Bare => (BlackCinder, 0.8f), Grows.Meadow => (GoldGrass, 0.35f), Grows.Reed => (FernGround, 0.85f), _ => (AshPale, 0.2f) },
        "mangrove" => grows switch { Grows.Wood => (AlgaeMud, 0.7f), Grows.Scrub => (WetMud, 0.6f), Grows.Bare => (PaleSilt, 0.5f), Grows.Meadow => (SunGrass, 0.45f), Grows.Reed => (AlgaeMud, 0.85f), _ => (WetMud, 0.5f) },
        PlantFields.SaltBiome => grows switch { Grows.Wood => (SunGrass, 0.4f), Grows.Scrub => (WortGround, 0.3f), Grows.Bare => (HardSalt, 0.8f), Grows.Meadow => (GoldGrass, 0.4f), Grows.Reed => (WortGround, 0.6f), _ => (HardSalt, 0.3f) },
        "whalefall" => grows switch { Grows.Wood => (FedGreen, 0.8f), Grows.Meadow => (RyeGround, 0.85f), Grows.Scrub => (BoneDust, 0.6f), Grows.Bare => (BoneDust, 0.85f), Grows.Reed => (WrackGround, 0.7f), _ => (BoneDust, 0.4f) },
        "birdmount" => grows switch { Grows.Wood => (FedGreen, 0.85f), Grows.Scrub => (FedGreen, 0.5f), Grows.Meadow => (SaltTurf, 0.7f), Grows.Bare => (Splashed, 0.8f), Grows.Reed => (FedGreen, 0.9f), _ => (SaltTurf, 0.4f) },
        PlantFields.GiantBiome => grows switch { Grows.Wood => (DarkHide, 0.5f), Grows.Scrub => (WeedHide, 0.45f), Grows.Meadow => (WeedHide, 0.75f), Grows.Bare => (WarmHide, 0.05f), Grows.Reed => (DarkHide, 0.6f), _ => (PaleHide, 0.1f) },
        _ => grows switch { Grows.Wood => (SporeFloor, 0.75f), Grows.Scrub => (GlowFloor, 0.4f), Grows.Meadow => (SporeMoss, 0.7f), Grows.Bare => (SporeCream, 0.7f), Grows.Reed => (SporeMoss, 0.85f), _ => (SporeCream, 0.4f) },
    };
}
