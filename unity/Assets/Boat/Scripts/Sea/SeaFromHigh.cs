using UnityEngine;

// The sea seen from a cliff or a mountain (with -sea-blue; Shaders/SeaFromHigh.hlsl): from a height the drawn waves' long crests lay from edge to edge like corduroy, so there each is cut into groups and bent, a second train of the sea's own size runs across them, and gusts lie dark on the water. A deck is under From, where the shader's part is not compiled in (Keyword); it is whole from Full. The second train is drawn from the height alone: no boat rides it and nobody low enough to feel a wave sees it.
public static class SeaFromHigh
{
    public const string Keyword = "SEA_FROM_HIGH";
    public const float From = 9f, Full = 20f, ClimbFrom = 12f, ClimbFull = 250f, AirFrom = 100f, AirWhole = 900f, ColouredBy = 27f;
    public const int CrossingWaves = 3;
    const float CrossingTag = 2f, LengthPerHeight = 24f, Shortest = 14f, Longest = 90f, Steepness = 0.028f, Gravity = 9.81f;

    static readonly float[] lengths = { 1.1f, 0.83f, 0.62f }, asides = { 66f, 49f, 58f }, offsets = { 0.13f, 0.59f, 0.37f };

    public static float Share(float look, float eyeOverSea)
    {
        float t = Mathf.Clamp01((eyeOverSea - From) / (Full - From));
        return Mathf.Clamp01(look) * t * t * (3f - 2f * t);
    }

    public static bool Drawn(float look, float eyeOverSea) => Share(look, eyeOverSea) > 0f;

    public static Vector4 Packed(float look, float eyeOverSea) => new(Share(look, eyeOverSea), Climbed(eyeOverSea), BlueAir(eyeOverSea), Coloured(look, eyeOverSea));

    public static float Climbed(float eyeOverSea) => Mathf.Clamp01(Mathf.Log(Mathf.Max(eyeOverSea, ClimbFrom) / ClimbFrom) / Mathf.Log(ClimbFull / ClimbFrom));

    public static float Coloured(float look, float eyeOverSea)
    {
        float t = Mathf.Clamp01(Mathf.Log(Mathf.Max(eyeOverSea, From) / From) / Mathf.Log(ColouredBy / From));
        return Mathf.Clamp01(look) * t * t * (3f - 2f * t);
    }

    public static float BlueAir(float eyeOverSea)
    {
        float t = Mathf.Clamp01((eyeOverSea - AirFrom) / (AirWhole - AirFrom));
        return t * t * (3f - 2f * t);
    }

    public sealed class Crossing
    {
        public const float TurnsPast = 10f, GrowsPast = 1.2f, GoneOver = 1.5f;

        readonly float[] angle = new float[CrossingWaves], peak = new float[CrossingWaves], share = new float[CrossingWaves];
        int changing = -1;
        bool known;

        public void Follow(Vector2 windToward, float significant, float seconds)
        {
            float wind = Mathf.Atan2(windToward.y, windToward.x) * Mathf.Rad2Deg, wanted = Mathf.Clamp(significant * LengthPerHeight, Shortest, Longest);
            if (!known || seconds > GoneOver)
            {
                for (int i = 0; i < CrossingWaves; i++) (angle[i], peak[i], share[i]) = (wind, wanted, 1f);
                (known, changing) = (true, -1);
                return;
            }
            for (int i = 0; i < CrossingWaves && changing < 0; i++)
                if (share[i] >= 1f && (Mathf.Abs(Mathf.DeltaAngle(angle[i], wind)) > TurnsPast || Mathf.Max(peak[i] / wanted, wanted / peak[i]) > GrowsPast)) changing = i;
            for (int i = 0; i < CrossingWaves; i++) share[i] = Mathf.MoveTowards(share[i], i == changing ? 0f : 1f, seconds / GoneOver);
            if (changing < 0 || share[changing] > 0f) return;
            (angle[changing], peak[changing]) = (wind, wanted);
            changing = -1;
        }

        public int Into(float significant, double time, double originX, double originZ, Vector4[] farA, Vector4[] farB, int count)
        {
            for (int i = 0; i < CrossingWaves && count < farA.Length; i++)
            {
                float toward = (angle[i] + asides[i]) * Mathf.Deg2Rad, k = 2f * Mathf.PI / (peak[i] * lengths[i]);
                var way = new Vector2(Mathf.Cos(toward), Mathf.Sin(toward));
                double turns = (System.Math.Sqrt(Gravity * k) * time - k * (way.x * originX + way.y * originZ)) / (2.0 * System.Math.PI) + offsets[i];
                float phase = (float)((turns - System.Math.Floor(turns)) * 2.0 * System.Math.PI);
                farA[count] = new Vector4(way.x, way.y, k, Steepness * Mathf.Clamp01(significant) * share[i] / k);
                farB[count++] = new Vector4(phase, 2f * Mathf.PI / k, CrossingTag, 0f);
            }
            return count;
        }
    }
}
