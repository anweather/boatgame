using UnityEngine;

// The one place the scene's sky is found (R27): Handed is given to everything that uses the sky, and answers for whichever sky the scene has now, or the sky's defaults while it has none; what only a drawn sky can answer (the weather here and at a place, the first breeze, the hour at a time, the storm at a place) throws, naming it, while there is none (R31). The lint fails Sky.Instance anywhere else.
public sealed class SkyInScene : ISky
{
    public static readonly ISky Handed = new SkyInScene();

    SkyInScene() { }

    static Sky Now => Sky.Instance;
    static Sky Drawn => Sky.Instance is { } sky ? sky : throw new System.InvalidOperationException("SkyInScene.Handed is asked what only a drawn sky answers, and the scene has no sky");

    public Sky InScene => Now != null ? Now : null;
    public bool Here => Now != null;
    public int Seed => Here ? Now.seed : Sky.DefaultSeed;
    public float Hour => Here ? Now.HourHere : 0f;
    public float HourShift => Here ? Now.HourShift : 0f;
    public float NightShift => Here ? Now.NightShift : 0f;
    public float Latitude => Here ? Now.Latitude : Sky.DefaultLatitude;
    public float CloudBase => Here ? Now.cloudBase : Sky.DefaultCloudBase;
    public bool DrivesSea => Here && Now.driveSea;
    public Vector2 PlaceHere => Here ? Now.PlaceHere : Vector2.zero;
    public Vector2 BreezeToward => Here ? Now.breezeToward : Vector2.zero;
    public double GustStrikes => Here ? Now.gustStrikes : double.NaN;
    public float GustComing => Here ? Now.GustComing : 0f;
    public bool HasStorms => Here && Now.HasStorms;
    public float SunThroughHere => Here ? Now.SunThroughHere : 1f;
    public WeatherCells.Local WeatherHere => Drawn.Here;
    public WeatherHere.FirstBreeze FirstBreezeNow => Drawn.FirstBreezeNow;
    public float HourAt(double world) => Drawn.HourAt(world);
    public float HourAt(double world, Vector2 place) => Drawn.HourAt(world, place);
    public float StormAt(Vector2 xz) => Drawn.StormAt(xz);
    public WeatherCells.Local WeatherAt(Vector2 xz) => Drawn.WeatherAt(xz);
    public void ShiftHour(float by)
    {
        if (Here) Now.ShiftHour(by);
    }
}
