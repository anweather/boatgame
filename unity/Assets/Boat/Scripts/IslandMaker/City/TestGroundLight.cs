using UnityEngine;

// The test ground's light at an hour held still (C143): noon, the sun high from the south-south-west; golden hour, the sun low behind what the eye looks at, so the shadows run long toward the eye (the user's farm-yard picture). Its sun's height, colour and strength, the sky's light round it and the haze.
public sealed class TestGroundLight
{
    public readonly string name;
    public readonly float sunUp, strength, haze;
    public readonly bool behindTheScene;
    public readonly Color sun, sky, horizon, ground, hazeColour;

    public static readonly TestGroundLight Noon = new("noon", 62f, false, new Color(1f, 0.97f, 0.9f), 1.7f,
        new Color(0.55f, 0.66f, 0.82f), new Color(0.6f, 0.64f, 0.66f), new Color(0.32f, 0.31f, 0.26f), 0.00025f, new Color(0.7f, 0.79f, 0.88f));

    public static readonly TestGroundLight Golden = new("golden", 7f, true, new Color(1f, 0.66f, 0.36f), 1.5f,
        new Color(0.46f, 0.5f, 0.62f), new Color(0.72f, 0.58f, 0.44f), new Color(0.3f, 0.25f, 0.19f), 0.0004f, new Color(0.86f, 0.68f, 0.5f));

    public static readonly TestGroundLight[] All = { Noon, Golden };

    public static readonly Vector3 NoonFrom = new Vector3(-0.5f, 0f, -0.85f).normalized;

    TestGroundLight(string name, float sunUp, bool behindTheScene, Color sun, float strength, Color sky, Color horizon, Color ground, float haze, Color hazeColour)
    {
        this.name = name;
        this.sunUp = sunUp;
        this.behindTheScene = behindTheScene;
        this.sun = sun;
        this.strength = strength;
        this.sky = sky;
        this.horizon = horizon;
        this.ground = ground;
        this.haze = haze;
        this.hazeColour = hazeColour;
    }

    public static TestGroundLight Named(string name)
    {
        foreach (var l in All) if (l.name == name) return l;
        return null;
    }

    public Vector3 SunTravels(Vector3 facing)
    {
        var flat = new Vector3(facing.x, 0f, facing.z);
        var from = behindTheScene && flat.sqrMagnitude > 1e-6f ? flat.normalized : NoonFrom;
        float up = sunUp * Mathf.Deg2Rad;
        return -from * Mathf.Cos(up) + Vector3.down * Mathf.Sin(up);
    }
}
