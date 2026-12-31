using UnityEngine;

// What the steps in a path are made of on this island, as colours (704): its own stone, darkened as stone is that feet and rain keep, the wood that grows there gone grey and dark, or bleached where the sea brought it, and the leaves that fall there; and how much wood the island has at all. In linear light, for the steps' own shader.
public readonly struct StepsPaint
{
    public readonly Color stone, wood, drift, peg, leaf;

    StepsPaint(Color stone, Color wood, Color leaf)
    {
        this.stone = stone;
        this.wood = wood;
        this.leaf = leaf;
        drift = new Color(0.27f, 0.245f, 0.205f);
        peg = wood * 1.25f;
    }

    public static string BiomeOf(IslandPlan plan) => plan.planted is { home: null } planted ? planted.biome : plan.made == null ? "home" : "";

    public static float WoodOn(IslandPlan plan) => BiomeOf(plan) switch
    {
        "home" or "palms" => 0.55f,
        "pines" or "jungle" or "bamboo" => 0.85f,
        "thorn" => 0.3f,
        "moor" or "downs" => 0.12f,
        _ => 0.35f,
    };

    public static StepsPaint Of(IslandPlan plan)
    {
        string biome = BiomeOf(plan);
        var rock = plan.made != null ? plan.made.Stone(IslandRocks.Kind.Boulder) : GroundPalette.For(plan.kind).rock;
        var stone = rock.linear * 0.8f;
        float light = GroundPalette.Brightness(stone);
        stone *= Mathf.Min(1f, 0.2f / Mathf.Max(light, 0.01f));
        var wood = biome switch
        {
            "pines" => new Color(0.105f, 0.078f, 0.056f),
            "jungle" => new Color(0.085f, 0.064f, 0.044f),
            "bamboo" => new Color(0.13f, 0.11f, 0.06f),
            _ => new Color(0.115f, 0.09f, 0.066f),
        };
        var leaf = biome switch
        {
            "pines" => new Color(0.19f, 0.085f, 0.03f),
            "bamboo" => new Color(0.36f, 0.27f, 0.11f),
            _ => new Color(0.25f, 0.13f, 0.045f),
        };
        return new StepsPaint(stone, wood, leaf);
    }

    public Color Under(float told, StepStuff stuff) => told > 0.9f ? leaf : told > 0.6f ? peg : told > 0.4f ? stone : stuff == StepStuff.Drift ? drift : wood;
}
