using System;
using UnityEngine;

// The lid on the fair clouds round a mountain that stands above them: a trade wind's warm dry layer lies on them there, so a heap grows as it does anywhere until it nears the lid and then spreads under it (Held: never over High of the clouds' layer, 450 m over their floor in the game's sky).
// Whole within Whole metres of the mountain and gone at Gone, so the great towers still stand all round, far off; a storm is no fair cloud and goes through it. Shaders/MountainCloud.hlsl (LidShare, Lidded) holds the same sums, and the ceilings the march stops under come down with it (Ceilings).
public static class CloudLid
{
    public const float High = 0.056f, Whole = 22000f, Gone = 55000f;

    public static float Share(float away)
    {
        float t = Mathf.Clamp01((away - Whole) / (Gone - Whole));
        return 1f - t * t * (3f - 2f * t);
    }

    public static float Held(float top, float share) => Mathf.Lerp(top, High * (1f - Mathf.Exp(-top / High)), share);

    public static void Ceilings(float[] ceilings, float fairLeast, Vector2 corner, float cell, int cells, Vector2 mountain, float strength, float cloudBase, float cloudTop, float over = 100f)
    {
        float range = cloudTop - cloudBase, fair = cloudBase + fairLeast * range + over, half = cell * 0.71f;
        for (int j = 0; j < cells; j++)
            for (int i = 0; i < cells; i++)
            {
                int k = j * cells + i;
                if (ceilings[k] > fair + 1f) continue;
                float away = (corner + new Vector2(i + 0.5f, j + 0.5f) * cell - mountain).magnitude + half + LeanMost;
                ceilings[k] = Math.Min(ceilings[k], cloudBase + Held(fairLeast, strength * Share(away)) * range + over);
            }
    }

    public const float LeanMost = 2500f;
}
