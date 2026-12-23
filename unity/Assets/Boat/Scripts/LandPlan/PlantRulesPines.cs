using UnityEngine;

// Pine fells (#202): tall red-barked pines standing close with little under them but needles, deep moss and logs; birches, white in the light, round every edge and glade; bilberry and purple heather opening into the clearings, cotton grass where it is wet, bracken by the ways; and the lampbell, a waist-high arch hung with one row of pale bells that stand only in the wood's deepest shade, so a line of small lights leads the eye between the trunks.
public static partial class PlantRules
{
    static float Pinewood(PlantPlace at) => S(0.4f, 0.5f, at.wide + 0.12f * at.sheltered + 0.1f * at.hollow - 0.1f * at.exposed - 0.5f * S(0.62f, 0.72f, at.glade)) * S(9f, 26f, at.ashore) * (1f - 0.85f * S(0.72f, 0.9f, at.high));

    static PlantRule[] Pines() => new[]
    {
        new PlantRule { kind = IslandPlant.RedPine, shapes = 3, every = 5.8f, share = 0.92f, room = 1.55f, crown = 3.4f, stem = 0.3f, size = new Vector2(0.7f, 1.2f), steepest = 0.95f, fromAWay = 1.8f, sunk = 0.15f, where = at => at.Green ? Pinewood(at) : 0f },
        new PlantRule { kind = IslandPlant.Birch, shapes = 3, every = 7f, share = 0.8f, room = 1.1f, crown = 2f, stem = 0.13f, size = new Vector2(0.7f, 1.2f), steepest = 0.8f, fromAWay = 1.4f, sunk = 0.1f, group = 2, groupReach = 2.8f, where = at => at.Green ? PlantFields.Band(0.05f, 0.25f, 0.6f, 0.9f, Pinewood(at)) * S(8f, 20f, at.ashore) + 0.1f * S(8f, 20f, at.ashore) * (1f - at.exposed) : 0f },
        new PlantRule { kind = IslandPlant.MossLog, shapes = 2, every = 9f, share = 0.55f, room = 0.9f, size = new Vector2(0.75f, 1.25f), withSlope = 1f, fromAWay = 1.6f, sunk = 0.08f, steepest = 0.7f, where = at => S(0.3f, 0.7f, at.shade) },
        new PlantRule { kind = IslandPlant.GreyStones, shapes = 3, every = 7f, share = 0.7f, room = 0.7f, size = new Vector2(0.6f, 1.7f), withSlope = 0.9f, fromAWay = 0.8f, sunk = 0.14f, steepest = 1.1f, where = at => at.Green ? (0.25f + 0.7f * S(0.5f, 0.9f, at.high) + 0.3f * at.shade) * S(0.5f, 0.62f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Lampbell, shapes = 2, every = 4.4f, share = 0.8f, room = 0.35f, size = new Vector2(0.75f, 1.25f), fromAWay = 0.5f, group = 3, groupReach = 2.6f, where = at => S(0.5f, 0.85f, at.shade) * S(0.5f, 0.6f, at.Drift(9, 26f)) },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 3f, share = 0.8f, room = 0.3f, size = new Vector2(0.65f, 1.15f), fromAWay = 0.5f, where = at => at.Green ? PlantFields.Band(0.05f, 0.25f, 0.7f, 0.95f, at.shade) * S(0.52f, 0.64f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.CottonGrass, shapes = 2, every = 1.8f, share = 0.85f, size = new Vector2(0.75f, 1.25f), fromAWay = 0.2f, where = at => at.Green ? S(0.25f, 0.5f, at.hollow + at.wet) * S(0.4f, 0.55f, at.bed) * (1f - S(0.3f, 0.7f, at.shade)) : 0f },
        new PlantRule { kind = IslandPlant.MossCushion, shapes = 2, every = 1.8f, share = 0.85f, size = new Vector2(0.7f, 1.5f), withSlope = 1f, fromAWay = 0.2f, sunk = 0.02f, steepest = 0.9f, where = at => S(0.3f, 0.7f, at.shade) * S(0.4f, 0.52f, at.bed) },
        new PlantRule { kind = IslandPlant.Heather, shapes = 2, every = 1.7f, share = 0.88f, size = new Vector2(0.75f, 1.3f), withSlope = 0.9f, fromAWay = 0.3f, sunk = 0.02f, steepest = 1.28f, where = at => at.Green ? (1f - S(0.15f, 0.45f, at.shade)) * S(0.4f, 0.52f, at.glade) * S(6f, 16f, at.ashore) * S(0.25f, 0.4f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Bilberry, shapes = 2, every = 2f, share = 0.85f, size = new Vector2(0.7f, 1.25f), withSlope = 0.7f, fromAWay = 0.3f, sunk = 0.02f, steepest = 1.28f, where = at => at.Green ? PlantFields.Band(0f, 0.2f, 0.6f, 0.85f, at.shade) * S(0.5f, 0.38f, at.glade) * S(0.3f, 0.45f, at.bed) : 0f },
    };
}
