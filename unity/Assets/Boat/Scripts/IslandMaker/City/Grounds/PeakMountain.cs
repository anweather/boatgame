using UnityEngine;

// The mountain under the city above the clouds as the ground of its isle in play (-town peak-hanging): what fills the rock from inside where PeakRock is not skinned, its back, its crest and its east ridge, and the slopes from the foot of the rock face, over a thousand metres under the town, down to the sea. A height map, so it stays inside the rock wherever the rock is seen (PeakMountainTests). A stand-in for a mountain somebody has looked at: nobody has drawn its lower half.
public sealed class PeakMountain : ITestGround
{
    public const float Sea = -2225f, Shoulder = 1450f, Reaches = 950f, SeaBed = 28f, Behind = 54f, Inside = 26f, Falls = 2f, EastFrom = 330f, EastOver = 90f;
    static readonly Vector2 Middle = new(150f, 230f);

    static readonly TestPalette Colours = new(new Color(0.4f, 0.42f, 0.26f), new Color(0.6f, 0.54f, 0.36f), new Color(0.7f, 0.63f, 0.48f), new Color(0.52f, 0.47f, 0.38f), new Color(0.44f, 0.4f, 0.33f), new Color(0.46f, 0.43f, 0.37f), new Color(0.26f, 0.27f, 0.25f), new Color(0.4f, 0.38f, 0.34f), new Color(0.8f, 0.77f, 0.7f), new Color(0.5f, 0.47f, 0.42f));

    public const float SeenFor = 1100f;

    public static Vector2 Axis => Middle - Vector2.one * 110f;

    public static float OverTheSea(Vector2 fromAxis) => Whole.Height(fromAxis.x + Middle.x, fromAxis.y + Middle.y) - Sea;

    static readonly PeakMountain Whole = new();

    public string Key => PeakHanging.Key;
    public float Size => 220f;
    public float Water => Sea;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestPalette Palette => Colours;
    public bool WholeIsle => true;

    static float Ridged(float x, float z, float wide, int salt) => 1f - Mathf.Abs(PeakRock.Noise(x / wide, 0f, z / wide, salt));

    static float Slopes(float x, float z)
    {
        float off = (new Vector2(x, z) - Middle).magnitude, by = Mathf.Atan2(z - Middle.y, x - Middle.x);
        float reach = Reaches * (0.9f + 0.1f * PeakRock.Noise(Mathf.Cos(by) * 1.7f, 0f, Mathf.Sin(by) * 1.7f, 141)), left = 1f - off / reach;
        if (left <= 0f) return Mathf.Max(-SeaBed, left * reach * 0.6f);
        float worn = 0.24f * (1f - Ridged(x, z, 210f, 142)) + 0.08f * (1f - Ridged(x, z, 70f, 143));
        return Shoulder * left * (1f - worn * Mathf.Clamp01(4f * left) * Mathf.Clamp01(3f * (1f - left)));
    }

    static float Leaning(float over) => over <= 16.5f ? 40f + over / 0.3f : 95f + (over - 16.5f) / 0.65f;

    static float Crest(float x, float z)
    {
        float front = z - PeakRock.Face(x) - Inside, west = (x - PeakRock.WestAt - Inside) / 0.9f;
        float top = Mathf.Min(Leaning(front), Leaning(west));
        top = Mathf.Min(top, Mathf.Min((320f - z - 0.45f * Mathf.Max(0f, x - 190f)) / 0.6f, (385f - x) / 0.4f));
        top = top < 0f ? top * Falls : top;
        return top - 14f * (1f - Ridged(x, z, 60f, 144));
    }

    public float Height(float x, float z)
    {
        float slopes = Sea + Slopes(x, z), behind = z - PeakRock.Face(x) - Behind, beside = x - PeakRock.WestAt - Behind;
        float east = Mathf.SmoothStep(0f, 1f, (x - EastFrom) / EastOver), steep = Mathf.Lerp(400f, 1.5f, east);
        float up = slopes + steep * Mathf.Max(0f, Mathf.Min(behind, beside));
        return Mathf.Max(slopes, Mathf.Min(up, Crest(x, z)));
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float up = height - Sea, bare = Mathf.Clamp01(Mathf.InverseLerp(0.7f, 1.15f, slope + 0.3f * PeakRock.Noise(x / 23f, 0f, z / 23f, 145)) + Mathf.InverseLerp(500f, 1100f, up));
        return new TestLook(0f, 0f, 0f, 0.35f * (1f - bare), 0.7f, 0.2f * (1f - bare), bare);
    }

    public TestGroundScatter Scatter() => new();
}
