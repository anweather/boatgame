using UnityEngine;

// The weather the sea is given (R22): the wind here and the swell from far away, as the sky hands it to the sea,
// and the strengths' table it is read by.
[System.Serializable]
public struct SeaWeather
{
    public const float MaxStrength = 6f;
    public static readonly float[] Speeds = { 1f, 4f, 8f, 13f, 20f, 28f, 37f };
    public static readonly string[] Names = { "calm", "light", "fresh", "strong", "gale", "storm", "hurricane" };

    [Tooltip("The wind's strength: 0 calm, 1 light, 2 fresh, 3 strong, 4 gale, 5 storm, 6 hurricane.")]
    [Range(0f, 6f)] public float windStrength;
    [Tooltip("How gusty the wind is: 0 steady, 1 gusts and lulls of well over half its speed (under a storm).")]
    [Range(0f, 1f)] public float gusts;
    [Tooltip("The way the wind blows toward (x, z).")]
    public Vector2 windToward;
    [Tooltip("The swell's height crest to trough (m): from weather far away.")]
    public float swellHeight;
    [Tooltip("The swell's wavelength (m).")]
    public float swellLength;
    [Tooltip("The way the swell runs toward (x, z).")]
    public Vector2 swellToward;
    [System.NonSerialized] public float still;
    [System.NonSerialized] public float seaBelow;

    public static SeaWeather Default => new()
    {
        windStrength = 2f,
        gusts = 0.15f,
        windToward = new Vector2(0.8f, 0.6f),
        swellHeight = 0.6f,
        swellLength = 90f,
        swellToward = new Vector2(1f, -0.2f),
    };

    public static SeaWeather OfWind(float strength)
    {
        var w = Default;
        w.windStrength = strength;
        return w;
    }

    public float WindSpeed
    {
        get => Table(Speeds, windStrength);
    }

    public float SeaStrength => Mathf.Max(0f, windStrength - seaBelow);

    public float FeltSpeed => windStrength >= 1f ? WindSpeed : Mathf.Lerp(Speeds[0] * (1f - Mathf.Clamp01(still)), Speeds[1], Mathf.Max(0f, windStrength));

    public string Name => Names[Mathf.Clamp(Mathf.RoundToInt(windStrength), 0, Names.Length - 1)];

    public Vector3 Wind
    {
        get
        {
            var d = windToward.sqrMagnitude > 1e-6f ? windToward.normalized : Vector2.right;
            return new Vector3(d.x, 0f, d.y) * FeltSpeed;
        }
    }

    public static float Table(float[] table, float strength)
    {
        float s = Mathf.Clamp(strength, 0f, table.Length - 1);
        int lo = Mathf.Min(Mathf.FloorToInt(s), table.Length - 2);
        return Mathf.Lerp(table[lo], table[lo + 1], s - lo);
    }
}
