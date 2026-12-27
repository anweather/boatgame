using System.Collections.Generic;
using UnityEngine;

// A city's street: its kind, its rank, the way it is laid on and its name; and a stair of steps where one is too steep to walk.
public enum CityStreetKind
{
    Main,
    Street,
    Lane,
    Stair,
    Dike,
    Spine,
    Rib,
    Girth,
    Walkway,
    Bridge,
    Gallery,
    Terrace,
}

public sealed class CityStreet
{
    public readonly List<(Vector2 from, Vector2 to, List<Vector2> line)> aside = new();
    public string name;
    public CityStreetKind kind;
    public RoadRank rank;
    public Way way;
    public bool cut, island, borrowed, level, main;
    public StreetFloor floor;

    public float Length => way.Length;
}

public sealed class CityStair
{
    public CityStreet street;
    public Vector3 top, foot;
    public Vector3? carriedFrom;
    public CityArea square;
    public TerraceFlights.Way laid;
}
