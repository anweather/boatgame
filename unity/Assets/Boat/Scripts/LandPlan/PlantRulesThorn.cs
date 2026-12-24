using UnityEngine;

// Thorn scrub (#202): dry gold grass with flat-topped umbrella thorns standing well apart, closer where the ground is hollow; bare cracked red earth and stones on the crowns and the weather side, with candelabra spurge and aloes among the rocks; low mats of stoneflower on the shingle over the beach; tumbleweeds blown up against the lee; and the jar tree, a fat ribbed pot of a tree that holds its water, standing only where water lies near under the ground: walk from jar to jar and you come to the spring.
public static partial class PlantRules
{
    static float Dry(PlantPlace at) => Mathf.Clamp01(S(0.44f, 0.6f, at.wide) + 0.35f * at.exposed - 0.3f * S(0f, 0.4f, at.hollow) - 0.4f * at.wet);

    static float Jars(PlantPlace at) => Mathf.Max(S(0.2f, 0.6f, at.wet), S(0.12f, 0.35f, at.hollow) * S(0.5f, 0.35f, at.wide));

    static PlantRule[] Thorn() => new[]
    {
        new PlantRule { kind = IslandPlant.JarTree, shapes = 2, every = 19f, share = 0.8f, room = 2.6f, crown = 2.6f, stem = 1.1f, size = new Vector2(0.75f, 1.3f), steepest = 0.35f, fromAWay = 2.4f, sunk = 0.12f, group = 2, groupReach = 9f, where = at => at.Green ? Jars(at) * S(10f, 24f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.UmbrellaThorn, shapes = 3, every = 15f, share = 0.75f, room = 2.4f, crown = 4.2f, stem = 0.26f, size = new Vector2(0.7f, 1.3f), steepest = 0.6f, fromAWay = 1.8f, sunk = 0.1f, group = 1, groupReach = 7f, where = at => at.Green ? (1f - 0.8f * Dry(at)) * S(12f, 30f, at.ashore) * (0.25f + 0.75f * S(0.42f, 0.56f, at.glade)) : 0f },
        new PlantRule { kind = IslandPlant.DeadThorn, shapes = 2, every = 34f, share = 0.5f, room = 1.4f, stem = 0.2f, size = new Vector2(0.7f, 1.15f), steepest = 0.7f, fromAWay = 1.6f, sunk = 0.1f, where = at => at.Green ? 0.3f + 0.7f * Dry(at) : 0f },
        new PlantRule { kind = IslandPlant.Candelabra, shapes = 2, every = 13f, share = 0.6f, room = 1f, stem = 0.22f, size = new Vector2(0.65f, 1.25f), steepest = 0.9f, fromAWay = 1.3f, sunk = 0.1f, group = 2, groupReach = 4f, where = at => at.Green ? Dry(at) * S(0.48f, 0.6f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Thornbush, shapes = 2, every = 7.5f, share = 0.75f, room = 0.8f, size = new Vector2(0.65f, 1.25f), steepest = 0.9f, fromAWay = 1f, sunk = 0.06f, group = 3, groupReach = 3.4f, where = at => at.Green ? S(0.52f, 0.63f, at.glade) * (1f - 0.5f * Dry(at)) * S(4f, 14f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Aloe, shapes = 2, every = 5f, share = 0.7f, room = 0.35f, size = new Vector2(0.7f, 1.3f), steepest = 1f, fromAWay = 0.6f, group = 4, groupReach = 2.4f, where = at => at.Green ? Mathf.Max(Dry(at), S(0.35f, 0.7f, at.slope)) * S(0.56f, 0.66f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Tumbleweed, shapes = 2, every = 11f, share = 0.5f, room = 0.4f, size = new Vector2(0.6f, 1.2f), fromAWay = 0.2f, sunk = 0f, group = 2, groupReach = 1.6f, where = at => (at.Beach ? 0.5f : at.sheltered) * S(0.5f, 0.6f, at.bed) },
        new PlantRule { kind = IslandPlant.RedStones, shapes = 3, every = 5f, share = 0.8f, room = 0.3f, size = new Vector2(0.5f, 1.5f), withSlope = 1f, fromAWay = 0.3f, sunk = 0.06f, steepest = 1.1f, where = at => at.Green ? Dry(at) * S(0.42f, 0.6f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Stoneflower, shapes = 3, every = 1.35f, share = 0.85f, size = new Vector2(0.7f, 1.3f), withSlope = 1f, fromAWay = 0.15f, sunk = 0f, where = at => PlantFields.Band(2f, 6f, 40f, 60f, at.ashore) * (at.Beach ? S(0.40f, 0.52f, at.glade) : S(0.52f, 0.62f, at.glade)) * S(0.3f, 0.42f, at.bed) },
        new PlantRule { kind = IslandPlant.DryGrass, shapes = 3, every = 1.45f, share = 0.92f, size = new Vector2(0.7f, 1.3f), withSlope = 0.5f, fromAWay = 0.3f, where = at => at.Green ? (1f - 0.92f * S(0.25f, 0.6f, Dry(at))) * S(0.3f, 0.44f, at.bed) * S(4f, 12f, at.ashore) : 0f },
    };
}
