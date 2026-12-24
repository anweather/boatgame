using UnityEngine;

// What the sea and the sky are told of the storms about, so that the water knows of them (#1725, -storm-on-the-sea, on for everybody by D66; Shaders/StormShade.hlsl, ../Sea/Shaders/SeaStorm.hlsl): each storm's cold wind as the weather blows it (GustFront.Blow, its own numbers and never a second sum), the nearest first, and whether anything of a storm can show: the sea from here, or the sky's part under one. Nothing about: neither is compiled in.
public static class StormOnTheSea
{
    public const string Flag = "-storm-on-the-sea";
    public const int Most = 4;
    public const float SeenWithin = 45000f, ShadesFrom = 0.15f;

    public static readonly Vector4 Numbers = new(GustFront.RiseMetres, GustFront.RunsOutFor, GustFront.RisesIn, GustFront.CarriedAlong);

    public static int Blows(WeatherCells.Systems systems, Vector2 eye, Vector2 shift, Vector4[] at, Vector4[] way, Vector4[] force)
    {
        int found = 0;
        for (int i = 0; i < systems.blowCount; i++)
        {
            ref readonly var b = ref systems.blows[i];
            float away = (b.at - eye).magnitude - b.radius - b.lead;
            if (away >= SeenWithin || b.gale <= 0f) continue;
            int k = found;
            while (k > 0 && Away(at[k - 1], eye - shift) > away) k--;
            if (k >= Most) continue;
            found = Mathf.Min(found + 1, Most);
            for (int j = found - 1; j > k; j--) (at[j], way[j], force[j]) = (at[j - 1], way[j - 1], force[j - 1]);
            at[k] = new Vector4(b.at.x - shift.x, b.at.y - shift.y, b.radius, b.lead);
            way[k] = new Vector4(b.way.x, b.way.y, b.moves, WeatherHere.StormSeaWind(b.size));
            force[k] = new Vector4(b.gale, Mathf.Min(b.ran, 1e6f), 0f, 0f);
        }
        for (int k = found; k < Most; k++) at[k] = way[k] = force[k] = Vector4.zero;
        return found;
    }

    static float Away(Vector4 at, Vector2 eye) => (new Vector2(at.x, at.y) - eye).magnitude - at.z - at.w;

    public static bool Shows(bool switched, Vector4[] storms, int count, int blows, Vector2 eye)
    {
        if (!switched) return false;
        if (blows > 0) return true;
        for (int k = 0; k < count; k++)
            if (storms[k].w > ShadesFrom && (new Vector2(storms[k].x, storms[k].y) - eye).magnitude - storms[k].z < SeenWithin) return true;
        return false;
    }
}
