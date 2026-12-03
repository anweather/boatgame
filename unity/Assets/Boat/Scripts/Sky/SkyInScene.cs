using UnityEngine;

// The one place the scene's sky is found (R27): Handed is given to everything that uses the sky, and answers for whichever sky the scene has now. The lint fails Sky.Instance anywhere else.
public sealed class SkyInScene : ISky
{
    public static readonly ISky Handed = new SkyInScene();

    SkyInScene() { }

    static Sky Now => Sky.Instance;

    public Sky InScene => Now != null ? Now : null;
    public bool Here => Now != null;
    public int Seed => Here ? Now.seed : Sky.DefaultSeed;
    public float Hour => Here ? Now.hour : 0f;
    public float HourShift => Here ? Now.HourShift : 0f;
    public float Latitude => Here ? Now.latitude : Sky.DefaultLatitude;
    public float CloudBase => Here ? Now.cloudBase : Sky.DefaultCloudBase;
    public bool DrivesSea => Here && Now.driveSea;
    public Vector2 PlaceHere => Here ? Now.PlaceHere : Vector2.zero;
    public Vector2 BreezeToward => Here ? Now.breezeToward : Vector2.zero;
    public double GustStrikes => Here ? Now.gustStrikes : double.NaN;
    public float GustComing => Here ? Now.GustComing : 0f;
    public bool HasStorms => Here && Now.HasStorms;
    public float SunThroughHere => Here ? Now.SunThroughHere : 1f;
    public WeatherCells.Local WeatherHere => Now.Here;
    public WeatherHere.FirstBreeze FirstBreezeNow => Now.FirstBreezeNow;
    public float HourAt(double world) => Now.HourAt(world);
    public float StormAt(Vector2 xz) => Now.StormAt(xz);
    public WeatherCells.Local WeatherAt(Vector2 xz) => Now.WeatherAt(xz);
    public void ShiftHour(float by)
    {
        if (Here) Now.ShiftHour(by);
    }
}
