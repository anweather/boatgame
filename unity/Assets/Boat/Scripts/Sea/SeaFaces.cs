using System.Collections.Generic;
using UnityEngine;

// The sea's faces on the game above it (R19, as the city's CityFaces): the hulls that stir the water and throw spray, the crew who swim in it and whose eyes go under it, and the islands whose seed bends the swell and whose beds the surf breaks on. The game fills them once its assemblies load, before any scene (Play/SeaFacesFilled); each play session begins unfilled (R31). Unfilled, no hulls and no swimmers is a real sea, but the islands are loud: read unfilled they throw. The sea names nothing of the game.
public static class SeaFaces
{
    static ISeaHulls hulls;
    static ISeaCrew crew;
    static ISeaIslands islands;

    public static bool Filled { get; private set; }

    public static void Fill(ISeaHulls hulls, ISeaCrew crew, ISeaIslands islands)
    {
        SeaFaces.hulls = hulls ?? throw new System.ArgumentNullException(nameof(hulls));
        SeaFaces.crew = crew ?? throw new System.ArgumentNullException(nameof(crew));
        SeaFaces.islands = islands ?? throw new System.ArgumentNullException(nameof(islands));
        Filled = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        hulls = null;
        crew = null;
        islands = null;
        Filled = false;
    }

    public static ISeaIslands Islands => islands ?? throw Unfilled("Islands");

    static readonly List<ISeaHull> NoHulls = new();
    static readonly List<ISwimmer> NoSwimmers = new();

    public static IReadOnlyList<ISeaHull> HullsHere => hulls != null ? hulls.All : NoHulls;
    public static IReadOnlyList<ISwimmer> SwimmersHere => crew != null ? crew.All : NoSwimmers;
    public static ISwimmer Mine => crew?.Mine;
    public static bool DrawsFromBehind(Camera camera) => crew != null && crew.DrawsFromBehind(camera);

    static System.InvalidOperationException Unfilled(string face) =>
        new($"SeaFaces.{face} is read before the game filled it (Play/SeaFacesFilled.Fill); a test that reset the faces fills them again");

    public static bool Gone(object one) => one == null || (one is Object thing && thing == null);
}

public interface ISeaHull
{
    bool isActiveAndEnabled { get; }
    Transform transform { get; }
    Mesh Shape { get; }
    float Slam { get; }
    bool IsBoat { get; }
    float Thrust { get; }
}

public interface ISwimmer
{
    bool isActiveAndEnabled { get; }
    Transform transform { get; }
    float Under { get; }
    bool Aboard { get; }
    Vector3 CarriedBy { get; }
}

public interface ISeaHulls
{
    IReadOnlyList<ISeaHull> All { get; }
}

public interface ISeaCrew
{
    ISwimmer Mine { get; }
    IReadOnlyList<ISwimmer> All { get; }
    bool DrawsFromBehind(Camera camera);
}

public interface ISeaIslands
{
    bool Here { get; }
    int Seed { get; }
    SurfBed BedAt(Vector2 at);
}
