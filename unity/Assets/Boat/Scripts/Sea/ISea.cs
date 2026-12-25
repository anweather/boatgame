using UnityEngine;

// The sea's faces on what uses it (R27): the level and the height of the water at a place, the wind over it, and the whole sea a hull floats on. A thing that uses the sea is handed one at start (SeaInScene.Handed, or a made sea in a test), never finds it by itself; A sea a hull floats on in play answers the water, its breaking crests and the steady current, all three (IHullSea). InScene is the drawn sea behind it when there is one, for what needs more than the faces.
public interface ISeaLevel
{
    bool Here { get; }
    float Level { get; }
    float HeightAt(Vector3 at);
}

public interface ISeaWind
{
    SeaWeather Weather { get; }
    Vector3 WindAt(Vector3 at);
    float Gust(Vector3 at);
}

public interface IHullSea : IWaterSurface, ISteadyWater, IBreakingWater { }

public interface ISea : ISeaLevel, ISeaWind, IHullSea
{
    int Seed { get; }
    (float height, Vector3 velocity) Sample(Vector3 at);
    Sea InScene { get; }
}
