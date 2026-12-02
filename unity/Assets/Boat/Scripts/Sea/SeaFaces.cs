using System.Collections.Generic;
using UnityEngine;

// The sea's faces on the game above it (R19, as the city's CityFaces): the hulls that stir the water and throw spray, the crew who swim in it and whose eyes go under it, and the islands whose seed bends the swell and whose beds the surf breaks on. The game fills them before the first scene loads (Play/SeaFacesFilled); the sea names nothing of the game.
public static class SeaFaces
{
    public static ISeaHulls Hulls { get; set; }
    public static ISeaCrew Crew { get; set; }
    public static ISeaIslands Islands { get; set; }

    static readonly List<ISeaHull> NoHulls = new();
    static readonly List<ISwimmer> NoSwimmers = new();

    public static IReadOnlyList<ISeaHull> HullsHere => Hulls != null ? Hulls.All : NoHulls;
    public static IReadOnlyList<ISwimmer> SwimmersHere => Crew != null ? Crew.All : NoSwimmers;
    public static ISwimmer Mine => Crew?.Mine;
    public static bool DrawsFromBehind(Camera camera) => Crew != null && Crew.DrawsFromBehind(camera);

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
