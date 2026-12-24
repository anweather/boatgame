// How deep the sun's light reaches under each place of the sea's face over the city under the sea: a line sent down the way the water bends the sun, from every half metre of the face, to the first rock or house it meets. The mean and the mean square of a few neighbours are kept, so that one soft look says how much of the sun a place in the water has: the beams through the grotto's roof, and the pools they make on its floor. Worked out off the main thread, again when the sun has moved a little.
using UnityEngine;

public sealed class DeepSunReach
{
    public const float Cell = 0.5f, Whole = 80f, Bends = 1.333f, Moves = 0.012f, Spread = 0.25f;
    public const int Wide = 600, Long = 368;
    public static readonly Vector2 Lo = new(-158f, -92f);

    readonly float[] met = new float[Wide * Long];
    public readonly float[] told = new float[Wide * Long * 2];

    public Vector3 Way { get; private set; }

    public Vector2 Slope => new(Way.x / Way.y, Way.z / Way.y);

    public static Vector3 Bent(Vector3 toSun)
    {
        float x = toSun.x / Bends, z = toSun.z / Bends;
        return new Vector3(x, Mathf.Sqrt(Mathf.Max(0f, 1f - x * x - z * z)), z);
    }

    public bool Holds(Vector3 way) => Way != Vector3.zero && (way - Way).sqrMagnitude < Moves * Moves;

    public static Vector2 Over(Vector3 p, Vector2 slope) => new(p.x - slope.x * p.y, p.z - slope.y * p.y);

    public DeepSunReach Works(DeepSolid solid, Vector3 way)
    {
        Way = way;
        LowWork.For(0, Long, z => Row(solid, z));
        LowWork.For(0, Long, Evens);
        return this;
    }

    void Row(DeepSolid solid, int z)
    {
        for (int x = 0; x < Wide; x++) met[z * Wide + x] = Reach(solid, new Vector3(Lo.x + (x + 0.5f) * Cell, 0f, Lo.y + (z + 0.5f) * Cell), Way);
    }

    static float Reach(DeepSolid solid, Vector3 face, Vector3 way)
    {
        float whole = Whole / way.y, t = solid.RockAlong(face, -way, 0f, whole);
        for (int i = 0; i < solid.homes.Length; i++) t = solid.HouseAlong(i, face, -way, t);
        return t * way.y;
    }

    void Evens(int z)
    {
        for (int x = 0; x < Wide; x++)
        {
            float mean = 0f, square = 0f;
            for (int c = 0; c < 9; c++)
            {
                int i = Mathf.Clamp(x + c % 3 - 1, 0, Wide - 1), j = Mathf.Clamp(z + c / 3 - 1, 0, Long - 1);
                float by = (c % 3 == 1 ? 0.5f : 0.25f) * (c / 3 == 1 ? 0.5f : 0.25f), d = met[j * Wide + i] / Whole;
                mean += d * by;
                square += d * d * by;
            }
            told[(z * Wide + x) * 2] = mean;
            told[(z * Wide + x) * 2 + 1] = square;
        }
    }

    public float Lit(Vector3 p)
    {
        var q = (Over(p, Slope) - Lo) / Cell;
        int x = Mathf.FloorToInt(q.x), z = Mathf.FloorToInt(q.y);
        if (x < 0 || z < 0 || x >= Wide || z >= Long) return 1f;
        float mean = told[(z * Wide + x) * 2], past = -p.y / Whole - mean;
        if (past <= 0f) return 1f;
        float apart = Mathf.Max(told[(z * Wide + x) * 2 + 1] - mean * mean, Spread / (Whole * Whole));
        return Mathf.Clamp01((apart / (apart + past * past) - 0.25f) / 0.75f);
    }
}
