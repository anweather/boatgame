using UnityEngine;

// The air on the way up to the city above the clouds by how high the eye is over the sea, handed to the game's own weather by WayUpInPlay: at the foot it rains out of a grey lid; in the wood the rain thins and one sees less far; the harbour's bell is fainter the higher one is, and at one place it is heard for the last time (Bell); under the cloud it only drips, and before the upper landing not even that; inside it one sees one's own hands and the next post, and the wind is still. Then one comes out, and that is one moment (Opens): half a minute before, by the basket's pace, the grey grows lighter; ten seconds before, one's own shadow stands on the cloud (Ghost); then the sun, the clear air and the wind come together, within a few seconds, at the height where the game's clouds end there. How far one sees is the game's fog (Fog.Amounts), said as the share and the depth it knows. The lamps burn by the grey and not by the hour (Lamps), and the thicker it is the wider the light that hangs round them (Soft). Past the mountain's own water nothing of this holds.
public static class WayUpAir
{
    public const float Rains = 0.6f, Drips = 0.2f, WoodAt = 650f, DripsAt = 1150f, DryAt = 1345f, BellTo = 588f, LampsAtTheFoot = 1f, LampsInTheThick = 1.5f, SoftFrom = 6000f, SoftAt = 110f, BellLoud = 0.55f, BellFaint = 0.12f, Inside = 14f, Thins = 30f, Clear = 30000f, FogSee = 40f, HoldsTo = 2600f, GoneAt = 4400f, RainSteps = 20f;
    public const float OutOver = 560f, OpensFrom = 25f, OpensTo = 14f, LighterFrom = 200f, Lighter = 0.24f, StillWind = 0.3f, StillsFrom = 700f, GhostFrom = 78f, GhostWhole = 50f, GhostGoes = 15f;

    static readonly (float share, float see)[] Under = { (0f, 2600f), (0.4f, 1100f), (0.75f, 320f), (0.9f, 120f), (0.97f, 45f), (1f, 18f) };

    public static float OutAt(float cloudBase) => cloudBase + OutOver;

    static float Eased(float from, float to, float v) => Mathf.SmoothStep(0f, 1f, (v - from) / (to - from));

    public static float Opens(float high, float cloudBase) => Eased(OutAt(cloudBase) - OpensFrom, OutAt(cloudBase) + OpensTo, high);

    public static float Light(float high, float cloudBase) => Mathf.Lerp(Lighter * Eased(OutAt(cloudBase) - LighterFrom, OutAt(cloudBase) - OpensFrom, high), 1f, Opens(high, cloudBase));

    public static float Wind(float high, float cloudBase) => Mathf.Lerp(Mathf.Lerp(1f, StillWind, Eased(StillsFrom, cloudBase, high)), 1f, Opens(high, cloudBase));

    public static float Ghost(float high, float cloudBase) => Eased(OutAt(cloudBase) - GhostFrom, OutAt(cloudBase) - GhostWhole, high) * (1f - Eased(OutAt(cloudBase) - GhostGoes, OutAt(cloudBase) + 2f, high));

    public static float Holds(float away) => 1f - Eased(HoldsTo, GoneAt, away);

    public static float Rain(float high, float cloudBase, float away)
    {
        float drips = Mathf.Min(DripsAt, cloudBase - 250f), rain = high < WoodAt ? Rains : high < drips ? Mathf.Lerp(Rains, Drips, (high - WoodAt) / (drips - WoodAt)) : Mathf.Lerp(Drips, 0f, (high - drips) / (Mathf.Min(DryAt, cloudBase - 60f) - drips));
        return Mathf.Round(rain * Holds(away) * RainSteps) / RainSteps;
    }

    public static float Bell(float high) => high > BellTo ? 0f : Mathf.Lerp(BellLoud, BellFaint, Mathf.Sqrt(Mathf.Clamp01(high / BellTo)));

    public static float Lamps(float high, float cloudBase) => Mathf.Lerp(LampsAtTheFoot, LampsInTheThick, Eased(0f, DripsAt, high)) * (1f - Opens(high, cloudBase));

    public static float Soft(float sees) => Mathf.Clamp01(Mathf.Log(SoftFrom / Mathf.Max(1f, sees)) / Mathf.Log(SoftFrom / SoftAt));

    static float Between(float a, float b, float t) => Mathf.Exp(Mathf.Lerp(Mathf.Log(a), Mathf.Log(b), t));

    public static float Sees(float high, float cloudBase, float away)
    {
        float grey = Between(high <= cloudBase ? Below(high / cloudBase) : Mathf.Lerp(18f, Inside, (high - cloudBase) / 60f), Thins, Eased(OutAt(cloudBase) - LighterFrom, OutAt(cloudBase) - OpensFrom, high));
        return Between(Clear, Between(grey, Clear, Opens(high, cloudBase)), Holds(away));
    }

    static float Below(float share)
    {
        for (int i = 1; i < Under.Length; i++)
            if (share <= Under[i].share) return Between(Under[i - 1].see, Under[i].see, (Mathf.Max(0f, share) - Under[i - 1].share) / (Under[i].share - Under[i - 1].share));
        return Under[^1].see;
    }

    public static (float fog, float deep) AsFog(float sees)
    {
        const float deep = FogSee / Inside;
        return (Mathf.Clamp01(Mathf.Log(Clear / Mathf.Max(sees, Inside)) / Mathf.Log(Clear / Inside)), deep);
    }
}
