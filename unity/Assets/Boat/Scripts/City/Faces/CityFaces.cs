using UnityEngine;

// The faces the city's scene stands on (T114, the user: "built and tested independently"): the little of the game the city needs, as four small interfaces the game fills at its start (City/Game/CityFacesFilled), so the city's scene (Boat.CityScene) names none of the game's classes and a change in it recompiles only the city: the sea's level (ICitySea); the islands as the city asks them (ICityIslands: only the city's island, made by the island maker on the city's seed, its plan once made, its ground's height and shape, whether it is raised); the player (ICityCrew: stood at a place facing a way, or aboard the raft); the boats (ICityBoats: the raft laid at a place, the boats the scene has no use for left out, which hulls step). Each is null until the game fills it; a scene laid without the game (the workbench) never asks.
public interface ICitySea
{
    float Level { get; }
}

public interface ICityIslands
{
    bool Begin(int seed, string theme, out Vector2 centre, out float reach);
    void End();
    CityPlan PlanOf();
    bool Made { get; }
    bool Raised { get; }
    float Height(Vector2 world);
    IslandShape Shape { get; }
}

public interface ICityCrew
{
    void Stand(Vector3 feet, float yaw);
    void Aboard();
}

public interface ICityBoats
{
    void LayRaft(Vector3 at, Quaternion turn);
    string LeaveOut();
    string Stepping();
}

public static class CityFaces
{
    public static ICitySea Sea;
    public static ICityIslands Islands;
    public static ICityCrew Crew;
    public static ICityBoats Boats;

    public static float SeaLevel => Sea != null ? Sea.Level : 0f;
}
