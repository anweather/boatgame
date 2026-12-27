using System;
using UnityEngine;

// How a lamp's light falls on the ground and its grass (FireLight.hlsl, which reads no light of Unity's, only FireLights' slots): the strength and reach that light the ground by a lamp as the paving beside it is lit by Unity's own light, which lamps are nearest the eye, how each fades out as the next comes as near, and which fires' slots they may have (one with no fire, or whose fire is out of sight).
public static class GroundLamps
{
    public const float Bright = 1.2f, Reaches = 1.4f, Within = 60f, FadesBy = 3f, PicksEvery = 0.1f, FireSeenFrom = 400f;

    public static bool Free(Vector4 fire, Vector3 eye) => fire.w <= 0f || (new Vector3(fire.x, fire.y, fire.z) - eye).sqrMagnitude > FireSeenFrom * FireSeenFrom;

    public static float Share(float away, float next) => Math.Min(1f, Math.Max(0f, 1f - away / Math.Min(Within, next)) * FadesBy);

    public static int Put(int[] nearest, float[] away, int found, int lamp, float far)
    {
        if (far >= Within || (found == nearest.Length && far >= away[found - 1])) return found;
        int slot = found < nearest.Length ? found++ : found - 1;
        for (; slot > 0 && away[slot - 1] > far; slot--) (nearest[slot], away[slot]) = (nearest[slot - 1], away[slot - 1]);
        (nearest[slot], away[slot]) = (lamp, far);
        return found;
    }
}
