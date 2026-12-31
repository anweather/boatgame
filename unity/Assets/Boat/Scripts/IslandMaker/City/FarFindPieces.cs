using UnityEngine;

// What the things of the far shores are made of (FarFinds), as the finds are (FindPieces): each in its own frame with its length along +z and its middle at nought, held Over the recipe's own foot. A flint with a hole through it, a tear of glass, a tooth with a ship scratched in its side, a feather, a block with its wheel, a shoe with its nail holes, a tile's end with three leaves, a tusk.
public static class FarFindPieces
{
    public const float Over = FindPieces.Over;

    static float U(int k, int salt) => HomeParts.U(6081, k, salt);

    public static KitRecipe Of(FarFind find)
    {
        var r = KitRecipe.Made("plain", "from a far shore: " + find, 0f, 0f);
        r.Begin(KitPart.Tub, CityLooks.Drift);
        var g = new Grown(r) { at = Vector3.up * Over, turn = Quaternion.identity };
        switch (find)
        {
            case FarFind.HoledFlint: Flint(g); break;
            case FarFind.GlassTear: Tear(g); break;
            case FarFind.ScratchedTooth: Tooth(g); break;
            case FarFind.LongFeather: Feather(g); break;
            case FarFind.PulleyBlock: Block(g, r); break;
            case FarFind.HorseShoe: Shoe(g, r); break;
            case FarFind.RoofTile: Tile(g, r); break;
            case FarFind.IceTusk: Tusk(g); break;
        }
        return r;
    }

    static void Flint(Grown g)
    {
        const int round = 14, across = 9;
        g.Sheet(round, across, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / round, b = 2f * Mathf.PI * j / across, uneven = 1f + 0.16f * Mathf.Sin(2f * a + 0.8f) + 0.09f * Mathf.Sin(3f * a - 1f), thick = 0.022f * (1f + 0.22f * Mathf.Sin(a + 2f) + 0.1f * Mathf.Sin(4f * a + b));
            float out_ = 0.051f * uneven + thick * Mathf.Cos(b);
            return new Vector3(0.74f * out_ * Mathf.Cos(a), 0.034f * Mathf.Sin(b) * (0.9f + 0.2f * Mathf.Sin(a)), 1.07f * out_ * Mathf.Sin(a));
        }, (i, j) => (i * 3 + j * 5) % 11 < 3 ? CityLooks.KnappedPale : i is > 8 and < 11 && j < 6 ? CityLooks.LimedWhite : CityLooks.KnappedDark, true, true);
    }

    static void Tear(Grown g)
    {
        g.Tube(new[] { new Vector3(0f, -0.004f, -0.064f), new Vector3(0f, -0.004f, -0.055f), new Vector3(0f, -0.002f, -0.03f), new Vector3(0.002f, 0f, 0f), new Vector3(0.004f, 0.006f, 0.028f), new Vector3(0.001f, 0.014f, 0.05f), new Vector3(-0.004f, 0.018f, 0.066f) },
            t => 0.032f * Mathf.Sqrt(Mathf.Clamp01(t * 6f)) * Mathf.Pow(1f - t, 0.75f) * 1.18f + 0.0018f, 12, (i, j) => (i + j) % 7 == 0 ? CityLooks.GlassGreen : CityLooks.LavaSheen);
        g.Tube(new[] { new Vector3(-0.018f, 0.012f, -0.036f), new Vector3(-0.02f, 0.017f, -0.02f), new Vector3(-0.017f, 0.017f, -0.004f) }, t => 0.005f * Mathf.Sin(Mathf.PI * Mathf.Clamp(t, 0.1f, 0.9f)), 6, (_, _) => CityLooks.GlassGreen);
    }

    static void Tooth(Grown g)
    {
        Vector3 At(float t) => new(0f, 0.03f * t * t - 0.012f, -0.092f + 0.182f * t);
        float Round(float t) => 0.033f * (1f - 0.86f * t * t) * (0.86f + 0.14f * Mathf.Min(1f, t * 8f));
        g.Tube(new[] { At(0f), At(0.12f), At(0.3f), At(0.5f), At(0.7f), At(0.86f), At(1f) }, Round, 12, (_, j) => j < 2 ? CityLooks.BoneHoney : CityLooks.BoneIvory);
        g.Tube(new[] { At(-0.012f), At(0.02f) }, _ => 0.02f, 8, (_, _) => CityLooks.BoneGrey);
        void Scratch(params Vector2[] line)
        {
            var on = new Vector3[line.Length];
            for (int k = 0; k < line.Length; k++) on[k] = At(line[k].x) + new Vector3(Mathf.Sin(line[k].y), Mathf.Cos(line[k].y), 0f) * (Round(line[k].x) * 1.005f);
            g.Tube(on, _ => 0.0011f, 4, (_, _) => CityLooks.TarBlack, null, false);
        }
        Scratch(new Vector2(0.18f, 0.16f), new Vector2(0.24f, 0.36f), new Vector2(0.36f, 0.42f), new Vector2(0.5f, 0.38f), new Vector2(0.58f, 0.12f));
        Scratch(new Vector2(0.17f, 0.15f), new Vector2(0.38f, 0.2f), new Vector2(0.59f, 0.12f));
        Scratch(new Vector2(0.3f, 0.2f), new Vector2(0.3f, -0.72f));
        Scratch(new Vector2(0.46f, 0.18f), new Vector2(0.46f, -0.66f));
        Scratch(new Vector2(0.24f, -0.05f), new Vector2(0.22f, -0.55f), new Vector2(0.36f, -0.55f), new Vector2(0.37f, -0.05f), new Vector2(0.24f, -0.05f));
        Scratch(new Vector2(0.41f, -0.05f), new Vector2(0.4f, -0.5f), new Vector2(0.52f, -0.5f), new Vector2(0.53f, -0.05f), new Vector2(0.41f, -0.05f));
        Scratch(new Vector2(0.14f, 0.5f), new Vector2(0.24f, 0.6f), new Vector2(0.34f, 0.5f), new Vector2(0.44f, 0.6f), new Vector2(0.54f, 0.5f), new Vector2(0.62f, 0.58f));
    }

    static void Feather(Grown g)
    {
        Vector3 Quill(float t) => new(0.012f * Mathf.Sin(2.4f * t) - 0.006f, 0.012f * Mathf.Sin(Mathf.PI * t) - 0.004f, -0.228f + 0.456f * t);
        g.Tube(new[] { Quill(0f), Quill(0.2f), Quill(0.4f), Quill(0.6f), Quill(0.8f), Quill(1f) }, t => 0.0036f - 0.0029f * t, 6, (_, j) => j < 2 ? CityLooks.BoneHoney : CityLooks.BoneIvory);
        foreach (float s in new[] { -1f, 1f })
            for (int part = 0; part < 2; part++)
            {
                float from = part == 0 ? 0.2f : 0.79f, to = part == 0 ? 0.79f : 1f;
                g.Leaf(part == 0 ? 16 : 6, 2, (i, j) =>
                {
                    float t = Mathf.Lerp(from, to, i / (part == 0 ? 16f : 6f)), wide = (s < 0f ? 0.027f : 0.041f) * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp(0.1f + (t - 0.2f) * 1.1f, 0f, 1f)), 0.6f), notch = i % 5 == 3 && s > 0f ? 0.7f : 1f;
                    return Quill(t) + new Vector3(s * wide * notch * j / 2f, -0.007f * j * j / 4f, -0.018f * j / 2f);
                }, part == 0 ? CityLooks.WhiteFeather : CityLooks.TarBlack);
            }
    }

    static void Block(Grown g, KitRecipe r)
    {
        foreach (float s in new[] { -1f, 1f })
            g.Tube(new[] { new Vector3(s * 0.036f, 0f, -0.112f), new Vector3(s * 0.04f, 0f, -0.09f), new Vector3(s * 0.043f, 0f, -0.03f), new Vector3(s * 0.043f, 0f, 0.03f), new Vector3(s * 0.04f, 0f, 0.09f), new Vector3(s * 0.036f, 0f, 0.112f) },
                t => 0.012f + 0.036f * Mathf.Sqrt(Mathf.Sin(Mathf.PI * Mathf.Clamp(t, 0.03f, 0.97f))) * 0.6f, 10, (_, j) => j % 3 == 0 ? CityLooks.ShipOakDark : CityLooks.ShipGrey);
        var up = Vector3.up * Over;
        foreach (float z in new[] { -0.094f, 0.094f }) r.Add(SolidShape.Box, CityLooks.ShipOakDark, up + new Vector3(0f, 0f, z), new Vector3(0.05f, 0.05f, 0.03f), Quaternion.identity);
        r.Add(SolidShape.Smooth, CityLooks.OldBone, up, new Vector3(0.09f, 0.022f, 0.09f), Quaternion.Euler(0f, 0f, 90f));
        r.Add(SolidShape.Smooth, CityLooks.Soot, up, new Vector3(0.018f, 0.128f, 0.018f), Quaternion.Euler(0f, 0f, 90f));
        g.Tube(Ring(new Vector3(0f, 0f, 0.012f), 0.06f, 0.116f), _ => 0.007f, 6, (_, _) => CityLooks.OldRope, null, false);
        g.Tube(new[] { new Vector3(0.008f, 0f, 0.122f), new Vector3(0.012f, 0.008f, 0.106f), new Vector3(0.03f, 0.03f, 0.09f) }, t => 0.006f - 0.003f * t, 5, (_, _) => CityLooks.OldRope);
    }

    static Vector3[] Ring(Vector3 at, float wide, float lng)
    {
        var line = new Vector3[17];
        for (int k = 0; k < line.Length; k++) line[k] = at + new Vector3(wide * Mathf.Cos(Mathf.PI * k / 8f), 0f, lng * Mathf.Sin(Mathf.PI * k / 8f) * 0.93f);
        return line;
    }

    static void Shoe(Grown g, KitRecipe r)
    {
        Vector3 On(float t, float out_) => Quaternion.Euler(0f, Mathf.Lerp(-142f, 142f, t), 0f) * new Vector3(0f, 0f, out_) is var p ? new Vector3(p.x * (p.z < 0f ? 0.94f : 1f), 0f, p.z * 1.16f - 0.008f) : default;
        const int parts = 30;
        g.Sheet(4, parts, (i, j) =>
        {
            float t = j / (float)parts, outer = 0.066f - 0.007f * Mathf.Clamp01((t - 0.55f) * 3f), inner = outer - 0.021f, high = 0.0055f;
            int side = i % 4;
            return On(t, side is 0 or 3 ? inner : outer) + Vector3.up * (side < 2 ? high : -high);
        }, (_, j) => j % 11 == 4 ? CityLooks.LavaRust : CityLooks.Soot, true, false);
        foreach (float t in new[] { 0f, 1f })
        {
            var end = On(t, 0.053f);
            r.Add(SolidShape.Box, CityLooks.Soot, end + Vector3.up * Over, new Vector3(0.022f, 0.016f, 0.016f), Quaternion.Euler(0f, t == 0f ? -142f : 142f, 0f));
        }
        for (int k = 0; k < 6; k++)
        {
            float t = k < 3 ? 0.16f + 0.1f * k : 0.64f + 0.1f * (k - 3);
            r.Add(SolidShape.Box, k == 4 ? CityLooks.LavaRust : CityLooks.TarBlack, On(t, 0.054f) + Vector3.up * (Over + 0.0056f), new Vector3(0.006f, k == 4 ? 0.007f : 0.002f, 0.009f), Quaternion.Euler(0f, Mathf.Lerp(-142f, 142f, t), 0f));
        }
    }

    static void Tile(Grown g, KitRecipe r)
    {
        var up = Vector3.up * Over;
        r.Add(SolidShape.Smooth, CityLooks.AshStone, up + Vector3.down * 0.008f, new Vector3(0.166f, 0.044f, 0.166f), Quaternion.identity);
        var rim = new Vector3[25];
        for (int k = 0; k < rim.Length; k++) rim[k] = new Vector3(0.074f * Mathf.Cos(Mathf.PI * k / 12f), 0.016f, 0.074f * Mathf.Sin(Mathf.PI * k / 12f));
        g.Tube(rim, _ => 0.0085f, 6, (i, j) => j is > 4 and < 8 ? CityLooks.Mossed : CityLooks.AshStone, null, false);
        for (int k = 0; k < 3; k++)
        {
            var turn = Quaternion.Euler(0f, 120f * k + 12f, 0f);
            r.Add(SolidShape.Dome, CityLooks.AshStone, up + turn * new Vector3(0f, 0.012f, 0.03f), new Vector3(0.038f, 0.012f, 0.05f), turn);
            g.Tube(new[] { turn * new Vector3(0f, 0.022f, 0.006f), turn * new Vector3(0.001f, 0.026f, 0.03f), turn * new Vector3(0f, 0.019f, 0.053f) }, _ => 0.0022f, 4, (_, _) => CityLooks.TarBlack);
        }
        r.Add(SolidShape.Dome, CityLooks.AshStone, up + Vector3.up * 0.013f, new Vector3(0.018f, 0.014f, 0.018f), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.AshStone, up + new Vector3(-0.012f, -0.018f, -0.074f), new Vector3(0.07f + 0.02f * U(1, 1), 0.02f, 0.03f), Quaternion.Euler(4f, 7f, 0f));
    }

    static void Tusk(Grown g)
    {
        Vector3 At(float t) => new(0.016f * Mathf.Sin(3f * t) - 0.008f, 0.03f - 0.056f * Mathf.Sin(Mathf.PI * (0.12f + 0.8f * t)), -0.224f + 0.45f * t);
        g.Tube(new[] { At(0f), At(0.1f), At(0.25f), At(0.4f), At(0.55f), At(0.7f), At(0.85f), At(1f) }, t => 0.035f * Mathf.Pow(1f - t * 0.97f, 0.62f), 12, (i, j) => j < 1 ? CityLooks.BoneGrey : (i * 5 + j * 3) % 13 == 0 ? CityLooks.BoneHoney : CityLooks.BoneIvory);
        for (int k = 0; k < 3; k++)
        {
            float a = 1.1f + 2.1f * k;
            var side = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            g.Tube(new[] { At(0.02f) + side * 0.035f, At(0.18f + 0.06f * k) + side * 0.0315f, At(0.36f + 0.05f * k) + side * 0.027f }, _ => 0.0013f, 4, (_, _) => CityLooks.TarBlack);
        }
    }
}
