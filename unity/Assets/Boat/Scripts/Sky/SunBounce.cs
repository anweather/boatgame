using UnityEngine;

// Sunlight thrown back off the ground and the sea into the shade (experiment #1114, off by default; -sun-bounce turns it on; Ghost of Tsushima's sun bounce): the sun's true direction (not the moon the sun's light follows at night) mirrored in the ground, so it lights from below, as one more lobe of the ambient's spherical harmonics in Unity's order and scale (SkyAmbient), its light the sun's after the cloud shadow times the sine of its height times the albedo of what is under the eye: the sea, wet sand, dry sand or grass by the ground's height there.
public static class SunBounce
{
    public const string Flag = "-sun-bounce";
    public static bool On = CommandLine.Has(Flag);

    public const float OverSea = 0.06f, OverWetSand = 0.2f, OverDrySand = 0.4f, OverGrass = 0.15f;
    public const float WetBelow = 0.5f, SandBelow = 2.5f;
    public const int Bands = 9;

    public static readonly float[] BandScale = { 0.2820f, 0.3256f, 0.3256f, 0.3256f, 0.2730f, 0.2730f, 0.0788f, 0.2730f, 0.1365f };

    public static System.Func<Vector2, float> GroundHeight;

    public static float Albedo(float groundHeight) =>
        groundHeight < 0f ? OverSea : groundHeight < WetBelow ? OverWetSand : groundHeight < SandBelow ? OverDrySand : OverGrass;

    public static float AlbedoAt(Vector2 xz) => GroundHeight == null ? OverSea : Albedo(GroundHeight(xz));

    public static Vector3 Mirrored(Vector3 toSun) => new(toSun.x, -toSun.y, toSun.z);

    public static Vector3 Thrown(Vector3 toSun, Vector3 sunLight, float albedo) =>
        toSun.y <= 0f ? Vector3.zero : sunLight * (albedo * toSun.y);

    public static void Basis(Vector3 d, float[] into)
    {
        into[0] = 0.282095f;
        into[1] = 0.488603f * d.y;
        into[2] = 0.488603f * d.z;
        into[3] = 0.488603f * d.x;
        into[4] = 1.092548f * d.x * d.y;
        into[5] = 1.092548f * d.y * d.z;
        into[6] = 0.315392f * (3f * d.z * d.z - 1f);
        into[7] = 1.092548f * d.x * d.z;
        into[8] = 0.546274f * (d.x * d.x - d.y * d.y);
    }

    public static float[] Lobe(Vector3 toSun, Vector3 sunLight, float albedo, float[] into)
    {
        var light = Thrown(toSun, sunLight, albedo);
        var b = new float[Bands];
        Basis(Mirrored(toSun).normalized, b);
        for (int k = 0; k < Bands; k++)
        {
            float s = Mathf.PI * BandScale[k] * b[k];
            into[k] = light.x * s;
            into[Bands + k] = light.y * s;
            into[2 * Bands + k] = light.z * s;
        }
        return into;
    }

    public static Vector3 Shade(float[] lobe, Vector3 n)
    {
        float[] p = { 1f, n.y, n.z, n.x, n.x * n.y, n.y * n.z, 3f * n.z * n.z - 1f, n.x * n.z, n.x * n.x - n.y * n.y };
        var c = Vector3.zero;
        for (int k = 0; k < Bands; k++) c += new Vector3(lobe[k], lobe[Bands + k], lobe[2 * Bands + k]) * p[k];
        return c;
    }
}
