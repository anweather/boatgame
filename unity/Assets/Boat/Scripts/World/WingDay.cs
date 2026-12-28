using System;
using UnityEngine;

// The day a wing of sailcloth is flown on, as the air it flies in (WingAir), plain: the wind the game has on the sea, of which a hard one is felt less than it blows, so that a wing gets somewhere, and which over the cloud is no more than a breath, as the air over a sheet of cloud lies still on it, what a wall the sun has warmed draws up to itself from noon till after sunset (what one runs against at the Lip), the cloud's floor and how thick it lies by the hour's weather and round the mountain, a storm that shakes and never kills, and how well one sees the horizon by night. All of it fixed in the world by its seed.
public sealed class WingDay
{
    public const float Breath = 3.4f, BreathLeast = 0.8f, Rough = 3f, NightSees = 0.4f, Thin = 60f, Thick = 440f, Sheet = 0.1f, Heaps = 0.85f, Easy = 4f, Eases = 0.35f, OverCloud = 1.6f;

    public Vector2 wind, wall, intoWall, mountain;
    public float hour = 12f, storm, overcast, humidity = 0.5f, sea, floor = 1500f, reach;
    public int seed = 1;
    public Func<float, float, float> ground = (_, _) => float.MinValue;

    public static float Warm(float hour) => ClothWing.Smooth(11f, 15f, hour) * (1f - ClothWing.Smooth(19.5f, 21.5f, hour));

    public static float Sees(float hour) => Mathf.Lerp(NightSees, 1f, ClothWing.Smooth(4.5f, 6f, hour) * (1f - ClothWing.Smooth(20f, 21.5f, hour)));

    float Lumps(float x, float z)
    {
        float a = seed * 0.61f;
        return 0.5f + 0.25f * Mathf.Sin(x / 310f + 0.6f * Mathf.Sin(z / 270f + a) + a) + 0.25f * Mathf.Sin(z / 350f + 0.7f * Mathf.Sin(x / 230f - a) + 2f * a);
    }

    public float ThickAt(float x, float z)
    {
        float belt = reach > 0f ? 1f - ClothWing.Smooth(0.5f * reach, 1.3f * reach, (new Vector2(x, z) - mountain).magnitude) : 0f, fair = Mathf.Clamp01((humidity - 0.25f) * 0.9f);
        return Mathf.Clamp01(Mathf.Max(Mathf.Max(belt, overcast), fair) * (Sheet + Heaps * Lumps(x, z)));
    }

    public float TopAt(float x, float z) => sea + floor + Thin + Thick * ThickAt(x, z);

    public static Vector2 Felt(Vector2 wind)
    {
        float blows = wind.magnitude;
        return blows <= Easy ? wind : wind / blows * (Easy + (blows - Easy) * Eases);
    }

    public WingAir Air => Into(new WingAir { ground = (x, z) => ground(x, z), thick = ThickAt, top = TopAt, seed = seed });

    public WingAir Into(WingAir air)
    {
        var felt = Felt(wind);
        (air.sea, air.floor, air.wall, air.wind) = (sea, sea + floor, wall, felt);
        air.quiet = felt.magnitude > 0.01f ? Mathf.Min(1f, OverCloud / felt.magnitude) : 1f;
        (air.breath, air.rough) = (intoWall * Mathf.Lerp(BreathLeast, Breath, Warm(hour)), 1f + Rough * Mathf.Clamp01(storm));
        return air;
    }
}
