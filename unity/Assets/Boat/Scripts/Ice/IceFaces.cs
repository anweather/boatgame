using System.Collections.Generic;
using UnityEngine;

// The ice's faces on the sea and the weather under it (R38, as FarFaces before it): the weather's clock the ice wall's mist comes and goes by (WeatherClock, the game's pace; the world's clock while unfilled), the sea's wave height its mirror lies on (SeaHeight), the sea's surface the near drifting ice rides (Surface; none while unfilled, and the ice then rides still water), and the water a ring wave adds to the sea at many places at once, false when none is about (AddedWater, W27: the brash rides a calving's ring past the eye's own reach), and where each hull this machine floats lies (HullsRunHere, #1380: the ice is made solid round each, IceSolidNear, not round the camera alone). The game fills them once its assemblies load, before any scene (Play/SeaFacesFilled); each play session begins unfilled, the broken ice cleared (R31).
public static class IceFaces
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        WeatherClock = null;
        SeaHeight = null;
        Surface = null;
        AddedWater = null;
        HullsRunHere = null;
        IceBreaks.Clear();
    }

    public static System.Func<double> WeatherClock { get; set; }

    public static System.Func<float> SeaHeight { get; set; }

    public static System.Func<IWaterSurface> Surface { get; set; }

    public static System.Func<Vector3[], int, float[], Vector3[], bool> AddedWater { get; set; }

    public static System.Action<List<Vector2>> HullsRunHere { get; set; }

    public static double WeatherNow => WeatherClock?.Invoke() ?? GameClock.World;
}
