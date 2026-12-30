using System.Collections.Generic;
using UnityEngine;

// The rules of an island that had its life before its city (#1807), the green downs' here and the other grounds' in PlantRulesLivingKinds: the same plants as its kind's own, laid where the land is said to grow them (LivingHere) and not by drifts alone. On green downs: oaks where the wood is, with bluebells and boughs in its shade and bracken at its edge, none in the open; hawthorn and gorse in the scrub that closes its edge; a tall meadow where few graze and short turf with daisies and anthills where many do; plumed grass for reeds; flints and stones where the chalk is bare. Where the water's dirt stays (#1819, washed) the flowers and the tall grass are thin on gravel, thorns stand along a gravelly bed, and mud bears a rich wet meadow.
public static partial class PlantRules
{
    public const string LivingBiome = "downs";

    static readonly PlantRule[] living = Whole(LivingDowns(), LivingBiome);

    static readonly PlantRule[] washed = Washed();

    public static PlantRule[] Living(string biome, bool onWhatWaterLeft = false) => biome != LivingBiome ? livingKinds.TryGetValue(biome ?? "", out var kind) ? kind : Of(biome) : onWhatWaterLeft ? washed : living;

    static PlantRule[] Washed()
    {
        var all = new List<PlantRule>(living);
        all.AddRange(new[]
        {
            new PlantRule { kind = IslandPlant.Hawthorn, shapes = 2, every = 5.5f, share = 0.55f, room = 1.2f, crown = 2f, stem = 0.16f, size = new Vector2(0.6f, 1.3f), combed = true, steepest = 0.7f, fromAWay = 0.5f, sunk = 0.08f, group = 1, groupReach = 3f, where = at => at.living.bedside * S(1.6f, 2.4f, at.height) * S(0.36f, 0.5f, at.glade) },
            new PlantRule { kind = IslandPlant.SwordGrass, shapes = 3, every = 0.95f, share = 0.95f, room = 0.2f, size = new Vector2(0.75f, 1.3f), combed = true, inWater = true, lowest = -0.12f, fromAWay = 0.5f, steepest = 0.5f, where = at => at.living.Of(Grows.Reed) * at.living.muddy * S(0.3f, 0.5f, at.bed) * S(0.3f, 0.46f, at.glade) },
            new PlantRule { kind = IslandPlant.MeadowGrass, shapes = 3, every = 1.3f, share = 0.9f, size = new Vector2(0.95f, 1.5f), withSlope = 0.6f, fromAWay = 0.25f, where = at => InMeadow(at) * at.living.muddy * S(0.3f, 0.5f, at.bed) },
            new PlantRule { kind = IslandPlant.SwordGrass, shapes = 3, every = 2.6f, share = 0.8f, room = 0.2f, size = new Vector2(0.5f, 0.9f), combed = true, fromAWay = 0.5f, group = 2, groupReach = 0.8f, where = at => InMeadow(at) * at.living.muddy * S(0.45f, 0.62f, at.glade) },
        });
        return all.ToArray();
    }

    static float OnGravel(PlantPlace at) => 1f - 0.85f * at.living.stony;

    static PlantRule[] Whole(PlantRule[] own, string biome)
    {
        var all = new List<PlantRule>(own);
        all.AddRange(PlantBanks.Of(biome));
        all.AddRange(PlantBeaches.Of(biome));
        return all.ToArray();
    }

    public static LivingHere Lives(LivingHere said, PlantPlace at, string biome = LivingBiome)
    {
        if (biome != LivingBiome) return said.any ? said : Beyond(biome, at);
        if (said.any && (said.grows != Grows.Strand || at.Beach || !at.Dry)) return said;
        var kind = Hanger(at) > 0.5f ? Grows.Wood : S(0.35f, 0.6f, at.glade) * at.exposed > 0.3f ? Grows.Scrub : Grows.Meadow;
        return new LivingHere { any = true, grows = kind, left = 1f, grazed = S(0.4f, 0.7f, at.wide) };
    }

    static float InMeadow(PlantPlace at) => at.living.Of(Grows.Meadow) * (1f - S(0.15f, 0.5f, at.shade));

    static float InTheThorns(PlantPlace at) => Mathf.Max(at.living.Of(Grows.Scrub), at.living.grows == Grows.Wood ? S(0.9f, 0.35f, at.living.left) * S(0f, 0.2f, at.living.left) * 0.5f : 0f);

    static float Tall(PlantPlace at) => InMeadow(at) * (1f - 0.92f * at.living.grazed);

    static PlantRule[] LivingDowns() => new[]
    {
        new PlantRule { kind = IslandPlant.Oak, shapes = 3, every = 7.6f, share = 0.97f, room = 2.3f, crown = 6.2f, stem = 0.45f, size = new Vector2(0.7f, 1.25f), steepest = 0.75f, fromAWay = 2.2f, sunk = 0.15f, where = at => at.living.Of(Grows.Wood) },
        new PlantRule { kind = IslandPlant.Oak, shapes = 3, every = 31f, share = 0.5f, room = 2.4f, crown = 4.5f, stem = 0.35f, size = new Vector2(0.45f, 0.8f), steepest = 0.5f, fromAWay = 2.5f, sunk = 0.12f, where = at => at.living.Of(Grows.Scrub) },
        new PlantRule { kind = IslandPlant.Hawthorn, shapes = 2, every = 7.5f, share = 0.7f, room = 1.3f, crown = 2f, stem = 0.16f, size = new Vector2(0.65f, 1.2f), combed = true, steepest = 0.8f, fromAWay = 1.4f, sunk = 0.08f, group = 1, groupReach = 4f, where = at => InTheThorns(at) * S(0.3f, 0.55f, at.glade) },
        new PlantRule { kind = IslandPlant.Hawthorn, shapes = 2, every = 46f, share = 0.4f, room = 1.4f, crown = 2f, stem = 0.16f, size = new Vector2(0.7f, 1.1f), combed = true, steepest = 0.5f, fromAWay = 2f, sunk = 0.08f, where = at => InMeadow(at) * (1f - at.living.grazed) },
        new PlantRule { kind = IslandPlant.Gorse, shapes = 2, every = 6.5f, share = 0.8f, room = 0.7f, size = new Vector2(0.65f, 1.25f), steepest = 0.95f, fromAWay = 0.9f, sunk = 0.08f, group = 3, groupReach = 2.8f, where = at => InTheThorns(at) * S(0.62f, 0.45f, at.glade) * (1f - at.shade) },
        new PlantRule { kind = IslandPlant.Bough, shapes = 2, every = 13f, share = 0.45f, room = 1.2f, size = new Vector2(0.8f, 1.2f), withSlope = 1f, fromAWay = 1.4f, sunk = 0.1f, steepest = 0.6f, where = at => S(0.4f, 0.9f, at.shade) * at.living.Of(Grows.Wood) },
        new PlantRule { kind = IslandPlant.Sarsen, shapes = 3, every = 23f, share = 0.6f, room = 1.1f, size = new Vector2(0.5f, 1.3f), withSlope = 0.7f, fromAWay = 1f, sunk = 0.22f, group = 2, groupReach = 6f, where = at => Mathf.Max(at.living.Of(Grows.Bare), InMeadow(at) * 0.5f * S(0.5f, 0.65f, at.wide)) },
        new PlantRule { kind = IslandPlant.SwordGrass, shapes = 3, every = 1.05f, share = 0.95f, room = 0.2f, size = new Vector2(0.7f, 1.2f), combed = true, inWater = true, lowest = 0.3f, fromAWay = 0.5f, steepest = 0.9f, where = at => at.living.Of(Grows.Reed) * S(0.18f, 0.36f, at.bed) },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 2.7f, share = 0.85f, room = 0.3f, size = new Vector2(0.7f, 1.25f), fromAWay = 0.6f, where = at => at.living.Of(Grows.Wood) * PlantFields.Band(0.12f, 0.3f, 0.6f, 0.9f, at.shade) * S(0.34f, 0.54f, at.bed) },
        new PlantRule { kind = IslandPlant.Foxglove, shapes = 2, every = 4f, share = 0.5f, room = 0.15f, size = new Vector2(0.75f, 1.2f), fromAWay = 0.4f, group = 3, groupReach = 1.4f, where = at => Mathf.Max(PlantFields.Band(0.03f, 0.15f, 0.4f, 0.65f, at.shade), at.living.Of(Grows.Scrub) * 0.5f) * S(0.5f, 0.65f, at.bed) * OnGravel(at) },
        new PlantRule { kind = IslandPlant.Bluebell, shapes = 2, every = 1f, share = 0.95f, size = new Vector2(0.8f, 1.2f), withSlope = 0.8f, fromAWay = 0.2f, where = at => at.living.Of(Grows.Wood) * S(0.2f, 0.5f, at.shade) * S(0.26f, 0.42f, at.bed) * OnGravel(at) },
        new PlantRule { kind = IslandPlant.Poppy, shapes = 2, every = 1.5f, share = 0.8f, size = new Vector2(0.8f, 1.2f), withSlope = 0.6f, fromAWay = 0.15f, where = at => Tall(at) * S(0.6f, 0.7f, at.glade) * S(0.35f, 0.55f, at.bed) * OnGravel(at) },
        new PlantRule { kind = IslandPlant.Daisy, shapes = 2, every = 1.6f, share = 0.75f, size = new Vector2(0.8f, 1.2f), withSlope = 0.6f, fromAWay = 0.1f, where = at => InMeadow(at) * Mathf.Max(0.55f * at.living.grazed, S(0.42f, 0.32f, at.glade)) * S(0.4f, 0.6f, at.bed) * OnGravel(at) },
        new PlantRule { kind = IslandPlant.MeadowGrass, shapes = 3, every = 1.55f, share = 0.85f, size = new Vector2(0.75f, 1.25f), withSlope = 0.6f, fromAWay = 0.25f, where = at => Tall(at) * (0.4f + 0.6f * S(0.4f, 0.55f, at.wide)) * OnGravel(at) },
        new PlantRule { kind = IslandPlant.Anthill, shapes = 2, every = 7f, share = 0.7f, room = 0.35f, size = new Vector2(0.6f, 1.2f), withSlope = 0.4f, group = 5, groupReach = 5f, sunk = 0.04f, where = at => InMeadow(at) * S(0.25f, 0.6f, at.living.grazed) * S(0.5f, 0.4f, at.wide) * OnGravel(at) },
        new PlantRule { kind = IslandPlant.Marram, shapes = 2, every = 2.2f, share = 0.9f, room = 0.2f, size = new Vector2(0.7f, 1.25f), fromAWay = 0.4f, sunk = 0.05f, group = 2, groupReach = 1.1f, where = at => PlantFields.Band(2f, 6f, 16f, 30f, at.ashore) * (at.Beach ? S(0.42f, 0.55f, at.bed) : S(3.4f, 1.8f, at.height)) },
        new PlantRule { kind = IslandPlant.SeaKale, shapes = 2, every = 6f, share = 0.6f, room = 0.35f, size = new Vector2(0.75f, 1.3f), fromAWay = 0.4f, group = 2, groupReach = 1.8f, where = at => at.Beach ? S(1f, 1.5f, at.height) * S(0.5f, 0.6f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Flint, shapes = 2, every = 5f, share = 0.6f, size = new Vector2(0.7f, 1.3f), withSlope = 1f, fromAWay = -0.6f, where = at => at.Beach ? 0.5f : Mathf.Max(at.living.Of(Grows.Bare), 0.2f * S(0.62f, 0.7f, at.bed)) },
    };
}
