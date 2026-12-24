using UnityEngine;

// The islands that were alive (#202). Whalefall: the whales all lie with their heads to the weather, and air kelp stands up only where one lies, so tall kelp over a hill means bones. Sleeping giant: hair, weed and scales all lie one way, from its head to its tail; round a breathing hole nothing grows, so bare skin in a ring is no place to sleep. Risen reef: the sea fans stand flat to the weather, so there is always shelter behind one; the corals stand as they grew, tables in the low ground, staghorn above, brains between.
public static partial class PlantRules
{
    static float Bones(PlantPlace at) => S(0.5f, 0.58f, at.Drift(9, 52f)) * S(8f, 18f, at.ashore);

    static PlantRule[] Whalefall() => new[]
    {
        new PlantRule { kind = IslandPlant.WhaleRibs, shapes = 3, every = 21f, share = 0.95f, room = 4.4f, size = new Vector2(0.95f, 1.75f), combed = true, withSlope = 0.85f, steepest = 0.45f, fromAWay = 4f, sunk = 0.12f, where = at => at.Green ? Bones(at) : at.Beach ? 0.45f * S(7f, 14f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.AirKelp, shapes = 2, every = 4.2f, share = 0.88f, room = 0.8f, size = new Vector2(0.65f, 1.3f), combed = true, steepest = 0.7f, fromAWay = 1.3f, group = 2, groupReach = 2.8f, where = at => at.Green ? Bones(at) * S(0.5f, 0.6f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Backbone, shapes = 2, every = 7f, share = 0.7f, room = 0.8f, size = new Vector2(0.7f, 1.6f), withSlope = 0.8f, steepest = 0.8f, fromAWay = 1f, sunk = 0.05f, where = at => at.Green ? 0.25f + 0.75f * S(0.46f, 0.6f, at.glade) : at.Beach ? 0.3f : 0f },
        new PlantRule { kind = IslandPlant.KelpHeap, shapes = 2, every = 3f, share = 0.85f, room = 0.5f, size = new Vector2(0.6f, 1.5f), withSlope = 1f, fromAWay = 0.7f, sunk = 0.02f, where = at => at.Low ? S(0.52f, 0.42f, at.glade) * S(0.4f, 0.52f, at.bed) : at.Beach ? 0.6f * at.weather * S(0.48f, 0.58f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Marram, shapes = 2, every = 1.8f, share = 0.9f, room = 0.2f, size = new Vector2(0.65f, 1.2f), fromAWay = 0.4f, sunk = 0.04f, group = 1, groupReach = 1f, where = at => at.Green ? S(0.36f, 0.48f, at.wide) * S(0.36f, 0.48f, at.bed) * (1f - 0.5f * at.high) : 0f },
        new PlantRule { kind = IslandPlant.BoneCrust, shapes = 2, every = 1.7f, share = 0.85f, size = new Vector2(0.75f, 1.9f), withSlope = 1f, fromAWay = 0.1f, sunk = 0f, steepest = 1.25f, where = at => at.Mid || at.High ? S(0.4f, 0.52f, at.glade) * S(0.42f, 0.54f, at.bed) : at.Low ? 0.6f * S(0.5f, 0.38f, at.wide) * S(0.48f, 0.6f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.SeaKale, shapes = 2, every = 5f, share = 0.6f, room = 0.35f, size = new Vector2(0.75f, 1.3f), fromAWay = 0.4f, group = 2, groupReach = 1.8f, where = at => at.Beach ? S(1f, 1.5f, at.height) * S(0.5f, 0.6f, at.glade) : at.High ? 0.3f : 0f },
    };

    static float Breathed(PlantPlace at) => S(0.64f, 0.7f, at.Drift(PlantFields.BreathSalt, PlantFields.BreathWide));

    static float Skin(PlantPlace at) => at.Green ? 1f - S(0.57f, 0.62f, at.Drift(PlantFields.BreathSalt, PlantFields.BreathWide)) : 0f;

    static PlantRule[] SleepingGiant() => new[]
    {
        new PlantRule { kind = IslandPlant.BackThicket, shapes = 2, every = 5f, share = 0.88f, room = 1f, crown = 1.3f, size = new Vector2(0.7f, 1.5f), grained = true, steepest = 0.8f, fromAWay = 1.2f, sunk = 0.05f, group = 2, groupReach = 2.6f, where = at => Skin(at) * S(0.54f, 0.64f, at.wide) * S(10f, 20f, at.ashore) },
        new PlantRule { kind = IslandPlant.BreathingHole, shapes = 2, every = 9f, share = 0.95f, room = 3.4f, size = new Vector2(0.75f, 1.5f), withSlope = 0.9f, steepest = 0.5f, fromAWay = 2.5f, sunk = 0f, where = at => at.Green ? Breathed(at) : 0f },
        new PlantRule { kind = IslandPlant.HideScale, shapes = 3, every = 5f, share = 0.8f, room = 1.1f, size = new Vector2(0.6f, 1.5f), grained = true, withSlope = 1f, steepest = 0.9f, fromAWay = 1.4f, sunk = 0.04f, where = at => at.Green ? 0.22f + 0.78f * S(0.46f, 0.56f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Barnacle, shapes = 3, every = 2.9f, share = 0.88f, room = 0.6f, size = new Vector2(0.55f, 1.7f), withSlope = 1f, steepest = 1f, fromAWay = 0.8f, sunk = 0.03f, lowest = 0.5f, group = 2, groupReach = 1.8f, where = at => at.Beach ? 0.15f + 0.75f * S(0.44f, 0.56f, at.bed) : at.Low ? S(38f, 12f, at.ashore) * S(0.44f, 0.56f, at.bed) + 0.04f : 0f },
        new PlantRule { kind = IslandPlant.GiantHair, shapes = 2, every = 1.9f, share = 0.92f, room = 0.35f, size = new Vector2(0.65f, 1.35f), grained = true, withSlope = 0.6f, steepest = 1.1f, fromAWay = 0.7f, where = at => Skin(at) * S(0.44f, 0.54f, at.wide + 0.25f * (at.glade - 0.5f)) * S(0.3f, 0.42f, at.bed) * S(7f, 15f, at.ashore) },
        new PlantRule { kind = IslandPlant.HideWeed, shapes = 2, every = 1.35f, share = 0.9f, size = new Vector2(0.75f, 1.5f), grained = true, withSlope = 1f, fromAWay = 0.2f, where = at => Skin(at) * S(0.36f, 0.48f, at.glade) * S(4f, 9f, at.ashore) },
        new PlantRule { kind = IslandPlant.Daisy, shapes = 2, every = 2f, share = 0.7f, size = new Vector2(0.7f, 1.1f), withSlope = 0.6f, fromAWay = 0.1f, where = at => Skin(at) * S(0.44f, 0.34f, at.glade) * S(0.5f, 0.62f, at.bed) },
    };

    static PlantRule[] RisenReef() => new[]
    {
        new PlantRule { kind = IslandPlant.TableCoral, shapes = 2, every = 11f, share = 0.85f, room = 1.9f, crown = 2f, stem = 0.28f, size = new Vector2(0.65f, 1.5f), steepest = 0.6f, fromAWay = 2.5f, sunk = 0.06f, group = 1, groupReach = 5f, where = at => at.Green ? S(0.5f, 0.6f, at.wide) * S(8f, 16f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.FanTree, shapes = 2, every = 24f, share = 0.5f, room = 1.5f, crown = 2.6f, stem = 0.22f, size = new Vector2(0.6f, 0.95f), steepest = 0.6f, fromAWay = 2f, sunk = 0.1f, where = at => at.Low ? S(0.5f, 0.62f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.BrainCoral, shapes = 2, every = 6.5f, share = 0.82f, room = 1.1f, stem = 0.6f, size = new Vector2(0.5f, 1.7f), steepest = 0.9f, fromAWay = 1.6f, sunk = 0.06f, where = at => at.Green ? 0.15f + 0.85f * S(0.46f, 0.58f, at.glade) : at.Beach ? 0.2f : 0f },
        new PlantRule { kind = IslandPlant.SeaFan, shapes = 3, every = 3.3f, share = 0.85f, room = 0.6f, size = new Vector2(0.55f, 1.45f), combed = true, steepest = 0.9f, fromAWay = 0.9f, sunk = 0.02f, group = 1, groupReach = 1.8f, where = at => at.Green ? S(0.46f, 0.56f, at.Drift(9, 34f)) * S(7f, 14f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Staghorn, shapes = 2, every = 3f, share = 0.85f, room = 0.7f, size = new Vector2(0.55f, 1.5f), steepest = 1.05f, fromAWay = 1f, sunk = 0.03f, where = at => at.Green ? S(0.52f, 0.42f, at.Drift(9, 34f)) * S(0.44f, 0.56f, at.bed) * (at.Low ? 0.6f : 1f) : 0f },
        new PlantRule { kind = IslandPlant.RainClam, shapes = 1, every = 26f, share = 0.7f, room = 1.4f, size = new Vector2(0.3f, 0.55f), steepest = 0.4f, fromAWay = 1.6f, where = at => at.Green ? S(0f, 0.25f, at.hollow) : 0f },
        new PlantRule { kind = IslandPlant.Stoneflower, shapes = 2, every = 1.7f, share = 0.88f, size = new Vector2(0.75f, 1.4f), withSlope = 1f, fromAWay = 0.15f, sunk = 0f, steepest = 1.2f, where = at => at.Green ? S(0.52f, 0.42f, at.wide) * S(0.4f, 0.52f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Saltbush, shapes = 2, every = 4f, share = 0.75f, room = 0.6f, size = new Vector2(0.55f, 1.1f), fromAWay = 0.8f, where = at => at.Green ? S(0.5f, 0.6f, at.bed) * S(0.5f, 0.42f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.DryGrass, shapes = 3, every = 2.6f, share = 0.55f, size = new Vector2(0.4f, 0.75f), withSlope = 0.4f, fromAWay = 0.4f, sunk = 0.02f, where = at => at.Green ? S(0.47f, 0.58f, at.Drift(11, 13f)) * S(5f, 11f, at.ashore) : 0f },
    };
}
