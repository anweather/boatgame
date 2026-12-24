using UnityEngine;

// The storms the sky draws as solid shapes, near and far (with -cloud-fluff; Shaders/StormAfar.hlsl, StormBody.hlsl): of the storms the weather has laid round the eye, the few that look largest within 76 km (90 by day, when a white top is seen farther), the nearest first (it hides the others), each its place, how wide its cloud stands and how whole it is, its life (how grown, how hard it rains, how much ice it has, how whole its shelf is), and the way they all go, which is the way the wind up there draws their anvils out. The storm that ruins the village (RuiningStorm) is one of them, larger, with -storm-on-the-sea, till it is near enough for its own wall and its open eye. A shower that breathes (ShowerWind, -clouds-breathe) is one too, a low small one, so that it has the shelf, the foot of rain and the shade the storms have. The same storms, from the same weather, as the map, the rain and the sea are made from.
public static class StormsAfar
{
    public const int Most = 4;
    public const float Gone = 76000f, GoneByDay = 90000f, DayFrom = 0.15f, DayWhole = 0.4f, CloudWider = 1.12f, LeastStorm = 0.15f, SummitFrom = 0.9f, RuinWider = 1.35f, RuinOwnWithin = 13000f, RuinBodyFrom = 19000f, ShelfFromWide = 2000f, ShelfWholeWide = 3000f;

    public static float GoneAt(float sunUp) => Mathf.Lerp(Gone, GoneByDay, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DayFrom, DayWhole, sunUp)));

    public static float LooksLarge(float storm, float radius, float away, float gone = Gone) => away >= gone || storm <= LeastStorm ? 0f : storm * radius / Mathf.Max(away, radius) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(gone, gone * 0.8f, away));

    public static int Find(WeatherCells.Systems systems, Vector2 eye, Vector2 shift, Vector4[] into, Vector4[] life, float gone = Gone, bool ruinToo = false)
    {
        System.Span<float> large = stackalloc float[Most];
        int found = 0;
        if (systems.sites != null)
            for (int i = 0; i < Mathf.Min(systems.siteNi * systems.siteNj, systems.sites.Length); i++)
            {
                Consider(systems.sites[i].Own, eye, shift, into, life, large, gone, ref found);
                Consider(systems.sites[i].other, eye, shift, into, life, large, gone, ref found);
            }
        if (ShowerWind.On(systems))
            for (int i = 0; i < systems.showerCount; i++) Consider(ShowerWind.Cloud(systems.showers[i], systems.ahead), eye, shift, into, life, large, gone, ref found);
        if (ruinToo && systems.ruin.on) Consider(systems.ruin.disc, eye, shift, into, life, large, gone, ref found, RuinWider, RuinWhole((systems.ruin.disc.at - eye).magnitude));
        for (int k = found; k < Most; k++) into[k] = life[k] = Vector4.zero;
        NearestFirst(eye - shift, into, life, found);
        return found;
    }

    static void NearestFirst(Vector2 eye, Vector4[] storms, Vector4[] life, int count)
    {
        for (int k = 1; k < count; k++)
            for (int j = k; j > 0 && Away(storms[j], eye) < Away(storms[j - 1], eye); j--) (storms[j], storms[j - 1], life[j], life[j - 1]) = (storms[j - 1], storms[j], life[j - 1], life[j]);
    }

    public static float Stands(Storms.Disc disc) => Mathf.Max(disc.storm, disc.shower || Storms.Tower(disc.size) ? disc.towers : 0f);

    public static float Shelved(bool shower, float radius) => shower ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ShelfFromWide, ShelfWholeWide, radius));

    public static Vector4 Life(Storms.Disc disc) => new(Mathf.Max(disc.towers, disc.storm), disc.storm, disc.shower ? 0f : Mathf.Clamp01(Mathf.Max(2f * disc.storm, 2f * disc.towers - 1f)), 0f);

    public static float RuinWhole(float away) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RuinOwnWithin, RuinBodyFrom, away));

    static float Away(Vector4 storm, Vector2 eye) => (new Vector2(storm.x, storm.y) - eye).sqrMagnitude;

    static void Consider(Storms.Disc disc, Vector2 eye, Vector2 shift, Vector4[] into, Vector4[] life, System.Span<float> large, float gone, ref int found, float wider = 1f, float share = 1f)
    {
        float radius = (disc.shower ? disc.wide : Storms.Radius(disc.size)) * CloudWider * wider, away = (disc.at - eye).magnitude, stands = Stands(disc), looks = LooksLarge(stands, radius, away, gone) * share;
        if (looks <= 0f) return;
        int at = found;
        while (at > 0 && large[at - 1] < looks) at--;
        if (at >= Most) return;
        found = Mathf.Min(found + 1, Most);
        for (int k = found - 1; k > at; k--)
        {
            large[k] = large[k - 1];
            into[k] = into[k - 1];
            life[k] = life[k - 1];
        }
        large[at] = looks;
        float whole = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LeastStorm, 0.6f, stands)) * share;
        into[at] = new Vector4(disc.at.x - shift.x, disc.at.y - shift.y, radius, whole);
        life[at] = Life(disc);
        life[at].w = Shelved(disc.shower, radius);
    }

    public static Vector4 Way(Vector2 toward, float cloudBase, float cloudTop, int count)
    {
        var way = toward.sqrMagnitude > 1e-6f ? toward.normalized : Vector2.right;
        return new Vector4(way.x, way.y, Mathf.Lerp(cloudBase, cloudTop, SummitFrom), count);
    }
}
