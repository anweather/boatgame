using UnityEngine;

// Green downs (#202): oak hangers in the lee hollows with bluebells under them and bracken and foxgloves along their edges, hawthorns combed by the wind on the open slopes, gorse on the weather side, a tall meadow with drifts of poppies and daisies low down and close sheep's turf with old anthills and grey sarsens lying in it high up; and the vane, a plant with one tall leaf that stands edge to the weather, so a field of them all points the way the wind goes.
public static partial class PlantRules
{
    static float Hanger(PlantPlace at) => S(0.5f, 0.62f, at.wide + 0.22f * at.sheltered + 0.12f * at.hollow - 0.2f * at.exposed) * S(10f, 30f, at.ashore) * (1f - S(0.7f, 0.9f, at.high));

    static float Meadow(PlantPlace at) => (at.Low ? 1f : at.Mid ? 0.35f : 0f) * (1f - S(0.15f, 0.5f, at.shade));

    static PlantRule[] Downs() => new[]
    {
        new PlantRule { kind = IslandPlant.Oak, shapes = 3, every = 9f, share = 0.9f, room = 2.6f, crown = 6.2f, stem = 0.45f, size = new Vector2(0.75f, 1.2f), steepest = 0.6f, fromAWay = 2.5f, sunk = 0.15f, where = at => at.Green ? Hanger(at) : 0f },
        new PlantRule { kind = IslandPlant.Oak, shapes = 3, every = 58f, share = 0.4f, room = 5f, crown = 7f, stem = 0.5f, size = new Vector2(1.1f, 1.45f), steepest = 0.4f, fromAWay = 4f, sunk = 0.15f, where = at => at.Low || at.Mid ? 1f - S(0.2f, 0.6f, at.exposed) : 0f },
        new PlantRule { kind = IslandPlant.Hawthorn, shapes = 2, every = 14f, share = 0.55f, room = 1.4f, crown = 2f, stem = 0.16f, size = new Vector2(0.7f, 1.25f), combed = true, steepest = 0.7f, fromAWay = 1.6f, sunk = 0.08f, group = 2, groupReach = 5f, where = at => at.Green ? S(0.35f, 0.6f, at.glade) * (0.15f + 0.6f * at.exposed) * S(8f, 24f, at.ashore) * (1f - Hanger(at)) : 0f },
        new PlantRule { kind = IslandPlant.Gorse, shapes = 2, every = 9f, share = 0.8f, room = 0.7f, size = new Vector2(0.7f, 1.3f), steepest = 0.95f, fromAWay = 0.9f, sunk = 0.08f, group = 4, groupReach = 3.2f, where = at => at.Green ? S(0.52f, 0.62f, at.glade) * S(0.1f, 0.6f, at.exposed + at.slope) * (1f - at.shade) : 0f },
        new PlantRule { kind = IslandPlant.Bough, shapes = 2, every = 13f, share = 0.4f, room = 1.2f, size = new Vector2(0.8f, 1.2f), withSlope = 1f, fromAWay = 1.4f, sunk = 0.1f, steepest = 0.6f, where = at => S(0.4f, 0.9f, at.shade) },
        new PlantRule { kind = IslandPlant.Sarsen, shapes = 3, every = 21f, share = 0.6f, room = 1.1f, size = new Vector2(0.5f, 1.35f), withSlope = 0.7f, fromAWay = 1f, sunk = 0.22f, group = 3, groupReach = 7f, where = at => (at.High ? 1f : at.Mid ? 0.6f : 0.1f) * S(0.45f, 0.6f, at.wide) * (1f - at.shade) },
        new PlantRule { kind = IslandPlant.Vane, shapes = 2, every = 4.6f, share = 0.85f, room = 0.35f, size = new Vector2(0.75f, 1.25f), combed = true, fromAWay = 0.5f, group = 2, groupReach = 2f, where = at => at.Green ? S(0.56f, 0.64f, at.Drift(9, 34f)) * (1f - S(0.1f, 0.4f, at.shade)) * S(6f, 16f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 2.7f, share = 0.85f, room = 0.3f, size = new Vector2(0.7f, 1.25f), fromAWay = 0.6f, where = at => at.Green ? Mathf.Max(PlantFields.Band(0.02f, 0.2f, 0.55f, 0.85f, at.shade), S(0.62f, 0.7f, at.glade) * S(0f, 0.3f, at.hollow)) * S(0.3f, 0.5f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Foxglove, shapes = 2, every = 4f, share = 0.5f, room = 0.15f, size = new Vector2(0.75f, 1.2f), fromAWay = 0.4f, group = 3, groupReach = 1.4f, where = at => PlantFields.Band(0.03f, 0.15f, 0.4f, 0.65f, at.shade) * S(0.5f, 0.65f, at.bed) },
        new PlantRule { kind = IslandPlant.Bluebell, shapes = 2, every = 1.0f, share = 0.95f, size = new Vector2(0.8f, 1.2f), withSlope = 0.8f, fromAWay = 0.2f, where = at => S(0.2f, 0.5f, at.shade) * S(0.26f, 0.42f, at.bed) },
        new PlantRule { kind = IslandPlant.Poppy, shapes = 2, every = 1.5f, share = 0.8f, size = new Vector2(0.8f, 1.2f), withSlope = 0.6f, fromAWay = 0.15f, where = at => Meadow(at) * S(0.6f, 0.7f, at.glade) * S(0.35f, 0.55f, at.bed) },
        new PlantRule { kind = IslandPlant.Daisy, shapes = 2, every = 1.6f, share = 0.75f, size = new Vector2(0.8f, 1.2f), withSlope = 0.6f, fromAWay = 0.1f, where = at => Mathf.Max(Meadow(at), at.High ? 0.5f : 0f) * S(0.42f, 0.32f, at.glade) * S(0.4f, 0.6f, at.bed) },
        new PlantRule { kind = IslandPlant.MeadowGrass, shapes = 3, every = 1.55f, share = 0.85f, size = new Vector2(0.75f, 1.25f), withSlope = 0.6f, fromAWay = 0.25f, where = at => Meadow(at) * (0.35f + 0.65f * S(0.4f, 0.55f, at.wide)) * S(3f, 9f, at.ashore) },
        new PlantRule { kind = IslandPlant.Anthill, shapes = 2, every = 7f, share = 0.7f, room = 0.35f, size = new Vector2(0.6f, 1.2f), withSlope = 0.4f, group = 5, groupReach = 5f, sunk = 0.04f, where = at => (at.High ? 1f : at.Mid ? 0.7f : 0f) * S(0.5f, 0.4f, at.wide) * (1f - at.shade) },
        new PlantRule { kind = IslandPlant.Marram, shapes = 2, every = 2.2f, share = 0.9f, room = 0.2f, size = new Vector2(0.7f, 1.25f), fromAWay = 0.4f, sunk = 0.05f, group = 2, groupReach = 1.1f, where = at => PlantFields.Band(2f, 6f, 16f, 30f, at.ashore) * (at.Beach ? S(0.42f, 0.55f, at.bed) : S(3.4f, 1.8f, at.height)) },
        new PlantRule { kind = IslandPlant.SeaKale, shapes = 2, every = 6f, share = 0.6f, room = 0.35f, size = new Vector2(0.75f, 1.3f), fromAWay = 0.4f, group = 2, groupReach = 1.8f, where = at => at.Beach ? S(1f, 1.5f, at.height) * S(0.5f, 0.6f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Flint, shapes = 2, every = 5f, share = 0.5f, size = new Vector2(0.7f, 1.3f), withSlope = 1f, fromAWay = -0.6f, where = at => at.Beach ? 0.5f : (at.High ? 0.7f : 0.25f) * S(0.62f, 0.7f, at.bed) },
    };
}
