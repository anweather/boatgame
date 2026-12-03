using UnityEngine;

// Textures painted from numbers, so the prototype needs no art (the idea is crew-build's Palette): planks
// with their grain and seams, a hull's tarred planks (each strip one plank, dark seams between them and at its butts, B302), a village dock's weathered planks (each strip of DockPlanks its own plank, DockDeck, worn pale
// down its middle where feet go and green at its ends), bark, sail cloth. Each is near white, so a material's colour tints it.
// The scene builders save them as textures in Assets/Boat/Textures; nothing here is random (D2).
public static class Paint
{
    public const int Size = 256;

    /// <summary>Planks running along u, edge to edge across v: grain, a dark seam between planks, a few knots.
    /// A hull's u runs along it and v round the girth, so its planks run bow to stern.</summary>
    public static Texture2D Planks(int planks = 5, bool seams = true) => Make(seams ? "Planks" : "Grain", (u, v) =>
    {
        float across = v * planks;
        int plank = Mathf.FloorToInt(across);
        float inPlank = across - plank;
        float shift = plank * 0.37f;
        float wobble = Mathf.PerlinNoise(u * 2f + shift * 7f, v * 9f);
        float rings = 0.5f + 0.5f * Mathf.Sin((inPlank + wobble * 0.35f) * 26f + shift * 11f);
        float speckle = Mathf.PerlinNoise(u * 50f + shift * 13f, v * 180f);
        float shade = Mathf.Lerp(1.06f, 0.8f, rings * 0.4f + speckle * 0.25f);
        shade *= 1f + (Mathf.PerlinNoise(plank * 3.1f, 0.5f) - 0.5f) * 0.18f; // each plank its own tone
        float seam = Mathf.SmoothStep(0f, 1f, Mathf.Min(inPlank, 1f - inPlank) / 0.035f);
        if (seams) shade *= Mathf.Lerp(0.45f, 1f, seam);
        else shade /= 1f + (Mathf.PerlinNoise(plank * 3.1f, 0.5f) - 0.5f) * 0.18f;
        float knot = Knot(u, inPlank, (plank * 0.618f + 0.2f) % 1f, 0.5f);
        shade *= 1f - knot * 0.45f;
        return new Color(shade, shade * 0.97f, shade * 0.93f);
    });

    /// <summary>One piece of wood, no seams: a dugout, an oar, a spar.</summary>
    public static Texture2D DockPlanks() => Make("Dock planks", Size, Size * 2, (u, v) =>
    {
        float across = v * PlankStrips.Count;
        int plank = Mathf.FloorToInt(across);
        float inPlank = across - plank;
        float shift = plank * 0.37f;
        float wobble = Mathf.PerlinNoise(u * 3f + shift * 7f, plank * 1.7f);
        float grain = 0.5f + 0.5f * Mathf.Sin((inPlank + wobble * 0.4f) * 31f + shift * 11f);
        float speckle = Mathf.PerlinNoise(u * 60f + shift * 13f, inPlank * 12f + plank * 5f);
        float tone = 1f + (Mathf.PerlinNoise(plank * 3.1f, 0.5f) - 0.5f) * 0.35f;
        float shade = Mathf.Lerp(1.05f, 0.82f, grain * 0.35f + speckle * 0.25f) * tone;
        float worn = Mathf.PerlinNoise(plank * 2.3f, 7.1f);
        float middle = Mathf.Clamp01(1f - Mathf.Abs(u - 0.5f) * 2.6f);
        float ends = Mathf.SmoothStep(0.22f, 0f, Mathf.Min(u, 1f - u));
        var c = new Color(shade, shade * 0.97f, shade * 0.92f);
        c = Color.Lerp(c, new Color(1.2f, 1.17f, 1.1f) * shade, middle * Mathf.Lerp(0.25f, 0.6f, worn));
        c = Color.Lerp(c, new Color(0.55f, 0.62f, 0.45f) * shade, ends * Mathf.Lerp(0.3f, 0.7f, 1f - worn));
        float edge = Mathf.SmoothStep(0f, 1f, Mathf.Min(inPlank, 1f - inPlank) / 0.06f);
        c *= Mathf.Lerp(0.78f, 1f, edge);
        float knot = Knot(u, inPlank, (plank * 0.618f + 0.2f) % 1f, 0.5f);
        return c * (1f - knot * 0.4f);
    });

    public static Texture2D Grain() => Planks(3, seams: false);

    public static Texture2D HullPlanks() => Make("Hull planks", Size, Size * 2, (u, v) =>
    {
        float across = v * PlankStrips.Count;
        int plank = Mathf.FloorToInt(across);
        float inPlank = across - plank;
        float shift = plank * 0.37f;
        float wobble = Mathf.PerlinNoise(u * 4f + shift * 7f, plank * 1.7f);
        float grain = 0.5f + 0.5f * Mathf.Sin((inPlank + wobble * 0.5f) * 38f + shift * 11f);
        float streak = Mathf.PerlinNoise(u * 22f + shift * 5f, inPlank * 3f + plank * 2f);
        float speckle = Mathf.PerlinNoise(u * 70f + shift * 13f, inPlank * 14f + plank * 5f);
        float tone = 1f + (Mathf.PerlinNoise(plank * 3.1f, 0.5f) - 0.5f) * 0.4f;
        float shade = Mathf.Lerp(1.08f, 0.72f, grain * 0.4f + streak * 0.3f + speckle * 0.2f) * tone;
        float edge = Mathf.SmoothStep(0f, 1f, Mathf.Min(inPlank, 1f - inPlank) / 0.07f);
        float butt = Mathf.SmoothStep(0f, 1f, Mathf.Min(u, 1f - u) / 0.012f);
        shade *= Mathf.Lerp(0.42f, 1f, edge) * Mathf.Lerp(0.4f, 1f, butt);
        float knot = Knot(u, inPlank, (plank * 0.618f + 0.2f) % 1f, 0.5f);
        shade *= 1f - knot * 0.5f;
        return new Color(shade, shade * 0.95f, shade * 0.9f);
    });

    /// <summary>Bark round a log, laid out for Unity's cylinder: u round it, v along it. Ridges along the
    /// trunk, broken here and there, a little moss.</summary>
    public static Texture2D Bark() => Make("Bark", BarkAt);

    public static Texture2D PalmBark() => Make("Palm bark", Size, Size * 5, (u, v) =>
    {
        float shade = PalmPlan.TrunkShade(v * PalmPlan.BarkLength);
        var c = BarkAt(u, v * 5f);
        return new Color(c.r * shade, c.g * shade, c.b * shade);
    });

    public static Texture2D Frond() => Make("Frond", FrondPlan.Painted);

    static Color BarkAt(float u, float v)
    {
        float ridges = Mathf.PerlinNoise(u * 40f, v * 3f);
        float cracks = Mathf.PerlinNoise(u * 70f, v * 14f);
        float shade = Mathf.Lerp(0.6f, 1.1f, ridges) * Mathf.Lerp(0.55f, 1f, Mathf.SmoothStep(0.25f, 0.5f, cracks));
        float moss = Mathf.SmoothStep(0.6f, 0.8f, Mathf.PerlinNoise(u * 5f + 9f, v * 4f));
        var c = new Color(shade, shade * 0.93f, shade * 0.86f);
        return Color.Lerp(c, new Color(shade * 0.75f, shade * 0.9f, shade * 0.55f), moss * 0.5f);
    }

    /// <summary>Sail cloth: a fine weave, panels sewn across it, a tape round the edge.</summary>
    public static Texture2D Cloth(int panels = 5) => Make("Cloth", (u, v) =>
    {
        float weave = 0.96f + 0.04f * Mathf.Sin(u * Size * Mathf.PI) * Mathf.Sin(v * Size * Mathf.PI);
        float across = v * panels;
        float inPanel = across - Mathf.Floor(across);
        float seam = 1f - 0.18f * (1f - Mathf.SmoothStep(0f, 1f, Mathf.Min(inPanel, 1f - inPanel) / 0.02f));
        float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
        float tape = edge < 0.025f ? 0.82f : 1f;
        float weather = 1f - 0.08f * Mathf.PerlinNoise(u * 5f, v * 5f);
        float shade = weave * seam * tape * weather;
        return new Color(shade, shade * 0.98f, shade * 0.92f);
    });

    // A dark oval knot, with the grain swirling round it, at (ku, kv) in the plank.
    static float Knot(float u, float v, float ku, float kv)
    {
        float du = (Mathf.Repeat(u - ku + 0.5f, 1f) - 0.5f) * 6f, dv = (v - kv) * 2.2f;
        return Mathf.Clamp01(1f - Mathf.Sqrt(du * du + dv * dv) / 0.12f);
    }

    static Texture2D Make(string name, System.Func<float, float, Color> paint) => Make(name, Size, Size, paint);

    static Texture2D Make(string name, int width, int height, System.Func<float, float, Color> paint)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGB24, true) { name = name, wrapMode = TextureWrapMode.Repeat, anisoLevel = 4 };
        var pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                pixels[y * width + x] = paint(x / (float)width, y / (float)height);
        texture.SetPixels(pixels);
        texture.Apply(true);
        return texture;
    }
}
