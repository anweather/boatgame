using System.Collections.Generic;
using UnityEngine;

// The colours the kit's stuffs have in the city above the clouds, where the kit's own are the home village's: boards bleached to silver, pale warm stone, bamboo and undyed cloth. They are the walking page's numbers (tools/walk-page/places.json, "looks" of peak-hanging, light as the sums have it), so the game and the page are of one stuff; a test holds the two together. Whoever lays the town hands them to its shapes (TownLaid.colours); a look without a colour here keeps the kit's.
public static class PeakColours
{
    public static readonly IReadOnlyDictionary<string, Color> All = new Dictionary<string, Color>
    {
        [CityLooks.OldPlank] = Light(0.285f, 0.25f, 0.2f),
        [CityLooks.WornPlank] = Light(0.325f, 0.3f, 0.26f),
        [CityLooks.ShelfBoards] = Light(0.225f, 0.17f, 0.12f),
        [CityLooks.GreyLog] = Light(0.235f, 0.21f, 0.175f),
        [CityLooks.StiltPost] = Light(0.35f, 0.29f, 0.185f),
        [CityLooks.StiltLeaf] = Light(0.16f, 0.22f, 0.07f),
        [CityLooks.DryStone] = Light(0.275f, 0.245f, 0.195f),
        [CityLooks.Rubble] = Light(0.315f, 0.28f, 0.22f),
        [CityLooks.CliffBare] = Light(0.36f, 0.32f, 0.25f),
        [CityLooks.CliffDeep] = Light(0.235f, 0.21f, 0.165f),
        [CityLooks.Slate] = Light(0.155f, 0.155f, 0.152f),
        [CityLooks.SlateRoof] = Light(0.178f, 0.176f, 0.17f),
        [CityLooks.Linen] = Light(0.62f, 0.57f, 0.47f),
        [CityLooks.Cloth] = Light(0.45f, 0.41f, 0.34f),
        [CityLooks.Indigo] = Light(0.03f, 0.075f, 0.27f),
        [CityLooks.Rope] = Light(0.38f, 0.29f, 0.17f),
        [CityLooks.Plait] = Light(0.45f, 0.34f, 0.17f),
        [CityLooks.OldPlait] = Light(0.3f, 0.25f, 0.165f),
    };

    static Color Light(float r, float g, float b) => new Color(r, g, b).gamma;
}
