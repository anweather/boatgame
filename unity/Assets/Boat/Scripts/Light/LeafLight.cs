using UnityEngine;

// The light that comes through a leaf (#1122, on since D65; -leaf-light <s> sets its strength, -not leaf-light leaves it out): the plain sums of Shaders/LeafLight.hlsl, which the palms, the forest's trees, the islands' plants, the flame tree and the grass all include, and what the sky writes for them. A leaf between the eye and the sun lets the sun through, yellower than its face and most as one looks straight toward the sun (Toward), less the deeper it hangs in its crown (Crown); looking away from the sun nothing is added. As the sun sinks the sky behind a leaf comes through it too (Dusk), so it is not black against the west once the sun is down.
public static class LeafLight
{
    public const string Flag = "-leaf-light";

    public const float Broad = 0.3f, Sharp = 0.7f, Edge = 0.5f, Turned = 0.8f, Bright = 5.5f, Yellower = 0.2f, Bluer = 0.5f, Held = 2.3f, Greener = 0.35f, Soft = 0.8f, SkyThrough = 0.7f, OpenAtDusk = 0.7f, Dense = 1.3f;
    public const float DuskFrom = 3f, DuskWhole = -2f, SpotsFrom = 10f, SpotsWhole = 35f;
    public const float CutLeastSky = 0.32f, CutLeastDusk = 0.75f, CutSkyThrough = 0.6f;

    public static readonly float Strength = Asked(CommandLine.Given);

    public static float Asked(string[] args) => AllLooks.Strength(args, Flag, most: 1f);

    public static float Toward(float eyeToSun)
    {
        float a = Mathf.Clamp01(eyeToSun), a2 = a * a, a4 = a2 * a2;
        return Broad * a2 * a + Sharp * a4 * a4 * a2;
    }

    public static float Facing(float turnedToSun, float eyeToSun) => Mathf.Clamp01(Edge - Turned * turnedToSun) * Toward(eyeToSun);

    public static float Crown(Vector3 from, Vector3 toSun)
    {
        float a = Vector3.Dot(toSun, toSun), b = Vector3.Dot(from, toSun), c = Vector3.Dot(from, from) - 1f;
        float under = b * b - a * c;
        if (under <= 0f) return 1f;
        float way = Mathf.Max((Mathf.Sqrt(under) - b) / a, 0f) * Mathf.Sqrt(a);
        return Mathf.Exp(-Dense * way);
    }

    public static Vector3 Tint(Vector3 leaf)
    {
        float yellow = Mathf.Max(leaf.y - leaf.x, 0f) * Yellower;
        var through = new Vector3(leaf.x + yellow, leaf.y, leaf.z * Bluer) * Bright;
        return through / (1f + Held * Mathf.Max(through.x, Mathf.Max(through.y, through.z)));
    }

    public static Vector3 Light(Vector3 light) => Vector3.Lerp(light, Vector3.one * (0.2126f * light.x + 0.7152f * light.y + 0.0722f * light.z), Greener);

    public static Vector3 Softened(Vector3 through) => through / (1f + Soft * Mathf.Max(through.x, Mathf.Max(through.y, through.z)));

    static float Between(float from, float to, float sunY) =>
        Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Mathf.Sin(from * Mathf.Deg2Rad), Mathf.Sin(to * Mathf.Deg2Rad), sunY));

    public static float Dusk(float sunY) => Between(DuskFrom, DuskWhole, sunY);

    public static float Spots(float sunY) => Between(SpotsFrom, SpotsWhole, sunY);

    public static Vector4 Shown(float strength, float sunY, bool asTheSky = false) => new(strength, asTheSky ? 0f : strength * SkyThrough * Dusk(sunY), strength * Spots(sunY), strength * OpenAtDusk * Dusk(sunY));

    public static Vector4 Dusked(float strength, float sunY, bool asTheSky = false)
    {
        float open = strength * OpenAtDusk * Dusk(sunY);
        return asTheSky ? new Vector4(1f, 0f, CutLeastSky, 0f) : new Vector4(1f - open, open, CutLeastDusk, CutSkyThrough);
    }
}
