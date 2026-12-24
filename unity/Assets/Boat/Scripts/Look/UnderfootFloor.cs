using UnityEngine;

// What lies on an island's ground by its kind (#1709, -ground-underfoot), as the few numbers Look/Shaders/Underfoot.hlsl is told: how much of the floor under a crown needles or broad leaves cover, how much moss stands on what is raised and how thick the roots run there; how stony the open ground is, how much of the shore is mud, how much of it is broken shell and coral, how dusty bare earth is; and the colours of the litter, old and new, of the moss and of the earth under it all. Nothing here is kept per place: the shader asks the slope, the height, the crowns, the ways and the shore.
public sealed class UnderfootFloor
{
    public float needles, leaves, moss, roots, stones, mud, shells, dust;
    public Color litter = new(0.36f, 0.26f, 0.15f), pale = new(0.58f, 0.46f, 0.28f), green = new(0.24f, 0.34f, 0.1f), earth = new(0.29f, 0.22f, 0.15f);

    public Vector4 Strewn => new(needles, leaves, moss, roots);

    public Vector4 Open => new(stones, mud, shells, dust);

    public static readonly UnderfootFloor Home = new() { leaves = 0.7f, moss = 0.3f, roots = 0.6f, stones = 0.25f, dust = 0.2f };

    public static readonly UnderfootFloor Cay = new() { leaves = 0.25f, stones = 0.1f, shells = 0.5f, dust = 0.4f, earth = new(0.5f, 0.43f, 0.31f) };

    public static readonly UnderfootFloor Forest = new() { leaves = 0.8f, moss = 0.8f, roots = 0.9f, stones = 0.35f, litter = new(0.3f, 0.22f, 0.14f), earth = new(0.15f, 0.11f, 0.08f) };

    static readonly UnderfootFloor
        pines = new() { needles = 1f, moss = 0.75f, roots = 0.7f, stones = 0.4f, dust = 0.15f, litter = new(0.35f, 0.245f, 0.165f), pale = new(0.56f, 0.42f, 0.28f), green = new(0.27f, 0.36f, 0.1f), earth = new(0.21f, 0.15f, 0.1f) },
        jungle = new() { leaves = 1f, moss = 0.6f, roots = 1f, stones = 0.15f, litter = new(0.32f, 0.2f, 0.11f), pale = new(0.6f, 0.44f, 0.2f), green = new(0.2f, 0.33f, 0.09f), earth = new(0.2f, 0.13f, 0.085f) },
        mangrove = new() { leaves = 0.6f, moss = 0.2f, roots = 0.8f, mud = 1f, litter = new(0.33f, 0.24f, 0.12f), pale = new(0.62f, 0.5f, 0.2f), earth = new(0.25f, 0.22f, 0.17f) },
        downs = new() { leaves = 0.55f, moss = 0.35f, roots = 0.6f, stones = 0.3f, dust = 0.2f, earth = new(0.42f, 0.36f, 0.27f) },
        moor = new() { leaves = 0.2f, moss = 0.8f, roots = 0.2f, stones = 0.5f, green = new(0.33f, 0.37f, 0.14f), earth = new(0.15f, 0.12f, 0.095f), pale = new(0.62f, 0.56f, 0.4f) },
        birds = new() { leaves = 0.15f, moss = 0.5f, stones = 0.6f, shells = 0.2f, earth = new(0.3f, 0.26f, 0.2f) },
        warm = new() { leaves = 0.75f, moss = 0.25f, roots = 0.6f, stones = 0.25f, dust = 0.2f },
        dry = new() { leaves = 0.35f, stones = 0.8f, dust = 1f, roots = 0.3f, litter = new(0.5f, 0.4f, 0.24f), pale = new(0.74f, 0.64f, 0.42f), green = new(0.45f, 0.42f, 0.2f), earth = new(0.52f, 0.35f, 0.22f) },
        reef = new() { leaves = 0.1f, stones = 0.9f, shells = 1f, dust = 0.6f, moss = 0.35f, green = new(0.42f, 0.5f, 0.24f), pale = new(0.9f, 0.84f, 0.74f), litter = new(0.7f, 0.56f, 0.44f), earth = new(0.66f, 0.6f, 0.5f) },
        ash = new() { leaves = 0.2f, stones = 0.7f, dust = 0.8f, moss = 0.4f, litter = new(0.34f, 0.26f, 0.2f), pale = new(0.56f, 0.45f, 0.34f), earth = new(0.24f, 0.2f, 0.185f) },
        stone = new() { stones = 0.8f, dust = 0.6f, moss = 0.2f, earth = new(0.36f, 0.33f, 0.3f) };

    public static UnderfootFloor Of(string biome) => biome switch
    {
        "home" => Home,
        "pines" => pines,
        "jungle" or "fungus" or "glowmoss" => jungle,
        "mangrove" => mangrove,
        "downs" => downs,
        "moor" => moor,
        "birdmount" => birds,
        "palms" or "bamboo" or PlantFields.ConeBiome => warm,
        "thorn" or "rust" => dry,
        "dryreef" or "whalefall" or PlantFields.SaltBiome => reef,
        "ashgarden" or "organ" => ash,
        "glass" or "ice" or "geode" or PlantFields.GiantBiome => stone,
        _ => Home,
    };

    public static UnderfootFloor Of(IslandPlan plan) => plan.cay != null ? Cay : plan.planted != null && plan.planted.biome.Length > 0 ? Of(plan.planted.biome) : plan.kind == IslandKind.Tall ? Forest : Home;
}
