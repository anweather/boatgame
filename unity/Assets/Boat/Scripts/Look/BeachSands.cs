using UnityEngine;

// What an island's sand is made of, by its own rock (-beach, BeachLook): a cay's, an atoll's and an islet's ground coral, white or, on about one in five, pink with red shell; a high island's gold, paler or deeper by the island; the forest island's black lava; a generated island's its own beach colour drawn toward its cliffs' rock, with no alpha where that beach is stones and not sand (Biome.stonyBeach), which BeachSand.hlsl draws as shingle.
public static class BeachSands
{
    public static readonly Color Coral = new(0.835f, 0.785f, 0.695f), Pink = new(0.83f, 0.69f, 0.62f), Gold = new(0.8f, 0.705f, 0.52f), Pale = new(0.815f, 0.745f, 0.59f), Lava = new(0.405f, 0.374f, 0.336f);
    public const float PinkShare = 0.2f, FromTheCliffs = 0.3f;
    const int Salt = 1701;

    public static Color For(IslandPlan plan)
    {
        if (plan.made == null) return For(plan.kind, plan.seed);
        var sand = OfRock(plan.made.Look(MadeLook.Beach), plan.made.Look(MadeLook.Cliff));
        return new Color(sand.r, sand.g, sand.b, Stony(plan.made) ? 0f : 1f);
    }

    public static bool Stony(IMadeGround made) => made switch
    {
        BrookGround brook => Stony(brook.before),
        RiverGround river => Stony(river.before),
        LedgesGround ledges => Stony(ledges.before),
        GroundWhenAsked asked => Stony(asked.Ground),
        _ => made is IStonyBeach { StonyBeach: true },
    };

    public static Color For(IslandKind kind, int seed)
    {
        float roll = Seeded.Plan(seed, Salt);
        return kind switch
        {
            IslandKind.Tall => Lava,
            IslandKind.High => Color.Lerp(Gold, Pale, roll),
            _ => roll < PinkShare ? Pink : Coral,
        };
    }

    public static Color OfRock(Color beach, Color cliff) => Color.Lerp(beach, cliff, FromTheCliffs);
}
