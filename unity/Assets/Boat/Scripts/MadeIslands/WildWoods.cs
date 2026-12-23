using System.Collections.Generic;
using UnityEngine;

// Who lives in a made island's wild wood (K44): the island maker knows no animal, so whoever makes them (the dinosaurs, Dinosaurs.cs) hands in how one is settled on an island's shape and its rocks; the planting asks it by PlantedIsland.wild.
public static class WildWoods
{
    public delegate IWildWood Settling(int worldSeed, Vector2 centre, IslandShape shape, List<Vector3> solids, System.Func<Vector2, bool> gone);

    public static Settling Settles;
}
