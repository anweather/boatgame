using UnityEngine;

// How a city levels its ground where there is only mud and tide (#1794): with boards on posts. The planner is given the land as it is stood on: over every flat one level, Level metres high in its own sums, falling away where the ships' water begins; the dry land keeps its own height. What is laid afterwards is brought back down to the boards as they are drawn (Down), and the mud under them is never moved.
public static class BoardedGround
{
    public const float Level = 2.2f, DeepFrom = 1.1f, DeepTo = 3.4f, OverMud = 0.2f, Backs = 2.5f, CreekOver = 1.6f;

    public static LandField Over(LandField mud, LandRecipe asked) => LandField.Of(mud.wide, mud.cell, mud.from, p => Over(mud[p], asked));

    public static float Over(float mud, LandRecipe asked) => Mathf.Max(mud, Mathf.Lerp(Level, mud, Mathf.Clamp01((-mud - asked.flats - TideFlats.CreekDeep - DeepFrom) / (DeepTo - DeepFrom))));

    public static float Down(LandField mud, Vector2 p, float high) => Mathf.Max(mud[p] + OverMud, high);
}
