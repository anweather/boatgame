using UnityEngine;

// How a sound changes on its way to the ears (-ears, #1414): the air takes the high notes first, so the farther it comes the duller it is; past some tens of metres its edges are smeared by the ground and the moving air; and land or a wall between takes more the higher the note (a barrier's shadow, by how much longer the way over the top is).
public static class Farness
{
    public const float OpenHz = 16000f, LeastHz = 220f, SoundSpeed = 343f, DbA100 = 0.45f, Rises = 1.4f, SmearFrom = 40f, SmearBy = 900f;

    public static float Fall(float near, float far, float distance, float steep = 1f)
    {
        if (far <= 0f) return 1f;
        if (distance >= far) return 0f;
        float g = distance <= near ? 1f : Mathf.Pow(near / distance, steep);
        float edge = Mathf.InverseLerp(far * 0.6f, far, distance);
        return g * (1f - edge * edge * (3f - 2f * edge));
    }

    public static float AirDb(float metres, float hz) => DbA100 * metres * 0.01f * Mathf.Pow(hz * 0.001f, Rises);

    public static float Hz(float metres) => Mathf.Clamp(1000f * Mathf.Pow(3f / (DbA100 * Mathf.Max(metres, 1f) * 0.01f), 1f / Rises), LeastHz, OpenHz);

    public static float Smear(float metres) => Mathf.Sqrt(Mathf.Clamp01(Mathf.InverseLerp(SmearFrom, SmearBy, metres)));

    public static float ShadowDb(float longer, float hz) => longer <= 0f ? 0f : Mathf.Min(10f * Mathf.Log10(3f + 40f * longer * hz / SoundSpeed) - 4.77f, 26f);

    public static float ShadowGain(float longer) => Mathf.Pow(10f, -ShadowDb(longer, 180f) / 20f);

    public static float ShadowHz(float longer) => longer <= 0f ? OpenHz : Mathf.Clamp(SoundSpeed * 3f / (40f * longer) * 9f, 260f, OpenHz);

    public static float Longer(Vector3 from, Vector3 to, System.Func<Vector2, float> ground, int looks = 10)
    {
        float straight = (to - from).magnitude, most = 0f;
        if (straight < 4f) return 0f;
        for (int i = 1; i < looks; i++)
        {
            var on = Vector3.Lerp(from, to, i / (float)looks);
            float high = ground(new Vector2(on.x, on.z));
            if (high <= on.y) continue;
            var top = new Vector3(on.x, high, on.z);
            most = Mathf.Max(most, (top - from).magnitude + (to - top).magnitude - straight);
        }
        return most;
    }

    public static float Both(float oneHz, float otherHz) => 1f / Mathf.Sqrt(1f / (oneHz * oneHz) + 1f / (otherHz * otherHz));
}
