using UnityEngine;

// Where the wind belts lie (W14, W26), as plain sums of the world's seed and how wide a belt is: which belt a place is in, how far it is from the belt's edge, the way each belt's wind comes from, and how much the great winds of the world's edges have taken over. The sky blows by it (WindBelts) and the islands' plants have grown by it (PrevailingWind).
public sealed class WindBands
{
    public const float TradeFrom = 70f, ReturnFrom = 250f, TradeWindFrom = 45f, IceWindFrom = 0f;
    public const float WidthKm = 19f, WidthEitherWay = 3000f, Wave = 3000f, Slack = 1500f;
    public const float TradeFromKm = 74f, TradeFullKm = 94f, IceFullKm = 3f, IceGoneKm = 18f;

    public readonly float width, offset, phase;
    public readonly int waves;

    public WindBands(int seed, float meanKm)
    {
        width = Width(seed, meanKm);
        offset = Seeded.Cell(seed, 14, 1, 901) * width;
        phase = Seeded.Cell(seed, 14, 2, 901) * Mathf.PI * 2f;
        waves = 2 + Mathf.FloorToInt(Seeded.Cell(seed, 14, 3, 901) * 2.999f);
    }

    public static float Width(int seed, float meanKm)
    {
        float mean = Mathf.Max(meanKm, 8f) * 1000f;
        return Mathf.Lerp(mean - WidthEitherWay, mean + WidthEitherWay, Seeded.Cell(seed, 14, 0, 901));
    }

    public float Edge(float x) => Wave * Mathf.Sin(x / World.Around * Mathf.PI * 2f * waves + phase);

    public float Across(Vector2 at) => (at.y - offset - Edge(at.x)) / width;

    public int Band(Vector2 at) => Mathf.FloorToInt(Across(at));

    public bool Trade(Vector2 at) => (Band(at) & 1) == 0;

    public float FromEdge(Vector2 at)
    {
        float f = Across(at) - Band(at);
        return Mathf.Min(f, 1f - f) * width;
    }

    public static Vector2 Toward(float fromBearing)
    {
        float a = (fromBearing + 180f) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
    }

    public static float TradeShare(Vector2 at) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TradeFromKm, TradeFullKm, Warmth.FromWall(at.y)));

    public static float IceShare(Vector2 at) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(IceFullKm, IceGoneKm, Warmth.FromWall(at.y)));
}
