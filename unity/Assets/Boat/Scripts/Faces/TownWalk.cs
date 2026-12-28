using UnityEngine;

// Where one walks as in a town: close walls, doors, stairs one over another and ceilings, on which the open land's feet would climb through a floor. Who lays such a town says where it is (CapTownInWorld), and the sailor's feet ask (SailorTown); with a town's hands on (-town-hands) it says its ladders too, a list near a place (LaddersNear), and where one sits and lies (Rests).
public static class TownWalk
{
    public static System.Func<Vector3, bool> Here;

    public static System.Func<Vector3, float> Ground;

    public static System.Func<Vector3, System.Collections.Generic.IReadOnlyList<ClimbLine>> Ladders;

    public static System.Collections.Generic.IReadOnlyList<ClimbLine> LaddersNear(Vector3 place)
    {
        if (Ladders == null) return System.Array.Empty<ClimbLine>();
        foreach (var said in Ladders.GetInvocationList())
            if (((System.Func<Vector3, System.Collections.Generic.IReadOnlyList<ClimbLine>>)said)(place) is { Count: > 0 } near) return near;
        return System.Array.Empty<ClimbLine>();
    }

    public readonly struct Rest
    {
        public readonly Vector3 at;
        public readonly float facing;
        public readonly bool lying;
        public readonly int takes;

        public Rest(Vector3 at, float facing, bool lying, int takes)
        {
            this.at = at;
            this.facing = facing;
            this.lying = lying;
            this.takes = takes;
        }
    }

    public static System.Func<Vector3, System.Collections.Generic.IReadOnlyList<Rest>> Rests;

    public static bool At(Vector3 place) => Here != null && Here(place);

    public static float GroundOr(Vector3 place, float elsewhere) => Ground != null && At(place) ? Ground(place) : elsewhere;
}
