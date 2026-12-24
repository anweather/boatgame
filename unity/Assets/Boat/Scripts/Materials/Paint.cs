using UnityEngine;

// Textures painted from numbers, so the prototype needs no art (the idea is crew-build's Palette): planks
// with their grain and seams, a hull's tarred planks (each strip one plank of weathered oak: grain along it, pitch in its seams and butts, trenails, salt and bleaching, B302, C178), a village dock's weathered planks (each strip of DockPlanks its own plank, DockDeck, worn pale
// down its middle where feet go and green at its ends), bark, adzed wood (Adzed: rows of shallow dished cuts across the grain, lit on one side and ridged where they meet, inside a dugout), sail cloth, a missing part's checker (two checks a side, the corner's check white so a mesh without UVs draws it whole, C109), plaited palm frond (Plait: strips crossing on the diagonal over one and under one, each its own leaf's tone, rounded, dark at its edges and where it dives under, C149) (the palm's bark and fronds are the look's, PalmPaint). Each is near white, so a material's colour tints it.
// The scene builders save them as textures in Assets/Boat/Textures; nothing here is random (D2). The material library's (M01): a swatch names its recipe (PaintRecipe).
public static class Paint
{
    public const int Size = 256;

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
        shade *= 1f + (Mathf.PerlinNoise(plank * 3.1f, 0.5f) - 0.5f) * 0.18f;
        float seam = Mathf.SmoothStep(0f, 1f, Mathf.Min(inPlank, 1f - inPlank) / 0.035f);
        if (seams) shade *= Mathf.Lerp(0.45f, 1f, seam);
        else shade /= 1f + (Mathf.PerlinNoise(plank * 3.1f, 0.5f) - 0.5f) * 0.18f;
        float knot = Knot(u, inPlank, (plank * 0.618f + 0.2f) % 1f, 0.5f);
        shade *= 1f - knot * 0.45f;
        return new Color(shade, shade * 0.97f, shade * 0.93f);
    });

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

    public const int HullPlanksSize = 1024;
    public const float HullTrenailsEvery = 0.125f, HullPlankMetres = 6f, HullPlankWide = 0.28f, HullTrenail = 0.016f;

    public static Texture2D HullPlanks() => Make("Hull planks", HullPlanksSize, HullPlanksSize, HullPlankAt);

    public static Color HullPlankAt(float u, float v)
    {
        float across = v * PlankStrips.Count;
        int plank = Mathf.FloorToInt(across);
        float inPlank = across - plank;
        float shift = plank * 0.37f;
        float own = Mathf.PerlinNoise(plank * 3.1f, 0.5f);
        float sway = (Mathf.PerlinNoise(u * 3f + shift * 7f, plank * 1.7f) - 0.5f) * 0.6f + (Mathf.PerlinNoise(u * 11f + shift, plank * 3.3f) - 0.5f) * 0.15f;
        float lines = inPlank + sway;
        float grain = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(lines * (34f + own * 26f) + shift * 11f + Mathf.PerlinNoise(u * 0.7f, plank * 5.3f) * 6f), 3f);
        float fine = Mathf.PerlinNoise(u * 9f + shift * 5f, lines * 90f + plank * 2f);
        float streak = Mathf.PerlinNoise(u * 1.6f + shift * 3f, inPlank * 2.5f + plank * 4.1f);
        float pores = Mathf.PerlinNoise(u * 160f + shift * 13f, inPlank * 30f + plank * 5f);
        float tone = 1f + (own - 0.5f) * 0.45f;
        if (Mathf.PerlinNoise(plank * 1.9f + 4.2f, Mathf.Floor(u * 2f + shift) * 2.7f) > 0.68f) tone *= 1.22f;
        float shade = (1.02f - grain * 0.22f - fine * 0.16f - pores * 0.08f + (streak - 0.5f) * 0.22f) * tone;
        var wood = new Color(shade, shade * 0.9f, shade * 0.8f);
        float salt = Step(0.52f, 0.78f, Mathf.PerlinNoise(u * 5f + plank * 0.7f, v * 7f + 3.3f));
        float bleached = Step(0.55f, 0.9f, Mathf.PerlinNoise(u * 1.3f + 8f, v * 2.1f + 1.7f));
        wood = Color.Lerp(wood, new Color(1.25f, 1.22f, 1.18f) * (0.85f + shade * 0.2f), salt * 0.45f + bleached * 0.25f);
        float run = Mathf.PerlinNoise(u * 40f + 2f, v * 2f);
        wood *= 1f - Step(0.6f, 0.85f, run) * 0.18f * (1f - inPlank);
        float seamGap = Mathf.Min(inPlank, 1f - inPlank);
        float caulk = 1f - Step(0.014f, 0.034f, seamGap);
        float bevel = Step(0.034f, 0.06f, seamGap) * (1f - Step(0.06f, 0.12f, seamGap));
        wood *= 1f + bevel * (inPlank > 0.5f ? 0.1f : -0.08f);
        float ends = Mathf.Min(u, 1f - u);
        float butt = 1f - Step(0.0015f, 0.004f, ends);
        float frame = Mathf.Repeat(u + HullTrenailsEvery * 0.5f, HullTrenailsEvery) - HullTrenailsEvery * 0.5f;
        float nail = 0f;
        foreach (float row in new[] { 0.3f, 0.7f })
        {
            float du = frame * HullPlankMetres, dv = (inPlank - row) * HullPlankWide;
            nail = Mathf.Max(nail, Mathf.Clamp01(1.4f - Mathf.Sqrt(du * du + dv * dv) / HullTrenail));
        }
        wood = Color.Lerp(wood, wood * 0.55f, nail);
        float knot = Knot(u, inPlank, (plank * 0.618f + 0.2f) % 1f, 0.5f);
        wood *= 1f - knot * 0.45f;
        var pitch = new Color(0.16f, 0.14f, 0.12f);
        return Color.Lerp(wood, pitch, Mathf.Max(caulk, butt));
    }

    static float Step(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, x));

    public const float AdzedAlong = 2f, AdzedAround = 1.2f;
    public const int AdzeRows = 20, AdzeCuts = 24;

    public static Texture2D Adzed() => Make("Adzed wood", AdzedAt);

    public static Color AdzedAt(float u, float v)
    {
        float x = u * AdzeCuts, y = v * AdzeRows;
        int row = Mathf.FloorToInt(y);
        float best = float.MaxValue, second = float.MaxValue, dx = 0f, dy = 0f, own = 0f;
        for (int r = row - 1; r <= row + 1; r++)
        {
            float rowShift = Jitter(r, 0, 3.1f) * 1.6f;
            int cut = Mathf.FloorToInt(x - rowShift);
            for (int c = cut - 1; c <= cut + 1; c++)
            {
                float cx = c + 0.5f + rowShift + (Jitter(r, c, 7.7f) - 0.5f) * 0.6f, cy = r + 0.5f + (Jitter(r, c, 1.9f) - 0.5f) * 0.45f;
                float ex = (x - cx) / (0.55f + 0.35f * Jitter(r, c, 5.3f)), ey = (y - cy) / (0.5f + 0.25f * Jitter(r, c, 2.6f));
                float d = ex * ex + ey * ey;
                if (d < best) { second = best; best = d; dx = ex; dy = ey; own = Jitter(r, c, 9.1f); }
                else if (d < second) second = d;
            }
        }
        float lit = 1f + 0.2f * Mathf.Clamp(-dx * 0.7f + dy * 0.45f, -1f, 1f);
        float ridge = Step(0.0f, 0.22f, second - best);
        float xm = u * AdzedAlong, ym = v * AdzedAround;
        float grain = Mathf.PerlinNoise(xm * 1.3f, ym * 26f) * 0.7f + Mathf.PerlinNoise(xm * 4f + 3f, ym * 90f) * 0.3f;
        float shade = lit * Mathf.Lerp(0.86f, 1f, ridge) * Mathf.Lerp(0.74f, 1.1f, grain) * Mathf.Lerp(0.92f, 1.06f, own);
        float worn = Mathf.PerlinNoise(xm * 0.9f + 11f, ym * 1.4f + 4f);
        shade *= Mathf.Lerp(0.88f, 1.04f, worn);
        return new Color(shade, shade * 0.95f, shade * 0.88f);
    }

    static float Jitter(int row, int cut, float salt)
    {
        int r = ((row % AdzeRows) + AdzeRows) % AdzeRows, c = ((cut % AdzeCuts) + AdzeCuts) % AdzeCuts;
        return Mathf.Clamp01(Mathf.PerlinNoise(r * 0.731f + salt, c * 0.517f + salt * 1.7f) * 1.4f - 0.2f);
    }

    public const int ScaleRows = 34, ScalesAround = 96;
    public const float BackFrom = 0.8f, BellyTo = 0.58f, LateralLine = 0.62f;

    public static Texture2D Scales() => Make("Fish scales", 512, 256, ScalesAt);

    public static Color ScalesAt(float u, float v)
    {
        float x = u * ScalesAround, y = v * ScaleRows;
        int row = Mathf.FloorToInt(y);
        float shift = (row & 1) * 0.5f;
        float cx = Mathf.Floor(x - shift) + 0.5f + shift, cy = row + 0.5f;
        float dx = x - cx, dy = (y - cy) * 1.3f;
        float d = Mathf.Sqrt(dx * dx + dy * dy);
        float rim = Step(0.3f, 0.55f, d + dx * 0.3f);
        float sheen = 1f + 0.06f * Mathf.Clamp(-dx - dy, -1f, 1f);
        float back = Step(BellyTo, BackFrom, v);
        var silver = Color.Lerp(new Color(1f, 1f, 0.99f), new Color(0.3f, 0.31f, 0.27f), back);
        float scale = Mathf.Lerp(1f, 0.94f, rim) * sheen;
        float line = 1f - 0.3f * Mathf.Clamp01(1f - Mathf.Abs(v - LateralLine) * 220f);
        float mottle = Mathf.Lerp(0.92f, 1.04f, Mathf.PerlinNoise(u * 9f, v * 5f));
        float k = scale * line * mottle;
        return new Color(silver.r * k, silver.g * k, silver.b * k);
    }

    public static Texture2D Checker() => Make("Checker", 64, 64, (u, v) => Mathf.Repeat(u + 0.25f, 1f) < 0.5f == Mathf.Repeat(v + 0.25f, 1f) < 0.5f ? Color.white : Color.black);

    public static Texture2D Bark() => Make("Bark", BarkAt);

    public static Color BarkAt(float u, float v)
    {
        float ridges = Mathf.PerlinNoise(u * 40f, v * 3f);
        float cracks = Mathf.PerlinNoise(u * 70f, v * 14f);
        float shade = Mathf.Lerp(0.6f, 1.1f, ridges) * Mathf.Lerp(0.55f, 1f, Mathf.SmoothStep(0.25f, 0.5f, cracks));
        float moss = Mathf.SmoothStep(0.6f, 0.8f, Mathf.PerlinNoise(u * 5f + 9f, v * 4f));
        var c = new Color(shade, shade * 0.93f, shade * 0.86f);
        return Color.Lerp(c, new Color(shade * 0.75f, shade * 0.9f, shade * 0.55f), moss * 0.5f);
    }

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

    static float Knot(float u, float v, float ku, float kv)
    {
        float du = (Mathf.Repeat(u - ku + 0.5f, 1f) - 0.5f) * 6f, dv = (v - kv) * 2.2f;
        return Mathf.Clamp01(1f - Mathf.Sqrt(du * du + dv * dv) / 0.12f);
    }

    public const int PlaitStrips = 10;
    public const float PlaitUneven = 0.16f, PlaitWander = 0.05f;

    public static Texture2D Plait() => Make("Plaited frond", 512, 512, PlaitAt);

    public static Color PlaitAt(float u, float v)
    {
        float a0 = (u + v) * PlaitStrips, b0 = (u - v) * PlaitStrips, turn = 2f * Mathf.PI / PlaitStrips;
        float a = a0 + PlaitUneven * Mathf.Sin(a0 * turn * 3f) + PlaitWander * Mathf.Sin(b0 * turn * 2f + 0.6f);
        float b = b0 + PlaitUneven * Mathf.Sin(b0 * turn * 2f + 1.7f) + PlaitWander * Mathf.Sin(a0 * turn * 3f + 2.1f);
        int ia = Mathf.FloorToInt(a), ib = Mathf.FloorToInt(b);
        float fa = a - ia, fb = b - ib;
        bool aOver = ((ia + ib) & 1) == 0;
        float across = aOver ? fa : fb, along = aOver ? fb : fa;
        int strip = ((aOver ? ia : ib) % PlaitStrips + PlaitStrips) % PlaitStrips + (aOver ? 0 : PlaitStrips);
        float leaf = Mathf.Repeat(Mathf.Sin(strip * 12.9898f) * 43758.5453f, 1f);
        var straw = new Color(1f, 0.93f, 0.74f);
        var tan = new Color(0.86f, 0.72f, 0.5f);
        var grey = new Color(0.8f, 0.78f, 0.7f);
        var tone = leaf < 0.8f ? Color.Lerp(straw, tan, leaf * 0.7f) : Color.Lerp(tan, grey, (leaf - 0.8f) * 3f);
        float round = 0.78f + 0.22f * Mathf.Sin(Mathf.PI * across);
        float edge = Mathf.SmoothStep(0f, 1f, Mathf.Min(across, 1f - across) / 0.09f);
        float dives = Mathf.SmoothStep(0f, 1f, Mathf.Min(along, 1f - along) / 0.22f);
        float veins = 1f - 0.07f * Mathf.Abs(Mathf.Sin(across * Mathf.PI * 6f + leaf * 3f));
        float alongLeaf = (aOver ? b : a) / PlaitStrips;
        float fades = 1f + 0.08f * Mathf.Sin(alongLeaf * Mathf.PI * 2f * 3f + leaf * 9f);
        float weather = 1f - 0.12f * (0.5f + 0.5f * Mathf.Sin(u * Mathf.PI * 2f * 2f + 1.3f) * Mathf.Sin(v * Mathf.PI * 2f * 3f + 0.4f));
        float shade = round * Mathf.Lerp(0.22f, 1f, edge) * Mathf.Lerp(0.48f, 1f, dives) * veins * fades * weather;
        return new Color(tone.r * shade, tone.g * shade, tone.b * shade);
    }

    static Texture2D Make(string name, System.Func<float, float, Color> paint) => Make(name, Size, Size, paint);

    public static Texture2D Make(string name, int width, int height, System.Func<float, float, Color> paint)
    {
        var texture = new Texture2D(width, height, TextureFormat.RGB24, true) { name = name, wrapMode = TextureWrapMode.Repeat, anisoLevel = 4 };
        var pixels = new Color[width * height];
        System.Threading.Tasks.Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++) pixels[y * width + x] = paint(x / (float)width, y / (float)height);
        });
        texture.SetPixels(pixels);
        texture.Apply(true);
        return texture;
    }
}
