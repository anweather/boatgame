using UnityEngine;

// The warm wet islands (#202). Palm isle: fan trees like open hands among the palms, hibiscus, broad taro in the hollows, white spider lilies in drifts along the grove's edge, old coconuts where they fell; and the raincup, tall stalks each holding one wide leaf like a dish with the last rain still in it: sweet water, if you can tip it. Cloud jungle: great buttressed trees hung with creepers, tree ferns and taro under them, mossed logs, orchids; and the cloud harp, a bent bow strung with pale threads that comb water out of the cloud, only on the side the weather comes from. Mangrove maze: trees standing on their own arched roots in the shallows, breathing roots like a bed of nails round them, nipa fronds straight out of the mud; and the tide lily, whose cups, however deep each one's foot, all open at one height, just over the highest water: moor below them and you will wake afloat.
public static partial class PlantRules
{
    public const float TideLilyTop = 1.45f;

    static float Grove(PlantPlace at) => S(0.42f, 0.56f, at.wide + 0.15f * at.hollow + 0.1f * at.sheltered) * S(8f, 22f, at.ashore);

    static PlantRule[] PalmIsle() => new[]
    {
        new PlantRule { kind = IslandPlant.FanTree, shapes = 2, every = 13f, share = 0.7f, room = 1.5f, crown = 3f, stem = 0.24f, size = new Vector2(0.7f, 1.25f), steepest = 0.6f, fromAWay = 2f, sunk = 0.1f, group = 1, groupReach = 5f, where = at => at.Green ? Grove(at) * S(0.4f, 0.55f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Hibiscus, shapes = 2, every = 6f, share = 0.8f, room = 0.85f, crown = 1.2f, size = new Vector2(0.7f, 1.3f), steepest = 0.8f, fromAWay = 1f, sunk = 0.06f, group = 2, groupReach = 3f, where = at => at.Green ? S(0.54f, 0.64f, at.glade) * S(6f, 14f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Raincup, shapes = 2, every = 7f, share = 0.85f, room = 0.55f, size = new Vector2(0.75f, 1.35f), fromAWay = 0.7f, steepest = 0.5f, group = 3, groupReach = 2.6f, where = at => at.Green ? S(0.54f, 0.64f, at.Drift(9, 32f)) * S(8f, 18f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Taro, shapes = 2, every = 2.3f, share = 0.88f, room = 0.35f, size = new Vector2(0.65f, 1.3f), fromAWay = 0.6f, where = at => at.Green ? Mathf.Clamp01(S(0.1f, 0.45f, at.hollow) + at.wet + 0.8f * PlantFields.Band(0.1f, 0.3f, 0.9f, 1.2f, at.shade)) * S(0.34f, 0.48f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.SpiderLily, shapes = 2, every = 1.7f, share = 0.88f, size = new Vector2(0.75f, 1.25f), fromAWay = 0.2f, where = at => at.Green ? PlantFields.Band(5f, 9f, 40f, 70f, at.ashore) * S(0.46f, 0.36f, at.glade) * S(0.36f, 0.5f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Husks, shapes = 2, every = 3.6f, share = 0.5f, size = new Vector2(0.8f, 1.2f), withSlope = 1f, fromAWay = -0.5f, sunk = 0.02f, where = at => PlantFields.Band(3f, 6f, 30f, 45f, at.ashore) * S(0.45f, 0.6f, at.bed) },
    };

    static float Rainforest(PlantPlace at) => S(0.3f, 0.42f, at.wide + 0.12f * at.hollow + 0.1f * at.sheltered - 0.35f * S(0.68f, 0.78f, at.glade)) * S(10f, 26f, at.ashore) * (1f - 0.7f * S(0.8f, 0.97f, at.high));

    static PlantRule[] Jungle() => new[]
    {
        new PlantRule { kind = IslandPlant.ButtressTree, shapes = 3, every = 8f, share = 0.95f, room = 2.4f, crown = 6f, stem = 0.75f, size = new Vector2(0.65f, 1.2f), steepest = 1.05f, fromAWay = 2.6f, sunk = 0.25f, where = at => at.Green ? Rainforest(at) : 0f },
        new PlantRule { kind = IslandPlant.TreeFern, shapes = 3, every = 4.4f, share = 0.9f, room = 0.9f, crown = 2f, stem = 0.13f, size = new Vector2(0.6f, 1.3f), steepest = 1.28f, fromAWay = 1.3f, sunk = 0.08f, group = 1, groupReach = 2.6f, where = at => at.Green ? (0.35f + 0.65f * S(0f, 0.4f, at.hollow + at.wet)) * S(0.3f, 0.44f, at.glade) * S(8f, 18f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.CloudHarp, shapes = 2, every = 10f, share = 0.85f, room = 0.9f, size = new Vector2(0.75f, 1.25f), combed = true, fromAWay = 0.9f, steepest = 0.8f, group = 2, groupReach = 3.4f, where = at => at.Green ? S(0.25f, 0.6f, at.exposed) * S(0.42f, 0.56f, at.Drift(9, 36f)) : 0f },
        new PlantRule { kind = IslandPlant.MossLog, shapes = 2, every = 10f, share = 0.55f, room = 0.9f, size = new Vector2(0.8f, 1.4f), withSlope = 1f, fromAWay = 1.6f, sunk = 0.08f, steepest = 0.7f, where = at => S(0.35f, 0.7f, at.shade) },
        new PlantRule { kind = IslandPlant.Taro, shapes = 2, every = 1.8f, share = 0.92f, room = 0.32f, size = new Vector2(0.7f, 1.6f), fromAWay = 0.6f, steepest = 1.28f, where = at => at.Green ? S(0f, 0.3f, at.shade + 0.6f * at.wet + 0.3f * at.hollow) * S(0.34f, 0.48f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Orchid, shapes = 2, every = 2.4f, share = 0.6f, size = new Vector2(0.75f, 1.25f), fromAWay = 0.2f, steepest = 1.28f, where = at => S(0.15f, 0.5f, at.shade) * S(0.44f, 0.34f, at.bed) },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 1, every = 1.7f, share = 0.92f, room = 0.25f, size = new Vector2(0.55f, 1.2f), fromAWay = 0.45f, steepest = 1.28f, where = at => at.Green ? (0.55f + 0.45f * S(0f, 0.3f, at.shade)) * S(0.54f, 0.44f, at.bed) * S(5f, 12f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.MossCushion, shapes = 2, every = 2.2f, share = 0.8f, size = new Vector2(0.7f, 1.5f), withSlope = 1f, fromAWay = 0.2f, sunk = 0.02f, steepest = 1f, where = at => S(0.4f, 0.8f, at.shade) * S(0.6f, 0.7f, at.bed) },
    };

    static float Mud(PlantPlace at) => PlantFields.Band(-1.1f, -0.5f, 1.4f, 2.4f, at.height);

    static PlantRule[] Mangrove() => new[]
    {
        new PlantRule { kind = IslandPlant.StiltTree, shapes = 3, every = 6f, share = 0.85f, room = 1.7f, crown = 3f, stem = 0.16f, size = new Vector2(0.7f, 1.25f), steepest = 0.6f, fromAWay = 2f, sunk = 0.1f, lowest = -0.9f, inWater = true, where = at => Mud(at) * S(0.38f, 0.5f, at.wide * 0.6f + at.glade * 0.4f) },
        new PlantRule { kind = IslandPlant.Nipa, shapes = 2, every = 5f, share = 0.8f, room = 0.9f, crown = 1.4f, size = new Vector2(0.7f, 1.25f), steepest = 0.6f, fromAWay = 1.2f, sunk = 0.1f, lowest = -0.3f, inWater = true, where = at => PlantFields.Band(-0.3f, 0.2f, 2f, 3.4f, at.height) * S(0.52f, 0.62f, at.glade) },
        new PlantRule { kind = IslandPlant.TideLily, shapes = 2, every = 4.2f, share = 0.85f, room = 0.35f, size = new Vector2(0.8f, 1.2f), topAt = TideLilyTop, fromAWay = 0.5f, sunk = 0f, lowest = -1f, inWater = true, group = 3, groupReach = 2.4f, where = at => PlantFields.Band(-1f, -0.6f, 0.2f, 0.6f, at.height) * S(0.48f, 0.58f, at.Drift(9, 28f)) },
        new PlantRule { kind = IslandPlant.BreathingRoots, shapes = 2, every = 1.8f, share = 0.85f, size = new Vector2(0.75f, 1.3f), fromAWay = 0.4f, sunk = 0.02f, lowest = -0.35f, inWater = true, where = at => PlantFields.Band(-0.35f, -0.1f, 0.7f, 1.2f, at.height) * S(0.1f, 0.4f, at.shade + at.bed - 0.35f) },
        new PlantRule { kind = IslandPlant.Taro, shapes = 2, every = 2.4f, share = 0.8f, room = 0.35f, size = new Vector2(0.6f, 1.1f), fromAWay = 0.5f, where = at => at.Green ? S(1.2f, 1.8f, at.height) * S(0.42f, 0.56f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Tussock, shapes = 2, firstShape = 1, every = 2.4f, share = 0.8f, room = 0.35f, size = new Vector2(0.6f, 1f), fromAWay = 0.4f, where = at => at.Green ? S(1.2f, 2f, at.height) * S(0.46f, 0.34f, at.bed) : 0f },
    };
}
