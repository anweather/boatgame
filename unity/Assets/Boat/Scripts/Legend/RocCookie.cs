using UnityEngine;

// The giant bird's shadow as the sun's own cookie (K43), for the things the pipeline lights itself (a deck, a hull, a palm, a sailor's body and hands): a small square across the sun's rays with the shadow at its middle, one byte a texel, 255 where the sun comes through; its rim always lets the sun through, since the pipeline stretches it over all the rest of the world. The same sum as GreatShadow.hlsl's, held to it by RocShownTests.
public static class RocCookie
{
    public const int Size = 128;
    public const float Soft = 5f;

    public static float Width(RocPassing p) => p.span * (RocOutline.Reach + 0.78f * p.beatLift) + 4f * Soft;

    public static Vector2 Offset(Vector3 centreAtSea, Vector3 light, Vector3 right, Vector3 up) => new(Vector3.Dot(centreAtSea - light, right), Vector3.Dot(centreAtSea - light, up));

    public static void Fill(RocPassing p, double world, float seenAt, Vector3 right, Vector3 up, byte[] into)
    {
        float width = Width(p), strength = p.Strength(world), lift = p.Lift(world);
        var sun = p.sun(world);
        for (int j = 0; j < Size; j++)
            for (int i = 0; i < Size; i++)
            {
                bool rim = i == 0 || j == 0 || i == Size - 1 || j == Size - 1;
                var across = right * (((i + 0.5f) / Size - 0.5f) * width) + up * (((j + 0.5f) / Size - 0.5f) * width);
                var atSea = across - sun * (across.y / Mathf.Max(sun.y, 0.05f));
                float dark = rim || strength <= 0f ? 0f : strength * p.Dark(new Vector2(atSea.x, atSea.z), seenAt, sun, lift);
                into[j * Size + i] = (byte)Mathf.RoundToInt(255f * (1f - dark));
            }
    }
}
