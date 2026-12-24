using UnityEngine;

// The storms the sky draws as shapes far off (with -cloud-fluff; Shaders/StormAfar.hlsl): of the storms the weather has laid round the eye, the few that look largest from 15 to 76 km, the nearest first (it hides the others), each its place, how wide its cloud stands and how whole it is, and the way they all go, which is the way the wind up there draws their anvils out. The same storms, from the same weather, as the map, the rain and the sea are made from.
public static class StormsAfar
{
    public const int Most = 3;
    public const float From = 15000f, Gone = 76000f, CloudWider = 1.12f, LeastStorm = 0.15f, SummitFrom = 0.9f;

    public static float LooksLarge(float storm, float radius, float away) => away <= From || away >= Gone || storm <= LeastStorm ? 0f : storm * radius / away * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Gone, Gone * 0.8f, away));

    public static int Find(WeatherCells.Systems systems, Vector2 eye, Vector2 shift, Vector4[] into)
    {
        System.Span<float> large = stackalloc float[Most];
        int found = 0;
        if (systems.sites != null)
            for (int i = 0; i < Mathf.Min(systems.siteNi * systems.siteNj, systems.sites.Length); i++)
            {
                Consider(systems.sites[i].Own, eye, shift, into, large, ref found);
                Consider(systems.sites[i].other, eye, shift, into, large, ref found);
            }
        for (int k = found; k < Most; k++) into[k] = Vector4.zero;
        NearestFirst(eye - shift, into, found);
        return found;
    }

    static void NearestFirst(Vector2 eye, Vector4[] storms, int count)
    {
        for (int k = 1; k < count; k++)
            for (int j = k; j > 0 && Away(storms[j], eye) < Away(storms[j - 1], eye); j--) (storms[j], storms[j - 1]) = (storms[j - 1], storms[j]);
    }

    static float Away(Vector4 storm, Vector2 eye) => (new Vector2(storm.x, storm.y) - eye).sqrMagnitude;

    static void Consider(Storms.Disc disc, Vector2 eye, Vector2 shift, Vector4[] into, System.Span<float> large, ref int found)
    {
        float radius = Storms.Radius(disc.size) * CloudWider, away = (disc.at - eye).magnitude, looks = LooksLarge(disc.storm, radius, away);
        if (looks <= 0f) return;
        int at = found;
        while (at > 0 && large[at - 1] < looks) at--;
        if (at >= Most) return;
        found = Mathf.Min(found + 1, Most);
        for (int k = found - 1; k > at; k--)
        {
            large[k] = large[k - 1];
            into[k] = into[k - 1];
        }
        large[at] = looks;
        float whole = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LeastStorm, 0.6f, disc.storm));
        into[at] = new Vector4(disc.at.x - shift.x, disc.at.y - shift.y, radius, whole);
    }

    public static Vector4 Way(Vector2 toward, float cloudBase, float cloudTop, int count)
    {
        var way = toward.sqrMagnitude > 1e-6f ? toward.normalized : Vector2.right;
        return new Vector4(way.x, way.y, Mathf.Lerp(cloudBase, cloudTop, SummitFrom), count);
    }
}
