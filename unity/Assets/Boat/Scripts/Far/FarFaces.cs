using UnityEngine;

// The far view's faces on what is above it (R19): the islands' seed the far shapes are made for and whether an island is shown near, where its far shape hands over, the weather's clock the ice wall's mist comes and goes by (WeatherClock, the game's pace; the world's clock while unfilled), the sea's surface the drifting ice rides (Surface; none while unfilled, and the ice then rides still water), the water a ring wave adds to the sea at many places at once, false when none is about (AddedWater, W27: the brash rides a calving's ring past the eye's own reach), and the water over the eye, which the sea hands in itself (Underwater) so the air written is the water's when the eye is under it. The game fills the islands' once its assemblies load, before any scene (Play/SeaFacesFilled); each play session begins unfilled (R31). The islands read unfilled throw; no water over the eye (null) is the dry eye's real answer. The far view names nothing above itself.
public static class FarFaces
{
    static IFarIslands islands;

    public static bool Filled => islands != null;

    public static void Fill(IFarIslands islands) => FarFaces.islands = islands ?? throw new System.ArgumentNullException(nameof(islands));

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        islands = null;
        Water = null;
        WeatherClock = null;
        SeaHeight = null;
        Surface = null;
        AddedWater = null;
        IceBreaks.Clear();
    }

    public static IFarIslands Islands => islands ?? throw new System.InvalidOperationException("FarFaces.Islands is read before the game filled it (Play/SeaFacesFilled.Fill); a test that reset the faces fills them again");
    public static IEyeInWater Water { get; set; }

    public static System.Func<double> WeatherClock { get; set; }

    public static System.Func<float> SeaHeight { get; set; }

    public static System.Func<IWaterSurface> Surface { get; set; }

    public static System.Func<Vector3[], int, float[], Vector3[], bool> AddedWater { get; set; }

    public static double WeatherNow => WeatherClock?.Invoke() ?? GameClock.World;
}

public interface IFarIslands
{
    bool Here { get; }
    int Seed { get; }
    bool ShowsNear(IslandPlan plan);
}

public interface IEyeInWater
{
    bool Showing { get; }
    UnityEngine.Color Level { get; }
    float Density { get; }
}
