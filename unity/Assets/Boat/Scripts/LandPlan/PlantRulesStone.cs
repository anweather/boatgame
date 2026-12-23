using UnityEngine;

// The islands of stone (#202). Organ pipes: broken stumps of six-sided columns standing about like seats, thrift and scurvy grass in every crack, tussocks where soil has gathered. Smoking cone: black cinders with fire lilies burning in them, tree ferns in every hollow that holds water, dead trees standing from the last ash fall. Wind moor: heather to the sky, cotton grass over the wet, grey stones, hawthorns bent flat; no tree straight. Each also a plant from the kinds before it, where it would truly grow, and none of its own yet.
public static partial class PlantRules
{
    static PlantRule[] Organ() => new[]
    {
        new PlantRule { kind = IslandPlant.ColumnStumps, shapes = 3, every = 6f, share = 0.8f, room = 1f, size = new Vector2(0.65f, 1.4f), fromAWay = 0.9f, sunk = 0.12f, steepest = 0.8f, where = at => at.Dry ? (0.2f + 0.8f * S(0.4f, 0.8f, at.high + 0.4f * at.exposed)) * S(0.44f, 0.58f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Hawthorn, shapes = 1, firstShape = 1, every = 22f, share = 0.5f, room = 1.4f, crown = 1.8f, stem = 0.16f, size = new Vector2(0.6f, 0.9f), combed = true, steepest = 0.7f, fromAWay = 1.6f, sunk = 0.08f, where = at => at.Green ? S(0f, 0.4f, at.hollow + at.sheltered) * S(10f, 24f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Tussock, shapes = 3, every = 1.8f, share = 0.88f, room = 0.36f, size = new Vector2(0.55f, 1.05f), fromAWay = 0.45f, sunk = 0.04f, steepest = 0.9f, where = at => at.Green ? S(0.44f, 0.56f, at.wide + 0.15f * at.hollow) * S(0.32f, 0.46f, at.bed) * S(4f, 10f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Thrift, shapes = 2, every = 1.45f, share = 0.9f, size = new Vector2(0.7f, 1.4f), withSlope = 1f, fromAWay = 0.15f, sunk = 0f, steepest = 1.28f, where = at => at.Green ? S(0.5f, 0.38f, at.wide) * S(0.3f, 0.44f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.ScurvyGrass, shapes = 2, every = 1.8f, share = 0.8f, size = new Vector2(0.7f, 1.3f), withSlope = 1f, fromAWay = 0.1f, sunk = 0f, where = at => PlantFields.Band(2f, 6f, 30f, 60f, at.ashore) * S(0.48f, 0.6f, at.bed) },
    };

    static PlantRule[] Cone() => new[]
    {
        new PlantRule { kind = IslandPlant.TreeFern, shapes = 3, every = 5.6f, share = 0.88f, room = 1f, crown = 2f, stem = 0.13f, size = new Vector2(0.6f, 1.25f), steepest = 0.95f, fromAWay = 1.3f, sunk = 0.08f, group = 2, groupReach = 3f, where = at => at.Low || at.Mid ? S(0.42f, 0.56f, at.wide + 0.25f * at.hollow + 0.3f * at.wet + 0.1f * at.sheltered) * S(8f, 18f, at.ashore) * (at.Low ? 1f : 0.35f) : 0f },
        new PlantRule { kind = IslandPlant.DeadThorn, shapes = 2, every = 13f, share = 0.6f, room = 1.4f, stem = 0.2f, size = new Vector2(0.9f, 1.7f), steepest = 0.8f, fromAWay = 1.6f, sunk = 0.1f, where = at => at.Mid ? S(0.4f, 0.55f, at.glade) : 0.12f },
        new PlantRule { kind = IslandPlant.CinderStones, shapes = 3, every = 4.6f, share = 0.85f, room = 0.35f, size = new Vector2(0.5f, 1.6f), withSlope = 1f, fromAWay = 0.3f, sunk = 0.06f, steepest = 1.1f, where = at => at.Mid || at.High ? S(0.36f, 0.52f, at.bed) : 0.12f },
        new PlantRule { kind = IslandPlant.FireLily, shapes = 2, every = 1.9f, share = 0.88f, size = new Vector2(0.75f, 1.3f), fromAWay = 0.25f, steepest = 1f, where = at => at.Green ? (at.Mid ? 1f : at.High ? 0.45f : 0.35f) * S(0.5f, 0.6f, at.glade) * S(0.3f, 0.44f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 2.2f, share = 0.88f, room = 0.28f, size = new Vector2(0.6f, 1.2f), fromAWay = 0.5f, steepest = 1f, where = at => at.Low ? S(0.36f, 0.5f, at.bed) * S(5f, 12f, at.ashore) : 0f },
    };

    static PlantRule[] Moor() => new[]
    {
        new PlantRule { kind = IslandPlant.Hawthorn, shapes = 1, firstShape = 1, every = 30f, share = 0.5f, room = 1.4f, crown = 1.8f, stem = 0.16f, size = new Vector2(0.6f, 1f), combed = true, steepest = 0.7f, fromAWay = 1.6f, sunk = 0.08f, where = at => at.Green ? S(12f, 30f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.GreyStones, shapes = 3, every = 9f, share = 0.8f, room = 0.8f, size = new Vector2(0.6f, 2.1f), withSlope = 0.9f, fromAWay = 0.8f, sunk = 0.14f, steepest = 1.1f, where = at => at.Green ? S(0.44f, 0.58f, at.glade) * (0.4f + 0.6f * at.high) : 0f },
        new PlantRule { kind = IslandPlant.Tussock, shapes = 2, firstShape = 1, every = 2.6f, share = 0.8f, room = 0.36f, size = new Vector2(0.55f, 0.95f), fromAWay = 0.45f, sunk = 0.04f, where = at => at.Green ? S(0.46f, 0.36f, at.wide) * S(0.4f, 0.55f, at.bed) * S(4f, 10f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.CottonGrass, shapes = 2, every = 1.45f, share = 0.9f, size = new Vector2(0.75f, 1.25f), fromAWay = 0.2f, where = at => at.Green ? Mathf.Max(S(0.15f, 0.4f, at.hollow + at.wet), S(0.42f, 0.32f, at.glade)) * S(0.34f, 0.48f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Heather, shapes = 2, every = 1.45f, share = 0.92f, size = new Vector2(0.75f, 1.4f), withSlope = 0.9f, fromAWay = 0.3f, sunk = 0.02f, steepest = 1.28f, where = at => at.Green ? S(0.3f, 0.42f, at.glade) * S(5f, 12f, at.ashore) * S(0.18f, 0.32f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Bilberry, shapes = 2, every = 2.6f, share = 0.8f, size = new Vector2(0.7f, 1.2f), withSlope = 0.7f, fromAWay = 0.3f, sunk = 0.02f, steepest = 1.28f, where = at => at.Green ? S(0.3f, 0.2f, at.bed) : 0f },
    };
}
