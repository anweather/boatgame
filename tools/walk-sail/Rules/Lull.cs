using UnityEngine;

// The wind between two crossings. It blows from where she lies to where one has not been: when she has lain a while where the last wind brought her, it dies, the sea goes down with it, and both come back from the other side. A square sail cannot go home against the wind that brought it, and nobody has to wait for a day.
public static class Lull
{
    public const float Dies = 9f, Still = 3f, Rises = 15f, Least = 0.04f, Settles = 12f, Dawdles = 30f, Near = 75f, Slow = 0.45f, Steadies = 3f;
    public const float Whole = Dies + Still + Rises;

    public static float Share(double since)
    {
        float t = (float)since;
        if (t <= 0f || t >= Whole) return 1f;
        if (t < Dies) return Mathf.Lerp(1f, Least, Mathf.SmoothStep(0f, 1f, t / Dies));
        if (t < Dies + Still) return Least;
        return Mathf.Lerp(Least, 1f, Mathf.SmoothStep(0f, 1f, (t - Dies - Still) / Rises));
    }

    public static bool Turned(double since) => since >= Dies + Still * 0.5f;

    public static bool Begins(float lain, bool aboard, float far) => far < Near && lain > (aboard ? Dawdles : Settles);
}
