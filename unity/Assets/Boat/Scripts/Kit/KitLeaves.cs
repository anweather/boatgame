using System.Collections.Generic;

// The building kit's looks that are living leaves and petals and how much light each lets through (#1122, LeafLight): the flame tree's scarlet flowers and its leaves, and its crown as it is painted from farther off; all else of the kit none.
public static class KitLeaves
{
    static readonly Dictionary<string, float> lets = new()
    {
        { CityLooks.Flame, 0.55f }, { CityLooks.FlameDeep, 0.6f }, { CityLooks.FlameGold, 0.5f }, { CityLooks.LeafLight, 0.9f }, { CityLooks.Leaf, 0.8f }, { CityLooks.LeafDeep, 0.6f },
        { CityLooks.CrownTop, 0.55f }, { CityLooks.CrownUnder, 0.7f },
    };

    public const float Unset = 0.006f;

    public static float Lets(string look) => lets.TryGetValue(look, out float through) ? through : 0f;
}
