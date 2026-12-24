using UnityEngine;

// The reef's colours as they are in life (#1493, -under-clear), linear, as light on them out of the water shows them: hard corals brown, ochre, olive, dusty violet and rust, their growing rim paler, sea fans red, rose and ochre, the rock they stand on dull with what lives on it, sea grass and weed dark. The water over and round them colours them, so none of them is blue or turquoise itself.
public static class ReefPalette
{
    static readonly Color[] Corals =
    {
        new(0.17f, 0.1f, 0.042f), new(0.31f, 0.19f, 0.06f), new(0.13f, 0.135f, 0.05f), new(0.17f, 0.115f, 0.18f), new(0.22f, 0.2f, 0.1f), new(0.25f, 0.11f, 0.07f),
    };

    static readonly Color[] Fans = { new(0.44f, 0.05f, 0.05f), new(0.36f, 0.075f, 0.13f), new(0.44f, 0.2f, 0.045f) };

    public static readonly Color Rim = new(0.46f, 0.4f, 0.3f), Brain = new(0.17f, 0.15f, 0.06f), HeadRock = new(0.135f, 0.115f, 0.085f), ReefRock = new(0.17f, 0.115f, 0.085f), Grass = new(0.05f, 0.1f, 0.03f), Weed = new(0.08f, 0.085f, 0.025f);

    public static Color Coral(float u) => Corals[Mathf.Min((int)(u * Corals.Length), Corals.Length - 1)];

    public static Color Fan(float u) => Fans[Mathf.Min((int)(u * Fans.Length), Fans.Length - 1)];
}
