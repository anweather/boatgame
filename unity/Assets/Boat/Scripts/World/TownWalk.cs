using UnityEngine;

// Where one walks as in a town: close walls, doors, stairs one over another and ceilings, on which the open land's feet would climb through a floor. Who lays such a town says where it is (CapTownInWorld), and the sailor's feet ask (SailorTown); with a town's hands on (-town-hands) it says its ladders too, a list near a place (LaddersNear).
public static class TownWalk
{
    public static System.Func<Vector3, bool> Here;

    public static System.Func<Vector3, float> Ground;

    public static System.Func<Vector3, System.Collections.Generic.IReadOnlyList<ClimbLine>> Ladders;

    public static System.Collections.Generic.IReadOnlyList<ClimbLine> LaddersNear(Vector3 place) => Ladders?.Invoke(place) ?? System.Array.Empty<ClimbLine>();

    public static bool At(Vector3 place) => Here != null && Here(place);

    public static float GroundOr(Vector3 place, float elsewhere) => Ground != null && At(place) ? Ground(place) : elsewhere;
}
