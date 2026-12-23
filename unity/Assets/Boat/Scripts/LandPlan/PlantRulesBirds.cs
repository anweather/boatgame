using UnityEngine;

// Bird mountain (#202): ground fed by a million birds. Tussocks taller than a child's waist stand on their own old roots with lanes trodden between them, thickest on the wet lee; tree mallows in pink flower crowd the sheltered hollows; burrows open dark under the turf on the slopes, an apron of earth before each; cushions of thrift and white scurvy grass over the shore; tussocks and stones spilt out over the white sand; bare white-splashed stones on the crowns; and the cradle, a plant of stiff ribs that grow up and in to a bowl, with somebody's eggs in most of them: do not reach in without looking.
public static partial class PlantRules
{
    static float Tussocks(PlantPlace at) => S(0.36f, 0.5f, at.wide + 0.2f * at.sheltered + 0.1f * at.hollow - 0.12f * at.exposed) * (1f - 0.7f * S(0.75f, 0.95f, at.high));

    static float Burrows(PlantPlace at) => PlantFields.Band(0.1f, 0.2f, 0.5f, 0.8f, at.slope) * S(0.5f, 0.6f, at.glade);

    static float Spilt(PlantPlace at) => at.Beach ? 0.75f * S(0.54f, 0.64f, at.Drift(11, 16f)) * S(9f, 20f, at.ashore) * S(0.3f, 0.5f, at.bed) : 0f;

    static PlantRule[] BirdMountain() => new[]
    {
        new PlantRule { kind = IslandPlant.TreeMallow, shapes = 3, every = 6f, share = 0.85f, room = 0.9f, crown = 1.6f, stem = 0.09f, size = new Vector2(0.7f, 1.35f), steepest = 0.7f, fromAWay = 1.2f, sunk = 0.06f, group = 3, groupReach = 3f, where = at => at.Green ? S(0.56f, 0.66f, at.glade + 0.12f * at.sheltered + 0.1f * at.hollow) * S(8f, 20f, at.ashore) * (1f - 0.7f * at.exposed) : 0f },
        new PlantRule { kind = IslandPlant.DeadThorn, shapes = 2, every = 46f, share = 0.45f, room = 1.4f, stem = 0.2f, size = new Vector2(0.9f, 1.4f), steepest = 0.6f, fromAWay = 2f, sunk = 0.1f, where = at => at.Green ? 1f : 0f },
        new PlantRule { kind = IslandPlant.Cradle, shapes = 2, every = 9f, share = 0.8f, room = 0.8f, size = new Vector2(0.75f, 1.3f), withSlope = 0.3f, steepest = 0.5f, fromAWay = 0.9f, group = 3, groupReach = 4f, where = at => at.Green ? S(0.5f, 0.6f, at.Drift(9, 30f)) * S(10f, 24f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.WhiteStones, shapes = 3, every = 6f, share = 0.8f, room = 0.6f, size = new Vector2(0.5f, 1.6f), withSlope = 0.9f, fromAWay = 0.6f, sunk = 0.08f, steepest = 1.1f, where = at => at.Green ? (0.15f + S(0.4f, 0.8f, at.high) + 0.5f * at.exposed) * S(0.45f, 0.6f, at.bed) : at.Beach ? 0.4f * S(0.52f, 0.62f, at.glade) * S(4f, 10f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Burrow, shapes = 2, every = 3.4f, share = 0.8f, room = 0.45f, size = new Vector2(0.7f, 1.2f), withSlope = 1f, fromAWay = 0.5f, steepest = 1f, downhill = true, where = at => at.Green ? Burrows(at) : 0f },
        new PlantRule { kind = IslandPlant.Tussock, shapes = 3, every = 1.5f, share = 0.95f, room = 0.36f, size = new Vector2(0.65f, 1.25f), fromAWay = 0.45f, sunk = 0.04f, steepest = 1.28f, where = at => at.Green ? Tussocks(at) * (1f - 0.8f * Burrows(at)) * S(0.26f, 0.4f, at.bed) * S(4f, 12f, at.ashore) : Spilt(at) },
        new PlantRule { kind = IslandPlant.Thrift, shapes = 2, every = 1.7f, share = 0.85f, size = new Vector2(0.7f, 1.3f), withSlope = 1f, fromAWay = 0.15f, sunk = 0f, steepest = 1.28f, where = at => at.Green ? (1f - S(0.1f, 0.5f, Tussocks(at))) * S(0.42f, 0.56f, at.glade) * S(0.35f, 0.5f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.ScurvyGrass, shapes = 2, every = 1.8f, share = 0.8f, size = new Vector2(0.7f, 1.3f), withSlope = 1f, fromAWay = 0.1f, sunk = 0f, where = at => PlantFields.Band(3f, 7f, 30f, 50f, at.ashore) * S(0.46f, 0.36f, at.glade) * S(0.4f, 0.55f, at.bed) },
    };
}
