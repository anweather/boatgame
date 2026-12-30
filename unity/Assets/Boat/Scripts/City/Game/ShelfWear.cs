using UnityEngine;

// How the ground before the crew's wall is trodden bare (-our-shelf, ShelfAtHome): nothing on the first day, more with every day people stop there (Share), most before the middle where most of them stand, along the front as far as the posts, and a narrow line over to the way they came by. Plain sums of the wall's place and the days, for the home island's ground (WornMore), the new home's (NewHomeLaid.AlsoWorn) and the bench.
public static class ShelfWear
{
    public const float Days = 6f, Most = 0.94f, Along = 1.75f, Deep = 0.85f, Middle = 1.3f, Reach = 5f, LineHalf = 0.32f, LineShare = 0.75f, Fades = 0.55f;
    const int Salt = 6041;

    public static float Share(float days) => days <= 0f ? 0f : Most * (1f - Mathf.Exp(-days / Days));

    static float Rough(Vector2 p) => 0.24f * KitNoise.Noise(p.x * 1.7f, p.y * 1.7f, Salt) + 0.12f * KitNoise.Noise(p.x * 4.1f, p.y * 4.1f, Salt + 1);

    public static float At(ShelfAtHome.Place wall, Vector2 world, float days)
    {
        float share = Share(days);
        if (share <= 0f || (new Vector2(wall.foot.x, wall.foot.z) - world).sqrMagnitude > Reach * Reach) return 0f;
        var p = wall.Own(new Vector3(world.x, wall.foot.y, world.y));
        float out_ = new Vector2(p.x / Along, (p.z - Middle) / Deep).magnitude + Rough(world), ground = Mathf.Clamp01((1.15f - out_) / Fades);
        float line = p.z < Middle ? 0f : LineShare * Mathf.Clamp01((LineHalf * 2f - Mathf.Abs(p.x + 0.5f * Rough(world))) / LineHalf) * Mathf.Clamp01((Reach - p.z) / 1.5f);
        return share * Mathf.Max(ground, line);
    }
}
