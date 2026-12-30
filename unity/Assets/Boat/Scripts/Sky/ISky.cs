using UnityEngine;

// The sky's face on what uses it (R27): the world's seed, the hour where the eye is, home's hour at a time and the hour at a place (W21: an hour later for every 10 km east), how far it was moved, and with the night that waited (NightWaits) for what goes by the sun and not by the weather's plans, the latitude where the eye is, the weather here and at a place, the storms, the first breeze, the gusts. A thing that uses the sky is handed one at start (SkyInScene.Handed, or a made sky in a test), never finds it by itself; InScene is the drawn sky behind it when there is one, for what sets it or needs more than the face.
public interface ISky
{
    bool Here { get; }
    Sky InScene { get; }
    int Seed { get; }
    float Hour { get; }
    float HourShift { get; }
    float NightShift { get; }
    float Latitude { get; }
    float CloudBase { get; }
    bool DrivesSea { get; }
    Vector2 PlaceHere { get; }
    Vector2 BreezeToward { get; }
    double GustStrikes { get; }
    float GustComing { get; }
    bool HasStorms { get; }
    float SunThroughHere { get; }
    WeatherCells.Local WeatherHere { get; }
    WeatherHere.FirstBreeze FirstBreezeNow { get; }
    float HourAt(double world);
    float HourAt(double world, Vector2 place);
    float StormAt(Vector2 xz);
    WeatherCells.Local WeatherAt(Vector2 xz);
    void ShiftHour(float by);
}
