using UnityEngine;

// Which rock is asked: the stand-in (DarkWay), or, built with -p:Way=<a clone of feature/hollow-way-in>, the way in as it is drawn (HollowWayIn), its water known by its own pools and rills, its crawls and floors as clay.
public static class Rock
{
#if WAYIN
    const float Sure = 0.7f;
    static readonly PassageRock drawn = new(HollowWayIn.Make());

    public static float Hollow(float x, float y, float z) => Sure * drawn.Air(x, y, z);

    public static int Wall(float x, float y, float z, float up)
    {
        if (x < -14f) return CaveWalls.Open;
        if (y < drawn.WaterAt(x, y, z) + 0.05f) return CaveWalls.Water;
        string place = drawn.PlaceAt(x, y, z);
        if (place == "the crawl" || place == "the way round") return CaveWalls.Clay;
        if (x > 313f) return CaveWalls.Broken;
        return up > 0.6f && place != "the canyon" ? CaveWalls.Dry : CaveWalls.Wet;
    }
#else
    public static float Hollow(float x, float y, float z) => DarkWay.Hollow(x, y, z);

    public static int Wall(float x, float y, float z, float up) => DarkWay.Wall(x, y, z, up);
#endif
}
