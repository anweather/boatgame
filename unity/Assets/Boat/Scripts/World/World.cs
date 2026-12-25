using UnityEngine;

// The world's size and its wrap (W02): 40 of the islands' squares around (240 km), east to west, so sailing east past the seam brings you back from the west; 20 squares (120 km) from the southern edge to the northern, which are only named here (W03, W04). The seam runs along a squares' edge 117 km east of the home island's square, so the home island is near the middle, far from it; home's place (HomeCentre, C153), the fixed point the weather, the storms, the fog, the chart, the home lane and the island maker's great sites read, apart from the home island's middle, which the islands' plan sets to it today. A scene may stand shifted from the world (F38): By is the world's place of the scene's origin, set once as such a scene loads (the city's own scene, round its city, so nothing near the eye holds a number of 100 km); Of gives the world's place of a scene's place, which every lookup fixed by the world's place asks with, and InScene a world's place in the scene.
public static class World
{
    public const int SquaresAround = 40, SquaresNorthSouth = 20;
    public const float Square = 6000f;
    public const float Around = SquaresAround * Square, NorthSouth = SquaresNorthSouth * Square, Half = Around * 0.5f;
    public const float West = -20.5f * Square, East = West + Around;
    public const float South = -10.5f * Square, North = South + NorthSouth;
    public const float SeamBand = 20000f;
    public static readonly Vector2 HomeCentre = new Vector2(0f, 300f);

    public static Vector2 By { get; private set; }

    public static void ShiftTo(Vector2 by) => By = by;

    public static Vector2 Of(Vector2 scene) => new Vector2(scene.x + By.x, scene.y + By.y);

    public static Vector3 Of(Vector3 scene) => new Vector3(scene.x + By.x, scene.y, scene.z + By.y);

    public static Vector2 InScene(Vector2 world) => new Vector2(world.x - By.x, world.y - By.y);

    public static Vector3 InScene(Vector3 world) => new Vector3(world.x - By.x, world.y, world.z - By.y);

    public static float Wrap(float x)
    {
        if (x >= West && x < East) return x;
        x -= Around * Mathf.Floor((x - West) / Around);
        return x >= East ? x - Around : x < West ? x + Around : x;
    }

    public static double Wrap(double x)
    {
        if (x >= West && x < East) return x;
        x -= Around * System.Math.Floor((x - West) / Around);
        return x >= East ? x - Around : x < West ? x + Around : x;
    }

    public static Vector2 Wrap(Vector2 at) => new Vector2(Wrap(at.x), at.y);

    public static float Rounds(float x) => x >= West && x < East ? 0f : Mathf.Floor((x - West) / Around);

    public static float Toward(float from, float to)
    {
        float d = to - from;
        if (d >= -Half && d < Half) return d;
        return d - Around * Mathf.Floor((d + Half) / Around);
    }

    public static float Near(float x, float to)
    {
        float d = x - to;
        if (d >= -Half && d < Half) return x;
        return x - Around * Mathf.Floor((d + Half) / Around);
    }

    public static Vector2 Near(Vector2 at, Vector2 to) => new Vector2(Near(at.x, to.x), at.y);

    public static Vector2 Offset(Vector2 from, Vector2 to) => new Vector2(Toward(from.x, to.x), to.y - from.y);

    public static float Distance(Vector2 a, Vector2 b) => Offset(a, b).magnitude;

    public static int CellsAround(float size) => Mathf.Max(1, Mathf.RoundToInt(Around / size));

    public static float Fit(float size) => Around / CellsAround(size);

    public static long Column(long i, int around) => ((i % around) + around) % around;

    public static long Column(long i, double offset, double size, int around)
    {
        double first = West / size;
        long rounds = (long)System.Math.Floor((i + offset - first) / around);
        return i - rounds * around;
    }

    public static long Rounds(long i, double offset, double size, int around) => (i - Column(i, offset, size, around)) / around;
}
