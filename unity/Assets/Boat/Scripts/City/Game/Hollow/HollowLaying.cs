using UnityEngine;

// The hollow's own numbers in play (-hollow): where on the world it stands for whoever asks for it by its switch (the greatest sleeping hill's hall with -sleeping-hill, HillsHanded; else a place in the open sea 31 km north of home, where the noon sun stands as low as its Light needs), how high its lake lies over the sea there, how far each fineness of its rock and its town is drawn from, how its lamps burn by the hour, the beam through its one hole, and where one begins.
public static class HollowLaying
{
    public const float RockNearTo = 78f, NearTo = 66f, SmallTo = 34f, FarTo = 1200f, WadesTo = 0.9f, ShadesTo = 45f;

    static readonly Vector3 Alone = new(3300f, 60f, 31300f);
    public static readonly Vector3 Begins = new(-120.6f, 30f, -87f);

    public static Vector3 Middle => HillsHanded.CityStands ?? Alone;

    public const float BeginsYaw = 8f, Reach = 260f;

    static readonly float[] Minutes = { -17f, -17f / 3f, 17f / 3f, 17f };

    public static SunBeam Beam => new(HollowSun.Mouth, HollowSun.MouthRadius, System.Array.ConvertAll(Minutes, t => HollowSun.Toward(t)));

    public const float LidsDown = 0.45f, InTheLight = 0.7f;

    public static float Burn(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        float night = Mathf.Max(Mathf.Clamp01((hour - 21.5f) / 1.5f), Mathf.Clamp01((6.5f - hour) / 1.5f)), noon = Mathf.Clamp01((0.45f - Mathf.Abs(hour - 12f)) / 0.12f);
        return Mathf.Min(Mathf.Lerp(1f, LidsDown, night), Mathf.Lerp(1f, InTheLight, noon));
    }

    public static PlaceHour FolkAt(float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return Mathf.Abs(hour - 12f) < 0.6f ? PlaceHour.Noon : hour < 12f && hour > 4f ? PlaceHour.Dawn : PlaceHour.Dusk;
    }
}
