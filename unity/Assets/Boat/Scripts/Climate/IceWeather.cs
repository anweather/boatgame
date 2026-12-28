using UnityEngine;

// What the air and the sea are to a piece of ice (W24, D57): where it is, home's hour, the ground it lies on, the cloud over it and its height; from them the wear of its faces by the melt rule (IceMelt), now or some game days later at the same place.
public readonly struct IceWeather
{
    public readonly Vector2 Place;
    public readonly float HomeHour, Cloud, Height;
    public readonly Warmth.Ground Ground;

    public IceWeather(Vector2 place, float homeHour, float cloud = 0f, Warmth.Ground ground = Warmth.Ground.Sea, float height = 0f)
    {
        Place = place;
        HomeHour = homeHour;
        Cloud = cloud;
        Ground = ground;
        Height = height;
    }

    public IceWeather Later(double gameDays) => new IceWeather(Place, Mathf.Repeat(HomeHour + (float)(gameDays * Warmth.HoursADay), Warmth.HoursADay), Cloud, Ground, Height);

    public float FaceWear(IceBody body) => IceMelt.FaceWearAt(body, Place, HomeHour, Ground, Cloud, height: Height);
}
