using UnityEngine;

// The shaded strange islands (#202). Mushroom wood: caps as tall as trees with glowing moss in the dark under them; two small mushrooms, never in one patch: the brown one is bitten, because snails eat it, and is safe; the bright whole one is not. Lantern moss: the moss glows by the footpath and nowhere else in strength, so a line of light is the way; the lantern trees' lights hang in the wood behind. Singing bamboo: the silver culms with holes stand only on the weather side, where the wind plays them, so walk away from the song to sleep; tea grows in rows that keep one height along a slope. Geode isle: the crystals are pale at the shore and deepen toward the island's heart, and only a grey stone with a violet line in it is split.
public static partial class PlantRules
{
    static float Capwood(PlantPlace at) => S(0.38f, 0.5f, at.wide + 0.12f * at.sheltered + 0.08f * at.hollow - 0.3f * S(0.66f, 0.76f, at.glade)) * S(8f, 20f, at.ashore) * (at.High ? 0.25f : 1f);

    static float Supper(PlantPlace at) => S(0.52f, 0.58f, at.Drift(9, 20f));

    static float Poison(PlantPlace at) => S(0.44f, 0.38f, at.Drift(9, 20f));

    static PlantRule[] MushroomWood() => new[]
    {
        new PlantRule { kind = IslandPlant.GiantCap, shapes = 3, every = 6.6f, share = 0.9f, room = 1.7f, crown = 3f, stem = 0.42f, size = new Vector2(0.5f, 1.45f), steepest = 1f, fromAWay = 2f, sunk = 0.12f, where = at => at.Green ? Capwood(at) : 0f },
        new PlantRule { kind = IslandPlant.Puffball, shapes = 2, every = 6f, share = 0.85f, room = 1.1f, stem = 0.5f, size = new Vector2(0.5f, 2.1f), steepest = 0.9f, fromAWay = 1.5f, sunk = 0.05f, group = 1, groupReach = 3f, where = at => at.High ? S(0.4f, 0.52f, at.glade) : at.Green ? 0.4f * S(0.56f, 0.66f, at.glade) : at.Beach ? 0.08f : 0f },
        new PlantRule { kind = IslandPlant.ShelfStump, shapes = 2, every = 9f, share = 0.65f, room = 0.8f, stem = 0.35f, size = new Vector2(0.65f, 1.4f), steepest = 0.8f, fromAWay = 1.3f, sunk = 0.08f, where = at => S(0.15f, 0.5f, at.shade) },
        new PlantRule { kind = IslandPlant.SmallCaps, shapes = 2, every = 2.2f, share = 0.85f, room = 0.25f, size = new Vector2(0.75f, 1.6f), fromAWay = 0.35f, steepest = 1.1f, where = at => at.Green ? Supper(at) * S(0.4f, 0.52f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.SmallCaps, shapes = 2, firstShape = 2, every = 2.2f, share = 0.85f, room = 0.25f, size = new Vector2(0.75f, 1.6f), fromAWay = 0.35f, steepest = 1.1f, where = at => at.Green ? Poison(at) * S(0.4f, 0.52f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.GlowMoss, shapes = 2, every = 1.6f, share = 0.9f, size = new Vector2(0.75f, 1.6f), withSlope = 1f, fromAWay = 0.2f, sunk = 0f, steepest = 1.28f, where = at => at.Green ? S(0.2f, 0.6f, at.shade) * S(0.36f, 0.5f, at.bed) + 0.25f * S(0.6f, 0.7f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 3.4f, share = 0.6f, room = 0.3f, size = new Vector2(0.55f, 0.95f), fromAWay = 0.6f, steepest = 1.1f, where = at => at.Green ? S(0.42f, 0.34f, at.bed) * S(6f, 14f, at.ashore) : 0f },
    };

    static float Lanternwood(PlantPlace at) => S(0.42f, 0.53f, at.wide + 0.15f * at.hollow + 0.1f * at.sheltered - 0.1f * at.exposed) * S(9f, 22f, at.ashore) * (at.High ? 0.35f : 1f);

    static float LitWay(PlantPlace at) => S(2.6f, 0.9f, at.way);

    static PlantRule[] LanternMoss() => new[]
    {
        new PlantRule { kind = IslandPlant.LanternTree, shapes = 2, every = 7.6f, share = 0.9f, room = 1.8f, crown = 3f, stem = 0.36f, size = new Vector2(0.65f, 1.3f), steepest = 0.95f, fromAWay = 2f, sunk = 0.12f, where = at => at.Green ? Lanternwood(at) : 0f },
        new PlantRule { kind = IslandPlant.MossLog, shapes = 2, every = 9f, share = 0.6f, room = 0.9f, size = new Vector2(0.75f, 1.25f), withSlope = 1f, fromAWay = 1.6f, sunk = 0.08f, steepest = 0.7f, where = at => S(0.2f, 0.6f, at.shade) },
        new PlantRule { kind = IslandPlant.TreeFern, shapes = 2, every = 7f, share = 0.75f, room = 0.9f, crown = 0f, stem = 0.13f, size = new Vector2(0.5f, 0.95f), steepest = 1.1f, fromAWay = 1.4f, sunk = 0.08f, where = at => at.Green ? S(0.05f, 0.4f, at.hollow + 0.6f * at.wet) * S(8f, 16f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.GreyStones, shapes = 3, every = 8f, share = 0.7f, room = 0.8f, size = new Vector2(0.6f, 1.8f), withSlope = 0.9f, fromAWay = 0.9f, sunk = 0.14f, steepest = 1.1f, where = at => at.Green ? S(0.48f, 0.6f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.GlowMoss, shapes = 2, every = 0.95f, share = 0.95f, size = new Vector2(0.75f, 1.5f), withSlope = 1f, fromAWay = 0.05f, sunk = 0f, steepest = 1.28f, where = at => at.Green ? LitWay(at) : 0f },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 2.2f, share = 0.88f, room = 0.28f, size = new Vector2(0.6f, 1.25f), fromAWay = 2.4f, steepest = 1.28f, where = at => at.Green ? S(0.42f, 0.54f, at.glade + 0.15f * at.shade) * S(0.34f, 0.46f, at.bed) * S(5f, 12f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.MossCushion, shapes = 2, every = 1.6f, share = 0.88f, size = new Vector2(0.75f, 1.7f), withSlope = 1f, fromAWay = 1.5f, sunk = 0.02f, steepest = 1.28f, where = at => at.Green ? 0.7f * S(0.46f, 0.36f, at.glade) * S(0.44f, 0.56f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.SpiderLily, shapes = 2, every = 2f, share = 0.8f, size = new Vector2(0.75f, 1.2f), fromAWay = 0.3f, where = at => at.Green ? S(0.05f, 0.3f, at.wet) * S(0.4f, 0.54f, at.bed) + 0.2f * S(0.62f, 0.7f, at.glade) : 0f },
    };

    static float Grovewood(PlantPlace at) => S(0.3f, 0.41f, at.wide + 0.1f * at.hollow + 0.08f * at.sheltered - 0.3f * S(0.64f, 0.74f, at.glade)) * S(8f, 20f, at.ashore) * (at.High ? 0.45f : 1f);

    static float OverTheWay(PlantPlace at) => PlantFields.Band(1.6f, 2f, 4.5f, 7f, at.way) * S(0.4f, 0.5f, at.Drift(9, 34f)) * S(10f, 20f, at.ashore);

    static float TeaRow(PlantPlace at) => S(0.44f, 0.36f, at.wide) * S(0.1f, 0.45f, Mathf.Sin(at.height * 4.2f)) * S(0.03f, 0.08f, at.slope) * S(10f, 20f, at.ashore);

    static float Sung(PlantPlace at) => Mathf.Clamp01(S(0.3f, 0.7f, at.exposed) + S(0.45f, 0.8f, at.weather) * S(60f, 20f, at.ashore));

    static PlantRule[] Bamboo() => new[]
    {
        new PlantRule { kind = IslandPlant.BambooStand, shapes = 2, firstShape = 2, every = 5f, share = 0.85f, room = 1.1f, crown = 0.8f, stem = 0.4f, size = new Vector2(0.7f, 1.3f), combed = true, steepest = 0.9f, fromAWay = 1.6f, sunk = 0.08f, where = at => at.Green ? Sung(at) * S(0.44f, 0.56f, at.glade) * S(6f, 12f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.BambooStand, shapes = 2, every = 4.4f, share = 0.92f, room = 1.15f, crown = 2.3f, stem = 0.45f, size = new Vector2(0.65f, 1.25f), steepest = 1.1f, fromAWay = 1.7f, sunk = 0.1f, where = at => at.Green ? Mathf.Max(Grovewood(at) * (1f - 0.9f * Sung(at)), OverTheWay(at)) : 0f },
        new PlantRule { kind = IslandPlant.Pinnacle, shapes = 2, every = 10f, share = 0.8f, room = 1.2f, stem = 0.6f, size = new Vector2(0.6f, 1.7f), steepest = 1f, fromAWay = 1.8f, sunk = 0.08f, group = 1, groupReach = 4f, where = at => at.High ? S(0.42f, 0.54f, at.glade) : at.Mid ? 0.35f * S(0.52f, 0.62f, at.glade) : 0f },
        new PlantRule { kind = IslandPlant.Banana, shapes = 2, every = 6f, share = 0.8f, room = 1f, stem = 0.14f, size = new Vector2(0.7f, 1.35f), steepest = 0.8f, fromAWay = 1.4f, sunk = 0.05f, group = 2, groupReach = 2.8f, where = at => at.Green ? S(0.52f, 0.62f, at.glade + 0.2f * at.wet + 0.1f * at.hollow) * S(6f, 14f, at.ashore) * (1f - Sung(at)) : 0f },
        new PlantRule { kind = IslandPlant.TeaBush, shapes = 2, every = 1.5f, share = 1f, room = 0.62f, size = new Vector2(0.85f, 1.2f), across = true, fromAWay = 1f, steepest = 0.95f, where = at => at.Green ? TeaRow(at) * (1f - S(0.05f, 0.3f, at.shade)) : 0f },
        new PlantRule { kind = IslandPlant.RedGinger, shapes = 2, every = 2.6f, share = 0.85f, room = 0.35f, size = new Vector2(0.65f, 1.3f), fromAWay = 0.6f, steepest = 1.28f, where = at => at.Green ? Mathf.Max(PlantFields.Band(0.03f, 0.2f, 0.7f, 0.95f, at.shade), S(0.52f, 0.62f, at.glade)) * S(0.44f, 0.56f, at.bed) : 0f },
        new PlantRule { kind = IslandPlant.BambooLitter, shapes = 2, every = 1.9f, share = 0.88f, size = new Vector2(0.8f, 1.3f), withSlope = 1f, fromAWay = 0.1f, sunk = 0f, steepest = 1f, where = at => at.Green ? Mathf.Max(S(0.25f, 0.6f, at.shade), 0.3f * S(0.44f, 0.56f, at.bed)) : 0f },
        new PlantRule { kind = IslandPlant.SpiderLily, shapes = 2, every = 1.8f, share = 0.85f, size = new Vector2(0.7f, 1.2f), fromAWay = 0.2f, where = at => at.Green ? S(0.46f, 0.36f, at.glade) * S(0.36f, 0.5f, at.bed) * (1f - S(0.2f, 0.6f, at.shade)) : 0f },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 2.6f, share = 0.8f, room = 0.28f, size = new Vector2(0.5f, 1f), fromAWay = 0.5f, steepest = 1.28f, where = at => at.Green ? S(0.46f, 0.36f, at.bed) * S(5f, 12f, at.ashore) * (0.6f + 0.4f * S(0.5f, 0.4f, at.glade)) : 0f },
    };

    static float Deep(PlantPlace at) => at.heart + 0.25f * (at.glade - 0.5f);

    static PlantRule Gems(int depth, float from, float to) => new PlantRule
    {
        kind = IslandPlant.Amethyst, shapes = 2, firstShape = depth * 2, every = 6.2f, share = 0.88f, room = 0.75f, stem = 0.3f, size = new Vector2(0.45f, 1.5f + 0.5f * depth), withSlope = 0.7f, steepest = 1.2f, fromAWay = 1.2f, sunk = 0.04f, group = 2, groupReach = 2.6f, where = at => at.Green ? PlantFields.Band(from - 0.03f, from + 0.03f, to - 0.03f, to + 0.03f, Deep(at)) * S(0.44f, 0.56f, at.bed + 0.12f * depth) : 0f,
    };

    static PlantRule[] GeodeIsle() => new[]
    {
        Gems(2, 0.6f, 2f), Gems(1, 0.42f, 0.6f), Gems(0, -1f, 0.42f),
        new PlantRule { kind = IslandPlant.GeodeEgg, shapes = 3, every = 6.5f, share = 0.8f, room = 1f, stem = 0.4f, size = new Vector2(0.55f, 1.6f), steepest = 0.8f, fromAWay = 1.4f, sunk = 0.04f, group = 1, groupReach = 3f, where = at => at.Green ? S(0.42f, 0.56f, at.glade) : at.Beach ? 0.25f * S(8f, 16f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.LilacGrass, shapes = 2, every = 1.35f, share = 0.92f, size = new Vector2(0.75f, 1.45f), withSlope = 0.6f, fromAWay = 0.2f, steepest = 1.2f, where = at => at.Green ? S(0.42f, 0.54f, at.wide) * S(0.34f, 0.46f, at.bed) * S(4f, 9f, at.ashore) : 0f },
        new PlantRule { kind = IslandPlant.CrystalCrust, shapes = 1, every = 1.7f, share = 0.88f, size = new Vector2(0.75f, 1.6f), withSlope = 1f, fromAWay = 0.25f, sunk = 0f, steepest = 1.28f, where = at => at.Green ? S(0.52f, 0.42f, at.wide) * S(0.44f, 0.56f, at.bed) * S(0.25f, 0.4f, Deep(at)) : 0f },
        new PlantRule { kind = IslandPlant.CrystalCrust, shapes = 1, firstShape = 1, every = 1.9f, share = 0.85f, size = new Vector2(0.75f, 1.5f), withSlope = 1f, fromAWay = 0.25f, sunk = 0f, steepest = 1.28f, where = at => at.Green ? S(0.52f, 0.42f, at.wide) * S(0.46f, 0.58f, at.bed) * S(0.4f, 0.25f, Deep(at)) : 0f },
        new PlantRule { kind = IslandPlant.Bracken, shapes = 2, every = 3f, share = 0.7f, room = 0.28f, size = new Vector2(0.5f, 0.9f), fromAWay = 0.5f, steepest = 1.28f, where = at => at.Green ? S(0.55f, 0.85f, at.slope) * S(0.44f, 0.54f, at.bed) + 0.5f * S(0.1f, 0.4f, at.hollow) * S(0.52f, 0.62f, at.bed) : 0f },
    };
}
