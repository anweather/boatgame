using UnityEngine;

// A wood fire's tongues as a painting: pale yellow at the foot where it is hottest, through gold and orange to a dull red at the ragged tip, streaked upward, so a flame is no one flat colour; and how brightly what is painted so burns by itself, by day as by night.
public static class FlamePaint
{
    public const float Burns = 0.1f;
    static readonly Color Hot = new(1f, 0.74f, 0.24f), Gold = new(1f, 0.55f, 0.1f), Orange = new(0.92f, 0.3f, 0.04f), Red = new(0.46f, 0.08f, 0.02f);

    public static bool Is(string look) => KitMesh.Outdoors(look) == CityLooks.HomeFire;

    public static KitPainting Tongue(string name) => new(name, 128, 256, (u, v) =>
    {
        float streak = HullPaint.Woven(u * 9f, v * 3f, 9, 3, 9981), lick = HullPaint.Woven(u * 21f, v * 6f, 21, 6, 9982);
        float at = Mathf.Clamp01(v + 0.42f * (streak - 0.5f) * Mathf.Min(1f, 3f * v) + 0.18f * (lick - 0.5f));
        return at < 0.3f ? Color.Lerp(Hot, Gold, at / 0.3f) : at < 0.65f ? Color.Lerp(Gold, Orange, (at - 0.3f) / 0.35f) : Color.Lerp(Orange, Red, (at - 0.65f) / 0.35f);
    });
}
