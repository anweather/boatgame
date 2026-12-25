using UnityEngine;

// The grown home's ground as Land.shader colours it, worked out on a worker for the island's far shape (HomeFar): the same sums (GroundLayers.hlsl, Land.shader's sand, turf, litter and rock) at a place, linear, without what is finer than a far shape's points (grains, ripples, prints, the village's own earth). A change to those sums there is a change here: the ashore bench's far-near.mjs lays the two side by side.
public sealed class HomeGroundFar
{
    public const float FairBend = 0.255f, SandWetFrom = 0.1f, SandWetTo = 0.7f, SandWet = 0.72f;

    public struct Here
    {
        public Color colour;
        public float grassy;
    }

    readonly Color sand, grass, lush, dry, earth, rock, litter;
    readonly float litterShare, litterUnder;
    readonly Vector4 grown;
    readonly GroundLayers.Map layers;

    public HomeGroundFar(GroundPalette palette, Vector4 grown, GroundLayers.Map layers)
    {
        sand = palette.sand.linear;
        grass = palette.grass.linear;
        lush = palette.lush.linear;
        dry = palette.dry.linear;
        earth = palette.earth.linear;
        rock = palette.rock.linear;
        litter = palette.litter.linear;
        litterShare = palette.litterShare;
        litterUnder = palette.litterUnder;
        this.grown = grown;
        this.layers = layers;
    }

    public Here At(Vector2 local, float height, float upright, float rockMark, Vector2 shade)
    {
        var q = local - new Vector2(grown.z, grown.w);
        float rough = Noise(q * 0.35f) * 0.6f + Noise(q * 1.7f) * 0.4f, patchy = Noise(q * 0.06f);
        float held = upright + grown.x * Step(6f, 12f, height);
        float green = Step(1.7f, 3.6f, height + (patchy - 0.5f) * 2.2f + (rough - 0.5f) * 0.8f) * Step(0.45f, 0.62f, held);
        float bare = Mathf.Max(rockMark, (1f - Step(0.42f, 0.58f, held + (rough - 0.5f) * 0.12f)) * Step(0.3f, 1.2f, height));
        float highUp = grown.y * Step(4f, 9f, height);
        var c = sand * (0.86f + 0.24f * rough) * Mathf.Lerp(1f, SandWet, 1f - Step(SandWetFrom, SandWetTo, height));
        c = Color.Lerp(c, earth * (0.8f + 0.3f * rough), highUp);
        float bareEarth = 0f, fallen = 0f;
        if (green > 0f)
        {
            var m = layers.At(local);
            float mid = Noise(q * 0.085f), near = Noise(q * 0.21f), fine = Noise(q * 0.43f);
            float isLush = Mathf.Clamp01(m.lush * 0.9f + shade.y * 2.6f + (m.patch - 0.5f) * 0.6f + (mid - 0.5f) * 0.4f + (near - 0.5f) * 0.35f);
            float isDry = 0.9f * Step(0.3f, 0.9f, m.dry * 0.9f + (0.5f - m.patch) * 0.5f + (mid - 0.5f) * 0.7f + (near - 0.5f) * 0.35f - isLush * 0.6f);
            float tone = mid * 0.5f + near * 0.3f + fine * 0.2f;
            float steep = 1f - Step(0.68f, 0.86f, held + (fine - 0.5f) * 0.08f + (mid - 0.5f) * 0.06f);
            bareEarth = Mathf.Clamp01(Mathf.Max(steep * 0.85f, m.worn * Step(0.3f, 0.55f, fine * 0.4f + near * 0.6f)));
            fallen = litterShare * (1f - isDry) * Mathf.Lerp(1f, Step(0.06f, 0.3f, shade.y + (Noise(q * 0.8f) - 0.5f) * 0.12f), litterUnder);
            var turf = Color.Lerp(Color.Lerp(grass, lush, isLush), dry, isDry) * ((0.78f + 0.44f * tone) * (0.9f + 0.2f * rough));
            turf = Color.Lerp(turf, earth * (0.85f + 0.3f * rough), bareEarth);
            turf = Color.Lerp(turf, Tinted(lush, 0.8f, 0.85f, 0.8f), Step(0.58f, 0.72f, Noise(q * 0.16f)) * 0.55f * (1f - isDry) * (1f - bareEarth));
            c = Color.Lerp(c, Bent(turf), green);
            float warm = Noise(q * 1.7f);
            c = Color.Lerp(c, Tinted(litter * (0.8f + 0.4f * rough), 0.85f + 0.25f * warm, 0.9f + 0.1f * warm, 1f - 0.15f * warm), fallen * green);
        }
        c = Color.Lerp(c, rock * (0.7f + 0.6f * rough), bare) * (1f - shade.x);
        return new Here { colour = c, grassy = green * (1f - bare) * (1f - bareEarth) * (1f - fallen) };
    }

    static Color Bent(Color c)
    {
        float l = 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
        var pale = Color.Lerp(c, new Color(l * 1.1f, l * 1.12f, l * 0.78f), 0.55f) * 1.85f;
        return Color.Lerp(c * 0.85f, pale, FairBend);
    }

    static Color Tinted(Color c, float r, float g, float b) => new(c.r * r, c.g * g, c.b * b, c.a);

    static float Step(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static float Hash(float x, float y)
    {
        float a = Part(x * 0.1031f), b = Part(y * 0.1030f), d = a * (b + 33.33f) + b * (a + 33.33f);
        return Part((a + b + 2f * d) * (b + d));
    }

    static float Part(float x) => x - Mathf.Floor(x);

    static float Noise(Vector2 p)
    {
        float i = Mathf.Floor(p.x), j = Mathf.Floor(p.y), u = p.x - i, v = p.y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        return Mathf.Lerp(Mathf.Lerp(Hash(i, j), Hash(i + 1f, j), u), Mathf.Lerp(Hash(i, j + 1f), Hash(i + 1f, j + 1f), u), v);
    }
}
