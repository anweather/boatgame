using UnityEngine;

// What an island's sand is made of, by its own rock (-beach, BeachLook): a cay's, an atoll's and an islet's ground coral, white or, on about one in five, pink with red shell; a high island's gold, paler or deeper by the island; the forest island's black lava; a generated island's its own beach colour drawn toward its cliffs' rock.
public static class BeachSands
{
    public static readonly Color Coral = new(0.835f, 0.785f, 0.695f), Pink = new(0.83f, 0.69f, 0.62f), Gold = new(0.8f, 0.705f, 0.52f), Pale = new(0.815f, 0.745f, 0.59f), Lava = new(0.175f, 0.168f, 0.165f);
    public const float PinkShare = 0.2f, FromTheCliffs = 0.3f;
    const int Salt = 1701;

    public static Color For(IslandPlan plan) => plan.made != null ? OfRock(plan.made.Look(MadeLook.Beach), plan.made.Look(MadeLook.Cliff)) : For(plan.kind, plan.seed);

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
