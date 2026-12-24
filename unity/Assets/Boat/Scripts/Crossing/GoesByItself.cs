using UnityEngine;

// How the three things between a mark and its city move (BetweenShapes), as plain sums of the seed and the clock, the same on every machine: the kite sways and dips about its float, and is drawn a little larger far off, as the birds are, or a crew would sail past it; the fish of the line swim one behind the other, each weaving a little after the one before it, their backs out of the water; and where the lights are, the raft's lamp and one fish in three. Where each of them is on its way: CitiesHeard.GoesTo.
public static class GoesByItself
{
    public const int Swimmers = 24, LitEvery = 3, Lights = Swimmers / LitEvery;
    public const float Apart = 3.1f, Weaves = 0.55f, KiteSways = 5f, KiteDips = 2.5f, LightWide = 0.2f, LampWide = 0.42f;

    static float Wave(double world, double every, float from) => Mathf.Sin((float)(world / every % 1.0) * Mathf.PI * 2f + from);

    public static Quaternion Kite(double world) => Quaternion.Euler(KiteDips * Wave(world, 11.0, 0f), KiteSways * Wave(world, 17.0, 1f), 0f);

    public static float Larger(float away) => 1f + 0.7f * Mathf.Clamp01((away - 600f) / 2400f);

    public static bool Lit(int fish) => fish % LitEvery == 0;

    public static (Vector3 at, Quaternion turn) Swimmer(int seed, int fish, double world)
    {
        float own = Seeded.Unit(seed, fish, 61) - 0.5f, late = -0.42f * fish;
        float aside = Weaves * Wave(world, 9.0, late) + 0.5f * own, beats = 7f * Wave(world, 1.3, 2.1f * fish);
        var at = new Vector3(aside, 0.02f + 0.05f * Wave(world, 3.1, late * 2f), (0.5f * (Swimmers - 1) - fish) * Apart + 0.7f * own);
        return (at, Quaternion.Euler(0f, 9f * Mathf.Cos((float)(world / 9.0 % 1.0) * Mathf.PI * 2f + late) + beats, 0f));
    }
}
