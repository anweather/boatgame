using System.Collections.Generic;
using UnityEngine;

// The faces the city's scene stands on (T114, the user: "built and tested independently"): the little of the game the city needs, as four small interfaces the game fills at its start (City/Game/CityFacesFilled), so the city's scene (Boat.CityScene) names none of the game's classes and a change in it recompiles only the city: the sea's level (ICitySea); the islands as the city asks them (ICityIslands: only the city's island, made by the island maker on the city's seed, its plan once made, its ground's height and shape, whether it is raised); the player (ICityCrew: stood at a place facing a way, or aboard the raft); the boats (ICityBoats: the raft laid at a place, the boats the scene has no use for left out, which hulls step); the city's night (ICityNights, C111: its night's look and its people's day's hours, by its theme); the people (ICityPeople, C57: the city's crowd made on a worker from its plan and island, and each frame the nearest of them as CityFigures, the same on every machine from the seed and the game's time; End lets a city's crowd go when the city is let go, C68). Each is null until the game fills it; a scene laid without the game (the workbench) never asks.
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
    (Color worn, Color lush) Ground { get; }
    int Key { get; }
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

public enum CityPose
{
    Walking,
    Carrying,
    Standing,
    AtWork,
    Sitting,
    Playing,
    Buying,
    Keeping,
    Crafting,
}

public enum CityAge
{
    Child,
    Grown,
    Old,
}

public struct CityFigure
{
    public int who;
    public Vector2 at, heading;
    public float pace, tall, broad, phase, up;
    public CityPose pose;
    public CityAge age;
    public string thing, trade;
    public bool poor;
    public int skin, cloth;
    public bool onBench, cramped;
    public bool under, dashes, covers;
}

public interface ICityPeople
{
    void Prepare(CityPlan plan, int seed, int key, IReadOnlyList<(Vector2 at, Vector2 facing)> stalls = null, IReadOnlyList<(Vector2 building, Vector2 at, Vector2 front, float width, float depth)> floors = null, IslandShape island = null, Vector2 islandAt = default, SquaresKnown squares = null);
    void End();
    bool Ready { get; }
    string Said { get; }
    int Seen(Vector2 eye, float reach, int most, List<CityFigure> into);
    bool Of(int who, double world, out CityFigure figure);
    double World { get; }
    float Hour { get; }
    int Day { get; }
    (float rain, float wind, float degrees) Weather { get; }
    Vector2 Wind { get; }
    void Covers(System.Func<IReadOnlyList<(Vector2 at, Vector2 facing)>, RainFound> found);
    RainFound Rained(out double from, out double until);
    IEnumerable<List<CityFigure>> StandingThrough(int day);
}

public interface ICityNights
{
    CityNight Of(CityTheme theme);
}

public static class CityFaces
{
    public static ICitySea Sea;
    public static ICityIslands Islands;
    public static ICityCrew Crew;
    public static ICityBoats Boats;
    public static ICityPeople People;
    public static ICityNights Nights;

    public static float SeaLevel => Sea != null ? Sea.Level : 0f;
    public static float Hour => People != null ? People.Hour : 12f;
}
