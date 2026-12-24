using UnityEngine;

// The air on the way up to the city above the clouds by how high the eye is over the sea, handed to the game's own weather by WayUpInPlay: at the foot it rains out of a grey lid; in the wood the rain thins and one sees less far; under the cloud it only drips; inside it one sees one's own hands and the next post; and a few metres over its top the air is clear. How far one sees is the game's fog (Fog.Amounts), said as the share and the depth it knows. Past the mountain's own water nothing of this holds.
public static class WayUpAir
{
    public const float Rains = 0.6f, Drips = 0.2f, WoodAt = 650f, DripsAt = 1150f, Inside = 12f, Clear = 30000f, FogSee = 40f, OverTop = 80f, HoldsTo = 2600f, GoneAt = 4400f, RainSteps = 20f;

    static readonly (float share, float see)[] Under = { (0f, 2600f), (0.4f, 1100f), (0.75f, 320f), (0.9f, 120f), (0.97f, 45f), (1f, 18f) };

    public static float Rain(float high, float cloudBase, float away)
    {
        float drips = Mathf.Min(DripsAt, cloudBase - 250f), rain = high < WoodAt ? Rains : high < drips ? Mathf.Lerp(Rains, Drips, (high - WoodAt) / (drips - WoodAt)) : Mathf.Lerp(Drips, 0f, (high - drips) / (cloudBase - drips));
        return Mathf.Round(rain * (1f - Mathf.SmoothStep(0f, 1f, (away - HoldsTo) / (GoneAt - HoldsTo))) * RainSteps) / RainSteps;
    }

    public static float Sees(float high, float cloudBase, float cloudTop, float away)
    {
        float sees = high <= cloudBase ? Below(high / cloudBase) : high <= cloudTop - 30f ? Mathf.Lerp(18f, Inside, (high - cloudBase) / 60f) : Mathf.Exp(Mathf.Lerp(Mathf.Log(Inside), Mathf.Log(Clear), (high - cloudTop + 30f) / (30f + OverTop)));
        return Mathf.Exp(Mathf.Lerp(Mathf.Log(sees), Mathf.Log(Clear), Mathf.SmoothStep(0f, 1f, (away - HoldsTo) / (GoneAt - HoldsTo))));
    }

    static float Below(float share)
    {
        for (int i = 1; i < Under.Length; i++)
            if (share <= Under[i].share) return Mathf.Exp(Mathf.Lerp(Mathf.Log(Under[i - 1].see), Mathf.Log(Under[i].see), (Mathf.Max(0f, share) - Under[i - 1].share) / (Under[i].share - Under[i - 1].share)));
        return Under[^1].see;
    }

    public static (float fog, float deep) AsFog(float sees)
    {
        const float deep = FogSee / Inside;
        return (Mathf.Clamp01(Mathf.Log(Clear / Mathf.Max(sees, Inside)) / Mathf.Log(Clear / Inside)), deep);
    }
}
