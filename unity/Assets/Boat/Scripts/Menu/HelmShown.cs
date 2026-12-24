using UnityEngine;

// What a newcomer aboard has to see and the marks did not say (behind -helm-shown; the strangers of the first ten minutes' page): how far over the steering oar lies, with its middle marked, for as long as one has hold of it; and, on a boat whose mast is gone, where her oars are, held at the picture's edge while one looks elsewhere. Plain sums; HelmHud draws them.
public static class HelmShown
{
    public const string Flag = "-helm-shown";
    public const float Rail = 0.9f, Under = 0.95f, Rim = 0.06f;

    public static float Over(float angle, float most) => most > 0f ? Mathf.Clamp(angle / most, -1f, 1f) : 0f;

    public static Vector2 Kept(Vector3 seen, float wide, float high)
    {
        float rim = high * Rim;
        if (seen.z <= 0f) seen = new Vector3(seen.x < wide * 0.5f ? wide : 0f, high * 0.3f, 1f);
        return new Vector2(Mathf.Clamp(seen.x, rim, wide - rim), Mathf.Clamp(high - seen.y, rim, high - rim));
    }
}
