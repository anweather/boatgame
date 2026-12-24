using UnityEngine;

// The sea seen from a cliff or a mountain (with -sea-blue; Shaders/SeaFromHigh.hlsl): from a height the drawn waves' long crests lay from edge to edge like corduroy, so there each is cut into groups and bent, a second train of the sea's own size runs across them, and gusts lie dark on the water. A deck is under From, where the shader's part is not compiled in (Keyword); it is whole from Full. The second train is drawn from the height alone: no boat rides it and nobody low enough to feel a wave sees it.
public static class SeaFromHigh
{
    public const string Keyword = "SEA_FROM_HIGH";
    public const float From = 9f, Full = 20f;
    public const int CrossingWaves = 3;
    const float CrossingTag = 2f, LengthPerHeight = 24f, Shortest = 14f, Longest = 90f, Steepness = 0.028f, Gravity = 9.81f;

    static readonly float[] lengths = { 1.1f, 0.83f, 0.62f }, asides = { 66f, 49f, 58f }, offsets = { 0.13f, 0.59f, 0.37f };

    public static float Share(float look, float eyeOverSea)
    {
        float t = Mathf.Clamp01((eyeOverSea - From) / (Full - From));
        return Mathf.Clamp01(look) * t * t * (3f - 2f * t);
    }

    public static bool Drawn(float look, float eyeOverSea) => Share(look, eyeOverSea) > 0f;

    public static Vector4 Packed(float look, float eyeOverSea) => new(Share(look, eyeOverSea), 0f, 0f, 0f);

    public static int Crossed(Vector2 windToward, float significant, double time, double originX, double originZ, Vector4[] farA, Vector4[] farB, int count)
    {
        float peak = Mathf.Clamp(significant * LengthPerHeight, Shortest, Longest), wind = Mathf.Atan2(windToward.y, windToward.x) * Mathf.Rad2Deg;
        for (int i = 0; i < CrossingWaves && count < farA.Length; i++)
        {
            float angle = (wind + asides[i]) * Mathf.Deg2Rad, k = 2f * Mathf.PI / (peak * lengths[i]);
            var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            double turns = (System.Math.Sqrt(Gravity * k) * time - k * (way.x * originX + way.y * originZ)) / (2.0 * System.Math.PI) + offsets[i];
            float phase = (float)((turns - System.Math.Floor(turns)) * 2.0 * System.Math.PI);
            farA[count] = new Vector4(way.x, way.y, k, Steepness * Mathf.Clamp01(significant) / k);
            farB[count++] = new Vector4(phase, 2f * Mathf.PI / k, CrossingTag, 0f);
        }
        return count;
    }
}
