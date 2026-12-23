using UnityEngine;

// The white islands (#202). Salt pans: the crust's raised plates tile the hard ground and stop short of the brine, so a ridge underfoot means a crust that bears; red glasswort marks the soft flats and the brine's edge; date palms and grey bushes stand together in groves; pillars on the open flats, clear gypsum on the high ground; and the crusted thorn's white flags point to where the weather comes from. Ice-bound skerry: snow lies in a tail behind each stone, away from the wind; willow and lichen where it has blown bare; blue blocks on the heights; and frost ferns, which grow only round a hole the ground breathes from: go round them.
public static partial class PlantRules
{
    static float ByTheBrine(PlantPlace at) => S(0.02f, 0.3f, at.wet);

    static float Plates(PlantPlace at) => S(0.36f, 0.48f, at.wide) * (1f - S(0f, 0.15f, at.wet));

    static float Spring(PlantPlace at) => S(0.6f, 0.68f, at.Drift(11, 40f)) * S(16f, 30f, at.ashore);

    static PlantRule[] SaltPans() => new[]
    {
        new PlantRule { kind = IslandPlant.DatePalm, shapes = 2, every = 7f, share = 0.8f, room = 1.3f, crown = 2.4f, stem = 0.24f, size = new Vector2(0.75f, 1.25f), steepest = 0.5f, fromAWay = 1.8f, sunk = 0.1f, where = at => at.Green ? Mathf.Max(0.55f * ByTheBrine(at), Spring(at)) : 0f },
        new PlantRule { kind = IslandPlant.CrustedThorn, shapes = 2, every = 15f, share = 0.75f, room = 1.3f, stem = 0.16f, size = new Vector2(0.75f, 1.4f), combed = true, steepest = 0.5f, fromAWay = 1.8f, sunk = 0.06f, group = 2, groupReach = 6f, where = at => at.Green ? S(0.36f, 0.5f, at.glade) * S(8f, 18f, at.ashore) * (1f - Spring(at)) : 0f },
        new PlantRule { kind = IslandPlant.SaltPillar, shapes = 3, every = 9f, share = 0.8f, room = 1f, stem = 0.4f, size = new Vector2(0.55f, 1.7f), combed = true, steepest = 0.5f, fromAWay = 1.4f, sunk = 0.05f, group = 2, groupReach = 4f, where = at => at.Green ? S(0.55f, 0.64f, at.wide) * S(0.42f, 0.55f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Gypsum, shapes = 2, every = 5.5f, share = 0.8f, room = 0.6f, size = new Vector2(0.5f, 1.5f), withSlope = 0.6f, steepest = 0.8f, fromAWay = 0.9f, where = at => at.Mid || at.High ? S(0.48f, 0.6f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Saltbush, shapes = 2, every = 4f, share = 0.8f, room = 0.6f, size = new Vector2(0.6f, 1.35f), steepest = 0.6f, fromAWay = 0.8f, group = 2, groupReach = 2.2f, where = at => at.Green ? Mathf.Max(PlantFields.Band(0f, 0.12f, 0.5f, 0.8f, at.wet), Mathf.Max(0.8f * Spring(at), PlantFields.Band(6f, 10f, 18f, 26f, at.ashore) * S(0.48f, 0.6f, at.bed))) : 0f },
        new PlantRule { kind = IslandPlant.SaltRidges, shapes = 2, every = 1.9f, share = 1f, room = 0.86f, size = new Vector2(0.86f, 1.12f), withSlope = 1f, steepest = 0.35f, fromAWay = 0.7f, sunk = 0.02f, where = at => at.Green ? Plates(at) * S(0.3f, 0.36f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Glasswort, shapes = 2, every = 1.15f, share = 0.92f, size = new Vector2(0.75f, 1.5f), withSlope = 0.8f, fromAWay = 0.2f, where = at => at.Green ? Mathf.Max(ByTheBrine(at) * S(0.3f, 0.42f, at.bed), S(0.38f, 0.28f, at.wide) * S(0.42f, 0.54f, at.bed)) : 0f },
    };

    static float Breath(PlantPlace at) => S(0.66f, 0.72f, at.Drift(PlantFields.BreathSalt, 24f)) * S(12f, 24f, at.ashore);

    static float BlownBare(PlantPlace at) => S(0.52f, 0.62f, at.glade + 0.1f * at.exposed);

    static PlantRule[] Skerry() => new[]
    {
        new PlantRule { kind = IslandPlant.IceBlock, shapes = 2, every = 12f, share = 0.8f, room = 1.3f, stem = 0.6f, size = new Vector2(0.6f, 2.1f), steepest = 0.8f, fromAWay = 2f, sunk = 0.1f, group = 3, groupReach = 6f, where = at => at.Green ? S(0.54f, 0.64f, at.wide + 0.12f * at.high) : 0f },
        new PlantRule { kind = IslandPlant.SnowTail, shapes = 2, every = 5.5f, share = 0.8f, room = 0.9f, size = new Vector2(0.55f, 1.7f), combed = true, withSlope = 1f, steepest = 0.8f, fromAWay = 1.1f, sunk = 0.04f, where = at => at.Green ? 0.2f + 0.8f * S(0.42f, 0.56f, at.glade) : 0.25f },
        new PlantRule { kind = IslandPlant.FrostFern, shapes = 2, every = 2.2f, share = 0.85f, room = 0.5f, size = new Vector2(0.6f, 1.4f), steepest = 0.6f, fromAWay = 1.2f, where = at => at.Green ? Breath(at) : 0f },
        new PlantRule { kind = IslandPlant.DwarfWillow, shapes = 2, every = 2f, share = 0.9f, size = new Vector2(0.95f, 1.8f), withSlope = 1f, fromAWay = 0.2f, sunk = 0f, where = at => at.Green ? BlownBare(at) * S(0.4f, 0.52f, at.bed) * (1f - Breath(at)) : 0f },
        new PlantRule { kind = IslandPlant.FoamLichen, shapes = 2, every = 2.1f, share = 0.88f, size = new Vector2(0.8f, 1.8f), withSlope = 1f, fromAWay = 0.2f, sunk = 0f, where = at => at.Green ? S(0.44f, 0.54f, at.glade + 0.1f * at.exposed) * S(0.54f, 0.42f, at.bed) * (1f - Breath(at)) : 0f },
        new PlantRule { kind = IslandPlant.Thrift, shapes = 2, every = 2.6f, share = 0.6f, size = new Vector2(0.6f, 1.1f), withSlope = 1f, fromAWay = 0.2f, sunk = 0f, where = at => at.Green ? BlownBare(at) * S(0.5f, 0.4f, at.bed) : 0f },
    };
}
