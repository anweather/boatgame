using UnityEngine;

// The storms the sky draws as solid shapes, near and far (with -cloud-fluff; Shaders/StormAfar.hlsl, StormBody.hlsl): of the storms the weather has laid round the eye, the few that look largest within 76 km (90 by day, when a white top is seen farther), the nearest first (it hides the others), each its place, how wide its cloud stands and how whole it is, its life (how grown, how hard it rains, how much ice it has, and the number its lumps and shoulders are made from, which is its own and not its place's in this list, or it would turn as another came nearer), and the way they all go, which is the way the wind up there draws their anvils out. The same storms, from the same weather, as the map, the rain and the sea are made from. A thundercloud that grows of itself in the weather's air (WeatherCells.Cell, the one a new world begins with far off among them) is one of them. The last of the few fades as another comes to look as large (KeepsItsPlace), so none is there in one picture and gone in the next as one flies. The great storm that ruins the village (RuiningStorm) is one of them too and never left out for want of room, for its towers over the sea are a sign it gives; from afar it stands larger with -storm-on-the-sea, and is down to its true width before it is near (RuinWide); as its wall comes near it leaves the sky to the storm in rings the weather's map has of it.
public static class StormsAfar
{
    public const int Most = 6;
    public const float Gone = 76000f, GoneByDay = 90000f, DayFrom = 0.15f, DayWhole = 0.4f, CloudWider = 1.12f, LeastStorm = 0.15f, SummitFrom = 0.9f, CellCore = 0.44f, PlaceSure = 0.15f, RuinMatters = 10f, RuinWider = 1.35f, RuinTrueWithin = 13000f, RuinWiderFrom = 19000f;

    public static float GoneAt(float sunUp) => Mathf.Lerp(Gone, GoneByDay, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DayFrom, DayWhole, sunUp)));

    public static float LooksLarge(float storm, float radius, float away, float gone = Gone) => away >= gone || storm <= LeastStorm ? 0f : storm * radius / Mathf.Max(away, radius) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(gone, gone * 0.8f, away));

    public static int Find(WeatherCells.Systems systems, Vector2 eye, Vector2 shift, Vector4[] into, Vector4[] life, float gone = Gone, bool ruinLarger = false)
    {
        System.Span<float> large = stackalloc float[Most];
        int found = 0;
        float leftOut = 0f;
        if (systems.sites != null)
            for (int i = 0; i < Mathf.Min(systems.siteNi * systems.siteNj, systems.sites.Length); i++)
            {
                Consider(systems.sites[i].Own, eye, shift, into, life, large, gone, ref found, ref leftOut);
                Consider(systems.sites[i].other, eye, shift, into, life, large, gone, ref found, ref leftOut);
            }
        if (systems.home.on) Consider(systems.home.disc, eye, shift, into, life, large, gone, ref found, ref leftOut);
        if (systems.ruin.on) Consider(systems.ruin.disc, eye, shift, into, life, large, gone, ref found, ref leftOut, StillFar(systems.ruin, eye), RuinMatters, ruinLarger ? RuinWide((systems.ruin.disc.at - eye).magnitude) : 1f);
        for (int i = 0; i < systems.cellCount; i++) Consider(OfCell(systems.cells[i]), eye, shift, into, life, large, gone, ref found, ref leftOut);
        for (int k = 0; k < found; k++) into[k].w *= KeepsItsPlace(large[k], leftOut);
        for (int k = found; k < Most; k++) into[k] = life[k] = Vector4.zero;
        NearestFirst(eye - shift, into, life, found);
        return found;
    }

    public static float StillFar(in RuiningStorm.Now ruin, Vector2 eye)
    {
        const float near = RuiningStorm.RainFrom * RuiningStorm.Speed;
        float toItsWall = (ruin.disc.at - eye).magnitude - ruin.shape.Middle * RuiningStorm.Speed;
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(near * 0.5f, near, toItsWall));
    }

    public static float KeepsItsPlace(float looks, float leftOut) => Mathf.SmoothStep(0f, 1f, (looks - leftOut) / (PlaceSure * looks));

    public static float SizeOf(float radius) => Mathf.Sqrt(Mathf.InverseLerp(Storms.LeastRadius, Storms.MostRadius, radius));

    public static Storms.Disc OfCell(WeatherCells.Cell cell) => new() { at = cell.at, size = SizeOf(cell.radius * CellCore), towers = cell.fate ? cell.intensity : 0f, storm = cell.storm * cell.intensity, key = cell.key };

    static void NearestFirst(Vector2 eye, Vector4[] storms, Vector4[] life, int count)
    {
        for (int k = 1; k < count; k++)
            for (int j = k; j > 0 && Away(storms[j], eye) < Away(storms[j - 1], eye); j--) (storms[j], storms[j - 1], life[j], life[j - 1]) = (storms[j - 1], storms[j], life[j - 1], life[j]);
    }

    public static float Stands(Storms.Disc disc) => Mathf.Max(disc.storm, Storms.Tower(disc.size) ? disc.towers : 0f);

    public static Vector4 Life(Storms.Disc disc) => new(Mathf.Max(disc.towers, disc.storm), disc.storm, Mathf.Clamp01(Mathf.Max(2f * disc.storm, 2f * disc.towers - 1f)), Seeded.Unit(disc.key, FormSalt));

    const int FormSalt = 538;

    public static float RuinWide(float away) => Mathf.Lerp(1f, RuinWider, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RuinTrueWithin, RuinWiderFrom, away)));

    static float Away(Vector4 storm, Vector2 eye) => (new Vector2(storm.x, storm.y) - eye).sqrMagnitude;

    static void Consider(Storms.Disc disc, Vector2 eye, Vector2 shift, Vector4[] into, Vector4[] life, System.Span<float> large, float gone, ref int found, ref float leftOut, float share = 1f, float matters = 1f, float wider = 1f)
    {
        float radius = Storms.Radius(disc.size) * CloudWider * wider, away = (disc.at - eye).magnitude, stands = Stands(disc), whole = share * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LeastStorm, 0.6f, stands));
        float looks = LooksLarge(stands, radius, away, gone) * Mathf.Lerp(1f, matters, whole);
        if (looks <= 0f || share <= 0f) return;
        int at = found;
        while (at > 0 && large[at - 1] < looks) at--;
        if (found >= Most) leftOut = Mathf.Max(leftOut, at >= Most ? looks : large[Most - 1]);
        if (at >= Most) return;
        found = Mathf.Min(found + 1, Most);
        for (int k = found - 1; k > at; k--)
        {
            large[k] = large[k - 1];
            into[k] = into[k - 1];
            life[k] = life[k - 1];
        }
        large[at] = looks;
        into[at] = new Vector4(disc.at.x - shift.x, disc.at.y - shift.y, radius, whole);
        life[at] = Life(disc);
    }

    public static Vector4 Way(Vector2 toward, float cloudBase, float cloudTop, int count)
    {
        var way = toward.sqrMagnitude > 1e-6f ? toward.normalized : Vector2.right;
        return new Vector4(way.x, way.y, Mathf.Lerp(cloudBase, cloudTop, SummitFrom), count);
    }
}
