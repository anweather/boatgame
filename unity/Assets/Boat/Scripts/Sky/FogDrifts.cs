// The inside of a fog given its light and its drifts (off by default; -fog-drifts <s> turns it on, s its strength from 0 to 1, 1 when no number follows): the fog's grey brighter toward the sun or the moon, paler overhead, with thicker and thinner drifts carried past by the wind (FogDrifts.hlsl, which reads _FogDrifts). It changes the fog's colour alone, never how far one sees in it.
public static class FogDrifts
{
    public const string Flag = "-fog-drifts";

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag, most: 1f);
}
