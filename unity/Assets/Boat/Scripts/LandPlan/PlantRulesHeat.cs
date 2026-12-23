using UnityEngine;

// The islands heat has worked (#202). Glass dunes: the lightning trees stand on the rises and never in a hollow, because that is where lightning comes down; the clear pipes grow in the hollows, where it does not; black glass high up, cactus in the lee. Ash garden: one flower whose colour is the ground's warmth, laid in rings: red hottest, then orange, gold, white, and violet where it is cold enough to sleep; the vents stand in the middle of the red. Lodestone red: the iron beards and the ironwoods all lean toward the stone at the top, and the beards are longer the nearer it is, so it can be found with no compass, which here is no use.
public static partial class PlantRules
{
    public const int HeatSalt = 9;
    public const float HeatWide = 44f;

    static float Rise(PlantPlace at) => S(-0.02f, -0.3f, at.hollow);

    static PlantRule[] GlassDunes() => new[]
    {
        new PlantRule { kind = IslandPlant.LightningTree, shapes = 2, every = 9f, share = 0.85f, room = 1.6f, stem = 0.18f, size = new Vector2(0.55f, 1.5f), steepest = 0.8f, fromAWay = 2.4f, sunk = 0.08f, where = at => at.Green ? Mathf.Max(Rise(at), S(0.35f, 0.7f, at.high)) * S(0.3f, 0.45f, at.glade) * S(8f, 16f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.Obsidian, shapes = 3, every = 6.5f, share = 0.8f, room = 0.8f, size = new Vector2(0.55f, 1.8f), withSlope = 0.7f, steepest = 1f, fromAWay = 1.2f, sunk = 0.06f, where = at => at.High ? S(0.36f, 0.5f, at.bed) : at.Mid ? 0.5f * S(0.46f, 0.58f, at.glade) : at.Beach ? 0.2f * S(0.52f, 0.62f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.NightCactus, shapes = 2, every = 7.5f, share = 0.8f, room = 0.8f, stem = 0.15f, size = new Vector2(0.65f, 1.3f), combed = true, steepest = 0.7f, fromAWay = 1.3f, sunk = 0.04f, group = 3, groupReach = 3.6f, where = at => at.Green ? S(0.42f, 0.56f, at.Drift(11, 38f) + 0.1f * at.sheltered) * (1f - at.exposed) * S(6f, 14f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.FusedSlabs, shapes = 3, every = 4.5f, share = 0.8f, room = 0.8f, size = new Vector2(0.55f, 1.6f), withSlope = 1f, steepest = 1f, fromAWay = 0.8f, sunk = 0.03f, where = at => at.Green ? 0.2f + 0.8f * S(0.48f, 0.6f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.GlassPipes, shapes = 2, every = 2.6f, share = 0.88f, room = 0.4f, size = new Vector2(0.55f, 1.5f), steepest = 0.7f, fromAWay = 0.7f, group = 1, groupReach = 1.4f, where = at => at.Green ? S(-0.05f, 0.12f, at.hollow) * S(0.46f, 0.56f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.DuneGrass, firstShape = 0, every = 2.8f, share = 0.8f, room = 0.45f, size = new Vector2(0.7f, 1.3f), combed = true, withSlope = 1f, fromAWay = 0.6f, sunk = 0f, steepest = 0.6f, where = at => at.Low || at.Mid ? S(0.5f, 0.4f, at.glade) * S(0.4f, 0.52f, at.bed) : 0f },
    };

    static float Warm(PlantPlace at) => at.Drift(HeatSalt, HeatWide);

    static PlantRule Ring(int colour, float from, float to) => new PlantRule
    {
        kind = IslandPlant.RingFlower, firstShape = colour, every = 1.38f, share = 0.95f, size = new Vector2(0.9f, 1.6f), withSlope = 0.7f, fromAWay = 0.15f, where = at => at.Green ? PlantFields.Band(from - 0.012f, from + 0.012f, to - 0.012f, to + 0.012f, Warm(at)) * S(0.3f, 0.4f, at.bed) * S(3f, 8f, at.ashore) : 0f,
    };

    static PlantRule[] AshGarden() => new[]
    {
        new PlantRule { kind = IslandPlant.BrushTree, shapes = 2, every = 11f, share = 0.7f, room = 1.3f, crown = 1.6f, stem = 0.13f, size = new Vector2(0.7f, 1.4f), steepest = 0.8f, fromAWay = 1.7f, sunk = 0.06f, group = 2, groupReach = 5f, where = at => at.Green ? PlantFields.Band(0.2f, 0.3f, 0.44f, 0.5f, Warm(at)) * S(0.4f, 0.54f, at.wide) * S(8f, 18f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.DeadThorn, shapes = 2, every = 19f, share = 0.6f, room = 1.4f, stem = 0.2f, size = new Vector2(0.8f, 1.5f), steepest = 0.7f, fromAWay = 1.8f, sunk = 0.1f, where = at => at.Green ? S(0.5f, 0.6f, Warm(at)) : 0f },
        new PlantRule { kind = IslandPlant.SulphurVent, shapes = 2, every = 5.5f, share = 0.95f, room = 1.4f, size = new Vector2(0.65f, 1.6f), steepest = 0.7f, fromAWay = 2.2f, sunk = 0.03f, where = at => at.Green ? S(0.665f, 0.685f, Warm(at)) : 0f },
        Ring(0, 0.6f, 0.675f), Ring(1, 0.54f, 0.6f), Ring(2, 0.48f, 0.54f), Ring(3, 0.42f, 0.48f), Ring(4, 0f, 0.42f),
        new PlantRule { kind = IslandPlant.BoneCrust, shapes = 2, every = 1.7f, share = 0.85f, size = new Vector2(0.75f, 1.8f), withSlope = 1f, fromAWay = 0.2f, sunk = 0f, where = at => at.Green ? S(0.655f, 0.68f, Warm(at)) * S(0.36f, 0.5f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Fireweed, shapes = 2, every = 2.1f, share = 0.85f, room = 0.25f, size = new Vector2(0.65f, 1.25f), fromAWay = 0.5f, group = 1, groupReach = 1.1f, where = at => at.Green ? PlantFields.Band(0.33f, 0.38f, 0.5f, 0.54f, Warm(at)) * S(0.54f, 0.62f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.CinderStones, shapes = 3, every = 6f, share = 0.6f, room = 0.35f, size = new Vector2(0.5f, 1.3f), withSlope = 1f, fromAWay = 0.4f, sunk = 0.06f, steepest = 1.1f, where = at => at.Green ? 0.25f + S(0.66f, 0.7f, Warm(at)) : 0f },
    };

    static float Pull(PlantPlace at) => S(230f, 20f, at.fromTop);

    static PlantRule[] Lodestone() => new[]
    {
        new PlantRule { kind = IslandPlant.Ironwood, shapes = 3, every = 10f, share = 0.85f, room = 1.9f, crown = 2.4f, stem = 0.32f, size = new Vector2(0.65f, 1.3f), topward = true, steepest = 0.85f, fromAWay = 2.2f, sunk = 0.12f, where = at => at.Green ? S(0.35f, 0.48f, at.wide + 0.12f * at.sheltered) * S(8f, 20f, at.ashore) * (at.High ? 0.4f : 1f) : 0f },
        new PlantRule { kind = IslandPlant.BandedStone, shapes = 2, every = 10f, share = 0.8f, room = 1.2f, stem = 0.5f, size = new Vector2(0.6f, 1.7f), steepest = 0.9f, fromAWay = 1.7f, sunk = 0.08f, group = 1, groupReach = 4f, where = at => at.Green ? S(0.5f, 0.62f, at.glade) : at.Beach ? 0.25f * S(0.5f, 0.6f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.IronBeard, shapes = 2, every = 1.9f, share = 0.9f, room = 0.3f, size = new Vector2(1.05f, 1.9f), topward = true, withSlope = 0.6f, steepest = 1f, fromAWay = 0.4f, sunk = 0.02f, where = at => at.Green ? S(75f, 45f, at.fromTop) * S(0.36f, 0.48f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.IronBeard, shapes = 2, every = 2.2f, share = 0.85f, room = 0.25f, size = new Vector2(0.45f, 1f), topward = true, withSlope = 0.6f, steepest = 1f, fromAWay = 0.35f, sunk = 0.02f, where = at => at.Dry ? (at.Beach ? 0.2f : 0f) + (0.5f + 0.5f * Pull(at)) * S(at.Beach ? 0.38f : 0.45f, at.Beach ? 0.48f : 0.56f, at.glade) * S(0.36f, 0.48f, at.bed) * S(3f, 7f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.RustScrub, shapes = 2, every = 2.6f, share = 0.85f, room = 0.5f, size = new Vector2(0.65f, 1.35f), fromAWay = 0.7f, steepest = 1.1f, where = at => at.Green ? S(0.6f, 0.5f, at.glade) * S(0.36f, 0.48f, at.bed) * S(4f, 10f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.DryGrass, shapes = 2, every = 1.7f, share = 0.8f, size = new Vector2(0.6f, 1.05f), topward = true, withSlope = 0.6f, fromAWay = 0.2f, where = at => at.Low || at.Mid ? S(0.42f, 0.54f, at.wide) * S(0.44f, 0.34f, at.bed) * S(4f, 9f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.BoneCrust, shapes = 2, firstShape = 2, every = 2f, share = 0.8f, size = new Vector2(0.7f, 1.7f), withSlope = 1f, fromAWay = 0.1f, sunk = 0f, steepest = 1.2f, where = at => at.Green ? S(0.42f, 0.54f, at.glade) * S(0.5f, 0.4f, at.bed) * (at.Low ? 0.6f : 1f) : 0f },
    };
}
