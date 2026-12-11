using UnityEngine;

// The test ground's light at an hour held still (C143): noon, the sun high from the south-south-west; golden hour, the sun low behind what the eye looks at and 35 degrees to one side, so slopes catch it and the shadows run long toward the eye (the user's farm-yard picture); raking, the sun 6 degrees up and 85 degrees round from straight behind the eye, so it skims a wall the eye faces and a sill or a door hood throws its shadow along and down it (C150); slant, the sun 12 degrees up and 65 degrees round from straight behind the eye, so it strikes a wall the eye faces at about 25 degrees and each layer of it (a frame, a sill, a board's lap) casts on the next, as the user's wall-shadow picture (C146). Its sun's height, colour and strength, the sky's light round it, the haze, the procedural sky's air (thicker and warmer at golden hour, so its horizon glows), and the sky's colour low and high as still water reflects it.
public sealed class TestGroundLight
{
    public readonly string name;
    public readonly float sunUp, strength, haze, aside, air, exposure, disc;
    public readonly bool behindTheScene;
    public readonly Color sun, sky, horizon, ground, hazeColour, tint, skyLow, skyHigh;

    public static readonly TestGroundLight Noon = new("noon", 62f, false, new Color(1f, 0.97f, 0.9f), 1.7f,
        new Color(0.55f, 0.66f, 0.82f), new Color(0.6f, 0.64f, 0.66f), new Color(0.32f, 0.31f, 0.26f), 0.00025f, new Color(0.7f, 0.79f, 0.88f), 0f, 1f, new Color(0.5f, 0.5f, 0.5f), 1.3f, 0.04f, new Color(0.72f, 0.82f, 0.93f), new Color(0.3f, 0.45f, 0.75f));

    public static readonly TestGroundLight Golden = new("golden", 8f, true, new Color(1f, 0.7f, 0.42f), 2.6f,
        new Color(0.62f, 0.68f, 0.86f), new Color(0.74f, 0.75f, 0.82f), new Color(0.34f, 0.3f, 0.24f), 0.0004f, new Color(0.86f, 0.68f, 0.5f), 35f, 1.45f, new Color(0.56f, 0.48f, 0.42f), 1.25f, 0.03f, new Color(0.96f, 0.86f, 0.64f), new Color(0.52f, 0.62f, 0.78f));

    public static readonly TestGroundLight Raking = new("raking", 6f, true, new Color(1f, 0.7f, 0.42f), 2.6f,
        new Color(0.62f, 0.68f, 0.86f), new Color(0.74f, 0.75f, 0.82f), new Color(0.34f, 0.3f, 0.24f), 0.0004f, new Color(0.86f, 0.68f, 0.5f), 95f, 1.45f, new Color(0.56f, 0.48f, 0.42f), 1.25f, 0.03f, new Color(0.96f, 0.86f, 0.64f), new Color(0.52f, 0.62f, 0.78f));

    public static readonly TestGroundLight Slant = new("slant", 12f, true, new Color(1f, 0.76f, 0.5f), 2.4f,
        new Color(0.6f, 0.67f, 0.85f), new Color(0.93f, 0.8f, 0.64f), new Color(0.42f, 0.37f, 0.29f), 0.00035f, new Color(0.84f, 0.7f, 0.54f), 115f, 1.35f, new Color(0.55f, 0.5f, 0.45f), 1.25f, 0.03f, new Color(0.94f, 0.86f, 0.68f), new Color(0.48f, 0.6f, 0.78f));

    public static readonly TestGroundLight[] All = { Noon, Golden, Raking, Slant };

    public static readonly Vector3 NoonFrom = new Vector3(-0.5f, 0f, -0.85f).normalized;

    TestGroundLight(string name, float sunUp, bool behindTheScene, Color sun, float strength, Color sky, Color horizon, Color ground, float haze, Color hazeColour, float aside, float air, Color tint, float exposure, float disc, Color skyLow, Color skyHigh)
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
        this.aside = aside;
        this.air = air;
        this.tint = tint;
        this.exposure = exposure;
        this.disc = disc;
        this.skyLow = skyLow;
        this.skyHigh = skyHigh;
    }

    public static TestGroundLight Named(string name)
    {
        foreach (var l in All) if (l.name == name) return l;
        return null;
    }

    public Vector3 SunTravels(Vector3 facing)
    {
        var flat = new Vector3(facing.x, 0f, facing.z);
        var from = behindTheScene && flat.sqrMagnitude > 1e-6f ? Quaternion.AngleAxis(aside, Vector3.up) * flat.normalized : NoonFrom;
        float up = sunUp * Mathf.Deg2Rad;
        return -from * Mathf.Cos(up) + Vector3.down * Mathf.Sin(up);
    }
}
